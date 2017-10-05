/*
    ██        ▄▄▄▄                       ▄▄           ██              
    ▀▀      ██▀▀▀▀█                      ██           ▀▀              
  ████     ██▀        ▄████▄   ████▄██▄  ██▄███▄    ████              
    ██     ██        ██▀  ▀██  ██ ██ ██  ██▀  ▀██     ██              
    ██     ██▄       ██    ██  ██ ██ ██  ██    ██     ██              
 ▄▄▄██▄▄▄   ██▄▄▄▄█  ▀██▄▄██▀  ██ ██ ██  ███▄▄██▀  ▄▄▄██▄▄▄           
 ▀▀▀▀▀▀▀▀     ▀▀▀▀     ▀▀▀▀    ▀▀ ▀▀ ▀▀  ▀▀ ▀▀▀    ▀▀▀▀▀▀▀▀           
                                                                      
                                                                      
                                                                      
  ▄▄▄▄▄                    ▄▄           
 █▀▀▀▀██▄                  ██      Finds a turning point 
      ▄██   ██▄████   ▄███▄██	   of the Market and my life.
   █████    ██▀      ██▀  ▀██
      ▀██   ██       ██    ██      Algorithm:    yasushi-i
 █▄▄▄▄██▀   ██       ▀██▄▄███	   Arrange/Code: yumenosuke-k
  ▀▀▀▀▀     ▀▀         ▀▀▀ ▀▀
                                         
                                                                 
                                                                 
  ▄▄▄▄▄▄
  ▀▀██▀▀                                             ██
    ██     ████▄██▄  ██▄███▄    ▄█████▄   ▄█████▄  ███████
    ██     ██ ██ ██  ██▀  ▀██   ▀ ▄▄▄██  ██▀    ▀    ██
    ██     ██ ██ ██  ██    ██  ▄██▀▀▀██  ██          ██
  ▄▄██▄▄   ██ ██ ██  ███▄▄██▀  ██▄▄▄███  ▀██▄▄▄▄█    ██▄▄▄
  ▀▀▀▀▀▀   ▀▀ ▀▀ ▀▀  ██ ▀▀▀     ▀▀▀▀ ▀▀    ▀▀▀▀▀      ▀▀▀▀
                     ██
                     
 

                 -- Copyright 2016 ZYXW --
 */

using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using cAlgo.API;
using cAlgo.Indicators;
using TDCombo = cAlgo.TDComboMkII4EA;
using Radar = cAlgo.DailyFxNews4EA;

namespace cAlgo {
	[SuppressMessage("ReSharper", "InconsistentNaming")]
	[Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
	public class iCombi3rd : Robot {
		#region Parameters

		#region Market Stages

		[Parameter("======== Market Stages ========", DefaultValue = "=======")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("No Needed, Unused.")]
		public string Space0 { get; set; }

		[Parameter("Local Time (UTC±)", DefaultValue = 9, MinValue = -24, MaxValue = 24, Step = 1)]
		public int LocalTimeDiff { get; set; }

		[Parameter("1st Stage Start (Hour)", DefaultValue = 0, MinValue = 0, MaxValue = 23, Step = 1)]
		public int Stage1Start { get; set; }

		[Parameter("2nd Stage Start (Hour)", DefaultValue = 8, MinValue = 0, MaxValue = 23, Step = 1)]
		public int Stage2Start { get; set; }

		[Parameter("3rd Stage Start (Hour)", DefaultValue = 16, MinValue = 0, MaxValue = 23, Step = 1)]
		public int Stage3Start { get; set; }

		#endregion

		#region Base Settings

		[Parameter("======== Base Settings ========", DefaultValue = "=======")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("No Needed, Unused.")]
		public string Space1 { get; set; }

		[Parameter("1st Stop Loss (pips)", DefaultValue = 20, MinValue = 1, MaxValue = 100, Step = 1)]
		public int StopLossInPips1 { get; set; }

		[Parameter("1st Take Profit (pips)", DefaultValue = 40, MinValue = 1, MaxValue = 100, Step = 1)]
		public int TakeProfitInPips1 { get; set; }

		[Parameter("2nd Stop Loss (pips)", DefaultValue = 20, MinValue = 1, MaxValue = 100, Step = 1)]
		public int StopLossInPips2 { get; set; }

		[Parameter("2nd Take Profit (pips)", DefaultValue = 40, MinValue = 1, MaxValue = 100, Step = 1)]
		public int TakeProfitInPips2 { get; set; }

		[Parameter("3rd Stop Loss (pips)", DefaultValue = 20, MinValue = 1, MaxValue = 100, Step = 1)]
		public int StopLossInPips3 { get; set; }

		[Parameter("3rd Take Profit (pips)", DefaultValue = 40, MinValue = 1, MaxValue = 100, Step = 1)]
		public int TakeProfitInPips3 { get; set; }

		[Parameter("Allowed Slippage (pips)", DefaultValue = 4, MinValue = 1, MaxValue = 20, Step = 1)]
		public int AllowedSlippageInPips { get; set; }

		[Parameter("Risk Allocation (%)", DefaultValue = 15, MinValue = 0, MaxValue = 100, Step = 1)]
		public int RiskAllocPercentage { get; set; }

		[Parameter("Max Position Count", DefaultValue = 1, MinValue = 1, MaxValue = 10, Step = 1)]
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

		[Parameter("TDCombo: Intersection From (LongTrade)", DefaultValue = 9, MinValue = 4, MaxValue = 21, Step = 1)]
		public int LongTradeTDComboIntersectionFrom { get; set; }

		[Parameter("TDCombo: Intersection From (ShortTrade)", DefaultValue = 9, MinValue = 4, MaxValue = 21, Step = 1)]
		public int ShortTradeTDComboIntersectionFrom { get; set; }

		#endregion

		#region Algorithm Options

		[Parameter("======== Algorithm Options ========", DefaultValue = "=======")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("No Needed, Unused.")]
		public string Space4 { get; set; }

		[Parameter("DeMarker: Period", DefaultValue = 14, MinValue = 1, MaxValue = 50, Step = 1)]
		public int DeMarkerPeriod { get; set; }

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

		#endregion

		private DeMarker demarker;
		private TDCombo tdCombo;
		private Radar radar;

		#region Lifecycle Methods

		protected override void OnStart() {
			Positions.Opened += OnPositionOpened;
			Positions.Closed += OnPositionClosed;

			// init indicators
			demarker = Indicators.GetIndicator<DeMarker>(DeMarkerPeriod);
			tdCombo = Indicators.GetIndicator<TDCombo>
				(TDComboSetupLength, TDComboCountdownLength, TDComboVer2, Recycle, RecycleBasedOnRange, false,
					TDComboSetupLength, TDComboCountdownLength, TDComboVer2, Recycle, RecycleBasedOnRange, false);

			if (SonarEnabled)
				radar = Indicators.GetIndicator<Radar>(SonarSymbolFilter,
					SonarPauseBeforeLowImportanceNews, SonarResumeAfterLowImportanceNews,
					SonarPauseBeforeMediumImportanceNews, SonarResumeAfterMediumImportanceNews,
					SonarPauseBeforeHighImportanceNews, SonarResumeAfterHighImportanceNews,
					false);
		}

		protected override void OnTick() {}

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

		private void OnTDComboSetupFinished(int index, TDCombo.State state) {
			if (!CheckRadar(index)) return;

			switch (state) {
				case TDCombo.State.BuySetupped:
					if (LongTradeWithSetup && CheckIntersection(index, state) && CheckDeMarker(state))
						ExecuteOrder(TradeType.Buy);
					break;
				case TDCombo.State.SellSetupped:
					if (ShortTradeWithSetup && CheckIntersection(index, state) && CheckDeMarker(state))
						ExecuteOrder(TradeType.Sell);
					break;
			}
		}

		private void OnTDComboCountdownFinished(int index, TDCombo.State state) {
			if (!CheckRadar(index)) return;

			switch (state) {
				case TDCombo.State.BuySetupped:
					if (LongTradeWithCountdown && CheckDeMarker(state))
						ExecuteOrder(TradeType.Buy);
					break;
				case TDCombo.State.SellSetupped:
					if (ShortTradeWithCountdown && CheckDeMarker(state))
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
			var labelStart = string.Format("{0} ({1})", GetType().Name, Symbol.Code);
			if (Positions.Select(p => p.Label).Distinct().Count(l => l.StartsWith(labelStart)) >= MaxPositions) {
				Print("Position count has already reached for max. Executing order is canceled.s");
				return;
			}
			// calculate advanced trading volume
			var marginVolume = Account.FreeMargin*(RiskAllocPercentage/100d);
			var maxLost = StopLossOfCurrentStage*Symbol.PipValue*Symbol.LotSize;
			var quantity = marginVolume/maxLost;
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
			ExecuteMarketOrder(tradeType, Symbol, normalized, label,
				StopLossOfCurrentStage, TakeProfitOfCurrentStage, AllowedSlippageInPips);
		}

		private double TakeProfitOfCurrentStage {
			get {
				var hour = (Time.Hour + LocalTimeDiff + 24)%24;
				if (hour < Stage1Start)
					return TakeProfitInPips3;
				if (hour < Stage2Start)
					return TakeProfitInPips1;
				if (hour < Stage3Start)
					return TakeProfitInPips2;
				return 0;
			}
		}

		private double StopLossOfCurrentStage {
			get {
				var hour = (Time.Hour + LocalTimeDiff + 24)%24;
				if (hour < Stage1Start)
					return StopLossInPips3;
				if (hour < Stage2Start)
					return StopLossInPips1;
				if (hour < Stage3Start)
					return StopLossInPips2;
				return 0;
			}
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
					break;
				case TDCombo.State.SellSetupped: {
					var checkFrom = setup0 + ShortTradeTDComboIntersectionFrom;
					result = setupCount < 4 || checkFrom.RangeTo(checkTo).All(i => MarketSeries.High[i - 3] < MarketSeries.Close[i]);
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
		/// <returns></returns>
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

			Print("DeMarker: trade type is {0}, value is {1:0.###}, filter range is [{2:0.##}, {3:0.##}], result is '{4}'",
				state == TDCombo.State.BuySetupped ? "Long" : "Short", v,
				state == TDCombo.State.BuySetupped ? LongTradeDeMarkerMin : ShortTradeDeMarkerMin,
				state == TDCombo.State.BuySetupped ? LongTradeDeMarkerMax : ShortTradeDeMarkerMax, result ? "passed" : "blocked");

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