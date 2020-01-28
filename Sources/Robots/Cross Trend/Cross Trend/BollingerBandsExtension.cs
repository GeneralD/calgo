using cAlgo.API.Indicators;

namespace cAlgo {
	internal static class BollingerBandsExtension {
		public static double LastWidth(this BollingerBands bollinger, int index = 0) {
			return (bollinger.Top.Last(index) - bollinger.Bottom.Last(index)) / bollinger.Main.Last(index);
		}
	}
}
