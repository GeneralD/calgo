/*                                                         
    ██        ▄▄▄▄                       ▄▄           ██   
    ▀▀      ██▀▀▀▀█                      ██           ▀▀   
  ████     ██▀        ▄████▄   ████▄██▄  ██▄███▄    ████   
    ██     ██        ██▀  ▀██  ██ ██ ██  ██▀  ▀██     ██   
    ██     ██▄       ██    ██  ██ ██ ██  ██    ██     ██   
 ▄▄▄██▄▄▄   ██▄▄▄▄█  ▀██▄▄██▀  ██ ██ ██  ███▄▄██▀  ▄▄▄██▄▄▄
 ▀▀▀▀▀▀▀▀     ▀▀▀▀     ▀▀▀▀    ▀▀ ▀▀ ▀▀  ▀▀ ▀▀▀    ▀▀▀▀▀▀▀▀


                     -- Copyright 2017 Yumenosuke --
 */

using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;

using cAlgo.API;
using cAlgo.Indicators;

using IchimokuKinkoHyo = cAlgo.MTFIchimokuKinkoHyo;
using Radar = cAlgo.DailyFxNews4EA;
using TDCombo = cAlgo.TDComboMkII4EA;
using TDPivot = cAlgo.Indicators.TDPivot_Indicator;

// ReSharper disable MissingXmlDoc
// ReSharper disable UseStringInterpolation
// ReSharper disable MemberCanBePrivate.Global
namespace cAlgo {
    [SuppressMessage("ReSharper", "InconsistentNaming")]
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
    // ReSharper disable once UnusedMember.Global
    public class iCombi7thBlueOcean3rdArctic : Robot {
        #region Parameters

        #region Base Settings

        [Parameter("======== Base Settings ========", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        // ReSharper disable once UnusedMember.Global
        public string Space1 { get; set; }

        [Parameter("Stop Loss (pips)", DefaultValue = 20, MinValue = 1, MaxValue = 100, Step = 1)]
        public double StopLossInPips { get; set; }

        [Parameter("Take Profit (pips)", DefaultValue = 40, MinValue = 1, MaxValue = 100, Step = 1)]
        public double TakeProfitInPips { get; set; }

        [Parameter("Minimized Take Profit (pips)", DefaultValue = 2, MinValue = 0, MaxValue = 5, Step = .5)]
        public double MinTakeProfitInPips { get; set; }

        [Parameter("Allowed Slippage (pips)", DefaultValue = 1, MinValue = 1, MaxValue = 5, Step = 1)]
        public double AllowedSlippageInPips { get; set; }

        [Parameter("Order Interval (pips)", DefaultValue = 20, MinValue = 5, MaxValue = 50, Step = 1)]
        public double OrderIntervalInPips { get; set; }

        [Parameter("Next Order Scale Factor", DefaultValue = 1, MinValue = .5, MaxValue = 2, Step = .1)]
        public double OrderScaleFactor { get; set; }

        [Parameter("LimitOrders Per A MarketOrder", DefaultValue = 1, MinValue = 0, MaxValue = 10)]
        public int LimitOrderCount { get; set; }

        [Parameter("Simple Allocation (lots)", DefaultValue = 0.3, MinValue = 0, Step = 0.01)]
        public double AllocLots { get; set; }

        [Parameter("Risk Allocation (%)", DefaultValue = 3, MinValue = 0, MaxValue = 100, Step = 1)]
        public double AllocPercentage { get; set; }

        [Parameter("Magic Number", DefaultValue = 1000, MinValue = 0, MaxValue = 9999, Step = 1)]
        public double MagicNumber { get; set; }

        #endregion

        #region Trading Menus

        [Parameter("======== Trading Menus ========", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        // ReSharper disable once UnusedMember.Global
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
        // ReSharper disable once UnusedMember.Global
        public string Space3 { get; set; }

        [Parameter("DeMarker: Min (LongTrade)", DefaultValue = 0.3, MinValue = 0.0, MaxValue = 1.0, Step = 0.01)]
        public double LongTradeDeMarkerMin { get; set; }

        [Parameter("DeMarker: Max (LongTrade)", DefaultValue = 0.4, MinValue = 0.0, MaxValue = 1.0, Step = 0.01)]
        public double LongTradeDeMarkerMax { get; set; }

        [Parameter("DeMarker: Min (ShortTrade)", DefaultValue = 0.6, MinValue = 0.0, MaxValue = 1.0, Step = 0.01)]
        public double ShortTradeDeMarkerMin { get; set; }

        [Parameter("DeMarker: Max (ShortTrade)", DefaultValue = 0.7, MinValue = 0.0, MaxValue = 1.0, Step = 0.01)]
        public double ShortTradeDeMarkerMax { get; set; }

        [Parameter("一目均衡表: Active", DefaultValue = true)]
        public bool IchimokuActive { get; set; }

        [Parameter("TDCombo: Intersection From", DefaultValue = 9, MinValue = 4, Step = 1)]
        public int TDComboIntersectionFrom { get; set; }

        [Parameter("TD Pivot: Active", DefaultValue = true)]
        public bool TDPivotActive { get; set; }

        #endregion

        #region Algorithm Options

        [Parameter("======== Algorithm Options ========", DefaultValue = "=======")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        // ReSharper disable once UnusedMember.Global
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

        [Parameter("TDCombo: Setup Length", DefaultValue = 9, MinValue = 1, Step = 1)]
        public int TDComboSetupLength { get; set; }

        [Parameter("TDCombo: Countdown Length", DefaultValue = 13, MinValue = 1, Step = 1)]
        public int TDComboCountdownLength { get; set; }

        [Parameter("TDCombo: Use Version 2", DefaultValue = true)]
        public bool TDComboVer2 { get; set; }

        [Parameter("TDCombo: Recycle", DefaultValue = true)]
        public bool Recycle { get; set; }

        [Parameter("TDCombo: Recycle Based On Range", DefaultValue = true)]
        public bool RecycleBasedOnRange { get; set; }

        #endregion

        #region SONAR

        [Parameter("======= 🕸 SONAR =======", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        // ReSharper disable once UnusedMember.Global
        public string Space7 { get; set; }

        [Parameter("🕸 Enabled", DefaultValue = true)]
        public bool SonarEnabled { get; set; }

        [Parameter("🕸 Target Symbol Only", DefaultValue = true)]
        public bool SonarSymbolFilter { get; set; }

        [Parameter("🕸 Pause Before Low (min)", DefaultValue = 10, MinValue = 0)]
        public double SonarPauseBeforeLowImportanceNews { get; set; }

        [Parameter("🕸 Resume After Low (min)", DefaultValue = 5, MinValue = 0)]
        public double SonarResumeAfterLowImportanceNews { get; set; }

        [Parameter("🕸 Pause Before Medium (min)", DefaultValue = 20, MinValue = 0)]
        public double SonarPauseBeforeMediumImportanceNews { get; set; }

        [Parameter("🕸 Resume After Medium (min)", DefaultValue = 10, MinValue = 0)]
        public double SonarResumeAfterMediumImportanceNews { get; set; }

        [Parameter("🕸 Pause Before High (min)", DefaultValue = 30, MinValue = 0)]
        public double SonarPauseBeforeHighImportanceNews { get; set; }

        [Parameter("🕸 Resume After High (min)", DefaultValue = 15, MinValue = 0)]
        public double SonarResumeAfterHighImportanceNews { get; set; }

        #endregion

        #endregion

        private DeMarker demarker;
        private TDCombo tdCombo;
        private IchimokuKinkoHyo ichimoku;
        private TDPivot tdPivot;
        private Radar radar;

        #region Lifecycle Methods

        protected override void OnStart() {
            Positions.Opened += OnPositionOpened;
            Positions.Closed += OnPositionClosed;

            // init indicators
            demarker = Indicators.GetIndicator<DeMarker>(DeMarkerPeriod);

            tdCombo = Indicators.GetIndicator<TDCombo>(
                TDComboSetupLength, TDComboCountdownLength, TDComboVer2,
                Recycle, RecycleBasedOnRange, false,
                TDComboSetupLength, TDComboCountdownLength, TDComboVer2,
                Recycle, RecycleBasedOnRange, false);

            ichimoku = Indicators.GetIndicator<IchimokuKinkoHyo>(
                IchimokuTimeFrame, TenkanSenPeriods, KijunSenPeriods, SenkouSpanBPeriods);

            tdPivot = Indicators.GetIndicator<TDPivot>();

            if (SonarEnabled)
                radar = Indicators.GetIndicator<Radar>(
                    SonarSymbolFilter,
                    SonarPauseBeforeLowImportanceNews,
                    SonarResumeAfterLowImportanceNews,
                    SonarPauseBeforeMediumImportanceNews,
                    SonarResumeAfterMediumImportanceNews,
                    SonarPauseBeforeHighImportanceNews,
                    SonarResumeAfterHighImportanceNews,
                    false);
        }

        protected override void OnTick() { }

        protected override void OnBar() {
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
//            if (PendingOrders
//                .Where(order => (order.Label ?? "").StartsWith(LabelPrefix)) // managed orders
//                .Select(CancelPendingOrder) // cancel all
//                .All(result => result.IsSuccessful)) // check result
//                Print("Canceled pending orders sent by this robot-instance.");
            Positions.Opened -= OnPositionOpened;
            Positions.Closed -= OnPositionClosed;
        }

        #endregion

        #region Delegate Methods

        private void OnPositionOpened(PositionOpenedEventArgs args) {
            var position = args.Position;
            Print(GetType().Name + "::" + MethodBase.GetCurrentMethod() + " invoked. (id: {0})", position.Id);

            Positions
                .Where(p => (position.Label ?? "").StartsWith(LabelPrefix)) // managed positions
                .Where(p => p.Comment.Equals(position.Comment)) // same order group
                .Where(p => p.Id != position.Id) // other than this
                .ToList()
                .ForEach(p => {
                    var price = p.EntryPrice + MinTakeProfitInPips * Symbol.PipSize * (p.TradeType == TradeType.Buy ? 1 : -1);
                    ModifyPositionAsync(p, p.StopLoss, price, result => Print("Position(id: {0}) TP moved: {1} -> {2}", p.Id, p.TakeProfit, price));
                });
        }

        private void OnPositionClosed(PositionClosedEventArgs args) {
            var position = args.Position;
            Print(GetType().Name + "::" + MethodBase.GetCurrentMethod() + " invoked. (id: {0})", position.Id);

            var groupedPositions = Positions
                .Where(p => (position.Label ?? "").StartsWith(LabelPrefix)) // managed positions
                .Where(p => p.Comment.Equals(position.Comment)); // same order group
            if (groupedPositions.Any() && groupedPositions.Max(p => p.GrossProfit) // position has highest profit is newest
            <= position.GrossProfit // ...is closed now?
                && PendingOrders
                    .Where(order => (order.Label ?? "").StartsWith(LabelPrefix)) // managed orders
                    .Where(order => order.Comment.Equals(position.Comment)) // same group
                    .Select(CancelPendingOrder) // cancel all
                    .All(result => result.IsSuccessful)) // check result;
                Print("Canceled pending orders related with closed position.");
        }

        #endregion

        #region TDCombo

        private void OnTDComboSetupFinished(int index, TDCombo.State state) {
            Print("OnTDComboSetupFinished invoked at index " + index);

            if (!CheckRadar()) return;
            if (!CheckPivot()) return;

            switch (state) {
                case TDCombo.State.BuySetupped:
                    if (LongTradeWithSetup
                        && (CheckIntersection(index, state) && CheckDeMarker(state) && CheckIchimoku(state)))
                        ExecuteOrder(TradeType.Buy);
                    break;
                case TDCombo.State.SellSetupped:
                    if (ShortTradeWithSetup && CheckIntersection(index, state) && CheckDeMarker(state)
                        && CheckIchimoku(state)) ExecuteOrder(TradeType.Sell);
                    break;
            }
        }

        private void OnTDComboCountdownFinished(int index, TDCombo.State state) {
            Print("OnTDComboCountdownFinished invoked at index " + index);

            if (!CheckRadar()) return;

            switch (state) {
                case TDCombo.State.BuySetupped:
                    if (LongTradeWithCountdown && CheckDeMarker(state) && CheckIchimoku(state))
                        ExecuteOrder(TradeType.Buy);
                    break;
                case TDCombo.State.SellSetupped:
                    if (ShortTradeWithCountdown && CheckDeMarker(state) && CheckIchimoku(state))
                        ExecuteOrder(TradeType.Sell);
                    break;
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Executes an order.
        /// </summary>
        /// <param name="tradeType"></param>
        private void ExecuteOrder(TradeType tradeType) {
            var marginVolume = Account.FreeMargin * (AllocPercentage / 100d);
            var maxLost = StopLossInPips * Symbol.PipValue * Symbol.LotSize;
            var quantity = marginVolume / maxLost + AllocLots;
            var volume = Symbol.QuantityToVolume(quantity); // lot -> volume
            var normalized = Symbol.NormalizeVolume(volume, RoundingMode.Down);
            var label = string.Format("{0} [{1}]", LabelPrefix, Time);

            var timestamp = Time.ToString("yyyyMMddHHmmssfff");
            var comment = timestamp;
            ExecuteMarketOrderAsync(tradeType, Symbol, normalized, label, StopLossInPips, TakeProfitInPips, AllowedSlippageInPips, comment, result => {
                if (!result.IsSuccessful) {
                    if (result.Error != null) Print("ExecuteMarketOrderAsync ErrorCode: {0}", result.Error.Value);
                    return;
                }

                var expiration = Time.AddDays(1);
                1.Range(LimitOrderCount)
                    .Select(i => (double) i)
                    .Select(i => Tuple.Create(
                        tradeType == TradeType.Buy
                            ? Symbol.Ask - OrderIntervalInPips * Symbol.PipSize * i
                            : Symbol.Bid + OrderIntervalInPips * Symbol.PipSize * i,
                        Symbol.NormalizeVolume(volume * Math.Pow(OrderScaleFactor, i))
                    ))
                    .ForEach(t => PlaceLimitOrderAsync(tradeType, Symbol, t.Item2, t.Item1, label, StopLossInPips, TakeProfitInPips, expiration, comment,
                        r => Print("An order is placed at {0}.", t.Item1)));
            });
        }

        private string LabelPrefix { get { return string.Format("{0}({1})-{2}", GetType().Name, MagicNumber, Symbol.Code); } }

        /// <summary>
        /// Check current market with TDCombo intersection.
        /// </summary>
        /// <param name="index">latest market index</param>
        /// <param name="state">setup state</param>
        /// <returns></returns>
        private bool CheckIntersection(int index, TDCombo.State state) {
            var checkTo = index;
            var setupCount = state == TDCombo.State.BuySetupped ? tdCombo.BuySetupCount : tdCombo.SellSetupCount;
            var setup0 = index - setupCount;

            bool result;

            var checkFrom = setup0 + TDComboIntersectionFrom;

            switch (state) {
                case TDCombo.State.BuySetupped:
                    result = (setupCount < 4) || checkFrom.RangeTo(checkTo)
                        .All(i => MarketSeries.Low[i - 3] > MarketSeries.Close[i]);
                    break;

                case TDCombo.State.SellSetupped:
                    result = (setupCount < 4) || checkFrom.RangeTo(checkTo)
                        .All(i => MarketSeries.High[i - 3] < MarketSeries.Close[i]);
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
        /// <returns></returns>
        private bool CheckDeMarker(TDCombo.State state) {
            var v = demarker.Result.Last(1);
            switch (state) {
                case TDCombo.State.BuySetupped:
                    return LongTradeDeMarkerMin <= v && v <= LongTradeDeMarkerMax;
                case TDCombo.State.SellSetupped:
                    return ShortTradeDeMarkerMin <= v && v <= ShortTradeDeMarkerMax;
            }

            return false;
        }

        /// <summary>
        /// Check current market with IchimokuKikoHyo.
        /// </summary>
        /// <param name="state">setup state</param>
        /// <returns></returns>
        private bool CheckIchimoku(TDCombo.State state) {
            var open = MarketSeries.Open.Last(1);
            var a = ichimoku.SenkouSpanA.Last(1);
            var b = ichimoku.SenkouSpanB.Last(1);
            switch (state) {
                case TDCombo.State.BuySetupped:
                    // in the cloud or under the cloud?
                    return !IchimokuActive || open >= a || open >= b;
                case TDCombo.State.SellSetupped:
                    // n the cloud or over the cloud?
                    return !IchimokuActive || open <= a || open <= b;
            }

            return false;
        }

        private bool CheckPivot() {
            if (!TDPivotActive) return true;

            var open = MarketSeries.Open.Last(1);
            return (tdPivot.high_AlgoOutputDataSeries.Last(1) < open)
                || (tdPivot.low_AlgoOutputDataSeries.Last(1) > open);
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