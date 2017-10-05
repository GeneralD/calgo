/*
    ██        ▄▄▄▄                       ▄▄           ██
    ▀▀      ██▀▀▀▀█                      ██           ▀▀
  ████     ██▀        ▄████▄   ████▄██▄  ██▄███▄    ████
    ██     ██        ██▀  ▀██  ██ ██ ██  ██▀  ▀██     ██
    ██     ██▄       ██    ██  ██ ██ ██  ██    ██     ██
 ▄▄▄██▄▄▄   ██▄▄▄▄█  ▀██▄▄██▀  ██ ██ ██  ███▄▄██▀  ▄▄▄██▄▄▄
 ▀▀▀▀▀▀▀▀     ▀▀▀▀     ▀▀▀▀    ▀▀ ▀▀ ▀▀  ▀▀ ▀▀▀    ▀▀▀▀▀▀▀▀



 ▄▄▄▄▄▄▄    ▄▄▄▄▄      ▄▄▄▄  
 ██▀▀▀▀▀   █▀▀▀▀██▄   ██▀▀▀█ 
 ██▄▄▄▄          ██  ██ ▄▄▄  
 █▀▀▀▀██▄      ▄█▀   ███▀▀██▄
       ██    ▄█▀     ██    ██
 █▄▄▄▄██▀  ▄██▄▄▄▄▄  ▀██▄▄██▀
  ▀▀▀▀▀    ▀▀▀▀▀▀▀▀    ▀▀▀▀  



                 -- Copyright 2017 ZYXW --
 */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using cAlgo.API;
using cAlgo.Indicators;
using TDCombo = cAlgo.TDComboMkII4EA;
using Radar = cAlgo.DailyFxNews4EA;
using IchimokuKinkoHyo = cAlgo.MTFIchimokuKinkoHyo;

namespace cAlgo {
    [SuppressMessage("ReSharper", "InconsistentNaming")]
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
    public class iCombi5th5264th : Robot {
        #region Parameters

        #region Base Settings

        [Parameter("Base Settings", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space1 { get; set; }

        [Parameter("Simple Allocation (lots)", DefaultValue = 0, MinValue = 0, Step = 0.01)]
        public double AllocLots { get; set; }

        [Parameter("Risk Allocation (%)", DefaultValue = 10, MinValue = 0, MaxValue = 100, Step = 1)]
        public int AllocPercentage { get; set; }

        [Parameter("Allowed Slippage (pips)", DefaultValue = 1, MinValue = 1, MaxValue = 10, Step = 1)]
        public int AllowedSlippageInPips { get; set; }

        [Parameter("Max Position Count", DefaultValue = 1, MinValue = 1, MaxValue = 5, Step = 1)]
        public int MaxPositions { get; set; }

        [Parameter("Close When Reverse Signal", DefaultValue = true)]
        public bool CloseWhenReverseSignal { get; set; }

        [Parameter("K | CdTP = PipsATR * K", DefaultValue = 2, MinValue = .1, MaxValue = 10, Step = .1)]
        public double K1 { get; set; }

        [Parameter("R | CdSL = CdTP * R", DefaultValue = 1, MinValue = .5, MaxValue = 2, Step = .01)]
        public double R1 { get; set; }

        [Parameter("CdTP Min", DefaultValue = 10, MinValue = 1, MaxValue = 40, Step = .1)]
        public double CdTpMin { get; set; }

        [Parameter("K' | SuTP = SuBoxHeight * K'", DefaultValue = .37, MinValue = 0, MaxValue = 1, Step = .1)]
        public double K2 { get; set; }

        [Parameter("R' | SuSL = SuTP * R'", DefaultValue = 1, MinValue = 0.5, MaxValue = 2, Step = .01)]
        public double R2 { get; set; }

        [Parameter("SuTP Min", DefaultValue = 5, MinValue = 1, MaxValue = 20, Step = .1)]
        public double SuTpMin { get; set; }

        [Parameter("Consider Margin Of SuBox"), DefaultValue(true)]
        public bool ConsiderMarginOfSetupBox { get; set; }

        [Parameter("LIMIT BREAK", DefaultValue = false)]
        public bool SplitOverMaxLots { get; set; }

        #endregion

        #region DeMarker

        [Parameter("👴 DeMarker", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space2 { get; set; }

        [Parameter("👴Period", DefaultValue = 14, MinValue = 1, MaxValue = 50, Step = 1)]
        public int DeMarkerPeriod { get; set; }

        [Parameter("👴Min 📈", DefaultValue = 0.3d, MinValue = 0d, MaxValue = 1d, Step = 0.03d)]
        public double LongTradeDeMarkerMin { get; set; }

        [Parameter("👴Max 📈", DefaultValue = 0.4d, MinValue = 0d, MaxValue = 1d, Step = 0.03d)]
        public double LongTradeDeMarkerMax { get; set; }

        [Parameter("👴Min 📉", DefaultValue = 0.6d, MinValue = 0d, MaxValue = 1d, Step = 0.03d)]
        public double ShortTradeDeMarkerMin { get; set; }

        [Parameter("👴Max 📉", DefaultValue = 0.7d, MinValue = 0d, MaxValue = 1d, Step = 0.03d)]
        public double ShortTradeDeMarkerMax { get; set; }

        #endregion

        #region TD Combo

        [Parameter("↯ TD Combo", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space3 { get; set; }

        [Parameter("↯Su Opens Position 📈", DefaultValue = true)]
        public bool LongTradeWithSetup { get; set; }

        [Parameter("↯Cd Opens Position 📈", DefaultValue = true)]
        public bool LongTradeWithCountdown { get; set; }

        [Parameter("↯Su Opens Position 📉", DefaultValue = true)]
        public bool ShortTradeWithSetup { get; set; }

        [Parameter("↯Cd Opens Position 📉", DefaultValue = true)]
        public bool ShortTradeWithCountdown { get; set; }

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

        [Parameter("↯Check Intersection 📈", DefaultValue = 9, MinValue = 7, MaxValue = 11, Step = 1)]
        public int LongTradeTDComboIntersectionFrom { get; set; }

        [Parameter("↯Check Intersection 📉", DefaultValue = 9, MinValue = 7, MaxValue = 11, Step = 1)]
        public int ShortTradeTDComboIntersectionFrom { get; set; }

        #endregion

        #region PipsATR

        [Parameter("📊 PipsATR", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space4 { get; set; }

        [Parameter("📊Period", DefaultValue = 14, MinValue = 1, MaxValue = 50, Step = 1)]
        public int ATRPeriods { get; set; }

        [Parameter("📊MA Type", DefaultValue = MovingAverageType.Exponential)]
        public MovingAverageType ATRMAType { get; set; }

        [Parameter("📊Min (Su)", DefaultValue = 10, MinValue = 0, MaxValue = 100, Step = 0.5)]
        public double TradeOnSetupATRMin { get; set; }

        [Parameter("📊Max (Su)", DefaultValue = 40, MinValue = 0, MaxValue = 100, Step = 0.5)]
        public double TradeOnSetupATRMax { get; set; }

        [Parameter("📊Min (Cd)", DefaultValue = 20, MinValue = 0, MaxValue = 100, Step = 0.5)]
        public double TradeOnCountdownATRMin { get; set; }

        [Parameter("📊Man (Cd)", DefaultValue = 80, MinValue = 0, MaxValue = 100, Step = 0.5)]
        public double TradeOnCountdownATRMax { get; set; }

        #endregion

        #region Ichimoku

        [Parameter("☁ MTF Ichimoku", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space5 { get; set; }

        [Parameter("☁Active 📈", DefaultValue = true)]
        public bool LongTradeIchimokuActive { get; set; }

        [Parameter("☁Active 📉", DefaultValue = true)]
        public bool ShortTradeIchimokuActive { get; set; }

        [Parameter("☁TimeFrame", DefaultValue = "Hour2")]
        public TimeFrame IchimokuTimeFrame { get; set; }

        [Parameter("☁TenkanSen Periods", DefaultValue = 9, MinValue = 7, MaxValue = 11, Step = 1)]
        public int TenkanSenPeriods { get; set; }

        [Parameter("☁KijunSen Periods", DefaultValue = 26, MinValue = 23, MaxValue = 29, Step = 1)]
        public int KijunSenPeriods { get; set; }

        [Parameter("☁SenkoSpan2 Periods", DefaultValue = 52, MinValue = 48, MaxValue = 56, Step = 1)]
        public int SenkouSpanBPeriods { get; set; }

        #endregion

        #region Sudden Death

        [Parameter("💀 Sudden Death", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space6 { get; set; }

        [Parameter("💀ZigZag Deviation", DefaultValue = 5, MinValue = 1, MaxValue = 10, Step = 1)]
        public int ZigZagDeviation { get; set; }

        [Parameter("💀ZigZag Postponement", DefaultValue = 3, MinValue = 0, MaxValue = 7, Step = 1)]
        public int ZigZagPostponement { get; set; }

        #endregion

        #region SONAR

        [Parameter("🕸 SONAR", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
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

        #region Other

        [Parameter("Other", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space8 { get; set; }

        [Parameter("Instance Identifier", DefaultValue = 1000)]
        public int MagicNumber { get; set; }

        [Parameter("Comment", DefaultValue = "Opened by iCombi 5th-3rd")]
        public string Comment { get; set; }

        #endregion

        #region Optimization

        [Parameter("🔨Optimization", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space9 { get; set; }

        [Parameter("🔨Active Random Ranging", DefaultValue = false)]
        public bool EnableRandomOptimRanging { get; set; }

        [Parameter("🔨Range Start", DefaultValue = "2015-01-01")]
        public string OptimRangeStartDate { get; set; }

        [Parameter("🔨Range End", DefaultValue = "2016-12-31")]
        public string OptimRangeEndDate { get; set; }

        [Parameter("🔨Range Days", DefaultValue = 31, MinValue = 1, Step = 1)]
        public int OpimRangeDays { get; set; }

        #endregion

        #endregion

        private DeMarker demarker;
        private TDCombo tdCombo;
        private PipsATRIndicator atr;
        private ZigZag zigzag;
        private Radar radar;
        private IchimokuKinkoHyo ichimoku;
        private DateTime optimStartDate;
        private DateTime optimEndDate;

        #region Lifecycle Methods

        protected override void OnStart() {
            Positions.Opened += OnPositionOpened;
            Positions.Closed += OnPositionClosed;

            // init indicators
            demarker = Indicators.GetIndicator<DeMarker>(DeMarkerPeriod);
            tdCombo = Indicators.GetIndicator<TDCombo>
            (TDComboLongSetupLength, TDComboLongCountdownLength, TDComboVer2, Recycle, RecycleBasedOnRange,
                LongTerminationCount,
                TDComboShortSetupLength, TDComboShortCountdownLength, TDComboVer2, Recycle, RecycleBasedOnRange,
                ShortTerminationCount);
            atr = Indicators.GetIndicator<PipsATRIndicator>(TimeFrame, ATRPeriods, ATRMAType);
            zigzag = Indicators.GetIndicator<ZigZag>(MarketSeries.High, MarketSeries.Low, ZigZagDeviation);

            if (SonarEnabled)
                radar = Indicators.GetIndicator<Radar>(SonarSymbolFilter,
                    SonarPauseBeforeLowImportanceNews, SonarResumeAfterLowImportanceNews,
                    SonarPauseBeforeMediumImportanceNews, SonarResumeAfterMediumImportanceNews,
                    SonarPauseBeforeHighImportanceNews, SonarResumeAfterHighImportanceNews,
                    false);
            ichimoku = Indicators.GetIndicator<IchimokuKinkoHyo>
                (IchimokuTimeFrame, TenkanSenPeriods, KijunSenPeriods, SenkouSpanBPeriods);

            if (IsBacktesting && EnableRandomOptimRanging) {
                var startDate = DateTime.Parse(OptimRangeStartDate);
                var endDate = DateTime.Parse(OptimRangeEndDate).AddDays(1).AddSeconds(-1); // 23:59:59
                optimStartDate = RandomGen.Gen.Random.Time.Dates(startDate, endDate.AddDays(-OpimRangeDays))();
                optimEndDate = optimStartDate.AddDays(OpimRangeDays);
            }
        }

        protected override void OnTick() {
            if (IsBacktesting && EnableRandomOptimRanging) {
                if (optimStartDate > Time) return;
                if (Time > optimEndDate) Stop();
            }

            if (ZigZagPostponement > 0) SuddenDeathPositions(ManagedPositions);
        }

        protected override void OnBar() {
            if (EnableRandomOptimRanging && IsBacktesting) {
                if (optimStartDate > Time || Time > optimEndDate) return;
            }

            var index = MarketSeries.Close.Count - 1;

            var comboState = tdCombo.Signal.ComboState(index - 1);
            switch (comboState) {
                case TDCombo.ComboStates.BuySetupFinalNumber:
                    OnTDComboSetupFinished(index, TDCombo.State.BuySetupped);
                    break;
                case TDCombo.ComboStates.SellSetupFinalNumber:
                    OnTDComboSetupFinished(index, TDCombo.State.SellSetupped);
                    break;
                case TDCombo.ComboStates.BuyCountdownFinalNumber:
                    OnTDComboCountdownFinished(index, TDCombo.State.BuySetupped);
                    break;
                case TDCombo.ComboStates.SellCountdownFinalNumber:
                    OnTDComboCountdownFinished(index, TDCombo.State.SellSetupped);
                    break;
            }
        }

        protected override void OnStop() {
            Positions.Opened -= OnPositionOpened;
            Positions.Closed -= OnPositionClosed;
        }

        #endregion

        #region Delegate Methods

        private void OnPositionOpened(PositionOpenedEventArgs args) {
//            var p = args.Position;
        }

        private void OnPositionClosed(PositionClosedEventArgs args) {
//            var p = args.Position;
        }

        #endregion

        #region TDCombo

        private void OnTDComboSetupFinished(int index, TDCombo.State state) {
            if (CloseWhenReverseSignal) ClosePositions(state);
            if (!CheckRadar()) return;
            switch (state) {
                case TDCombo.State.BuySetupped:
                    if (LongTradeWithSetup &&
                        CheckIntersection(index, state) &&
                        CheckDeMarker(state) &&
                        CheckIchimoku(state) &&
                        CheckATR(true))
                        ExecuteOrder(TradeType.Buy, true);
                    break;
                case TDCombo.State.SellSetupped:
                    if (ShortTradeWithSetup &&
                        CheckIntersection(index, state) &&
                        CheckDeMarker(state) &&
                        CheckIchimoku(state) &&
                        CheckATR(true))
                        ExecuteOrder(TradeType.Sell, true);
                    break;
            }
        }

        private void OnTDComboCountdownFinished(int index, TDCombo.State state) {
            if (CloseWhenReverseSignal) ClosePositions(state);
            if (!CheckRadar()) return;

            switch (state) {
                case TDCombo.State.BuySetupped:
                    if (LongTradeWithCountdown &&
                        CheckDeMarker(state) &&
                        CheckIchimoku(state) &&
                        CheckATR(false))
                        ExecuteOrder(TradeType.Buy, false);
                    break;
                case TDCombo.State.SellSetupped:
                    if (ShortTradeWithCountdown &&
                        CheckDeMarker(state) &&
                        CheckIchimoku(state) &&
                        CheckATR(false))
                        ExecuteOrder(TradeType.Sell, false);
                    break;
            }
        }

        #endregion

        #region Private Methods

        #region Opening Positions

        /// <summary>
        /// Executes an order.
        /// </summary>
        /// <param name="tradeType"></param>
        /// <param name="isSetup"></param>
        private void ExecuteOrder(TradeType tradeType, bool isSetup) {
            var pos = ManagedPositions;
            if (pos.Count() >= MaxPositions) {
                Print("Position count has already reached for max. Executing order is canceled.");
                return;
            }

            var state = tradeType == TradeType.Buy ? TDCombo.State.BuySetupped : TDCombo.State.SellSetupped;
            var marginVolume = Account.FreeMargin * (AllocPercentage / 100d);
            var maxLost = StopLossInPips(isSetup, state) * Symbol.PipValue * Symbol.LotSize;
            var quantity = marginVolume / maxLost + AllocLots;
            var volume = Symbol.QuantityToVolume(quantity); // lot -> volume
            var label = string.Format("{0} [{1}]", LabelPrefix, Time);
            var tp = TakeProfitInPips(isSetup, state);
            var sl = StopLossInPips(isSetup, state);

            Print("TP: {0}, SL: {1}", tp, sl);
            if (tp > 0 && sl > 0) ExecuteOrder(tradeType, volume, label, sl, tp);
            else Print("Excecuting order is canceled.");
        }

        /// <summary>
        /// Executes order.
        /// </summary>
        /// <param name="tradeType"></param>
        /// <param name="volume"></param>
        /// <param name="label"></param>
        /// <param name="sl"></param>
        /// <param name="tp"></param>
        private void ExecuteOrder(TradeType tradeType, long volume, string label, double sl, double tp) {
            long normalized;
            if (SplitOverMaxLots && volume > Symbol.VolumeMax) {
                ExecuteOrder(tradeType, volume - Symbol.VolumeMax, label, sl, tp);
                normalized = Symbol.VolumeMax;
            } else {
                normalized = Symbol.NormalizeVolume(volume, RoundingMode.Down);
            }

            ExecuteMarketOrder(tradeType, Symbol, normalized, label, sl, tp, AllowedSlippageInPips, Comment);
        }

        #endregion

        private string LabelPrefix {
            get { return string.Format("{0}:{1} ({2})", GetType().Name, MagicNumber, Symbol.Code); }
        }

        #region Managing Positions

        private IEnumerable<Position> ManagedPositions {
            get {
                var labelStart = LabelPrefix;
                // 'Positions' has values will not be updated. however, 'Account.Positions' looks good.
                return Account.Positions.Where(p => p.Label.StartsWith(labelStart));
            }
        }

        private void ClosePositions(TDCombo.State state) {
            switch (state) {
                case TDCombo.State.BuySetupped: {
                    var c = ManagedPositions.Where(p => p.TradeType == TradeType.Sell)
                        .Count(p => ClosePosition(p).IsSuccessful);
                    Print("Close " + c + " Sell Positions.");
                    break;
                }
                case TDCombo.State.SellSetupped: {
                    var c = ManagedPositions.Where(p => p.TradeType == TradeType.Buy)
                        .Count(p => ClosePosition(p).IsSuccessful);
                    Print("Close " + c + " Buy Positions.");
                    break;
                }
            }
        }

        private void SuddenDeathPositions(IEnumerable<Position> positions) {
            positions.ToList().ForEach(p => {
                var entryIndexAgo = -1;
                var openTime = zigzag.MarketSeries.OpenTime;
                var openCount = zigzag.MarketSeries.Open.Count;
                for (var i = 0; i < openCount && p.EntryTime < openTime.Last(i); i++) entryIndexAgo = i;
                if (entryIndexAgo < 0) return;
                var vertexPrices = 0.Range(entryIndexAgo)
                    .Select(i => entryIndexAgo - i)
                    .Select(i => zigzag.Value.Last(i))
                    .Where(d => !double.IsNaN(d)).ToList();
                if (vertexPrices.Count < 2) return;
                var zigzagFirstUp = vertexPrices.ElementAt(0) < vertexPrices.ElementAt(1);
                var shift = p.TradeType == TradeType.Buy ^ zigzagFirstUp;
                var forceCloseVertexCount = ZigZagPostponement * 2;
                if (shift) forceCloseVertexCount--;

                if (vertexPrices.Count < forceCloseVertexCount) return;
//                Print("One of existing position spent zigzag's vertexes({0}).",
//                    vertexPrices.Select(d => d.ToString("F6")).Aggregate((l, r) => string.Format("{0}, {1}", l, r)));

                if (p.GrossProfit < 0) return;
                ClosePosition(p);
                Print("Closing the position.");
            });
        }

        #endregion

        private double TakeProfitInPips(bool isSetup, TDCombo.State state) {
            if (!isSetup) {
                var cdTpValue = K1 * atr.Result.LastValue; // when countdown
                if (cdTpValue >= CdTpMin) return cdTpValue;
                Print("Calcurated TP size in pips is {0:0.##}. It's too small.", cdTpValue);
                return CdTpMin;
            }

            // setupbox values
            var length = state == TDCombo.State.BuySetupped ? tdCombo.BuySetupCount : tdCombo.SellSetupCount;
            var highest = 1.RangeTo(length).Max(i => MarketSeries.High.Last(i));
            var lowest = 1.RangeTo(length).Min(i => MarketSeries.Low.Last(i));
            var height = highest - lowest;

            // calcurate margin of setup-box and current
            var margin = 0d;
            if (ConsiderMarginOfSetupBox) {
                var current = MarketSeries.Open.LastValue;
                switch (state) {
                    case TDCombo.State.BuySetupped:
                        margin = current - lowest;
                        margin = Math.Max(margin, 0);
                        Print("Current - SetupBoxLowest = {0:0.#####} - {1:0.#####} = {2:0.#####}.",
                            current, lowest, margin);
                        break;
                    case TDCombo.State.SellSetupped:
                        margin = highest - current;
                        margin = Math.Max(margin, 0);
                        Print("SetupBoxHighest - Current = {0:0.#####} - {1:0.#####} = {2:0.#####}.",
                            highest, current, margin);
                        break;
                }
            }

            // calcurate TP
            var heightInPips = height / Symbol.PipSize;
            var marginInPips = margin / Symbol.PipSize;
            if (marginInPips >= 0) Print("SetupBox Margin in pips is {0:0.##} pips.", marginInPips);
            var suTpValue = heightInPips * K2 - marginInPips;
            if (suTpValue >= SuTpMin) return suTpValue;

            Print("Differrence of setupbox top (or bottom) and current is too large. " +
                  "So calcurated TP is less than {0:0.##}!.", marginInPips);
            return SuTpMin;
        }

        private double StopLossInPips(bool isSetup, TDCombo.State state) {
            var tp = TakeProfitInPips(isSetup, state);
            if (isSetup) return tp * R2;
            return tp * R1;
        }

        /// <summary>
        /// Check current market with TDCombo intersection.
        /// </summary>
        /// <param name="index">latest market index</param>
        /// <param name="state">setup state</param>
        /// <returns>Passed</returns>
        private bool CheckIntersection(int index, TDCombo.State state) {
            var checkTo = index;
            var setupCount = state == TDCombo.State.BuySetupped ? tdCombo.BuySetupCount : tdCombo.SellSetupCount;
            var setup0 = index - setupCount;

            bool result;

            switch (state) {
                case TDCombo.State.BuySetupped: {
                    var checkFrom = setup0 + LongTradeTDComboIntersectionFrom;
                    result = setupCount < 4 ||
                             checkFrom.RangeTo(checkTo).All(i => MarketSeries.Low[i - 3] > MarketSeries.Close[i]);
                }
                    break;
                case TDCombo.State.SellSetupped: {
                    var checkFrom = setup0 + ShortTradeTDComboIntersectionFrom;
                    result = setupCount < 4 ||
                             checkFrom.RangeTo(checkTo).All(i => MarketSeries.High[i - 3] < MarketSeries.Close[i]);
                }
                    break;
                default:
                    result = false;
                    break;
            }

            Print("TDCombo Check Setup: result is '{0}'", result ? "passed" : "blocked");

            return result;
        }

        /// <summary>
        /// Check current market with DeMarker.
        /// </summary>
        /// <param name="state">setup state</param>
        /// <returns>Passed</returns>
        private bool CheckDeMarker(TDCombo.State state) {
            var result = true;
            var v = demarker.Result.Last(1);
            switch (state) {
                case TDCombo.State.BuySetupped:
                    result = LongTradeDeMarkerMin <= v && v <= LongTradeDeMarkerMax;
                    break;
                case TDCombo.State.SellSetupped:
                    result = ShortTradeDeMarkerMin <= v && v <= ShortTradeDeMarkerMax;
                    break;
            }

            Print(
                "DeMarker: trade type is {0}, value is {1:0.###}, filter range is [{2:0.##}, {3:0.##}], result is '{4}'",
                state == TDCombo.State.BuySetupped ? "Long" : "Short", v,
                state == TDCombo.State.BuySetupped ? LongTradeDeMarkerMin : ShortTradeDeMarkerMin,
                state == TDCombo.State.BuySetupped ? LongTradeDeMarkerMax : ShortTradeDeMarkerMax,
                result ? "passed" : "blocked");

            return result;
        }

        /// <summary>
        /// Check current market with ATR.
        /// </summary>
        /// <param name="isSetup"></param>
        /// <returns>Passed</returns>
        private bool CheckATR(bool isSetup) {
            if (isSetup) {
                if (TradeOnSetupATRMin <= atr.Result.LastValue && atr.Result.LastValue <= TradeOnSetupATRMax)
                    return true;
                Print("ATR Check Setup: result is blocked. (atr: {0}, range: [{1}, {2}])",
                    atr.Result.LastValue, TradeOnSetupATRMin, TradeOnSetupATRMax);
                return false;
            }

            if (TradeOnCountdownATRMin <= atr.Result.LastValue && atr.Result.LastValue <= TradeOnCountdownATRMax)
                return true;
            Print("ATR Check Countdown: result is blocked. (atr: {0}, range: [{1}, {2}])",
                atr.Result.LastValue, TradeOnCountdownATRMin, TradeOnCountdownATRMax);
            return false;
        }

        private bool CheckRadar() {
            if (
                radar == null) {
                Print("SONAR is disabled. so not checked.");
                return true;
            }
            var result = (int) radar.ShouldStopTrade.LastValue == 0;
            Print(result
                ? "No news recently. SONAR allows the trade!"
                : "There is/are/was/ware news recently. SONAR denies the trade.");
            return result;
        }

        /// <summary>
        /// Check current market with IchimokuKikoHyo.
        /// </summary>
        /// <param name="state">setup state</param>
        /// <returns></returns>
        private bool CheckIchimoku(TDCombo.State state) {
            var result = true;
            var open = MarketSeries.Open.Last(1);
            var a = ichimoku.SenkouSpanA.Last(1);
            var b = ichimoku.SenkouSpanB.Last(1);
            switch (state) {
                case TDCombo.State.BuySetupped:
                    // in the cloud or under the cloud?
                    result = !LongTradeIchimokuActive || open >= a || open >= b;
                    break;
                case TDCombo.State.SellSetupped:
                    // in the cloud or over the cloud?
                    result = !ShortTradeIchimokuActive || open <= a || open <= b;
                    break;
            }

            Print(
                "Ichimoku: SenkoSpan1 is {0:0.#####},  SenkoSpan2 is {1:0.#####} MarketSeries.Open is {2:0.#####}, result is '{3}'",
                a, b, open, result ? "passed" : "blocked");

            return result;
        }

        #endregion
    }
}