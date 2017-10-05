// This indicator displays all the visible gaps.
// 
// ---- Latest Update: Tuesday28Jun2016
//                                                  -----------------
//                                                       Author          
//                                                    Mario Verheye
//                                                  -----------------
// Donate a winning trade with this indicator          
// PayPal.Me:          paypal.me/MarioVerheye
//
using System;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;
using cAlgo.Indicators;

namespace cAlgo
{
    [Indicator("MaVe-Patterns-Gap", IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class MaVePatternsGap : Indicator
    {
        [Parameter("Min. Gap Size (Pips)", DefaultValue = 4, Step = 0.25, MinValue = 0.25)]
        public double GapSize { get; set; }
        [Parameter("Show Gap Size", DefaultValue = true)]
        public bool ShowGapSize { get; set; }
        [Parameter("Show Text", DefaultValue = true)]
        public bool ShowText { get; set; }
        [Parameter("Show Gap Price", DefaultValue = true)]
        public bool ShowGapPrice { get; set; }
// ------------------------------------------------------        
        public override void Calculate(int index)
        {
            int count = MarketSeries.Close.Count;
            int startIndex = count - 2;
            int endIndex = count + 10;
            int middleIndex = count + 20;
            int extIndex = count + 40;
//-----CurrentOpen 
            double O = MarketSeries.Open.Last(0);
//-----PreviousClose
            double pC = MarketSeries.Close.Last(1);
//-----Color
            var PatternColor = pC < O ? Colors.DarkGreen : Colors.DarkRed;
            var PriceColor = Colors.Wheat;
            var TextColor = Colors.Wheat;
            var GapSizeColor = Colors.Yellow;
//-----GapSize
            var GS = (pC - O);
            var GSPips = Math.Round((GS / Symbol.PipSize), 3);
//-----GapDown         
            if ((pC - O) >= (GapSize * Symbol.PipSize))
            {
                ChartObjects.DrawLine("GapOpen1" + index, startIndex, pC, endIndex, pC, PatternColor, 1);
                ChartObjects.DrawLine("GapClose1" + index, index, O, endIndex, O, PatternColor, 1);
                ChartObjects.DrawLine("Right1" + index, endIndex, pC, endIndex, O, PatternColor, 1);
                if (ShowGapSize)
                    ChartObjects.DrawText("GapSize-Text1" + index, (GSPips).ToString(), endIndex, pC, VerticalAlignment.Top, HorizontalAlignment.Left, GapSizeColor);
                if (ShowGapPrice)
                {
                    ChartObjects.DrawLine("GapOpenExt1" + index, endIndex, pC, extIndex, pC, PatternColor, 1, LineStyle.Dots);
                    ChartObjects.DrawText("GapOpenExt-Text1" + index, " " + pC.ToString(), extIndex, pC, VerticalAlignment.Center, HorizontalAlignment.Right, PriceColor);
                    ChartObjects.DrawLine("Middle1" + index, index, ((pC + O) / 2), middleIndex, ((pC + O) / 2), PriceColor, 1, LineStyle.Dots);
                    ChartObjects.DrawText("Middle-Text1" + index, " " + ((pC + O) / 2).ToString(), middleIndex, ((pC + O) / 2), VerticalAlignment.Center, HorizontalAlignment.Right, PriceColor);
                    ChartObjects.DrawLine("GapCloseExt1" + index, endIndex, O, extIndex, O, PatternColor, 1, LineStyle.Dots);
                    ChartObjects.DrawText("GapCloseExt-Text1" + index, " " + O.ToString(), extIndex, O, VerticalAlignment.Center, HorizontalAlignment.Right, PriceColor);
                }
                if (ShowText)
                    ChartObjects.DrawText("Gap-Text1" + index, "Gap", startIndex, ((pC + O) / 2), VerticalAlignment.Center, HorizontalAlignment.Left, TextColor);
            }
//-----GapUp
            if ((O - pC) >= (GapSize * Symbol.PipSize))
            {
                ChartObjects.DrawLine("GapOpen2" + index, startIndex, pC, endIndex, pC, PatternColor, 1);
                ChartObjects.DrawLine("GapClose2" + index, index, O, endIndex, O, PatternColor, 1);
                ChartObjects.DrawLine("Right2" + index, endIndex, pC, endIndex, O, PatternColor, 1);
                if (ShowGapSize)
                    ChartObjects.DrawText("GapSize-Text2" + index, (-GSPips).ToString(), endIndex, pC, VerticalAlignment.Bottom, HorizontalAlignment.Left, GapSizeColor);
                if (ShowGapPrice)
                {
                    ChartObjects.DrawLine("GapOpenExt2" + index, endIndex, pC, extIndex, pC, PatternColor, 1, LineStyle.Dots);
                    ChartObjects.DrawText("GapOpenExt-Text2" + index, " " + pC.ToString(), extIndex, pC, VerticalAlignment.Center, HorizontalAlignment.Right, PriceColor);
                    ChartObjects.DrawLine("Middle2" + index, index, ((pC + O) / 2), middleIndex, ((pC + O) / 2), PriceColor, 1, LineStyle.Dots);
                    ChartObjects.DrawText("Middle-Text2" + index, " " + ((pC + O) / 2).ToString(), middleIndex, ((pC + O) / 2), VerticalAlignment.Center, HorizontalAlignment.Right, PriceColor);
                    ChartObjects.DrawLine("GapCloseExt2" + index, endIndex, O, extIndex, O, PatternColor, 1, LineStyle.Dots);
                    ChartObjects.DrawText("GapCloseExt-Text2" + index, " " + O.ToString(), extIndex, O, VerticalAlignment.Center, HorizontalAlignment.Right, PriceColor);
                }
                if (ShowText)
                    ChartObjects.DrawText("Gap-Text2" + index, "Gap", startIndex, ((pC + O) / 2), VerticalAlignment.Center, HorizontalAlignment.Left, TextColor);
            }
        }
    }
}






