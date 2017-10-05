using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using cAlgo.API;

namespace cAlgo {
	[Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
	public class ExportReadablem1CSV : Robot {
		protected override void OnStart() {
			if (!IsBacktesting) {
				Print("Run with BackTesting-Mode!");
				Stop();
			}
		}

		protected override void OnStop() {
			if (!IsBacktesting) {
				return;
			}

			if (MarketSeries.TimeFrame != TimeFrame.Minute) {
				Print("Run with m1 timeframe!");
				return;
			}
			Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			// build a file-path to write data
			var desktopFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
			var folderPath = Path.Combine(desktopFolder, "cAlgo", "Data", Account.BrokerName, Symbol.Code);
			Directory.CreateDirectory(folderPath);
			var startDate = MarketSeries.OpenTime[0];
			var lastDate = MarketSeries.OpenTime.LastValue;
			var dateRangeStr = startDate.ToString("yyyy.MM.dd") + "-" + lastDate.ToString("yyyy.MM.dd");
			var fileName = dateRangeStr + ".csv";
			var filePath = Path.Combine(folderPath, fileName);
			// write data to the file
			using (var writer = File.CreateText(filePath)) {
				for (var i = 0; i < MarketSeries.Close.Count; i++) {
					var timeStr = MarketSeries.OpenTime[i].ToString("yyyy.MM.dd,HH:mm");
					writer.WriteLine(ConcatWithComma(timeStr,
						MarketSeries.Open[i], MarketSeries.High[i], MarketSeries.Low[i],
						MarketSeries.Close[i], MarketSeries.TickVolume[i]));
				}
			}
		}

		private string ConcatWithComma(params object[] parameters) {
			return string.Join(",", parameters.Select(p => p.ToString()));
		}
	}
}