using cAlgo.API;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text;
using System.Linq;
using System;

namespace cAlgo {
	[Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
	public class ForexFactoryThisWeekNews : Indicator {

		[Parameter(DefaultValue = 0.0)]
		public double Parameter { get; set; }

		[Output("Main")]
		public IndicatorDataSeries Result { get; set; }

		private readonly string NewsURL = "https://cdn-nfs.faireconomy.media/ff_calendar_thisweek.json";
		private List<Event> events;

		protected override void Initialize() {
			ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
			var webClient = new WebClient {
				Encoding = Encoding.GetEncoding("utf-8")
			};
			var result = webClient.DownloadString(NewsURL);

			events = JsonConvert.DeserializeObject<List<Event>>(result, new JsonSerializerSettings {
				DateTimeZoneHandling = DateTimeZoneHandling.Utc
			});


			PrintEvents(events, Application.UserTimeOffset);
			Application.UserTimeOffsetChanged += args => {
				PrintEvents(events, args.UserTimeOffset);
			};
		}

		private void PrintEvents(List<Event> events, TimeSpan offset) {
			events.OrderBy(e => e.Date).ToList().ForEach(e => {
				Print("Date: {0}, Title: {1}", e.Date.Add(offset).ToString("MMM dd yyyy HH:mm"), e.Title);
			});
		}

		public override void Calculate(int index) {
			// Calculate value at specified index
			// Result[index] = ...
		}

	}
}
