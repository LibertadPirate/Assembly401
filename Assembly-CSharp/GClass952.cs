using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200084D RID: 2125
public class GClass952
{
	// Token: 0x060044AC RID: 17580 RVA: 0x001A55DC File Offset: 0x001A37DC
	public void Update()
	{
		this.Update(AudioSettings.dspTime);
	}

	// Token: 0x060044AD RID: 17581 RVA: 0x0037DECC File Offset: 0x0037C0CC
	public void Update(double time)
	{
		while (this.List_0.Count > 0 && this.List_0[0].time <= time)
		{
			ref GClass952.Struct145 ptr = this.List_0[0];
			this.List_0.RemoveAt(0);
			ptr.item.Release();
		}
	}

	// Token: 0x060044AE RID: 17582 RVA: 0x0037DF20 File Offset: 0x0037C120
	public void Add(double time, double keyTime, GClass952.GInterface48 queueItem)
	{
		this.Update(time);
		if (keyTime <= time)
		{
			queueItem.Release();
			return;
		}
		GClass952.Struct145 item = new GClass952.Struct145
		{
			time = keyTime,
			item = queueItem
		};
		int num = this.List_0.BinarySearch(item, GClass952.Icomparer_0);
		if (num < 0)
		{
			num = ~num;
		}
		this.List_0.Insert(num, item);
	}

	// Token: 0x060044AF RID: 17583 RVA: 0x0037DF80 File Offset: 0x0037C180
	public bool Remove(GClass952.GInterface48 queueItem)
	{
		GClass952.Class601 @class = new GClass952.Class601();
		@class.queueItem = queueItem;
		int num = this.List_0.FindIndex(new Predicate<GClass952.Struct145>(@class.method_0));
		if (num >= 0)
		{
			this.List_0.RemoveAt(num);
			return true;
		}
		return false;
	}

	// Token: 0x04003852 RID: 14418
	[NonSerialized]
	public List<GClass952.Struct145> List_0 = new List<GClass952.Struct145>();

	// Token: 0x04003853 RID: 14419
	[NonSerialized]
	public static IComparer<GClass952.Struct145> Icomparer_0 = Comparer<GClass952.Struct145>.Create(new Comparison<GClass952.Struct145>(GClass952.Class600.class600_0.method_0));

	// Token: 0x02002525 RID: 9509
	public interface GInterface48
	{
		// Token: 0x06011668 RID: 71272
		void Release();
	}

	// Token: 0x02002526 RID: 9510
	public struct Struct145
	{
		// Token: 0x0400DB16 RID: 56086
		public double time;

		// Token: 0x0400DB17 RID: 56087
		public GClass952.GInterface48 item;
	}

	// Token: 0x02002527 RID: 9511
	[CompilerGenerated]
	[Serializable]
	public class Class600
	{
		// Token: 0x0601166B RID: 71275 RVA: 0x00234D25 File Offset: 0x00232F25
		public int method_0(GClass952.Struct145 a, GClass952.Struct145 b)
		{
			return a.time.CompareTo(b.time);
		}

		// Token: 0x0400DB18 RID: 56088
		public static readonly GClass952.Class600 class600_0 = new GClass952.Class600();
	}

	// Token: 0x02002528 RID: 9512
	[CompilerGenerated]
	public class Class601
	{
		// Token: 0x0601166D RID: 71277 RVA: 0x00234D41 File Offset: 0x00232F41
		public bool method_0(GClass952.Struct145 x)
		{
			return x.item == this.queueItem;
		}

		// Token: 0x0400DB19 RID: 56089
		public GClass952.GInterface48 queueItem;
	}
}
