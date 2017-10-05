/*
 * Copyright 2016 ZYXW
 * Author: Yumenosuke Koukata
 */

using System;
using System.Collections.Generic;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Internals;

// ReSharper disable InconsistentNaming

namespace cAlgo
{

    #region Class Extensions

    public static class ChartObjectsExtensions
    {
        public static void DrawRect(this ChartObjects co, string objectName, int fromIndex, double fromVal, int toIndex, double toVal, Colors color, double thickness = 1.0, LineStyle style = LineStyle.Solid)
        {
            co.DrawLine(objectName + "Top", fromIndex, toVal, toIndex, toVal, color, thickness, style);
            co.DrawLine(objectName + "Left", fromIndex, fromVal, fromIndex, toVal, color, thickness, style);
            co.DrawLine(objectName + "Bottom", fromIndex, fromVal, toIndex, fromVal, color, thickness, style);
            co.DrawLine(objectName + "Right", toIndex, fromVal, toIndex, toVal, color, thickness, style);
        }
    }

    public static class TDComboExtensions
    {
        public static TDComboMkII4EA.ComboStates ComboState(this IndicatorDataSeries data, int index)
        {
            var d = data[index];
            return (TDComboMkII4EA.ComboStates)(int)d;
        }

        public static TDComboMkII4EA.ComboStates LastComboState(this IndicatorDataSeries data, int last = 0)
        {
            var d = data.Last(last);
            return (TDComboMkII4EA.ComboStates)(int)d;
        }
    }

    public static class IntExtensions
    {
        public static IEnumerable<int> Range(this int @from, int count)
        {
            return Enumerable.Range(@from, count);
        }

        public static IEnumerable<int> RangeTo(this int @from, int to)
        {
            if (@from > to)
                return Enumerable.Empty<int>();
            return Enumerable.Range(@from, to - @from + 1);
        }

        public static string ToSmartString(this int n)
        {
            switch (n)
            {
                case 0:
                    return "P";
                case 10:
                    return "X";
                case 11:
                    return "J";
                case 12:
                    return "Q";
                case 13:
                    return "K";
                default:
                    return n.ToString();
            }
        }
    }

    #endregion

    [Indicator(IsOverlay = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class TDComboMkII4EA : Indicator
    {
        #region Parameters

        [Parameter("Bars for Setup (Buy)", DefaultValue = 9, MinValue = 1, Step = 1)]
        public int BuySetupCount { get; set; }

        [Parameter("Bars for Countdown (Buy)", DefaultValue = 13, MinValue = 1, Step = 1)]
        public int BuyCountDownCount { get; set; }

        [Parameter("Version 2 (Buy)", DefaultValue = true)]
        public bool BuyVersion2 { get; set; }

        [Parameter("Recycle (Buy)", DefaultValue = true)]
        public bool BuyRecycle { get; set; }

        [Parameter("Recycle Based On Range (Buy)", DefaultValue = true)]
        public bool BuyRecycleBasedOnRange { get; set; }

        [Parameter("TD Termination Count (Buy)", DefaultValue = false)]
        public bool BuyTerminationCount { get; set; }

        [Parameter("Bars for Setup (Sell)", DefaultValue = 9, MinValue = 1, Step = 1)]
        public int SellSetupCount { get; set; }

        [Parameter("Bars for Countdown (Sell)", DefaultValue = 13, MinValue = 1, Step = 1)]
        public int SellCountDownCount { get; set; }

        [Parameter("Version 2 (Sell)", DefaultValue = true)]
        public bool SellVersion2 { get; set; }

        [Parameter("Recycle (Sell)", DefaultValue = true)]
        public bool SellRecycle { get; set; }

        [Parameter("Recycle Based On Range (Sell)", DefaultValue = true)]
        public bool SellRecycleBasedOnRange { get; set; }

        [Parameter("TD Termination Count (Sell)", DefaultValue = false)]
        public bool SellTerminationCount { get; set; }

        #endregion

        #region Outputs

        [Output("Signal", Color = Colors.White)]
        public IndicatorDataSeries Signal { get; set; }

        public enum ComboStates
        {
            Unknown = -1,
            None = 0,
            BuySetupFinalNumber = 1,
            SellSetupFinalNumber = 2,
            BuyCountdownFinalNumber = 3,
            SellCountdownFinalNumber = 4
        }

        #endregion

        #region Programming Output

        /// <summary>
        /// Current setup count but incompleted setup.
        /// </summary>
        /// 
        [Output("Buy Setup", Color = Colors.Green)]
        public IndicatorDataSeries CurrentBuySetupCount { get; set; }

        /// <summary>
        /// Current countdown count but incompleted countdown.
        /// </summary>
        [Output("Sell Setup", Color = Colors.OrangeRed)]
        public IndicatorDataSeries CurrentSellSetupCount { get; set; }

        #endregion

        #region Constant Values

        private const Colors BullSetupColor = Colors.PaleVioletRed;
        private const Colors BearSetupColor = Colors.LightSeaGreen;
        private const Colors BullCountdownColor = Colors.Orange;
        private const Colors BearCountdownColor = Colors.LightSkyBlue;
        private const Colors UncompletedSellColor = Colors.MediumPurple;
        private const Colors UncompletedBuyColor = Colors.MediumPurple;
        private const double GoldenRatio = 1.6180339887;

        #endregion

        public enum State
        {
            NotSetupped,
            BuySetupped,
            SellSetupped
        }

        private State state = State.NotSetupped;
        private State countdownFinState = State.NotSetupped;
        private int setupFinIndex = -1;
        private int concretedIndex;
        private double previousSetupRange = -1.0;

        // variables to draw tag ('Recycled' or 'Canceled') to previous setup rectangle
        private int lastSetupLastIndex;
        private int lastRectX;
        private double lastRectY;

        #region Lifecycle Methods

        protected override void Initialize()
        {
        }

        public override void Calculate(int index)
        {
            Signal[index] = (double)ComboStates.Unknown;

            // last market data is moving real-time. so checks previous (concreted) data.
            if (concretedIndex < index)
            {
                Signal[concretedIndex] = (double)ComboStates.None;
                if (Setup(concretedIndex))
                    Signal[concretedIndex] = state == State.BuySetupped ? (double)ComboStates.BuySetupFinalNumber : (double)ComboStates.SellSetupFinalNumber;
                if (Countdown(concretedIndex))
                    Signal[concretedIndex] = countdownFinState == State.BuySetupped ? (double)ComboStates.BuyCountdownFinalNumber : (double)ComboStates.SellCountdownFinalNumber;
                concretedIndex = index;
            }
        }

        #endregion

        #region DeMark

        // ReSharper disable once HeapView.ClosureAllocation
        private bool Setup(int index)
        {
//            if (IsLastBar)
            DrawUncompletedSetup(index);

            var setupped = false;
            var previousSetupState = state;

            // move to long setup state?
            if (0.Range(BuySetupCount + 1).All(i =>
            {
                var j = index - i;
                // when i==SetupCount, j is first index of setup. (initialization of setup)
                return j - 4 >= 0 && ((i == BuySetupCount) ^ MarketSeries.Close[j] < MarketSeries.Close[j - 4]);
            }))
            {
                state = State.BuySetupped;
                setupped = true;
            }

            // move to short setup state?
            if (!setupped && 0.Range(SellSetupCount + 1).All(i =>
            {
                var j = index - i;
                // when i==SetupCount, j is first index of setup. (initialization of setup)
                return j - 4 >= 0 && ((i == SellSetupCount) ^ MarketSeries.Close[j] > MarketSeries.Close[j - 4]);
            }))
            {
                state = State.SellSetupped;
                setupped = true;
            }

            // check setup state changed
            if (!setupped)
                return false;
            // result: not setupped
            // canceling / recycling
            CheckRecyclingOrCanceling(index, state, previousSetupState, (recycling, canceling) =>
            {
                if (recycling || canceling)
                    setupFinIndex = index;
            });

            // draw numbering
            var setupCount = state == State.BuySetupped ? BuySetupCount : SellSetupCount;
            // ReSharper disable once ReturnValueOfPureMethodIsNotUsed
            0.Range(setupCount + 1).Any(i =>
            {
                var j = index - i;
                var count = setupCount - i;
                var objName = string.Format("Setup Numbering{0}", j);
                switch (state)
                {
                    case State.BuySetupped:
                        ChartObjects.DrawText(objName, count.ToSmartString(), j, MarketSeries.Low[j], VerticalAlignment.Bottom, HorizontalAlignment.Center, BullSetupColor);
                        break;
                    case State.SellSetupped:
                        ChartObjects.DrawText(objName, count.ToSmartString(), j, MarketSeries.High[j], VerticalAlignment.Top, HorizontalAlignment.Center, BearSetupColor);
                        break;
                }
                return false;
                // continue loop
            });

            return true;
            // result: setupped
        }

        private void DrawUncompletedSetup(int index)
        {
            var @remove = new Action(() =>
            {
                0.Range(BuySetupCount + 1).All(i =>
                {
                    ChartObjects.RemoveObject("Buy Process" + (i + 1));
                    return true;
                });
                0.Range(SellSetupCount + 1).All(i =>
                {
                    ChartObjects.RemoveObject("Sell Process" + (i + 1));
                    return true;
                });
            });
            @remove.Invoke();

            var count = 0;
            if (BuySetupCount > 0 && 0.Range(BuySetupCount + 1).All(i =>
            {
                var j = index - i;
                var result = j - 4 >= 0 && i == BuySetupCount ^ MarketSeries.Close[j] < MarketSeries.Close[j - 4];
                if (result)
                    count++;
                return result;
            }))
            {
                @remove.Invoke();
            }
            else
            {
                0.Range(count).ToList().ForEach(i =>
                {
                    var n = count - i;
                    var j = index - i;
                    ChartObjects.DrawText("Buy Process" + n, n.ToSmartString(), j, MarketSeries.Low[j], VerticalAlignment.Bottom, HorizontalAlignment.Center, UncompletedBuyColor);
                });
            }

            if (count > BuySetupCount)
                count = 0;
            CurrentBuySetupCount[index] = count;

            count = 0;
            if (SellSetupCount > 0 && 0.Range(SellSetupCount + 1).All(i =>
            {
                var j = index - i;
                var result = j - 4 >= 0 && i == SellSetupCount ^ MarketSeries.Close[j] > MarketSeries.Close[j - 4];
                if (result)
                    count++;
                return result;
            }))
            {
                @remove.Invoke();
            }
            else
            {
                0.Range(count).ToList().ForEach(i =>
                {
                    var n = count - i;
                    var j = index - i;
                    ChartObjects.DrawText("Sell Process" + n, n.ToSmartString(), j, MarketSeries.High[j], VerticalAlignment.Top, HorizontalAlignment.Center, UncompletedSellColor);
                });
            }

            if (count > SellSetupCount)
                count = 0;
            CurrentSellSetupCount[index] = count;
        }

        // ReSharper disable once HeapView.ClosureAllocation
        // ReSharper disable once ParameterHidesMember
        private void CheckRecyclingOrCanceling(int setupLastIndex, State state, State previousState, Action<bool, bool> action)
        {
            var setupCount = state == State.BuySetupped ? BuySetupCount : SellSetupCount;
            var lastClose = MarketSeries.Close[setupLastIndex - setupCount];
            var realMax = Math.Max(0.Range(setupCount).Max(i => MarketSeries.High[setupLastIndex - i]), lastClose);
            var realMin = Math.Min(0.Range(setupCount).Min(i => MarketSeries.Low[setupLastIndex - i]), lastClose);

            var recycling = false;
            var canceling = false;

            if (state == previousState)
            {
                if (state == State.BuySetupped ? BuyRecycle : SellRecycle)
                {
                    if (state == State.BuySetupped ? BuyRecycleBasedOnRange : SellRecycleBasedOnRange)
                    {
                        var setupRange = realMax - realMin;
                        if (previousSetupRange < setupRange && setupRange < previousSetupRange * GoldenRatio)
                            recycling = true;
                        else
                            // draw text 'Ignored' under/above current setup rectangle (rectangle drawn later)
                            ChartObjects.DrawText("Tag:" + setupLastIndex, "Ignored", setupLastIndex - setupCount, state == State.BuySetupped ? realMax : realMin, state == State.BuySetupped ? VerticalAlignment.Top : VerticalAlignment.Bottom, HorizontalAlignment.Right, state == State.BuySetupped ? BullSetupColor : BearSetupColor);
                        previousSetupRange = setupRange;
                    }
                    else
                        recycling = true;
                }
            }
            else
            {
                canceling = true;
                previousSetupRange = -1;
            }

            action.Invoke(recycling, canceling);

            // draw rectangle on current setup
            var color = state == State.BuySetupped ? BullSetupColor : BearSetupColor;
            ChartObjects.DrawRect("Setup Rectangle:" + setupLastIndex, setupLastIndex - setupCount, realMin, setupLastIndex, realMax, color, 1.0, LineStyle.DotsVeryRare);
            // draw text 'Recycled' or 'Canceled' under/above previous setup rectangle
            if (previousState != State.NotSetupped && (recycling || canceling))
            {
                ChartObjects.DrawText("Tag:" + lastSetupLastIndex, recycling ? "Recycled" : "Canceled", lastRectX, lastRectY, previousState == State.BuySetupped ? VerticalAlignment.Top : VerticalAlignment.Bottom, HorizontalAlignment.Right, previousState == State.BuySetupped ? BullSetupColor : BearSetupColor);
            }
            // stock position to draw text next time
            lastSetupLastIndex = setupLastIndex;
            lastRectX = setupLastIndex - setupCount;
            lastRectY = state == State.BuySetupped ? realMax : realMin;
        }

        // ReSharper disable once HeapView.ClosureAllocation
        private bool Countdown(int index)
        {
            if (state == State.NotSetupped)
                return false;

            var result = false;

            var setupCount = state == State.BuySetupped ? BuySetupCount : SellSetupCount;
            var countDownCount = state == State.BuySetupped ? BuyCountDownCount : SellCountDownCount;
            var version2 = state == State.BuySetupped ? BuyVersion2 : SellVersion2;
            var terminationCount = state == State.BuySetupped ? BuyTerminationCount : SellTerminationCount;

            var setup1index = setupFinIndex - setupCount + 1;
            var count = 0;
            var previousClose = 0.0;
            var previousHigh = 0.0;
            var previousLow = 0.0;

            // to draw rectangle
            var countdown1index = -1;
            var max = double.MinValue;
            var min = double.MaxValue;

            setup1index.RangeTo(index).Any(i =>
            {
                if (i - 2 < 0)
                    return false;
                // continue loop
                // check countdown condition
                var condition = false;

                if (terminationCount && count + 1 == countDownCount)
                    switch (state)
                    {
                        case State.BuySetupped:
                            condition |= MarketSeries.Low[i] < previousLow;
                            break;
                        case State.SellSetupped:
                            condition |= MarketSeries.High[i] > previousHigh;
                            break;
                    }

                if (version2 && count + 1 >= 11)
                    switch (state)
                    {
                        case State.BuySetupped:
                            condition |= MarketSeries.Close[i] < previousClose;
                            break;
                        case State.SellSetupped:
                            condition |= MarketSeries.Close[i] > previousClose;
                            break;
                    }
                else
                    switch (state)
                    {
                        case State.BuySetupped:
                            condition |= MarketSeries.Close[i] <= MarketSeries.Low[i - 2] && MarketSeries.Low[i] < MarketSeries.Low[i - 1] && (count == 0 || MarketSeries.Close[i] < previousClose);
                            break;
                        case State.SellSetupped:
                            condition |= MarketSeries.Close[i] >= MarketSeries.High[i - 2] && MarketSeries.High[i] > MarketSeries.High[i - 1] && (count == 0 || MarketSeries.Close[i] > previousClose);
                            break;
                    }
                if (!condition)
                    return false;
                // continue loop
                count++;
                previousClose = MarketSeries.Close[i];

                // draw numbering
                var objName = string.Format("Countdown Numbering:{0}", i);
                switch (state)
                {
                    case State.BuySetupped:
                        ChartObjects.DrawText(objName, " \n" + count.ToSmartString(), i, MarketSeries.Low[i], VerticalAlignment.Bottom, HorizontalAlignment.Center, BullCountdownColor);
                        break;
                    case State.SellSetupped:
                        ChartObjects.DrawText(objName, count.ToSmartString() + "\n ", i, MarketSeries.High[i], VerticalAlignment.Top, HorizontalAlignment.Center, BearCountdownColor);
                        break;
                }

                // store values to draw countdown rectangle
                if (count == 1)
                    countdown1index = i;
                if (max < MarketSeries.High[i])
                    max = MarketSeries.High[i];
                if (min > MarketSeries.Low[i])
                    min = MarketSeries.Low[i];

                // check countdown reaches for max
                if (count >= countDownCount)
                {
                    // draw rectangle on the countdown
                    ChartObjects.DrawRect("Countdown Rectangle:" + index, countdown1index, min, index, max, state == State.BuySetupped ? BullCountdownColor : BearCountdownColor, 1.0, LineStyle.DotsRare);

                    result = true;
                    countdownFinState = state;
                    // to use as event argument
                    state = State.NotSetupped;
                    // reset setup state
                    previousSetupRange = -1;
                    // reset setup range 
                    return true;
                    // break loop
                }
                return false;
                // continue loop
            });
            return result;
        }

        #endregion
    }
}
