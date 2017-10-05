using System;
using System.Linq;
using System.Reflection;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;

namespace cAlgo
{
    [Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class MTFIchimokuKinkoHyo : Indicator
    {
        [Parameter("TimeFrame", DefaultValue = "Minute30")]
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

        [Output("SenkouSpanB", Color = Colors.Purple, LineStyle = LineStyle.Lines)]
        public IndicatorDataSeries SenkouSpanB { get; set; }

        [Output("SenkouSpanA", Color = Colors.Yellow, LineStyle = LineStyle.Lines)]
        public IndicatorDataSeries SenkouSpanA { get; set; }

        private MarketSeries _ichimokuSeries;
        private IchimokuKinkoHyo _ichimoku;

        protected override void Initialize()
        {
            _ichimokuSeries = MarketData.GetSeries(IchimokuTimeFrame);
            _ichimoku = Indicators.IchimokuKinkoHyo(_ichimokuSeries, TenkanSenPeriods, KijunSenPeriods, SenkouSpanBPeriods);
        }

        public override void Calculate(int index)
        {
            var ichimokuIndex = _ichimokuSeries.GetIndexByDate(MarketSeries.OpenTime[index]);
            if (ichimokuIndex == -1)
                return;
            TenkanSen[index] = _ichimoku.TenkanSen[ichimokuIndex];
            KijunSen[index] = _ichimoku.KijunSen[ichimokuIndex];
            ChikouSpan[index] = _ichimoku.ChikouSpan[ichimokuIndex];
            SenkouSpanB[index] = _ichimoku.SenkouSpanB[ichimokuIndex];
            SenkouSpanA[index] = _ichimoku.SenkouSpanA[ichimokuIndex];

            var color = SenkouSpanA[index] > SenkouSpanB[index] ? ColorOf("SenkouSpanA") : ColorOf("SenkouSpanB");
            ChartObjects.DrawLine("fill cloud " + index, index, SenkouSpanA[index], index, SenkouSpanB[index], color, 1.0, LineStyle.DotsVeryRare);
        }

        private Colors ColorOf(string indicatorDataSeries)
        {
            return GetType().GetProperty(indicatorDataSeries).GetCustomAttributes(true).OfType<OutputAttribute>().First().Color;
        }
    }
}
