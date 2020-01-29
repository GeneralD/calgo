using System;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Internals;

namespace cAlgo {
    // ReSharper disable once InconsistentNaming
    [Indicator(IsOverlay = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class USDCrossed : Indicator {
        [Parameter(DefaultValue = 0.0)]
        public double Parameter { get; set; }

        [Output("USD Straighten 1", LineColor = "#ff00ff")]
        public IndicatorDataSeries Pair1 { get; set; }

        [Output("USD Straighten 2", LineColor = "#00ffff")]
        public IndicatorDataSeries Pair2 { get; set; }

        [Output("Main Symbol", LineColor = "#666666")]
        public IndicatorDataSeries Main { get; set; }
        
        private MarketSeries _series1;
        private MarketSeries _series2;
        private double _series1UnitValue;
        private double _series2UnitValue;
        private double _seriesUnitValue;

        protected override void Initialize() {
            if (SymbolName.Contains("USD")) {
                throw new InvalidSymbolException("This symbol is already dollar-straighten. Try with crossed one.");
            }

            if (SymbolName.Length != 6) {
                throw new InvalidSymbolException("This is not Forex symbol. Is this gas, oil or something like stock?");
            }

            var leftCurrency = Symbol.LeftCurrency();
            var rightCurrency = Symbol.RightCurrency();
            var usdSymbols = Symbols.Where(s => s.Contains("USD")).ToList();

            var symbolName1 = usdSymbols.FirstOrDefault(s => s.Contains(leftCurrency));
            var symbolName2 = usdSymbols.FirstOrDefault(s => s.Contains(rightCurrency));

            Print("{0} Symbols, {1} Symbols vs USD", Symbols.Count, usdSymbols.Count());

            if (symbolName1 == null) {
                throw new InvalidSymbolException(String.Format("Symbol {0} vs {1} is not found.", leftCurrency, "USD"));
            }

            if (symbolName2 == null) {
                throw new InvalidSymbolException(String.Format("Symbol {0} vs {1} is not found.", rightCurrency,
                    "USD"));
            }

            Print("{0} vs {1} is separated to {2}(Symbol 1) and {3}(Symbol 2).", leftCurrency, rightCurrency,
                symbolName1, symbolName2);

            _series1 = MarketData.GetSeries(symbolName1, MarketSeries.TimeFrame);
            _series2 = MarketData.GetSeries(symbolName2, MarketSeries.TimeFrame);

            _series1UnitValue = _series1.Close.LastValue;
            _series2UnitValue = _series2.Close.LastValue;
            _seriesUnitValue = MarketSeries.Close.LastValue;
        }

        public override void Calculate(int index) {
            Pair1[index] = _series1.Open[index] / _series1UnitValue;
            Pair2[index] = _series2.Open[index] / _series2UnitValue;
            Main[index] = MarketSeries.Open[index] / _seriesUnitValue;
        }
    }
}