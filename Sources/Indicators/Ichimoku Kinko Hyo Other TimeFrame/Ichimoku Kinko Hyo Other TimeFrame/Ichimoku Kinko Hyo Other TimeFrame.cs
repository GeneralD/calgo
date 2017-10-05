using System;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;

namespace cAlgo
{
    /// <summary>
    /// CAUTION! This indicator may not return last value.<br />This is MTF of
    /// IchimokuKinkoHyo, when using timeframe larger than chart's timeframe, this
    /// indicator values are smoothed.
    /// </summary>
    [Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class IchimokuKinkoHyoOtherTimeFrame : Indicator, IchimokuKinkoHyo
    {
        [Parameter("TimeFrame", DefaultValue = "Hour2")]
        public TimeFrame IchimokuTimeFrame { get; set; }

        [Parameter("Tenkan Sen Periods", DefaultValue = 9, MinValue = 7, MaxValue = 11, Step = 1)]
        public int TenkanSenPeriods { get; set; }

        [Parameter("Kijun Sen Periods", DefaultValue = 26, MinValue = 24, MaxValue = 28, Step = 1)]
        public int KijunSenPeriods { get; set; }

        [Parameter("Senkou Span B Periods", DefaultValue = 52, MinValue = 49, MaxValue = 55, Step = 1)]
        public int SenkouSpanBPeriods { get; set; }

        [Output("TenkanSen", Color = Colors.Red)]
        public IndicatorDataSeries TenkanSen { get; set; }

        [Output("Kijunsen", Color = Colors.Blue)]
        public IndicatorDataSeries KijunSen { get; set; }

        [Output("ChikouSpan", Color = Colors.DarkViolet)]
        public IndicatorDataSeries ChikouSpan { get; set; }

        [Output("SenkouSpanB", Color = Colors.Red, LineStyle = LineStyle.Lines)]
        public IndicatorDataSeries SenkouSpanB { get; set; }

        [Output("SenkouSpanA", Color = Colors.Green, LineStyle = LineStyle.Lines)]
        public IndicatorDataSeries SenkouSpanA { get; set; }

        private MarketSeries ichimokuSeries;
        private IchimokuKinkoHyo ichimoku;
        private int previousCalculatedIndex;

        protected override void Initialize()
        {
            ichimokuSeries = MarketData.GetSeries(IchimokuTimeFrame);
            ichimoku = Indicators.IchimokuKinkoHyo(ichimokuSeries, TenkanSenPeriods, KijunSenPeriods, SenkouSpanBPeriods);
        }

        public override void Calculate(int index)
        {
            var ichimokuIndex = GetIndexByDate(ichimokuSeries, MarketSeries.OpenTime[index]);
//			Print(ichimokuIndex + " : " + index);
            if (ichimokuIndex == -1)
                return;
            TenkanSen[index] = ichimoku.TenkanSen[ichimokuIndex];
            KijunSen[index] = ichimoku.KijunSen[ichimokuIndex];
            ChikouSpan[index] = ichimoku.ChikouSpan[ichimokuIndex];
            SenkouSpanB[index] = ichimoku.SenkouSpanB[ichimokuIndex];
            SenkouSpanA[index] = ichimoku.SenkouSpanA[ichimokuIndex];

            for (var i = previousCalculatedIndex; i < index; i++)
            {
                var j = i - previousCalculatedIndex;
                var interval = index - previousCalculatedIndex;
                if (j > 0)
                {
                    SenkouSpanA[i] = (SenkouSpanA[previousCalculatedIndex] * (interval - j) + SenkouSpanA[index] * j) / interval;
                    SenkouSpanB[i] = (SenkouSpanB[previousCalculatedIndex] * (interval - j) + SenkouSpanB[index] * j) / interval;
                }
                var color = SenkouSpanA[i] > SenkouSpanB[i] ? Colors.Green : Colors.Red;
                ChartObjects.DrawLine("fill cloud " + i, i, SenkouSpanA[i], i, SenkouSpanB[i], color, 1.0, LineStyle.DotsVeryRare);
            }
            previousCalculatedIndex = index;
        }

        private int GetIndexByDate(MarketSeries series, DateTime time)
        {
            for (var i = series.Close.Count - 1; i > 0; i--)
                if (time == series.OpenTime[i])
                    return i;
            return -1;
        }
    }
}
