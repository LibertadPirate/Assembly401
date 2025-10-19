using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x02001F2B RID: 7979
public class GClass3821<T, U> : GClass3820<T, U> where U : GInterface489
{
	// Token: 0x140003FF RID: 1023
	// (add) Token: 0x0600F5FB RID: 62971 RVA: 0x005EA038 File Offset: 0x005E8238
	// (remove) Token: 0x0600F5FC RID: 62972 RVA: 0x005EA070 File Offset: 0x005E8270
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

	// Token: 0x0600F5FD RID: 62973 RVA: 0x005EA0A8 File Offset: 0x005E82A8
	public Task Init(GInterface156<T> items, Func<T, U> template, Func<T, Transform> container, Action<T, U> showAction)
	{
		GClass3821<T, U>.Struct1161 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3821_0 = this;
		@struct.items = items;
		@struct.template = template;
		@struct.container = container;
		@struct.showAction = showAction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3821<T, U>.Struct1161>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600F5FE RID: 62974 RVA: 0x005EA10C File Offset: 0x005E830C
	public Task Init(GInterface156<T> items, IComparer<T> comparer, Func<T, U> template, Func<T, Transform> container, Action<T, U> showAction)
	{
		GClass3821<T, U>.Struct1162 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3821_0 = this;
		@struct.items = items;
		@struct.comparer = comparer;
		@struct.template = template;
		@struct.container = container;
		@struct.showAction = showAction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3821<T, U>.Struct1162>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600F5FF RID: 62975 RVA: 0x0021DBA4 File Offset: 0x0021BDA4
	public void method_7(T item)
	{
		base.Add(item);
	}

	// Token: 0x0600F600 RID: 62976 RVA: 0x0021DBAE File Offset: 0x0021BDAE
	public void method_8(T item)
	{
		base.Remove(item);
		this.OrderViewList();
		Action<T> action_ = this.Action_3;
		if (action_ == null)
		{
			return;
		}
		action_(item);
	}

	// Token: 0x0600F601 RID: 62977 RVA: 0x005EA17C File Offset: 0x005E837C
	public void method_9(IEnumerable<T> items)
	{
		foreach (T item in items)
		{
			base.Add(item);
		}
	}

	// Token: 0x0600F602 RID: 62978 RVA: 0x0021DBCE File Offset: 0x0021BDCE
	public void method_10()
	{
		this.Clear();
	}

	// Token: 0x0600F603 RID: 62979 RVA: 0x0021DBD6 File Offset: 0x0021BDD6
	public void OrderViewList()
	{
		if (this.Icomparer_0 != null)
		{
			base.OrderBy<T>(new Func<T, T>(GClass3821<T, U>.Class3135.class3135_0.method_0), this.Icomparer_0);
		}
	}

	// Token: 0x0600F604 RID: 62980 RVA: 0x005EA1C8 File Offset: 0x005E83C8
	public override void Dispose()
	{
		this.Ginterface156_0.ItemAdded -= this.method_7;
		this.Ginterface156_0.ItemRemoved -= this.method_8;
		this.Ginterface156_0.ItemsAdded -= this.method_9;
		this.Ginterface156_0.AllItemsRemoved -= this.method_10;
		base.Dispose();
	}

	// Token: 0x0400BCC7 RID: 48327
	[NonSerialized]
	public GInterface156<T> Ginterface156_0;

	// Token: 0x0400BCC8 RID: 48328
	[NonSerialized]
	public IComparer<T> Icomparer_0;

	// Token: 0x0400BCC9 RID: 48329
	[CompilerGenerated]
	[NonSerialized]
	public Action<T> Action_3;

	// Token: 0x02003645 RID: 13893
	[CompilerGenerated]
	[Serializable]
	public class Class3135
	{
		// Token: 0x060150DD RID: 86237 RVA: 0x0025CCE8 File Offset: 0x0025AEE8
		public TItem method_0(TItem x)
		{
			return x;
		}

		// Token: 0x04011CC5 RID: 72901
		public static readonly GClass3821<TItem, TView>.Class3135 class3135_0 = new GClass3821<TItem, TView>.Class3135();

		// Token: 0x04011CC6 RID: 72902
		public static Func<TItem, TItem> func_0;
	}
}
