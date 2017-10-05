/*
    ██        ▄▄▄▄                       ▄▄           ██
    ▀▀      ██▀▀▀▀█                      ██           ▀▀
  ████     ██▀        ▄████▄   ████▄██▄  ██▄███▄    ████
    ██     ██        ██▀  ▀██  ██ ██ ██  ██▀  ▀██     ██
    ██     ██▄       ██    ██  ██ ██ ██  ██    ██     ██
 ▄▄▄██▄▄▄   ██▄▄▄▄█  ▀██▄▄██▀  ██ ██ ██  ███▄▄██▀  ▄▄▄██▄▄▄
 ▀▀▀▀▀▀▀▀     ▀▀▀▀     ▀▀▀▀    ▀▀ ▀▀ ▀▀  ▀▀ ▀▀▀    ▀▀▀▀▀▀▀▀



   ▄▄▄▄     ▄▄▄▄▄        ▄▄▄
  ██▀▀▀█   █▀▀▀▀██▄     ▄███
 ██ ▄▄▄         ▄██    █▀ ██
 ███▀▀██▄    █████   ▄█▀  ██
 ██    ██       ▀██  ████████
 ▀██▄▄██▀  █▄▄▄▄██▀       ██
   ▀▀▀▀     ▀▀▀▀▀         ▀▀



                 -- Copyright 2016 ZYXW --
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
    public class iCombi6th : Robot {
        private PipsATRIndicator atr;
        private int chanceRemain;

        private TDComboMkII4EA.ComboStates chanceState = TDComboMkII4EA.ComboStates.Unknown;

        private DeMarker demarker;
        private IchimokuKinkoHyo ichimoku;
        private Radar radar;
        private TDCombo tdCombo;
        private TDMovingAverage tdma;
        private ZigZag zigzag;

        private int lastIndex;

        #region Parameters

        #region Market Stages

        [Parameter("======== Market Stages ========", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space0 { get; set; }

        [Parameter("Local Time (UTC±)", DefaultValue = 9, MinValue = -24, MaxValue = 24, Step = 1)]
        public int LocalTimeDiff { get; set; }

        [Parameter("Begin Trading (h)", DefaultValue = 0, MinValue = 0, MaxValue = 23, Step = 1)]
        public int StartTime { get; set; }

        [Parameter("End Trading (h)", DefaultValue = 8, MinValue = 0, MaxValue = 23, Step = 1)]
        public int EndTime { get; set; }

        #endregion

        #region Base Setting

        [Parameter("======== Base Settings ========", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space1 { get; set; }

        [Parameter("Simple Allocation (lots)", DefaultValue = 0.3, MinValue = 0, Step = 0.01)]
        public double AllocLots { get; set; }

        [Parameter("Risk Allocation (%)", DefaultValue = 3, MinValue = 0, MaxValue = 100, Step = 1)]
        public int AllocPercentage { get; set; }

        [Parameter("Allowed Slippage (pips)", DefaultValue = 4, MinValue = 1, MaxValue = 20, Step = 1)]
        public int AllowedSlippageInPips { get; set; }

        [Parameter("Max Position Count", DefaultValue = 1, MinValue = 1, MaxValue = 10, Step = 1)]
        public int MaxPositions { get; set; }

        [Parameter("Swap Positions", DefaultValue = false)]
        public bool SwapPositions { get; set; }

        [Parameter("K | CdTP = PipsATR * K", DefaultValue = 2, MinValue = 0, MaxValue = 10, Step = .1)]
        public double Var1 { get; set; }

        [Parameter("R | CdSL = CdTP * R", DefaultValue = 1, MinValue = 0, MaxValue = 2, Step = .01)]
        public double Var2 { get; set; }

        [Parameter("K' | SuTP = SuBoxHeight * K'", DefaultValue = .5, MinValue = 0, MaxValue = 2, Step = .1)]
        public double Var3 { get; set; }

        [Parameter("R' | SuSL = SuTP * R'", DefaultValue = 1, MinValue = 0, MaxValue = 2, Step = .01)]
        public double Var4 { get; set; }

        [Parameter("LIMIT BREAK", DefaultValue = false)]
        public bool SplitOverMaxLots { get; set; }

        #endregion

        #region Trading Menus

        [Parameter("======== Trading Menus ========", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space2 { get; set; }

        [Parameter("LongTrade With TDCombo Setup", DefaultValue = true)]
        public bool LongTradeWithSetup { get; set; }

        [Parameter("LongTrade With TDCombo Countdown", DefaultValue = true)]
        public bool LongTradeWithCountdown { get; set; }

        [Parameter("ShortTrade With TDCombo Setup", DefaultValue = true)]
        public bool ShortTradeWithSetup { get; set; }

        [Parameter("ShortTrade With TDCombo Countdown", DefaultValue = true)]
        public bool ShortTradeWithCountdown { get; set; }

        #endregion

        #region Trading Conditions

        [Parameter("======== Trading Conditions ========", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space3 { get; set; }

        [Parameter("DeMarker: Min (LongTrade)", DefaultValue = 0.3d, MinValue = 0d, MaxValue = 1d, Step = 0.01d)]
        public double LongTradeDeMarkerMin { get; set; }

        [Parameter("DeMarker: Max (LongTrade)", DefaultValue = 0.4d, MinValue = 0d, MaxValue = 1d, Step = 0.01d)]
        public double LongTradeDeMarkerMax { get; set; }

        [Parameter("DeMarker: Min (ShortTrade)", DefaultValue = 0.6d, MinValue = 0d, MaxValue = 1d, Step = 0.01d)]
        public double ShortTradeDeMarkerMin { get; set; }

        [Parameter("DeMarker: Max (ShortTrade)", DefaultValue = 0.7d, MinValue = 0d, MaxValue = 1d, Step = 0.01d)]
        public double ShortTradeDeMarkerMax { get; set; }

        [Parameter("一目均衡表: Active", DefaultValue = true)]
        public bool IchimokuActive { get; set; }

        [Parameter("TDCombo: Intersection From", DefaultValue = 9, MinValue = 4, MaxValue = 21, Step = 1)]
        public int TDComboIntersectionFrom { get; set; }

        [Parameter("TDMA: Active", DefaultValue = true)]
        public bool TDMAActive { get; set; }

        [Parameter("PipsATR: Min (Setup)", DefaultValue = 10, MinValue = 0, MaxValue = 1000, Step = 0.1)]
        public double TradeOnSetupATRMin { get; set; }

        [Parameter("PipsATR: Min (Countdown)", DefaultValue = 20, MinValue = 0, MaxValue = 1000, Step = 0.1)]
        public double TradeOnCountdownATRMin { get; set; }

        [Parameter("Chance Kept Count", DefaultValue = 1, MinValue = 1, MaxValue = 10, Step = 1)]
        public int ChanceKeptBarCount { get; set; }

        [Parameter("TDMA: Margin", DefaultValue = 2, MinValue = 0, MaxValue = 100, Step = .1)]
        public double TDMAOverMargin { get; set; }

        #endregion

        #region Algorithm Options

        [Parameter("======== Algorithm Options ========", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space4 { get; set; }

        [Parameter("DeMarker: Period", DefaultValue = 14, MinValue = 1, MaxValue = 50, Step = 1)]
        public int DeMarkerPeriod { get; set; }

        [Parameter("一目均衡表: TimeFrame", DefaultValue = "Hour2")]
        public TimeFrame IchimokuTimeFrame { get; set; }

        [Parameter("一目均衡表: 転換線 Periods", DefaultValue = 9, MinValue = 1, MaxValue = 30, Step = 1)]
        public int TenkanSenPeriods { get; set; }

        [Parameter("一目均衡表: 基準線 Periods", DefaultValue = 26, MinValue = 1, MaxValue = 60, Step = 1)]
        public int KijunSenPeriods { get; set; }

        [Parameter("一目均衡表: 先行スパン2 Periods", DefaultValue = 52, MinValue = 1, MaxValue = 120, Step = 1)]
        public int SenkouSpanBPeriods { get; set; }

        [Parameter("TDCombo: Setup Length", DefaultValue = 9, MinValue = 1, MaxValue = 20, Step = 1)]
        public int TDComboSetupLength { get; set; }

        [Parameter("TDCombo: Countdown Length", DefaultValue = 13, MinValue = 1, MaxValue = 30, Step = 1)]
        public int TDComboCountdownLength { get; set; }

        [Parameter("TDCombo: Use Version 2", DefaultValue = true)]
        public bool TDComboVer2 { get; set; }

        [Parameter("TDCombo: Recycle", DefaultValue = true)]
        public bool Recycle { get; set; }

        [Parameter("TDCombo: Recycle Based On Range", DefaultValue = true)]
        public bool RecycleBasedOnRange { get; set; }

        [Parameter("TD Combo: Termination Count", DefaultValue = true)]
        public bool TerminationCount { get; set; }

        [Parameter("TDMA: High-Low Periods", DefaultValue = 13, MinValue = 6, MaxValue = 20, Step = 1)]
        public int HighsLowsPeriods { get; set; }

        [Parameter("TDMA: Allowed Gap Periods", DefaultValue = 3, MinValue = 1, MaxValue = 6, Step = 1)]
        public int AllowedGapPeriods { get; set; }

        [Parameter("TDMA: Periods", DefaultValue = 5, MinValue = 1, MaxValue = 10, Step = 1)]
        public int AveragesPeriods { get; set; }

        [Parameter("PipsATR: Period", DefaultValue = 14, MinValue = 1, Step = 1)]
        public int ATRPeriods { get; set; }

        [Parameter("PipsATR: MA Type", DefaultValue = MovingAverageType.Exponential)]
        public MovingAverageType ATRMAType { get; set; }

        #endregion

        #region Sudden Death

        [Parameter("======== 💀 Sudden Death ========", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space4A { get; set; }

        [Parameter("💀 ZigZag Deviation", DefaultValue = 5, MinValue = 1, MaxValue = 25, Step = 1)]
        public int ZigZagDeviation { get; set; }

        [Parameter("💀 ZigZag Postponement", DefaultValue = 3, MinValue = 0, MaxValue = 10)]
        public int ZigZagPostponement { get; set; }

        #endregion

        #region SONAR

        [Parameter("======= 🕸 SONAR =======", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space7 { get; set; }

        [Parameter("🕸 Enabled", DefaultValue = true)]
        public bool SonarEnabled { get; set; }

        [Parameter("🕸 Target Symbol Only", DefaultValue = true)]
        public bool SonarSymbolFilter { get; set; }

        [Parameter("🕸 Pause Before Low (min)", DefaultValue = 0, MinValue = 0, MaxValue = 60*3, Step = 5)]
        public double SonarPauseBeforeLowImportanceNews { get; set; }

        [Parameter("🕸 Resume After Low (min)", DefaultValue = 0, MinValue = 0, MaxValue = 60*3, Step = 5)]
        public double SonarResumeAfterLowImportanceNews { get; set; }

        [Parameter("🕸 Pause Before Medium (min)", DefaultValue = 0, MinValue = 0, MaxValue = 60*6, Step = 5)]
        public double SonarPauseBeforeMediumImportanceNews { get; set; }

        [Parameter("🕸 Resume After Medium (min)", DefaultValue = 0, MinValue = 0, MaxValue = 60*6, Step = 5)]
        public double SonarResumeAfterMediumImportanceNews { get; set; }

        [Parameter("🕸 Pause Before High (min)", DefaultValue = 30, MinValue = 0, MaxValue = 60*12, Step = 5)]
        public double SonarPauseBeforeHighImportanceNews { get; set; }

        [Parameter("🕸 Resume After High (min)", DefaultValue = 30, MinValue = 0, MaxValue = 60*12, Step = 5)]
        public double SonarResumeAfterHighImportanceNews { get; set; }

        #endregion

        #region META

        [Parameter("======= META =======", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space8 { get; set; }

        [Parameter("Instance Identifier", DefaultValue = "1")]
        public string MagicNumber { get; set; }

        [Parameter("Comment", DefaultValue = "Opened by iCombi")]
        public string Comment { get; set; }

        #endregion

        #endregion

        #region Lifecycle Methods

        protected override void OnStart() {
            Positions.Opened += OnPositionOpened;
            Positions.Closed += OnPositionClosed;

            // init indicators
            demarker = Indicators.GetIndicator<DeMarker>(DeMarkerPeriod);
            tdCombo = Indicators.GetIndicator<TDCombo>
                (TDComboSetupLength, TDComboCountdownLength, TDComboVer2, Recycle, RecycleBasedOnRange, TerminationCount,
                    TDComboSetupLength, TDComboCountdownLength, TDComboVer2, Recycle, RecycleBasedOnRange,
                    TerminationCount);
            tdma = Indicators.GetIndicator<TDMovingAverage>(HighsLowsPeriods, AllowedGapPeriods, AveragesPeriods);
            ichimoku = Indicators.GetIndicator<IchimokuKinkoHyo>
                (IchimokuTimeFrame, TenkanSenPeriods, KijunSenPeriods, SenkouSpanBPeriods);
            atr = Indicators.GetIndicator<PipsATRIndicator>(TimeFrame, ATRPeriods, ATRMAType);
            zigzag = Indicators.GetIndicator<ZigZag>(MarketSeries.High, MarketSeries.Low, ZigZagDeviation);
            if (SonarEnabled)
                radar = Indicators.GetIndicator<Radar>(SonarSymbolFilter,
                    SonarPauseBeforeLowImportanceNews, SonarResumeAfterLowImportanceNews,
                    SonarPauseBeforeMediumImportanceNews, SonarResumeAfterMediumImportanceNews,
                    SonarPauseBeforeHighImportanceNews, SonarResumeAfterHighImportanceNews,
                    false);
        }

        protected override void OnTick() {
            if (ZigZagPostponement > 0) SuddenDeathPositions(ManagedPositions);

            var ordered = false;

            if (chanceRemain > 0) {
                switch (chanceState) {
                    case TDComboMkII4EA.ComboStates.BuySetupFinalNumber:
                        ordered = OnTDComboSetupFinished(lastIndex, TDComboMkII4EA.State.BuySetupped);
                        break;
                    case TDComboMkII4EA.ComboStates.SellSetupFinalNumber:
                        ordered = OnTDComboSetupFinished(lastIndex, TDComboMkII4EA.State.SellSetupped);
                        break;
                    case TDComboMkII4EA.ComboStates.BuyCountdownFinalNumber:
                        ordered = OnTDComboCountdownFinished(lastIndex, TDComboMkII4EA.State.BuySetupped);
                        break;
                    case TDComboMkII4EA.ComboStates.SellCountdownFinalNumber:
                        ordered = OnTDComboCountdownFinished(lastIndex, TDComboMkII4EA.State.SellSetupped);
                        break;
                }
            }

            if (ordered) chanceState = TDComboMkII4EA.ComboStates.None;
        }

        protected override void OnBar() {
            lastIndex = MarketSeries.Close.Count - 1;

            var comboState = tdCombo.Signal.ComboState(lastIndex - 1);
            if (comboState != TDComboMkII4EA.ComboStates.None && comboState != TDComboMkII4EA.ComboStates.Unknown) {
                chanceState = comboState;
                chanceRemain = ChanceKeptBarCount;
            }

            if (chanceRemain > 0) chanceRemain--;
        }

        protected override void OnStop() {
            Positions.Opened -= OnPositionOpened;
            Positions.Closed -= OnPositionClosed;
        }

        #endregion

        #region Delegate Methods

        private void OnPositionOpened(PositionOpenedEventArgs args) {
            //			var p = args.Position;
        }

        private void OnPositionClosed(PositionClosedEventArgs args) {
            //			var p = args.Position;
        }

        #endregion

        #region TDCombo

        private bool OnTDComboSetupFinished(int index, TDComboMkII4EA.State state) {
            if (!CheckRadar()) return false;
            switch (state) {
                case TDComboMkII4EA.State.BuySetupped:
                    if (LongTradeWithSetup && CheckTDMA(state) && CheckIntersection(index, state) &&
                        CheckDeMarker(state)
                        && CheckIchimoku(state) && CheckATR(true)) ExecuteOrder(TradeType.Buy, true);
                    return true;
                case TDComboMkII4EA.State.SellSetupped:
                    if (ShortTradeWithSetup && CheckTDMA(state) && CheckIntersection(index, state) &&
                        CheckDeMarker(state)
                        && CheckIchimoku(state) && CheckATR(true)) ExecuteOrder(TradeType.Sell, true);
                    return true;
            }
            return false;
        }

        // ReSharper disable once UnusedParameter.Local

        private bool OnTDComboCountdownFinished(int index, TDComboMkII4EA.State state) {
            if (!CheckRadar()) return false;

            switch (state) {
                case TDComboMkII4EA.State.BuySetupped:
                    if (LongTradeWithCountdown && CheckTDMA(state) && CheckDeMarker(state) && CheckATR(false)) ExecuteOrder(TradeType.Buy, false);
                    return true;
                case TDComboMkII4EA.State.SellSetupped:
                    if (ShortTradeWithCountdown && CheckTDMA(state) && CheckDeMarker(state) && CheckATR(false)) ExecuteOrder(TradeType.Sell, false);
                    return true;
            }
            return false;
        }

        #endregion

        #region Private Methods

        #region Opening Positions

        /// <summary>
        ///     Executes an order.
        /// </summary>
        /// <param name="tradeType"></param>
        /// <param name="isSetup"></param>
        private void ExecuteOrder(TradeType tradeType, bool isSetup) {
            if (!IsTradingAllowed) return;

            var pos = ManagedPositions;
            if (pos.Count() >= MaxPositions) {
                var culled = SwapPositions && CullPositions(pos, tradeType);
                if (!culled) {
                    Print("Position count has already reached for max. Executing order is canceled.");
                    return;
                }
            }

            var marginVolume = Account.FreeMargin*(AllocPercentage/100d);
            var maxLost = StopLossInPips(isSetup)*Symbol.PipValue*Symbol.LotSize;
            var quantity = marginVolume/maxLost + AllocLots;
            var volume = Symbol.QuantityToVolume(quantity); // lot -> volume
            var label = string.Format("{0} [{1}]", LabelPrefix, Time);
            ExecuteOrder(tradeType, volume, label, isSetup);
            Print("TP: {0}, SL: {1}", TakeProfitInPips(isSetup), StopLossInPips(isSetup));
        }

        /// <summary>
        ///     Executes order.
        /// </summary>
        /// <param name="tradeType"></param>
        /// <param name="volume"></param>
        /// <param name="label"></param>
        /// <param name="isSetup"></param>
        private void ExecuteOrder(TradeType tradeType, long volume, string label, bool isSetup) {
            long normalized;
            if (SplitOverMaxLots && volume > Symbol.VolumeMax) {
                ExecuteOrder(tradeType, volume - Symbol.VolumeMax, label, isSetup);
                normalized = Symbol.VolumeMax;
            }
            else {
                normalized = Symbol.NormalizeVolume(volume, RoundingMode.Down);
            }

            ExecuteMarketOrder(tradeType, Symbol, normalized, label,
                StopLossInPips(isSetup), TakeProfitInPips(isSetup), AllowedSlippageInPips, Comment);
        }

        private bool IsTradingAllowed {
            get {
                var hour = (Time.Hour + LocalTimeDiff + 24)%24;
                return (StartTime < EndTime && StartTime <= hour && hour < EndTime)
                       || (EndTime < StartTime && (StartTime <= hour || hour < EndTime));
            }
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

        private bool CullPositions(IEnumerable<Position> positions, TradeType newTradeType) {
            var ordered = positions.OrderByDescending(p => p.GrossProfit);
            var mp = ordered.FirstOrDefault(p => p.TradeType != newTradeType) ?? ordered.FirstOrDefault();

            if (mp != null) {
                ClosePosition(mp);
                Print("Close a position with gross profit=" + mp.GrossProfit);
                return true;
            }
            Print("No position to close.");
            return false;
        }

        private void SuddenDeathPositions(IEnumerable<Position> positions) {
            positions.ToList().ForEach(p => {
                var entryIndexAgo = -1;
                for (var i = 0;
                    i < zigzag.MarketSeries.Open.Count && p.EntryTime < zigzag.MarketSeries.OpenTime.Last(i);
                    i++) entryIndexAgo = i;
                if (entryIndexAgo < 0) return;
                var vertexPrices = 0.Range(entryIndexAgo)
                    .Select(i => entryIndexAgo - i)
                    .Select(i => zigzag.Value.Last(i))
                    .Where(d => !double.IsNaN(d));
                if (vertexPrices.Count() >= 2) {
                    var zigzagFirstUp = vertexPrices.ElementAt(0) < vertexPrices.ElementAt(1);
                    var shift = p.TradeType == TradeType.Buy ^ zigzagFirstUp;
                    var forceCloseVertexCount = ZigZagPostponement*2;
                    if (shift) forceCloseVertexCount--;

                    if (vertexPrices.Count() >= forceCloseVertexCount) {
//						Print("One of existing position spent zigzag's vertexes({0}).",
//							vertexPrices.Select(d => d.ToString("F6")).Aggregate((l, r) => string.Format("{0}, {1}", l, r)));

                        if (p.GrossProfit > 0) {
                            ClosePosition(p);
                            Print("Closing the position.");
                        }
                    }
                }
            });
        }

        #endregion

        /// <returns>Height of the setup-box.</returns>
        private double SetupBoxHeightInPips() {
            var highest = 1.RangeTo(TDComboSetupLength).Max(i => MarketSeries.High.Last(i));
            var lowest = 1.RangeTo(TDComboSetupLength).Min(i => MarketSeries.Low.Last(i));
            var height = highest - lowest;
            return height/Symbol.PipSize;
        }

        private double TakeProfitInPips(bool isSetup) {
            if (isSetup) return SetupBoxHeightInPips()*Var3;
            return Var1*atr.Result.LastValue;
        }

        private double StopLossInPips(bool isSetup) {
            var tp = TakeProfitInPips(isSetup);
            if (isSetup) return tp*Var4;
            return tp*Var2;
        }

        /// <summary>
        ///     Check current market with TDCombo intersection.
        /// </summary>
        /// <param name="index">latest market index</param>
        /// <param name="state">setup state</param>
        /// <returns>Passed</returns>
        private bool CheckIntersection(int index, TDComboMkII4EA.State state) {
            var checkTo = index;
            var setupCount = state == TDComboMkII4EA.State.BuySetupped ? tdCombo.BuySetupCount : tdCombo.SellSetupCount;
            var setup0 = index - setupCount;

            bool result;

            switch (state) {
                case TDComboMkII4EA.State.BuySetupped: {
                    var checkFrom = setup0 + TDComboIntersectionFrom;
                    result = setupCount < 4 ||
                             checkFrom.RangeTo(checkTo).All(i => MarketSeries.Low[i - 3] > MarketSeries.Close[i]);
                }
                    break;
                case TDComboMkII4EA.State.SellSetupped: {
                    var checkFrom = setup0 + TDComboIntersectionFrom;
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
        ///     Check current market with DeMarker.
        /// </summary>
        /// <param name="state">setup state</param>
        /// <returns>Passed</returns>
        private bool CheckDeMarker(TDComboMkII4EA.State state) {
            var result = true;
            var v = demarker.Result.Last(1);
            switch (state) {
                case TDComboMkII4EA.State.BuySetupped:
                    result = LongTradeDeMarkerMin <= v && v <= LongTradeDeMarkerMax;
                    break;
                case TDComboMkII4EA.State.SellSetupped:
                    result = ShortTradeDeMarkerMin <= v && v <= ShortTradeDeMarkerMax;
                    break;
            }

            Print(
                "DeMarker: trade type is {0}, value is {1:0.###}, filter range is [{2:0.##}, {3:0.##}], result is '{4}'",
                state == TDComboMkII4EA.State.BuySetupped ? "Long" : "Short", v,
                state == TDComboMkII4EA.State.BuySetupped ? LongTradeDeMarkerMin : ShortTradeDeMarkerMin,
                state == TDComboMkII4EA.State.BuySetupped ? LongTradeDeMarkerMax : ShortTradeDeMarkerMax,
                result ? "passed" : "blocked");

            return result;
        }

        /// <summary>
        ///     Check current market with ATR.
        /// </summary>
        /// <param name="isSetup"></param>
        /// <returns>Passed</returns>
        private bool CheckATR(bool isSetup) {
            if (isSetup) {
                if (atr.Result.LastValue > TradeOnSetupATRMin) return true;
                Print("ATR Check Setup: result is blocked");
                return false;
            }

            if (atr.Result.LastValue > TradeOnCountdownATRMin) return true;
            Print("ATR Check Countdown: result is blocked");
            return false;
        }

        /// <summary>
        ///     Check current market with IchimokuKikoHyo.
        /// </summary>
        /// <param name="state">setup state</param>
        /// <returns></returns>
        private bool CheckIchimoku(TDComboMkII4EA.State state) {
            var result = true;
            var open = MarketSeries.Open.Last(1);
            var a = ichimoku.SenkouSpanA.Last(1);
            var b = ichimoku.SenkouSpanB.Last(1);
            switch (state) {
                case TDComboMkII4EA.State.BuySetupped:
                    // in the cloud or under the cloud?
                    result = !IchimokuActive || open >= a || open >= b;
                    break;
                case TDComboMkII4EA.State.SellSetupped:
                    // in the cloud or over the cloud?
                    result = !IchimokuActive || open <= a || open <= b;
                    break;
            }

            Print(
                "一目均衡表: 先行スパン1 is {0:0.#####},  先行スパン2 is {1:0.#####} MarketSeries.Open is {2:0.#####}, result is '{3}'",
                a, b,
                open, result ? "passed" : "blocked");

            return result;
        }

        private bool CheckTDMA(TDComboMkII4EA.State state) {
            var nowVal = MarketSeries.Close.LastValue;
            var result = false;
            switch (state) {
                case TDComboMkII4EA.State.BuySetupped:
                    if (double.IsNaN(tdma.RangeHigh.LastValue)) {
                        Print("TDMA doesn't have range-high.");
                        result = false;
                    }
                    else result = !TDMAActive || nowVal > tdma.RangeHigh.LastValue + TDMAOverMargin*Symbol.PipSize;
                    break;
                case TDComboMkII4EA.State.SellSetupped:
                    if (double.IsNaN(tdma.RangeLow.LastValue)) {
                        Print("TDMA doesn't have range-low.");
                        result = false;
                    }
                    else result = !TDMAActive || nowVal < tdma.RangeLow.LastValue - TDMAOverMargin*Symbol.PipSize;
                    break;
            }
            Print("TDMA: {0}", result ? "passed" : "blocked");
            return result;
        }

        private bool CheckRadar() {
            if (radar == null) {
                Print("SONAR is disabled. so not checked.");
                return true;
            }
            var result = (int) radar.ShouldStopTrade.LastValue == 0;
            Print(result
                ? "No news recently. SONAR allows the trade!"
                : "There is/are/was/ware news recently. SONAR denies the trade.");
            return result;
        }

        #endregion
    }
}