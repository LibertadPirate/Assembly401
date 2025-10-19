using System;
using System.Collections.Generic;

// Token: 0x02000E9F RID: 3743
public abstract class GClass1627
{
	// Token: 0x06007373 RID: 29555 RVA: 0x001C595F File Offset: 0x001C3B5F
	public static GInterface156<TSource> BindWhere<TSource>(this GInterface156<TSource> source, Predicate<TSource> predicate)
	{
		return new GClass1656<TSource>(source, predicate);
	}

	// Token: 0x06007374 RID: 29556 RVA: 0x001C5968 File Offset: 0x001C3B68
	public static GInterface156<GClass1654<TSource>> Counted<TSource, TKey>(this GInterface156<TSource> source, Func<TSource, TKey> keySelector)
	{
		return new GClass1655<TSource, TKey>(source, keySelector);
	}

	// Token: 0x06007375 RID: 29557 RVA: 0x001C5971 File Offset: 0x001C3B71
	public static GInterface156<TSource> Merge<TSource>(this IEnumerable<GInterface156<TSource>> lists)
	{
		return new GClass1639<TSource>(lists);
	}
}
