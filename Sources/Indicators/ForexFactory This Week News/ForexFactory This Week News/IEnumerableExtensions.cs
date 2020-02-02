using System.Collections.Generic;
using System.Linq;
using System;

public static class IEnumerableExtensions {
	public static void ForEach<T>(this IEnumerable<T> xs, Action<T> func) {
		//if (xs == null) throw new ArgumentNullException(nameof(xs));

		foreach (var x in xs) func.Invoke(x);
	}

	public static void ForEachWithIndex<T>(this IEnumerable<T> xs, Action<T, int> func) {
		//if (xs == null) throw new ArgumentNullException(nameof(xs));

		xs.Select((v, i) => new { v, i }).ForEach(tuple => func.Invoke(tuple.v, tuple.i));
	}

	public static T MinBy<T, U>(this IEnumerable<T> xs, Func<T, U> key) where U : IComparable<U> {
		//if (xs == null) throw new ArgumentNullException(nameof(xs));

		if (xs.Count() <= 1) return xs.FirstOrDefault();
		return xs.Aggregate((a, b) => key(a).CompareTo(key(b)) < 0 ? a : b);
	}

	public static T MaxBy<T, U>(this IEnumerable<T> xs, Func<T, U> key) where U : IComparable<U> {
		//if (xs == null) throw new ArgumentNullException(nameof(xs));

		if (xs.Count() <= 1) return xs.FirstOrDefault();
		return xs.Aggregate((a, b) => key(a).CompareTo(key(b)) > 0 ? a : b);
	}

	public static IEnumerable<R> Zip<T, U, R>(this IEnumerable<T> xs, IEnumerable<U> another, Func<T, U, R> func) {
		//if (xs == null) throw new ArgumentNullException(nameof(xs));
		//if (another == null) throw new ArgumentNullException(nameof(another));

		using (var firstEnumerator = xs.GetEnumerator())
		using (var secondEnumerator = another.GetEnumerator())
			while (firstEnumerator.MoveNext() && secondEnumerator.MoveNext())
				yield return func.Invoke(firstEnumerator.Current, secondEnumerator.Current);
	}

	public static IEnumerable<T> WhereNotNull<T>(this IEnumerable<T> xs) {
		//if (xs == null) throw new ArgumentNullException(nameof(xs));

		return xs.Where(x => !Equals(x, default(T)));
	}

	public static IEnumerable<IEnumerable<T>> Chunk<T>(this IEnumerable<T> xs, int chunkSize) {
		//if (xs == null) throw new ArgumentNullException(nameof(xs));

		return xs.Select((v, i) => new { v, i })
				 .GroupBy(tuple => tuple.i / chunkSize)
				 .Select(group => group.Select(tuple => tuple.v));
	}

	private static readonly Random _Rand = new Random();

	public static T Random<T>(this IEnumerable<T> xs) {
		//if (xs == null) throw new ArgumentNullException(nameof(xs));

		return xs.ElementAt(_Rand.Next(xs.Count()));
	}

	public static IEnumerable<T> TakeLast<T>(this IEnumerable<T> xs, int n) {
		//if (xs == null) throw new ArgumentNullException(nameof(xs));

		return xs.Skip(Math.Max(0, xs.Count() - n));
	}
}
