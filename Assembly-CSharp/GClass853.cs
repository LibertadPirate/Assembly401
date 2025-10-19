using System;
using System.Collections.Generic;
using JetBrains.Annotations;

// Token: 0x020006B6 RID: 1718
public abstract class GClass853
{
	// Token: 0x060038B4 RID: 14516 RVA: 0x0019C996 File Offset: 0x0019AB96
	[MustUseReturnValue]
	public static bool ContainsElement<TCollection, TElement>([CanBeNull] this TCollection collection, TElement element) where TCollection : ICollection<TElement>, new()
	{
		return collection != null && collection.Contains(element);
	}

	// Token: 0x060038B5 RID: 14517 RVA: 0x0019C9B0 File Offset: 0x0019ABB0
	[MustUseReturnValue]
	public static TCollection AddElement<TCollection, TElement>([CanBeNull] this TCollection collection, TElement element) where TCollection : ICollection<TElement>, new()
	{
		if (collection == null)
		{
			collection = Activator.CreateInstance<TCollection>();
		}
		collection.Add(element);
		return collection;
	}

	// Token: 0x060038B6 RID: 14518 RVA: 0x0019C9D2 File Offset: 0x0019ABD2
	[MustUseReturnValue]
	public static TDictionary AddElement<TDictionary, TKey, TValue>([CanBeNull] this TDictionary collection, TKey key, TValue value) where TDictionary : IDictionary<TKey, TValue>, new()
	{
		if (collection == null)
		{
			collection = Activator.CreateInstance<TDictionary>();
		}
		collection[key] = value;
		return collection;
	}

	// Token: 0x060038B7 RID: 14519 RVA: 0x0019C9F5 File Offset: 0x0019ABF5
	[NotNull]
	public static IEnumerable<TElement> EmptyIfNull<TElement>([CanBeNull] this IEnumerable<TElement> collection)
	{
		GClass853.Class467<TElement> @class = new GClass853.Class467<TElement>(-2);
		@class.ienumerable_1 = collection;
		return @class;
	}
}
