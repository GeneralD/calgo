using System;
using System.Linq;
using Microsoft.Win32;
using cAlgo.API;
using cAlgo.API.Indicators;
using cAlgo.API.Internals;
using cAlgo.Indicators;

namespace cAlgo
{
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.Registry)]
    public class TMSBot : Robot
    {
        [Parameter("Label Perfix", DefaultValue = "TMSBot")]
        public string labelPerfix { get; set; }

        [Parameter("Scale In?", DefaultValue = false)]
        public bool scaleIn { get; set; }

        [Parameter("Scale Perfix", DefaultValue = "scci")]
        public string scalePerfix { get; set; }

        [Parameter("Scale In after:", DefaultValue = 1)]
        public double scalePips { get; set; }

        [Parameter("Contorl Scaled In Trades Volume?", DefaultValue = false)]
        public bool scalePositionControl { get; set; }

        [Parameter("Limit Scaling In?", DefaultValue = false)]
        public bool limitScalingIn { get; set; }

        [Parameter("Scale In #", DefaultValue = 2)]
        public int scaleNumber { get; set; }

        [Parameter("Mother Close?", DefaultValue = false)]
        public bool motherClose { get; set; }

        [Parameter("ATR Based SL", DefaultValue = true)]
        public bool atrSl { get; set; }

        [Parameter("ATR Periods", DefaultValue = 20)]
        public int atrPeriod { get; set; }

        [Parameter("ATR Multiplier", DefaultValue = 3)]
        public int atrMultiplier { get; set; }

        [Parameter("TDI Based Exit", DefaultValue = false)]
        public bool tdiBasedExit { get; set; }

        [Parameter("RR Based Exit", DefaultValue = false)]
        public bool rrBasedExit { get; set; }

        [Parameter("RR", DefaultValue = 2)]
        public double rrAmount { get; set; }

        [Parameter("Opposite Candle Exit", DefaultValue = false)]
        public bool candleBasedExit { get; set; }

        [Parameter("Same Exit for Profitable / Loser?", DefaultValue = false)]
        public bool sameExit { get; set; }

        [Parameter("Stop Trailing", DefaultValue = false)]
        public bool slTrail { get; set; }

        [Parameter("Pips Based?", DefaultValue = false)]
        public bool pipBased { get; set; }

        [Parameter("Profit", DefaultValue = 1)]
        public double profitSl { get; set; }

        [Parameter("Move SL", DefaultValue = 0.5)]
        public double moveSl { get; set; }

        [Parameter("R:R Based?", DefaultValue = false)]
        public bool rrBased { get; set; }

        [Parameter("Move SL to BE When Reward Reached", DefaultValue = 2)]
        public double beRSl { get; set; }

        [Parameter("Time Filter", DefaultValue = false)]
        public bool timeFilter { get; set; }

        [Parameter("Start Hour", DefaultValue = 4, MinValue = 0, MaxValue = 23)]
        public int startHour { get; set; }

        [Parameter("End Hour", DefaultValue = 13, MinValue = 0, MaxValue = 23)]
        public int endHour { get; set; }

        [Parameter("Avoid Monday?", DefaultValue = false)]
        public bool avoidMonday { get; set; }

        [Parameter("Avoid Friday?", DefaultValue = false)]
        public bool avoidFriday { get; set; }

        [Parameter("Avoid Holidays?", DefaultValue = false)]
        public bool avoidHolidays { get; set; }

        [Parameter("Avoid December?", DefaultValue = false)]
        public bool avoidDecember { get; set; }

        [Parameter("Order Distance", DefaultValue = 1, MinValue = 0.1, MaxValue = 20)]
        public double orderDistance { get; set; }

        [Parameter("% Risk Per Trade", DefaultValue = 0.5, MinValue = 0.1, MaxValue = 10.0)]
        public double riskPercentage { get; set; }

        [Parameter("HA Color Change Candle #", DefaultValue = 3)]
        public int haColor { get; set; }

        // TDI parameters
        [Parameter()]
        public DataSeries Source { get; set; }

        [Parameter("RSI Period", DefaultValue = 13)]
        public int RsiPeriod { get; set; }

        [Parameter("Price Period", DefaultValue = 2)]
        public int PricePeriod { get; set; }

        [Parameter("Signal Period", DefaultValue = 7)]
        public int SignalPeriod { get; set; }

        [Parameter("Signal/Price line Distance", DefaultValue = 1)]
        public double spDistance { get; set; }

        [Parameter("# Previous Bars Distance Check", DefaultValue = 3)]
        public int barsDistaceCheck { get; set; }

        [Parameter("Volatility Band", DefaultValue = 34)]
        public int Volatility { get; set; }

        [Parameter("Standard Deviations", DefaultValue = 2)]
        public int StDev { get; set; }

        [Parameter("Price Ma Type", DefaultValue = MovingAverageType.Simple)]
        public MovingAverageType PriceMaType { get; set; }

        [Parameter("Signal Ma Type", DefaultValue = MovingAverageType.Simple)]
        public MovingAverageType SignalMaType { get; set; }

        [Parameter("Trend Filter", DefaultValue = false)]
        public bool trendFilter { get; set; }

        [Parameter("Over Bought/Sold Filter", DefaultValue = false)]
        public bool overBSFilter { get; set; }

        [Parameter("Over Bought", DefaultValue = 80)]
        public double overBought { get; set; }

        [Parameter("Over Sold", DefaultValue = 20)]
        public double overSold { get; set; }

        [Parameter("Mommentum Filter", DefaultValue = false)]
        public bool mommentumFilter { get; set; }

        [Parameter("Buy Mommentum", DefaultValue = 50)]
        public double buyMommentum { get; set; }

        [Parameter("Sell Mommentum", DefaultValue = 50)]
        public double sellMommentum { get; set; }

        [Parameter("Stochastic Filter", DefaultValue = true)]
        public bool stochasticFilter { get; set; }

        [Parameter("Stochastic Ma Type", DefaultValue = MovingAverageType.Simple)]
        public MovingAverageType stMaType { get; set; }

        [Parameter("%K Periods", DefaultValue = 20)]
        public int kPeriods { get; set; }

        [Parameter("%K Slowing", DefaultValue = 3)]
        public int kSlowing { get; set; }

        [Parameter("%D Periods", DefaultValue = 20)]
        public int dPeriods { get; set; }

        // End of TDI Parameters

        // Holidays: Add holidays here
        int[,] holidays = 
        {
            {
                1,
                6,
                18
            },
            {
                15,
                0,
                0
            },
            {
                25,
                28,
                0
            },
            {
                25,
                0,
                0
            },
            {
                5,
                16,
                30
            },
            {
                2,
                29,
                0
            },
            {
                4,
                14,
                0
            },
            {
                15,
                0,
                0
            },
            {
                5,
                0,
                0
            },
            {
                3,
                10,
                0
            },
            {
                1,
                11,
                24
            },
            {
                8,
                26,
                0
            }
        };

        private AverageTrueRange atr;
        private RelativeStrengthIndex _rsi;
        private MovingAverage _price;
        private MovingAverage _signal;
        private BollingerBands _bollingerBands;
        private StochasticOscillator stochastic;
        private HeikenAshi heikenAshi;

        protected override void OnStart()
        {
            if (IsBacktesting)
                labelPerfix += " BT";
            if (scaleIn)
            {
                CreateSubKey();
                if (motherClose)
                    Positions.Closed += OnPositionClose;
            }
            atr = Indicators.AverageTrueRange(atrPeriod, MovingAverageType.Simple);
            _rsi = Indicators.RelativeStrengthIndex(Source, RsiPeriod);
            _bollingerBands = Indicators.BollingerBands(_rsi.Result, Volatility, StDev, MovingAverageType.Simple);
            _price = Indicators.MovingAverage(_rsi.Result, PricePeriod, PriceMaType);
            _signal = Indicators.MovingAverage(_rsi.Result, SignalPeriod, SignalMaType);
            stochastic = Indicators.StochasticOscillator(kPeriods, kSlowing, dPeriods, stMaType);
            heikenAshi = Indicators.GetIndicator<HeikenAshi>(1);
        }

        protected override void OnTick()
        {
            foreach (var position in Positions)
            {
                if (position.SymbolCode == Symbol.Code && position.Label.StartsWith(labelPerfix))
                {
                    if (position.NetProfit > 0)
                    {
                        if (slTrail)
                            stopTrailing(position);
                        if (scaleIn)
                            scalingIn(position);
                    }
                }
                else if (position.SymbolCode == Symbol.Code && position.Label.StartsWith(scalePerfix))
                {
                    if (position.NetProfit > 0)
                    {
                        if (slTrail)
                            stopTrailing(position);
                    }
                }
            }
        }

        // This method will be called after creation of each new bar instead of ticks
        protected override void OnBar()
        {
            foreach (var order in PendingOrders)
            {
                if (order.Label.StartsWith(labelPerfix) && order.SymbolCode == Symbol.Code)
                {
                    CancelPendingOrder(order);
                }
            }

            foreach (var position in Positions)
            {
                if ((position.Label.StartsWith(labelPerfix) || position.Label.StartsWith(scalePerfix)) && position.SymbolCode == Symbol.Code)
                {
                    if (position.Label.StartsWith(labelPerfix))
                        tradeManager(position);
                    return;
                }
            }

            // Latest Closed Candle Index
            int index = MarketSeries.Close.Count - 1;

            bool heikenAshiOk = false;
            bool bullishSignal = false;
            bool bearishSignal = false;
            if (heikenAshi.Close.Last(1) > heikenAshi.Open.Last(1))
            {
                for (int i = 2; i <= haColor + 1; i++)
                    if (heikenAshi.Close.Last(i) < heikenAshi.Open.Last(i))
                    {
                        heikenAshiOk = true;
                        bullishSignal = true;
                    }
            }
            else if (heikenAshi.Close.Last(1) < heikenAshi.Open.Last(1))
            {
                for (int i = 2; i <= haColor + 1; i++)
                    if (heikenAshi.Close.Last(i) > heikenAshi.Open.Last(i))
                    {
                        heikenAshiOk = true;
                        bearishSignal = true;
                    }
            }

            // TDI Check
            bool tdiOk = false;
            bool spDistanceCheck = false;
            if ((_price.Result.Last(1) > _signal.Result.Last(1)) && (_price.Result.Last(2) < _signal.Result.Last(2)))
            {
                tdiOk = true;
                for (int i = 2; i <= barsDistaceCheck + 1; i++)
                {
                    if (_signal.Result.Last(i) - _price.Result.Last(i) >= spDistance)
                    {
                        spDistanceCheck = true;
                    }
                    else
                    {
                        spDistanceCheck = false;
                        break;
                    }
                }
            }
            else if ((_price.Result.Last(1) < _signal.Result.Last(1)) && (_price.Result.Last(2) > _signal.Result.Last(2)))
            {
                tdiOk = true;
                for (int i = 2; i <= barsDistaceCheck + 1; i++)
                {
                    if (_price.Result.Last(i) - _signal.Result.Last(i) >= spDistance)
                    {
                        spDistanceCheck = true;
                    }
                    else
                    {
                        spDistanceCheck = false;
                        break;
                    }
                }
            }

            // Trend Check
            bool trendOk = false;
            if (trendFilter)
            {
                if (bullishSignal && _price.Result.LastValue > _bollingerBands.Main.LastValue && _signal.Result.LastValue > _bollingerBands.Main.LastValue)
                    trendOk = true;
                else if (bearishSignal && _price.Result.LastValue < _bollingerBands.Main.LastValue && _signal.Result.LastValue < _bollingerBands.Main.LastValue)
                    trendOk = true;
            }
            else
                trendOk = true;

            // Over Bought and Over Sold Filter
            bool overBSOk = false;
            if (overBSFilter)
            {
                if (bullishSignal && _price.Result.Last(1) < overBought && _signal.Result.Last(1) < overBought)
                    overBSOk = true;
                else if (bearishSignal && _price.Result.Last(1) > overSold && _signal.Result.Last(1) > overSold)
                    overBSOk = true;
            }
            else
                overBSOk = true;

            // Mommentum Filter
            bool mommentumFilterOk = false;
            if (mommentumFilter)
            {
                if (bullishSignal && _price.Result.Last(1) > buyMommentum && _signal.Result.Last(1) > buyMommentum)
                    mommentumFilterOk = true;
                else if (bearishSignal && _price.Result.Last(1) < sellMommentum && _signal.Result.Last(1) < sellMommentum)
                    mommentumFilterOk = true;
            }
            else
                mommentumFilterOk = true;

            // Stochastic Filter
            bool stochasticOk = false;
            if (tdiOk && stochasticFilter)
            {
                if (bullishSignal && stochastic.PercentK.Last(0) > stochastic.PercentD.Last(0))
                    stochasticOk = true;
                else if (bearishSignal && stochastic.PercentK.Last(0) < stochastic.PercentD.Last(0))
                    stochasticOk = true;
            }
            else
                stochasticOk = true;

            // Time Filter
            bool isTimeCorrect = false;
            if (timeFilter || avoidDecember || avoidFriday || avoidHolidays)
                isTimeCorrect = timeFilterCheck();
            else
                isTimeCorrect = true;

            // Placing The stop order
            if (heikenAshiOk && tdiOk && isTimeCorrect && stochasticOk && overBSOk && trendOk && mommentumFilterOk && spDistanceCheck)
            {
                // Order Attributes
                double stopLoss;
                if (atrSl)
                {
                    stopLoss = Math.Round((atr.Result.LastValue * Math.Pow(10, Symbol.Digits - 1)) * atrMultiplier, 1);
                }
                else
                    stopLoss = (heikenAshi.High.Last(1) - heikenAshi.Low.Last(1)) * Math.Pow(10, Symbol.Digits - 1);

                double? takeProfit = null;
                if (rrBasedExit)
                    takeProfit = stopLoss * rrAmount;

                if (scaleIn)
                {
                    SetValue("TradeLabel", "");
                    SetValue("TradeNumber", "0");
                    SetValue("PipsCount", "0");
                }

                long posVolume = PositionVolume(stopLoss);

                string label = string.Format("{0} {1}", labelPerfix, index);
                if (bullishSignal)
                {
                    PlaceStopOrder(TradeType.Buy, Symbol, posVolume, heikenAshi.High.Last(1) + (Symbol.PipSize * orderDistance), label, stopLoss, takeProfit);
                }
                else if (bearishSignal)
                {
                    PlaceStopOrder(TradeType.Sell, Symbol, posVolume, heikenAshi.Low.Last(1) - (Symbol.PipSize * orderDistance), label, stopLoss, takeProfit);
                }
            }
        }

        // Manage the trade
        private void tradeManager(Position pos)
        {
            if (pos.TradeType == TradeType.Buy)
            {
                if (tdiBasedExit && _price.Result.Last(1) < _signal.Result.Last(1))
                {
                    CloseAllPositions();
                }
                if (candleBasedExit)
                {
                    if (sameExit)
                    {
                        if (heikenAshi.Open.Last(1) > heikenAshi.Close.Last(1))
                        {
                            CloseAllPositions();
                        }
                    }
                    else
                    {
                        if (pos.NetProfit > 0 && heikenAshi.Open.Last(1) > heikenAshi.Close.Last(1))
                        {
                            CloseAllPositions();
                        }
                    }
                }
            }
            else if (pos.TradeType == TradeType.Sell)
            {
                if (tdiBasedExit && _price.Result.Last(1) > _signal.Result.Last(1))
                {
                    CloseAllPositions();
                }

                if (candleBasedExit)
                {
                    if (sameExit)
                    {
                        if (heikenAshi.Open.Last(1) < heikenAshi.Close.Last(1))
                        {
                            CloseAllPositions();
                        }
                    }
                    else
                    {
                        if (pos.NetProfit > 0 && heikenAshi.Open.Last(1) < heikenAshi.Close.Last(1))
                        {
                            CloseAllPositions();
                        }
                    }
                }
            }
        }

        // Stop Trailing
        private void stopTrailing(Position pos)
        {
            double sl_pip = 0.0;
            if (pos.TradeType == TradeType.Buy)
            {
                if (pipBased)
                {
                    if (pos.StopLoss.HasValue && pos.StopLoss.Value > pos.EntryPrice)
                    {
                        sl_pip = ((pos.StopLoss.Value - pos.EntryPrice) * Math.Pow(10, Symbol.Digits - 1)) + profitSl;
                        if (pos.Pips >= sl_pip)
                        {
                            ModifyPosition(pos, pos.StopLoss.Value + (moveSl * Symbol.PipSize), pos.TakeProfit);
                        }
                    }
                    else
                    {
                        sl_pip = profitSl;
                        if (pos.Pips >= sl_pip)
                        {
                            ModifyPosition(pos, pos.EntryPrice + (moveSl * Symbol.PipSize), pos.TakeProfit);
                        }
                    }
                }

                if (rrBased)
                {
                    sl_pip = (pos.EntryPrice - pos.StopLoss.Value) * Math.Pow(10, Symbol.Digits - 1);

                    if (pos.Pips >= (sl_pip * beRSl) && pos.StopLoss.Value < pos.EntryPrice)
                    {
                        ModifyPosition(pos, pos.EntryPrice + Symbol.PipSize, pos.TakeProfit);
                    }
                }
            }
            else if (pos.TradeType == TradeType.Sell)
            {
                if (pipBased)
                {
                    if (pos.StopLoss.HasValue && pos.StopLoss.Value < pos.EntryPrice)
                    {
                        sl_pip = ((pos.EntryPrice - pos.StopLoss.Value) * Math.Pow(10, Symbol.Digits - 1)) + profitSl;
                        if (pos.Pips > sl_pip)
                        {
                            ModifyPosition(pos, pos.StopLoss.Value - (moveSl * Symbol.PipSize), pos.TakeProfit);
                        }
                    }
                    else
                    {
                        sl_pip = profitSl;
                        if (pos.Pips > sl_pip)
                        {
                            ModifyPosition(pos, pos.EntryPrice - (moveSl * Symbol.PipSize), pos.TakeProfit);
                        }
                    }
                }

                if (rrBased)
                {
                    sl_pip = (pos.StopLoss.Value - pos.EntryPrice) * Math.Pow(10, Symbol.Digits - 1);

                    if (pos.Pips >= (sl_pip * beRSl) && pos.StopLoss.Value > pos.EntryPrice)
                    {
                        ModifyPosition(pos, pos.EntryPrice - Symbol.PipSize, pos.TakeProfit);
                    }
                }
            }
        }

        // Position volume calculator
        private long PositionVolume(double stopLossInPips)
        {
            double riskPercent = riskPercentage;
            if (scaleIn)
            {
                int TradeNumber = int.Parse(GetFromRegistry("TradeNumber", "0"));
                if (scalePositionControl && TradeNumber == 1)
                    riskPercent = riskPercentage / 2;
                else if (scalePositionControl && TradeNumber > 1)
                    riskPercent = riskPercentage / (TradeNumber + 1);
            }

            double costPerPip = (double)((int)(Symbol.PipValue * 10000000)) / 100;
            double positionSizeForRisk = Math.Round((Account.Balance * riskPercent / 100) / (stopLossInPips * costPerPip), 2);

            if (positionSizeForRisk < 0.01)
                positionSizeForRisk = 0.01;
            return Symbol.QuantityToVolume(positionSizeForRisk);
        }

        // Checking the opening time of candle
        private bool timeFilterCheck()
        {
            bool timeOk = false;
            if (timeFilter && MarketSeries.OpenTime.Last(1).Hour >= startHour && MarketSeries.OpenTime.Last(1).Hour <= endHour)
                timeOk = true;
            else if (!timeFilter)
                timeOk = true;
            bool decemberOk = false;
            if (avoidDecember && MarketSeries.OpenTime.Last(1).Month != 12)
                decemberOk = true;
            else if (!avoidDecember)
                decemberOk = true;
            bool mondayOk = false;
            if (avoidMonday && MarketSeries.OpenTime.Last(1).DayOfWeek != DayOfWeek.Monday)
                mondayOk = true;
            else if (!avoidMonday)
                mondayOk = true;
            bool fridayOk = false;
            if (avoidFriday && MarketSeries.OpenTime.Last(1).DayOfWeek != DayOfWeek.Friday)
                fridayOk = true;
            else if (!avoidFriday)
                fridayOk = true;
            bool holidaysOk = false;
            if (avoidHolidays)
            {
                for (int i = 0; i < holidays.GetLength(1); i++)
                {
                    if (MarketSeries.OpenTime.Last(1).Day == holidays[MarketSeries.OpenTime.Last(1).Month - 1, i])
                    {
                        holidaysOk = false;
                        break;
                    }
                    else
                        holidaysOk = true;
                }
            }
            else
                holidaysOk = true;

            if (timeOk && decemberOk && mondayOk && fridayOk && holidaysOk)
                return true;
            else
                return false;
        }

        private void CloseAllPositions()
        {
            foreach (var position in Positions)
            {
                if (position.SymbolCode == Symbol.Code && (position.Label.StartsWith(labelPerfix) || position.Label.StartsWith(scalePerfix)))
                {
                    ClosePosition(position);
                }
            }
        }

        private void scalingIn(Position position)
        {
            string TradeLabel;
            int TradeNumber = int.Parse(GetFromRegistry("TradeNumber", "0"));
            double PipsCount = double.Parse(GetFromRegistry("PipsCount", "0"));
            if (GetFromRegistry("TradeLabel", "") == "")
                TradeLabel = null;
            else
                TradeLabel = GetFromRegistry("TradeLabel", "");

            if (limitScalingIn && TradeNumber >= scaleNumber)
                return;
            double sl;
            if (atrSl)
            {
                sl = Math.Round((atr.Result.LastValue * Math.Pow(10, Symbol.Digits - 1)) * atrMultiplier, 1);
            }
            else
                sl = (heikenAshi.High.Last(1) - heikenAshi.Low.Last(1)) * Math.Pow(10, Symbol.Digits - 1);
            long volume;

            double? tp;
            if (rrBasedExit)
                tp = sl * rrAmount;
            else
                tp = null;

            // If it's then scale in    
            if (position.Pips >= PipsCount && TradeLabel == null)
            {
                TradeNumber = 1;
                SetValue("TradeNumber", TradeNumber.ToString());
                volume = PositionVolume(sl);
                TradeLabel = string.Format("{0} {1} {2}", scalePerfix, position.Label, TradeNumber);
                SetValue("TradeLabel", TradeLabel);
                ExecuteMarketOrder(position.TradeType, Symbol, volume, TradeLabel, sl, tp);
                PipsCount += scalePips;
                SetValue("PipsCount", PipsCount.ToString());
            }
            else if (TradeLabel != null)
            {
                var pos = Positions.Find(TradeLabel);
                if (pos != null && pos.Pips >= PipsCount)
                {
                    TradeNumber += 1;
                    SetValue("TradeNumber", TradeNumber.ToString());
                    volume = PositionVolume(sl);
                    TradeLabel = string.Format("{0} {1} {2}", scalePerfix, position.Label, TradeNumber);
                    SetValue("TradeLabel", TradeLabel);
                    ExecuteMarketOrder(position.TradeType, Symbol, volume, TradeLabel, sl, tp);
                    PipsCount += scalePips;
                    SetValue("PipsCount", PipsCount.ToString());
                }
            }
        }

        // Setting, getting and deleting of Registry data
        private void CreateSubKey()
        {
            RegistryKey softwarekey = Registry.CurrentUser.OpenSubKey("Software", true);
            RegistryKey botKey = softwarekey.CreateSubKey(labelPerfix);
            softwarekey.Close();
            botKey.Close();
        }

        private void SetValue(string name, string v)
        {
            RegistryKey botKey = Registry.CurrentUser.OpenSubKey("Software\\" + labelPerfix + "\\", true);
            botKey.SetValue(name, (object)v, RegistryValueKind.String);
            botKey.Close();
        }

        private string GetFromRegistry(string valueName, string defaultValue)
        {
            RegistryKey botKey = Registry.CurrentUser.OpenSubKey("Software\\" + labelPerfix + "\\", false);
            string valueData = (string)botKey.GetValue(valueName, (object)defaultValue);
            botKey.Close();
            return valueData;
        }

        private void DeleteRegistryValue(string name)
        {
            if (GetFromRegistry(name, "0") != "0")
            {
                RegistryKey botKey = Registry.CurrentUser.OpenSubKey("Software\\" + labelPerfix + "\\", true);
                botKey.DeleteValue(name);
                botKey.Close();
            }
        }

        private void DeleteRegistryKey()
        {
            bool noOpenPosition = true;

            if (!IsBacktesting)
            {
                foreach (var position in Positions)
                {
                    if (position.SymbolCode == Symbol.Code && (position.Label.StartsWith(labelPerfix) || position.Label.StartsWith(scalePerfix)))
                    {
                        noOpenPosition = false;
                        break;
                    }
                }
            }

            if (scaleIn && noOpenPosition)
            {
                RegistryKey softwarekey = Registry.CurrentUser.OpenSubKey("Software", true);
                softwarekey.DeleteSubKey(labelPerfix);
                softwarekey.Close();
            }
        }

        private void OnPositionClose(PositionClosedEventArgs args)
        {
            var position = args.Position;

            DeleteRegistryValue(position.Label);

            if (scaleIn && motherClose && position.Pips < 0 && position.Label.StartsWith(labelPerfix))
            {
                foreach (var pos in Positions)
                {
                    if (pos.Label.Contains(position.Label))
                        ClosePosition(pos);
                }
            }
        }

        protected override void OnStop()
        {
            DeleteRegistryKey();
        }
    }
}
