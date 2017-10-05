using System;

namespace cAlgo {
    public interface INewsItem {
        string Event { get; }
        string Currency { get; }
        DateTime UtcDateTime { get; }
        Importance? Importance { get; }
    }
}