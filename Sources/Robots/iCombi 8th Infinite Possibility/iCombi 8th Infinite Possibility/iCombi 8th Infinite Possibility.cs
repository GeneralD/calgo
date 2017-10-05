using System;
using System.Collections.Generic;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Internals;
using TDCombo = cAlgo.TDComboMkII4EA;
using IchimokuKinkoHyo = cAlgo.MTFIchimokuKinkoHyo;
using Radar = cAlgo.DailyFxNews4EA;

// ReSharper disable InconsistentNaming

namespace cAlgo
{
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
    public class iCombi8th : Robot
    {
        #region Parameters

        #region Trading

        [Parameter("Risk (%)", DefaultValue = 10, MinValue = 0, MaxValue = 100, Step = 1)]
        public double AllocPercentage { get; set; }

        [Parameter("Constant (Lots)", DefaultValue = 0, MinValue = 0, Step = 0.01)]
        public double AllocLots { get; set; }

        [Parameter("Minimum TP (Pips)", DefaultValue = 15, MinValue = 0, MaxValue = 100, Step = 0.1)]
        public double MinTakeProfitInPips { get; set; }

        [Parameter("Cancel Less TP", DefaultValue = true)]
        public bool CancelLessTP { get; set; }

        [Parameter("SL/TP", DefaultValue = 1, MinValue = 0, MaxValue = 3, Step = 0.1)]
        public double StopLossPerTakeProfit { get; set; }

        [Parameter("Slippage (Pips)", DefaultValue = 1, MinValue = 0, MaxValue = 10, Step = 0.5)]
        public double MarketRangeInPips { get; set; }

        [Parameter("Enable LongTrade", DefaultValue = true)]
        public bool LongTradeEnabled { get; set; }

        [Parameter("Enable ShortTrade", DefaultValue = true)]
        public bool ShortTradeEnabled { get; set; }

        [Parameter("Robot ID", DefaultValue = 1000, MinValue = 0)]
        public int MagicNumber { get; set; }

        [Parameter("Update Position Interval (Sec)", DefaultValue = 60, MinValue = 15, MaxValue = int.MaxValue, Step = 15)]
        public int UpdatePositionIntervalSeconds { get; set; }

        #endregion

        #region Ichimoku

        [Parameter("☁ MTF Ichimoku", DefaultValue = "=======")]
        [Obsolete("No Needed, Unused.")]
        public string Space5 { get; set; }

        [Parameter("☁1&2 Check State While (Bars)", DefaultValue = 2, MinValue = 1, MaxValue = 5, Step = 1)]
        public int CheckIchimokuStateBarCount { get; set; }

        [Parameter("☁1&2 Min Distance To Entry (Pips)", DefaultValue = 10, MinValue = 0, MaxValue = 100, Step = 1)]
        public double MinCloudDistanceToEntry { get; set; }

        [Parameter("☁1 Check its TF Bar", DefaultValue = true)]
        public bool CheckIchimoku1AndBar { get; set; }

        [Parameter("☁1 TimeFrame (Shorter)", DefaultValue = "Minute5")]
        public TimeFrame IchimokuTimeFrame { get; set; }

        [Parameter("☁1 TenkanSen Periods", DefaultValue = 9, MinValue = 7, MaxValue = 11, Step = 1)]
        public int TenkanSenPeriods { get; set; }

        [Parameter("☁1 KijunSen Periods", DefaultValue = 26, MinValue = 23, MaxValue = 29, Step = 1)]
        public int KijunSenPeriods { get; set; }

        [Parameter("☁1 SenkoSpan2 Periods", DefaultValue = 52, MinValue = 48, MaxValue = 56, Step = 1)]
        public int SenkouSpanBPeriods { get; set; }

        [Parameter("☁2 TimeFrame (Longer)", DefaultValue = "Minute30")]
        public TimeFrame IchimokuTimeFrame2 { get; set; }

        [Parameter("☁2 TenkanSen Periods", DefaultValue = 9, MinValue = 7, MaxValue = 11, Step = 1)]
        public int TenkanSenPeriods2 { get; set; }

        [Parameter("☁2 KijunSen Periods", DefaultValue = 26, MinValue = 23, MaxValue = 29, Step = 1)]
        public int KijunSenPeriods2 { get; set; }

        [Parameter("☁2 SenkoSpan2 Periods", DefaultValue = 52, MinValue = 48, MaxValue = 56, Step = 1)]
        public int SenkouSpanBPeriods2 { get; set; }

        #endregion

        #region TD Combo

        [Parameter("↯ TD Combo", DefaultValue = "=======")]
        [Obsolete("No Needed, Unused.")]
        public string Space3 { get; set; }

        [Parameter("↯Close On Opposite Su", DefaultValue = true)]
        public bool CloseWithAntiSetup { get; set; }

        [Parameter("↯Close On Opposite Cd", DefaultValue = true)]
        public bool CloseWithAntiCountdown { get; set; }

        [Parameter("↯Don't Entry When Su Than", DefaultValue = 8, MinValue = 5, MaxValue = 11, Step = 1)]
        public int CancelEntrySuThan { get; set; }

        [Parameter("↯Su Length 📈", DefaultValue = 9, MinValue = 8, MaxValue = 10, Step = 1)]
        public int TDComboLongSetupLength { get; set; }

        [Parameter("↯Cd Length 📈", DefaultValue = 13, MinValue = 11, MaxValue = 15, Step = 1)]
        public int TDComboLongCountdownLength { get; set; }

        [Parameter("↯Su Length 📉", DefaultValue = 9, MinValue = 8, MaxValue = 10, Step = 1)]
        public int TDComboShortSetupLength { get; set; }

        [Parameter("↯Cd Length 📉", DefaultValue = 13, MinValue = 11, MaxValue = 15, Step = 1)]
        public int TDComboShortCountdownLength { get; set; }

        [Parameter("↯Version 2", DefaultValue = true)]
        public bool TDComboVer2 { get; set; }

        [Parameter("↯Recycle", DefaultValue = true)]
        public bool Recycle { get; set; }

        [Parameter("↯Recycle Based On Range", DefaultValue = true)]
        public bool RecycleBasedOnRange { get; set; }

        [Parameter("↯Termination Count 📈", DefaultValue = true)]
        public bool LongTerminationCount { get; set; }

        [Parameter("↯Termination Count 📉", DefaultValue = true)]
        public bool ShortTerminationCount { get; set; }

        #endregion

        #region SONAR

        [Parameter("🕸 SONAR", DefaultValue = "=======")]
        [Obsolete("No Needed, Unused.")]
        public string Space7 { get; set; }

        [Parameter("🕸Active", DefaultValue = true)]
        public bool SonarEnabled { get; set; }

        [Parameter("🕸Target Symbol Only", DefaultValue = true)]
        public bool SonarSymbolFilter { get; set; }

        [Parameter("🕸❚❚ Before Low (min)", DefaultValue = 0, MinValue = 0, MaxValue = 60 * 3, Step = 10)]
        public double SonarPauseBeforeLowImportanceNews { get; set; }

        [Parameter("🕸► After Low (min)", DefaultValue = 0, MinValue = 0, MaxValue = 60 * 3, Step = 10)]
        public double SonarResumeAfterLowImportanceNews { get; set; }

        [Parameter("🕸❚❚ Before Medium (min)", DefaultValue = 0, MinValue = 0, MaxValue = 60 * 6, Step = 10)]
        public double SonarPauseBeforeMediumImportanceNews { get; set; }

        [Parameter("🕸► After Medium (min)", DefaultValue = 0, MinValue = 0, MaxValue = 60 * 6, Step = 10)]
        public double SonarResumeAfterMediumImportanceNews { get; set; }

        [Parameter("🕸❚❚ Before High (min)", DefaultValue = 30, MinValue = 0, MaxValue = 60 * 12, Step = 10)]
        public double SonarPauseBeforeHighImportanceNews { get; set; }

        [Parameter("🕸► After High (min)", DefaultValue = 30, MinValue = 0, MaxValue = 60 * 12, Step = 10)]
        public double SonarResumeAfterHighImportanceNews { get; set; }

        #endregion

        #endregion

        #region Field Variables

        private TDCombo _tdCombo;
        private Radar _radar;
        private IchimokuKinkoHyo _ichimoku1, _ichimoku2;
        private Queue<CurrencyCloudState> _currencyCloudStateHistories;
        private DateTime lastModified;
        private MarketSeries ichimoku1marketSeries;

        #endregion

        #region Lifecycle Methods

        protected override void OnStart()
        {
            _currencyCloudStateHistories = new Queue<CurrencyCloudState>();
            // 'capacity' can't limit size of it
            // init indicators
            _tdCombo = Indicators.GetIndicator<TDCombo>(TDComboLongSetupLength, TDComboLongCountdownLength, TDComboVer2, Recycle, RecycleBasedOnRange, LongTerminationCount, TDComboShortSetupLength, TDComboShortCountdownLength, TDComboVer2, Recycle,
            RecycleBasedOnRange, ShortTerminationCount);
            _ichimoku1 = Indicators.GetIndicator<IchimokuKinkoHyo>(IchimokuTimeFrame, TenkanSenPeriods, KijunSenPeriods, SenkouSpanBPeriods);
            _ichimoku2 = Indicators.GetIndicator<IchimokuKinkoHyo>(IchimokuTimeFrame2, TenkanSenPeriods2, KijunSenPeriods2, SenkouSpanBPeriods2);
            if (SonarEnabled)
                _radar = Indicators.GetIndicator<Radar>(SonarSymbolFilter, SonarPauseBeforeLowImportanceNews, SonarResumeAfterLowImportanceNews, SonarPauseBeforeMediumImportanceNews, SonarResumeAfterMediumImportanceNews, SonarPauseBeforeHighImportanceNews, SonarResumeAfterHighImportanceNews, false);

            ichimoku1marketSeries = MarketData.GetSeries(Symbol, IchimokuTimeFrame);

            Positions.Opened += OnPositionOpened;
            Positions.Closed += OnPositionClosed;
        }

        protected override void OnTick()
        {
            var p = Position;
            if (p == null)
                return;
            var elapsed = Time - lastModified;
            if (elapsed.Seconds < UpdatePositionIntervalSeconds)
                return;
            UpdatePosition(p);
            lastModified = Time;
        }

        protected override void OnBar()
        {
            var index = MarketSeries.Close.Count - 1;
            var comboState = _tdCombo.Signal.ComboState(index - 1);
            switch (comboState)
            {
                case TDCombo.ComboStates.BuySetupFinalNumber:
                    OnTDComboSetupFinished(TDCombo.State.BuySetupped);
                    break;
                case TDCombo.ComboStates.SellSetupFinalNumber:
                    OnTDComboSetupFinished(TDCombo.State.SellSetupped);
                    break;
                case TDCombo.ComboStates.BuyCountdownFinalNumber:
                    OnTDComboCountdownFinished(TDCombo.State.BuySetupped);
                    break;
                case TDCombo.ComboStates.SellCountdownFinalNumber:
                    OnTDComboCountdownFinished(TDCombo.State.SellSetupped);
                    break;
            }

            var v = MarketSeries.Close[index];
            var c1b = _ichimoku1.SenkouSpanB[index];
            var c1a = _ichimoku1.SenkouSpanA[index];
            var c2b = _ichimoku2.SenkouSpanB[index];
            var c2a = _ichimoku2.SenkouSpanA[index];
            var c1m = Math.Min(c1a, c1b);
            var c1M = Math.Max(c1a, c1b);
            var c2m = Math.Min(c2a, c2b);
            var c2M = Math.Max(c2a, c2b);

            var in1 = false;
            var in2 = false;
            in1 |= c1a <= v && v <= c1b;
            in1 |= c1b <= v && v <= c1a;
            in2 |= c2a <= v && v <= c2b;
            in2 |= c2b <= v && v <= c2a;

            var between = false;
            between |= c1M < v && v < c2m;
            between |= c2M < v && v < c1m;

            var currentState = CurrencyCloudState.NotInAnyCloud;
            if (in1 && in2)
                currentState = CurrencyCloudState.InCloud1And2;
            else if (in1)
                currentState = CurrencyCloudState.InCloud1;
            else if (in2)
                currentState = CurrencyCloudState.InCloud2;
            else if (between)
                currentState = CurrencyCloudState.BetweenCloud1And2;
            _currencyCloudStateHistories.Enqueue(currentState);
            while (_currencyCloudStateHistories.Count > CheckIchimokuStateBarCount + 1)
                _currencyCloudStateHistories.Dequeue();

            var cloudsRelation = CloudsRelation.CloudsCross;
            var distance = 0.0;
            if (c1M < c2m)
            {
                cloudsRelation = CloudsRelation.Cloud2Above1;
                distance = c2m - c1M;
            }
            else if (c2M < c1m)
            {
                cloudsRelation = CloudsRelation.Cloud1Above2;
                distance = c1m - c2M;
            }

            // check the queue is filled
            // check first element
            if (_currencyCloudStateHistories.Count != CheckIchimokuStateBarCount + 1 || _currencyCloudStateHistories.Peek() != CurrencyCloudState.InCloud1 || _currencyCloudStateHistories.Skip(1).Any(state => state != CurrencyCloudState.BetweenCloud1And2))
                return;

            // check distance of cloud 1 and 2
            var distancePips = distance / Symbol.PipSize;
            if (distancePips < MinCloudDistanceToEntry)
            {
                Print("Minimum distance of clouds is {0:0.#}pips. But current is {1:0.#}pips. Entrying is canceled.", MinCloudDistanceToEntry, distancePips);
                return;
            }

            var tpInPips = Math.Min(Math.Abs(v - c2a), Math.Abs(v - c2b)) / Symbol.PipSize;
            if (tpInPips < MinTakeProfitInPips)
            {
                if (CancelLessTP)
                {
                    Print("Calculated TP is {0:0.##}pips. It's too small! Entrying is canceled.");
                    return;
                }
                Print("Calculated TP is {0:0.##}pips. It's too small! Continue with minimum value, {1:0.##}pips.");
                tpInPips = MinTakeProfitInPips;
            }

            var slInPips = tpInPips * StopLossPerTakeProfit;

            if (ShortTradeEnabled && cloudsRelation == CloudsRelation.Cloud1Above2)
            {
                // draw arrow
                ChartObjects.DrawText("Sell Entry Point", "↓", index, v, VerticalAlignment.Top, HorizontalAlignment.Center, Colors.Orange);
                // check cloud 1 and its timeframe's bar
                var c1o = ichimoku1marketSeries.Open.LastValue;
                if (CheckIchimoku1AndBar && c1o > c1m)
                {
                    Print("{0}'s latest bar open is {1:0.######}. But it is not under ☁1 (bottom: {2:0.######}). Entrying is canceled.", ichimoku1marketSeries.TimeFrame.ToString(), c1o, c1m);
                    return;
                }
                // check TD Combo's setup counting
                if (_tdCombo.CurrentBuySetupCount.LastValue >= CancelEntrySuThan)
                {
                    Print("Current buy setup count is {0}. Entrying is canceled.", _tdCombo.CurrentBuySetupCount.LastValue);
                    return;
                }
                ExecuteOrder(TradeType.Sell, slInPips, tpInPips);
            }
            else if (LongTradeEnabled && cloudsRelation == CloudsRelation.Cloud2Above1)
            {
                // draw arrow
                ChartObjects.DrawText("Buy Entry Point", "↑", index, v, VerticalAlignment.Bottom, HorizontalAlignment.Center, Colors.Green);
                // check cloud 1 and its timeframe's bar
                var c1o = ichimoku1marketSeries.Open.LastValue;
                if (CheckIchimoku1AndBar && c1o < c1M)
                {
                    Print("{0}'s latest bar open is {1:0.######}. But it is not over ☁1 (top: {2:0.######}). Entrying is canceled.", ichimoku1marketSeries.TimeFrame.ToString(), c1o, c1M);
                    return;
                }
                // check TD Combo's setup counting
                if (_tdCombo.CurrentSellSetupCount.LastValue >= CancelEntrySuThan)
                {
                    Print("Current sell setup count is {0}. Entrying is canceled.", _tdCombo.CurrentSellSetupCount.LastValue);
                    return;
                }
                ExecuteOrder(TradeType.Buy, slInPips, tpInPips);
            }
        }

        protected override void OnStop()
        {
            Positions.Opened -= OnPositionOpened;
            Positions.Closed -= OnPositionClosed;
        }

        private void OnTDComboCountdownFinished(TDCombo.State state)
        {
            if (!CloseWithAntiCountdown)
                return;
            var p = Position;
            if (p == null)
                return;
            if (state == TDCombo.State.BuySetupped && p.TradeType == TradeType.Sell)
                ClosePosition(p);
            else if (state == TDCombo.State.SellSetupped && p.TradeType == TradeType.Buy)
                ClosePosition(p);
        }

        private void OnTDComboSetupFinished(TDCombo.State state)
        {
            if (!CloseWithAntiSetup)
                return;
            var p = Position;
            if (p == null)
                return;
            if (state == TDCombo.State.BuySetupped && p.TradeType == TradeType.Sell)
                ClosePosition(p);
            else if (state == TDCombo.State.SellSetupped && p.TradeType == TradeType.Buy)
                ClosePosition(p);
        }

        #endregion

        #region Delegate Methods

        private void OnPositionOpened(PositionOpenedEventArgs args)
        {
            //            var p = args.Position;
        }

        private void OnPositionClosed(PositionClosedEventArgs args)
        {
            //            var p = args.Position;
        }

        #endregion

        #region Private Methods

        private string LabelPrefix
        {
            get { return string.Format("{0}:{1} ({2})", GetType().Name, MagicNumber, Symbol.Code); }
        }

        private Position Position
        {
            get { return Positions.FirstOrDefault(position => position.Label.StartsWith(LabelPrefix)); }
        }

        private void ExecuteOrder(TradeType tradeType, double stopLossInPips, double takeProfitInPips)
        {
            if (Position != null)
                return;
            if (!CheckRadar())
                return;

            var marginVolume = Account.FreeMargin * (AllocPercentage / 100.0);
            var maxLost = stopLossInPips * Symbol.PipValue * Symbol.LotSize;
            var quantity = marginVolume / maxLost + AllocLots;
            var volume = Symbol.QuantityToVolume(quantity);
            // lot -> volume
            var normalized = Symbol.NormalizeVolume(volume, RoundingMode.Down);
            var label = string.Format("{0} [{1}]", LabelPrefix, Time);

            if (takeProfitInPips > 0 && stopLossInPips > 0)
            {
                Print("Execute order (TP: {0:0.##}, SL: {1:0.##}, Volume: {2:n0})", takeProfitInPips, stopLossInPips, normalized);
                lastModified = Time;
                ExecuteMarketOrder(tradeType, Symbol, normalized, label, stopLossInPips, takeProfitInPips, MarketRangeInPips);
            }
            else
                Print("Failed to open new position! Cu'z calculated TP or SL is 0.");
        }

        private void UpdatePosition(Position position)
        {
            if (position == null)
                return;
            Print("Check the position needs to be updated...");
            var v = MarketSeries.Close.LastValue;
            var c2b = _ichimoku2.SenkouSpanB.LastValue;
            var c2a = _ichimoku2.SenkouSpanA.LastValue;
            var tp = Math.Abs(v - c2a) < Math.Abs(v - c2b) ? c2a : c2b;
            ModifyPosition(position, position.StopLoss, tp);
            Print("Position Modified!");
        }

        private bool CheckRadar()
        {
            if (_radar == null)
            {
                Print("SONAR is disabled. so not checked.");
                return true;
            }
            var result = (int)_radar.ShouldStopTrade.LastValue == 0;
            Print(result ? "No news recently. SONAR allows the trade!" : "There is/are/was/ware news recently. SONAR denies the trade.");
            return result;
        }

        #endregion
    }

    #region Enums

    public enum CurrencyCloudState
    {
        NotInAnyCloud,
        InCloud1,
        InCloud2,
        InCloud1And2,
        BetweenCloud1And2
    }

    public enum CloudsRelation
    {
        Cloud1Above2,
        Cloud2Above1,
        CloudsCross
    }

    #endregion
}
