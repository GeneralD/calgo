/*
The desired cBot will operate with Bollinger Bands. 

Strategy:

BUY rules: price touch the lower bands
SELL rules: price touch the uppen bands
 
Close trades if price touched the middle bands
Additional Parameters needs to be added:

TIMER - time period, within which the EA looks for entry opportunities:

UseTiming - if true, the EA trades at a certain time.
Start_Hour - operation start time (terminal time is used);
Stop_Hour - stop searching for entry opportunities;
 
BBands - all settings of the Bollinger Bands indicator;
 

TRADE - main trade settings;

Long Position - allow buying;
Short Position - allow selling;
BB_Zdvig - the difference between the border line of the Bollinger Bands indicator and the price during the market entry;
Min BB_channel - the minimum width of the Bollinger Bands channel, at which the EA is allowed to trade;
Max BB_channel - the maximum width of the Bollinger Bands channel, at which the EA is allowed to trade;
MaxSpread - the maximum spread for five digit quotes, at which the EA is allowed to trade (all other settings in points are calculated for four digit quotes by default);
Lots - trading lot size for opening orders;
DepoStep - auto lot. Example: if Lots = 0.01, and DepoStep = 100, the initial order has the volume of 0.01 per each $100. In case the deposit is $100, the EA opens orders of 0.1 lots. If 0, the EA trades a fixed lot set in Lots;
OpenPlay - window notifying of a new order opening;
SL - stop loss;
TP - take profit.
*/

using System;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Indicators;

namespace cAlgo {
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class NewcBot : Robot {
        [Parameter("Identifier", DefaultValue = 1000, Step = 1)]
        public int MagicNumber { get; set; }

        [Parameter("Long Trade", DefaultValue = true)]
        public bool LongPosition { get; set; }

        [Parameter("Short Trade", DefaultValue = true)]
        public bool ShortPosition { get; set; }

        [Parameter("Quantity (Lots)", DefaultValue = 0, MinValue = 0, Step = .01)]
        public double Lots { get; set; }

        [Parameter("Risk (%)", DefaultValue = 10, MinValue = 0, MaxValue = 100, Step = .01)]
        public double DepoStep { get; set; }

        [Parameter("Slippage", DefaultValue = 1, MinValue = 0, MaxValue = 10, Step = .5)]
        public double MarketRange { get; set; }

        [Parameter("StopLoss (Pips)", DefaultValue = 0, MinValue = 0, Step = 1)]
        public double SL { get; set; }

        [Parameter("TakeProfit (Pips)", DefaultValue = 0, MinValue = 0, Step = 1)]
        public double TP { get; set; }

        [Parameter("Trading-Timer", DefaultValue = true)]
        public bool UseTiming { get; set; }

        [Parameter("Local Time (UTC±)", DefaultValue = 9, MinValue = -24, MaxValue = 24, Step = 1)]
        public int LocalTimeDiff { get; set; }

        [Parameter("Start Hour", DefaultValue = 0, MinValue = 0, MaxValue = 23, Step = 1)]
        public int StartHour { get; set; }

        [Parameter("Start Minute", DefaultValue = 0, MinValue = 0, MaxValue = 60, Step = 1)]
        public int StartMinute { get; set; }

        [Parameter("Pause Hour", DefaultValue = 8, MinValue = 0, MaxValue = 23, Step = 1)]
        public int EndHour { get; set; }

        [Parameter("Pause Minute", DefaultValue = 0, MinValue = 0, MaxValue = 60, Step = 1)]
        public int EndMinute { get; set; }

        [Parameter("BB Periods", DefaultValue = 20, MinValue = 1, Step = 1)]
        public int BBPeriods { get; set; }

        [Parameter("BB Standard Diviations", DefaultValue = 2, MinValue = 1, Step = .1)]
        public double BBStandardDeviations { get; set; }

        [Parameter("BB Moving Average Type", DefaultValue = MovingAverageType.Simple)]
        public MovingAverageType BBMAType { get; set; }

        [Parameter("Margin of BB and Price (Pips)", DefaultValue = 0, Step = .1)]
        public double BBZdvig { get; set; }

        [Parameter("BB width Min (Pips)", DefaultValue = 0, MinValue = 0, Step = 1)]
        public double MinBBChannel { get; set; }

        [Parameter("BB width Max (Pips)", DefaultValue = 50, MinValue = 0, Step = 1)]
        public double MaxBBChannel { get; set; }

        private BollingerBands bollingerBands;

        protected override void OnStart() {
            bollingerBands = Indicators.BollingerBands(MarketSeries.Close, BBPeriods, BBStandardDeviations, BBMAType);
        }

        protected override void OnTick() {
            var p = Position;
            var v = MarketSeries.Close.LastValue;
            var m = bollingerBands.Main.LastValue;
            if (p != null) {
                switch (p.TradeType) {
                    case TradeType.Buy:
                        if (v > m) ClosePosition(p);
                        break;
                    case TradeType.Sell:
                        if (v < m) ClosePosition(p);
                        break;
                }
                return;
            }

            var t = bollingerBands.Top.LastValue;
            var b = bollingerBands.Bottom.LastValue;
            var w = t - b;
            if (MinBBChannel * Symbol.PipSize <= w && w <= MaxBBChannel * Symbol.PipSize) {
                var margin = BBZdvig * Symbol.PipSize;
                if (v >= t + margin && ShortPosition) {
                    ExecuteOrder(TradeType.Sell, SL, TP);
                } else if (v <= b - margin && LongPosition) {
                    ExecuteOrder(TradeType.Buy, SL, TP);
                }
            }
        }

        private void ExecuteOrder(TradeType tradeType, double stopLossInPips, double takeProfitInPips) {
            if (Position != null) return;
            if (!AllowNewTrading) return;

            var marginVolume = Account.FreeMargin * (DepoStep / 100d);
            var maxLost = stopLossInPips * Symbol.PipValue * Symbol.LotSize;
            var quantity = marginVolume / maxLost + Lots;
            var volume = Symbol.QuantityToVolume(quantity); // lot -> volume
            var normalized = Symbol.NormalizeVolume(volume, RoundingMode.Down);
            var label = string.Format("{0} [{1}]", LabelPrefix, Time);

            Print("TP: {0:0.##}, SL: {1:0.##}, Volume: {2:n0}", takeProfitInPips, stopLossInPips, normalized);
            if (takeProfitInPips > 0 && stopLossInPips > 0) {
                ExecuteMarketOrder(tradeType, Symbol, normalized, label,
                    stopLossInPips, takeProfitInPips, MarketRange);
            } else Print("Failed to open new position! Cu'z calculated TP or SL is 0.");
        }

        private string LabelPrefix {
            get { return string.Format("{0}:{1} ({2})", GetType().Name, MagicNumber, Symbol.Code); }
        }

        private Position Position {
            get { return Positions.FirstOrDefault(position => position.Label.StartsWith(LabelPrefix)); }
        }

        private bool AllowNewTrading {
            get {
                if (!UseTiming) return true;
                var h = (Time.Hour + LocalTimeDiff + 24) % 24;
                var m = Time.Minute;
                var beforeEnd = h <= EndHour && m <= EndMinute;
                var afterStart = StartHour <= h && StartMinute <= m;
                return EndHour < StartHour || EndHour == StartHour && EndMinute < StartMinute
                    ? afterStart || beforeEnd
                    : afterStart && beforeEnd;
            }
        }
    }
}