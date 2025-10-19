using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Counters;
using EFT.HealthSystem;
using EFT.InventoryLogic;

// Token: 0x020011E2 RID: 4578
public abstract class GClass2266
{
	// Token: 0x170015DF RID: 5599
	// (get) Token: 0x06008FB8 RID: 36792 RVA: 0x001D8416 File Offset: 0x001D6616
	// (set) Token: 0x06008FB9 RID: 36793 RVA: 0x001D841E File Offset: 0x001D661E
	public BackendConfigSettingsClass.GClass1720 GClass1720_0 { get; set; }

	// Token: 0x170015E0 RID: 5600
	// (get) Token: 0x06008FBA RID: 36794 RVA: 0x001D8427 File Offset: 0x001D6627
	// (set) Token: 0x06008FBB RID: 36795 RVA: 0x001D842F File Offset: 0x001D662F
	public Profile Profile_0 { get; set; }

	// Token: 0x170015E1 RID: 5601
	// (get) Token: 0x06008FBC RID: 36796 RVA: 0x001D8438 File Offset: 0x001D6638
	// (set) Token: 0x06008FBD RID: 36797 RVA: 0x001D8440 File Offset: 0x001D6640
	public IHealthController IHealthController_0 { get; set; }

	// Token: 0x06008FBE RID: 36798 RVA: 0x001D8449 File Offset: 0x001D6649
	public void Init(Profile profile, IHealthController healthController)
	{
		this.GClass1720_0 = Singleton<BackendConfigSettingsClass>.Instance.Experience;
		this.Profile_0 = profile;
		this.IHealthController_0 = healthController;
	}

	// Token: 0x06008FBF RID: 36799 RVA: 0x004AC4A0 File Offset: 0x004AA6A0
	public virtual void BeginStatisticsSession()
	{
		ProfileStats eftStats = this.Profile_0.EftStats;
		if (eftStats.SessionCounters == null)
		{
			eftStats.SessionCounters = new SessionCountersClass(new GClass2219());
		}
		int num;
		if (!TransitControllerAbstractClass.IsTransit(this.Profile_0.Id, out num))
		{
			eftStats.SessionCounters.Clear();
			eftStats.DamageHistory.Clear();
			this.StartDamageHistory();
		}
		else
		{
			this.Gclass2198_0 = eftStats.DamageHistory;
		}
		this.Float_0 = 0f;
		this.Float_1 = 0f;
		this.Float_2 = 0f;
		this.IHealthController_0.HealthChangedEvent += this.OnHealthChanged;
		this.IHealthController_0.EnergyChangedEvent += this.method_2;
		this.IHealthController_0.HydrationChangedEvent += this.method_4;
		this.IHealthController_0.HealerDoneEvent += this.method_6;
		this.IHealthController_0.BodyPartRestoredEvent += this.OnBodyPartRestored;
		this.IHealthController_0.BodyPartDestroyedEvent += this.method_8;
		this.IHealthController_0.EffectStartedEvent += this.method_9;
		this.IHealthController_0.EffectRemovedEvent += this.method_10;
		this.IHealthController_0.ApplyDamageEvent += this.method_7;
		this.IHealthController_0.DiedEvent += this.OnPlayerDied;
	}

	// Token: 0x06008FC0 RID: 36800 RVA: 0x004AC61C File Offset: 0x004AA81C
	public virtual void StartDamageHistory()
	{
		this.Gclass2198_0 = this.Profile_0.EftStats.DamageHistory;
		this.Gclass2198_0.BodyParts.Clear();
		foreach (EBodyPart ebodyPart in GClass3058.RealBodyParts)
		{
			List<GClass2200> list = new List<GClass2200>();
			this.Gclass2198_0.BodyParts.Add(ebodyPart, list);
			ValueStruct bodyPartHealth = this.IHealthController_0.GetBodyPartHealth(ebodyPart, false);
			if (!bodyPartHealth.AtMaximum)
			{
				list.Add(new GClass2200(EDamageType.Undefined, bodyPartHealth.Maximum - bodyPartHealth.Current, null, false, null));
			}
		}
	}

	// Token: 0x06008FC1 RID: 36801 RVA: 0x004AC6DC File Offset: 0x004AA8DC
	public void method_0()
	{
		this.ConsumeExperience();
		this.IHealthController_0.HealthChangedEvent -= this.OnHealthChanged;
		this.IHealthController_0.EnergyChangedEvent -= this.method_2;
		this.IHealthController_0.HydrationChangedEvent -= this.method_4;
		this.IHealthController_0.HealerDoneEvent -= this.method_6;
		this.IHealthController_0.BodyPartRestoredEvent -= this.OnBodyPartRestored;
		this.IHealthController_0.BodyPartDestroyedEvent -= this.method_8;
		this.IHealthController_0.EffectStartedEvent -= this.method_9;
		this.IHealthController_0.EffectRemovedEvent -= this.method_10;
		this.IHealthController_0.ApplyDamageEvent -= this.method_7;
		this.IHealthController_0.DiedEvent -= this.OnPlayerDied;
		this.Gclass2198_0 = null;
	}

	// Token: 0x06008FC2 RID: 36802 RVA: 0x001D8469 File Offset: 0x001D6669
	public virtual void OnPlayerDied(EDamageType damageType)
	{
		this.Gclass2198_0.LethalDamagePart = this.EbodyPart_0;
		this.Gclass2198_0.LethalDamage = this.Gclass2200_0;
	}

	// Token: 0x06008FC3 RID: 36803 RVA: 0x004AC7E0 File Offset: 0x004AA9E0
	public virtual void OnBodyPartRestored(EBodyPart bodyPart, ValueStruct oldHealth)
	{
		ValueStruct bodyPartHealth = this.IHealthController_0.GetBodyPartHealth(bodyPart, false);
		this.RemoveOldDamage(bodyPart, bodyPartHealth.Current);
	}

	// Token: 0x06008FC4 RID: 36804 RVA: 0x004AC808 File Offset: 0x004AAA08
	public virtual void OnHealthChanged(EBodyPart bodyPart, float diff, DamageInfoStruct damageInfo)
	{
		if (diff.Positive())
		{
			this.Float_0 += diff;
			if (this.IsRestoreHealsByHealing(damageInfo))
			{
				this.Profile_0.EftStats.SessionCounters.AddFloat(diff, SessionCounterTypesAbstractClass.Heal);
				float num = this.GClass1720_0.Heal.ExpForHeal * diff;
				this.ExperienceGained(num);
				this.ShowHealingNotification(num);
			}
			this.RemoveOldDamage(bodyPart, diff);
			return;
		}
		if (diff.Negative())
		{
			float num2 = Math.Abs(diff);
			this.LogDamage(bodyPart, num2, damageInfo);
			this.Profile_0.EftStats.SessionCounters.AddFloat(num2, new object[]
			{
				CounterTag.BodyPartDamage,
				bodyPart
			});
		}
	}

	// Token: 0x06008FC5 RID: 36805 RVA: 0x001D848D File Offset: 0x001D668D
	public virtual bool IsRestoreHealsByHealing(DamageInfoStruct damageInfo)
	{
		return true;
	}

	// Token: 0x06008FC6 RID: 36806 RVA: 0x001D8490 File Offset: 0x001D6690
	public virtual void ExperienceGained(float experience)
	{
	}

	// Token: 0x06008FC7 RID: 36807 RVA: 0x004AC8C0 File Offset: 0x004AAAC0
	public virtual void LogDamage(EBodyPart bodyPart, float damage, DamageInfoStruct damageInfo)
	{
		GClass2200 gclass = new GClass2200(damageInfo.DamageType, damage, damageInfo.OverDamageFrom, damageInfo.Blunt, damageInfo.SourceId);
		List<GClass2200> list = this.Gclass2198_0.BodyParts[bodyPart];
		GClass2200 gclass2 = null;
		int i = list.Count - 1;
		while (i >= 0)
		{
			gclass2 = list[i];
			if (!gclass2.IsEqual(gclass, false))
			{
				if (!gclass2.Type.IsWeaponInduced())
				{
					gclass2 = null;
					i--;
					continue;
				}
				gclass2 = null;
			}
			else
			{
				list.Remove(gclass2);
			}
			IL_76:
			if (gclass2 != null)
			{
				gclass2.Add(gclass);
			}
			list.Add(gclass2 ?? gclass);
			return;
		}
		goto IL_76;
	}

	// Token: 0x06008FC8 RID: 36808 RVA: 0x004AC95C File Offset: 0x004AAB5C
	public virtual void RemoveOldDamage(EBodyPart bodyPart, float healthDiff)
	{
		List<GClass2200> list;
		if (!this.Gclass2198_0.BodyParts.TryGetValue(bodyPart, out list))
		{
			return;
		}
		while (healthDiff.Positive() && list.Count > 0)
		{
			GClass2200 gclass = list[0];
			if (healthDiff >= gclass.Amount)
			{
				healthDiff -= gclass.Amount;
				list.Remove(gclass);
			}
			else
			{
				gclass.Remove(healthDiff);
				healthDiff = 0f;
			}
		}
	}

	// Token: 0x06008FC9 RID: 36809 RVA: 0x001D8492 File Offset: 0x001D6692
	public void ConsumeExperience()
	{
		this.method_1();
		this.method_3();
		this.method_5();
	}

	// Token: 0x06008FCA RID: 36810 RVA: 0x004AC9C8 File Offset: 0x004AABC8
	public void method_1()
	{
		if (this.Float_0 <= 0f)
		{
			return;
		}
		int value = (int)(this.GClass1720_0.Heal.ExpForHeal * this.Float_0);
		this.Profile_0.EftStats.SessionCounters.AddInt(value, SessionCounterTypesAbstractClass.ExpHeal);
		this.Float_0 = 0f;
	}

	// Token: 0x06008FCB RID: 36811 RVA: 0x001D84A6 File Offset: 0x001D66A6
	public void method_2(float diff)
	{
		if (diff > 0f)
		{
			this.Float_1 += diff;
		}
	}

	// Token: 0x06008FCC RID: 36812 RVA: 0x004ACA24 File Offset: 0x004AAC24
	public void method_3()
	{
		if (this.Float_1 <= 0f)
		{
			return;
		}
		int value = (int)(this.GClass1720_0.Heal.ExpForEnergy * this.Float_1);
		this.Profile_0.EftStats.SessionCounters.AddInt(value, SessionCounterTypesAbstractClass.ExpEnergy);
		this.Float_1 = 0f;
	}

	// Token: 0x06008FCD RID: 36813 RVA: 0x001D84BE File Offset: 0x001D66BE
	public void method_4(float diff)
	{
		if (diff > 0f)
		{
			this.Float_2 += diff;
		}
	}

	// Token: 0x06008FCE RID: 36814 RVA: 0x004ACA80 File Offset: 0x004AAC80
	public void method_5()
	{
		if (this.Float_2 <= 0f)
		{
			return;
		}
		int value = (int)(this.GClass1720_0.Heal.ExpForHydration * this.Float_2);
		this.Profile_0.EftStats.SessionCounters.AddInt(value, SessionCounterTypesAbstractClass.ExpHydration);
		this.Float_2 = 0f;
	}

	// Token: 0x06008FCF RID: 36815 RVA: 0x004ACADC File Offset: 0x004AACDC
	public void method_6(IEffect effect)
	{
		int num = 0;
		GInterface326 ginterface = effect as GInterface326;
		if (ginterface != null)
		{
			num = ginterface.HealExperience;
		}
		if (num <= 0)
		{
			return;
		}
		this.ExperienceGained((float)num);
		this.Profile_0.EftStats.SessionCounters.AddInt(num, SessionCounterTypesAbstractClass.ExpHeal);
		this.ShowStatNotification(LocalizationKey.StatsTreatment, LocalizationKey.StatsHealed, num);
	}

	// Token: 0x06008FD0 RID: 36816 RVA: 0x004ACB30 File Offset: 0x004AAD30
	public void method_7(EBodyPart bodyPart, float damage, DamageInfoStruct damageInfo)
	{
		EDamageType damageType = damageInfo.DamageType;
		if (damageType.IsBleeding())
		{
			this.Profile_0.EftStats.SessionCounters.AddFloat(damage, SessionCounterTypesAbstractClass.BloodLoss);
		}
		if (damageType.IsWeaponInduced())
		{
			this.Profile_0.EftStats.SessionCounters.AddFloat(damage, SessionCounterTypesAbstractClass.CombatDamage);
		}
		this.EbodyPart_0 = bodyPart;
		this.Gclass2200_0 = new GClass2200(damageType, damage, null, damageInfo.Blunt, damageInfo.SourceId);
	}

	// Token: 0x06008FD1 RID: 36817 RVA: 0x001D84D6 File Offset: 0x001D66D6
	public void method_8(EBodyPart bodyPart, EDamageType damageType)
	{
		this.Profile_0.EftStats.SessionCounters.AddInt(1, SessionCounterTypesAbstractClass.BodyPartsDestroyed);
	}

	// Token: 0x06008FD2 RID: 36818 RVA: 0x004ACBB4 File Offset: 0x004AADB4
	public void method_9(IEffect effect)
	{
		if (effect is GInterface342)
		{
			this.Profile_0.EftStats.SessionCounters.AddInt(1, SessionCounterTypesAbstractClass.Fractures);
			return;
		}
		if (effect is GInterface352)
		{
			this.Profile_0.EftStats.SessionCounters.AddInt(1, SessionCounterTypesAbstractClass.Contusions);
			return;
		}
		if (effect is GInterface343)
		{
			this.Profile_0.EftStats.SessionCounters.AddInt(1, SessionCounterTypesAbstractClass.Dehydrations);
			return;
		}
		if (effect is GInterface344)
		{
			this.Profile_0.EftStats.SessionCounters.AddInt(1, SessionCounterTypesAbstractClass.Exhaustions);
		}
	}

	// Token: 0x06008FD3 RID: 36819 RVA: 0x004ACC50 File Offset: 0x004AAE50
	public void method_10(IEffect effect)
	{
		GInterface376 ginterface = effect as GInterface376;
		if (ginterface == null)
		{
			return;
		}
		Item medItem = ginterface.MedItem;
		MedsItemClass medsItemClass = medItem as MedsItemClass;
		if (medsItemClass == null)
		{
			FoodItemClass foodItemClass = medItem as FoodItemClass;
			if (foodItemClass == null)
			{
				DrinkItemClass drinkItemClass = medItem as DrinkItemClass;
				if (drinkItemClass == null)
				{
					return;
				}
				if (drinkItemClass.FoodDrinkComponent != null && drinkItemClass.FoodDrinkComponent.HpPercent <= 0f)
				{
					this.Profile_0.EftStats.SessionCounters.AddInt(1, SessionCounterTypesAbstractClass.UsedDrinks);
					return;
				}
			}
			else if (foodItemClass.FoodDrinkComponent != null && foodItemClass.FoodDrinkComponent.HpPercent <= 0f)
			{
				this.Profile_0.EftStats.SessionCounters.AddInt(1, SessionCounterTypesAbstractClass.UsedFoods);
				return;
			}
		}
		else if (medsItemClass.MedKitComponent != null && medsItemClass.MedKitComponent.HpResource <= 0f)
		{
			this.Profile_0.EftStats.SessionCounters.AddInt(1, SessionCounterTypesAbstractClass.Medicines);
			return;
		}
	}

	// Token: 0x06008FD4 RID: 36820 RVA: 0x001D84F3 File Offset: 0x001D66F3
	public virtual void ShowHealingNotification(float exp)
	{
		this.Float_3 += exp;
	}

	// Token: 0x06008FD5 RID: 36821
	public abstract void ShowStatNotification(LocalizationKey localizationKey1, LocalizationKey localizationKey2, int value);

	// Token: 0x06008FD6 RID: 36822 RVA: 0x001D8503 File Offset: 0x001D6703
	public GClass2266()
	{
	}

	// Token: 0x040078D0 RID: 30928
	[NonSerialized]
	public float Float_0;

	// Token: 0x040078D1 RID: 30929
	[NonSerialized]
	public float Float_1;

	// Token: 0x040078D2 RID: 30930
	[NonSerialized]
	public float Float_2;

	// Token: 0x040078D3 RID: 30931
	[NonSerialized]
	public GClass2200 Gclass2200_0;

	// Token: 0x040078D4 RID: 30932
	[NonSerialized]
	public EBodyPart EbodyPart_0;

	// Token: 0x040078D5 RID: 30933
	[NonSerialized]
	public GClass2198 Gclass2198_0;

	// Token: 0x040078D6 RID: 30934
	[NonSerialized]
	public float Float_3;

	// Token: 0x040078D7 RID: 30935
	[CompilerGenerated]
	[NonSerialized]
	public BackendConfigSettingsClass.GClass1720 Gclass1720_0;

	// Token: 0x040078D8 RID: 30936
	[CompilerGenerated]
	[NonSerialized]
	public Profile Profile_0_1;

	// Token: 0x040078D9 RID: 30937
	[CompilerGenerated]
	[NonSerialized]
	public IHealthController IhealthController_0;
}
