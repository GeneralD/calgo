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



                 -- Copyright 2016 ZYXW --
 */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using cAlgo.API;
using cAlgo.Indicators;
using TDCombo = cAlgo.TDComboMkII4EA;
using Radar = cAlgo.DailyFxNews4EA;

namespace cAlgo {
	[SuppressMessage("ReSharper", "InconsistentNaming")]
	[Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
	public class iCombi5th : Robot {
		#region Parameters

		#region Base Settings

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

		[Parameter("K | CdTP = PipsATR * K", DefaultValue = 2, MinValue = .1, MaxValue = 10, Step = .1)]
		public double Var1 { get; set; }

		[Parameter("R | CdSL = CdTP * R", DefaultValue = 1, MinValue = .5, MaxValue = 2, Step = .01)]
		public double Var2 { get; set; }

		[Parameter("K' | SuTP = SuBoxHeight * K'", DefaultValue = .5, MinValue = 0, MaxValue = 1, Step = .1)]
		public double Var3 { get; set; }

		[Parameter("R' | SuSL = SuTP * R'", DefaultValue = 1, MinValue = 0.5, MaxValue = 2, Step = .01)]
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

		[Parameter("TDCombo: Intersection From (LongTrade)", DefaultValue = 9, MinValue = 4, MaxValue = 21, Step = 1)]
		public int LongTradeTDComboIntersectionFrom { get; set; }

		[Parameter("TDCombo: Intersection From (ShortTrade)", DefaultValue = 9, MinValue = 4, MaxValue = 21, Step = 1)]
		public int ShortTradeTDComboIntersectionFrom { get; set; }

		[Parameter("PipsATR: Min (Setup)", DefaultValue = 10, MinValue = 0, MaxValue = 1000, Step = 0.1)]
		public double TradeOnSetupATRMin { get; set; }

		[Parameter("PipsATR: Min (Countdown)", DefaultValue = 20, MinValue = 0, MaxValue = 1000, Step = 0.1)]
		public double TradeOnCountdownATRMin { get; set; }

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

		[Parameter("TD Combo: Termination Count", DefaultValue = true)]
		public bool TerminationCount { get; set; }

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

		[Parameter("Instance Identifier", DefaultValue = 1)]
		public int MagicNumber { get; set; }

		[Parameter("Comment", DefaultValue = "Opened by iCombi")]
		public string Comment { get; set; }

		#endregion

		#endregion

		private DeMarker demarker;
		private TDCombo tdCombo;
		private PipsATRIndicator atr;
		private ZigZag zigzag;
		private Radar radar;

		#region Lifecycle Methods

		protected override void OnStart() {
			Positions.Opened += OnPositionOpened;
			Positions.Closed += OnPositionClosed;

			// init indicators
			demarker = Indicators.GetIndicator<DeMarker>(DeMarkerPeriod);
			tdCombo = Indicators.GetIndicator<TDCombo>
				(TDComboSetupLength, TDComboCountdownLength, TDComboVer2, Recycle, RecycleBasedOnRange, TerminationCount,
					TDComboSetupLength, TDComboCountdownLength, TDComboVer2, Recycle, RecycleBasedOnRange, TerminationCount);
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
		}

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
			if (!CheckRadar()) return;
			switch (state) {
				case TDCombo.State.BuySetupped:
					if (LongTradeWithSetup && CheckIntersection(index, state) && CheckDeMarker(state) && CheckATR(true))
						ExecuteOrder(TradeType.Buy, true);
					break;
				case TDCombo.State.SellSetupped:
					if (ShortTradeWithSetup && CheckIntersection(index, state) && CheckDeMarker(state) && CheckATR(true))
						ExecuteOrder(TradeType.Sell, true);
					break;
			}
		}

		// ReSharper disable once UnusedParameter.Local

		private void OnTDComboCountdownFinished(int index, TDCombo.State state) {
			if (!CheckRadar()) return;

			switch (state) {
				case TDCombo.State.BuySetupped:
					if (LongTradeWithCountdown && CheckDeMarker(state) && CheckATR(false))
						ExecuteOrder(TradeType.Buy, false);
					break;
				case TDCombo.State.SellSetupped:
					if (ShortTradeWithCountdown && CheckDeMarker(state) && CheckATR(false))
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
		/// Executes order.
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
			} else {
				normalized = Symbol.NormalizeVolume(volume, RoundingMode.Down);
			}

			ExecuteMarketOrder(tradeType, Symbol, normalized, label,
				StopLossInPips(isSetup), TakeProfitInPips(isSetup), AllowedSlippageInPips, Comment);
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
				for (var i = 0; i < zigzag.MarketSeries.Open.Count && p.EntryTime < zigzag.MarketSeries.OpenTime.Last(i); i++)
					entryIndexAgo = i;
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

			Print("DeMarker: trade type is {0}, value is {1:0.###}, filter range is [{2:0.##}, {3:0.##}], result is '{4}'",
				state == TDCombo.State.BuySetupped ? "Long" : "Short", v,
				state == TDCombo.State.BuySetupped ? LongTradeDeMarkerMin : ShortTradeDeMarkerMin,
				state == TDCombo.State.BuySetupped ? LongTradeDeMarkerMax : ShortTradeDeMarkerMax, result ? "passed" : "blocked");

			return result;
		}

		/// <summary>
		/// Check current market with ATR.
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

		private
			bool CheckRadar() {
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

		#endregion
	}
}