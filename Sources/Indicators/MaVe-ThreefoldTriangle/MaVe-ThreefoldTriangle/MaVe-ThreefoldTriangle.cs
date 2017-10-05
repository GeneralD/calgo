// The Threefold Triangle is a symmetrical triangular chart pattern.
// Based on the daily High/Low and the MedianPrice.
//
// ---- Latest update: Sunday21Feb2016
//                                             -----------------
//                                                  Author          
//                                               Mario Verheye
//                                             -----------------
using System;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;
using cAlgo.Indicators;

namespace cAlgo.Indicators
{
    [Indicator("MaVe-ThreefoldTriangle", IsOverlay = true, AutoRescale = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class MaVeThreefoldTriangle : Indicator
    {
        [Parameter("Triangles", DefaultValue = 3, MaxValue = 3, MinValue = 1)]
        public int Triangles { get; set; }
        [Parameter("Light/Dark", DefaultValue = 0.3, MinValue = 0.1, MaxValue = 1, Step = 0.1)]
        public double LD { get; set; }
        [Parameter("Show MedianPrice", DefaultValue = true)]
        public bool ShowMP { get; set; }
        [Parameter("MedianPrice Color", DefaultValue = "White")]
        public string MPColor { get; set; }
// -----        
        private Colors MPcolor;
        private MarketSeries daily;
// ------------------------------------------------------        
        protected override void Initialize()
        {
            Enum.TryParse(MPColor, out MPcolor);
            daily = MarketData.GetSeries(TimeFrame.Daily);
        }
// ------------------------------------------------------  
        public override void Calculate(int index)
        {
            DateTime today = MarketSeries.OpenTime[index].Date;
            for (int i = 0; i < Triangles; i++)
            {
                DateTime startOfDay = today.AddDays(-i);
                DateTime endOfDay = today.AddDays(1 - i);
                var high = daily.High.Last(i);
                var low = daily.Low.Last(i);
                var median = daily.Median.Last(i);
// ----- MedianPriceLines
                if (ShowMP)
                {
                    ChartObjects.DrawLine("Median1" + i, startOfDay, median, endOfDay, median, MPcolor, 1);
                    ChartObjects.DrawLine("Median2" + i, startOfDay.AddDays(1), median, endOfDay.AddDays(1), median, MPcolor, 1, LineStyle.Lines);
                    ChartObjects.DrawLine("Median3" + i, startOfDay.AddDays(2), median, endOfDay.AddDays(2), median, MPcolor, 1, LineStyle.DotsRare);
                }
// ----- ThreefoldTriangleLines               
                ChartObjects.DrawLine("1" + i, startOfDay, high, endOfDay, median, MPcolor, LD, LineStyle.DotsRare);
                ChartObjects.DrawLine("2" + i, startOfDay, low, endOfDay, median, MPcolor, LD, LineStyle.DotsRare);
                ChartObjects.DrawLine("3" + i, startOfDay, high, endOfDay.AddDays(1), median, MPcolor, LD, LineStyle.DotsRare);
                ChartObjects.DrawLine("4" + i, startOfDay, low, endOfDay.AddDays(1), median, MPcolor, LD, LineStyle.DotsRare);
                ChartObjects.DrawLine("5" + i, startOfDay, high, endOfDay.AddDays(2), median, MPcolor, LD, LineStyle.DotsRare);
                ChartObjects.DrawLine("6" + i, startOfDay, low, endOfDay.AddDays(2), median, MPcolor, LD, LineStyle.DotsRare);
            }
        }
    }
}
