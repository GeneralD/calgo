using System;
using System.Collections.Generic;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Indicators;
using cAlgo.API.Internals;
using cAlgo.Indicators;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace cAlgo {
	/*
	Traps (Project Settings)
		1. Changed .NET framework version from cAlgo's default 4.0 to 4.7.2
		2. Installed Microsoft.ML via Nuget (requires step 1)
		3. Added a refarence of netstandard module in cTrader app
		4. FIXME: packages.config doesn't support cpuMathNative as default, but cAlgo doesn't support PackageReference
	
	Traps (Coding)
		1. Set AccessRights to FullAccess to allow advanced access from the ML library
		2. Data and Prediction don't support int, Vector<Int32> is not compatible with Vector<Single>
	*/
	[Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
	public class SampleMachineLearning : Indicator {
		[Parameter("Where save model to", DefaultValue = "model.zip")]
		public string SaveModelFilePath { get; set; }

		protected override void Initialize() {
			var context = new MLContext();
			// Make bunch of sample
			var samples = Fibonacci.Zip(Fibonacci.Skip(1), (a, b) => new Data { N = a, M = b }).Take(30);
			// Make Training Data
			var trainingData = context.Data.LoadFromEnumerable(samples);
			// Specify data preparation and model training pipeline
			var pipeline = context.Transforms
				.Concatenate("Features", new [] { "N" })
				.Append(context.Regression.Trainers.Sdca(labelColumnName: "M", maximumNumberOfIterations : 30));
			// Train model
			Print("Start training");
			var model = pipeline.Fit(trainingData);
			Print("Finish training");
			// Make a prediction engine
			var predictionEngine = context.Model.CreatePredictionEngine<Data, Prediction>(model);
			// Try it!
			var tests = new int[] { 102334155, 165580141 };
			foreach (var test in tests) {
				var prediction = predictionEngine.Predict(new Data { N = test });
				Print("Machine says after learning, next number of {0} is {1}.", test, prediction.M);
			}
			context.Model.Save(model, trainingData.Schema, SaveModelFilePath);
		}

		public override void Calculate(int index) {
			// Calculate value at specified index
			// Result[index] = ...
		}

		private IEnumerable<int> Fibonacci {
			get {
				yield return 0;
				yield return 1;
				foreach (var n in Fibonacci.Zip(Fibonacci.Skip(1), (a, b) => a + b)) yield return n;
			}
		}
	}

	class Data {
		// Use float instead of int, Vector<Int32> is not compatible with Vector<Single>
		public float N { get; set; }
		public float M { get; set; }
	}

	class Prediction {
		[ColumnName("Score")] // Score is used as default prediction column name
		public float M { get; set; }
	}
}