/*
  ▄▄▄▄▄▄                                           ▄▄           ██
  ▀▀██▀▀                                           ██           ▀▀
    ██    ██      ██  ▄█████▄  ▄▄█████▄   ▄█████▄  ██ ▄██▀    ████
    ██    ▀█  ██  █▀  ▀ ▄▄▄██  ██▄▄▄▄ ▀   ▀ ▄▄▄██  ██▄██        ██
    ██     ██▄██▄██  ▄██▀▀▀██   ▀▀▀▀██▄  ▄██▀▀▀██  ██▀██▄       ██
  ▄▄██▄▄   ▀██  ██▀  ██▄▄▄███  █▄▄▄▄▄██  ██▄▄▄███  ██  ▀█▄   ▄▄▄██▄▄▄
  ▀▀▀▀▀▀    ▀▀  ▀▀    ▀▀▀▀ ▀▀   ▀▀▀▀▀▀    ▀▀▀▀ ▀▀  ▀▀   ▀▀▀  ▀▀▀▀▀▀▀▀



    ▄▄▄▄                       ▄▄           ██
  ██▀▀▀▀█                      ██           ▀▀                           ██
 ██▀        ▄████▄   ████▄██▄  ██▄███▄    ████     ██▄████▄   ▄█████▄  ███████
 ██        ██▀  ▀██  ██ ██ ██  ██▀  ▀██     ██     ██▀   ██   ▀ ▄▄▄██    ██
 ██▄       ██    ██  ██ ██ ██  ██    ██     ██     ██    ██  ▄██▀▀▀██    ██
  ██▄▄▄▄█  ▀██▄▄██▀  ██ ██ ██  ███▄▄██▀  ▄▄▄██▄▄▄  ██    ██  ██▄▄▄███    ██▄▄▄
    ▀▀▀▀     ▀▀▀▀    ▀▀ ▀▀ ▀▀  ▀▀ ▀▀▀    ▀▀▀▀▀▀▀▀  ▀▀    ▀▀   ▀▀▀▀ ▀▀     ▀▀▀▀



    ██                       
    ▀▀                       
  ████      ▄████▄   ██▄████▄    Buy a Lamborghini every day.
    ██     ██▀  ▀██  ██▀   ██
    ██     ██    ██  ██    ██    Algorithm: Yasushi Iwasaki
 ▄▄▄██▄▄▄  ▀██▄▄██▀  ██    ██    Author:    Yumenosuke Koukata
 ▀▀▀▀▀▀▀▀    ▀▀▀▀    ▀▀    ▀▀



  ▄▄▄▄▄                    ▄▄       ▄▄▄▄
 █▀▀▀▀██▄                  ██     ▄█▀▀▀▀█
       ██  ██▄████▄   ▄███▄██     ██▄        ▄████▄    ▄█████▄  ▄▄█████▄   ▄████▄   ██▄████▄
     ▄█▀   ██▀   ██  ██▀  ▀██      ▀████▄   ██▄▄▄▄██   ▀ ▄▄▄██  ██▄▄▄▄ ▀  ██▀  ▀██  ██▀   ██
   ▄█▀     ██    ██  ██    ██          ▀██  ██▀▀▀▀▀▀  ▄██▀▀▀██   ▀▀▀▀██▄  ██    ██  ██    ██
 ▄██▄▄▄▄▄  ██    ██  ▀██▄▄███     █▄▄▄▄▄█▀  ▀██▄▄▄▄█  ██▄▄▄███  █▄▄▄▄▄██  ▀██▄▄██▀  ██    ██
 ▀▀▀▀▀▀▀▀  ▀▀    ▀▀    ▀▀▀ ▀▀      ▀▀▀▀▀      ▀▀▀▀▀    ▀▀▀▀ ▀▀   ▀▀▀▀▀▀     ▀▀▀▀    ▀▀    ▀▀



                     -- Copyright 2016 ZYXW --
 */

using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using cAlgo.API;
using cAlgo.Indicators;
using TDCombo = cAlgo.TDComboMkII4EA;
using Radar = cAlgo.DailyFxNews4EA;
using IchimokuKinkoHyo = cAlgo.MTFIchimokuKinkoHyo;

namespace cAlgo {
	[SuppressMessage("ReSharper", "InconsistentNaming")]
	[Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
	public class iCombi2ndSeason : Robot {
		#region Parameters

		#region Base Settings

		[Parameter("======== Base Settings ========", DefaultValue = "=======")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("No Needed, Unused.")]
		public string Space1 { get; set; }

		[Parameter("Stop Loss (pips)", DefaultValue = 20, MinValue = 1)]
		public int StopLossInPips { get; set; }

		[Parameter("Take Profit (pips)", DefaultValue = 40, MinValue = 1)]
		public int TakeProfitInPips { get; set; }

		[Parameter("Allowed Slippage (pips)", DefaultValue = 1, MinValue = 1)]
		public int AllowedSlippageInPips { get; set; }

		[Parameter("Quantity (Lots)", DefaultValue = 1d, MinValue = 0.01d, Step = 0.01d)]
		public double Quantity { get; set; }

		[Parameter("Adv.Quantity (%) [0:off]", DefaultValue = 0, MinValue = 0, MaxValue = 100, Step = 1)]
		public int AdvQuantityPercentage { get; set; }

		[Parameter("Max Position Count", DefaultValue = 1, MinValue = 1, Step = 1)]
		public int MaxPositions { get; set; }

		[Parameter("限界突破", DefaultValue = false)]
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

		[Parameter("一目均衡表: Active (LongTrade)", DefaultValue = true)]
		public bool LongTradeIchimokuActive { get; set; }

		[Parameter("一目均衡表: Active (ShortTrade)", DefaultValue = true)]
		public bool ShortTradeIchimokuActive { get; set; }

		[Parameter("TDCombo: Intersection From (LongTrade)", DefaultValue = 9, MinValue = 4, Step = 1)]
		public int LongTradeTDComboIntersectionFrom { get; set; }

		[Parameter("TDCombo: Intersection From (ShortTrade)", DefaultValue = 9, MinValue = 4, Step = 1)]
		public int ShortTradeTDComboIntersectionFrom { get; set; }

		[Parameter("Chance Kept Count", DefaultValue = 1, MinValue = 1, MaxValue = 10, Step = 1)]
		public int ChanceKeptBarCount { get; set; }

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

		#region For Logging

		private struct __Result {
			private int total;
			private int passed;

			public override string ToString() {
				var percentStr = (total > 0) ? (100*passed/total).ToString() : "--";
				return string.Format("[{0}/{1} = {2}%]", passed, total, percentStr);
			}

			public void AddResult(bool result) {
				total++;
				if (result) passed++;
			}
		}

		private struct __Results {
#pragma warning disable 649
			public __Result setupCheck;
			public __Result demarkerCheck;
			public __Result ichimokuCheck;
#pragma warning restore 649
			public int setupTotal;
			public int countDownTotal;

			public override string ToString() {
				return string.Format("Setup:{0}, Countdown:{1}, Intersection{2}, DeMarker:{3}, Ichimoku:{4}",
					setupTotal, countDownTotal, setupCheck, demarkerCheck, ichimokuCheck);
			}
		}

		private struct FilterResults {
			public __Results longTrade;
			public __Results shortTrade;

			public override string ToString() {
				return string.Format("Long:[{0}], Short:[{1}]", longTrade, shortTrade);
			}
		}

		private FilterResults filterResults;

		#endregion

		private DeMarker demarker;
		private TDCombo tdCombo;
		private IchimokuKinkoHyo ichimoku;
		private Radar radar;

		private TDCombo.ComboStates chanceState;
		private int chanceRemain = -1;

		#region Lifecycle Methods

		protected override void OnStart() {
			Positions.Opened += OnPositionOpened;
			Positions.Closed += OnPositionClosed;

			// init indicators
			demarker = Indicators.GetIndicator<DeMarker>(DeMarkerPeriod);
			tdCombo = Indicators.GetIndicator<TDCombo>
				(TDComboSetupLength, TDComboCountdownLength, TDComboVer2, Recycle, RecycleBasedOnRange, false,
					TDComboSetupLength, TDComboCountdownLength, TDComboVer2, Recycle, RecycleBasedOnRange, false);
			ichimoku = Indicators.GetIndicator<IchimokuKinkoHyo>
				(IchimokuTimeFrame, TenkanSenPeriods, KijunSenPeriods, SenkouSpanBPeriods);

			if (SonarEnabled)
				radar = Indicators.GetIndicator<Radar>(SonarSymbolFilter,
					SonarPauseBeforeLowImportanceNews, SonarResumeAfterLowImportanceNews,
					SonarPauseBeforeMediumImportanceNews, SonarResumeAfterMediumImportanceNews,
					SonarPauseBeforeHighImportanceNews, SonarResumeAfterHighImportanceNews,
					false);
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

			if (chanceRemain > 0)
				chanceRemain--;
		}

		protected override void OnStop() {
			Positions.Opened -= OnPositionOpened;
			Positions.Closed -= OnPositionClosed;

//			Print("FilterResult:[{0}]", filterResults);
			Print("Long: [{0}]", filterResults.longTrade);
			Print("Short: [{0}]", filterResults.shortTrade);
		}

		#endregion

		#region Delegate Methods

		private void OnPositionOpened(PositionOpenedEventArgs args) {
			Print(GetType().Name + "::" + MethodBase.GetCurrentMethod() + " invoked.");
//			var p = args.Position;
		}

		private void OnPositionClosed(PositionClosedEventArgs args) {
			Print(GetType().Name + "::" + MethodBase.GetCurrentMethod() + " invoked.");
//			var p = args.Position;
		}

		#endregion

		#region TDCombo

		private bool OnTDComboSetupFinished(int index, TDCombo.State state) {
			Print("OnTDComboSetupFinished invoked at index " + index);

			if (!CheckRadar(index)) return false;

			switch (state) {
				case TDCombo.State.BuySetupped:
					filterResults.longTrade.setupTotal++;
					if (LongTradeWithSetup && CheckIntersection(index, state) && CheckDeMarker(state) && CheckIchimoku(state)) {
						ExecuteOrder(TradeType.Buy);
						return true;
					}
					break;
				case TDCombo.State.SellSetupped:
					filterResults.shortTrade.setupTotal++;
					if (ShortTradeWithSetup && CheckIntersection(index, state) && CheckDeMarker(state) && CheckIchimoku(state)) {
						ExecuteOrder(TradeType.Sell);
						return true;
					}
					break;
			}
			return false;
		}

		private bool OnTDComboCountdownFinished(int index, TDCombo.State state) {
			Print("OnTDComboCountdownFinished invoked at index " + index);

			if (!CheckRadar(index)) return false;

			switch (state) {
				case TDCombo.State.BuySetupped:
					filterResults.longTrade.countDownTotal++;
					if (LongTradeWithCountdown && CheckDeMarker(state) && CheckIchimoku(state)) {
						ExecuteOrder(TradeType.Buy);
						return true;
					}
					break;
				case TDCombo.State.SellSetupped:
					filterResults.shortTrade.countDownTotal++;
					if (ShortTradeWithCountdown && CheckDeMarker(state) && CheckIchimoku(state)) {
						ExecuteOrder(TradeType.Sell);
						return true;
					}
					break;
			}
			return false;
		}

		#endregion

		#region Private Methods

		/// <summary>
		/// Executes an order.
		/// </summary>
		/// <param name="tradeType"></param>
		private void ExecuteOrder(TradeType tradeType) {
			var labelStart = string.Format("{0} ({1})", GetType().Name, Symbol.Code);
			if (Positions.Select(p => p.Label).Distinct().Count(l => l.StartsWith(labelStart)) >= MaxPositions) {
				Print("Position count has already reached for max. Executing order is canceled.s");
				return;
			}
			var quantity = Quantity; // in lots
			// calculate advanced trading volume
			if (AdvQuantityPercentage > 0) {
				var marginVolume = Account.FreeMargin*(AdvQuantityPercentage/100d);
//				Print("MarginVol: " + marginVolume);
//				Print("FreeMargin: " + Account.FreeMargin);
				var maxLost = StopLossInPips*Symbol.PipValue*Symbol.LotSize;
//				Print("lost: " + maxLost);
				quantity = marginVolume/maxLost;
			}
			var volume = Symbol.QuantityToVolume(quantity); // lot -> volume
			var label = string.Format("{0} ({1}) [{2}]", GetType().Name, Symbol.Code, Time);
			ExecuteOrder(tradeType, volume, label);
		}

		/// <summary>
		/// Executes order.
		/// </summary>
		/// <param name="tradeType"></param>
		/// <param name="volume"></param>
		/// <param name="label"></param>
		private void ExecuteOrder(TradeType tradeType, long volume, string label) {
			long normalized;
			if (SplitOverMaxLots && volume > Symbol.VolumeMax) {
				ExecuteOrder(tradeType, volume - Symbol.VolumeMax, label);
				normalized = Symbol.VolumeMax;
			} else {
				normalized = Symbol.NormalizeVolume(volume, RoundingMode.Down);
			}
			var dateStr = DateTime.Now.ToString("u");
			ExecuteMarketOrder(tradeType, Symbol, normalized, label, StopLossInPips, TakeProfitInPips, AllowedSlippageInPips);
		}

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

			switch (state) {
				case TDCombo.State.BuySetupped: {
					var checkFrom = setup0 + LongTradeTDComboIntersectionFrom;
					result = setupCount < 4 || checkFrom.RangeTo(checkTo).All(i => MarketSeries.Low[i - 3] > MarketSeries.Close[i]);
				}
					filterResults.longTrade.setupCheck.AddResult(result);
					break;
				case TDCombo.State.SellSetupped: {
					var checkFrom = setup0 + ShortTradeTDComboIntersectionFrom;
					result = setupCount < 4 || checkFrom.RangeTo(checkTo).All(i => MarketSeries.High[i - 3] < MarketSeries.Close[i]);
				}
					filterResults.shortTrade.setupCheck.AddResult(result);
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
			var result = true;
			var v = demarker.Result.Last(1);
			switch (state) {
				case TDCombo.State.BuySetupped:
					result = LongTradeDeMarkerMin <= v && v <= LongTradeDeMarkerMax;
					filterResults.longTrade.demarkerCheck.AddResult(result);
					break;
				case TDCombo.State.SellSetupped:
					result = ShortTradeDeMarkerMin <= v && v <= ShortTradeDeMarkerMax;
					filterResults.shortTrade.demarkerCheck.AddResult(result);
					break;
			}

			Print("DeMarker: trade type is {0}, value is {1:0.###}, filter range is [{2:0.##}, {3:0.##}], result is '{4}'",
				state == TDCombo.State.BuySetupped ? "Long" : "Short", v,
				state == TDCombo.State.BuySetupped ? LongTradeDeMarkerMin : ShortTradeDeMarkerMin,
				state == TDCombo.State.BuySetupped ? LongTradeDeMarkerMax : ShortTradeDeMarkerMax, result ? "passed" : "blocked");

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
					filterResults.longTrade.ichimokuCheck.AddResult(result);
					break;
				case TDCombo.State.SellSetupped:
					// in the cloud or over the cloud?
					result = !ShortTradeIchimokuActive || open <= a || open <= b;
					filterResults.shortTrade.ichimokuCheck.AddResult(result);
					break;
			}

			Print("一目均衡表: 先行スパン1 is {0:0.#####},  先行スパン2 is {1:0.#####} MarketSeries.Open is {2:0.#####}, result is '{3}'", a, b,
				open, result ? "passed" : "blocked");

			return result;
		}

		private bool CheckRadar(int index) {
			if (radar == null) {
				Print("SONAR is disabled. so not checked.");
				return true;
			}
			var d = MarketSeries.OpenTime[index];
			var result = (int) radar.ShouldStopTrade.LastValue == 0;
			Print(result
				? "No news recently. SONAR allows the trade!"
				: "There is/are/was/ware news recently. SONAR denies the trade.");
			return result;
		}

		#endregion
	}
}