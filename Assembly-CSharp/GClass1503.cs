using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000E56 RID: 3670
public class GClass1503<T>
{
	// Token: 0x060071C8 RID: 29128 RVA: 0x001C45B0 File Offset: 0x001C27B0
	public bool TryGetRandomObject(T[] objects, out T obj)
	{
		obj = default(T);
		if (objects.Length == 0)
		{
			return false;
		}
		obj = this.method_0(objects);
		return obj != null;
	}

	// Token: 0x060071C9 RID: 29129 RVA: 0x001C45DA File Offset: 0x001C27DA
	public bool TryGetRandomObject(List<T> objects, out T obj)
	{
		obj = default(T);
		if (objects.Count == 0)
		{
			return false;
		}
		obj = this.method_0(objects);
		return obj != null;
	}

	// Token: 0x060071CA RID: 29130 RVA: 0x0044DCCC File Offset: 0x0044BECC
	public T method_0(IEnumerable<T> objects)
	{
		if (this.List_0.Count == 0)
		{
			this.method_1(objects);
		}
		int index = UnityEngine.Random.Range(0, this.List_0.Count - 1);
		T t = this.List_0[index];
		this.List_0.Remove(t);
		return t;
	}

	// Token: 0x060071CB RID: 29131 RVA: 0x001C4608 File Offset: 0x001C2808
	public void method_1(IEnumerable<T> objects)
	{
		this.List_0.AddRange(objects);
	}

	// Token: 0x040062B3 RID: 25267
	[NonSerialized]
	public List<T> List_0 = new List<T>();
}
