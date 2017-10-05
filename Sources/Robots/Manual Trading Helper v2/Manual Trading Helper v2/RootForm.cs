using System;
using System.Collections;
using System.Linq;
using System.Windows.Forms;
using cAlgo.API;
using cAlgo.API.Internals;

// ReSharper disable once CheckNamespace

namespace WindowsFormsApplication {
    public partial class RootForm : Form {
        public RootForm(Robot robot) {
            InitializeComponent();

            InitializeRiskBasedOrderPane(robot);
            InitializeDashboardPane(robot);
        }

        #region Private Methods

        /// <summary>
        /// Initialize RiskBasedOrderPane
        /// </summary>
        /// <param name="robot"></param>
        private void InitializeRiskBasedOrderPane(Robot robot) {
            Text = string.Format("{0} - [{1}] {2} ({3})",
                robot.Account.BrokerName,
                robot.Account.IsLive ? "Live" : "Demo",
                robot.Account.Number,
                robot.Symbol.Code);

            var riskLabelFormat = label1.Text;
            var lotsLabelFormat = label2.Text;
            var sl = 0d;
            var tp = 0d;
            var mr = 0d;
            var normalized = 0L;

            EventHandler update = (sender, args) => {
                var risk = trackBar1.Value / 10d;
                var marginVolume = robot.Account.FreeMargin * (risk / 100d);
                sl = (double) slBox.Value;
                tp = (double) tpBox.Value;
                var maxLost = sl * robot.Symbol.PipValue * robot.Symbol.LotSize;
                var quantity = marginVolume / maxLost;
                var volume = robot.Symbol.QuantityToVolume(quantity);
                normalized = robot.Symbol.NormalizeVolume(volume, RoundingMode.Down);
                var normalizedQuantity = robot.Symbol.VolumeToQuantity(normalized);

                label1.Text = string.Format(riskLabelFormat, risk);
                label2.Text = string.Format(lotsLabelFormat, normalizedQuantity);
            };

            update.Invoke(null, null);

            trackBar1.ValueChanged += update;
            tpBox.ValueChanged += update;
            slBox.ValueChanged += update;
            mrBox.ValueChanged += (sender, args) => mr = (double) mrBox.Value;

            // hook event to sell and buy buttons
            var labelPrefix = string.Format("{0} ({1})", robot.GetType().Name, robot.Symbol.Code);
            sellButton.Click += (sender, args) => {
                var label = string.Format("{0} [{1}]", labelPrefix, robot.Time);
                robot.ExecuteMarketOrder(TradeType.Sell, robot.Symbol, normalized, label, sl, tp, mr);
            };
            buyButton.Click += (sender, args) => {
                var label = string.Format("{0} [{1}]", labelPrefix, robot.Time);
                robot.ExecuteMarketOrder(TradeType.Buy, robot.Symbol, normalized, label, sl, tp, mr);
            };

            robot.Positions.Opened += args => { update.Invoke(null, null); };
            robot.Positions.Closed += args => { update.Invoke(null, null); };
        }

        /// <summary>
        /// Initialize DashboardPane
        /// </summary>
        /// <param name="robot"></param>
        private void InitializeDashboardPane(Robot robot) {
            var marketDepth = robot.MarketData.GetMarketDepth(robot.Symbol);
            marketDepth.Updated += () => {
                var bidVolume = marketDepth.BidEntries.Sum(entry => Math.Round(entry.Volume / 1000000.0, 2));
                var askVolume = marketDepth.AskEntries.Sum(entry => Math.Round(entry.Volume / 1000000.0, 2));
                buyerLabel.Text = string.Format("{0}M", bidVolume);
                sellerLabel.Text = string.Format("{0}M", askVolume);
                buyerBar.Value = (int) bidVolume;
                sellerBar.Value = (int) askVolume;

                timer1.Tick += (sender, args) => {
                    var symbol = robot.Symbol;
                    var marketSeries = robot.MarketSeries;
//                    var marketSeries = robot.MarketData.GetSeries(symbol, TimeFrame.Minute);

                    var high = marketSeries.High.LastValue;
                    var low = marketSeries.Low.LastValue;

                    const int period = 20;

                    var maxVolatility =
                        Enumerable.Range(0, period)
                            .Select(i => marketSeries.High.Last(i) - marketSeries.Low.Last(i))
                            .Max() / symbol.PipSize;

                    var volatility = (high - low) / symbol.PipSize;
                    volatilityBar.Value = (int) (100 * volatility / maxVolatility);
                    volatilityLabel.Text = string.Format("{0:0.00} pips", volatility);

                    var spread = Math.Round(symbol.Spread / symbol.PipSize, 2);
                    spreadBar.Value = (int) (spread * 10d);
                    spreadLabel.Text = string.Format("{0:N2} pips", spread);
                };
            };
        }

        #endregion

        public sealed override string Text { get { return base.Text; } set { base.Text = value; } }

        private void Form1_Load(object sender, EventArgs e) { }

        private void trackBar1_Scroll(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void label2_Click(object sender, EventArgs e) { }

        private void label3_Click(object sender, EventArgs e) { }

        private void groupBox1_Enter(object sender, EventArgs e) { }

        private void label5_Click(object sender, EventArgs e) { }

        private void progressBar2_Click(object sender, EventArgs e) { }

        private void label8_Click(object sender, EventArgs e) { }

        private void timer1_Tick(object sender, EventArgs e) { }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e) { }

        private void volatilityLabel_Click(object sender, EventArgs e) { }
    }
}