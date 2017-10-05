namespace cAlgo {
	public class SymbolWrapper {
		public string BaseCurrency { get; private set; }
		public string QuoteCurrency { get; private set; }

		public SymbolWrapper(string code) {
			BaseCurrency = code.Substring(0, 3);
			QuoteCurrency = code.Substring(3, 3);
		}
	}
}