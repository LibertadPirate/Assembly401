using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using UnityEngine;

// Token: 0x02001F97 RID: 8087
public class GClass3850 : GInterface492, IDisposable
{
	// Token: 0x170029AE RID: 10670
	// (get) Token: 0x0600F92D RID: 63789 RVA: 0x00220296 File Offset: 0x0021E496
	public static BackendConfigSettingsClass.GClass1728.GClass1730 GClass1730_0
	{
		get
		{
			return Singleton<BackendConfigSettingsClass>.Instance.Health.HealPrice;
		}
	}

	// Token: 0x170029AF RID: 10671
	// (get) Token: 0x0600F92E RID: 63790 RVA: 0x002202A7 File Offset: 0x0021E4A7
	public EHealthFactorType FactorType
	{
		get
		{
			return EHealthFactorType.Effect;
		}
	}

	// Token: 0x170029B0 RID: 10672
	// (get) Token: 0x0600F92F RID: 63791 RVA: 0x002202AB File Offset: 0x0021E4AB
	public Type EffectType { get; }

	// Token: 0x170029B1 RID: 10673
	// (get) Token: 0x0600F930 RID: 63792 RVA: 0x002202B3 File Offset: 0x0021E4B3
	public string TreatmentName { get; }

	// Token: 0x170029B2 RID: 10674
	// (get) Token: 0x0600F931 RID: 63793 RVA: 0x002202BB File Offset: 0x0021E4BB
	// (set) Token: 0x0600F932 RID: 63794 RVA: 0x002202C3 File Offset: 0x0021E4C3
	public float TreatmentCost { get; set; }

	// Token: 0x170029B3 RID: 10675
	// (get) Token: 0x0600F933 RID: 63795 RVA: 0x002202CC File Offset: 0x0021E4CC
	// (set) Token: 0x0600F934 RID: 63796 RVA: 0x002202D4 File Offset: 0x0021E4D4
	public List<GInterface327> Effects { get; set; }

	// Token: 0x170029B4 RID: 10676
	// (get) Token: 0x0600F935 RID: 63797 RVA: 0x002202DD File Offset: 0x0021E4DD
	public Profile.TraderInfo TraderInfo_0 { get; }

	// Token: 0x170029B5 RID: 10677
	// (get) Token: 0x0600F936 RID: 63798 RVA: 0x002202E5 File Offset: 0x0021E4E5
	public Profile Profile_0 { get; }

	// Token: 0x170029B6 RID: 10678
	// (get) Token: 0x0600F937 RID: 63799 RVA: 0x002202ED File Offset: 0x0021E4ED
	public HealthControllerClass HealthControllerClass { get; }

	// Token: 0x170029B7 RID: 10679
	// (get) Token: 0x0600F938 RID: 63800 RVA: 0x002202F5 File Offset: 0x0021E4F5
	public bool Active
	{
		get
		{
			return this.Effects.Any<GInterface327>();
		}
	}

	// Token: 0x14000413 RID: 1043
	// (add) Token: 0x0600F939 RID: 63801 RVA: 0x005F3100 File Offset: 0x005F1300
	// (remove) Token: 0x0600F93A RID: 63802 RVA: 0x005F3138 File Offset: 0x005F1338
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

	// Token: 0x0600F93B RID: 63803 RVA: 0x005F3170 File Offset: 0x005F1370
	public GClass3850(Type effectType, Profile profile, HealthControllerClass healthController, Profile.TraderInfo traderInfo)
	{
		this.EffectType = effectType;
		this.TreatmentName = this.EffectType.Name;
		this.TraderInfo_0 = traderInfo;
		this.Profile_0 = profile;
		this.HealthControllerClass = healthController;
		this.HealthControllerClass.EffectRemovedEvent += this.method_0;
		this.HealthControllerClass.EffectStartedEvent += this.method_0;
		this.HealthControllerClass.EffectResidualEvent += this.method_0;
		this.Update();
	}

	// Token: 0x0600F93C RID: 63804 RVA: 0x005F31FC File Offset: 0x005F13FC
	public void Store(TreatmentDataClass treatmentData, out float cost)
	{
		foreach (GInterface327 ginterface in this.Effects)
		{
			GClass3052 gclass = treatmentData.BodyParts[ginterface.BodyPart];
			if (gclass.Effects == null)
			{
				gclass.Effects = new List<string>();
			}
			gclass.Effects.Add(ginterface.GetType().Name);
		}
		cost = this.TreatmentCost;
	}

	// Token: 0x0600F93D RID: 63805 RVA: 0x00220302 File Offset: 0x0021E502
	public void ApplyTreatment()
	{
		this.HealthControllerClass.ApplyTreatment(this);
	}

	// Token: 0x0600F93E RID: 63806 RVA: 0x005F328C File Offset: 0x005F148C
	public Action Subscribe(Action handler)
	{
		GClass3850.Class3193 @class = new GClass3850.Class3193();
		@class.gclass3850_0 = this;
		@class.handler = handler;
		this.Event_0 += @class.handler;
		return new Action(@class.method_0);
	}

	// Token: 0x0600F93F RID: 63807 RVA: 0x00220310 File Offset: 0x0021E510
	public void Unsubscribe(Action handler)
	{
		this.Event_0 -= handler;
	}

	// Token: 0x0600F940 RID: 63808 RVA: 0x005F32C8 File Offset: 0x005F14C8
	public void Dispose()
	{
		this.HealthControllerClass.EffectRemovedEvent -= this.method_0;
		this.HealthControllerClass.EffectStartedEvent -= this.method_0;
		this.HealthControllerClass.EffectResidualEvent -= this.method_0;
	}

	// Token: 0x0600F941 RID: 63809 RVA: 0x00220319 File Offset: 0x0021E519
	public void method_0(IEffect effect)
	{
		if (!this.method_1(effect))
		{
			return;
		}
		this.Update();
	}

	// Token: 0x0600F942 RID: 63810 RVA: 0x005F331C File Offset: 0x005F151C
	public void Update()
	{
		this.Effects = this.HealthControllerClass.FindActiveEffects<GInterface327>(EBodyPart.Common).Where(new Func<GInterface327, bool>(this.method_1)).ToList<GInterface327>();
		if (this.Float_1.IsZero())
		{
			GInterface327 ginterface = this.Effects.FirstOrDefault<GInterface327>();
			this.Float_1 = ((ginterface != null) ? ginterface.RemovePrice : 0f);
		}
		float num = Mathf.Clamp(this.TraderInfo_0.CurrentLoyalty.HealPriceCoef / 100f, 0.05f, 10f);
		this.TreatmentCost = (GClass3850.GClass1730_0.IsFastHealFree(this.Profile_0) ? 0f : ((float)this.Effects.Count * this.Float_1 * num));
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600F943 RID: 63811 RVA: 0x0022032B File Offset: 0x0021E52B
	public bool method_1(IEffect effect)
	{
		return effect.GetType() == this.EffectType || effect.Type == this.EffectType || effect.Type.IsSubclassOf(this.EffectType);
	}

	// Token: 0x0400BEE9 RID: 48873
	[CompilerGenerated]
	[NonSerialized]
	public Type Type_0;

	// Token: 0x0400BEEA RID: 48874
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400BEEB RID: 48875
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400BEEC RID: 48876
	[CompilerGenerated]
	[NonSerialized]
	public List<GInterface327> List_0;

	// Token: 0x0400BEED RID: 48877
	[CompilerGenerated]
	[NonSerialized]
	public Profile.TraderInfo TraderInfo_0_1;

	// Token: 0x0400BEEE RID: 48878
	[CompilerGenerated]
	[NonSerialized]
	public Profile Profile_0_1;

	// Token: 0x0400BEEF RID: 48879
	[CompilerGenerated]
	[NonSerialized]
	public HealthControllerClass HealthControllerClass_1;

	// Token: 0x0400BEF0 RID: 48880
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400BEF1 RID: 48881
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x02003698 RID: 13976
	[CompilerGenerated]
	public class Class3193
	{
		// Token: 0x060151C8 RID: 86472 RVA: 0x0025D5D6 File Offset: 0x0025B7D6
		public void method_0()
		{
			this.gclass3850_0.Unsubscribe(this.handler);
		}

		// Token: 0x04011DDD RID: 73181
		public GClass3850 gclass3850_0;

		// Token: 0x04011DDE RID: 73182
		public Action handler;
	}
}
