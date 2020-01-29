using cAlgo.API;
using Newtonsoft.Json;
using System.Collections.Generic;
using EasyHttp.Http;

namespace cAlgo {
	[Indicator(IsOverlay = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.Internet)]
	public class ForexFactoryThisWeekNews : Indicator {

		[Parameter(DefaultValue = 0.0)]
		public double Parameter { get; set; }

		[Output("Main")]
		public IndicatorDataSeries Result { get; set; }

		private readonly string NewsURL = "https://cdn-nfs.faireconomy.media/ff_calendar_thisweek.json";

		protected override void Initialize() {
			var http = new HttpClient();
			var result = http.Get(NewsURL);
			var events = JsonConvert.DeserializeObject<List<Event>>(result.RawText);
			Print(events.Count);
		}

		public override void Calculate(int index) {
			// Calculate value at specified index
			// Result[index] = ...
		}

	}
}
