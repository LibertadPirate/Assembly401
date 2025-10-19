using System;
using System.Collections.Generic;

// Token: 0x02001F2D RID: 7981
public class GClass3818<T> : IDisposable
{
	// Token: 0x0600F60D RID: 62989 RVA: 0x005EA27C File Offset: 0x005E847C
	public GClass3818(GInterface156<T> list, Action<IEnumerable<T>> showAction, Action<T> removeAction, Action removeAllAction)
	{
		this.Ginterface156_0 = list;
		this.Action_0 = showAction;
		this.Action_1 = removeAction;
		this.Action_2 = removeAllAction;
		this.Ginterface156_0.ItemsAdded += this.method_2;
		this.Ginterface156_0.AllItemsRemoved += this.method_3;
		this.Ginterface156_0.ItemAdded += this.method_0;
		this.Ginterface156_0.ItemRemoved += this.method_1;
		this.method_2(list);
	}

	// Token: 0x0600F60E RID: 62990 RVA: 0x0021DC96 File Offset: 0x0021BE96
	public void method_0(T item)
	{
		this.method_2(new T[]
		{
			item
		});
	}

	// Token: 0x0600F60F RID: 62991 RVA: 0x0021DCAC File Offset: 0x0021BEAC
	public void method_1(T item)
	{
		Action<T> action_ = this.Action_1;
		if (action_ == null)
		{
			return;
		}
		action_(item);
	}

	// Token: 0x0600F610 RID: 62992 RVA: 0x0021DCBF File Offset: 0x0021BEBF
	public void method_2(IEnumerable<T> items)
	{
		Action<IEnumerable<T>> action_ = this.Action_0;
		if (action_ == null)
		{
			return;
		}
		action_(items);
	}

	// Token: 0x0600F611 RID: 62993 RVA: 0x0021DCD2 File Offset: 0x0021BED2
	public void method_3()
	{
		Action action_ = this.Action_2;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600F612 RID: 62994 RVA: 0x005EA310 File Offset: 0x005E8510
	public void Dispose()
	{
		this.Ginterface156_0.ItemAdded -= this.method_0;
		this.Ginterface156_0.ItemRemoved -= this.method_1;
		this.Ginterface156_0.ItemsAdded -= this.method_2;
		this.Ginterface156_0.AllItemsRemoved -= this.method_3;
	}

	// Token: 0x0400BCCB RID: 48331
	[NonSerialized]
	public GInterface156<T> Ginterface156_0;

	// Token: 0x0400BCCC RID: 48332
	[NonSerialized]
	public Action<IEnumerable<T>> Action_0;

	// Token: 0x0400BCCD RID: 48333
	[NonSerialized]
	public Action<T> Action_1;

	// Token: 0x0400BCCE RID: 48334
	[NonSerialized]
	public Action Action_2;
}
