using System;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Indicators;
using cAlgo.API.Internals;
using cAlgo.Indicators;

namespace cAlgo.Robots {
	[Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
	public class CrossTrend : Robot {

		#region Indicator Params
		[Parameter("BB Data Source")]
		public DataSeries BBSource { get; set; }

		[Parameter("BB MAType", DefaultValue = MovingAverageType.Simple)]
		public MovingAverageType BBMAType { get; set; }

		[Parameter("BB Period", DefaultValue = 20, MinValue = 14, MaxValue = 26, Step = 1)]
		public int BBPeriod { get; set; }

		[Parameter("BB Standard Deviation", DefaultValue = 2.0, MinValue = 1.5, MaxValue = 2.5, Step = 0.1)]
		public double BBStandardDeviation { get; set; }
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
		#endregion

		private Bandwidth bandwidth1, bandwidth2;
		private PerfectOrder perfectOrder;

		protected override void OnStart() {
			var leftCurrency = Symbol.Name.Substring(0, 3);
			var rightCurrency = Symbol.Name.Substring(3);
			var usdSymbols = Symbols.Where(s => s.Contains("USD"));

			var symbolName1 = usdSymbols.First(s => s.Contains(leftCurrency));
			var symbolName2 = usdSymbols.First(s => s.Contains(rightCurrency));

			Print("{0} vs {1} is separeted to {2}(Symbol 1) and {3}(Symbol 2).", leftCurrency, rightCurrency, symbolName1, symbolName2);

			var Series1 = MarketData.GetSeries(symbolName1, MarketSeries.TimeFrame);
			var Series2 = MarketData.GetSeries(symbolName2, MarketSeries.TimeFrame);

			bandwidth1 = Indicators.GetIndicator<Bandwidth>(Series1, BBSource, BBMAType, BBPeriod, BBStandardDeviation);
			bandwidth2 = Indicators.GetIndicator<Bandwidth>(Series2, BBSource, BBMAType, BBPeriod, BBStandardDeviation);
		}

		protected override void OnTick() {
			// Put your core logic here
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

		private bool IsBandWidthConditionPassed() {
			if (bandwidth1.Result.LastValue < MinBBWidth1) return false;
			if (bandwidth2.Result.LastValue < MinBBWidth2) return false;
			return true;
		}

		private void ExecuteOrder(TradeType tradeType, double allocPercentage, double stopLossInPips, double? takeProfitInPips, string label = null) {
			var marginVolume = Account.FreeMargin * (allocPercentage / 100d);
			var maxLost = stopLossInPips * Symbol.PipValue * Symbol.LotSize;
			var quantity = marginVolume / maxLost;
			var volume = Symbol.QuantityToVolumeInUnits(quantity); // lot -> volume
			var normalized = Symbol.NormalizeVolumeInUnits(volume, RoundingMode.Down);
			var timestamp = Time.ToString("yyyy-MM-dd HH:mm:ss");
			var comment = timestamp;
			ExecuteMarketOrderAsync(tradeType, Symbol.Name, volume, label, stopLossInPips, takeProfitInPips, comment);
		}
	}
}