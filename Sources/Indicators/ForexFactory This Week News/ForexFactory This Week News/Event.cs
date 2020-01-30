using System;
using Newtonsoft.Json;

[JsonObject]
public class Event {
	[JsonProperty("title")]
	public String Title { get; set; }

	[JsonProperty("country")]
	public String Country { get; set; }

	[JsonProperty("date")]
	public DateTime Date { get; set; }

	[JsonProperty("impact")]
	public String Impact { get; set; }

	[JsonProperty("forecast")]
	public String Forecast { get; set; }

	[JsonProperty("previous")]
	public String Previous { get; set; }
}