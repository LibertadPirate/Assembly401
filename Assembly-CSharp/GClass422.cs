using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x0200023D RID: 573
public class GClass422<T>
{
	// Token: 0x1700037A RID: 890
	// (get) Token: 0x06000E10 RID: 3600 RVA: 0x0017EFB8 File Offset: 0x0017D1B8
	public int Count
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x06000E11 RID: 3601 RVA: 0x0017EFC5 File Offset: 0x0017D1C5
	public void Clear()
	{
		this.List_0.Clear();
	}

	// Token: 0x06000E12 RID: 3602 RVA: 0x002A0648 File Offset: 0x0029E848
	public void Enqueue(float priority, T item)
	{
		for (int i = this.List_0.Count - 1; i >= 0; i--)
		{
			if (priority > this.List_0[i].priority)
			{
				this.List_0.Insert(i + 1, new GClass422<T>.Struct8<T>(priority, item));
				return;
			}
		}
		this.List_0.Insert(0, new GClass422<T>.Struct8<T>(priority, item));
	}

	// Token: 0x06000E13 RID: 3603 RVA: 0x0017EFD2 File Offset: 0x0017D1D2
	public T Dequeue()
	{
		ref GClass422<T>.Struct8<T> ptr = this.List_0[this.List_0.Count - 1];
		this.List_0.RemoveAt(this.List_0.Count - 1);
		return ptr.data;
	}

	// Token: 0x06000E14 RID: 3604 RVA: 0x002A06AC File Offset: 0x0029E8AC
	public void Log()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("(Count:");
		stringBuilder.Append(this.List_0.Count);
		stringBuilder.Append(")");
		for (int i = 0; i < this.List_0.Count; i++)
		{
			stringBuilder.Append("[");
			stringBuilder.Append(this.List_0[i].priority);
			stringBuilder.Append("]");
		}
		Debug.LogError(stringBuilder);
	}

	// Token: 0x04000C0F RID: 3087
	[NonSerialized]
	public List<GClass422<T>.Struct8<T>> List_0 = new List<GClass422<T>.Struct8<T>>(256);

	// Token: 0x02002251 RID: 8785
	public struct Struct8<U>
	{
		// Token: 0x06010E01 RID: 69121 RVA: 0x0022F801 File Offset: 0x0022DA01
		public Struct8(float pr, U d)
		{
			this.data = d;
			this.priority = pr;
		}

		// Token: 0x0400D065 RID: 53349
		public readonly U data;

		// Token: 0x0400D066 RID: 53350
		public readonly float priority;
	}
}
