using System;
using cAlgo.API;

namespace cAlgo
{
    [Indicator(IsOverlay = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class TimeSlipCandles : Indicator
    {
        [Parameter("Shift Years", DefaultValue = 1, MinValue = 1, MaxValue = 4)]
        public int ShiftYears { get; set; }

        [Parameter("Candle Width", DefaultValue = 3, MinValue = 1, MaxValue = 5)]
        public int CandleWidth { get; set; }

        [Output("Open", Color = Colors.Black)]
        public IndicatorDataSeries Open { get; set; }

        [Output("Close", Color = Colors.Black)]
        public IndicatorDataSeries Close { get; set; }

        [Output("High", Color = Colors.Black)]
        public IndicatorDataSeries High { get; set; }

        [Output("Low", Color = Colors.Black)]
        public IndicatorDataSeries Low { get; set; }

        private int actualCandleWidth;

        protected override void Initialize()
        {
            switch (CandleWidth)
            {
                case 1:
                    actualCandleWidth = 1;
                    break;
                case 2:
                    actualCandleWidth = 3;
                    break;
                case 3:
                    actualCandleWidth = 5;
                    break;
                case 4:
                    actualCandleWidth = 11;
                    break;
                case 5:
                    actualCandleWidth = 25;
                    break;
                default:
                    actualCandleWidth = 0;
                    break;
            }
        }

        public override void Calculate(int index)
        {
            var dateTime = MarketSeries.OpenTime[index];
            if (dateTime.AddYears(1) < DateTime.Now)
                return;

            var shiftIndex = MarketSeries.OpenTime.GetIndexByTime(dateTime.AddYears(-ShiftYears));

            var front = 10;
            index += front;
            shiftIndex += front;

            Open[index] = MarketSeries.Open[shiftIndex];
            Close[index] = MarketSeries.Close[shiftIndex];
            High[index] = MarketSeries.High[shiftIndex];
            Low[index] = MarketSeries.Low[shiftIndex];

            if (IsValidPastData(index))
            {
                if (Open[index] > Close[index])
                {
                    ChartObjects.DrawLine(string.Format("High {0}", index), index, High[index], index, Low[index], Colors.Gray, 1);
                    ChartObjects.DrawLine(string.Format("Open {0}", index), index, Open[index], index, Close[index], Colors.DimGray, actualCandleWidth);
                }
                else
                {
                    ChartObjects.DrawLine(string.Format("Low {0}", index), index, High[index], index, Low[index], Colors.Gray, 1);
                    ChartObjects.DrawLine(string.Format("Close {0}", index), index, Open[index], index, Close[index], Colors.LightGray, actualCandleWidth);
                }
            }
        }

        private bool IsValidPastData(int index)
        {
            var TOLERANCE = 1E-07;
//			if (Math.Abs(Open[index] - Open[index + 1]) < TOLERANCE &&
//				Math.Abs(Close[index] - Close[index + 1]) < TOLERANCE &&
//				Math.Abs(High[index] - High[index + 1]) < TOLERANCE &&
//				Math.Abs(Low[index] - Low[index + 1]) < TOLERANCE) return false;
            if (Math.Abs(Open[index] - Open[index - 1]) < TOLERANCE && Math.Abs(Close[index] - Close[index - 1]) < TOLERANCE && Math.Abs(High[index] - High[index - 1]) < TOLERANCE && Math.Abs(Low[index] - Low[index - 1]) < TOLERANCE)
                return false;
            return true;
        }
    }
}
