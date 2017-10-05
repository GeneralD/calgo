using System;
using cAlgo.API;
using cAlgo.API.Internals;

namespace cAlgo.Indicators
{
    [Indicator(IsOverlay = true, TimeZone = TimeZones.UTC)]
    public class ZHeikenAshi : Indicator, MarketSeries
    {
        [Parameter("Candle Width", DefaultValue = 3, MinValue = 1, MaxValue = 5)]
        public int CandleWidth { get; set; }

        [Output("Close", Thickness = 1, LineStyle = LineStyle.DotsVeryRare, Color = Colors.Black)]
        public IndicatorDataSeries __close { get; set; }

        [Output("High", Thickness = 1, LineStyle = LineStyle.DotsVeryRare, Color = Colors.Black)]
        public IndicatorDataSeries __high { get; set; }

        [Output("Low", Thickness = 1, LineStyle = LineStyle.DotsVeryRare, Color = Colors.Black)]
        public IndicatorDataSeries __low { get; set; }

        [Output("Open", Thickness = 1, LineStyle = LineStyle.DotsVeryRare, Color = Colors.Black)]
        public IndicatorDataSeries __open { get; set; }

        public double ActualCandleWidth { get; private set; }

        protected override void Initialize()
        {
            switch (CandleWidth)
            {
                case 1:
                    ActualCandleWidth = 1;
                    break;
                case 2:
                    ActualCandleWidth = 3;
                    break;
                case 3:
                    ActualCandleWidth = 5;
                    break;
                case 4:
                    ActualCandleWidth = 11;
                    break;
                case 5:
                    ActualCandleWidth = 25;
                    break;
                default:
                    ActualCandleWidth = 0;
                    break;
            }
        }

        public override void Calculate(int index)
        {
            if (index <= 0)
            {
                __open[index] = Math.Round((MarketSeries.Open[index] + MarketSeries.Close[index]) / 2, Symbol.Digits);
                __close[index] = Math.Round((MarketSeries.Open[index] + MarketSeries.Low[index] + MarketSeries.High[index] + MarketSeries.Close[index]) / 4, Symbol.Digits);
                __high[index] = MarketSeries.High[index];
                __low[index] = MarketSeries.Low[index];

                return;
            }

            __open[index] = Math.Round((__open[index - 1] + __close[index - 1]) / 2, Symbol.Digits);
            __close[index] = Math.Round((MarketSeries.Open[index] + MarketSeries.Low[index] + MarketSeries.High[index] + MarketSeries.Close[index]) / 4, Symbol.Digits);
            __high[index] = Math.Max(MarketSeries.High[index], Math.Max(__open[index], __close[index]));
            __low[index] = Math.Min(MarketSeries.Low[index], Math.Min(__open[index], __close[index]));

            if (__close[index] < __open[index])
            {
                ChartObjects.DrawLine("OpenClose-" + index, index, __open[index], index, __close[index], Colors.Magenta, ActualCandleWidth, LineStyle.Solid);
                ChartObjects.DrawLine("HighLow-" + index, index, __high[index], index, __low[index], Colors.Magenta, 1, LineStyle.Solid);
            }
            else
            {
                ChartObjects.DrawLine("OpenClose-" + index, index, __open[index], index, __close[index], Colors.Lime, ActualCandleWidth, LineStyle.Solid);
                ChartObjects.DrawLine("HighLow-" + index, index, __high[index], index, __low[index], Colors.Lime, 1, LineStyle.Solid);
            }
        }

        #region MarketSeries Implementations

        public DataSeries Open
        {
            get { return __open; }
        }
        public DataSeries High
        {
            get { return __high; }
        }
        public DataSeries Low
        {
            get { return __low; }
        }
        public DataSeries Close
        {
            get { return __close; }
        }
        public DataSeries TickVolume
        {
            get { return MarketSeries.TickVolume; }
        }
        public DataSeries Median
        {
            get { return MarketSeries.Median; }
        }
        public DataSeries Typical
        {
            get { return MarketSeries.Typical; }
        }
        public DataSeries Weighted
        {
            get { return MarketSeries.WeightedClose; }
        }
        public DataSeries WeightedClose
        {
            get { return MarketSeries.WeightedClose; }
        }
        public TimeSeries OpenTime
        {
            get { return MarketSeries.OpenTime; }
        }
        public string SymbolCode
        {
            get { return Symbol.Code; }
        }

        #endregion
    }
}
