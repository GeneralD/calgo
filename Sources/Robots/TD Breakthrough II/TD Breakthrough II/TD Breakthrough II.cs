using System;
using System.Linq;
using System.Reflection.Emit;
using cAlgo.API;
using cAlgo.Indicators;

namespace cAlgo {
	[Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
	public class TDBreakthrough : Robot {
		[Parameter("Risk Percentage (%)", DefaultValue = 10, MinValue = 0, MaxValue = 100, Step = 1)]
		public double RiskAllocation { get; set; }

		[Parameter("StopLoss (pips)", DefaultValue = 50, MinValue = 1, MaxValue = 200, Step = 1)]
		public double StopLoss { get; set; }

		[Parameter("TakeProfit (pips)", DefaultValue = 50, MinValue = 1, MaxValue = 200, Step = 1)]
		public double TakeProfit { get; set; }

		[Parameter("Allowed Slippage (pips)", DefaultValue = 3, MinValue = 1, MaxValue = 10, Step = 1)]
		public double MarketRange { get; set; }

		[Parameter("TDMA High-Low Periods", DefaultValue = 13, MinValue = 6, MaxValue = 20, Step = 1)]
		public int HighsLowsPeriods { get; set; }

		[Parameter("TDMA Allowed Gap Periods", DefaultValue = 3, MinValue = 1, MaxValue = 6, Step = 1)]
		public int AllowedGapPeriods { get; set; }

		[Parameter("TDMA Periods", DefaultValue = 5, MinValue = 1, MaxValue = 10, Step = 1)]
		public int AveragesPeriods { get; set; }

		[Parameter("Open Margin (pips)", DefaultValue = 2, MinValue = 0, MaxValue = 15, Step = 0.1)]
		public double Margin { get; set; }

		[Parameter("Close Margin (pips)", DefaultValue = 10, MinValue = 0, MaxValue = 20, Step = 0.1)]
		public double CloseMargin { get; set; }

		[Parameter("DeMarker Periods", DefaultValue = 14, MinValue = 9, MaxValue = 20, Step = 1)]
		public int DeMarkerPeriods { get; set; }

		[Parameter("DeMarker MA Type", DefaultValue = MovingAverageType.Simple)]
		public MovingAverageType DeMarkerMAType { get; set; }

		[Parameter("DeMarker Min (Long)", DefaultValue = 0.25, MinValue = 0, MaxValue = 1, Step = 0.01d)]
		public double LongDeMarkerMin { get; set; }

		[Parameter("DeMarker Max (Long)", DefaultValue = 0.45, MinValue = 0, MaxValue = 1, Step = 0.01d)]
		public double LongDeMarkerMax { get; set; }

		[Parameter("DeMarker Min (Short)", DefaultValue = 0.55, MinValue = 0, MaxValue = 1, Step = 0.01d)]
		public double ShortDeMarkerMin { get; set; }

		[Parameter("DeMarker Max (Short)", DefaultValue = 0.75, MinValue = 0, MaxValue = 1, Step = 0.01d)]
		public double ShortDeMarkerMax { get; set; }

		[Parameter("Max Position Count", DefaultValue = 5, MinValue = 1, MaxValue = 10, Step = 1)]
		public int MaxPositions { get; set; }

		[Parameter("Instance Identifier", DefaultValue = "Instance 1")]
		public string Identifier { get; set; }

		private IndicatorDataSeries high;
		private IndicatorDataSeries low;
		private IndicatorDataSeries dm;
		private bool activeHigh;
		private bool activeLow;

		protected override void OnStart() {
			var tdma = Indicators.GetIndicator<TDMovingAverage>(HighsLowsPeriods, AllowedGapPeriods, AveragesPeriods);
			high = tdma.RangeHigh;
			low = tdma.RangeLow;
			var demarker = Indicators.GetIndicator<DeMarkerMkII>(DeMarkerPeriods, DeMarkerMAType);
			dm = demarker.Result;
		}

		protected override void OnTick() {
			var nowVal = MarketSeries.Close.LastValue;
			if (activeHigh && nowVal > high.LastValue + Margin*Symbol.PipSize) {
				activeHigh = false;
				ExecuteOrder(TradeType.Buy);
			}
			if (activeLow && nowVal < low.LastValue - Margin*Symbol.PipSize) {
				activeLow = false;
				ExecuteOrder(TradeType.Sell);
			}

			if (nowVal > high.LastValue + CloseMargin*Symbol.PipSize) ClosePositions(TradeType.Sell);
			if (nowVal < low.LastValue - CloseMargin*Symbol.PipSize) ClosePositions(TradeType.Buy);
		}

		protected override void OnBar() {
			activeHigh |= !(high.Last(1) > 0) && high.Last(0) > 0;
			activeLow |= !(low.Last(1) > 0) && low.Last(0) > 0;
		}

		public string PositionLabel {
			get { return string.Format("{0}/{1}/{2}/{3}", GetType(), Symbol.Code, TimeFrame, Identifier); }
		}

		private void ExecuteOrder(TradeType tradeType) {
			if (!CheckDeMarker(tradeType)) return;
			if (Positions.Count(p => p.Label == PositionLabel) >= MaxPositions) return;

			var marginVolume = Account.FreeMargin*(RiskAllocation/100d);
			var maxLost = StopLoss*Symbol.PipValue*Symbol.LotSize;
			var quantity = marginVolume/maxLost;
			var volume = Symbol.QuantityToVolume(quantity);
			var normalized = Symbol.NormalizeVolume(volume);
			ExecuteMarketOrder(tradeType, Symbol, normalized, PositionLabel, StopLoss, TakeProfit, MarketRange);
		}

		private void ClosePositions(TradeType tradeType) {
			Positions.Where(p => p.Label == PositionLabel)
				.Where(p => p.TradeType == tradeType)
				.ToList().ForEach(p => ClosePosition(p));
		}

		private bool CheckDeMarker(TradeType tradeType) {
			var v = dm.LastValue;
			switch (tradeType) {
				case TradeType.Buy:
					return LongDeMarkerMin <= v && v <= LongDeMarkerMax;
				case TradeType.Sell:
					return ShortDeMarkerMin <= v && v <= ShortDeMarkerMax;
			}
			return false;
		}
	}
}