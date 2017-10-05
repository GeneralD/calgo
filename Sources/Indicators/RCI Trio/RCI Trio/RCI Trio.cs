using System;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;
using cAlgo.Indicators;

namespace cAlgo
{
    [Indicator(IsOverlay = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    [Levels(100, 75, 50, 25, 0, -25, -50, -75, -100)]
    public class RCITrio : Indicator
    {
        [Parameter("Source")]
        public DataSeries Source { get; set; }

        [Parameter("periods 1", DefaultValue = 9, MinValue = 1)]
        public int Periods1 { get; set; }

        [Parameter("periods 2", DefaultValue = 26, MinValue = 1)]
        public int Periods2 { get; set; }

        [Parameter("periods 3", DefaultValue = 52, MinValue = 1)]
        public int Periods3 { get; set; }

        [Output("RCI1", Color = Colors.OrangeRed)]
        public IndicatorDataSeries RCI1 { get; set; }

        [Output("RCI2", Color = Colors.LightBlue)]
        public IndicatorDataSeries RCI2 { get; set; }

        [Output("RCI3", Color = Colors.LightGreen)]
        public IndicatorDataSeries RCI3 { get; set; }

        private RankCorrelationIndex rci1;
        private RankCorrelationIndex rci2;
        private RankCorrelationIndex rci3;

        protected override void Initialize()
        {
            rci1 = Indicators.GetIndicator<RankCorrelationIndex>(Source, Periods1);
            rci2 = Indicators.GetIndicator<RankCorrelationIndex>(Source, Periods2);
            rci3 = Indicators.GetIndicator<RankCorrelationIndex>(Source, Periods3);
        }

        public override void Calculate(int index)
        {
            RCI1[index] = rci1.Result[index];
            RCI2[index] = rci2.Result[index];
            RCI3[index] = rci3.Result[index];
        }
    }
}
