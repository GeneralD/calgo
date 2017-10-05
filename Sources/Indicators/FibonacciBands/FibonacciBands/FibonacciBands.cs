using cAlgo.API;
using cAlgo.API.Indicators;

namespace cAlgo.Indicators
{
    [Indicator(IsOverlay = true)]
    public class FibonacciBands : Indicator
    {
        private AverageTrueRange atr;
        private MovingAverage ma;

        [Parameter("MA Period", DefaultValue = 55)]
        public int PeriodMa { get; set; }

        [Parameter("MA Type", DefaultValue = MovingAverageType.Exponential)]
        public MovingAverageType MaType { get; set; }

        [Parameter("ATR Period", DefaultValue = 21)]
        public int PeriodAtr { get; set; }

        [Parameter("ATR MA Type", DefaultValue = MovingAverageType.Simple)]
        public MovingAverageType MaTypeAtr { get; set; }

        [Output("Upper Band 1", Color = Colors.DarkCyan)]
        public IndicatorDataSeries UpperBand1 { get; set; }

        [Output("Upper Band 2", Color = Colors.DarkCyan)]
        public IndicatorDataSeries UpperBand2 { get; set; }

        [Output("Upper Band 3", Color = Colors.DarkCyan)]
        public IndicatorDataSeries UpperBand3 { get; set; }

        [Output("Upper Band 4", Color = Colors.DarkCyan)]
        public IndicatorDataSeries UpperBand4 { get; set; }

        [Output("Lower Band 1", Color = Colors.DarkGreen)]
        public IndicatorDataSeries LowerBand1 { get; set; }

        [Output("Lower Band 2", Color = Colors.DarkGreen)]
        public IndicatorDataSeries LowerBand2 { get; set; }

        [Output("Lower Band 3", Color = Colors.DarkGreen)]
        public IndicatorDataSeries LowerBand3 { get; set; }

        [Output("Lower Band 4", Color = Colors.DarkGreen)]
        public IndicatorDataSeries LowerBand4 { get; set; }

        [Output("MovingAverage", Color = Colors.Blue)]
        public IndicatorDataSeries Ma { get; set; }

        protected override void Initialize()
        {
            atr = Indicators.AverageTrueRange(MarketSeries, PeriodAtr, MaTypeAtr);
            ma = Indicators.MovingAverage(MarketSeries.Close, PeriodMa, MaType);
        }

        public override void Calculate(int index)
        {
            var m = ma.Result[index];
            var a = atr.Result[index];

            UpperBand1[index] = m + 1.62 * a;
            UpperBand2[index] = m + 2.62 * a;
            UpperBand3[index] = m + 4.23 * a;
            UpperBand4[index] = m + 1 * a;
            LowerBand1[index] = m - 1.62 * a;
            LowerBand2[index] = m - 2.62 * a;
            LowerBand3[index] = m - 4.23 * a;
            LowerBand4[index] = m - 1 * a;

            Ma[index] = m;
        }
    }
}
