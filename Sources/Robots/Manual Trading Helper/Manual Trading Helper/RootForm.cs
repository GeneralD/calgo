using System;
using System.Windows.Forms;
using cAlgo.API;

// ReSharper disable once CheckNamespace

namespace WindowsFormsApplication {
    public partial class RootForm : Form {
        public RootForm(Robot robot, double marketRangeInPips = 1) {
            InitializeComponent();

            Text = string.Format("{0} - [{1}] {2} ({3})",
                robot.Account.BrokerName,
                robot.Account.IsLive ? "Live" : "Demo",
                robot.Account.Number,
                robot.Symbol.Code);

            var riskLabelFormat = label1.Text;
            var lotsLabelFormat = label2.Text;
            var sl = 0d;
            var tp = 0d;
            var normalized = 0L;

            EventHandler update = (sender, args) => {
                var risk = trackBar1.Value / 10d;
                var marginVolume = robot.Account.FreeMargin * (risk / 100d);
                double.TryParse(slTextBox.Text, out sl);
                double.TryParse(tpTextBox.Text, out tp);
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
            tpTextBox.TextChanged += update;
            slTextBox.TextChanged += update;

            // hook event to sell and buy buttons
            var labelPrefix = string.Format("{0} ({1})", robot.GetType().Name, robot.Symbol.Code);
            sellButton.Click += (sender, args) => {
                var label = string.Format("{0} [{1}]", labelPrefix, robot.Time);
                robot.ExecuteMarketOrder(TradeType.Sell, robot.Symbol, normalized, label, sl, tp, marketRangeInPips);
            };
            buyButton.Click += (sender, args) => {
                var label = string.Format("{0} [{1}]", labelPrefix, robot.Time);
                robot.ExecuteMarketOrder(TradeType.Buy, robot.Symbol, normalized, label, sl, tp, marketRangeInPips);
            };

            robot.Positions.Opened += args => { update.Invoke(null, null); };
            robot.Positions.Closed += args => { update.Invoke(null, null); };
        }

        public sealed override string Text { get { return base.Text; } set { base.Text = value; } }

        private void Form1_Load(object sender, EventArgs e) { }

        private void trackBar1_Scroll(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void label2_Click(object sender, EventArgs e) { }

        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void label3_Click(object sender, EventArgs e) { }
    }
}