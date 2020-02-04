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
	public class RecorderDaily : Robot
	{
		// Private
		private string path = "";
		private int day = 0;
		private Prices prices = new Prices();


		protected override void OnStart()
		{
			UpdateFile();
		}

		protected override void OnTick()
		{
			UpdateFile();
			AddSymbol(Symbol);
		}


		protected override void OnStop()
		{
			if (day != 0)
				Write(prices, path);

			Print("Prices Count: " + prices.Count);
		}








		///////////////////////////////////////////
		/// TOOLS
		///////////////////////////////////////////

		void AddSymbol(Symbol symbol)
		{
			// Aux
			int key = Server.TimeInUtc.TimeInSeconds() * 10;

			// Prices
			prices[key] = symbol.Ask;
			prices[key + 1] = symbol.Bid;
		}


		void UpdateFile()
		{
			DateTime time = Server.TimeInUtc;
			if (time.Day == day)
				return;


			// Save current day
			if (day != 0)
				Write(prices, path);
			prices = new Prices();


			// New Day
			day = time.Day;
			string folder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/cAlgo/Symbols/" + SymbolName;
			path = folder + "/" + time.Year + "-" + time.Month + "-" + day;


			// Check Folder
			if (!Directory.Exists(folder))
				Directory.CreateDirectory(folder);
		}






		///////////////////////////////////////////
		/// File
		///////////////////////////////////////////

		void Write(object data, string file)
		{
			Print("Write to " + file);
			using (FileStream fs = File.OpenWrite(file))
				using (BinaryWriter writer = new BinaryWriter(fs))
				{
					var binFormatter = new BinaryFormatter();
					var mStream = new MemoryStream();
					binFormatter.Serialize(mStream, data);
					var bytes = mStream.ToArray();

					Print("size " + bytes.Length);

					writer.Write((Int32)bytes.Length);
					writer.Write(bytes);
				}
		}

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
