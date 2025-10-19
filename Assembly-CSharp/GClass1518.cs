using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000E77 RID: 3703
public abstract class GClass1518
{
	// Token: 0x0600728C RID: 29324 RVA: 0x001C4DFE File Offset: 0x001C2FFE
	public static IEnumerable<T> Flatten<T>(this IEnumerable<IEnumerable<T>> e)
	{
		return e.SelectMany(new Func<IEnumerable<T>, IEnumerable<T>>(GClass1518.Class1013<T>.class1013_0.method_0));
	}

	// Token: 0x0600728D RID: 29325 RVA: 0x00450518 File Offset: 0x0044E718
	public static IEnumerable<T> Flatten<T>(this IEnumerable<T> e, Func<T, IEnumerable<T>> f)
	{
		GClass1518.Class1014<T> @class = new GClass1518.Class1014<T>();
		@class.f = f;
		T[] source = e.ToArray<T>();
		return e.Concat(source.SelectMany(new Func<T, IEnumerable<T>>(@class.method_0)));
	}

	// Token: 0x0600728E RID: 29326 RVA: 0x00450554 File Offset: 0x0044E754
	public static IEnumerable<T> FlattenWithoutArray<T>(this IEnumerable<T> e, Func<T, IEnumerable<T>> f)
	{
		GClass1518.Class1015<T> @class = new GClass1518.Class1015<T>();
		@class.f = f;
		return e.Concat(e.SelectMany(new Func<T, IEnumerable<T>>(@class.method_0)));
	}

	// Token: 0x0600728F RID: 29327 RVA: 0x00450588 File Offset: 0x0044E788
	public static IEnumerable<T> FlattenDepthFirst<T>(this IEnumerable<T> e, Func<T, IEnumerable<T>> f)
	{
		GClass1518.Class1016<T> @class = new GClass1518.Class1016<T>();
		@class.f = f;
		T[] array = e.ToArray<T>();
		return array.SelectMany(new Func<T, IEnumerable<T>>(@class.method_0)).Concat(array);
	}

	// Token: 0x06007290 RID: 29328 RVA: 0x001C4E25 File Offset: 0x001C3025
	public static IEnumerable<T> ToEnumerable<T>(this T val)
	{
		GClass1518.Class1019<T> @class = new GClass1518.Class1019<T>(-2);
		@class.gparam_2 = val;
		return @class;
	}

	// Token: 0x06007291 RID: 29329 RVA: 0x001C4E35 File Offset: 0x001C3035
	public static IEnumerable<T> Recurse<T>([CanBeNull] this T value, Func<T, T> recurse, Func<T, bool> condition)
	{
		GClass1518.Class1018<T> @class = new GClass1518.Class1018<T>(-2);
		@class.gparam_2 = value;
		@class.func_1 = recurse;
		@class.func_3 = condition;
		return @class;
	}

	// Token: 0x06007292 RID: 29330 RVA: 0x001C4E53 File Offset: 0x001C3053
	public static IEnumerable<T> Distinct<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector)
	{
		GClass1518.Class1017<T, TKey> @class = new GClass1518.Class1017<T, TKey>(-2);
		@class.ienumerable_1 = source;
		@class.func_1 = keySelector;
		return @class;
	}

	// Token: 0x06007293 RID: 29331 RVA: 0x004505C4 File Offset: 0x0044E7C4
	public static T Random<T>(this IEnumerable<T> source)
	{
		T[] array = (source as T[]) ?? source.ToArray<T>();
		return array[UnityEngine.Random.Range(0, array.Length)];
	}

	// Token: 0x02002838 RID: 10296
	[CompilerGenerated]
	[Serializable]
	public class Class1013<T>
	{
		// Token: 0x06011F54 RID: 73556 RVA: 0x0023B2E8 File Offset: 0x002394E8
		public IEnumerable<T> method_0(IEnumerable<T> i)
		{
			return i;
		}

		// Token: 0x0400E797 RID: 59287
		public static readonly GClass1518.Class1013<T> class1013_0 = new GClass1518.Class1013<T>();

		// Token: 0x0400E798 RID: 59288
		public static Func<IEnumerable<T>, IEnumerable<T>> func_0;
	}

	// Token: 0x02002839 RID: 10297
	[CompilerGenerated]
	public class Class1014<T>
	{
		// Token: 0x06011F56 RID: 73558 RVA: 0x0023B2F3 File Offset: 0x002394F3
		public IEnumerable<T> method_0(T c)
		{
			return this.f(c).Flatten(this.f);
		}

		// Token: 0x0400E799 RID: 59289
		public Func<T, IEnumerable<T>> f;
	}

	// Token: 0x0200283A RID: 10298
	[CompilerGenerated]
	public class Class1015<T>
	{
		// Token: 0x06011F58 RID: 73560 RVA: 0x0023B314 File Offset: 0x00239514
		public IEnumerable<T> method_0(T c)
		{
			return this.f(c).Flatten(this.f);
		}

		// Token: 0x0400E79A RID: 59290
		public Func<T, IEnumerable<T>> f;
	}

	// Token: 0x0200283B RID: 10299
	[CompilerGenerated]
	public class Class1016<T>
	{
		// Token: 0x06011F5A RID: 73562 RVA: 0x0023B335 File Offset: 0x00239535
		public IEnumerable<T> method_0(T c)
		{
			return this.f(c).FlattenDepthFirst(this.f);
		}

		// Token: 0x0400E79B RID: 59291
		public Func<T, IEnumerable<T>> f;
	}
}
