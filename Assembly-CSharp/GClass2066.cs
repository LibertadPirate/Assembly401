using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02001090 RID: 4240
public abstract class GClass2066
{
	// Token: 0x06008488 RID: 33928 RVA: 0x00488CE0 File Offset: 0x00486EE0
	public static string CastToStringValue<T>(this IEnumerable<T> enumerable, string separator = "", bool localized = true)
	{
		string[] value;
		if (!localized)
		{
			value = enumerable.Cast<object>().Select(new Func<object, string>(GClass2066.Class1374<T>.class1374_0.method_1)).ToArray<string>();
		}
		else
		{
			value = enumerable.Cast<object>().Select(new Func<object, string>(GClass2066.Class1374<T>.class1374_0.method_0)).ToArray<string>();
		}
		return string.Join(separator, value);
	}

	// Token: 0x06008489 RID: 33929 RVA: 0x001D04B4 File Offset: 0x001CE6B4
	public static string ToCollectionStringValue<T>(this IEnumerable<T> enumerable, string separator = ",")
	{
		return string.Join<T>(separator, enumerable);
	}

	// Token: 0x0600848A RID: 33930 RVA: 0x00488D58 File Offset: 0x00486F58
	public static T PickRandom<T>(this IEnumerable<T> enumerable)
	{
		int index = UnityEngine.Random.Range(0, enumerable.Count<T>());
		return enumerable.ElementAt(index);
	}

	// Token: 0x0600848B RID: 33931 RVA: 0x001D04BD File Offset: 0x001CE6BD
	public static T PickRandom<T>(this IReadOnlyList<T> options)
	{
		return options[UnityEngine.Random.Range(0, options.Count)];
	}

	// Token: 0x0600848C RID: 33932 RVA: 0x00488D7C File Offset: 0x00486F7C
	public static void AddRange<T, S>(this IDictionary<T, S> source, IDictionary<T, S> collection)
	{
		if (collection == null)
		{
			throw new ArgumentNullException("collection");
		}
		foreach (KeyValuePair<T, S> keyValuePair in collection)
		{
			T t;
			S s;
			keyValuePair.Deconstruct(out t, out s);
			T key = t;
			S value = s;
			if (!source.ContainsKey(key))
			{
				source.Add(key, value);
			}
		}
	}

	// Token: 0x0600848D RID: 33933 RVA: 0x00488DF0 File Offset: 0x00486FF0
	public static bool RemoveFirst<T>(this IList<T> source, Predicate<T> match)
	{
		GClass2066.Class1375<T> @class = new GClass2066.Class1375<T>();
		@class.match = match;
		T t = source.FirstOrDefault(new Func<T, bool>(@class.method_0));
		return t != null && source.Remove(t);
	}

	// Token: 0x020029EC RID: 10732
	[CompilerGenerated]
	[Serializable]
	public class Class1374<T>
	{
		// Token: 0x0601281C RID: 75804 RVA: 0x00241612 File Offset: 0x0023F812
		public string method_0(object x)
		{
			return x.ToString().Localized(null);
		}

		// Token: 0x0601281D RID: 75805 RVA: 0x00241620 File Offset: 0x0023F820
		public string method_1(object x)
		{
			return x.ToString();
		}

		// Token: 0x0400EF0D RID: 61197
		public static readonly GClass2066.Class1374<T> class1374_0 = new GClass2066.Class1374<T>();

		// Token: 0x0400EF0E RID: 61198
		public static Func<object, string> func_0;

		// Token: 0x0400EF0F RID: 61199
		public static Func<object, string> func_1;
	}

	// Token: 0x020029ED RID: 10733
	[CompilerGenerated]
	public class Class1375<T>
	{
		// Token: 0x0601281F RID: 75807 RVA: 0x00241630 File Offset: 0x0023F830
		public bool method_0(T x)
		{
			return this.match(x);
		}

		// Token: 0x0400EF10 RID: 61200
		public Predicate<T> match;
	}
}
