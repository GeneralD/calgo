namespace WindowsFormsApplication {
    partial class RootForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            this.trackBar1 = new System.Windows.Forms.TrackBar();
            this.sellButton = new System.Windows.Forms.Button();
            this.buyButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.riskBasedOrder = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tpBox = new System.Windows.Forms.NumericUpDown();
            this.mrBox = new System.Windows.Forms.NumericUpDown();
            this.slBox = new System.Windows.Forms.NumericUpDown();
            this.buyerBar = new System.Windows.Forms.ProgressBar();
            this.label6 = new System.Windows.Forms.Label();
            this.sellerBar = new System.Windows.Forms.ProgressBar();
            this.buyerLabel = new System.Windows.Forms.Label();
            this.sellerLabel = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.volatilityBar = new System.Windows.Forms.ProgressBar();
            this.spreadBar = new System.Windows.Forms.ProgressBar();
            this.volatilityLabel = new System.Windows.Forms.Label();
            this.spreadLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).BeginInit();
            this.riskBasedOrder.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tpBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mrBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.slBox)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // trackBar1
            // 
            this.trackBar1.AccessibleName = "";
            this.trackBar1.LargeChange = 10;
            this.trackBar1.Location = new System.Drawing.Point(14, 114);
            this.trackBar1.Maximum = 1000;
            this.trackBar1.Name = "trackBar1";
            this.trackBar1.Size = new System.Drawing.Size(532, 45);
            this.trackBar1.TabIndex = 1;
            this.trackBar1.TickFrequency = 100;
            this.trackBar1.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar1.Value = 100;
            this.trackBar1.Scroll += new System.EventHandler(this.trackBar1_Scroll);
            // 
            // sellButton
            // 
            this.sellButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(96)))), ((int)(((byte)(0)))));
            this.sellButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sellButton.Font = new System.Drawing.Font("Impact", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sellButton.ForeColor = System.Drawing.Color.White;
            this.sellButton.Location = new System.Drawing.Point(341, 25);
            this.sellButton.Name = "sellButton";
            this.sellButton.Size = new System.Drawing.Size(205, 83);
            this.sellButton.TabIndex = 2;
            this.sellButton.Text = "SELL";
            this.sellButton.UseVisualStyleBackColor = false;
            this.sellButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // buyButton
            // 
            this.buyButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(160)))), ((int)(((byte)(0)))));
            this.buyButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buyButton.Font = new System.Drawing.Font("Impact", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buyButton.ForeColor = System.Drawing.Color.White;
            this.buyButton.Location = new System.Drawing.Point(14, 25);
            this.buyButton.Name = "buyButton";
            this.buyButton.Size = new System.Drawing.Size(205, 83);
            this.buyButton.TabIndex = 3;
            this.buyButton.Text = "BUY";
            this.buyButton.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label1.Location = new System.Drawing.Point(220, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 29);
            this.label1.TabIndex = 4;
            this.label1.Text = "Risk {0} %";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AccessibleName = "";
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label2.Location = new System.Drawing.Point(220, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 26);
            this.label2.TabIndex = 5;
            this.label2.Text = "{0:0.##} Lots";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label3.Location = new System.Drawing.Point(9, 166);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(179, 29);
            this.label3.TabIndex = 7;
            this.label3.Text = "TakeProfit in Pips";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label4.Location = new System.Drawing.Point(294, 166);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(167, 29);
            this.label4.TabIndex = 9;
            this.label4.Text = "StopLoss in Pips";
            // 
            // riskBasedOrder
            // 
            this.riskBasedOrder.Controls.Add(this.slBox);
            this.riskBasedOrder.Controls.Add(this.mrBox);
            this.riskBasedOrder.Controls.Add(this.tpBox);
            this.riskBasedOrder.Controls.Add(this.label5);
            this.riskBasedOrder.Controls.Add(this.sellButton);
            this.riskBasedOrder.Controls.Add(this.label4);
            this.riskBasedOrder.Controls.Add(this.buyButton);
            this.riskBasedOrder.Controls.Add(this.label3);
            this.riskBasedOrder.Controls.Add(this.label1);
            this.riskBasedOrder.Controls.Add(this.label2);
            this.riskBasedOrder.Controls.Add(this.trackBar1);
            this.riskBasedOrder.Font = new System.Drawing.Font("Impact", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.riskBasedOrder.ForeColor = System.Drawing.Color.RosyBrown;
            this.riskBasedOrder.Location = new System.Drawing.Point(12, 12);
            this.riskBasedOrder.Name = "riskBasedOrder";
            this.riskBasedOrder.Size = new System.Drawing.Size(560, 247);
            this.riskBasedOrder.TabIndex = 10;
            this.riskBasedOrder.TabStop = false;
            this.riskBasedOrder.Text = "Risk Based Order";
            this.riskBasedOrder.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label5.Location = new System.Drawing.Point(9, 202);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(165, 29);
            this.label5.TabIndex = 11;
            this.label5.Text = "Slippage in Pips";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel1);
            this.groupBox1.Font = new System.Drawing.Font("Impact", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.RosyBrown;
            this.groupBox1.Location = new System.Drawing.Point(12, 265);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(560, 234);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Dashboard";
            // 
            // tpBox
            // 
            this.tpBox.DecimalPlaces = 1;
            this.tpBox.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.tpBox.Location = new System.Drawing.Point(194, 169);
            this.tpBox.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.tpBox.Name = "tpBox";
            this.tpBox.Size = new System.Drawing.Size(79, 26);
            this.tpBox.TabIndex = 0;
            this.tpBox.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // mrBox
            // 
            this.mrBox.DecimalPlaces = 1;
            this.mrBox.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.mrBox.Location = new System.Drawing.Point(194, 205);
            this.mrBox.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.mrBox.Name = "mrBox";
            this.mrBox.Size = new System.Drawing.Size(79, 26);
            this.mrBox.TabIndex = 12;
            this.mrBox.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // slBox
            // 
            this.slBox.DecimalPlaces = 1;
            this.slBox.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.slBox.Location = new System.Drawing.Point(467, 169);
            this.slBox.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.slBox.Name = "slBox";
            this.slBox.Size = new System.Drawing.Size(79, 26);
            this.slBox.TabIndex = 13;
            this.slBox.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            // 
            // buyerBar
            // 
            this.buyerBar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(160)))), ((int)(((byte)(0)))));
            this.buyerBar.Location = new System.Drawing.Point(159, 3);
            this.buyerBar.Name = "buyerBar";
            this.buyerBar.Size = new System.Drawing.Size(258, 23);
            this.buyerBar.TabIndex = 0;
            this.buyerBar.Value = 50;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label6.Location = new System.Drawing.Point(3, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(143, 29);
            this.label6.TabIndex = 12;
            this.label6.Text = "Buyers Depth";
            // 
            // sellerBar
            // 
            this.sellerBar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(96)))), ((int)(((byte)(0)))));
            this.sellerBar.Location = new System.Drawing.Point(159, 54);
            this.sellerBar.Name = "sellerBar";
            this.sellerBar.Size = new System.Drawing.Size(258, 23);
            this.sellerBar.TabIndex = 13;
            this.sellerBar.Value = 50;
            this.sellerBar.Click += new System.EventHandler(this.progressBar2_Click);
            // 
            // buyerLabel
            // 
            this.buyerLabel.AutoSize = true;
            this.buyerLabel.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buyerLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.buyerLabel.Location = new System.Drawing.Point(423, 0);
            this.buyerLabel.Name = "buyerLabel";
            this.buyerLabel.Size = new System.Drawing.Size(26, 29);
            this.buyerLabel.TabIndex = 15;
            this.buyerLabel.Text = "0";
            this.buyerLabel.Click += new System.EventHandler(this.label8_Click);
            // 
            // sellerLabel
            // 
            this.sellerLabel.AutoSize = true;
            this.sellerLabel.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sellerLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.sellerLabel.Location = new System.Drawing.Point(423, 51);
            this.sellerLabel.Name = "sellerLabel";
            this.sellerLabel.Size = new System.Drawing.Size(26, 29);
            this.sellerLabel.TabIndex = 16;
            this.sellerLabel.Text = "0";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 37.14286F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62.85714F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tableLayoutPanel1.Controls.Add(this.label7, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.sellerLabel, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.buyerLabel, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.buyerBar, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label8, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label9, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.spreadBar, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.sellerBar, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.volatilityBar, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.volatilityLabel, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.spreadLabel, 2, 3);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(14, 25);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48.57143F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 51.42857F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(531, 203);
            this.tableLayoutPanel1.TabIndex = 17;
            this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label7.Location = new System.Drawing.Point(3, 51);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(142, 29);
            this.label7.TabIndex = 14;
            this.label7.Text = "Sellers Depth";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label8.Location = new System.Drawing.Point(3, 105);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(98, 29);
            this.label8.TabIndex = 17;
            this.label8.Text = "Volatility";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label9.Location = new System.Drawing.Point(3, 157);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(82, 29);
            this.label9.TabIndex = 18;
            this.label9.Text = "Spread";
            // 
            // volatilityBar
            // 
            this.volatilityBar.ForeColor = System.Drawing.Color.DodgerBlue;
            this.volatilityBar.Location = new System.Drawing.Point(159, 108);
            this.volatilityBar.Name = "volatilityBar";
            this.volatilityBar.Size = new System.Drawing.Size(258, 23);
            this.volatilityBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.volatilityBar.TabIndex = 19;
            this.volatilityBar.Value = 50;
            // 
            // spreadBar
            // 
            this.spreadBar.ForeColor = System.Drawing.Color.Yellow;
            this.spreadBar.Location = new System.Drawing.Point(159, 160);
            this.spreadBar.Name = "spreadBar";
            this.spreadBar.Size = new System.Drawing.Size(258, 23);
            this.spreadBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.spreadBar.TabIndex = 20;
            this.spreadBar.Value = 50;
            // 
            // volatilityLabel
            // 
            this.volatilityLabel.AutoSize = true;
            this.volatilityLabel.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.volatilityLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.volatilityLabel.Location = new System.Drawing.Point(423, 105);
            this.volatilityLabel.Name = "volatilityLabel";
            this.volatilityLabel.Size = new System.Drawing.Size(26, 29);
            this.volatilityLabel.TabIndex = 21;
            this.volatilityLabel.Text = "0";
            this.volatilityLabel.Click += new System.EventHandler(this.volatilityLabel_Click);
            // 
            // spreadLabel
            // 
            this.spreadLabel.AutoSize = true;
            this.spreadLabel.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.spreadLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.spreadLabel.Location = new System.Drawing.Point(423, 157);
            this.spreadLabel.Name = "spreadLabel";
            this.spreadLabel.Size = new System.Drawing.Size(26, 29);
            this.spreadLabel.TabIndex = 22;
            this.spreadLabel.Text = "0";
            // 
            // RootForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.ClientSize = new System.Drawing.Size(584, 511);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.riskBasedOrder);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RootForm";
            this.Text = " ";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).EndInit();
            this.riskBasedOrder.ResumeLayout(false);
            this.riskBasedOrder.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tpBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mrBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.slBox)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TrackBar trackBar1;
        private System.Windows.Forms.Button sellButton;
        private System.Windows.Forms.Button buyButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox riskBasedOrder;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.NumericUpDown tpBox;
        private System.Windows.Forms.NumericUpDown slBox;
        private System.Windows.Forms.NumericUpDown mrBox;
        private System.Windows.Forms.ProgressBar buyerBar;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ProgressBar sellerBar;
        private System.Windows.Forms.Label buyerLabel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label sellerLabel;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ProgressBar volatilityBar;
        private System.Windows.Forms.ProgressBar spreadBar;
        private System.Windows.Forms.Label volatilityLabel;
        private System.Windows.Forms.Label spreadLabel;
    }
}

