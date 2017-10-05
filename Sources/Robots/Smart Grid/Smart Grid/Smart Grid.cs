//+------------------------------------------------------------------+
//|                                                  Smart Grid      |
//|                                      Copyright 2014, MD SAIF     |
//|                                   http://www.facebook.com/cls.fx |
//+------------------------------------------------------------------+
//-Grid trader cBot based on Bar-Time & Trend. For range market & 15 minute TimeFrame is best.

using System;
using cAlgo.API;

namespace cAlgo {
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class SmartGrid : Robot {
        [Parameter("Buy", DefaultValue = true)]
        public bool Buy { get; set; }

        [Parameter("Sell", DefaultValue = true)]
        public bool Sell { get; set; }

        [Parameter("Pip Step", DefaultValue = 10, MinValue = 1)]
        public int PipStep { get; set; }

        [Parameter("First Volume", DefaultValue = 1000, MinValue = 1000, Step = 1000)]
        public int FirstVolume { get; set; }

        [Parameter("Volume Exponent", DefaultValue = 1.0, MinValue = 0.1, MaxValue = 5.0)]
        public double VolumeExponent { get; set; }

        [Parameter("Max Spread", DefaultValue = 3.0)]
        public double MaxSpread { get; set; }

        [Parameter("Average TP", DefaultValue = 3, MinValue = 1)]
        public int AverageTp { get; set; }

        private const string Label = "cls";
        private Position _position;
        private DateTime _tc31;
        private bool _gi21;
        private double _spD;
        private bool _cStop;

        protected override void OnStart() {
        }

        protected override void OnTick() {
            _spD = (Symbol.Ask - Symbol.Bid)/Symbol.PipSize;
            if (o_tm(TradeType.Buy) > 0) f0_86(pnt_12(TradeType.Buy), AverageTp);
            if (o_tm(TradeType.Sell) > 0) f0_88(pnt_12(TradeType.Sell), AverageTp);
            if (MaxSpread >= _spD && !_cStop) Open_24();
            Rcn();
        }

        protected override void OnError(Error error) {
            if (error.Code != ErrorCode.NoMoney) return;
            _cStop = true;
            Print("openning stopped because: not enough money");
        }

        protected override void OnBar() {
            RefreshData();
        }

        protected override void OnStop() {
            ChartObjects.RemoveAllObjects();
        }

        private void Open_24() {
            if (Buy && o_tm(TradeType.Buy) == 0 && MarketSeries.Close.Last(1) > MarketSeries.Close.Last(2)) {
                _gi21 = OrderSend(TradeType.Buy, Fer(FirstVolume));
                if (_gi21) _tc31 = MarketSeries.OpenTime.Last(0);
                else Print("First BUY openning error at: ", Symbol.Ask, "Error Type: ", LastResult.Error);
            }
            if (Sell && o_tm(TradeType.Sell) == 0 && MarketSeries.Close.Last(2) > MarketSeries.Close.Last(1)) {
                _gi21 = OrderSend(TradeType.Sell, Fer(FirstVolume));
                if (_gi21) MarketSeries.OpenTime.Last(0);
                else Print("First SELL openning error at: ", Symbol.Bid, "Error Type: ", LastResult.Error);
            }
            N_28();
        }

        private void N_28() {
            if (o_tm(TradeType.Buy) > 0) {
                if (Math.Round(Symbol.Ask, Symbol.Digits) <
                    Math.Round(D_TD(TradeType.Buy) - PipStep*Symbol.PipSize, Symbol.Digits) &&
                    _tc31 != MarketSeries.OpenTime.Last(0)) {
                    var gl57 = n_lt(TradeType.Buy);
                    _gi21 = OrderSend(TradeType.Buy, Fer(gl57));
                    if (_gi21) _tc31 = MarketSeries.OpenTime.Last(0);
                    else Print("Next BUY openning error at: ", Symbol.Ask, "Error Type: ", LastResult.Error);
                }
            }
            if (o_tm(TradeType.Sell) <= 0) return;
            if (!(Math.Round(Symbol.Bid, Symbol.Digits) >
                  Math.Round(U_TD(TradeType.Sell) + PipStep*Symbol.PipSize, Symbol.Digits))) return;
            var gl59 = n_lt(TradeType.Sell);
            _gi21 = OrderSend(TradeType.Sell, Fer(gl59));
            if (_gi21) MarketSeries.OpenTime.Last(0);
            else Print("Next SELL openning error at: ", Symbol.Bid, "Error Type: ", LastResult.Error);
        }

        private bool OrderSend(TradeType trdTp, long iVol) {
            var cd8 = false;
            if (iVol > 0) {
                var result = ExecuteMarketOrder(trdTp, Symbol, iVol, Label, 0, 0, 0, "smart_grid");

                if (result.IsSuccessful) {
                    Print(trdTp, "Opened at: ", result.Position.EntryPrice);
                    cd8 = true;
                }
                else Print(trdTp, "Openning Error: ", result.Error);
            }
            else Print("Volume calculation error: Calculated Volume is: ", iVol);
            return cd8;
        }

        private void f0_86(double ai4, int ad8) {
            foreach (var position in Positions) {
                if (position.Label != Label || position.SymbolCode != Symbol.Code) continue;
                if (position.TradeType != TradeType.Buy) continue;
                double? li16 = Math.Round(ai4 + ad8*Symbol.PipSize, Symbol.Digits);
                if (position.TakeProfit != li16)
                    ModifyPosition(position, position.StopLoss, li16);
            }
        }

        private void f0_88(double ai4, int ad8) {
            foreach (var position in Positions) {
                if (position.Label != Label || position.SymbolCode != Symbol.Code) continue;
                if (position.TradeType != TradeType.Sell) continue;
                double? li16 = Math.Round(ai4 - ad8*Symbol.PipSize, Symbol.Digits);
                if (position.TakeProfit != li16)
                    ModifyPosition(position, position.StopLoss, li16);
            }
        }

        private void Rcn() {
            if (o_tm(TradeType.Buy) > 1) {
                var y = pnt_12(TradeType.Buy);
                ChartObjects.DrawHorizontalLine("bpoint", y, Colors.Yellow, 2, LineStyle.Dots);
            }
            else
                ChartObjects.RemoveObject("bpoint");
            if (o_tm(TradeType.Sell) > 1) {
                var z = pnt_12(TradeType.Sell);
                ChartObjects.DrawHorizontalLine("spoint", z, Colors.HotPink, 2, LineStyle.Dots);
            }
            else
                ChartObjects.RemoveObject("spoint");
            ChartObjects.DrawText("pan", A_cmt_calc(), StaticPosition.TopLeft, Colors.Tomato);
        }

        private string A_cmt_calc() {
            var sp4 = "\nSpread = " + Math.Round(_spD, 1);
            var nb6 = "\nwww.facebook.com/cls.fx\n";
            var ppb = "";
            var lpb = "";
            if (o_tm(TradeType.Buy) > 0) {
                var igl = Math.Round((pnt_12(TradeType.Buy) - Symbol.Bid)/Symbol.PipSize, 1);
                ppb = "\nBuy Target Away = " + igl;
            }
            if (o_tm(TradeType.Sell) > 0) {
                var osl = Math.Round((Symbol.Ask - pnt_12(TradeType.Sell))/Symbol.PipSize, 1);
                lpb = "\nSell Target Away = " + osl;
            }
            if (_spD > MaxSpread) return "MAX SPREAD EXCEED";
            return "Smart Grid" + nb6 + sp4 + ppb + lpb;
        }

        private int o_tm(TradeType tradeType) {
            var side = 0;

            for (var i = Positions.Count - 1; i >= 0; i--) {
                _position = Positions[i];
                if (_position.Label != Label || _position.SymbolCode != Symbol.Code) continue;
                if (_position.TradeType == tradeType)
                    side++;
            }
            return side;
        }

        private double pnt_12(TradeType tradeType) {
            double result = 0;
            double averagePrice = 0;
            long count = 0;

            for (var i = Positions.Count - 1; i >= 0; i--) {
                _position = Positions[i];
                if (_position.Label != Label || _position.SymbolCode != Symbol.Code) continue;
                if (_position.TradeType != tradeType) continue;
                averagePrice += _position.EntryPrice*_position.Volume;
                count += _position.Volume;
            }
            if (averagePrice > 0 && count > 0)
                result = Math.Round(averagePrice/count, Symbol.Digits);
            return result;
        }

        private double D_TD(TradeType tradeType) {
            double dTd = 0;

            for (var i = Positions.Count - 1; i >= 0; i--) {
                _position = Positions[i];
                if (_position.Label != Label || _position.SymbolCode != Symbol.Code) continue;
                if (_position.TradeType != tradeType) continue;
                if (dTd <= 0) {
                    dTd = _position.EntryPrice;
                    continue;
                }
                if (_position.EntryPrice < dTd)
                    dTd = _position.EntryPrice;
            }
            return dTd;
        }

        private double U_TD(TradeType tradeType) {
            double uTd = 0;

            for (var i = Positions.Count - 1; i >= 0; i--) {
                _position = Positions[i];
                if (_position.Label != Label || _position.SymbolCode != Symbol.Code) continue;
                if (_position.TradeType != tradeType) continue;
                if (uTd <= 0) {
                    uTd = _position.EntryPrice;
                    continue;
                }
                if (_position.EntryPrice > uTd)
                    uTd = _position.EntryPrice;
            }
            return uTd;
        }

        private double f_tk(TradeType tradeType) {
            double prc4 = 0;
            var tk4 = 0;
            for (var i = Positions.Count - 1; i >= 0; i--) {
                _position = Positions[i];
                if (_position.Label != Label || _position.SymbolCode != Symbol.Code) continue;
                if (_position.TradeType != tradeType) continue;
                if (tk4 != 0 && tk4 <= _position.Id) continue;
                prc4 = _position.EntryPrice;
                tk4 = _position.Id;
            }
            return prc4;
        }

        private long lt_8(TradeType tradeType) {
            long lot4 = 0;
            var tk4 = 0;
            for (var i = Positions.Count - 1; i >= 0; i--) {
                _position = Positions[i];
                if (_position.Label != Label || _position.SymbolCode != Symbol.Code) continue;
                if (_position.TradeType != tradeType) continue;
                if (tk4 != 0 && tk4 <= _position.Id) continue;
                lot4 = _position.Volume;
                tk4 = _position.Id;
            }
            return lot4;
        }

        private int Grd_Ex(TradeType tradeType1, TradeType tradeType2) {
            var prc4 = f_tk(tradeType2);
            var tk4 = 0;
            for (var i = Positions.Count - 1; i >= 0; i--) {
                _position = Positions[i];
                if (_position.Label != Label || _position.SymbolCode != Symbol.Code) continue;
                if (_position.TradeType == tradeType1 && tradeType1 == TradeType.Buy) {
                    if (Math.Round(_position.EntryPrice, Symbol.Digits) <= Math.Round(prc4, Symbol.Digits))
                        tk4++;
                }
                if (_position.TradeType != tradeType1 || tradeType1 != TradeType.Sell) continue;
                if (Math.Round(_position.EntryPrice, Symbol.Digits) >= Math.Round(prc4, Symbol.Digits))
                    tk4++;
            }
            return (tk4);
        }

        private long n_lt(TradeType tradeType) {
            var icG = Grd_Ex(tradeType, tradeType);
            var giC = lt_8(tradeType);
            var ld4 = Symbol.NormalizeVolume(giC*Math.Pow(VolumeExponent, icG));
            return ld4;
        }

        private long Fer(long ic8) {
            var gaI = Symbol.VolumeMin;
            var dcI = Symbol.VolumeMax;
            if (ic8 < gaI) ic8 = gaI;
            if (ic8 > dcI) ic8 = dcI;
            return ic8;
        }
    }
}