using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using LumenWorks.Framework.IO.Csv;

namespace cAlgo {
    public class DailyFxDownloader {
        private readonly ILogger logger;

        //sample url: "http://www.dailyfx.com/files/Calendar-01-06-2013.csv;

        private const string UrlBase = "http://www.dailyfx.com/files/";
        private const string UrlFromat = "Calendar-{0:D2}-{1:D2}-{2}.csv";

        public DailyFxDownloader(ILogger logger) { this.logger = logger; }

        public List<NewsItem> Download(int lookBack) {
            var date = DateTime.Now;

            var result = new List<NewsItem>();

            var calendarsLoaded = 0;

            //DailyFx publishes data every Sunday

            //if today is Saturday - load calendar for the next week

            var isMostRecent = true;

            if (date.DayOfWeek == DayOfWeek.Saturday) {
                var newsItems = DownloadAndParse(date.AddDays(1), !isMostRecent);
                result.AddRange(newsItems);
                calendarsLoaded++;
                isMostRecent = false;
            }

            //find last Sunday
            while (true) {
                if (date.DayOfWeek == DayOfWeek.Sunday) {
                    var newsItems = DownloadAndParse(date, !isMostRecent);
                    result.AddRange(newsItems);
                    calendarsLoaded++;

                    isMostRecent = false;

                    if (calendarsLoaded >= lookBack)
                        break;
                }
                date = date.AddDays(-1);
            }

            return result;
        }

        private IEnumerable<NewsItem> DownloadAndParse(DateTime date, bool useCache) {
            var tmpFolder = Path.GetTempPath();

            using (var wc = new WebClient()) {
                var fileName = string.Format(UrlFromat, date.Month, date.Day, date.Year);
                var tmpFileNamePath = Path.Combine(tmpFolder, fileName);

                string csvData;
                //caching
                if (useCache && File.Exists(tmpFileNamePath)) {
                    csvData = File.ReadAllText(tmpFileNamePath);
                    logger.Log("Reading {0} from tmp folder", tmpFileNamePath);
                } else {
                    string urlAddress = UrlBase + fileName;

                    logger.Log("Downloading {0}", urlAddress);
                    //download CSV 
                    csvData = wc.DownloadString(urlAddress);

                    File.WriteAllText(tmpFileNamePath, csvData);
                }

                //parse data
                List<NewsItem> newsItems = ParseDailyFxCsv(date, csvData);

                logger.Log("{0} items loaded", newsItems.Count());
                return newsItems;
            }
        }

        /// <summary>
        /// Parses DailyFx csv data
        /// </summary>
        /// <param name="fileDate"></param>
        /// <param name="csvData"></param>
        /// <returns></returns>
        private List<NewsItem> ParseDailyFxCsv(DateTime fileDate, string csvData) {
            var list = new List<NewsItem>();

            using (var reader = new StringReader(csvData)) {
                using (var fields = new CsvReader(reader, true)) {
                    while (fields.ReadNextRecord()) {
                        var newsItem = new NewsItem();

                        var i = 0;
                        var dateStr = fields[i++];
                        var timeStr = fields[i++];

                        newsItem.UtcDateTime = GetDateTime(fileDate, dateStr, timeStr);
                        newsItem.TimeZone = fields[i++];
                        newsItem.Currency = fields[i++].ToUpper();
                        var newsEvent = fields[i++];
                        //if event start with currency - remove it
                        if (newsEvent.StartsWith(newsItem.Currency + " ")) {
                            newsEvent = newsEvent.Substring(4);
                        }

                        newsItem.Event = newsEvent;

                        //parse importance
                        var importance = fields[i++].ToLower();
                        newsItem.Importance = ParsingUtil.ParseImportance(importance);

                        newsItem.Actual = fields[i++];
                        newsItem.Forecast = fields[i++];
                        newsItem.Previous = fields[i++];
                        list.Add(newsItem);
                    }
                }
            }

            return list;
        }

        private DateTime GetDateTime(DateTime fileDate, string dateStr, string timeStr) {
            try {
                var dateTab = dateStr.Split(' ');

                //sample date - Sun Nov 3
                var month = DateTime.ParseExact(dateTab[1], "MMM", null).Month;
                var day = int.Parse(dateTab[2]);

                var year = fileDate.Year;
                var fileMonth = fileDate.Month;

                //week started in December contains data for January following year
                if (month == 1 && fileMonth == 12)
                    year++;

                var result = new DateTime(year, month, day);

                if (!string.IsNullOrEmpty(timeStr)) {
                    var timeTab = timeStr.Split(':');
                    var hour = int.Parse(timeTab[0]);
                    var min = int.Parse(timeTab[1]);

                    result = result.Date.AddHours(hour).AddMinutes(min);
                }

                return result;
            } catch (Exception e) {
                logger.Log("Error parsing datetime {0} {1} {2}", fileDate, dateStr, timeStr);
                logger.Log(e.Message);
                throw;
            }
        }
    }
}