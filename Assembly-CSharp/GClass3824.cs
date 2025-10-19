using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02001F2C RID: 7980
public class GClass3824<T, U> : GClass3823<T, U> where U : GInterface489
{
	// Token: 0x0600F606 RID: 62982 RVA: 0x005EA238 File Offset: 0x005E8438
	public GClass3824(GInterface156<T> items, IComparer<T> comparer, U template, Transform container, Action<T, U> showAction)
	{
		GClass3824<T, U>.Class3137 @class = new GClass3824<T, U>.Class3137();
		@class.template = template;
		@class.container = container;
		this..ctor(items, comparer, new Func<T, U>(@class.method_0), new Func<T, Transform>(@class.method_1), showAction);
	}

	// Token: 0x0600F607 RID: 62983 RVA: 0x0021DC13 File Offset: 0x0021BE13
	public GClass3824(GInterface156<T> items, IComparer<T> comparer, Func<T, U> templateFactory, Func<T, Transform> container, Action<T, U> showAction) : base(items, templateFactory, container, showAction)
	{
		this.Icomparer_0 = comparer;
		this.method_6();
	}

	// Token: 0x0600F608 RID: 62984 RVA: 0x0021DC2E File Offset: 0x0021BE2E
	public override void AddItem(T item)
	{
		base.AddItem(item);
		this.method_6();
	}

	// Token: 0x0600F609 RID: 62985 RVA: 0x0021DC3D File Offset: 0x0021BE3D
	public override void RemoveItem(T item)
	{
		base.RemoveItem(item);
		this.method_6();
	}

	// Token: 0x0600F60A RID: 62986 RVA: 0x0021DC4C File Offset: 0x0021BE4C
	public override void AddItems(IEnumerable<T> items)
	{
		base.AddItems(items);
		this.method_6();
	}

	// Token: 0x0600F60B RID: 62987 RVA: 0x0021DC5B File Offset: 0x0021BE5B
	public override void RemoveAllItems()
	{
		base.RemoveAllItems();
		this.method_6();
	}

	// Token: 0x0600F60C RID: 62988 RVA: 0x0021DC69 File Offset: 0x0021BE69
	public void method_6()
	{
		base.OrderBy<T>(new Func<T, T>(GClass3824<T, U>.Class3136.class3136_0.method_0), this.Icomparer_0);
	}

	// Token: 0x0400BCCA RID: 48330
	[NonSerialized]
	public IComparer<T> Icomparer_0;

	// Token: 0x02003648 RID: 13896
	[CompilerGenerated]
	[Serializable]
	public class Class3136
	{
		// Token: 0x060150E4 RID: 86244 RVA: 0x0025CD1B File Offset: 0x0025AF1B
		public TItem method_0(TItem x)
		{
			return x;
		}

		// Token: 0x04011CD8 RID: 72920
		public static readonly GClass3824<TItem, TView>.Class3136 class3136_0 = new GClass3824<TItem, TView>.Class3136();

		// Token: 0x04011CD9 RID: 72921
		public static Func<TItem, TItem> func_0;
	}

	// Token: 0x02003649 RID: 13897
	[CompilerGenerated]
	public class Class3137
	{
		// Token: 0x060150E6 RID: 86246 RVA: 0x0025CD26 File Offset: 0x0025AF26
		public U method_0(T arg)
		{
			return this.template;
		}

		// Token: 0x060150E7 RID: 86247 RVA: 0x0025CD2E File Offset: 0x0025AF2E
		public Transform method_1(T arg)
		{
			return this.container;
		}

		// Token: 0x04011CDA RID: 72922
		public U template;

		// Token: 0x04011CDB RID: 72923
		public Transform container;
	}
}
