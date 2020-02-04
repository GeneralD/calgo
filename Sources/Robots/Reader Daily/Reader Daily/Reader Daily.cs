using System;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
using System.Xml.Linq;
using cAlgo.API;
using cAlgo.API.Indicators;
using cAlgo.API.Internals;
using cAlgo.Indicators;


namespace cAlgo.Robots
{

	using Prices = Dictionary<int, double>;



	[Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
	public class ReaderDaily : Robot
	{
		// Private
		private int day = 0;
		private Prices prices = new Prices();
		private double previousAsk = 0;
		private double previousBid = 0;


		protected override void OnStart()
		{
			UpdateFile();
		}

		protected override void OnTick()
		{
			UpdateFile();

			var time = Server.TimeInUtc;
			var key = time.TimeInSeconds() * 10;
			double newAsk;
			double newBid;
			if (prices.ContainsKey(key))
			{
				newAsk = prices[key];
				newBid = prices[key + 1];
			}
			else
			{
				newAsk = previousAsk;
				newBid = previousBid;
			}

			Print("time: " + time + " ask: " + newAsk + "=" + Ask + " bid: " + newBid + "=" + Bid);

			if (newAsk != Ask || newBid != Bid)
				Print("NOT Same !!!!!!!!!!");
		}


		protected override void OnStop()
		{
			// Put your deinitialization logic here
		}








		///////////////////////////////////////////
		/// TOOLS
		///////////////////////////////////////////

		void UpdateFile()
		{
			DateTime time = Server.TimeInUtc;
			if (time.Day == day)
				return;


			// New Day
			day = time.Day;
			var path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/cAlgo/Symbols/" + SymbolName + "/" + time.Year + "-" + time.Month + "-" + day;


			// Load
			if (File.Exists(path))
				prices = (Prices)Read(path);
			else
				prices = new Prices();
		}






		///////////////////////////////////////////
		/// File
		///////////////////////////////////////////

		object Read(string file)
		{
			Print("Read from " + file);
			using (FileStream fs = File.OpenRead(file))
				using (BinaryReader reader = new BinaryReader(fs))
				{
					var mStream = new MemoryStream();
					var binFormatter = new BinaryFormatter();
					var count = reader.ReadInt32();
					var bytes = reader.ReadBytes(count);
					mStream.Write(bytes, 0, count);
					mStream.Position = 0;
					return binFormatter.Deserialize(mStream);
				}
		}
	}








	static class Extensions
	{
		public static int TimeInSeconds(this DateTime time)
		{
			return time.DayOfYear * 1000000 + time.Hour * 10000 + time.Minute * 100 + time.Second;
		}
	}
}
