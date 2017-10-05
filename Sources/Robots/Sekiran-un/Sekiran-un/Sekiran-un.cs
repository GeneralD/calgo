using System.Linq;
using cAlgo.API;
using cAlgo.Lib;

namespace cAlgo {
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class Sekiranun : Robot {
        [Parameter("Risk Allocation (%)", DefaultValue = 20, MinValue = 0, MaxValue = 100, Step = 1)]
        public double RiskAllocation { get; set; }

        [Parameter("Stop Loss", DefaultValue = 15, MinValue = 1, MaxValue = 300, Step = .1)]
        public double StopLoss { get; set; }

        [Parameter("Trail Start", DefaultValue = 300, MinValue = 1, MaxValue = 1000, Step = 1)]
        public int TrailStart { get; set; }

        [Parameter("Trail Step", DefaultValue = 3, MinValue = 0, MaxValue = 50, Step = 1)]
        public int TrailStep { get; set; }

        [Parameter("Trail Stop Min", DefaultValue = 10, MinValue = 0, MaxValue = 100, Step = 1)]
        public int TrailStopMin { get; set; }

        [Parameter("TimeFrame A", DefaultValue = "Minute10")]
        public TimeFrame TimeFrameA { get; set; }

        [Parameter("TimeFrame B", DefaultValue = "Minute15")]
        public TimeFrame TimeFrameB { get; set; }

        [Parameter("TimeFrame C", DefaultValue = "Minute20")]
        public TimeFrame TimeFrameC { get; set; }

        [Parameter("Tenkan Sen Periods", DefaultValue = 9, MinValue = 7, MaxValue = 11, Step = 1)]
        public int TenkanSenPeriods { get; set; }

        [Parameter("Kijun Sen Periods", DefaultValue = 26, MinValue = 24, MaxValue = 28, Step = 1)]
        public int KijunSenPeriods { get; set; }

        [Parameter("Senkou Span B Periods", DefaultValue = 52, MinValue = 49, MaxValue = 55, Step = 1)]
        public int SenkouSpanBPeriods { get; set; }

        [Parameter("Open Buy Position", DefaultValue = 3, MinValue = 1, MaxValue = 3)]
        public int BuyCount { get; set; }

        [Parameter("Open Sell Position", DefaultValue = 3, MinValue = 1, MaxValue = 3)]
        public int SellCount { get; set; }

        [Parameter("Close Buy Position", DefaultValue = 2, MinValue = 0, MaxValue = 2)]
        public int CloseBuyCount { get; set; }

        [Parameter("Close Sell Position", DefaultValue = 2, MinValue = 0, MaxValue = 2)]
        public int CloseSellCount { get; set; }

        [Parameter("Position Management Label", DefaultValue = "Sekiran-un")]
        public string Label { get; set; }

        private MTFIchimokuKinkoHyo[] _ichimokuKinkoHyos;

        protected override void OnStart() {
            if (BuyCount <= CloseBuyCount || SellCount <= CloseSellCount) {
                Print("Invalid parameter values!");
                Stop();
                return;
            }

            _ichimokuKinkoHyos = new[] {
                Indicators.GetIndicator<MTFIchimokuKinkoHyo>(TimeFrameA,
                    TenkanSenPeriods, KijunSenPeriods, SenkouSpanBPeriods),
                Indicators.GetIndicator<MTFIchimokuKinkoHyo>(TimeFrameB,
                    TenkanSenPeriods, KijunSenPeriods, SenkouSpanBPeriods),
                Indicators.GetIndicator<MTFIchimokuKinkoHyo>(TimeFrameC,
                    TenkanSenPeriods, KijunSenPeriods, SenkouSpanBPeriods),
            };
        }

        protected override void OnTick() {
            var val = MarketSeries.Close.LastValue;
            var buySignalCount =
                _ichimokuKinkoHyos.Count(ikh => ikh.SenkouSpanA.LastValue < val && ikh.SenkouSpanB.LastValue < val);
            var sellSignalCount =
                _ichimokuKinkoHyos.Count(ikh => ikh.SenkouSpanA.LastValue > val && ikh.SenkouSpanB.LastValue > val);

            if (Positions.Any(p => p.Label == Label)) { // can close position
                if (buySignalCount <= CloseBuyCount) {
                    var position = Positions.FirstOrDefault(p => p.Label == Label && p.TradeType == TradeType.Buy);
                    if (position != null) ClosePosition(position);
                } else if (sellSignalCount <= CloseSellCount) {
                    var position = Positions.FirstOrDefault(p => p.Label == Label && p.TradeType == TradeType.Sell);
                    if (position != null) ClosePosition(position);
                }
            } else { // can open position
                if (buySignalCount >= BuyCount) {
                    ExecuteOrder(TradeType.Buy);
                } else if (sellSignalCount >= SellCount) {
                    ExecuteOrder(TradeType.Sell);
                }
            }

            Positions.ToList().ForEach(p => p.trailStop(this, TrailStart, TrailStep, TrailStopMin));
        }

        private void ExecuteOrder(TradeType tradeType) {
            var marginVolume = Account.FreeMargin*(RiskAllocation/100d);
            var maxLost = StopLoss*Symbol.PipValue*Symbol.LotSize;
            var quantity = marginVolume/maxLost;
            var volume = Symbol.QuantityToVolume(quantity);
            var normalized = Symbol.NormalizeVolume(volume);
            ExecuteMarketOrder(tradeType, Symbol, normalized, Label, StopLoss, null);
        }
    }
}