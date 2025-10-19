using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.UI.Ragfair;
using JetBrains.Annotations;

// Token: 0x02002089 RID: 8329
public class GClass3942
{
	// Token: 0x1400044F RID: 1103
	// (add) Token: 0x060103BA RID: 66490 RVA: 0x0061CFB4 File Offset: 0x0061B1B4
	// (remove) Token: 0x060103BB RID: 66491 RVA: 0x0061CFEC File Offset: 0x0061B1EC
	public event Action<GClass3940> ItemAdded
	{
		[CompilerGenerated]
		add
		{
			Action<GClass3940> action = this.action_0;
			Action<GClass3940> action2;
			do
			{
				action2 = action;
				Action<GClass3940> value2 = (Action<GClass3940>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3940>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass3940> action = this.action_0;
			Action<GClass3940> action2;
			do
			{
				action2 = action;
				Action<GClass3940> value2 = (Action<GClass3940>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3940>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000450 RID: 1104
	// (add) Token: 0x060103BC RID: 66492 RVA: 0x0061D024 File Offset: 0x0061B224
	// (remove) Token: 0x060103BD RID: 66493 RVA: 0x0061D05C File Offset: 0x0061B25C
	public event Action<GClass3940> ItemRemoved
	{
		[CompilerGenerated]
		add
		{
			Action<GClass3940> action = this.action_1;
			Action<GClass3940> action2;
			do
			{
				action2 = action;
				Action<GClass3940> value2 = (Action<GClass3940>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3940>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass3940> action = this.action_1;
			Action<GClass3940> action2;
			do
			{
				action2 = action;
				Action<GClass3940> value2 = (Action<GClass3940>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3940>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002AF0 RID: 10992
	// (get) Token: 0x060103BE RID: 66494 RVA: 0x00228959 File Offset: 0x00226B59
	public GClass1633 HorizontalFilters { get; }

	// Token: 0x17002AF1 RID: 10993
	// (get) Token: 0x060103BF RID: 66495 RVA: 0x00228961 File Offset: 0x00226B61
	public GClass1633 VerticalFilters { get; }

	// Token: 0x17002AF2 RID: 10994
	// (get) Token: 0x060103C0 RID: 66496 RVA: 0x00228969 File Offset: 0x00226B69
	public GClass3940[] AllFilters
	{
		get
		{
			return this.HorizontalFilters.Concat(this.VerticalFilters).ToArray<GClass3940>();
		}
	}

	// Token: 0x17002AF3 RID: 10995
	// (get) Token: 0x060103C1 RID: 66497 RVA: 0x00228981 File Offset: 0x00226B81
	public int Count
	{
		get
		{
			return this.AllFilters.Length;
		}
	}

	// Token: 0x17002AF4 RID: 10996
	[CanBeNull]
	public GClass3940 this[EFilterType type]
	{
		get
		{
			GClass3942.Class3441 @class = new GClass3942.Class3441();
			@class.type = type;
			return this.AllFilters.FirstOrDefault(new Func<GClass3940, bool>(@class.method_0));
		}
	}

	// Token: 0x060103C3 RID: 66499 RVA: 0x0061D0C8 File Offset: 0x0061B2C8
	public GClass3942()
	{
		this.HorizontalFilters = new GClass1633();
		this.VerticalFilters = new GClass1633();
		this.HorizontalFilters.ItemAdded += this.method_0;
		this.VerticalFilters.ItemAdded += this.method_0;
		this.HorizontalFilters.ItemRemoved += this.method_1;
		this.VerticalFilters.ItemRemoved += this.method_1;
		this.HorizontalFilters.ItemsAdded += this.method_2;
		this.VerticalFilters.ItemsAdded += this.method_2;
		this.HorizontalFilters.ItemsRemoved += this.method_3;
		this.VerticalFilters.ItemsRemoved += this.method_3;
	}

	// Token: 0x060103C4 RID: 66500 RVA: 0x0022898B File Offset: 0x00226B8B
	[CanBeNull]
	public GClass3940 FirstOrDefault(Func<GClass3940, bool> search)
	{
		return this.AllFilters.FirstOrDefault(search);
	}

	// Token: 0x060103C5 RID: 66501 RVA: 0x00228999 File Offset: 0x00226B99
	public void method_0(GClass3940 filter)
	{
		Action<GClass3940> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(filter);
	}

	// Token: 0x060103C6 RID: 66502 RVA: 0x002289AC File Offset: 0x00226BAC
	public void method_1(GClass3940 filter)
	{
		Action<GClass3940> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(filter);
	}

	// Token: 0x060103C7 RID: 66503 RVA: 0x0061D1B4 File Offset: 0x0061B3B4
	public void method_2(IEnumerable<GClass3940> filters)
	{
		foreach (GClass3940 filter in filters)
		{
			this.method_0(filter);
		}
	}

	// Token: 0x060103C8 RID: 66504 RVA: 0x0061D200 File Offset: 0x0061B400
	public void method_3(IEnumerable<GClass3940> filters)
	{
		foreach (GClass3940 filter in filters)
		{
			this.method_1(filter);
		}
	}

	// Token: 0x060103C9 RID: 66505 RVA: 0x002289BF File Offset: 0x00226BBF
	public void AddFilter(GClass3940 filter)
	{
		this.Gclass1633_0 = ((this.HorizontalFilters.Count >= 2) ? this.VerticalFilters : this.HorizontalFilters);
		this.Gclass1633_0.Add(filter);
	}

	// Token: 0x060103CA RID: 66506 RVA: 0x0061D24C File Offset: 0x0061B44C
	public void RemoveFilter(EFilterType filterType, bool sendCallback)
	{
		GClass3940 gclass = this[filterType];
		if (gclass == null)
		{
			return;
		}
		this.RemoveFilter(gclass, sendCallback);
	}

	// Token: 0x060103CB RID: 66507 RVA: 0x0061D270 File Offset: 0x0061B470
	public void RemoveFilter(GClass3940 filter, bool sendCallback)
	{
		EFilterType[] array = filter.Type.RemoveOnCancelTypes();
		if (array.Length != 0)
		{
			foreach (GClass3940 filter2 in array.Select(new Func<EFilterType, GClass3940>(this.method_4)).Where(new Func<GClass3940, bool>(GClass3942.Class3440.class3440_0.method_0)))
			{
				this.RemoveFilter(filter2, false);
			}
		}
		bool flag = this.HorizontalFilters.Contains(filter);
		(flag ? this.HorizontalFilters : this.VerticalFilters).Remove(filter);
		filter.OnCancel(sendCallback);
		if (flag && this.VerticalFilters.Count > 0)
		{
			GClass3940 gclass = this.VerticalFilters.First<GClass3940>();
			this.VerticalFilters.Remove(gclass);
			this.HorizontalFilters.Add(gclass);
			return;
		}
	}

	// Token: 0x060103CC RID: 66508 RVA: 0x0061D368 File Offset: 0x0061B568
	public void Store()
	{
		this.List_0.Clear();
		foreach (GClass3940 item in this.AllFilters)
		{
			this.List_0.Add(item);
		}
	}

	// Token: 0x060103CD RID: 66509 RVA: 0x0061D3A8 File Offset: 0x0061B5A8
	public void Restore()
	{
		this.Clear();
		foreach (GClass3940 filter in this.List_0)
		{
			this.AddFilter(filter);
		}
		this.List_0.Clear();
	}

	// Token: 0x060103CE RID: 66510 RVA: 0x0061D410 File Offset: 0x0061B610
	public void Clear()
	{
		for (int i = this.AllFilters.Length - 1; i >= 0; i--)
		{
			this.RemoveFilter(this.AllFilters[i], false);
		}
	}

	// Token: 0x060103CF RID: 66511 RVA: 0x002289EF File Offset: 0x00226BEF
	public bool IsActive(EFilterType type)
	{
		return this[type] != null;
	}

	// Token: 0x060103D0 RID: 66512 RVA: 0x0061D444 File Offset: 0x0061B644
	[CompilerGenerated]
	public GClass3940 method_4(EFilterType item)
	{
		GClass3942.Class3442 @class = new GClass3942.Class3442();
		@class.item = item;
		return this.AllFilters.FirstOrDefault(new Func<GClass3940, bool>(@class.method_0));
	}

	// Token: 0x0400C770 RID: 51056
	[NonSerialized]
	public const int Int_0 = 2;

	// Token: 0x0400C771 RID: 51057
	[CompilerGenerated]
	private Action<GClass3940> action_0;

	// Token: 0x0400C772 RID: 51058
	[CompilerGenerated]
	private Action<GClass3940> action_1;

	// Token: 0x0400C773 RID: 51059
	[NonSerialized]
	public GClass1633 Gclass1633_0;

	// Token: 0x0400C774 RID: 51060
	[NonSerialized]
	public List<GClass3940> List_0 = new List<GClass3940>();

	// Token: 0x0400C775 RID: 51061
	[CompilerGenerated]
	[NonSerialized]
	public GClass1633 Gclass1633_1;

	// Token: 0x0400C776 RID: 51062
	[CompilerGenerated]
	[NonSerialized]
	public GClass1633 Gclass1633_2;

	// Token: 0x020037E9 RID: 14313
	[CompilerGenerated]
	[Serializable]
	public class Class3440
	{
		// Token: 0x06015654 RID: 87636 RVA: 0x00260CC2 File Offset: 0x0025EEC2
		public bool method_0(GClass3940 foundFilter)
		{
			return foundFilter != null;
		}

		// Token: 0x0401222C RID: 74284
		public static readonly GClass3942.Class3440 class3440_0 = new GClass3942.Class3440();

		// Token: 0x0401222D RID: 74285
		public static Func<GClass3940, bool> func_0;
	}

	// Token: 0x020037EA RID: 14314
	[CompilerGenerated]
	public class Class3441
	{
		// Token: 0x06015656 RID: 87638 RVA: 0x00260CD0 File Offset: 0x0025EED0
		public bool method_0(GClass3940 x)
		{
			return x.Type == this.type;
		}

		// Token: 0x0401222E RID: 74286
		public EFilterType type;
	}

	// Token: 0x020037EB RID: 14315
	[CompilerGenerated]
	public class Class3442
	{
		// Token: 0x06015658 RID: 87640 RVA: 0x00260CE8 File Offset: 0x0025EEE8
		public bool method_0(GClass3940 x)
		{
			return x.Type == this.item;
		}

		// Token: 0x0401222F RID: 74287
		public EFilterType item;
	}
}
