using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Unsorted;

public static class EnumerableDistinctExtensions
{
	public static List<T> eJknA5rUl9i<T, U>(this IEnumerable<T> ienumerable_0, Func<T, U> func_0)
	{
		HashSet<U> hashSet = new HashSet<U>();
		List<T> list = new List<T>();
		foreach (T item2 in ienumerable_0)
		{
			U item = func_0(item2);
			if (hashSet.Add(item))
			{
				list.Add(item2);
			}
		}
		return list;
	}
}
