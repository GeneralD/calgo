/*
                             _    ____   _    ____ _   _ _____
                            / \  |  _ \ / \  / ___| | | | ____|
                           / _ \ | |_) / _ \| |   | |_| |  _|
                          / ___ \|  __/ ___ \ |___|  _  | |___
                         /_/   \_\_| /_/   \_\____|_| |_|_____|

                                 Shoot a hail of bullets

                              ---- Copyright 2016 ZYXW ----
                                Author: Yumenosuke Koukata

                                             ..
                                             xd
                                             O0
             ..''.                           k00d;. ..
              .';;'                          0NNko0oOk,
                .'::;.                       0NO.
                   ':lc'                     0W.
                     .:od:.                  OX
                       .:dko,                OX                                             
                         .;dkkc.             OK                                           ..
                            'oOOd,      .';cllll:;..                                ..,clllc
                              .oOOklcoookxdocc::clokooollllc.                .';codddo:,..
                                 ;kOOkckNNNXXXXXXXXXd                ..,:ldkkkxdc,..
                                   :xOOxk0XNXXXXXXOc         ..,:cdxOOOkdl:'.
                                     .;xdo,lNNNNd       .,:dOO00Oxoc,..
                                        ,0OKNWWXOccddkOdxc:::;,.
                                  .......;0NNWWNXX0xxo;,..
                         ..,c:cc,lk0OO0XXNNNNNNNNNXk000000x'   ..
              ..',;:clllllc:;,,;KNNK0OkOOk0KWNNWNK0xdkOkkkkk.
 ...';:ccloool:;,'...           xKXNNNXNNNXNWWWWWNKOkOOOOOkO.
 ;,'....                        x00KNWWWKOXNWWWWWWNXXK0OOOOOx:.
                                KNNXNWWWNNWNNNWWWNXNWWWX000OOOOxc.
                                dNXNNWWWXXWWWWWWWWNNWWWNNXX0:ldkOOxc'
                                 :d0WWWWNO0OdclkOKONWWWWNko'..',:ldkkxl,.
                                   ,WWMWKoK0o;ckO0o0WMMWO.........,;codxdo:'..
                    .oldxkkkO00KXNWMMMWWkx0K0KK00XxxWWMMMMWWXK00OOOOkkkdloddolc:,..
                    .OXOxxxxOK0kkOO0WWWWxk0OOOOOOXkdNXKKKxxxdkK0ddoodX0:':cllooolc::,..
                     KNd'...xXc.....NWWXdk0OOOOOOK0d0000x    .Kk    :XX.  .'::clllllcc::,.
                    ;NNNc .oXNKd,..cXNNKdO0OOOOOO00dKKK00'  cONXl. .NNNk     .';:ccllllcc;.
                    xOOX. .WNNWW:  xkOOOxO0OOOOOO0KkOKXKK; .WWXNW:  O0OK.       .;:cc:,..
                   .KNXk  ,KNXKX. .xkON0kKK0K0K00KKOOK0OO:  KKNWKc  :XNX;         .
                    .;,   .XNxXX. ;xkkOkOXK0000K0KK0O0OOOc  0XkKX;   ';'
                           Xk.0d .KKKKKOKKX0000000000NKkOl  :X:c0,
                     !     .  ;.  O0kkk0KOOOOOOOOOO0XWNK0d   .  ;.    !
                      !           ;XOkOKKOO0KKK0K0OKNWNNNd     !     !
                    !         !   :WNK00NXXNXKX0XNXNNNXNNd           ! !
                     !           :WNNNNNNXXNNWNNKNNNNNNWd    !
                     !      ! !   .dokXNNNXNWWWNNXNNNXOld.     !     !
                      !      !           .KKXNWKONl             !      !
                   !        !  !          ...'k...            !      !
 */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Indicators;
using cAlgo.API.Internals;
using Radar = cAlgo.DailyFxNews4EA;

namespace cAlgo {
	[Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
	public class APACHE : Robot {
		#region Parameters

		[Parameter("======= Trading A =======", DefaultValue = "")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("No Needed, Unused.")]
		public string Space1 { get; set; }

		[Parameter("StopLoss A", DefaultValue = 120, MinValue = 1, Step = 1)]
		public double StopLossA { get; set; }

		[Parameter("TakeProfit A", DefaultValue = 20, MinValue = 1, Step = 1)]
		public double TakeProfitA { get; set; }

		[Parameter("RiskAlloc A (%)", DefaultValue = 10, MinValue = 1, MaxValue = 100, Step = 1)]
		public double RiskAllocA { get; set; }

		[Parameter("Frequency A (min)", DefaultValue = 240, MinValue = 1)]
		public int FrequencyA { get; set; }

		[Parameter("Max Positions A", DefaultValue = 8, MinValue = 1)]
		public int MaxPositionsA { get; set; }

		[Parameter("======= Trading B =======", DefaultValue = "")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("No Needed, Unused.")]
		public string Space2 { get; set; }

		[Parameter("StopLoss B", DefaultValue = 200, MinValue = 1, Step = 1)]
		public double StopLossB { get; set; }

		[Parameter("TakeProfit B", DefaultValue = 40, MinValue = 1, Step = 1)]
		public double TakeProfitB { get; set; }

		[Parameter("RiskAlloc B (%)", DefaultValue = 20, MinValue = 1, MaxValue = 100, Step = 1)]
		public double RiskAllocB { get; set; }

		[Parameter("Frequency B (min)", DefaultValue = 120, MinValue = 1)]
		public int FrequencyB { get; set; }

		[Parameter("Max Positions B", DefaultValue = 5, MinValue = 1)]
		public int MaxPositionsB { get; set; }

		[Parameter("======= Trading C =======", DefaultValue = "")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("No Needed, Unused.")]
		public string Space3 { get; set; }

		[Parameter("StopLoss C", DefaultValue = 320, MinValue = 1, Step = 1)]
		public double StopLossC { get; set; }

		[Parameter("TakeProfit C", DefaultValue = 80, MinValue = 1, Step = 1)]
		public double TakeProfitC { get; set; }

		[Parameter("RiskAlloc C (%)", DefaultValue = 25, MinValue = 1, MaxValue = 100, Step = 1)]
		public double RiskAllocC { get; set; }

		[Parameter("Frequency C (min)", DefaultValue = 90, MinValue = 1)]
		public int FrequencyC { get; set; }

		[Parameter("Max Positions C", DefaultValue = 3, MinValue = 1)]
		public int MaxPositionsC { get; set; }

		[Parameter("======= Trading D =======", DefaultValue = "")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("No Needed, Unused.")]
		public string Space4 { get; set; }

		[Parameter("StopLoss D", DefaultValue = 600, MinValue = 1, Step = 1)]
		public double StopLossD { get; set; }

		[Parameter("TakeProfit D", DefaultValue = 200, MinValue = 1, Step = 1)]
		public double TakeProfitD { get; set; }

		[Parameter("RiskAlloc D (%)", DefaultValue = 30, MinValue = 1, MaxValue = 100, Step = 1)]
		public double RiskAllocD { get; set; }

		[Parameter("Frequency D (min)", DefaultValue = 60, MinValue = 1)]
		public int FrequencyD { get; set; }

		[Parameter("Max Positions D", DefaultValue = 2, MinValue = 1)]
		public int MaxPositionsD { get; set; }

		[Parameter("======= Others =======", DefaultValue = "")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("No Needed, Unused.")]
		public string Space5 { get; set; }

		[Parameter("ShiftBack", DefaultValue = 10, MinValue = 0, Step = 1)]
		public int ShiftBack { get; set; }

		[Parameter("MovingAverage Periods", DefaultValue = 100, MinValue = 1, Step = 1)]
		public int MAPeriods { get; set; }

		[Parameter("MovingAverage Type", DefaultValue = MovingAverageType.Exponential)]
		public MovingAverageType MAType { get; set; }

		[Parameter("Min Frequency (min)", DefaultValue = 5)]
		public int MinFrequency { get; set; }

		[Parameter("Max Positions", DefaultValue = 18, MinValue = 1, Step = 1)]
		public int MaxPositions { get; set; }

		#region Radar

		[Parameter("======= 🕸 Radar =======", DefaultValue = "")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("No Needed, Unused.")]
		public string Space6 { get; set; }

		[Parameter("🕸 Enabled", DefaultValue = true)]
		public bool SonarEnabled { get; set; }

		[Parameter("🕸 Target Symbol Only", DefaultValue = true)]
		public bool SonarSymbolFilter { get; set; }

		[Parameter("🕸 Pause Before Low (min)", DefaultValue = 10, MinValue = 0)]
		public double SonarPauseBeforeLowImportanceNews { get; set; }

		[Parameter("🕸 Resume After Low (min)", DefaultValue = 5, MinValue = 0)]
		public double SonarResumeAfterLowImportanceNews { get; set; }

		[Parameter("🕸 Pause Before Medium (min)", DefaultValue = 20, MinValue = 0)]
		public double SonarPauseBeforeMediumImportanceNews { get; set; }

		[Parameter("🕸 Resume After Medium (min)", DefaultValue = 10, MinValue = 0)]
		public double SonarResumeAfterMediumImportanceNews { get; set; }

		[Parameter("🕸 Pause Before High (min)", DefaultValue = 30, MinValue = 0)]
		public double SonarPauseBeforeHighImportanceNews { get; set; }

		[Parameter("🕸 Resume After High (min)", DefaultValue = 15, MinValue = 0)]
		public double SonarResumeAfterHighImportanceNews { get; set; }

		#endregion

		#endregion

		private MarketSeries dailySeries;
		private MarketSeries hourSeries;
		private MovingAverage movingAverage;
		private double pivot, r1, r2, r3, s1, s2, s3;
		private Radar radar;

		protected override void OnStart() {
			dailySeries = MarketData.GetSeries(TimeFrame.Daily);
			hourSeries = MarketData.GetSeries(TimeFrame.Hour);
			movingAverage = Indicators.MovingAverage(MarketSeries.Close, MAPeriods, MAType);

			if (SonarEnabled)
				radar = Indicators.GetIndicator<Radar>(SonarSymbolFilter,
					SonarPauseBeforeLowImportanceNews, SonarResumeAfterLowImportanceNews,
					SonarPauseBeforeMediumImportanceNews, SonarResumeAfterMediumImportanceNews,
					SonarPauseBeforeHighImportanceNews, SonarResumeAfterHighImportanceNews,
					false);

			OnBar(); // initialize pivot
		}

		protected override void OnBar() {
			var h = dailySeries.High.Last(ShiftBack);
			var l = dailySeries.Low.Last(ShiftBack);
			var c = dailySeries.Close.Last(ShiftBack);
			pivot = (h + l + c)/3;

			r1 = pivot*2 - l;
			s1 = pivot*2 - h;
			r2 = pivot + h - l;
			s2 = pivot - h + l;
			r3 = h + 2*(pivot - l);
			s3 = l - 2*(h - pivot);

			/*
			ChartObjects.DrawHorizontalLine("Pivot", pivot, Colors.Yellow, 1D, LineStyle.DotsRare);
			ChartObjects.DrawHorizontalLine("R1", r1, Colors.Red, 1D, LineStyle.DotsRare);
			ChartObjects.DrawHorizontalLine("R2", r2, Colors.Red, 1D, LineStyle.DotsRare);
			ChartObjects.DrawHorizontalLine("R3", r3, Colors.Red, 1D, LineStyle.DotsRare);
			ChartObjects.DrawHorizontalLine("S1", s1, Colors.Blue, 1D, LineStyle.DotsRare);
			ChartObjects.DrawHorizontalLine("S2", s2, Colors.Blue, 1D, LineStyle.DotsRare);
			ChartObjects.DrawHorizontalLine("S3", s3, Colors.Blue, 1D, LineStyle.DotsRare);
			*/
		}

		protected override void OnTick() {
			var o = hourSeries.Open.LastValue;
			var maTest = o >= movingAverage.Result.LastValue;

			if (maTest && o >= pivot) {
				Order(TradeType.Buy, RiskAllocA, StopLossA, TakeProfitA,
					"AskA", new[] {"BidA"},
					new[] {"AskA", "BidA"}, MaxPositionsA,
					new[] {"AskA", "BidA"}, FrequencyA);
			} else if (!maTest && o <= pivot) {
				Order(TradeType.Sell, RiskAllocA, StopLossA, TakeProfitA,
					"BidA", new[] {"AskA"},
					new[] {"AskA", "BidA"}, MaxPositionsA,
					new[] {"AskA", "BidA"}, FrequencyA);
			}

			if (o >= r1) {
				Order(TradeType.Buy, RiskAllocB, StopLossB, TakeProfitB,
					"AskB", new[] {"BidB"},
					new[] {"AskB", "BidB"}, MaxPositionsB,
					new[] {"AskB", "BidB"}, FrequencyB);
			} else if (o <= s1) {
				Order(TradeType.Sell, RiskAllocB, StopLossB, TakeProfitB,
					"BidB", new[] {"AskB"},
					new[] {"AskB", "BidB"}, MaxPositionsB,
					new[] {"AskB", "BidB"}, FrequencyB);
			}

			if (o >= r2) {
				Order(TradeType.Buy, RiskAllocC, StopLossC, TakeProfitC,
					"AskC", new[] {"BidC"},
					new[] {"AskC", "BidC"}, MaxPositionsC,
					new[] {"AskC", "BidC"}, FrequencyC);
			} else if (o <= s2) {
				Order(TradeType.Sell, RiskAllocC, StopLossC, TakeProfitC,
					"BidC", new[] {"AskC"},
					new[] {"AskC", "BidC"}, MaxPositionsC,
					new[] {"AskC", "BidC"}, FrequencyC);
			}

			if (o >= r3) {
				Order(TradeType.Buy, RiskAllocD, StopLossD, TakeProfitD,
					"AskD", new[] {"BidD"},
					new[] {"AskD", "BidD"}, MaxPositionsC,
					new[] {"AskD", "BidD"}, FrequencyC);
			} else if (o <= s3) {
				Order(TradeType.Sell, RiskAllocD, StopLossD, TakeProfitD,
					"BidD", new[] {"AskD"},
					new[] {"AskD", "BidD"}, MaxPositionsC,
					new[] {"AskD", "BidD"}, FrequencyC);
			}
		}

		private void Order(TradeType tradeType, double risk, double sl, double tp, string label,
			string[] closeLabels = null, string[] countLabels = null, int maxPosCount = 100,
			string[] freqLabels = null, int freqMin = 0) {
			var labels = new[] {"AskA", "BidA", "AskB", "BidB", "AskC", "BidC", "AskD", "BidD"};
			var suffix = string.Format("({0}/{1})", Symbol.Code, TimeFrame);
			var actuallyLabel = label + suffix;

			var _positions = Positions.Where(p => labels.Select(l => l + suffix).Contains(p.Label));
			var positions = _positions as Position[] ?? _positions.ToArray();

			// check opening position frequency
			if (positions.Any() &&
				positions.Max(p => DateTime.Parse(p.Comment, CultureInfo.CurrentCulture)).AddMinutes(MinFrequency) > Time)
				return;
			if (freqLabels != null && freqLabels.Any()) {
				var pos = positions.Where(p => freqLabels.Any(p.Label.StartsWith));
				if (pos.Any() && pos.Max(p => DateTime.Parse(p.Comment, CultureInfo.CurrentCulture)).AddMinutes(freqMin) > Time)
					return;
			}

			// check position count
			if (positions.Count() >= MaxPositions) return;
			if (countLabels != null && countLabels.Any()) {
				if (positions.Count(p => countLabels.Any(p.Label.StartsWith)) >= maxPosCount) return;
			}

			// check radar
			if (!CheckRadar(MarketSeries.Close.Count - 1)) return;

			var marginVolume = Account.FreeMargin*(risk/100d);
			var maxLost = sl*Symbol.PipValue*Symbol.LotSize;
			var quantity = marginVolume/maxLost;
			var volume = Symbol.QuantityToVolume(quantity); // lot -> volume
			volume = Symbol.NormalizeVolume(volume);

			ExecuteMarketOrder(tradeType, Symbol, volume, actuallyLabel, sl, tp, 2, Time.ToString(CultureInfo.CurrentCulture));
			Print("Opens position. (Label: {0})", actuallyLabel);

			if (closeLabels != null && closeLabels.Any()) {
				var pos = positions.Where(p => closeLabels.Any(p.Label.StartsWith));
				var totalProfit = pos.Sum(p => p.NetProfit);
				var count = pos.Select(p => ClosePosition(p)).Count(r => r.IsSuccessful);
				if (count > 0)
					Print("Closing {0} '{1}' positions successful. (Sum of NetProfit: {2})",
						count, closeLabels.Aggregate((s1, s2) => s1 + "/" + s2), totalProfit);
			}
		}

		private bool CheckRadar(int index) {
			if (radar == null) {
				Print("SONAR is disabled. so not checked.");
				return true;
			}
			var result = (int) radar.ShouldStopTrade[index] == 0;
			Print(result
				? "No news recently. SONAR allows the trade!"
				: "There is/are/was/were news recently. SONAR denies the trade.");
			return result;
		}
	}
}