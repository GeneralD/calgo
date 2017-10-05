using System;

using cAlgo.API.Internals;

namespace cAlgo {
    public static class MarketSeriesExtensions {
        public static int GetIndexByDate(this MarketSeries series, DateTime time) {
            var last = series.Close.Count - 1;
            var ret = last;
            for (var i = last; i > 0; i--)
                if (time <= series.OpenTime[i])
                    ret = i;

            return ret;
        }
    }
}