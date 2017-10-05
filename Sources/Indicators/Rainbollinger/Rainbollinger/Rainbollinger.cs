using System;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;
using cAlgo.Indicators;

namespace cAlgo
{
    [Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class Rainbollinger : Indicator
    {
        [Parameter("Source")]
        public DataSeries Source { get; set; }

        [Parameter("Periods", DefaultValue = 20, MinValue = 1)]
        public int Periods { get; set; }

        [Parameter("Standard Deviations 1", DefaultValue = 1.0)]
        public double StandardDeviations1 { get; set; }

        [Parameter("Standard Deviations 2", DefaultValue = 2.0)]
        public double StandardDeviations2 { get; set; }

        [Parameter("Standard Deviations 3", DefaultValue = 3.0)]
        public double StandardDeviations3 { get; set; }

        [Parameter("MovingAverage Type", DefaultValue = MovingAverageType.Simple)]
        public MovingAverageType MAType { get; set; }

        [Output("Top 3", Color = Colors.Red)]
        public IndicatorDataSeries Top3 { get; set; }

        [Output("Top 2", Color = Colors.Orange)]
        public IndicatorDataSeries Top2 { get; set; }

        [Output("Top 1", Color = Colors.Yellow)]
        public IndicatorDataSeries Top1 { get; set; }

        [Output("Main", Color = Colors.LightSeaGreen)]
        public IndicatorDataSeries Main { get; set; }

        [Output("Bottom 1", Color = Colors.LightSkyBlue)]
        public IndicatorDataSeries Bottom1 { get; set; }

        [Output("Bottom 2", Color = Colors.LightBlue)]
        public IndicatorDataSeries Bottom2 { get; set; }

        [Output("Bottom 3", Color = Colors.MediumPurple)]
        public IndicatorDataSeries Bottom3 { get; set; }

        private BollingerBands band1;
        private BollingerBands band2;
        private BollingerBands band3;

        protected override void Initialize()
        {
            band1 = Indicators.BollingerBands(Source, Periods, StandardDeviations1, MAType);
            band2 = Indicators.BollingerBands(Source, Periods, StandardDeviations2, MAType);
            band3 = Indicators.BollingerBands(Source, Periods, StandardDeviations3, MAType);
        }

        public override void Calculate(int index)
        {
            Top3[index] = band3.Top[index];
            Top2[index] = band2.Top[index];
            Top1[index] = band1.Top[index];
            Main[index] = band1.Main[index];
            Bottom1[index] = band1.Bottom[index];
            Bottom2[index] = band2.Bottom[index];
            Bottom3[index] = band3.Bottom[index];
        }
    }
}
