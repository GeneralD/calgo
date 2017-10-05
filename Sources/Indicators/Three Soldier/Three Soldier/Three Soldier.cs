using System;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;
using cAlgo.Indicators;

namespace cAlgo
{
    [Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class ThreeSoldier : Indicator
    {
        [Parameter("Alarm", DefaultValue = true)]
        public bool Alarm { get; set; }

        [Parameter("Left Space", DefaultValue = false)]
        public bool checkLeftSpace { get; set; }

        [Parameter("Left Space Period", DefaultValue = 1)]
        public int leftSpacePeriod { get; set; }

        [Parameter("Check ACR", DefaultValue = false)]
        public bool checkACR { get; set; }

        [Parameter("ACR Period", DefaultValue = 10, MinValue = 2, MaxValue = 100)]
        public int acrPeriod { get; set; }

        [Parameter("Size Filter", DefaultValue = false)]
        public bool sizeFilter { get; set; }

        [Parameter("Breakout Filter", DefaultValue = false)]
        public bool breakoutFilter { get; set; }

        [Parameter("Divide Range To", DefaultValue = 3, MinValue = 2, MaxValue = 50)]
        public int divideTo { get; set; }

        [Parameter("Rejection Filter", DefaultValue = false)]
        public bool rejectionFilter { get; set; }

        [Parameter("Rejection %", DefaultValue = 60)]
        public int startPercent { get; set; }

        [Parameter("Volatility Filter", DefaultValue = false)]
        public bool volatilityFilter { get; set; }

        [Parameter("Chaikin Periods", DefaultValue = 14)]
        public int chaikinPeriods { get; set; }

        [Parameter("Chaikin Rate Of Change", DefaultValue = 10)]
        public int chaikinRate { get; set; }

        [Parameter("Chaikin MA Type", DefaultValue = MovingAverageType.Simple)]
        public MovingAverageType chaikinMaType { get; set; }

        [Parameter("MA Trend Filter", DefaultValue = false)]
        public bool maFilter { get; set; }

        [Parameter("MA Type", DefaultValue = MovingAverageType.Exponential)]
        public MovingAverageType MAType { get; set; }

        [Parameter("Source")]
        public DataSeries SourceSeries { get; set; }

        [Parameter("MA Periods", DefaultValue = 20)]
        public int maPeriods { get; set; }

        [Parameter("Time Filter", DefaultValue = false)]
        public bool timeFilter { get; set; }

        [Parameter("Start Hour", DefaultValue = 7, MinValue = 0, MaxValue = 23)]
        public int startHour { get; set; }

        [Parameter("End Hour", DefaultValue = 13, MinValue = 0, MaxValue = 23)]
        public int endHour { get; set; }

        [Parameter("Avoid Friday?", DefaultValue = false)]
        public bool avoidFriday { get; set; }

        [Parameter("Avoid December?", DefaultValue = false)]
        public bool avoidDecember { get; set; }

        [Output("Up Point", Color = Colors.Orange, PlotType = PlotType.Points, Thickness = 5)]
        public IndicatorDataSeries UpPoint { get; set; }

        [Output("Down Point", Color = Colors.Orange, PlotType = PlotType.Points, Thickness = 5)]
        public IndicatorDataSeries DownPoint { get; set; }

        private string alarmFile = "C:\\Windows\\Media\\notify.wav";
        private int alarmIndex = 0;

        private MovingAverage _ma;
        private ChaikinVolatility _chaikin;


        protected override void Initialize()
        {
            _ma = Indicators.MovingAverage(SourceSeries, maPeriods, MAType);
            _chaikin = Indicators.ChaikinVolatility(chaikinPeriods, chaikinRate, chaikinMaType);
        }

        public override void Calculate(int index)
        {
            var previousCandleHigh = MarketSeries.High.Last(4);
            var previousCandleLow = MarketSeries.Low.Last(4);
            var previousCandleOpen = MarketSeries.Open.Last(4);
            var previousCandleClose = MarketSeries.Close.Last(4);
            var previousCandleRange = Math.Round((previousCandleHigh - previousCandleLow), Symbol.Digits);

            var soliderOneHigh = MarketSeries.High.Last(3);
            var soliderOneLow = MarketSeries.Low.Last(3);
            var soliderOneOpen = MarketSeries.Open.Last(3);
            var soliderOneClose = MarketSeries.Close.Last(3);
            var soliderOneRange = Math.Round((soliderOneHigh - soliderOneLow), Symbol.Digits);

            var soliderTwoHigh = MarketSeries.High.Last(2);
            var soliderTwoLow = MarketSeries.Low.Last(2);
            var soliderTwoOpen = MarketSeries.Open.Last(2);
            var soliderTwoClose = MarketSeries.Close.Last(2);
            var soliderTwoRange = Math.Round((soliderTwoHigh - soliderTwoLow), Symbol.Digits);

            var soliderThreeHigh = MarketSeries.High.Last(1);
            var soliderThreeLow = MarketSeries.Low.Last(1);
            var soliderThreeOpen = MarketSeries.Open.Last(1);
            var soliderThreeClose = MarketSeries.Close.Last(1);
            var soliderThreeRange = Math.Round((soliderThreeHigh - soliderThreeLow), Symbol.Digits);

            // Pattern Check
            bool isThreeSoliderBullish = false;
            bool isThreeSoliderBearish = false;
            if (soliderOneOpen < soliderOneClose && previousCandleOpen > previousCandleClose)
            {
                if (soliderTwoOpen < soliderTwoClose && soliderThreeOpen < soliderThreeClose)
                {
                    if (soliderTwoLow < soliderOneClose && soliderThreeLow < soliderTwoClose)
                        isThreeSoliderBullish = true;
                }
            }

            if (soliderOneOpen > soliderOneClose && previousCandleOpen < previousCandleClose)
            {
                if (soliderTwoOpen > soliderTwoClose && soliderThreeOpen > soliderThreeClose)
                {
                    if (soliderTwoHigh > soliderOneClose && soliderThreeHigh > soliderTwoClose)
                        isThreeSoliderBearish = true;
                }
            }

            // Candles Size Check
            bool sizeOk = false;
            if (sizeFilter)
            {
                var candleOne = soliderOneRange > previousCandleRange;
                var candleTwo = soliderTwoRange > soliderOneRange;
                var candleThree = soliderThreeRange > soliderTwoRange;
                if (candleOne && candleTwo && candleThree)
                    sizeOk = true;
            }
            else
                sizeOk = true;

            // Trend Check
            bool trendOk = false;
            if (maFilter)
            {
                if (isThreeSoliderBullish && soliderOneClose > _ma.Result.LastValue)
                {
                    trendOk = true;
                }
                else if (isThreeSoliderBearish && soliderOneClose < _ma.Result.LastValue)
                {

                    trendOk = true;
                }
            }
            else
                trendOk = true;


            // Volatility Filter
            bool volatilityOk = false;
            if (volatilityFilter)
            {
                if (_chaikin.Result.LastValue > 0)
                    volatilityOk = true;
            }
            else
                volatilityOk = true;

            // First Candle Rejection Filter
            bool rejectionOk = false;
            if (rejectionFilter)
            {
                if (isThreeSoliderBullish && isItRejection(soliderOneHigh, soliderOneLow, soliderOneOpen, soliderOneClose) == 1)
                    rejectionOk = true;
                else if (isThreeSoliderBearish && isItRejection(soliderOneHigh, soliderOneLow, soliderOneOpen, soliderOneClose) == 2)
                    rejectionOk = true;
            }
            else
                rejectionOk = true;



            // Left Space
            bool leftSpace = false;
            if (checkLeftSpace)
            {
                if (isThreeSoliderBullish)
                {
                    if (previousCandleLow < soliderOneOpen && previousCandleLow > soliderOneLow)
                    {
                        for (int i = leftSpacePeriod + 1; i > 1; i--)
                        {
                            if (MarketSeries.Low.Last(i) >= previousCandleLow)
                            {
                                leftSpace = true;
                            }
                            else
                            {
                                leftSpace = false;
                                break;
                            }
                        }

                    }
                    else if (previousCandleLow >= soliderOneOpen)
                    {
                        for (int i = leftSpacePeriod + 1; i > 1; i--)
                        {
                            if (MarketSeries.Low.Last(i) >= soliderOneOpen)
                            {
                                leftSpace = true;
                            }
                            else
                            {
                                leftSpace = false;
                                break;
                            }

                        }
                    }

                }
                else if (isThreeSoliderBearish)
                {
                    if (previousCandleHigh > soliderOneOpen && previousCandleHigh < soliderOneHigh)
                    {
                        for (int i = leftSpacePeriod + 1; i > 1; i--)
                        {
                            if (MarketSeries.High.Last(i) <= previousCandleHigh)
                            {
                                leftSpace = true;
                            }
                            else
                            {
                                leftSpace = false;
                                break;
                            }
                        }
                    }
                    else if (previousCandleHigh <= soliderOneOpen)
                    {
                        for (int i = leftSpacePeriod + 1; i > 1; i--)
                        {
                            if (MarketSeries.Low.Last(i) <= soliderOneOpen)
                            {
                                leftSpace = true;
                            }
                            else
                            {
                                leftSpace = false;
                                break;
                            }
                        }
                    }
                }
            }
            else
                leftSpace = true;

            // Breakout check
            bool breakoutOk = false;
            if (breakoutFilter)
            {
                var candleOneDivided = soliderOneRange / divideTo;
                var candleTwoDivided = soliderTwoRange / divideTo;
                var candleThreeDivided = soliderThreeRange / divideTo;
                if (isThreeSoliderBullish)
                {
                    if ((previousCandleHigh + candleOneDivided) <= soliderOneHigh && (soliderOneHigh + candleTwoDivided) <= soliderTwoHigh && (soliderTwoHigh + candleThreeDivided) <= soliderThreeHigh)
                        breakoutOk = true;
                }
                else if (isThreeSoliderBearish)
                {
                    if ((previousCandleLow - candleOneDivided) >= soliderOneLow && (soliderOneLow - candleTwoDivided) >= soliderTwoLow && (soliderTwoLow - candleThreeDivided) >= soliderThreeLow)
                        breakoutOk = true;
                }
            }
            else
                breakoutOk = true;

            // Acr Check
            bool isAcrOk = false;
            if (checkACR)
            {
                isAcrOk = Acr(acrPeriod);
            }
            else
                isAcrOk = true;

            // Time Filter
            bool isTimeCorrect = false;
            if (timeFilter || avoidDecember || avoidFriday)
                isTimeCorrect = timeFilterCheck();
            else
                isTimeCorrect = true;

            if (isAcrOk && isTimeCorrect && leftSpace && rejectionOk && volatilityOk && trendOk && sizeOk && breakoutOk)
            {
                if (isThreeSoliderBullish)
                    DrawPoint(index, 0);
                else if (isThreeSoliderBearish)
                    DrawPoint(index, 1);
            }
        }

        private void DrawPoint(int index, int candleType)
        {
            if (alarmIndex != index && Alarm)
                Notifications.PlaySound(alarmFile);
            alarmIndex = index;
            if (candleType == 0)
                DownPoint[index - 1] = MarketSeries.Low[index - 1] - (Symbol.PipSize * 5);
            if (candleType == 1)
                UpPoint[index - 1] = MarketSeries.High[index - 1] + (Symbol.PipSize * 5);

        }



        // Average previous candles range calculator
        private bool Acr(int period)
        {
            var candleOneAcr = false;
            var candleTwoAcr = false;
            var candleThreeAcr = false;
            for (int candleNumber = 1; candleNumber <= 3; candleNumber++)
            {
                double range_current = 0;
                double range_acr = 0;


                range_current = (MarketSeries.High.Last(candleNumber) - MarketSeries.Low.Last(candleNumber)) * Math.Pow(10, Symbol.Digits - 1);
                range_current = Math.Round(range_current, 0);


                for (int i = period + 1; i > 1; i--)
                    range_acr += (MarketSeries.High.Last(i) - MarketSeries.Low.Last(i)) * Math.Pow(10, Symbol.Digits - 1);

                range_acr /= period;
                range_acr = Math.Round(range_acr, 0);

                if (range_current > range_acr && range_acr != 0)
                {
                    switch (candleNumber)
                    {
                        case 1:
                            candleOneAcr = true;
                            break;
                        case 2:
                            candleTwoAcr = true;
                            break;
                        case 3:
                            candleThreeAcr = true;
                            break;
                    }
                }
                else
                    return false;
            }
            if (candleOneAcr && candleTwoAcr && candleThreeAcr)
                return true;
            return false;
        }



        // Checking the opening time of candle
        private bool timeFilterCheck()
        {
            if (avoidDecember && MarketSeries.OpenTime.Last(1).Month == 12)
                return false;
            if (avoidFriday && MarketSeries.OpenTime.Last(1).DayOfWeek == DayOfWeek.Friday)
                return false;
            if (MarketSeries.OpenTime.Last(1).Hour >= startHour && MarketSeries.OpenTime.Last(1).Hour <= endHour)
                return true;
            else
                return false;
        }



        // Checking Rejection
        private int isItRejection(double candleHigh, double candleLow, double candleOpen, double candleClose)
        {
            // Rule Number one: The candle open and close must be above or below the 50% of candle range
            bool rule1 = false;
            bool bullishRejection = false;
            bool bearishRejection = false;
            var candleRangePips = (candleHigh - candleLow) * Math.Pow(10, Symbol.Digits - 1);
            var candleStartPercent = (candleRangePips * startPercent) / 100;
            var candleSixtyFivePercent = (candleRangePips * 65) / 100;
            var candleSeventyPercent = (candleRangePips * 70) / 100;
            if (candleOpen >= ((candleStartPercent * Symbol.PipSize) + candleLow) && candleClose >= ((candleStartPercent * Symbol.PipSize) + candleLow))
            {
                rule1 = true;
                bullishRejection = true;

            }
            else if (candleOpen <= (candleHigh - (candleStartPercent * Symbol.PipSize)) && candleClose <= (candleHigh - (candleStartPercent * Symbol.PipSize)))
            {
                rule1 = true;
                bearishRejection = true;
            }
            // Rule Number Two: If candle Open is between 50% - 60%(Bullish) or 50% - 40%(Bearish) of the candle range then the close must be above 70% or below 30%
            bool rule2 = false;
            if (rule1 && bullishRejection && (candleOpen >= ((candleStartPercent * Symbol.PipSize) + candleLow) && candleOpen <= ((candleSixtyFivePercent * Symbol.PipSize) + candleLow)))
            {
                var candleSeventyPrice = (candleSeventyPercent * Symbol.PipSize) + candleLow;
                if (candleClose >= candleSeventyPrice)
                    rule2 = true;
            }
            else if (rule1 && bearishRejection && (candleOpen <= (candleHigh - (candleStartPercent * Symbol.PipSize)) && candleOpen >= (candleHigh - (candleSixtyFivePercent * Symbol.PipSize))))
            {
                var candleSeventyPrice = candleHigh - (candleSeventyPercent * Symbol.PipSize);
                if (candleClose <= candleSeventyPrice)
                    rule2 = true;
            }
            else
                rule2 = true;
            if (rule1 && rule2 && bullishRejection)
                return 1;
            else if (rule1 && rule2 && bearishRejection)
                return 2;
            else
                return 0;

        }
    }
}
