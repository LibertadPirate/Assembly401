using System;
using System.Collections.Generic;

// Token: 0x0200095A RID: 2394
public class GClass998<T> : IDisposable
{
	// Token: 0x06004DD1 RID: 19921 RVA: 0x001ABDB7 File Offset: 0x001A9FB7
	public GClass998(int size)
	{
		this.Gparam_0 = new T[size];
		this.Int_0 = 0;
		this.Queue_0 = new Queue<int>(size);
		this.List_0 = new List<int>(size);
	}

	// Token: 0x06004DD2 RID: 19922 RVA: 0x003B6A5C File Offset: 0x003B4C5C
	public int Add(T item)
	{
		int num;
		if (this.Queue_0.Count > 0)
		{
			num = this.Queue_0.Dequeue();
		}
		else
		{
			num = this.Int_0;
			this.Int_0++;
		}
		this.List_0.Add(num);
		this.Gparam_0[num] = item;
		return num;
	}

	// Token: 0x17000B6E RID: 2926
	// (get) Token: 0x06004DD3 RID: 19923 RVA: 0x001ABDEA File Offset: 0x001A9FEA
	public int Count
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x06004DD4 RID: 19924 RVA: 0x001ABDF7 File Offset: 0x001A9FF7
	public int Index(int i)
	{
		return this.List_0[i];
	}

	// Token: 0x17000B6F RID: 2927
	// (get) Token: 0x06004DD5 RID: 19925 RVA: 0x001ABE05 File Offset: 0x001AA005
	public T[] Data
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000B70 RID: 2928
	// (get) Token: 0x06004DD6 RID: 19926 RVA: 0x001ABE0D File Offset: 0x001AA00D
	public int Used
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17000B71 RID: 2929
	// (get) Token: 0x06004DD7 RID: 19927 RVA: 0x001ABE15 File Offset: 0x001AA015
	public List<int> ActiveIndexes
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x17000B72 RID: 2930
	public T this[int index]
	{
		get
		{
			int num = this.Index(index);
			return this.Gparam_0[num];
		}
		set
		{
			int num = this.Index(index);
			this.Gparam_0[num] = value;
		}
	}

	// Token: 0x06004DDA RID: 19930 RVA: 0x001ABE1D File Offset: 0x001AA01D
	public T GetDataByIndex(int index)
	{
		return this.Gparam_0[index];
	}

	// Token: 0x06004DDB RID: 19931 RVA: 0x001ABE2B File Offset: 0x001AA02B
	public void SetDataByIndex(int index, T value)
	{
		this.Gparam_0[index] = value;
	}

	// Token: 0x06004DDC RID: 19932 RVA: 0x003B6AFC File Offset: 0x003B4CFC
	public void Remove(int index)
	{
		if (!this.Queue_0.Contains(index))
		{
			this.Queue_0.Enqueue(index);
		}
		this.Gparam_0[index] = default(T);
		this.List_0.Remove(index);
	}

	// Token: 0x06004DDD RID: 19933 RVA: 0x001ABE3A File Offset: 0x001AA03A
	public void Dispose()
	{
		this.Gparam_0 = Array.Empty<T>();
		this.Int_0 = 0;
		this.Queue_0.Clear();
		this.List_0.Clear();
	}

	// Token: 0x040044EA RID: 17642
	[NonSerialized]
	public T[] Gparam_0;

	// Token: 0x040044EB RID: 17643
	[NonSerialized]
	public int Int_0;

	// Token: 0x040044EC RID: 17644
	[NonSerialized]
	public Queue<int> Queue_0;

	// Token: 0x040044ED RID: 17645
	[NonSerialized]
	public List<int> List_0;
}
