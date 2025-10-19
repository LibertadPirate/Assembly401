using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200108F RID: 4239
public class GClass2065<T, U> : IReadOnlyDictionary<T, U>, IEnumerable<KeyValuePair<T, U>>, IEnumerable, IReadOnlyCollection<KeyValuePair<T, U>>
{
	// Token: 0x170013CF RID: 5071
	// (get) Token: 0x0600847E RID: 33918 RVA: 0x001D046D File Offset: 0x001CE66D
	public int Count
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x06008480 RID: 33920 RVA: 0x001D0478 File Offset: 0x001CE678
	public IEnumerator<KeyValuePair<T, U>> GetEnumerator()
	{
		yield break;
	}

	// Token: 0x06008481 RID: 33921 RVA: 0x001D0480 File Offset: 0x001CE680
	public IEnumerator GetEnumerator_1()
	{
		yield break;
	}

	// Token: 0x06008482 RID: 33922 RVA: 0x001D0488 File Offset: 0x001CE688
	public bool ContainsKey(T key)
	{
		return false;
	}

	// Token: 0x06008483 RID: 33923 RVA: 0x001D048B File Offset: 0x001CE68B
	public bool TryGetValue(T key, out U value)
	{
		value = this.Gparam_0;
		return false;
	}

	// Token: 0x170013D0 RID: 5072
	public U this[T key]
	{
		get
		{
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x170013D1 RID: 5073
	// (get) Token: 0x06008485 RID: 33925 RVA: 0x001D049A File Offset: 0x001CE69A
	public IEnumerable<T> Keys
	{
		get
		{
			return Enumerable.Empty<T>();
		}
	}

	// Token: 0x170013D2 RID: 5074
	// (get) Token: 0x06008486 RID: 33926 RVA: 0x001D04A1 File Offset: 0x001CE6A1
	public IEnumerable<U> Values
	{
		get
		{
			return Enumerable.Empty<U>();
		}
	}

	// Token: 0x04006EB7 RID: 28343
	public static GClass2065<T, U> Instance = new GClass2065<T, U>();

	// Token: 0x04006EB8 RID: 28344
	[NonSerialized]
	public U Gparam_0;
}
