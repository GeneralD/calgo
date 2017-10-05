using System.Collections.Generic;
using cAlgo.API;

namespace cAlgo {
	public static class DataSeriesExtensions {
		public static IEnumerable<double> Range(this DataSeries data, int from, int count) {
			var ret = new List<double>();
			for (var i = from; i < from + count; i++) ret.Add(data[i]);
			return ret;
		}

		public static IEnumerable<double> RangeTo(this DataSeries data, int from, int to) {
			if (from > to) {
				var temp = from;
				from = to;
				to = temp;
			}
			return Range(data, from, to - from + 1);
		}
	}
}