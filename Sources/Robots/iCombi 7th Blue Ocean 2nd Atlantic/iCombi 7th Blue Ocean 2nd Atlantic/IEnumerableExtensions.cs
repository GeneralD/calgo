using System;
using System.Collections.Generic;

namespace cAlgo {
    /// <summary>
    /// Extension methods for Enumerable.
    /// </summary>
    public static class EnumerableExtensions {
        public static void ForEach<TSource>(this IEnumerable<TSource> source, Action<TSource>action) {
            foreach (var s in source) action.Invoke(s);
        }
    }
}