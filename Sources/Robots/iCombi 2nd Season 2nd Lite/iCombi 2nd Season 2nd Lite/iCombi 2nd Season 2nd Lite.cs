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
	public class iCombi2ndSeason2ndLite : Robot {
		#region Parameters

		[Parameter("Stop Loss On Setup (pips)", DefaultValue = 10, MinValue = 1, MaxValue = 100, Step = 1)]
		public double StopLossInPipsOnSetup { get; set; }

		[Parameter("Take Profit On Setup (pips)", DefaultValue = 30, MinValue = 1, MaxValue = 100, Step = 1)]
		public double TakeProfitInPipsOnSetup { get; set; }

		[Parameter("Stop Loss On Countdown (pips)", DefaultValue = 30, MinValue = 1, MaxValue = 150, Step = 1)]
		public double StopLossInPipsOnCountdown { get; set; }

		[Parameter("Take Profit On Countdown (pips)", DefaultValue = 90, MinValue = 1, MaxValue = 150, Step = 1)]
		public double TakeProfitInPipsOnCountdown { get; set; }

		[Parameter("Quantity (Lots)", DefaultValue = 0, MinValue = 0, MaxValue = 10, Step = 0.01d)]
		public double Quantity { get; set; }

		[Parameter("Risk (%)", DefaultValue = 20, MinValue = 0, MaxValue = 100, Step = 1)]
		public double Risk { get; set; }

		[Parameter("Max Position Count", DefaultValue = 1, MinValue = 1, MaxValue = 5, Step = 1)]
		public int MaxPositions { get; set; }

		[Parameter("Chance Kept Bars", DefaultValue = 1, MinValue = 1, MaxValue = 5, Step = 1)]
		public int ChanceKeptBarCount { get; set; }

		[Parameter("TDCombo: Check Intersection", DefaultValue = true)]
		public bool TDComboCheckIntersection { get; set; }

		[Parameter("DeMarker: Period", DefaultValue = 14, MinValue = 9, MaxValue = 19, Step = 1)]
		public int DeMarkerPeriod { get; set; }

		[Parameter("DeMarker: Min (LongTrade)", DefaultValue = 0.3d, MinValue = 0d, MaxValue = .5d, Step = 0.03d)]
		public double LongTradeDeMarkerMin { get; set; }

		[Parameter("DeMarker: Max (LongTrade)", DefaultValue = 0.4d, MinValue = .2d, MaxValue = .7d, Step = 0.03d)]
		public double LongTradeDeMarkerMax { get; set; }

		[Parameter("DeMarker: Min (ShortTrade)", DefaultValue = 0.6d, MinValue = .3d, MaxValue = .8d, Step = 0.03d)]
		public double ShortTradeDeMarkerMin { get; set; }

		[Parameter("DeMarker: Max (ShortTrade)", DefaultValue = 0.7d, MinValue = .5d, MaxValue = 1d, Step = 0.03d)]
		public double ShortTradeDeMarkerMax { get; set; }

		[Parameter("MTF Ichimoku: TimeFrame", DefaultValue = "Hour2")]
		public TimeFrame IchimokuTimeFrame { get; set; }

		[Parameter("MTF Ichimoku: Tenkansen Periods", DefaultValue = 9, MinValue = 7, MaxValue = 11, Step = 1)]
		public int TenkanSenPeriods { get; set; }

		[Parameter("MTF Ichimoku: Kijunsen Periods", DefaultValue = 26, MinValue = 23, MaxValue = 29, Step = 1)]
		public int KijunSenPeriods { get; set; }

		[Parameter("MTF Ichimoku: Senkou Span 2 Periods", DefaultValue = 52, MinValue = 48, MaxValue = 56, Step = 1)]
		public int SenkouSpanBPeriods { get; set; }

		[Parameter("Pause Trade Before H.I.News (min)", DefaultValue = 30, MinValue = 0, MaxValue = 120, Step = 5)]
		public double SonarPauseBeforeNews { get; set; }

		[Parameter("Resume Trade After H.I.News (min)", DefaultValue = 30, MinValue = 0, MaxValue = 120, Step = 5)]
		public double SonarResumeAfterNews { get; set; }

		#endregion

		private const double ALLOWED_SLIPPAGE_IN_PIPS = 4;
		private const int TDCOMBO_SETUP_COUNT_LENGTH = 9;
		private const int TDCOMBO_COUNTDOWN_COUNT_LENGTH = 13;

		private DeMarker demarker;
		private TDCombo tdCombo;
		private IchimokuKinkoHyo ichimoku;
		private Radar radar;

		private TDCombo.ComboStates chanceState;
		private int chanceRemain = -1;

		#region Lifecycle Methods

		protected override void OnStart() {
			demarker = Indicators.GetIndicator<DeMarker>(DeMarkerPeriod);
			tdCombo = Indicators.GetIndicator<TDCombo>(
				TDCOMBO_SETUP_COUNT_LENGTH, TDCOMBO_COUNTDOWN_COUNT_LENGTH, true, true, true, true,
				TDCOMBO_SETUP_COUNT_LENGTH, TDCOMBO_COUNTDOWN_COUNT_LENGTH, true, true, true, true);
			ichimoku = Indicators.GetIndicator<IchimokuKinkoHyo>
				(IchimokuTimeFrame, TenkanSenPeriods, KijunSenPeriods, SenkouSpanBPeriods);
			radar = Indicators.GetIndicator<Radar>(true, 0, 0, 0, 0, SonarPauseBeforeNews, SonarResumeAfterNews, false);
		}

		protected override void OnTick() {
			var lastIndex = MarketSeries.Close.Count - 1;
			var ordered = false;

			if (chanceRemain > 0) {
				switch (chanceState) {
					case TDCombo.ComboStates.BuySetupFinalNumber:
						ordered = OnTDComboSetupFinished(lastIndex, TDCombo.State.BuySetupped);
						break;
					case TDCombo.ComboStates.SellSetupFinalNumber:
						ordered = OnTDComboSetupFinished(lastIndex, TDCombo.State.SellSetupped);
						break;
					case TDCombo.ComboStates.BuyCountdownFinalNumber:
						ordered = OnTDComboCountdownFinished(lastIndex, TDCombo.State.BuySetupped);
						break;
					case TDCombo.ComboStates.SellCountdownFinalNumber:
						ordered = OnTDComboCountdownFinished(lastIndex, TDCombo.State.SellSetupped);
						break;
				}
			}

			if (ordered) chanceState = TDCombo.ComboStates.None;
		}

		protected override void OnBar() {
			var comboState = tdCombo.Signal.LastComboState(1);
			if (comboState != TDCombo.ComboStates.None && comboState != TDCombo.ComboStates.Unknown) {
				chanceState = comboState;
				chanceRemain = ChanceKeptBarCount;
			}

			if (chanceRemain > 0) chanceRemain--;
		}

		#endregion

		#region TDCombo

		private bool OnTDComboSetupFinished(int index, TDCombo.State state) {
			Print("OnTDComboSetupFinished invoked at index " + index);

			if (!CheckRadar()) return false;
			var check = CheckIntersection(index, state) && CheckDeMarker(state) && CheckIchimoku(state);
			if (!check) return false;
			var tradeType = state == TDCombo.State.BuySetupped ? TradeType.Buy : TradeType.Sell;
			ExecuteOrder(tradeType, true);
			return true;
		}

		private bool OnTDComboCountdownFinished(int index, TDCombo.State state) {
			Print("OnTDComboCountdownFinished invoked at index " + index);

			if (!CheckRadar()) return false;
			var check = CheckDeMarker(state) && CheckIchimoku(state);
			if (!check) return false;
			var tradeType = state == TDCombo.State.BuySetupped ? TradeType.Buy : TradeType.Sell;
			ExecuteOrder(tradeType, false);
			return true;
		}

		#endregion

		#region Private Methods

		private void ExecuteOrder(TradeType tradeType, bool isSetup) {
			var labelStart = string.Format("{0} ({1})", GetType().Name, Symbol.Code);
			if (Positions.Select(p => p.Label).Distinct().Count(l => l.StartsWith(labelStart)) >= MaxPositions) {
				Print("Position count has already reached for max. Executing order is canceled.s");
				return;
			}

			var sl = isSetup ? StopLossInPipsOnSetup : StopLossInPipsOnCountdown;
			var tp = isSetup ? TakeProfitInPipsOnSetup : TakeProfitInPipsOnCountdown;

			var marginVolume = Account.FreeMargin*(Risk/100.0);
			var maxLost = sl*Symbol.PipValue*Symbol.LotSize;
			var quantity = marginVolume/maxLost + Quantity;
			var volume = Symbol.QuantityToVolume(quantity);

			var label = string.Format("{0} ({1}) [{2}]", GetType().Name, Symbol.Code, Time);
			var normalized = Symbol.NormalizeVolume(volume, RoundingMode.Down);
			ExecuteMarketOrder(tradeType, Symbol, normalized, label, sl, tp,
				ALLOWED_SLIPPAGE_IN_PIPS);
		}

		private bool CheckIntersection(int index, TDCombo.State state) {
			if (!TDComboCheckIntersection) return true;

			var checkTo = index;
			var setup0 = index - TDCOMBO_SETUP_COUNT_LENGTH;

			switch (state) {
				case TDCombo.State.BuySetupped: {
					var checkFrom = setup0 + TDCOMBO_SETUP_COUNT_LENGTH;
					return checkFrom.RangeTo(checkTo).All(i => MarketSeries.Low[i - 3] > MarketSeries.Close[i]);
				}
				case TDCombo.State.SellSetupped: {
					var checkFrom = setup0 + TDCOMBO_SETUP_COUNT_LENGTH;
					return checkFrom.RangeTo(checkTo).All(i => MarketSeries.High[i - 3] < MarketSeries.Close[i]);
				}
				default:
					return false;
			}
		}

		private bool CheckDeMarker(TDCombo.State state) {
			var v = demarker.Result.Last(1);
			switch (state) {
				case TDCombo.State.BuySetupped:
					return LongTradeDeMarkerMin <= v && v <= LongTradeDeMarkerMax;
				case TDCombo.State.SellSetupped:
					return ShortTradeDeMarkerMin <= v && v <= ShortTradeDeMarkerMax;
				default:
					return false;
			}
		}

		private bool CheckIchimoku(TDCombo.State state) {
			var open = MarketSeries.Open.Last(1);
			var a = ichimoku.SenkouSpanA.Last(1);
			var b = ichimoku.SenkouSpanB.Last(1);
			switch (state) {
				case TDCombo.State.BuySetupped:
					// in the cloud or under the cloud?
					return open >= a || open >= b;
				case TDCombo.State.SellSetupped:
					// in the cloud or over the cloud?
					return open <= a || open <= b;
				default:
					return false;
			}
		}

		private bool CheckRadar() {
			return (int) radar.ShouldStopTrade.LastValue == 0;
		}

		#endregion
	}
}