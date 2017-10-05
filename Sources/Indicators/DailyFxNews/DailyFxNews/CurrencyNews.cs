using System;
using System.Collections.Generic;

namespace cAlgo {
	public class CurrencyNews<T> where T : INewsItem {
		public DateTime Time { get; set; }
		public string Currency { get; set; }
		public List<T> NewsList { get; set; }
	}
}