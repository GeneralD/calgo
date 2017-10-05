// This indicator displays the outside bar/candle.
// 
// ---- Latest Update: Friday24Jun2016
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
    [Indicator("MaVe-Patterns-Outside", IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class MaVePatternsOutside : Indicator
    {
        [Parameter("Show Text", DefaultValue = true)]
        public bool ShowText { get; set; }
// ------------------------------------------------------        
        public override void Calculate(int index)
        {
            int count = MarketSeries.Close.Count;
            int endIndex1 = count + 5;
            int endIndex2 = count + 10;
//-----CurrentValue 
            double O = MarketSeries.Open.Last(0);
            double H = MarketSeries.High.Last(0);
            double L = MarketSeries.Low.Last(0);
            double C = MarketSeries.Close.Last(0);
            double M = MarketSeries.Median.Last(0);
//-----Previous1Value
            double pO = MarketSeries.Open.Last(1);
            double pH = MarketSeries.High.Last(1);
            double pL = MarketSeries.Low.Last(1);
            double pC = MarketSeries.Close.Last(1);
//-----Previous2Value
            double ppO = MarketSeries.Open.Last(2);
            double ppH = MarketSeries.High.Last(2);
            double ppL = MarketSeries.Low.Last(2);
            double ppC = MarketSeries.Close.Last(2);
//-----Color
            var TrendColor = O < C ? Colors.DarkGreen : Colors.DarkRed;
            var TextColor = Colors.Wheat;
//-----OutsideBar-Down -- Red candle covering the range of two previous candles.           
            if (((O > C) && (pO < pC) && ((H > pH) && (H > ppH) && (L < pL) && (L < ppL)) && ((O > ppO) && (C < ppC))))
            {
                ChartObjects.DrawLine("Top1-Down" + index, index, H, endIndex2, H, TrendColor, 1, LineStyle.Dots);
                ChartObjects.DrawLine("Middle1-Down" + index, index, M, endIndex1, M, TextColor, 1, LineStyle.Dots);
                ChartObjects.DrawLine("Bottom1-Down" + index, index, L, endIndex2, L, TrendColor, 1, LineStyle.Dots);
                if (ShowText)
                    ChartObjects.DrawText("Outside-Down" + index, "  Outside", endIndex1, M, VerticalAlignment.Center, HorizontalAlignment.Right, TextColor);
            }
//-----OutsideBar-Up -- Green candle covering the range of two previous candles.
            if (((C > O) && (pC < pO) && ((H > pH) && (H > ppH) && (L < pL) && (L < ppL)) && ((O < ppO) && (C > ppC))))
            {
                ChartObjects.DrawLine("Top2-Up" + index, index, H, endIndex2, H, TrendColor, 1, LineStyle.Dots);
                ChartObjects.DrawLine("Middle2-Up" + index, index, M, endIndex1, M, TextColor, 1, LineStyle.Dots);
                ChartObjects.DrawLine("Bottom2-Up" + index, index, L, endIndex2, L, TrendColor, 1, LineStyle.Dots);
                if (ShowText)
                    ChartObjects.DrawText("Outside-Up" + index, " Outside", endIndex1, M, VerticalAlignment.Center, HorizontalAlignment.Right, TextColor);
            }
        }
    }
}

