using cAlgo.API;
using cAlgo.API.Indicators;

namespace cAlgo {
	[Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
	public class PerfectOrder : Indicator {

		[Parameter("Source")]
		public DataSeries Source { get; set; }

		[Parameter("MA Type", DefaultValue = MovingAverageType.Simple)]
		public MovingAverageType MAType { get; set; }

		[Parameter("Short Period", DefaultValue = 20, Step = 1)]
		public int Period1 { get; set; }

		[Parameter("Middle Period", DefaultValue = 50, Step = 1)]
		public int Period2 { get; set; }

		[Parameter("Long Period", DefaultValue = 200, Step = 1)]
		public int Period3 { get; set; }

		[Output("Short Term MA", LineColor = "#0000FF")]
		public IndicatorDataSeries MA1 { get; set; }

		[Output("Middle Term MA", LineColor = "#00FF00")]
		public IndicatorDataSeries MA2 { get; set; }

		[Output("Long Term MA", LineColor = "#FF0000")]
		public IndicatorDataSeries MA3 { get; set; }

		private MovingAverage movingAverage1, movingAverage2, movingAverage3;

		protected override void Initialize() {
			movingAverage1 = Indicators.MovingAverage(Source, Period1, MAType);
			movingAverage2 = Indicators.MovingAverage(Source, Period2, MAType);
			movingAverage3 = Indicators.MovingAverage(Source, Period3, MAType);
		}

		public override void Calculate(int index) {
			MA1[index] = movingAverage1.Result[index];
			MA2[index] = movingAverage2.Result[index];
			MA3[index] = movingAverage3.Result[index];
		}
	}
}
