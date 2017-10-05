/*
         ____ _
        / ___| | __ _ _   _ _ __ ___   ___  _ __ ___
       | |   | |/ _` | | | | '_ ` _ \ / _ \| '__/ _ \
       | |___| | (_| | |_| | | | | | | (_) | | |  __/
        \____|_|\__,_|\__, |_| |_| |_|\___/|_|  \___|
                      |___/

                 Mine just wait the chance.

               ---- Copyright 2016 ZYXW ----
                 Author: Yumenosuke Koukata
 */

using System;
using System.Collections.Generic;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Indicators;
using cAlgo.Indicators;

namespace cAlgo {
	[Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
	public class CLAYMORE : Robot {
		[Parameter("Rick Alloc (%)", DefaultValue = 0, MinValue = 0, MaxValue = 100, Step = 1)]
		public int RiskPercentage { get; set; }

		[Parameter("Stop Loss (pips)", DefaultValue = 50, MinValue = 1)]
		public int StopLossInPips { get; set; }

		[Parameter("Take Profit (pips)", DefaultValue = 50, MinValue = 1)]
		public int TakeProfitInPips { get; set; }

		[Parameter("Trailing Trigger (pips)", DefaultValue = 10, MinValue = 0)]
		public double TrailingTrigger { get; set; }

		[Parameter("Trailing Stop (pips)", DefaultValue = 20, MinValue = 0)]
		public double TrailingStop { get; set; }

		[Parameter("Allowed Slippage (pips)", DefaultValue = 1, MinValue = 1)]
		public int AllowedSlippageInPips { get; set; }

		[Parameter("Max Position Count", DefaultValue = 5, MinValue = 1, Step = 1)]
		public int MaxPositions { get; set; }

		[Parameter("Frequency (min)", DefaultValue = 10, MinValue = 0, Step = 1)]
		public double Frequency { get; set; }

		[Parameter("Bull&Bear Periods", DefaultValue = 12, MinValue = 2)]
		public int BullBearPeriods { get; set; }

		[Parameter("Bull&Bear MA Type", DefaultValue = MovingAverageType.Exponential)]
		public MovingAverageType BullBearMovingAverageType { get; set; }

		[Parameter("Damiani Viscosity", DefaultValue = 13, MinValue = 0)]
		public int DamianiViscosity { get; set; }

		[Parameter("Damiani Sedimentation", DefaultValue = 50, MinValue = 1)]
		public int DamianiSedimentation { get; set; }

		[Parameter("Damiani Threshold Level", DefaultValue = 1.3, MinValue = 0)]
		public double DamianiThresholdLevel { get; set; }

		private BullsandBears bullBear;
		private Damiani_volatmeter_Indicator damiani;
		private List<Position> trailingPositions = new List<Position>();

		protected override void OnStart() {
			bullBear = Indicators.GetIndicator<BullsandBears>
				(MarketSeries.Close, false, BullBearPeriods, BullBearMovingAverageType);
			damiani = Indicators.GetIndicator<Damiani_volatmeter_Indicator>
				(DamianiViscosity, DamianiSedimentation, DamianiThresholdLevel, false);
			Positions.Opened += OnPositionOpened;
			Positions.Closed += OnPositionClosed;
		}

		protected override void OnStop() {
			Positions.Opened -= OnPositionOpened;
			Positions.Closed -= OnPositionClosed;
		}

		protected override void OnTick() {
			trailingPositions.ForEach(position => {
				if (Symbol.Code != position.SymbolCode) return;
				if (position.TradeType == TradeType.Sell && position.StopLoss == null)
					ModifyPosition(position, position.EntryPrice + StopLossInPips*Symbol.PipSize, null);
				if (position.TradeType == TradeType.Buy && position.StopLoss == null)
					ModifyPosition(position, position.EntryPrice - StopLossInPips*Symbol.PipSize, null);

				if (position.GrossProfit <= 0) return;

				if (position.TradeType == TradeType.Sell) {
					var profit = position.GrossProfit + position.Commissions -
								TrailingStop*Symbol.VolumeToQuantity(position.Volume);
					if (profit > 0) {
						var stopLossPrice = Symbol.Bid + TrailingStop*Symbol.PipSize;
						if (stopLossPrice < position.StopLoss && stopLossPrice < position.EntryPrice) {
							if (stopLossPrice - Symbol.Bid > 0)
								ModifyPosition(position, stopLossPrice, position.TakeProfit);
						}
					}
				} else {
					var profit = position.GrossProfit + position.Commissions -
								TrailingStop*Symbol.VolumeToQuantity(position.Volume);

					if (profit > 0) {
						var stopLossPrice = Symbol.Ask - TrailingStop*Symbol.PipSize;
						if (stopLossPrice > position.StopLoss && stopLossPrice > position.EntryPrice)
							if (stopLossPrice - Symbol.Ask < 0)
								ModifyPosition(position, stopLossPrice, position.TakeProfit);
					}
				}
			});
		}

		protected override void OnBar() {
			var isRangeMarket = damiani.ThresholdBuffer.LastValue > damiani.VolT.LastValue;
			if (isRangeMarket && CheckPositions()) {
				var isBullStronger = bullBear.Bulls.LastValue + bullBear.Bears.LastValue > 0;
				var tradeType = isBullStronger ? TradeType.Buy : TradeType.Sell;
				ExecuteOrder(tradeType);
			}
		}

		private void OnPositionOpened(PositionOpenedEventArgs positionOpenedEventArgs) {
			var p = positionOpenedEventArgs.Position;
			if (p.Label == GetOrderLabel())
				trailingPositions.Add(p);
		}

		private void OnPositionClosed(PositionClosedEventArgs positionClosedEventArgs) {
			var p = positionClosedEventArgs.Position;
			if (p.Label == GetOrderLabel())
				trailingPositions.Remove(p);
		}

		private bool CheckPositions() {
			var positions = Positions.FindAll(GetOrderLabel());
			if (positions.Length >= MaxPositions) {
				Print("Position count reaches for max now.");
				return false;
			}
			if (positions.Any() && positions.Select(p => DateTime.Parse(p.Comment)).Max().AddMinutes(Frequency) > Time) {
				Print("Not spend enough minutes since last order.");
				return false;
			}
			return true;
		}

		private void ExecuteOrder(TradeType tradeType) {
			var marginVolume = Account.FreeMargin*(RiskPercentage/100d);
			var maxLost = StopLossInPips*Symbol.PipValue*Symbol.LotSize;
			var quantity = marginVolume/maxLost;
			var volume = Symbol.QuantityToVolume(quantity); // lot -> volume
			var normalized = Symbol.NormalizeVolume(volume, RoundingMode.Down);
			ExecuteMarketOrder(tradeType, Symbol, normalized, GetOrderLabel(),
				StopLossInPips, null, AllowedSlippageInPips, Time.ToString("u"));
		}

		private string GetOrderLabel() {
			return string.Format("{0} ({1})", GetType().Name, Symbol.Code);
		}
	}

	public static class Extensions {
		public static IEnumerable<int> Range(this int from, int count) {
			return Enumerable.Range(from, count);
		}

		public static IEnumerable<int> RangeTo(this int from, int to) {
			if (from > to) return Enumerable.Empty<int>();
			return Enumerable.Range(from, to - from + 1);
		}

		public static IEnumerable<IEnumerable<T>> each_cons<T>(this IEnumerable<T> enumerable, int length) {
			for (var i = 0; i < enumerable.Count() - length + 1; i++) {
				yield return enumerable.Skip(i).Take(length);
			}
		}
	}
}