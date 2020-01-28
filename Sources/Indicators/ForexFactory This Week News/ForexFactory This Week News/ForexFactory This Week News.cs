using System;
using System.Net;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;
using cAlgo.Indicators;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace cAlgo {
	[Indicator(IsOverlay = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.Internet)]
	public class ForexFactoryThisWeekNews : Indicator {

		[Parameter(DefaultValue = 0.0)]
		public double Parameter { get; set; }

		[Output("Main")]
		public IndicatorDataSeries Result { get; set; }

		private readonly string NewsURL = "https://cdn-nfs.faireconomy.media/ff_calendar_thisweek.json";

		protected override void Initialize() {
			ServicePointManager.Expect100Continue = true;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3;
			var client = new WebClient();
			var request = WebRequest.Create(NewsURL) as HttpWebRequest;
			request.Method = "GET";
			request.ContentType = "application/json";
			request.Accept = "application/json";
			var result = client.DownloadString(NewsURL);
			var events = JsonConvert.DeserializeObject<List<Event>>(result);
			Print(events.Count);
		}

		public override void Calculate(int index) {
			// Calculate value at specified index
			// Result[index] = ...
		}

	}
}
