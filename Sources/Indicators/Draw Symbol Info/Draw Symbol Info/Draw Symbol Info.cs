using cAlgo.API;
using cAlgo.API.Internals;

namespace cAlgo
{
    [Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class DrawSymbolInfo : Indicator
    {
        private Symbol s;

        protected override void Initialize()
        {
            s = Symbol;
        }

        public override void Calculate(int index)
        {
            var text = string.Format("Code:{0}, Leverage:{1}, Digits:{2}, Ask:{3}, Bid:{4}, Spread:{5:0.00}, PipSize:{6}, PipValue:{7:0.000000}, TickSize:{8:0.000000}, TickValue:{9:0.000000}, LotSize:{10}, VolumeMin:{11}, VolumeMax:{12}, VolumeStep:{13}", s.Code, s.Leverage, s.Digits, s.Ask, s.Bid, s.Spread, s.PipSize, s.PipValue, s.TickSize,
            s.TickValue, s.LotSize, s.VolumeMin, s.VolumeMax, s.VolumeStep);
            ChartObjects.DrawText("Symbol", text, StaticPosition.TopCenter, Colors.LightGoldenrodYellow);
        }
    }
}
