using System;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;

namespace cAlgo.Indicators
{
    [Indicator(IsOverlay = false, AccessRights = AccessRights.None)]
    [Levels(0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9)]
    public class DeMarkerMkII : Indicator
    {
        [Parameter(DefaultValue = 14)]
        public int Period { get; set; }

        [Parameter("Moving Average Type", DefaultValue = MovingAverageType.Simple)]
        public MovingAverageType maType { get; set; }

        [Output("Main")]
        public IndicatorDataSeries Result { get; set; }

        private IndicatorDataSeries _deMax;
        private IndicatorDataSeries _deMin;
        private MovingAverage _deMinMa;
        private MovingAverage _deMaxMa;

        protected override void Initialize()
        {
            _deMax = CreateDataSeries();
            _deMin = CreateDataSeries();
            _deMaxMa = Indicators.MovingAverage(_deMax, Period, maType);
            _deMinMa = Indicators.MovingAverage(_deMin, Period, maType);
        }

        public override void Calculate(int index)
        {
            if (MarketSeries.High[index] > MarketSeries.High[index - 1])
                _deMax[index] = MarketSeries.High[index] - MarketSeries.High[index - 1];
            else
                _deMax[index] = 0;

            if (MarketSeries.Low[index] < MarketSeries.Low[index - 1])
                _deMin[index] = MarketSeries.Low[index - 1] - MarketSeries.Low[index];
            else
                _deMin[index] = 0;

            Result[index] = _deMaxMa.Result[index] / (_deMaxMa.Result[index] + _deMinMa.Result[index]);
        }
    }
}
