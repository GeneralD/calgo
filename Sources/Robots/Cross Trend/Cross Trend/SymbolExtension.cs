using cAlgo.API.Internals;

namespace cAlgo {
	internal static class SymbolExtension {
		public static string LeftCurrency(this Symbol symbol) {
			return symbol.Name.Substring(0, 3);
		}

		public static string RightCurrency(this Symbol symbol) {
			return symbol.Name.Substring(3);
		}

		/*
	 * Example 1
	 * EURJPY = EURUSD * USDJPY
	 * EURJPY, EURUSD -> true
	 * EURJPY, USDJPY -> true
	 * 
	 * Example 2
	 * AUDNZD = USDNZD / USDAUD
	 * AUDNZD, USDNZD -> true
	 * AUDNZD, USDAUD -> false
	 */
		public static bool DoesAffectToSameDirectionWith(this Symbol symbol, Symbol other) {
			return symbol.LeftCurrency() == other.LeftCurrency() || symbol.RightCurrency() == other.RightCurrency();
		}
	}
}