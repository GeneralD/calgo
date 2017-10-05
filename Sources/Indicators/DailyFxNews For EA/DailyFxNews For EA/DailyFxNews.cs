//Csv Reader (C) http://www.codeproject.com/Articles/9258/A-Fast-CSV-Reader

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using cAlgo.API;

// ReSharper disable InconsistentNaming

namespace cAlgo
{
    [Indicator(IsOverlay = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
    public class DailyFxNews4EA : Indicator, ILogger
    {
        [Parameter(DefaultValue = true)]
        public bool SymbolFilter { get; set; }

        [Parameter("Pause Before Low News (min)", DefaultValue = 10, MinValue = 0)]
        public double PauseBeforeLowImportanceNews { get; set; }

        [Parameter("Resume After Low News (min)", DefaultValue = 5, MinValue = 0)]
        public double ResumeAfterLowImportanceNews { get; set; }

        [Parameter("Pause Before Medium News (min)", DefaultValue = 20, MinValue = 0)]
        public double PauseBeforeMediumImportanceNews { get; set; }

        [Parameter("Resume After Medium News (min)", DefaultValue = 10, MinValue = 0)]
        public double ResumeAfterMediumImportanceNews { get; set; }

        [Parameter("Pause Before High News (min)", DefaultValue = 30, MinValue = 0)]
        public double PauseBeforeHighImportanceNews { get; set; }

        [Parameter("Resume After High News (min)", DefaultValue = 15, MinValue = 0)]
        public double ResumeAfterHighImportanceNews { get; set; }

        [Parameter("Verbose", DefaultValue = false)]
        public bool Verbose { get; set; }

        [Output("Should Stop Trade")]
        public IndicatorDataSeries ShouldStopTrade { get; set; }

        private List<NewsItem> newsItems;

        protected override void Initialize()
        {
            if (!IsBacktesting)
                Timer.Start(24 * 60 * 60);
            // run every day
            OnTimer();
        }

        protected override void OnTimer()
        {
            try
            {
                Log("TimeZone Setting: {0}", TimeZone);
                Log("TimeZone Name: {0}", TimeZone.DisplayName);
                Log("Offset: {0}", TimeZone.BaseUtcOffset);
                Log("DST: {0}", TimeZone.SupportsDaylightSavingTime);

                var downloader = new DailyFxDownloader(this);
                var allNewsItems = downloader.Download(100);
                // 100 past news
                Log(string.Format("{0} events loaded", allNewsItems.Count));
                var symbol = new SymbolWrapper(Symbol.Code);
                newsItems = NewsRepository.FilterNews(allNewsItems, true, true, true, SymbolFilter, symbol);

                if (newsItems != null)
                    Print("Updating News Finished.");
            } catch (Exception e)
            {
                Log(e.Message);
                newsItems = new List<NewsItem>();
            }
        }

        public override void Calculate(int index)
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            if (newsItems == null)
                return;
            if (!double.IsNaN(ShouldStopTrade[index]))
                return;

            var d = MarketSeries.OpenTime[index];
            ShouldStopTrade[index] = (double)GetNewsImportance(d);
        }

        public Importance GetNewsImportance(DateTime d)
        {
            if (newsItems.Any(item => item.Importance == Importance.High && item.UtcDateTime.AddMinutes(-PauseBeforeHighImportanceNews) < d && d < item.UtcDateTime.AddMinutes(ResumeAfterHighImportanceNews)))
                return Importance.High;

            if (newsItems.Any(item => item.Importance == Importance.Medium && item.UtcDateTime.AddMinutes(-PauseBeforeMediumImportanceNews) < d && d < item.UtcDateTime.AddMinutes(ResumeAfterMediumImportanceNews)))
                return Importance.Medium;

            if (newsItems.Any(item => item.Importance == Importance.Low && item.UtcDateTime.AddMinutes(-PauseBeforeLowImportanceNews) < d && d < item.UtcDateTime.AddMinutes(ResumeAfterLowImportanceNews)))
                return Importance.Low;

            return Importance.None;
        }

        public void Log(string message, params object[] parameters)
        {
            if (Verbose)
                Print(message, parameters);
        }

        public void Log(object value)
        {
            if (Verbose)
                Print(value);
        }
    }
}
