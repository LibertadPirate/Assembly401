using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x02001F2E RID: 7982
public class GClass3823<T, U> : GClass3822<T, U> where U : GInterface489
{
	// Token: 0x14000400 RID: 1024
	// (add) Token: 0x0600F613 RID: 62995 RVA: 0x005EA37C File Offset: 0x005E857C
	// (remove) Token: 0x0600F614 RID: 62996 RVA: 0x005EA3B4 File Offset: 0x005E85B4
	public event Action<T> OnRemove
	{
		[CompilerGenerated]
		add
		{
			Action<T> action = this.Action_3;
			Action<T> action2;
			do
			{
				action2 = action;
				Action<T> value2 = (Action<T>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<T>>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<T> action = this.Action_3;
			Action<T> action2;
			do
			{
				action2 = action;
				Action<T> value2 = (Action<T>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<T>>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600F615 RID: 62997 RVA: 0x005EA3EC File Offset: 0x005E85EC
	public GClass3823(GInterface156<T> items, U template, Transform container, Action<T, U> showAction)
	{
		GClass3823<T, U>.Class3138 @class = new GClass3823<T, U>.Class3138();
		@class.template = template;
		@class.container = container;
		this..ctor(items, new Func<T, U>(@class.method_0), new Func<T, Transform>(@class.method_1), showAction);
	}

	// Token: 0x0600F616 RID: 62998 RVA: 0x005EA430 File Offset: 0x005E8630
	public GClass3823(GInterface156<T> items, Func<T, U> templateFactory, Func<T, Transform> container, Action<T, U> showAction) : base(items, templateFactory, container, showAction)
	{
		this.Ginterface156_0 = items;
		this.Ginterface156_0.ItemAdded += this.AddItem;
		this.Ginterface156_0.ItemRemoved += this.RemoveItem;
		this.Ginterface156_0.ItemsAdded += this.AddItems;
		this.Ginterface156_0.AllItemsRemoved += this.RemoveAllItems;
	}

	// Token: 0x0600F617 RID: 62999 RVA: 0x0021DCE4 File Offset: 0x0021BEE4
	public virtual void AddItem(T item)
	{
		base.Add(item);
	}

	// Token: 0x0600F618 RID: 63000 RVA: 0x0021DCEE File Offset: 0x0021BEEE
	public virtual void RemoveItem(T item)
	{
		base.Remove(item);
		Action<T> action_ = this.Action_3;
		if (action_ == null)
		{
			return;
		}
		action_(item);
	}

	// Token: 0x0600F619 RID: 63001 RVA: 0x005EA4B0 File Offset: 0x005E86B0
	public virtual void AddItems(IEnumerable<T> items)
	{
		foreach (T item in items)
		{
			base.Add(item);
		}
	}

	// Token: 0x0600F61A RID: 63002 RVA: 0x0021DD08 File Offset: 0x0021BF08
	public virtual void RemoveAllItems()
	{
		this.Clear();
	}

	// Token: 0x0600F61B RID: 63003 RVA: 0x005EA4FC File Offset: 0x005E86FC
	public override void Dispose()
	{
		this.Ginterface156_0.ItemAdded -= this.AddItem;
		this.Ginterface156_0.ItemRemoved -= this.RemoveItem;
		this.Ginterface156_0.ItemsAdded -= this.AddItems;
		this.Ginterface156_0.AllItemsRemoved -= this.RemoveAllItems;
		base.Dispose();
	}

	// Token: 0x0400BCCF RID: 48335
	[CompilerGenerated]
	[NonSerialized]
	public Action<T> Action_3;

	// Token: 0x0400BCD0 RID: 48336
	[NonSerialized]
	public GInterface156<T> Ginterface156_0;

	// Token: 0x0200364A RID: 13898
	[CompilerGenerated]
	public class Class3138
	{
		// Token: 0x060150E9 RID: 86249 RVA: 0x0025CD3E File Offset: 0x0025AF3E
		public U method_0(T arg)
		{
			return this.template;
		}

		// Token: 0x060150EA RID: 86250 RVA: 0x0025CD46 File Offset: 0x0025AF46
		public Transform method_1(T arg)
		{
			return this.container;
		}

		// Token: 0x04011CDC RID: 72924
		public U template;

		// Token: 0x04011CDD RID: 72925
		public Transform container;
	}
}
