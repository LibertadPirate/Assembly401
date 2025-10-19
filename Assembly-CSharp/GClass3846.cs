using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using UnityEngine;

// Token: 0x02001F93 RID: 8083
public abstract class GClass3846 : GInterface493, GInterface492, IDisposable
{
	// Token: 0x14000412 RID: 1042
	// (add) Token: 0x0600F8FD RID: 63741 RVA: 0x005F2DF4 File Offset: 0x005F0FF4
	// (remove) Token: 0x0600F8FE RID: 63742 RVA: 0x005F2E2C File Offset: 0x005F102C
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

	// Token: 0x170029A1 RID: 10657
	// (get) Token: 0x0600F8FF RID: 63743 RVA: 0x002200D8 File Offset: 0x0021E2D8
	public static BackendConfigSettingsClass.GClass1728.GClass1730 GClass1730_0
	{
		get
		{
			return Singleton<BackendConfigSettingsClass>.Instance.Health.HealPrice;
		}
	}

	// Token: 0x170029A2 RID: 10658
	// (get) Token: 0x0600F900 RID: 63744 RVA: 0x002200E9 File Offset: 0x0021E2E9
	// (set) Token: 0x0600F901 RID: 63745 RVA: 0x002200F1 File Offset: 0x0021E2F1
	public string TreatmentName { get; set; }

	// Token: 0x170029A3 RID: 10659
	// (get) Token: 0x0600F902 RID: 63746 RVA: 0x002200FA File Offset: 0x0021E2FA
	// (set) Token: 0x0600F903 RID: 63747 RVA: 0x00220102 File Offset: 0x0021E302
	public float ValueToHeal { get; set; }

	// Token: 0x170029A4 RID: 10660
	// (get) Token: 0x0600F904 RID: 63748 RVA: 0x0022010B File Offset: 0x0021E30B
	// (set) Token: 0x0600F905 RID: 63749 RVA: 0x00220113 File Offset: 0x0021E313
	public float TreatmentCost { get; set; }

	// Token: 0x170029A5 RID: 10661
	// (get) Token: 0x0600F906 RID: 63750
	public abstract EHealthFactorType FactorType { get; }

	// Token: 0x170029A6 RID: 10662
	// (get) Token: 0x0600F907 RID: 63751
	public abstract float HealPrice { get; }

	// Token: 0x170029A7 RID: 10663
	// (get) Token: 0x0600F908 RID: 63752 RVA: 0x0022011C File Offset: 0x0021E31C
	public bool Active
	{
		get
		{
			return Math.Round((double)this.ValueToHeal) > 0.0;
		}
	}

	// Token: 0x0600F909 RID: 63753
	public abstract float GetValueToHeal();

	// Token: 0x0600F90A RID: 63754
	public abstract void Dispose();

	// Token: 0x0600F90B RID: 63755
	public abstract void Init();

	// Token: 0x0600F90C RID: 63756
	public abstract void Store(TreatmentDataClass treatmentData, out float cost);

	// Token: 0x0600F90D RID: 63757 RVA: 0x00220135 File Offset: 0x0021E335
	public void ApplyTreatment()
	{
		this.HealthControllerClass.ApplyTreatment(this);
	}

	// Token: 0x0600F90E RID: 63758 RVA: 0x005F2E64 File Offset: 0x005F1064
	public Action Subscribe(Action handler)
	{
		GClass3846.Class3192 @class = new GClass3846.Class3192();
		@class.gclass3846_0 = this;
		@class.handler = handler;
		this.Event_0 += @class.handler;
		return new Action(@class.method_0);
	}

	// Token: 0x0600F90F RID: 63759 RVA: 0x00220143 File Offset: 0x0021E343
	public void Unsubscribe(Action handler)
	{
		this.Event_0 -= handler;
	}

	// Token: 0x0600F910 RID: 63760 RVA: 0x005F2EA0 File Offset: 0x005F10A0
	public GInterface493 Clone(Profile profile, HealthControllerClass healthController, Profile.TraderInfo traderInfo)
	{
		ConstructorInfo constructor = base.GetType().GetConstructor(new Type[0]);
		GClass3846 gclass = ((constructor != null) ? constructor.Invoke(new object[0]) : null) as GClass3846;
		if (gclass == null)
		{
			return null;
		}
		gclass.method_1(profile, healthController, traderInfo);
		return gclass;
	}

	// Token: 0x0600F911 RID: 63761 RVA: 0x005F2EE8 File Offset: 0x005F10E8
	public void Update()
	{
		this.ValueToHeal = this.GetValueToHeal();
		float num = Mathf.Clamp(this.TraderInfo_0.CurrentLoyalty.HealPriceCoef / 100f, 0.05f, 10f);
		this.TreatmentCost = (GClass3846.GClass1730_0.IsFastHealFree(this.Profile_0) ? 0f : (this.ValueToHeal * this.HealPrice * num));
	}

	// Token: 0x0600F912 RID: 63762 RVA: 0x0022014C File Offset: 0x0021E34C
	public void method_0()
	{
		this.Update();
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600F913 RID: 63763 RVA: 0x005F2F58 File Offset: 0x005F1158
	public void method_1(Profile profile, HealthControllerClass healthController, Profile.TraderInfo traderInfo)
	{
		this.TreatmentName = this.FactorType.ToString();
		this.Profile_0 = profile;
		this.HealthControllerClass = healthController;
		this.TraderInfo_0 = traderInfo;
		this.Init();
		this.Update();
	}

	// Token: 0x0600F914 RID: 63764 RVA: 0x00220164 File Offset: 0x0021E364
	public GClass3846()
	{
	}

	// Token: 0x0400BEE1 RID: 48865
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x0400BEE2 RID: 48866
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400BEE3 RID: 48867
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400BEE4 RID: 48868
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400BEE5 RID: 48869
	[NonSerialized]
	public HealthControllerClass HealthControllerClass;

	// Token: 0x0400BEE6 RID: 48870
	[NonSerialized]
	public Profile Profile_0;

	// Token: 0x0400BEE7 RID: 48871
	[NonSerialized]
	public Profile.TraderInfo TraderInfo_0;

	// Token: 0x02003697 RID: 13975
	[CompilerGenerated]
	public class Class3192
	{
		// Token: 0x060151C6 RID: 86470 RVA: 0x0025D5BB File Offset: 0x0025B7BB
		public void method_0()
		{
			this.gclass3846_0.Unsubscribe(this.handler);
		}

		// Token: 0x04011DDB RID: 73179
		public GClass3846 gclass3846_0;

		// Token: 0x04011DDC RID: 73180
		public Action handler;
	}
}
