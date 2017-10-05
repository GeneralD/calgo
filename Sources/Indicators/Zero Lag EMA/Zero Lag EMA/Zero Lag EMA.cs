using System;
using cAlgo.API;

namespace cAlgo.Indicators
{
    [Indicator(IsOverlay = true, AccessRights = AccessRights.None)]
    public class ZeroLagEMA : Indicator
    {
        [Parameter()]
        public DataSeries Source { get; set; }

        [Parameter(DefaultValue = 14, MinValue = 5)]
        public int Period { get; set; }

        [Parameter(DefaultValue = 5, MinValue = 1, MaxValue = 10)]
        public double GainLimit { get; set; }

        [Output("ZLEMA", Color = Colors.Yellow)]
        public IndicatorDataSeries ZLEMA { get; set; }

        private cAlgo.API.Indicators.ExponentialMovingAverage ema;
        private double error, leastError;
        private IndicatorDataSeries EMA;

        protected override void Initialize()
        {
            base.Initialize();
            EMA = CreateDataSeries();
        }

        public override void Calculate(int index)
        {
            Period = Math.Max(Period, 1);
            leastError = 1000000;
            double Gain, BestGain = 0;
            double alpha = 2.0 / (Period + 1);
            ema = Indicators.ExponentialMovingAverage(Source, Period);
            EMA[index] = alpha * Source.LastValue + (1 - alpha) * ema.Result.Last(1);

            for (Gain = -GainLimit; Gain < GainLimit; Gain += 0.1)
            {
                if (index == 0)
                    ZLEMA[index] = Source.LastValue;
                else
                    ZLEMA[index] = alpha * (EMA[index] + Gain * (Source.LastValue - ZLEMA.Last(1))) + (1 - alpha) * ZLEMA.Last(1);

                error = Source.LastValue - ZLEMA[index];

                if (Math.Abs(error) < leastError)
                {
                    leastError = Math.Abs(error);
                    BestGain = Gain;
                }
            }
            if (index == 0)
                ZLEMA[index] = Source.LastValue;
            else
                ZLEMA[index] = alpha * (EMA[index] + BestGain * (Source.LastValue - ZLEMA.Last(1))) + (1 - alpha) * ZLEMA.Last(1);

        }
    }
}

