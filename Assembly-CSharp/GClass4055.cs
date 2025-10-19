using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x0200218A RID: 8586
public abstract class GClass4055<T> : IReadOnlyCollection<T>, IEnumerable<!0>, IEnumerable where T : class
{
	// Token: 0x17002C5B RID: 11355
	// (get) Token: 0x06010B06 RID: 68358 RVA: 0x0022D883 File Offset: 0x0022BA83
	public int Count
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x06010B07 RID: 68359
	public abstract bool Contains(T template);

	// Token: 0x06010B08 RID: 68360
	public abstract void Remove(T template);

	// Token: 0x06010B09 RID: 68361 RVA: 0x0022D890 File Offset: 0x0022BA90
	public bool Add(T template)
	{
		if (this.Contains(template))
		{
			return false;
		}
		this.List_0.Add(template);
		return true;
	}

	// Token: 0x06010B0A RID: 68362 RVA: 0x006388A4 File Offset: 0x00636AA4
	public void AddRange(IEnumerable<T> templates)
	{
		foreach (T template in templates)
		{
			this.Add(template);
		}
	}

	// Token: 0x06010B0B RID: 68363 RVA: 0x0022D8AA File Offset: 0x0022BAAA
	public void Clear()
	{
		this.List_0.Clear();
	}

	// Token: 0x06010B0C RID: 68364 RVA: 0x0022D8B7 File Offset: 0x0022BAB7
	public IEnumerator<T> GetEnumerator()
	{
		return this.List_0.GetEnumerator();
	}

	// Token: 0x06010B0D RID: 68365 RVA: 0x0022D8C9 File Offset: 0x0022BAC9
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x06010B0E RID: 68366 RVA: 0x0022D8D1 File Offset: 0x0022BAD1
	public GClass4055()
	{
	}

	// Token: 0x0400CCEC RID: 52460
	[NonSerialized]
	public List<T> List_0 = new List<T>();
}
