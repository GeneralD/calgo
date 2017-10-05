using System;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;

namespace cAlgo.Indicators
{
    [Indicator(IsOverlay = true, TimeZone = TimeZones.UTC)]
    public class HeikenAshi : Indicator
    {

        [Parameter("Period", DefaultValue = 1, MinValue = 1, MaxValue = 2147483647)]
        public int HeikenPeriod { get; set; }

        [Output("Close")]
        public IndicatorDataSeries Close { get; set; }

        [Output("High")]
        public IndicatorDataSeries High { get; set; }

        [Output("Low")]
        public IndicatorDataSeries Low { get; set; }

        [Output("Open")]
        public IndicatorDataSeries Open { get; set; }


        //private IndicatorDataSeries xClose;
        //private IndicatorDataSeries xHigh;
        //private IndicatorDataSeries xLow;
        //private IndicatorDataSeries xOpen;


        protected override void Initialize()
        {
            //xClose = CreateDataSeries();
            //xHigh = CreateDataSeries();
            //xLow = CreateDataSeries();
            //xOpen = CreateDataSeries();
        }

        public override void Calculate(int index)
        {
            if (index <= HeikenPeriod)
            {
                Open[index] = Math.Round((MarketSeries.Open[index] + MarketSeries.Close[index]) / 2, Symbol.Digits);
                Close[index] = Math.Round((MarketSeries.Open[index] + MarketSeries.Low[index] + MarketSeries.High[index] + MarketSeries.Close[index]) / 4, Symbol.Digits);
                High[index] = MarketSeries.High[index];
                Low[index] = MarketSeries.Low[index];

                return;
            }

            Open[index] = Math.Round((Open[index - 1] + Close[index - 1]) / 2, Symbol.Digits);
            Close[index] = Math.Round((MarketSeries.Open[index] + MarketSeries.Low[index] + MarketSeries.High[index] + MarketSeries.Close[index]) / 4, Symbol.Digits);
            High[index] = Math.Max(MarketSeries.High[index], Math.Max(Open[index], Close[index]));
            Low[index] = Math.Min(MarketSeries.Low[index], Math.Min(Open[index], Close[index]));

            if (Close[index] < Open[index])
            {
                ChartObjects.DrawLine("OpenClose-" + index.ToString(), index, Open[index], index, Close[index], Colors.Magenta, 5, LineStyle.Solid);
                ChartObjects.DrawLine("HighLow-" + index.ToString(), index, High[index], index, Low[index], Colors.Magenta, 1, LineStyle.Solid);
            }
            else
            {
                ChartObjects.DrawLine("OpenClose-" + index.ToString(), index, Open[index], index, Close[index], Colors.Lime, 5, LineStyle.Solid);
                ChartObjects.DrawLine("HighLow-" + index.ToString(), index, High[index], index, Low[index], Colors.Lime, 1, LineStyle.Solid);
            }
        }
    }
}
