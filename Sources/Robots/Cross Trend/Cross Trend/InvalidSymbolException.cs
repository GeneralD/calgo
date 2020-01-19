using System;
using System.Runtime.Serialization;

namespace cAlgo.Robots {
	[Serializable]
	internal class InvalidSymbolException : Exception {
		public InvalidSymbolException() {
		}

		public InvalidSymbolException(string message) : base(message) {
		}

		public InvalidSymbolException(string message, Exception innerException) : base(message, innerException) {
		}

		protected InvalidSymbolException(SerializationInfo info, StreamingContext context) : base(info, context) {
		}
	}
}