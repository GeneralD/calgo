using System.Linq;
using cAlgo.API;
using cAlgo.API.Indicators;

namespace cAlgo {
	[Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
	public class CrossTrend : Robot {

		// ReSharper disable MemberCanBePrivate.Global
		// ReSharper disable UnusedAutoPropertyAccessor.Global
		// ReSharper disable UnusedAutoPropertyAccessor.Local
		#region Trading
		[Parameter("Trading Volume", DefaultValue = 0.1, MinValue = 0.01, MaxValue = 10)]
		public double TradingPips { get; set; }

		[Parameter("Trading Risk", DefaultValue = 1, MinValue = 0, MaxValue = 100)]
		public double TradingRisk { get; set; }

		[Parameter("TakeProfit Pips", DefaultValue = 35, MinValue = 5, MaxValue = 100, Step = 1)]
		public double StopLossInPips { get; set; }

		[Parameter("StopLoss Pips", DefaultValue = 35, MinValue = 5, MaxValue = 100, Step = 1)]
		public double TakeProfitInPips { get; set; }

		[Parameter("Trailing Stop", DefaultValue = true)]
		
		private bool HasTrailingStop { get; set; }

		[Parameter("Instance Identifier", DefaultValue = "CrossTrend")]
		private string InstanceIdentifier { get; set; }
		#endregion

		#region Indicator Params
		[Parameter("BB MA Type", DefaultValue = MovingAverageType.Simple)]
		public MovingAverageType BollingerBandMovingAverageType { get; set; }

		[Parameter("BB Period", DefaultValue = 20, MinValue = 16, MaxValue = 24, Step = 1)]
		public int BollingerBandPeriod { get; set; }

		[Parameter("BB Standard Deviation", DefaultValue = 2.0, MinValue = 1.7, MaxValue = 2.3, Step = 0.1)]
		public double BollingerBandStandardDeviation { get; set; }

		[Parameter("PO MA Type", DefaultValue = MovingAverageType.TimeSeries)]
		public MovingAverageType PerfectOrderMovingAverageType { get; set; }

		[Parameter("PO Short Period", DefaultValue = 20, MinValue = 17, MaxValue = 23, Step = 1)]
		public int PerfectOrderShortPeriod { get; set; }

		[Parameter("PO Middle Period", DefaultValue = 50, MinValue = 44, MaxValue = 56, Step = 2)]
		public int PerfectOrderMiddlePeriod { get; set; }

		[Parameter("PO Long Period", DefaultValue = 200, MinValue = 185, MaxValue = 215, Step = 5)]
		public int PerfectOrderLongPeriod { get; set; }

		[Parameter("MACD Long Cycle", DefaultValue = 26, MinValue = 26, MaxValue = 32, Step = 1)]
		public int MacdLongCycle { get; set; }

		[Parameter("MACD Short Cycle", DefaultValue = 20, MinValue = 16, MaxValue = 24, Step = 1)]
		public int MacdShortCycle { get; set; }

		[Parameter("MACD Signal Period", DefaultValue = 16, MinValue = 9, MaxValue = 16, Step = 1)]
		public int MacdSignalPeriod { get; set; }
		#endregion

		#region Trade Conditions
		[Parameter("Setting TimeZone", DefaultValue = +9, MinValue = -12, MaxValue = +12)]
		public int UtfDiff { get; set; }

		[Parameter("When Resume Trading", DefaultValue = 16, MinValue = 0, MaxValue = 24)]
		public int TradingResumeHour { get; set; }

		[Parameter("When Pause Trading", DefaultValue = 24, MinValue = 0, MaxValue = 24)]
		public int TradingPauseHour { get; set; }

		[Parameter("Min Band Width (Symbol 1)", DefaultValue = 0.003d, MinValue = 0d, MaxValue = 0.01d, Step = 0.0001)]
		public double MinBollingerBandWidth1 { get; set; }

		[Parameter("Min Band Width (Symbol 2)", DefaultValue = 0.003d, MinValue = 0d, MaxValue = 0.01d, Step = 0.0001)]
		public double MinBollingerBandWidth2 { get; set; }

		[Parameter("Is Symbol 1 Trand Leader", DefaultValue = true)]
		public bool Symbol1IsMoreTrendy { get; set; }

		[Parameter("Min Diff PO Short and Middle", DefaultValue = 3, MinValue = 0, MaxValue = 20, Step = 1)] // In pips
		public double MinPerfectOrderBetween1And2 { get; set; }

		[Parameter("Min Diff PO Middle and Long", DefaultValue = 3, MinValue = 0, MaxValue = 20, Step = 1)] // In pips
		public double MinPerfectOrderBetween2And3 { get; set; }

		[Parameter("Allowed Lag in Number of Candle", DefaultValue = 3, MinValue = 1, MaxValue = 6, Step = 1)]
		public int AllowedLag { get; set; }
		#endregion
		// ReSharper restore MemberCanBePrivate.Global
		// ReSharper restore UnusedAutoPropertyAccessor.Global
		// ReSharper restore UnusedAutoPropertyAccessor.Local

		private BollingerBands _bollinger1, _bollinger2;
		private PerfectOrder _perfectOrder;
		private MacdCrossOver _macd;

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
			var usdSymbols = Symbols.Where(s => s.Contains("USD")).ToList();

			var symbolName1 = usdSymbols.FirstOrDefault(s => s.Contains(leftCurrency));
			var symbolName2 = usdSymbols.FirstOrDefault(s => s.Contains(rightCurrency));

			Print($"{Symbols.Count} Symbols, {usdSymbols.Count()} Symbols vs USD");

			if (symbolName1 == null) {
				throw new InvalidSymbolException($"Symbol {leftCurrency} vs {"USD"} is not found.");
			}

			if (symbolName2 == null) {
				throw new InvalidSymbolException($"Symbol {rightCurrency} vs {"USD"} is not found.");
			}

			Print("{0} vs {1} is separated to {2}(Symbol 1) and {3}(Symbol 2).", leftCurrency, rightCurrency, symbolName1, symbolName2);

			var series1 = MarketData.GetSeries(symbolName1, MarketSeries.TimeFrame);
			var series2 = MarketData.GetSeries(symbolName2, MarketSeries.TimeFrame);

			_bollinger1 = Indicators.BollingerBands(series1.Close, BollingerBandPeriod, BollingerBandStandardDeviation, BollingerBandMovingAverageType);
			_bollinger2 = Indicators.BollingerBands(series2.Close, BollingerBandPeriod, BollingerBandStandardDeviation, BollingerBandMovingAverageType);

			var strongerTrendSeries = Symbol1IsMoreTrendy ? series1 : series2;
			_perfectOrder = Indicators.GetIndicator<PerfectOrder>(strongerTrendSeries.Close, PerfectOrderMovingAverageType, PerfectOrderShortPeriod, PerfectOrderMiddlePeriod, PerfectOrderLongPeriod);

			var weekTrendSeries = !Symbol1IsMoreTrendy ? series1 : series2;
			_macd = Indicators.MacdCrossOver(weekTrendSeries.Close, MacdLongCycle, MacdShortCycle, MacdSignalPeriod);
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
			ExecuteOrder(tradeType.Value, TradingRisk, TradingPips, StopLossInPips, TakeProfitInPips, HasTrailingStop, InstanceIdentifier);
		}

		protected override void OnStop() {
			// Put your deinitialization logic here
		}

		private bool IsItTimeToTrade() {
			var hour = (Time.Hour + UtfDiff + 24) % 24;
			if (hour < TradingResumeHour) return false;
			if (hour > TradingPauseHour) return false;
			return true;
		}

		private TradeType? TradeSignalWithMACD() {
			var toBuy = _macd.MACD.HasCrossedAbove(_macd.Signal, AllowedLag);
			var toSell = _macd.MACD.HasCrossedBelow(_macd.Signal, AllowedLag);
			if (toBuy && !toSell) return TradeType.Buy;
			if (toSell && !toBuy) return TradeType.Sell;
			return null;
		}

		private bool IsPerfectOrderConditionPassed(TradeType tradeType) {
			var diff1 = _perfectOrder.MovingAverage1.LastValue - _perfectOrder.MovingAverage2.LastValue;
			var diff2 = _perfectOrder.MovingAverage2.LastValue - _perfectOrder.MovingAverage3.LastValue;

			if (Symbol.DoesAffectToSameDirectionWith(_perfectOrder.Symbol)) {
				diff1 *= -1;
				diff2 *= -1;
			}

			if (diff1 < MinPerfectOrderBetween1And2 * _perfectOrder.Symbol.PipValue) return false;
			if (diff2 < MinPerfectOrderBetween2And3 * _perfectOrder.Symbol.PipValue) return false;

			return true;
		}

		private bool IsBandWidthConditionPassed() {
			if (_bollinger1.LastWidth() < MinBollingerBandWidth1) return false;
			if (_bollinger2.LastWidth() < MinBollingerBandWidth2) return false;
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
