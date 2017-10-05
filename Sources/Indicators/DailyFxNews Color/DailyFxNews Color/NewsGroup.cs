using System;

namespace cAlgo {
	public class NewsGroup<T> where T : INewsItem {
		public DateTime Time { get; set; }

		/// <summary>
		/// News for base currency
		/// </summary>
		public CurrencyNews<T> BaseCurrencyNews { get; set; }

		/// <summary>
		/// News for quote currency
		/// </summary>
		public CurrencyNews<T> QuoteCurrencyNews { get; set; }
	}
}