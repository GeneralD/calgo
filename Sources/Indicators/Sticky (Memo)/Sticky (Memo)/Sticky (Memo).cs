using cAlgo.API;

namespace cAlgo
{
    [Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class Sticky : Indicator
    {
        [Parameter(DefaultValue = "")]
        public string Text { get; set; }

        [Parameter(DefaultValue = 1, MinValue = 1, MaxValue = 3)]
        public int Importance { get; set; }

        [Parameter(DefaultValue = 0, MinValue = 0, MaxValue = 8)]
        public int Position { get; set; }

        protected override void Initialize()
        {
            ChartObjects.DrawText("Memo", Text, (StaticPosition)Position, Importance == 3 ? Colors.OrangeRed : Importance == 2 ? Colors.Yellow : Colors.LimeGreen);
        }

        public override void Calculate(int index)
        {
        }
    }
}
