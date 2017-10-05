using System;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;
using cAlgo.Indicators;

namespace cAlgo
{
    [Indicator(IsOverlay = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class CCIWithHA : Indicator
    {
        [Parameter("Smooth HA?", DefaultValue = false)]
        public bool smoothHA { get; set; }

        [Parameter("Smooth HA MA Type", DefaultValue = MovingAverageType.Simple)]
        public MovingAverageType smoothHAMAType { get; set; }

        [Parameter("Smooth HA MA Periods", DefaultValue = 5)]
        public int smoothHAMAPeriods { get; set; }

        [Parameter("Show CCI Line?", DefaultValue = false)]
        public bool showLine { get; set; }

        [Parameter("CCI Periods", DefaultValue = 14)]
        public int cciPeriods { get; set; }

        [Output("Up Bar", Color = Colors.Green, PlotType = PlotType.Histogram, Thickness = 4)]
        public IndicatorDataSeries upBar { get; set; }

        [Output("Down Bar", Color = Colors.Red, PlotType = PlotType.Histogram, Thickness = 4)]
        public IndicatorDataSeries downBar { get; set; }

        [Output("CCI Line", Color = Colors.BlueViolet, PlotType = PlotType.Line, Thickness = 2)]
        public IndicatorDataSeries cciLine { get; set; }


        CommodityChannelIndex cci;
        HeikinAshiSmooth haSmooth;
        HeikenAshi haNormal;

        protected override void Initialize()
        {
            cci = Indicators.CommodityChannelIndex(cciPeriods);
            haSmooth = Indicators.GetIndicator<HeikinAshiSmooth>(smoothHAMAPeriods, smoothHAMAType);
            haNormal = Indicators.GetIndicator<HeikenAshi>(1);
        }

        public override void Calculate(int index)
        {

            if (!IsLastBar)
            {
                AddToHistogram(index);
            }
            else
            {
                AddToHistogram(index - 1);
            }


            if (showLine)
                cciLine[index] = cci.Result[index];
        }

        private void AddToHistogram(int index)
        {
            if (smoothHA)
            {
                if (haSmooth.Open[index] < haSmooth.Close[index])
                {
                    upBar[index] = cci.Result[index];
                }
                else if (haSmooth.Open[index] > haSmooth.Close[index])
                {
                    downBar[index] = cci.Result[index];
                }
            }
            else
            {
                if (haNormal.Open[index] < haNormal.Close[index])
                {
                    upBar[index] = cci.Result[index];
                }
                else if (haNormal.Open[index] > haNormal.Close[index])
                {
                    downBar[index] = cci.Result[index];
                }
            }
        }
    }
}
