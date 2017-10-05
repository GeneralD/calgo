using System;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;
using cAlgo.Indicators;

namespace cAlgo
{
    [Levels(0)]
    [Indicator(IsOverlay = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class ValueChart : Indicator
    {
        [Parameter("Period", DefaultValue = 5)]
        public int Period { get; set; }
        [Parameter("MA Type", DefaultValue = MovingAverageType.Simple)]
        public MovingAverageType MAType { get; set; }
        [Parameter("Body Width", DefaultValue = 3)]
        public int BodyWidth { get; set; }
        [Parameter("Default Colors", DefaultValue = true)]
        public bool DefaultColors { get; set; }
        [Parameter("Overbought Level", DefaultValue = 10)]
        public double OverboughtLevel { get; set; }
        [Parameter("Oversold Level", DefaultValue = -10)]
        public double OversoldLevel { get; set; }

        [Output("Open", Color = Colors.Black, PlotType = PlotType.Points)]
        public IndicatorDataSeries Open { get; set; }
        [Output("High", Color = Colors.Black, PlotType = PlotType.Points)]
        public IndicatorDataSeries High { get; set; }
        [Output("Low", Color = Colors.Black, PlotType = PlotType.Points)]
        public IndicatorDataSeries Low { get; set; }
        [Output("Close", Color = Colors.Black, PlotType = PlotType.Points)]
        public IndicatorDataSeries Close { get; set; }

        private IndicatorDataSeries middleSource, scaleSource;
        private MovingAverage middleMA, scaleMA;


        protected override void Initialize()
        {
            middleSource = CreateDataSeries();
            scaleSource = CreateDataSeries();

            middleMA = Indicators.MovingAverage(middleSource, Period, MAType);
            scaleMA = Indicators.MovingAverage(scaleSource, Period, MAType);
        }

        public override void Calculate(int index)
        {
            middleSource[index] = (MarketSeries.High[index] + MarketSeries.Low[index]) / 2;
            scaleSource[index] = MarketSeries.High[index] - MarketSeries.Low[index];

            double middle = middleMA.Result[index];
            double scale = scaleMA.Result[index] * 0.2;

            Open[index] = (MarketSeries.Open[index] - middle) / scale;
            High[index] = (MarketSeries.High[index] - middle) / scale;
            Low[index] = (MarketSeries.Low[index] - middle) / scale;
            Close[index] = (MarketSeries.Close[index] - middle) / scale;

            var colorWick = MarketSeries.Open[index] < MarketSeries.Close[index] ? Colors.DarkGreen : Colors.DarkRed;
            var colorBody = MarketSeries.Open[index] < MarketSeries.Close[index] ? Colors.Lime : Colors.Red;

            ChartObjects.DrawLine("wick" + index, index, High[index], index, Low[index], DefaultColors ? colorWick : Colors.Gray);
            ChartObjects.DrawLine("body" + index, index, Open[index], index, Close[index], DefaultColors ? colorBody : Colors.Gray, BodyWidth);
            ChartObjects.DrawHorizontalLine("ob level", OverboughtLevel, Colors.DimGray);
            ChartObjects.DrawHorizontalLine("os level", OversoldLevel, Colors.DimGray);

            if (!DefaultColors)
            {
                if (High[index] > OverboughtLevel)
                    ChartObjects.DrawLine("ob wick" + index, index, High[index], index, OverboughtLevel, Colors.DarkGreen);
                if (Math.Max(Open[index], Close[index]) > OverboughtLevel)
                    ChartObjects.DrawLine("ob body" + index, index, Math.Max(Open[index], Close[index]), index, OverboughtLevel, Colors.Lime, BodyWidth);
                if (Low[index] < OversoldLevel)
                    ChartObjects.DrawLine("os wick" + index, index, Low[index], index, OversoldLevel, Colors.DarkRed);
                if (Math.Min(Open[index], Close[index]) < OversoldLevel)
                    ChartObjects.DrawLine("os body" + index, index, Math.Min(Open[index], Close[index]), index, OversoldLevel, Colors.Red, BodyWidth);
            }
        }
    }
}
