using System;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;
using cAlgo.Indicators;

namespace cAlgo
{
    [Indicator(IsOverlay = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class DrawIndex : Indicator
    {
        private int span;
        private Colors color1 = Colors.Yellow;
        private Colors color2 = Colors.Orange;

        [Parameter("Drawing Span", DefaultValue = 1, MinValue = 1, Step = 1)]
        public int DrawingSpan { get; set; }

        protected override void Initialize()
        {
            // Initialize and create nested indicators
            span = (int)Math.Pow(10, DrawingSpan);
        }

        public override void Calculate(int index)
        {
            if (index % span == 0)
            {
                ChartObjects.DrawText("index: " + index, index.ToString(), index, 0, VerticalAlignment.Center, HorizontalAlignment.Center, color1);
                ChartObjects.DrawVerticalLine("index-line: " + index, index, color1, 1.0, LineStyle.DotsRare);
            }
            else if (index % (span / 2) == 0)
            {
                ChartObjects.DrawVerticalLine("index-line: " + index, index, color2, 1.0, LineStyle.DotsVeryRare);
            }
        }
    }
}
