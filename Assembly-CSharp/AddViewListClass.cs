using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02001F52 RID: 8018
public class AddViewListClass : CompositeDisposableClass
{
	// Token: 0x0600F753 RID: 63315 RVA: 0x005ECED0 File Offset: 0x005EB0D0
	public GClass3822<TItem, TView> AddViewList<TItem, TView>(IEnumerable<TItem> items, TView template, Transform container, Action<TItem, TView> showAction) where TView : GInterface489
	{
		AddViewListClass.Class3151<TItem, TView> @class = new AddViewListClass.Class3151<TItem, TView>();
		@class.template = template;
		@class.container = container;
		return base.AddDisposable<GClass3822<TItem, TView>>(new GClass3822<TItem, TView>(items, new Func<TItem, TView>(@class.method_0), new Func<TItem, Transform>(@class.method_1), showAction));
	}

	// Token: 0x0600F754 RID: 63316 RVA: 0x005ECF18 File Offset: 0x005EB118
	public GClass3820<TItem, TView> AddViewListAsync<TItem, TView>(IEnumerable<TItem> items, TView template, Transform container, Action<TItem, TView> showAction) where TView : GInterface489
	{
		AddViewListClass.Class3152<TItem, TView> @class = new AddViewListClass.Class3152<TItem, TView>();
		@class.template = template;
		@class.container = container;
		GClass3820<TItem, TView> gclass = new GClass3820<TItem, TView>();
		gclass.InitAsync(items, new Func<TItem, TView>(@class.method_0), new Func<TItem, Transform>(@class.method_1), showAction).HandleExceptions();
		return base.AddDisposable<GClass3820<TItem, TView>>(gclass);
	}

	// Token: 0x02003662 RID: 13922
	[CompilerGenerated]
	public class Class3151<T, U> where U : GInterface489
	{
		// Token: 0x06015125 RID: 86309 RVA: 0x0025CF8D File Offset: 0x0025B18D
		public U method_0(T arg)
		{
			return this.template;
		}

		// Token: 0x06015126 RID: 86310 RVA: 0x0025CF95 File Offset: 0x0025B195
		public Transform method_1(T arg)
		{
			return this.container;
		}

		// Token: 0x04011D24 RID: 72996
		public U template;

		// Token: 0x04011D25 RID: 72997
		public Transform container;
	}

	// Token: 0x02003663 RID: 13923
	[CompilerGenerated]
	public class Class3152<T, U> where U : GInterface489
	{
		// Token: 0x06015128 RID: 86312 RVA: 0x0025CFA5 File Offset: 0x0025B1A5
		public U method_0(T arg)
		{
			return this.template;
		}

		// Token: 0x06015129 RID: 86313 RVA: 0x0025CFAD File Offset: 0x0025B1AD
		public Transform method_1(T arg)
		{
			return this.container;
		}

		// Token: 0x04011D26 RID: 72998
		public U template;

		// Token: 0x04011D27 RID: 72999
		public Transform container;
	}
}
