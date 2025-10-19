using System;
using System.Collections.Concurrent;

// Token: 0x02000CAD RID: 3245
public class GClass1296<T>
{
	// Token: 0x060064BC RID: 25788 RVA: 0x0041FC84 File Offset: 0x0041DE84
	public GClass1296(Func<T> objectGenerator, int initialCapacity)
	{
		this.Func_0 = objectGenerator;
		for (int i = 0; i < initialCapacity; i++)
		{
			this.ConcurrentBag_0.Add(objectGenerator());
		}
	}

	// Token: 0x060064BD RID: 25789 RVA: 0x0041FCC8 File Offset: 0x0041DEC8
	public T Get()
	{
		T result;
		if (!this.ConcurrentBag_0.TryTake(out result))
		{
			return this.Func_0();
		}
		return result;
	}

	// Token: 0x060064BE RID: 25790 RVA: 0x001BB2E4 File Offset: 0x001B94E4
	public void Return(T item)
	{
		this.ConcurrentBag_0.Add(item);
	}

	// Token: 0x17000E24 RID: 3620
	// (get) Token: 0x060064BF RID: 25791 RVA: 0x001BB2F2 File Offset: 0x001B94F2
	public int Count
	{
		get
		{
			return this.ConcurrentBag_0.Count;
		}
	}

	// Token: 0x0400591D RID: 22813
	[NonSerialized]
	public ConcurrentBag<T> ConcurrentBag_0 = new ConcurrentBag<T>();

	// Token: 0x0400591E RID: 22814
	[NonSerialized]
	public Func<T> Func_0;
}
