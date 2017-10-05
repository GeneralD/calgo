namespace cAlgo {
	public interface ILogger {
		void Log(string message, params object[] parameters);
		void Log(object value);
	}
}