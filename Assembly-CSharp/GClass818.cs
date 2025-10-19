using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200068E RID: 1678
public class GClass818<T, U>
{
	// Token: 0x060037BD RID: 14269 RVA: 0x0019BD2C File Offset: 0x00199F2C
	public GClass818(int capacity = 0)
	{
		this.Dictionary_0 = new Dictionary<T, U>(capacity);
		this.List_0 = new List<U>(capacity);
	}

	// Token: 0x1700092B RID: 2347
	// (get) Token: 0x060037BE RID: 14270 RVA: 0x0019BD4C File Offset: 0x00199F4C
	public int Count
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x060037BF RID: 14271 RVA: 0x0019BD59 File Offset: 0x00199F59
	public U GetByKey(T key)
	{
		return this.Dictionary_0[key];
	}

	// Token: 0x060037C0 RID: 14272 RVA: 0x0019BD67 File Offset: 0x00199F67
	public bool ContainsKey(T key)
	{
		return this.Dictionary_0.ContainsKey(key);
	}

	// Token: 0x060037C1 RID: 14273 RVA: 0x0019BD75 File Offset: 0x00199F75
	public bool TryGetByKey(T key, out U value)
	{
		return this.Dictionary_0.TryGetValue(key, out value);
	}

	// Token: 0x060037C2 RID: 14274 RVA: 0x0019BD84 File Offset: 0x00199F84
	public U GetByIndex(int index)
	{
		return this.List_0[index];
	}

	// Token: 0x060037C3 RID: 14275 RVA: 0x0019BD92 File Offset: 0x00199F92
	public void Add(T key, U value)
	{
		if (this.Dictionary_0.ContainsKey(key))
		{
			throw new Exception("Key already been added");
		}
		this.method_0(key, value);
	}

	// Token: 0x060037C4 RID: 14276 RVA: 0x0019BDB5 File Offset: 0x00199FB5
	public void method_0(T key, U value)
	{
		this.Dictionary_0[key] = value;
		this.List_0.Add(value);
	}

	// Token: 0x060037C5 RID: 14277 RVA: 0x0034B1A8 File Offset: 0x003493A8
	public U AddOrReplace(T key, U value)
	{
		U u;
		if (this.TryGetByKey(key, out u))
		{
			int index = this.List_0.IndexOf(u);
			this.Dictionary_0[key] = value;
			this.List_0[index] = value;
			return u;
		}
		this.method_0(key, value);
		return default(U);
	}

	// Token: 0x060037C6 RID: 14278 RVA: 0x0034B1FC File Offset: 0x003493FC
	public bool Remove(T key)
	{
		U item;
		bool flag = this.Dictionary_0.TryGetValue(key, out item);
		if (flag)
		{
			this.Dictionary_0.Remove(key);
			this.List_0.Remove(item);
		}
		return flag;
	}

	// Token: 0x060037C7 RID: 14279 RVA: 0x0019BDD0 File Offset: 0x00199FD0
	public void Clear()
	{
		this.Dictionary_0.Clear();
		this.List_0.Clear();
	}

	// Token: 0x060037C8 RID: 14280 RVA: 0x0019BDE8 File Offset: 0x00199FE8
	public IEnumerable<U> Where(Func<U, bool> predicate)
	{
		return this.List_0.Where(predicate);
	}

	// Token: 0x060037C9 RID: 14281 RVA: 0x0019BDF6 File Offset: 0x00199FF6
	public GClass818<T, U>.GStruct48 GetValuesEnumerator()
	{
		return new GClass818<T, U>.GStruct48(this.List_0);
	}

	// Token: 0x04002BF1 RID: 11249
	[NonSerialized]
	public Dictionary<T, U> Dictionary_0;

	// Token: 0x04002BF2 RID: 11250
	[NonSerialized]
	public List<U> List_0;

	// Token: 0x0200240A RID: 9226
	public struct GStruct48
	{
		// Token: 0x06011309 RID: 70409 RVA: 0x00232C39 File Offset: 0x00230E39
		public GStruct48(List<U> list)
		{
			this.List_0 = list;
		}

		// Token: 0x0601130A RID: 70410 RVA: 0x00232C42 File Offset: 0x00230E42
		public List<U>.Enumerator GetEnumerator()
		{
			return this.List_0.GetEnumerator();
		}

		// Token: 0x0400D641 RID: 54849
		[NonSerialized]
		public List<U> List_0;
	}
}
