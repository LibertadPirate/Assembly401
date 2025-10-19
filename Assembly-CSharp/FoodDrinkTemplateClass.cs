using System;
using System.Collections.Generic;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001990 RID: 6544
public class FoodDrinkTemplateClass : ItemTemplate, GInterface390, IHealthEffect, GInterface392
{
	// Token: 0x1700210F RID: 8463
	// (get) Token: 0x0600C981 RID: 51585 RVA: 0x001FD07C File Offset: 0x001FB27C
	public float MaxResource
	{
		get
		{
			return this.MaxResource;
		}
	}

	// Token: 0x17002110 RID: 8464
	// (get) Token: 0x0600C982 RID: 51586 RVA: 0x001FD084 File Offset: 0x001FB284
	public float UseTime
	{
		get
		{
			return (float)this.UseTime;
		}
	}

	// Token: 0x17002111 RID: 8465
	// (get) Token: 0x0600C983 RID: 51587 RVA: 0x001FD08D File Offset: 0x001FB28D
	public KeyValuePair<EBodyPart, float>[] BodyPartTimeMults
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17002112 RID: 8466
	// (get) Token: 0x0600C984 RID: 51588 RVA: 0x001FD090 File Offset: 0x001FB290
	public Dictionary<EHealthFactorType, GClass1444> HealthEffects
	{
		get
		{
			return this.HealthEffects;
		}
	}

	// Token: 0x17002113 RID: 8467
	// (get) Token: 0x0600C985 RID: 51589 RVA: 0x001FD098 File Offset: 0x001FB298
	public Dictionary<EDamageEffectType, GClass1443> DamageEffects
	{
		get
		{
			return this.DamageEffects;
		}
	}

	// Token: 0x17002114 RID: 8468
	// (get) Token: 0x0600C986 RID: 51590 RVA: 0x001FD0A0 File Offset: 0x001FB2A0
	public string StimulatorBuffs
	{
		get
		{
			return this.StimulatorBuffs;
		}
	}

	// Token: 0x04009DAD RID: 40365
	public float MaxResource;

	// Token: 0x04009DAE RID: 40366
	[JsonProperty("foodUseTime")]
	public int UseTime;

	// Token: 0x04009DAF RID: 40367
	[JsonProperty("effects_health")]
	public Dictionary<EHealthFactorType, GClass1444> HealthEffects;

	// Token: 0x04009DB0 RID: 40368
	[JsonProperty("effects_damage")]
	public Dictionary<EDamageEffectType, GClass1443> DamageEffects;

	// Token: 0x04009DB1 RID: 40369
	public string StimulatorBuffs;
}
