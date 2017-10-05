/*
 * Copyright 2016 ZYXW
 * Author: Yumenosuke Koukata
 */

using System;
using System.Collections.Generic;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Internals;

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

    [Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class TDCombo : Indicator
    {
        #region Parameters

        [Parameter("Bars for Setup", DefaultValue = 9, MinValue = 1, Step = 1)]
        public int SetupCount { get; set; }

        [Parameter("Bars for Countdown", DefaultValue = 13, MinValue = 1, Step = 1)]
        public int CountDownCount { get; set; }

        [Parameter("TDCombo Version 2", DefaultValue = true)]
        public bool Version2 { get; set; }

        [Parameter("Recycle", DefaultValue = true)]
        public bool Recycle { get; set; }

        [Parameter("Recycle Based On Range", DefaultValue = true)]
        public bool RecycleBasedOnRange { get; set; }

        [Parameter("TD Termination Count", DefaultValue = false)]
        public bool TerminationCount { get; set; }

        #endregion

        #region Constant Values

        private const Colors BullSetupColor = Colors.PaleVioletRed;
        private const Colors BearSetupColor = Colors.LightSeaGreen;
        private const Colors BullCountdownColor = Colors.Orange;
        private const Colors BearCountdownColor = Colors.LightSkyBlue;
        private const Colors UncompletedBullColor = Colors.MediumPurple;
        private const Colors UncompletedBearColor = Colors.MediumPurple;
        private const double GoldenRatio = 1.6180339887;

        #endregion

        public enum State
        {
            NotSetupped,
            BuySetupped,
            SellSetupped
        }

        private State state = State.NotSetupped;
        private int setupFinIndex = -1;
        private int concretedIndex = 0;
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
            // last market data is moving real-time. so checks previous (concreted) data.
            if (concretedIndex < index)
            {
                Setup(concretedIndex);
                Countdown(concretedIndex);
                concretedIndex = index;
            }
        }

        #endregion

        #region DeMark

        private bool Setup(int index)
        {
            if (SetupCount <= 0)
                return false;

            if (IsLastBar)
                DrawUncompletedSetup(index);

            var setupped = false;
            var previousSetupState = state;

            // move to long setup state?
            if (0.Range(SetupCount + 1).All(i =>
            {
                var j = index - i;
                // when i==SetupCount, j is first index of setup. (initialization of setup)
                return j - 4 >= 0 && ((i == SetupCount) ^ MarketSeries.Close[j] < MarketSeries.Close[j - 4]);
            }))
            {
                state = State.BuySetupped;
                setupped = true;
            }

            // move to short setup state?
            if (!setupped && 0.Range(SetupCount + 1).All(i =>
            {
                var j = index - i;
                // when i==SetupCount, j is first index of setup. (initialization of setup)
                return j - 4 >= 0 && ((i == SetupCount) ^ MarketSeries.Close[j] > MarketSeries.Close[j - 4]);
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
            0.Range(SetupCount + 1).Any(i =>
            {
                var j = index - i;
                var count = SetupCount - i;
                var objName = string.Format("Setup Numbering{0}", j);
                var numStr = count.ToSmartString();
                switch (state)
                {
                    case State.BuySetupped:
                        ChartObjects.DrawText(objName, numStr, j, MarketSeries.Low[j], VerticalAlignment.Bottom, HorizontalAlignment.Center, BullSetupColor);
//						if (count == SetupCount)
//							ChartObjects.DrawVerticalLine(objName + " line", setupFinIndex, BullSetupColor, 1D, LineStyle.DotsVeryRare);
                        break;
                    case State.SellSetupped:
                        ChartObjects.DrawText(objName, numStr, j, MarketSeries.High[j], VerticalAlignment.Top, HorizontalAlignment.Center, BearSetupColor);
//						if (count == SetupCount)
//							ChartObjects.DrawVerticalLine(objName + " line", setupFinIndex, BearSetupColor, 1D, LineStyle.DotsVeryRare);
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
            var @remove = new Action(() => { 0.Range(SetupCount + 1).All(i =>{ChartObjects.RemoveObject("Bear Process" + (i + 1));ChartObjects.RemoveObject("Bull Process" + (i + 1));return true;}); });
            @remove.Invoke();

            var count = 0;
            if (SetupCount > 0 && 0.Range(SetupCount + 1).All(i =>
            {
                var j = index - i;
                var result = j - 4 >= 0 && i == SetupCount ^ MarketSeries.Close[j] < MarketSeries.Close[j - 4];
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
                    ChartObjects.DrawText("Bear Process" + n, n.ToSmartString(), j, MarketSeries.Low[j], VerticalAlignment.Bottom, HorizontalAlignment.Center, UncompletedBearColor);
                });
            }

            count = 0;
            if (SetupCount > 0 && 0.Range(SetupCount + 1).All(i =>
            {
                var j = index - i;
                var result = j - 4 >= 0 && i == SetupCount ^ MarketSeries.Close[j] > MarketSeries.Close[j - 4];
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
                    ChartObjects.DrawText("Bull Process" + n, n.ToSmartString(), j, MarketSeries.High[j], VerticalAlignment.Top, HorizontalAlignment.Center, UncompletedBullColor);
                });
            }
        }

        private void CheckRecyclingOrCanceling(int setupLastIndex, State state, State previousState, Action<bool, bool> action)
        {
            var lastClose = MarketSeries.Close[setupLastIndex - SetupCount];
            var realMax = Math.Max(0.Range(SetupCount).Max(i => MarketSeries.High[setupLastIndex - i]), lastClose);
            var realMin = Math.Min(0.Range(SetupCount).Min(i => MarketSeries.Low[setupLastIndex - i]), lastClose);

            var recycling = false;
            var canceling = false;

            if (state == previousState)
            {
                if (Recycle)
                {
                    if (RecycleBasedOnRange)
                    {
                        var setupRange = realMax - realMin;
                        if (previousSetupRange < setupRange && setupRange < previousSetupRange * GoldenRatio)
                            recycling = true;
                        else
                            // draw text 'Ignored' under/above current setup rectangle (rectangle drawn later)
                            ChartObjects.DrawText("Tag:" + setupLastIndex, "Ignored", setupLastIndex - SetupCount, state == State.BuySetupped ? realMax : realMin, state == State.BuySetupped ? VerticalAlignment.Top : VerticalAlignment.Bottom, HorizontalAlignment.Right, state == State.BuySetupped ? BullSetupColor : BearSetupColor);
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
            ChartObjects.DrawRect("Setup Rectangle:" + setupLastIndex, setupLastIndex - SetupCount, realMin, setupLastIndex, realMax, color, 1.0, LineStyle.DotsVeryRare);
            // draw text 'Recycled' or 'Canceled' under/above previous setup rectangle
            if (previousState != State.NotSetupped && (recycling || canceling))
            {
                ChartObjects.DrawText("Tag:" + lastSetupLastIndex, recycling ? "Recycled" : "Canceled", lastRectX, lastRectY, previousState == State.BuySetupped ? VerticalAlignment.Top : VerticalAlignment.Bottom, HorizontalAlignment.Right, previousState == State.BuySetupped ? BullSetupColor : BearSetupColor);
            }
            // stock position to draw text next time
            lastSetupLastIndex = setupLastIndex;
            lastRectX = setupLastIndex - SetupCount;
            lastRectY = state == State.BuySetupped ? realMax : realMin;
        }

        private bool Countdown(int index)
        {
            if (CountDownCount <= 0)
                return false;

            var result = false;
            if (state == State.NotSetupped)
                return result;

            var setup1index = setupFinIndex - SetupCount + 1;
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
                if (TerminationCount && count + 1 == CountDownCount)
                    // TD Termination Count
                    switch (state)
                    {
                        case State.BuySetupped:
                            condition |= MarketSeries.Low[i] < previousLow;
                            break;
                        case State.SellSetupped:
                            condition |= MarketSeries.High[i] > previousHigh;
                            break;
                    }

                if (Version2 && count + 1 >= 11)
                    // TD Combo Version2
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
                previousHigh = MarketSeries.High[i];
                previousLow = MarketSeries.Low[i];

                // draw numbering
                var objName = string.Format("Countdown Numbering:{0}", i);
                var numStr = count.ToSmartString();
                switch (state)
                {
                    case State.BuySetupped:
                        ChartObjects.DrawText(objName, " \n" + numStr, i, MarketSeries.Low[i], VerticalAlignment.Bottom, HorizontalAlignment.Center, BullCountdownColor);
                        break;
                    case State.SellSetupped:
                        ChartObjects.DrawText(objName, numStr + "\n ", i, MarketSeries.High[i], VerticalAlignment.Top, HorizontalAlignment.Center, BearCountdownColor);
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
                if (count >= CountDownCount)
                {
                    // draw rectangle on the countdown
                    ChartObjects.DrawRect("Countdown Rectangle:" + index, countdown1index, min, index, max, state == State.BuySetupped ? BullCountdownColor : BearCountdownColor, 1.0, LineStyle.DotsRare);

                    result = true;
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
