using System;

namespace cAlgo {
	public class NewsItem : INewsItem {
		public DateTime UtcDateTime { get; set; }
		public string TimeZone { get; set; }
		public string Currency { get; set; }
		public string Event { get; set; }
		public Importance? Importance { get; set; }
		public string Actual { get; set; }
		public string Forecast { get; set; }
		public string Previous { get; set; }
	}
}