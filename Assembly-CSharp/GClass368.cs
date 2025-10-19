using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020000F4 RID: 244
public class GClass368<T> where T : IComparable<T>
{
	// Token: 0x170001C5 RID: 453
	// (get) Token: 0x0600067A RID: 1658 RVA: 0x00179C9A File Offset: 0x00177E9A
	public int Count
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x0600067B RID: 1659 RVA: 0x0027FF40 File Offset: 0x0027E140
	public void Add(T e)
	{
		for (int i = 0; i < this.List_0.Count; i++)
		{
			T other = this.List_0[i];
			if (e.CompareTo(other) == -1)
			{
				this.List_0.Insert(i, e);
				return;
			}
		}
		this.List_0.Add(e);
	}

	// Token: 0x0600067C RID: 1660 RVA: 0x00179CA7 File Offset: 0x00177EA7
	public void Clear()
	{
		this.List_0.Clear();
	}

	// Token: 0x0600067D RID: 1661 RVA: 0x00179CB4 File Offset: 0x00177EB4
	public List<T> AllData()
	{
		return this.List_0;
	}

	// Token: 0x0600067E RID: 1662 RVA: 0x00179CBC File Offset: 0x00177EBC
	public bool Remove(T floatCnt)
	{
		return this.List_0.Remove(floatCnt);
	}

	// Token: 0x0600067F RID: 1663 RVA: 0x00179CCA File Offset: 0x00177ECA
	public T FirstOrDefault()
	{
		return this.List_0.FirstOrDefault<T>();
	}

	// Token: 0x06000680 RID: 1664 RVA: 0x0027FFA0 File Offset: 0x0027E1A0
	public T TakeFirstAndRemove()
	{
		T t = this.List_0.FirstOrDefault<T>();
		this.List_0.Remove(t);
		return t;
	}

	// Token: 0x04000600 RID: 1536
	[NonSerialized]
	public List<T> List_0 = new List<T>();
}
