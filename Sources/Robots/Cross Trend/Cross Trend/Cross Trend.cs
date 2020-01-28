using System;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Indicators;
using cAlgo.API.Internals;
using cAlgo.Indicators;
using System.Collections.Generic;

namespace cAlgo.Robots {
	[Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
	public class CrossTrend : Robot {

		#region Trading
		[Parameter("Trading Volume", DefaultValue = 0.1, MinValue = 0.01, MaxValue = 10)]
		public double TradingPips { get; set; }

		[Parameter("Trading Risk", DefaultValue = 1, MinValue = 0, MaxValue = 100)]
		public double TradingRisk { get; set; }

		[Parameter("TakeProfit Pips", DefaultValue = 35, MinValue = 5, MaxValue = 100, Step = 1)]
		public double SLInPips { get; set; }

		[Parameter("StopLoss Pips", DefaultValue = 35, MinValue = 5, MaxValue = 100, Step = 1)]
		public double TPInPips { get; set; }

		[Parameter("Trailing Stop", DefaultValue = true)]
		private bool HasTrailingStop { get; set; }

		[Parameter("Instance Identifier", DefaultValue = "CrossTrend")]
		private string InstanceIdentifier { get; set; }
		#endregion

		#region Indicator Params
		[Parameter("BB MA Type", DefaultValue = MovingAverageType.Simple)]
		public MovingAverageType BBMAType { get; set; }

		[Parameter("BB Period", DefaultValue = 20, MinValue = 16, MaxValue = 24, Step = 1)]
		public int BBPeriod { get; set; }

		[Parameter("BB Standard Deviation", DefaultValue = 2.0, MinValue = 1.7, MaxValue = 2.3, Step = 0.1)]
		public double BBStandardDeviation { get; set; }

		[Parameter("PO MA Type", DefaultValue = MovingAverageType.TimeSeries)]
		public MovingAverageType POMAType { get; set; }

		[Parameter("PO Short Period", DefaultValue = 20, MinValue = 17, MaxValue = 23, Step = 1)]
		public int POPeriod1 { get; set; }

		[Parameter("PO Middle Period", DefaultValue = 50, MinValue = 44, MaxValue = 56, Step = 2)]
		public int POPeriod2 { get; set; }

		[Parameter("PO Long Period", DefaultValue = 200, MinValue = 185, MaxValue = 215, Step = 5)]
		public int POPeriod3 { get; set; }

		[Parameter("MACD Long Cycle", DefaultValue = 26, MinValue = 26, MaxValue = 32, Step = 1)]
		public int MACDLongCycle { get; set; }

		[Parameter("MACD Short Cycle", DefaultValue = 20, MinValue = 16, MaxValue = 24, Step = 1)]
		public int MACDShortCycle { get; set; }

		[Parameter("MACD Signal Period", DefaultValue = 16, MinValue = 9, MaxValue = 16, Step = 1)]
		public int MACDSignalPeriod { get; set; }
		#endregion

		#region Trade Conditions
		[Parameter("Setting TimeZone", DefaultValue = +9, MinValue = -12, MaxValue = +12)]
		public int UTFDiff { get; set; }

		[Parameter("When Resume Trading", DefaultValue = 16, MinValue = 0, MaxValue = 24)]
		public int TradingResumeHour { get; set; }

		[Parameter("When Pause Trading", DefaultValue = 24, MinValue = 0, MaxValue = 24)]
		public int TradingPauseHour { get; set; }

		[Parameter("Min Band Width (Symbol 1)", DefaultValue = 0.003d, MinValue = 0d, MaxValue = 0.01d, Step = 0.0001)]
		public double MinBBWidth1 { get; set; }

		[Parameter("Min Band Width (Symbol 2)", DefaultValue = 0.003d, MinValue = 0d, MaxValue = 0.01d, Step = 0.0001)]
		public double MinBBWidth2 { get; set; }

		[Parameter("Is Symbol 1 Trand Leader", DefaultValue = true)]
		public bool Symbol1IsMoreTrendy { get; set; }

		[Parameter("Min Diff PO Short and Middle", DefaultValue = 3, MinValue = 0, MaxValue = 20, Step = 1)] // In pips
		public double MinPOBetween1and2 { get; set; }

		[Parameter("Min Diff PO Middle and Long", DefaultValue = 3, MinValue = 0, MaxValue = 20, Step = 1)] // In pips
		public double MinPOBetween2and3 { get; set; }

		[Parameter("Allowed Lag in Number of Candle", DefaultValue = 3, MinValue = 1, MaxValue = 6, Step = 1)]
		public int AllowedLag { get; set; }
		#endregion

		private BollingerBands bollinger1, bollinger2;
		private PerfectOrder perfectOrder;
		private MacdCrossOver macd;

		protected override void OnStart() {
			/*if (IsBacktesting) {
				throw new Exception("Backtesting doesn't support checking other symbols. So this robot is not compatible with optimization and backtesting.");
			}*/

			if (SymbolName.Contains("USD")) {
				throw new InvalidSymbolException("This symbol is already doller-straighten. Try with crossed one.");
			}

			if (SymbolName.Length != 6) {
				throw new InvalidSymbolException("This is not Forex symbol. Is this gas, oil or something like stock?");
			}

			var leftCurrency = Symbol.LeftCurrency();
			var rightCurrency = Symbol.RightCurrency();
			var usdSymbols = Symbols.Where(s => s.Contains("USD"));

			var symbolName1 = usdSymbols.FirstOrDefault(s => s.Contains(leftCurrency));
			var symbolName2 = usdSymbols.FirstOrDefault(s => s.Contains(rightCurrency));

			Print(String.Format("{0} Symbols, {1} Symbols vs USD", Symbols.Count, usdSymbols.Count()));

			if (symbolName1 == null) {
				throw new InvalidSymbolException(String.Format("Symbol {0} vs {1} is not found.", leftCurrency, "USD"));
			}

			if (symbolName2 == null) {
				throw new InvalidSymbolException(String.Format("Symbol {0} vs {1} is not found.", rightCurrency, "USD"));
			}

			Print("{0} vs {1} is separeted to {2}(Symbol 1) and {3}(Symbol 2).", leftCurrency, rightCurrency, symbolName1, symbolName2);

			var Series1 = MarketData.GetSeries(symbolName1, MarketSeries.TimeFrame);
			var Series2 = MarketData.GetSeries(symbolName2, MarketSeries.TimeFrame);

			bollinger1 = Indicators.BollingerBands(Series1.Close, BBPeriod, BBStandardDeviation, BBMAType);
			bollinger2 = Indicators.BollingerBands(Series2.Close, BBPeriod, BBStandardDeviation, BBMAType);

			var StrongerTrendSeries = Symbol1IsMoreTrendy ? Series1 : Series2;
			perfectOrder = Indicators.GetIndicator<PerfectOrder>(StrongerTrendSeries.Close, POMAType, POPeriod1, POPeriod2, POPeriod3);

			var WeekTrendSeries = !Symbol1IsMoreTrendy ? Series1 : Series2;
			macd = Indicators.MacdCrossOver(WeekTrendSeries.Close, MACDLongCycle, MACDShortCycle, MACDSignalPeriod);
		}

		protected override void OnTick() {
			// Check time
			if (!IsItTimeToTrade()) return;

			// Check signal
			var tradeType = TradeSignalWithMACD();
			if (!tradeType.HasValue) return;

			// Check filters
			if (!IsPerfectOrderConditionPassed(tradeType.Value)) return; // check trand
			if (!IsBandWidthConditionPassed()) return; // check bolatility

			var alreadyOpened = Positions.Any(position => position.Comment == InstanceIdentifier);
			if (alreadyOpened) return;

			// Order
			ExecuteOrder(tradeType.Value, TradingRisk, TradingPips, SLInPips, TPInPips, HasTrailingStop, InstanceIdentifier);
		}

		protected override void OnStop() {
			// Put your deinitialization logic here
		}

		private bool IsItTimeToTrade() {
			var hour = (Time.Hour + UTFDiff + 24) % 24;
			if (hour < TradingResumeHour) return false;
			if (hour > TradingPauseHour) return false;
			return true;
		}

		private TradeType? TradeSignalWithMACD() {
			var toBuy = macd.MACD.HasCrossedAbove(macd.Signal, AllowedLag);
			var toSell = macd.MACD.HasCrossedBelow(macd.Signal, AllowedLag);
			if (toBuy && !toSell) return TradeType.Buy;
			if (toSell && !toBuy) return TradeType.Sell;
			return null;
		}

		private bool IsPerfectOrderConditionPassed(TradeType tradeType) {
			var diff1 = perfectOrder.MA1.LastValue - perfectOrder.MA2.LastValue;
			var diff2 = perfectOrder.MA2.LastValue - perfectOrder.MA3.LastValue;

			if (Symbol.DoesAffectToSameDirectionWith(perfectOrder.Symbol)) {
				diff1 *= -1;
				diff2 *= -1;
			}

			if (diff1 < MinPOBetween1and2 * perfectOrder.Symbol.PipValue) return false;
			if (diff2 < MinPOBetween2and3 * perfectOrder.Symbol.PipValue) return false;

			return true;
		}

		private bool IsBandWidthConditionPassed() {
			if (bollinger1.LastWidth() < MinBBWidth1) return false;
			if (bollinger2.LastWidth() < MinBBWidth2) return false;
			return true;
		}

		private void ExecuteOrder(TradeType tradeType, double allocPercentage, double allocLots, double stopLossInPips, double? takeProfitInPips = null, bool trailing = false, string label = null) {
			var marginVolume = Account.FreeMargin * (allocPercentage / 100d);
			var maxLost = stopLossInPips * Symbol.PipValue * Symbol.LotSize;
			var quantity = marginVolume / maxLost + allocLots;
			var volume = Symbol.QuantityToVolumeInUnits(quantity); // lot -> volume
			var normalized = Symbol.NormalizeVolumeInUnits(volume, RoundingMode.Down);
			var timestamp = Time.ToString("yyyy-MM-dd HH:mm:ss");
			var comment = timestamp;
			ExecuteMarketOrderAsync(tradeType, Symbol.Name, volume, label, stopLossInPips, takeProfitInPips, comment, trailing, result => {
				if (result.IsSuccessful) return;
				Print(result.Error.ToString());
			});
		}
	}
}
