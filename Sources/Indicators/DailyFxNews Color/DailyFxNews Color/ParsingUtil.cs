namespace cAlgo {
	public class ParsingUtil {
		public static Importance? ParseImportance(string importance) {
			if (importance == null)
				return null;

			importance = importance.ToLower();

			if (importance == "high")
				return Importance.High;

			if (importance == "low")
				return Importance.Low;

			if (importance == "medium")
				return Importance.Medium;

			return null;
		}
	}
}