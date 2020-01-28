using cAlgo.API;
using cAlgo.API.Indicators;

namespace cAlgo {
	// ReSharper disable once ClassNeverInstantiated.Global
	[Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
	public class PerfectOrder : Indicator {

		// ReSharper disable MemberCanBePrivate.Global
		// ReSharper disable UnusedAutoPropertyAccessor.Global
		// ReSharper disable UnusedAutoPropertyAccessor.Local
		[Parameter("Source")]
		public DataSeries Source { get; set; }

		[Parameter("MA Type", DefaultValue = MovingAverageType.Simple)]
		public MovingAverageType MovingAverageType { get; set; }

		[Parameter("Short Period", DefaultValue = 20, Step = 1)]
		public int Period1 { get; set; }

		[Parameter("Middle Period", DefaultValue = 50, Step = 1)]
		public int Period2 { get; set; }

		[Parameter("Long Period", DefaultValue = 200, Step = 1)]
		public int Period3 { get; set; }

		[Output("Short Term MA", LineColor = "#0000FF")]
		public IndicatorDataSeries MovingAverage1 { get; set; }

		[Output("Middle Term MA", LineColor = "#00FF00")]
		public IndicatorDataSeries MovingAverage2 { get; set; }

		[Output("Long Term MA", LineColor = "#FF0000")]
		public IndicatorDataSeries MovingAverage3 { get; set; } 
		// ReSharper restore MemberCanBePrivate.Global
		// ReSharper restore UnusedAutoPropertyAccessor.Global
		// ReSharper restore UnusedAutoPropertyAccessor.Local
		
		private MovingAverage _movingAverage1, _movingAverage2, _movingAverage3;

		protected override void Initialize() {
			_movingAverage1 = Indicators.MovingAverage(Source, Period1, MovingAverageType);
			_movingAverage2 = Indicators.MovingAverage(Source, Period2, MovingAverageType);
			_movingAverage3 = Indicators.MovingAverage(Source, Period3, MovingAverageType);
		}

		public override void Calculate(int index) {
			MovingAverage1[index] = _movingAverage1.Result[index];
			MovingAverage2[index] = _movingAverage2.Result[index];
			MovingAverage3[index] = _movingAverage3.Result[index];
		}
	}
}
