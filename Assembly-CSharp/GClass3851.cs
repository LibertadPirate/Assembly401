using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Diz.Binding;
using EFT;
using EFT.HealthSystem;
using EFT.UI;

// Token: 0x02001F98 RID: 8088
public class GClass3851 : IDisposable
{
	// Token: 0x170029B8 RID: 10680
	// (get) Token: 0x0600F944 RID: 63812 RVA: 0x00220366 File Offset: 0x0021E566
	public static IComparer<GClass3851> Comparer
	{
		get
		{
			return GClass3851.Class3194.Instance;
		}
	}

	// Token: 0x14000414 RID: 1044
	// (add) Token: 0x0600F945 RID: 63813 RVA: 0x005F33EC File Offset: 0x005F15EC
	// (remove) Token: 0x0600F946 RID: 63814 RVA: 0x005F3424 File Offset: 0x005F1624
	public event Action Event_0
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170029B9 RID: 10681
	// (get) Token: 0x0600F947 RID: 63815 RVA: 0x0022036D File Offset: 0x0021E56D
	// (set) Token: 0x0600F948 RID: 63816 RVA: 0x00220375 File Offset: 0x0021E575
	public HealthTreatmentView TreatmentView { get; set; }

	// Token: 0x170029BA RID: 10682
	// (get) Token: 0x0600F949 RID: 63817 RVA: 0x0022037E File Offset: 0x0021E57E
	public float CurrentTreatmentCost
	{
		get
		{
			return this.Ginterface492_0.TreatmentCost;
		}
	}

	// Token: 0x170029BB RID: 10683
	// (get) Token: 0x0600F94A RID: 63818 RVA: 0x0022038B File Offset: 0x0021E58B
	public bool Active
	{
		get
		{
			return this.Ginterface492_0.Active;
		}
	}

	// Token: 0x170029BC RID: 10684
	// (get) Token: 0x0600F94B RID: 63819 RVA: 0x00220398 File Offset: 0x0021E598
	public GInterface492 Observer
	{
		get
		{
			return this.Ginterface492_0;
		}
	}

	// Token: 0x170029BD RID: 10685
	// (get) Token: 0x0600F94C RID: 63820 RVA: 0x002203A0 File Offset: 0x0021E5A0
	// (set) Token: 0x0600F94D RID: 63821 RVA: 0x002203A8 File Offset: 0x0021E5A8
	public bool Selected
	{
		get
		{
			return this.Bool_0;
		}
		set
		{
			if (this.Bool_0 == value)
			{
				return;
			}
			this.Bool_0 = value;
			BindableEvent onSelect = this.OnSelect;
			if (onSelect == null)
			{
				return;
			}
			onSelect.Invoke();
		}
	}

	// Token: 0x170029BE RID: 10686
	// (get) Token: 0x0600F94E RID: 63822 RVA: 0x002203CB File Offset: 0x0021E5CB
	// (set) Token: 0x0600F94F RID: 63823 RVA: 0x002203D3 File Offset: 0x0021E5D3
	public HealthTreatmentView HealthTreatmentView_0
	{
		get
		{
			return this.HealthTreatmentView_0_1;
		}
		set
		{
			this.HealthTreatmentView_0_1 = value;
			this.HealthTreatmentView_0_1.OnSelect.Subscribe(new Action<bool>(this.method_2));
		}
	}

	// Token: 0x0600F950 RID: 63824 RVA: 0x005F345C File Offset: 0x005F165C
	public GClass3851(GClass3850 effectObserver, HealthTreatmentEffectView view)
	{
		GClass3851.Class3195 @class = new GClass3851.Class3195();
		@class.effectObserver = effectObserver;
		base..ctor();
		@class.gclass3851_0 = this;
		this.EhealthFactorType_0 = EHealthFactorType.Effect;
		this.Type_0 = @class.effectObserver.EffectType;
		this.method_0(@class.effectObserver, view);
		this.ShowViewAction = new Action<HealthControllerClass, Profile.TraderInfo, HealthTreatmentView>(@class.method_0);
	}

	// Token: 0x0600F951 RID: 63825 RVA: 0x005F34C8 File Offset: 0x005F16C8
	public GClass3851(GInterface493 factorObserver, HealthTreatmentFactorView view)
	{
		GClass3851.Class3196 @class = new GClass3851.Class3196();
		@class.factorObserver = factorObserver;
		base..ctor();
		@class.gclass3851_0 = this;
		this.EhealthFactorType_0 = @class.factorObserver.FactorType;
		this.method_0(@class.factorObserver, view);
		this.ShowViewAction = new Action<HealthControllerClass, Profile.TraderInfo, HealthTreatmentView>(@class.method_0);
	}

	// Token: 0x0600F952 RID: 63826 RVA: 0x002203F9 File Offset: 0x0021E5F9
	public void Store(TreatmentDataClass treatmentData, out float cost)
	{
		this.Ginterface492_0.Store(treatmentData, out cost);
	}

	// Token: 0x0600F953 RID: 63827 RVA: 0x00220408 File Offset: 0x0021E608
	public void Apply()
	{
		this.Ginterface492_0.ApplyTreatment();
	}

	// Token: 0x0600F954 RID: 63828 RVA: 0x005F352C File Offset: 0x005F172C
	public Action Subscribe(Action handler)
	{
		GClass3851.Class3197 @class = new GClass3851.Class3197();
		@class.gclass3851_0 = this;
		@class.handler = handler;
		this.Event_0 += @class.handler;
		return new Action(@class.method_0);
	}

	// Token: 0x0600F955 RID: 63829 RVA: 0x00220415 File Offset: 0x0021E615
	public void Unsubscribe(Action handler)
	{
		this.Event_0 -= handler;
	}

	// Token: 0x0600F956 RID: 63830 RVA: 0x0022041E File Offset: 0x0021E61E
	public void Select(bool selected)
	{
		if (this.Bool_0 != selected)
		{
			this.HealthTreatmentView_0.SetSelected(selected);
		}
	}

	// Token: 0x0600F957 RID: 63831 RVA: 0x00220435 File Offset: 0x0021E635
	public void Dispose()
	{
		this.Ginterface492_0.Unsubscribe(new Action(this.method_1));
		this.Ginterface492_0.Dispose();
	}

	// Token: 0x0600F958 RID: 63832 RVA: 0x00220459 File Offset: 0x0021E659
	public void method_0(GInterface492 effectObserver, HealthTreatmentView view)
	{
		this.TreatmentView = view;
		this.Ginterface492_0 = effectObserver;
		this.Ginterface492_0.Subscribe(new Action(this.method_1));
	}

	// Token: 0x0600F959 RID: 63833 RVA: 0x00220481 File Offset: 0x0021E681
	public void method_1()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600F95A RID: 63834 RVA: 0x00220493 File Offset: 0x0021E693
	[CompilerGenerated]
	public void method_2(bool selected)
	{
		this.Selected = selected;
	}

	// Token: 0x0400BEF2 RID: 48882
	[NonSerialized]
	public BindableEvent OnSelect = new BindableEvent();

	// Token: 0x0400BEF3 RID: 48883
	public readonly Action<HealthControllerClass, Profile.TraderInfo, HealthTreatmentView> ShowViewAction;

	// Token: 0x0400BEF4 RID: 48884
	[NonSerialized]
	public Type Type_0;

	// Token: 0x0400BEF5 RID: 48885
	[NonSerialized]
	public EHealthFactorType EhealthFactorType_0;

	// Token: 0x0400BEF6 RID: 48886
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x0400BEF7 RID: 48887
	[NonSerialized]
	public HealthTreatmentView HealthTreatmentView_0_1;

	// Token: 0x0400BEF8 RID: 48888
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400BEF9 RID: 48889
	[NonSerialized]
	public GInterface492 Ginterface492_0;

	// Token: 0x0400BEFA RID: 48890
	[CompilerGenerated]
	[NonSerialized]
	public HealthTreatmentView HealthTreatmentView_1;

	// Token: 0x02003699 RID: 13977
	public class Class3194 : IComparer<GClass3851>
	{
		// Token: 0x060151CA RID: 86474 RVA: 0x0070BC50 File Offset: 0x00709E50
		public int Compare(GClass3851 item1, GClass3851 item2)
		{
			if (item1 == null || item2 == null)
			{
				return -1;
			}
			int num = item1.EhealthFactorType_0 - item2.EhealthFactorType_0;
			if (num != 0)
			{
				return num / Math.Abs(num);
			}
			Type type_ = item1.Type_0;
			string strA = (type_ != null) ? type_.Name : null;
			Type type_2 = item2.Type_0;
			return string.CompareOrdinal(strA, (type_2 != null) ? type_2.Name : null);
		}

		// Token: 0x04011DDF RID: 73183
		public static readonly GClass3851.Class3194 Instance = new GClass3851.Class3194();
	}

	// Token: 0x0200369A RID: 13978
	[CompilerGenerated]
	public class Class3195
	{
		// Token: 0x060151CD RID: 86477 RVA: 0x0025D605 File Offset: 0x0025B805
		public void method_0(HealthControllerClass healthController, Profile.TraderInfo traderInfo, HealthTreatmentView viewInstance)
		{
			this.gclass3851_0.HealthTreatmentView_0 = viewInstance;
			((HealthTreatmentEffectView)this.gclass3851_0.HealthTreatmentView_0).Show(this.effectObserver);
		}

		// Token: 0x04011DE0 RID: 73184
		public GClass3851 gclass3851_0;

		// Token: 0x04011DE1 RID: 73185
		public GClass3850 effectObserver;
	}

	// Token: 0x0200369B RID: 13979
	[CompilerGenerated]
	public class Class3196
	{
		// Token: 0x060151CF RID: 86479 RVA: 0x0025D636 File Offset: 0x0025B836
		public void method_0(HealthControllerClass healthController, Profile.TraderInfo traderInfo, HealthTreatmentView viewInstance)
		{
			this.gclass3851_0.HealthTreatmentView_0 = viewInstance;
			((HealthTreatmentFactorView)this.gclass3851_0.HealthTreatmentView_0).Show(this.factorObserver);
		}

		// Token: 0x04011DE2 RID: 73186
		public GClass3851 gclass3851_0;

		// Token: 0x04011DE3 RID: 73187
		public GInterface493 factorObserver;
	}

	// Token: 0x0200369C RID: 13980
	[CompilerGenerated]
	public class Class3197
	{
		// Token: 0x060151D1 RID: 86481 RVA: 0x0025D667 File Offset: 0x0025B867
		public void method_0()
		{
			this.gclass3851_0.Unsubscribe(this.handler);
		}

		// Token: 0x04011DE4 RID: 73188
		public GClass3851 gclass3851_0;

		// Token: 0x04011DE5 RID: 73189
		public Action handler;
	}
}
