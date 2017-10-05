//Csv Reader (C) http://www.codeproject.com/Articles/9258/A-Fast-CSV-Reader

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using cAlgo.API;

namespace cAlgo
{
    [Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
    public class DailyFxNewsColor : Indicator, ILogger
    {
        [Parameter(DefaultValue = true)]
        public bool SymbolFilter { get; set; }

        [Parameter(DefaultValue = false)]
        public bool ShowLow { get; set; }

        [Parameter(DefaultValue = false)]
        public bool ShowMedium { get; set; }

        [Parameter(DefaultValue = true)]
        public bool ShowHigh { get; set; }

        [Parameter(DefaultValue = 10)]
        public int EventsToDisplay { get; set; }

        [Parameter(DefaultValue = true)]
        public bool ShowPastNews { get; set; }

        [Parameter(DefaultValue = 3)]
        public int PastNewsLookback { get; set; }

        private SymbolWrapper symbol;
        private List<NewsItem> newsItems;
        private Dictionary<DateTime, NewsGroup<NewsItem>> groups;

        protected override void Initialize()
        {
            try
            {
                Log("initializing");

                Log("TimeZone Setting: {0}", TimeZone);
                Log("TimeZone Name: {0}", TimeZone.DisplayName);
                Log("Offset: {0}", TimeZone.BaseUtcOffset);
                Log("DST: {0}", TimeZone.SupportsDaylightSavingTime);

                var downloader = new DailyFxDownloader(this);
                var allNewsItems = downloader.Download(PastNewsLookback);

                Log(string.Format("{0} events loaded", allNewsItems.Count));

                symbol = new SymbolWrapper(Symbol.Code);

                newsItems = NewsRepository.FilterNews(allNewsItems, ShowLow, ShowMedium, ShowHigh, SymbolFilter, symbol);

                List<NewsGroup<NewsItem>> groupList = NewsRepository.GroupNews(newsItems, symbol);
                groups = groupList.ToDictionary(x => x.Time);

                Log("{0} groups created", groups.Count);
            } catch (Exception e)
            {
                Log(e.Message);
                newsItems = new List<NewsItem>();
            }
        }

        public override void Calculate(int index)
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            DisplayUpcomingNews();
            if (ShowPastNews)
                DisplayPastNews(index);
        }

        private void DisplayUpcomingNews()
        {
            var upcomingNews = newsItems.Where(x => x.UtcDateTime >= DateTime.UtcNow).Take(EventsToDisplay).ToList();

            var utcOffset = TimeZone.BaseUtcOffset;

            //remove old objects
            for (var i = 0; i < EventsToDisplay; i++)
            {
                ChartObjects.RemoveObject("NewsItem" + i);
            }

            var objectId = 0;
            var verticalTab = "";
            foreach (NewsItem newsItem in upcomingNews)
            {
                Colors color;
                switch (newsItem.Importance)
                {
                    case Importance.High:
                        color = Colors.Red;
                        break;

                    case Importance.Low:
                        color = Colors.Yellow;
                        break;

                    case Importance.Medium:
                        color = Colors.Orange;
                        break;
                    default:
                        color = Colors.Black;
                        break;
                }

                var dateStr = (newsItem.UtcDateTime.Add(utcOffset)).ToString("ddd HH:mm");
                var news = string.Format("{0} - {1} - {2}", newsItem.Currency, dateStr, newsItem.Event);

                ChartObjects.DrawText("NewsItem" + objectId++, verticalTab + "  " + news, StaticPosition.TopLeft, color);
                verticalTab += Environment.NewLine;
            }
        }

        private void DisplayPastNews(int index)
        {
            var openTime = MarketSeries.OpenTime[index];

            //find all news released between candle open and close time
            if (groups == null)
                return;
            groups.Keys.Where(x => x >= openTime && x <= openTime.AddMinutes(TimeFrameInMinutes)).ToList().ForEach(dateTime =>
            {
                var newsGroup = groups[dateTime];

                var timeId = dateTime.ToString("yyyyMMddHHmmss");

                var high = MarketSeries.High[index];
                var low = MarketSeries.Low[index];

                var pips = Symbol.PipSize;

                const int padding = 20;

                var textColor = Colors.Green;

                //base currency news are displayed above current price
                if (newsGroup.BaseCurrencyNews.NewsList.Any())
                {
                    ChartObjects.DrawVerticalLine("Pointer1" + timeId, openTime, Colors.SlateGray, 1, LineStyle.DotsVeryRare);
                    ChartObjects.DrawText("News1" + timeId, FormatForDisplay(newsGroup.BaseCurrencyNews.NewsList, out textColor), index, high + padding * pips, VerticalAlignment.Top, HorizontalAlignment.Right, textColor);
                }

                //quote currency news are displayed below current price
                if (newsGroup.QuoteCurrencyNews.NewsList.Any())
                {
                    ChartObjects.DrawVerticalLine("Pointer1" + timeId, openTime, Colors.SlateGray, 1, LineStyle.DotsVeryRare);
                    ChartObjects.DrawText("News2" + timeId, FormatForDisplay(newsGroup.QuoteCurrencyNews.NewsList, out textColor), index, low - padding * pips, VerticalAlignment.Bottom, HorizontalAlignment.Right, textColor);
                }
            });
        }

        private string FormatForDisplay(IEnumerable<NewsItem> items, out Colors textColor)
        {
            var events = items.Select(news => news.Event).ToArray();
            var importance = items.Max(item => item.Importance ?? Importance.Low);
            textColor = importance == Importance.High ? Colors.Red : importance == Importance.Medium ? Colors.Yellow : importance == Importance.Low ? Colors.Green : Colors.Black;

            return string.Join(Environment.NewLine, events);
        }

        /// <summary>
        /// Returns current TimeFrame in minutes
        /// </summary>
        private int TimeFrameInMinutes
        {
            get
            {
                if (TimeFrame == TimeFrame.Minute)
                    return 1;
                if (TimeFrame == TimeFrame.Minute2)
                    return 2;
                if (TimeFrame == TimeFrame.Minute3)
                    return 3;
                if (TimeFrame == TimeFrame.Minute4)
                    return 4;
                if (TimeFrame == TimeFrame.Minute5)
                    return 5;
                if (TimeFrame == TimeFrame.Minute10)
                    return 10;
                if (TimeFrame == TimeFrame.Minute15)
                    return 15;
                if (TimeFrame == TimeFrame.Minute30)
                    return 30;
                if (TimeFrame == TimeFrame.Hour)
                    return 60;
                if (TimeFrame == TimeFrame.Hour4)
                    return 60 * 4;
                if (TimeFrame == TimeFrame.Hour12)
                    return 60 * 12;
                if (TimeFrame == TimeFrame.Daily)
                    return 24 * 60;
                return 0;
            }
        }

        public void Log(string message, params object[] parameters)
        {
            Print(message, parameters);
        }

        public void Log(object value)
        {
            Print(value);
        }
    }
}
