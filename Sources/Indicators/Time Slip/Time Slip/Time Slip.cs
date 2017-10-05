using System.Collections;
using System.Diagnostics;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Indicators;

namespace cAlgo
{
    [Indicator(IsOverlay = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class TimeSlip : Indicator
    {
        [Parameter("Shift Years", DefaultValue = 1, MinValue = 1, MaxValue = 4)]
        public int ShiftYears { get; set; }

        public enum DataSource
        {
            Open = 0,
            Close = 1,
            High = 2,
            Low = 3
        }

        [Parameter("Open:0,Close:1,High:2,Low:3", DefaultValue = 1, MinValue = 0, MaxValue = 3)]
        public int Source { get; set; }

        [Output("Result")]
        public IndicatorDataSeries Result { get; set; }

        protected override void Initialize()
        {
        }

        public override void Calculate(int index)
        {
            var datatime = MarketSeries.OpenTime[index];
            var shiftIndex = MarketSeries.OpenTime.GetIndexByTime(datatime.AddYears(-ShiftYears));
            switch (Source)
            {
                case (int)DataSource.Open:
                    Result[index] = MarketSeries.Open[shiftIndex];
                    break;
                case (int)DataSource.Close:
                    Result[index] = MarketSeries.Close[shiftIndex];
                    break;
                case (int)DataSource.High:
                    Result[index] = MarketSeries.High[shiftIndex];
                    break;
                case (int)DataSource.Low:
                    Result[index] = MarketSeries.Low[shiftIndex];
                    break;
            }
        }
    }
}
