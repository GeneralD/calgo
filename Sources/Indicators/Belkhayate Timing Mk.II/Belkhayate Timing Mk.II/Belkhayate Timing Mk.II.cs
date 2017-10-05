using System;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;
using System.Collections.Specialized;
using System.Linq;
using System.Net;

namespace cAlgo.Indicators
{
    [Indicator(IsOverlay = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class BelkhayateTimingMkII : Indicator
    {
        private int LastAlertBar;

        [Parameter("Periods", DefaultValue = 5, MinValue = 1)]
        public int Periods { get; set; }

        [Output("High", Color = Colors.Gray, PlotType = PlotType.Points)]
        public IndicatorDataSeries High { get; set; }

        [Output("Low", Color = Colors.Gray, PlotType = PlotType.Points)]
        public IndicatorDataSeries Low { get; set; }

        [Output("Open", Color = Colors.Gray, PlotType = PlotType.Points)]
        public IndicatorDataSeries Open { get; set; }

        [Output("Close", Color = Colors.Gray, PlotType = PlotType.Points)]
        public IndicatorDataSeries Close { get; set; }

        [Output("SellLine1", Color = Colors.DimGray, PlotType = PlotType.Line, LineStyle = LineStyle.Lines)]
        public IndicatorDataSeries SellLine1 { get; set; }

        [Output("SellLine2", Color = Colors.DimGray, PlotType = PlotType.Line, LineStyle = LineStyle.Lines)]
        public IndicatorDataSeries SellLine2 { get; set; }

        [Output("BuyLine1", Color = Colors.DimGray, PlotType = PlotType.Line, LineStyle = LineStyle.Lines)]
        public IndicatorDataSeries BuyLine1 { get; set; }

        [Output("BuyLine2", Color = Colors.DimGray, PlotType = PlotType.Line, LineStyle = LineStyle.Lines)]
        public IndicatorDataSeries BuyLine2 { get; set; }

        protected override void Initialize()
        {
        }

        public override void Calculate(int index)
        {
            var middle = Enumerable.Range(0, Periods).Average(i => (MarketSeries.High.Last(i) + MarketSeries.Low.Last(i)) / 2);
            var scale = Enumerable.Range(0, Periods).Average(i => MarketSeries.High.Last(i) - MarketSeries.Low.Last(i)) * 0.2;

            High[index] = (MarketSeries.High[index] - middle) / scale;
            Low[index] = (MarketSeries.Low[index] - middle) / scale;
            Open[index] = (MarketSeries.Open[index] - middle) / scale;
            Close[index] = (MarketSeries.Close[index] - middle) / scale;

            if (Open[index] > Close[index])
            {
                ChartObjects.DrawLine(string.Format("CRS_High_{0}", index), index, High[index], index, Low[index], Colors.Gray);
                ChartObjects.DrawLine(string.Format("CRS_Open_{0}", index), index, Open[index], index, Close[index], Colors.DimGray, 11);
            }
            else
            {
                ChartObjects.DrawLine(string.Format("CRS_Low_{0}", index), index, High[index], index, Low[index], Colors.Gray);
                ChartObjects.DrawLine(string.Format("CRS_Close_{0}", index), index, Open[index], index, Close[index], Colors.LightGray, 11);
            }

            SellLine1[index] = 6;
            SellLine2[index] = 8;
            BuyLine1[index] = -6;
            BuyLine2[index] = -8;
        }
    }
}
