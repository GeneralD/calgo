// This indicator displays the daily OHLC as horizontal lines.
// These lines are extended three days into the future.
//
// The dailyClose is only on the next day visible, as the previousClose.
// (Blue line.)
//
// The logic of the LineStyle: - Today:             solid line                         
//                             - One day ago:       ----  dashed line
//                             - Two days ago:      ....  dotted line
//                             - Three days ago:    . . . dotted line
// 
// ---- Latest Update: Friday10June2016
//                                                  -----------------
//                                                       Author          
//                                                    Mario Verheye
//                                                  -----------------
using System;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;
using cAlgo.Indicators;

namespace cAlgo.Indicators
{
    [Indicator("MaVe-DailyOHLC", IsOverlay = true, AutoRescale = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class MaVeDailyOHLC : Indicator
    {
        [Parameter("Show Daily Open", DefaultValue = false)]
        public bool ShowDO { get; set; }
        [Parameter("Show Daily Close", DefaultValue = true)]
        public bool ShowDC { get; set; }
// -----  
        Colors Oc = Colors.Wheat;
        Colors Hc = Colors.DarkGreen;
        Colors Lc = Colors.DarkRed;
        Colors Cc = Colors.Blue;
// ------------------------------------------------------
        public override void Calculate(int index)
        {
            DateTime currentTime = MarketSeries.OpenTime[index];
            DateTime previousTime = MarketSeries.OpenTime[index - 1];
            DateTime today = MarketSeries.OpenTime[index].Date;
            DateTime today1 = today.AddDays(1);
            DateTime today2 = today.AddDays(2);
            DateTime today3 = today.AddDays(3);
            DateTime today4 = today.AddDays(4);
            double O = MarketSeries.Open.LastValue;
            double H = MarketSeries.High.LastValue;
            double L = MarketSeries.Low.LastValue;
            double C = MarketSeries.Close.LastValue;
// ----- DailyOpen (First bar of the day)
            if (currentTime.Date != previousTime.Date && ShowDO)
            {
                ChartObjects.DrawLine("Open" + today, today, O, today1, O, Oc, 1);
                ChartObjects.DrawLine("-1Open" + today, today1, O, today2, O, Oc, 1, LineStyle.Lines);
                ChartObjects.DrawLine("-2Open" + today, today2, O, today3, O, Oc, 1, LineStyle.DotsRare);
                ChartObjects.DrawLine("-3Open" + today, today3, O, today4, O, Oc, 1, LineStyle.DotsVeryRare);
            }
// ----- DailyClose (Last bar of the previous day)
            if (previousTime.Date == currentTime.Date && ShowDC)
            {
                ChartObjects.DrawLine("-1Close" + today, today1, C, today2, C, Cc, 1, LineStyle.Lines);
                ChartObjects.DrawLine("-2Close" + today, today2, C, today3, C, Cc, 1, LineStyle.DotsRare);
                ChartObjects.DrawLine("-3Close" + today, today3, C, today4, C, Cc, 1, LineStyle.DotsVeryRare);
            }
// ----- 
            for (int i = MarketSeries.Close.Count - 1; i > 0; i--)
            {
                if (MarketSeries.OpenTime[i].Date < today)
                    break;
                H = Math.Max(H, MarketSeries.High[i]);
                L = Math.Min(L, MarketSeries.Low[i]);
            }
// ----- DailyHighLow    
            ChartObjects.DrawLine("High" + today, today, H, today1, H, Hc, 1);
            ChartObjects.DrawLine("-1High" + today, today1, H, today2, H, Hc, 1, LineStyle.Lines);
            ChartObjects.DrawLine("-2High" + today, today2, H, today3, H, Hc, 1, LineStyle.DotsRare);
            ChartObjects.DrawLine("-3High" + today, today3, H, today4, H, Hc, 1, LineStyle.DotsVeryRare);
            ChartObjects.DrawLine("Low" + today, today, L, today1, L, Lc, 1);
            ChartObjects.DrawLine("-1Low" + today, today1, L, today2, L, Lc, 1, LineStyle.Lines);
            ChartObjects.DrawLine("-2Low" + today, today2, L, today3, L, Lc, 1, LineStyle.DotsRare);
            ChartObjects.DrawLine("-3Low" + today, today3, L, today4, L, Lc, 1, LineStyle.DotsVeryRare);
            ChartObjects.DrawText("High-Text", "  High", index, H, VerticalAlignment.Bottom, HorizontalAlignment.Right, Hc);
            ChartObjects.DrawText("Low-Text", "  Low", index, L, VerticalAlignment.Top, HorizontalAlignment.Right, Lc);
        }
    }
}

