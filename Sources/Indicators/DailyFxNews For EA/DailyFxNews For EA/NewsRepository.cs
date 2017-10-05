using System.Collections.Generic;
using System.Linq;

namespace cAlgo {
    public static class NewsRepository {
        public static List<T> FilterNews<T>(List<T> newsItems, bool showLow, bool showMedium, bool showHigh, bool symbolFilter,
            SymbolWrapper symbol) where T : INewsItem {
            //importance filter
            var importanceFilter = new List<Importance>();
            if (showLow)
                importanceFilter.Add(Importance.Low);

            if (showMedium)
                importanceFilter.Add(Importance.Medium);

            if (showHigh)
                importanceFilter.Add(Importance.High);

            newsItems =
                newsItems.Where(x => x.Importance.HasValue && importanceFilter.Contains(x.Importance.Value))
                    .OrderBy(x => x.UtcDateTime)
                    .ToList();

            if (symbolFilter) {
                //show events only applicable to this currency
                var currencyFilter = new[] {
                    symbol.BaseCurrency,
                    symbol.QuoteCurrency
                };

                newsItems = newsItems.Where(x => currencyFilter.Contains(x.Currency)).ToList();
            }

            return newsItems;
        }

        public static List<NewsGroup<T>> GroupNews<T>(List<T> newsList, SymbolWrapper symbol) where T : INewsItem {
            var groups = newsList.GroupBy(x => x.UtcDateTime).Select(x => new NewsGroup<T> {
                Time = x.Key,
                BaseCurrencyNews = new CurrencyNews<T> {
                    NewsList = x.Where(y => y.Currency == symbol.BaseCurrency).ToList(),
                    Currency = symbol.BaseCurrency,
                    Time = x.Key
                },
                QuoteCurrencyNews = new CurrencyNews<T> {
                    NewsList = x.Where(y => y.Currency == symbol.QuoteCurrency).ToList(),
                    Currency = symbol.QuoteCurrency,
                    Time = x.Key
                }
            }).ToList();
            return groups;
        }
    }
}