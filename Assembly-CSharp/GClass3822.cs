using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02001F57 RID: 8023
public class GClass3822<T, U> : GClass3819<T, U> where U : GInterface489
{
	// Token: 0x0600F769 RID: 63337 RVA: 0x005ED164 File Offset: 0x005EB364
	public GClass3822(IEnumerable<T> items, Func<T, U> templateFactory, Func<T, Transform> container, Action<T, U> showAction)
	{
		GClass3822<T, U>.Class3153 @class = new GClass3822<T, U>.Class3153();
		@class.templateFactory = templateFactory;
		base..ctor();
		@class.gclass3822_0 = this;
		this.method_5(items, new Func<T, U>(@class.method_0), container, showAction, true);
	}

	// Token: 0x0600F76A RID: 63338 RVA: 0x005ED1A4 File Offset: 0x005EB3A4
	public GClass3822(IEnumerable<T> items, U template, Transform container, Action<T, U> showAction)
	{
		GClass3822<T, U>.Class3154 @class = new GClass3822<T, U>.Class3154();
		@class.template = template;
		@class.container = container;
		this..ctor(items, new Func<T, U>(@class.method_0), new Func<T, Transform>(@class.method_1), showAction);
	}

	// Token: 0x0600F76B RID: 63339 RVA: 0x005ED1E8 File Offset: 0x005EB3E8
	public GClass3822(IEnumerable<T> items, Func<T, U> viewFactory, Transform container, Action<T, U> showAction)
	{
		GClass3822<T, U>.Class3155 @class = new GClass3822<T, U>.Class3155();
		@class.container = container;
		base..ctor();
		this.method_5(items, viewFactory, new Func<T, Transform>(@class.method_0), showAction, false);
	}

	// Token: 0x0600F76C RID: 63340 RVA: 0x005ED220 File Offset: 0x005EB420
	public void method_5(IEnumerable<T> items, Func<T, U> itemViewFactory, Func<T, Transform> container, Action<T, U> showAction, bool destroyOnKill)
	{
		List<T> list = items.ToList<T>();
		base.method_1(list, itemViewFactory, container, showAction, destroyOnKill);
		foreach (T item in list)
		{
			base.method_3(item);
		}
	}

	// Token: 0x02003664 RID: 13924
	[CompilerGenerated]
	public class Class3153
	{
		// Token: 0x0601512B RID: 86315 RVA: 0x0070A300 File Offset: 0x00708500
		public U method_0(T item)
		{
			U template = this.templateFactory(item);
			return this.gclass3822_0.method_2(template);
		}

		// Token: 0x04011D28 RID: 73000
		public Func<T, U> templateFactory;

		// Token: 0x04011D29 RID: 73001
		public GClass3822<T, U> gclass3822_0;
	}

	// Token: 0x02003665 RID: 13925
	[CompilerGenerated]
	public class Class3154
	{
		// Token: 0x0601512D RID: 86317 RVA: 0x0025CFC5 File Offset: 0x0025B1C5
		public U method_0(T arg)
		{
			return this.template;
		}

		// Token: 0x0601512E RID: 86318 RVA: 0x0025CFCD File Offset: 0x0025B1CD
		public Transform method_1(T arg)
		{
			return this.container;
		}

		// Token: 0x04011D2A RID: 73002
		public U template;

		// Token: 0x04011D2B RID: 73003
		public Transform container;
	}

	// Token: 0x02003666 RID: 13926
	[CompilerGenerated]
	public class Class3155
	{
		// Token: 0x06015130 RID: 86320 RVA: 0x0025CFDD File Offset: 0x0025B1DD
		public Transform method_0(T arg)
		{
			return this.container;
		}

		// Token: 0x04011D2C RID: 73004
		public Transform container;
	}
}
