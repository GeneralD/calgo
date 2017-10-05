using System;
using System.Collections.Generic;
using cAlgo.API;
using cAlgo.API.Indicators;

namespace cAlgo {
	[Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
	public class TheHedge : Robot {
		[Parameter("Risk Allocation (%)", DefaultValue = 10, MinValue = 0, Step = 1)]
		public double RiskAllocPercentage { get; set; }

		[Parameter("StopLoss (pips)", DefaultValue = 3, MinValue = 1, Step = .1)]
		public double StopLossInPips { get; set; }

		[Parameter("Slippage (pips)", DefaultValue = 7, MinValue = 1, MaxValue = 15, Step = 1)]
		public double SlippageInPips { get; set; }

		[Parameter("Trailing Trigger (pips)", DefaultValue = 3, MinValue = 1, MaxValue = 70, Step = .1)]
		public double TrailingTriggerInPips { get; set; }

		[Parameter("Trailing Stop (pips)", DefaultValue = 2, MinValue = 1, MaxValue = 50, Step = .1)]
		public double TrailingStopInPips { get; set; }

		[Parameter("Band Periods", DefaultValue = 20, MinValue = 1, MaxValue = 100, Step = 1)]
		public int BandPeriods { get; set; }

		[Parameter("Band Deviations", DefaultValue = 2, MinValue = 0, MaxValue = 5, Step = .1)]
		public double BandDeviations { get; set; }

		[Parameter("Band MovingAverage Type", DefaultValue = MovingAverageType.Simple)]
		public MovingAverageType BandMAType { get; set; }

		[Parameter("Interval Bars", DefaultValue = 5, MinValue = 1, MaxValue = 50, Step = 1)]
		public int IntervalBars { get; set; }

		private BollingerBands band;
		private readonly List<Position> trailingPositions = new List<Position>();
		private int lastTriggeredIndex;

		protected override void OnStart() {
			band = Indicators.BollingerBands(MarketSeries.Close, BandPeriods, BandDeviations, BandMAType);

			Positions.Opened += OnPositionOpened;
			Positions.Closed += OnPositionClosed;
		}

		protected override void OnStop() {
			Positions.Opened -= OnPositionOpened;
			Positions.Closed -= OnPositionClosed;
		}

		protected override void OnTick() {
			AdjustTrailingStops(trailingPositions, TrailingTriggerInPips, TrailingStopInPips);
		}

		protected override void OnBar() {
			var v = MarketSeries.Close.LastValue;

			if (v < band.Bottom.Last(1) || band.Top.Last(1) < v) {
				var index = MarketSeries.Close.Count - 1;
				if (index - lastTriggeredIndex > IntervalBars) {
					lastTriggeredIndex = index;
					DualOrder(RiskAllocPercentage, StopLossInPips);
				}
			}
		}

		private void OnPositionOpened(PositionOpenedEventArgs args) {
			var newPosition = args.Position;
			if (OpenedByThisRobot(newPosition)) {
				trailingPositions.Add(newPosition);
			}
		}

		private void OnPositionClosed(PositionClosedEventArgs args) {
			trailingPositions.Remove(args.Position);
		}

		private bool OpenedByThisRobot(Position position) {
			var labelStart = string.Format("{0}({1})", Symbol, TimeFrame);
			return position.Label.StartsWith(labelStart);
		}

		/// <summary>
		/// Adjust trailing stops
		/// </summary>
		/// <param name="pos"></param>
		/// <param name="triggerPips"></param>
		/// <param name="trailingPips"></param>
		private void AdjustTrailingStops(IEnumerable<Position> pos, double triggerPips, double trailingPips) {
			foreach (var p in pos) {
				switch (p.TradeType) {
					case TradeType.Buy: {
						var distance = Symbol.Bid - p.EntryPrice;
						if (distance >= triggerPips*Symbol.PipSize) {
							var newStopLossPrice = Math.Round(Symbol.Bid - trailingPips*Symbol.PipSize, Symbol.Digits);
							if (p.StopLoss == null || newStopLossPrice > p.StopLoss)
								ModifyPosition(p, newStopLossPrice, p.TakeProfit);
						}
					}
						break;

					case TradeType.Sell: {
						var distance = p.EntryPrice - Symbol.Ask;
						if (distance >= triggerPips*Symbol.PipSize) {
							var newStopLossPrice = Math.Round(Symbol.Ask + trailingPips*Symbol.PipSize, Symbol.Digits);
							if (p.StopLoss == null || newStopLossPrice < p.StopLoss)
								ModifyPosition(p, newStopLossPrice, p.TakeProfit);
						}
					}
						break;
				}
			}
		}

		/// <summary>
		/// Execute both buy order and sell order
		/// </summary>
		/// <param name="riskAllocPercentage"></param>
		/// <param name="stopLossInPips"></param>
		/// <param name="level"></param>
		private void DualOrder(double riskAllocPercentage, double stopLossInPips) {
			if (!(riskAllocPercentage > 0)) return;
			var marginVolume = Account.FreeMargin*(riskAllocPercentage/100d);
			var maxLost = stopLossInPips*Symbol.PipValue*Symbol.LotSize;
			var quantity = marginVolume/maxLost;
			var volume = Symbol.QuantityToVolume(quantity); // lot -> volume
			volume = Symbol.NormalizeVolume(volume);
			var label = string.Format("{0}({1})", Symbol, TimeFrame);
			var comment = "";

			ExecuteMarketOrderAsync(TradeType.Buy, Symbol, volume, label, stopLossInPips, null, SlippageInPips, comment);
			ExecuteMarketOrderAsync(TradeType.Sell, Symbol, volume, label, stopLossInPips, null, SlippageInPips, comment);
		}
	}
}