using cAlgo.API;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Linq;
using System;

namespace cAlgo {
	[Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
	public class ForexFactoryThisWeekNews : Indicator {

		#region Parameters
		[Parameter("Filter with symbol", DefaultValue = true)]
		public bool FilterWithSymbol { get; set; }

		[Parameter("Show high impact news", DefaultValue = true)]
		public bool ShowHigh { get; set; }

		[Parameter("Show medium impact news", DefaultValue = true)]
		public bool ShowMedium { get; set; }

		[Parameter("Show low impact news", DefaultValue = true)]
		public bool ShowLow { get; set; }

		[Parameter("Show holiday news", DefaultValue = true)]
		public bool ShowHoliday { get; set; }

		[Parameter("List maximum lines", DefaultValue = 10, MinValue = 5, MaxValue = 30)]
		public int ListDisplayCount { get; set; }

		[Parameter("List till next N days", DefaultValue = 3, MinValue = 0, MaxValue = 5)]
		public int ShowFutureDaysCount { get; set; }

		#endregion

		#region Definitions
		private readonly string NewsURL = "https://cdn-nfs.faireconomy.media/ff_calendar_thisweek.json";
		#endregion

		private IEnumerable<Event> _events;
		private IEnumerable<Event> Events {
			get {
				return _events;
			}

			set {
				var impacts = new Tuple<bool, Impact>[] {
					new Tuple<bool, Impact>(ShowHoliday, Impact.Holiday),
					new Tuple<bool, Impact>(ShowHigh, Impact.High),
					new Tuple<bool, Impact>(ShowMedium, Impact.Medium),
					new Tuple<bool, Impact>(ShowLow, Impact.Low)
   				};
				_events = value
					.Where(e => !FilterWithSymbol || SymbolName.Contains(e.Country.ToString()))
					.Where(e => impacts.All(i => i.Item1 || i.Item2 != e.Impact))
					.OrderBy(e => e.Date);
				DrawEvents();
			}
		}

		#region Lifecycle Members
		protected override void Initialize() {
			ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
			var webClient = new WebClient {
				Encoding = Encoding.GetEncoding("utf-8")
			};
			var result = webClient.DownloadString(NewsURL);

			Events = JsonConvert.DeserializeObject<List<Event>>(result, new JsonSerializerSettings {
				DateTimeZoneHandling = DateTimeZoneHandling.Utc
			});

			Application.UserTimeOffsetChanged += UserTimeOffsetChanged;
			Chart.ScrollChanged += ScrollChanged;
		}

		public override void Calculate(int index) {
			// Calculate value at specified index
			// Result[index] = ...
		}

		private void UserTimeOffsetChanged(UserTimeOffsetChangedEventArgs args) {
			Events
			.ForEach(e => Print("Date: {0}, Title: {1}", e.Date.Add(args.UserTimeOffset).ToString("MMM dd yyyy HH:mm"), e.Title));
			DrawEvents(false, true, args.UserTimeOffset); // Redraw datetime with user time offset
		}

		private void ScrollChanged(ChartScrollEventArgs args) {
			DrawEvents(false, true);
		}

		#endregion

		private void DrawEvents(bool drawLine = true, bool drawList = true, TimeSpan? updatedUserTimeOffset = null) {
			if (drawLine)
				Events.ForEach(e => {
					var name = String.Format("{0}|{1}|{2}", e.Title, e.Country, e.Date);
					Chart.DrawVerticalLine(name, e.Date, ImpactColor(e.Impact));
				});

			if (drawList) {
				var firstBar = Chart.FirstVisibleBarIndex;
				var lastBar = Chart.LastVisibleBarIndex;
				var firstBarTime = MarketSeries.OpenTime[firstBar];
				var lastBarTime = MarketSeries.OpenTime[lastBar];
				var isScrolledToRightEdge = firstBar + Chart.MaxVisibleBars - 1 > lastBar;
				var showTillTime = MarketSeries.OpenTime.LastValue.AddDays(ShowFutureDaysCount);
				var offset = updatedUserTimeOffset ?? Application.UserTimeOffset;
				// Print("List displays news in range: {0} ~ {1}", firstBarTime.Add(offset).ToString("MMM dd yyyy HH:mm"), lastBarTime.Add(offset).ToString("MMM dd yyyy HH:mm"));

				// This is gonna be pairs of importance and news text
				var textLines = Events
					// Filter with current chart display range
					.SkipWhile(e => e.Date < firstBarTime)
					// If the chart is scroll to over latest bar, display future news 
					.TakeWhile(e => isScrolledToRightEdge || e.Date <= lastBarTime)
					// Limit future news depend on a parameter
					.TakeWhile(e => !isScrolledToRightEdge || e.Date <= showTillTime)
					// Limit news depend on parameter
					.TakeLast(ListDisplayCount)
					.Select(e => {
						var userTimeString = e.Date.Add(offset).ToString("MMM dd yyyy HH:mm");
						return new ValueTuple<Impact, string>(e.Impact, string.Format("{0}\t{1}\t{2}", userTimeString, e.Country.ToString(), e.Title));
					});
				// All importaces
				var impacts = Enum.GetValues(typeof(Impact)).Cast<Impact>();
				// Print each line as text with changing color by importance of the news 
				impacts.ForEach(impact => {
					var color = ImpactColor(impact);
					var newsList = textLines
					// Skip the line (with empty) if the news is different importance
					.Select(line => line.Item1 == impact ? line.Item2 : string.Empty)
					// Joint lines with line break 
					.Aggregate(string.Empty, (accum, str) => accum + str + "\n");
					Chart.DrawStaticText("News List " + impact, newsList, VerticalAlignment.Top, HorizontalAlignment.Left, color);
				});
			}
		}

		private Color ImpactColor(Impact impact) {
			switch (impact) {
				case Impact.Holiday:
					return Chart.ColorSettings.TickVolumeColor;
				case Impact.Low:
					return Chart.ColorSettings.BullFillColor;
				case Impact.Medium:
					return Color.Yellow;
				case Impact.High:
					return Chart.ColorSettings.BearFillColor;
				default:
					return Color.Black;
			}
		}
	}
}