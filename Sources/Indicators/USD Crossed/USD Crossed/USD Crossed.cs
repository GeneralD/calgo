using System;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;
using cAlgo.Indicators;

namespace cAlgo {
	[Indicator(IsOverlay = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
	public class USDCrossed : Indicator {

		[Parameter(DefaultValue = 0.0)]
		public double Parameter { get; set; }

		[Output("USD Straighten 1", LineColor = "#ff00ff")]
		public IndicatorDataSeries Pair1 { get; set; }

		[Output("USD Straighten 2", LineColor = "#00ffff")]
		public IndicatorDataSeries Pair2 { get; set; }

		private MarketSeries Series1;
		private MarketSeries Series2;
		private double series1UnitValue;
		private double series2UnitValue;

		protected override void Initialize() {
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

			Series1 = MarketData.GetSeries(symbolName1, MarketSeries.TimeFrame);
			Series2 = MarketData.GetSeries(symbolName2, MarketSeries.TimeFrame);

			series1UnitValue = Series1.Close.LastValue;
			series2UnitValue = Series2.Close.LastValue;
		}

		public override void Calculate(int index) {
			Pair1[index] = Series1.Open[index] / series1UnitValue;
			// Chart.DrawText("Pair1 Name", Series1.SymbolName, index, Pair1[index], Color.White);
			Pair2[index] = Series2.Open[index] / series2UnitValue;
			// Chart.DrawText("Pair2 Name", Series2.SymbolName, index, Pair2[index], Color.White);
		}
	}
}
