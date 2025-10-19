using System;
using System.Collections.Generic;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x020019CC RID: 6604
public class MedsTemplateClass : ItemTemplate, IHealthEffect, GInterface392, IMedkitResource
{
	// Token: 0x170021BA RID: 8634
	// (get) Token: 0x0600CACE RID: 51918 RVA: 0x001FDE50 File Offset: 0x001FC050
	public float UseTime
	{
		get
		{
			return this.UseTime;
		}
	}

	// Token: 0x170021BB RID: 8635
	// (get) Token: 0x0600CACF RID: 51919 RVA: 0x001FDE58 File Offset: 0x001FC058
	public KeyValuePair<EBodyPart, float>[] BodyPartTimeMults
	{
		get
		{
			return this.BodyPartTimeMults;
		}
	}

	// Token: 0x170021BC RID: 8636
	// (get) Token: 0x0600CAD0 RID: 51920 RVA: 0x001FDE60 File Offset: 0x001FC060
	public Dictionary<EHealthFactorType, GClass1444> HealthEffects
	{
		get
		{
			return this.HealthEffects;
		}
	}

	// Token: 0x170021BD RID: 8637
	// (get) Token: 0x0600CAD1 RID: 51921 RVA: 0x001FDE68 File Offset: 0x001FC068
	public Dictionary<EDamageEffectType, GClass1443> DamageEffects
	{
		get
		{
			return this.DamageEffects;
		}
	}

	// Token: 0x170021BE RID: 8638
	// (get) Token: 0x0600CAD2 RID: 51922 RVA: 0x001FDE70 File Offset: 0x001FC070
	public string StimulatorBuffs
	{
		get
		{
			return this.StimulatorBuffs;
		}
	}

	// Token: 0x170021BF RID: 8639
	// (get) Token: 0x0600CAD3 RID: 51923 RVA: 0x001FDE78 File Offset: 0x001FC078
	public int MaxHpResource
	{
		get
		{
			return this.MaxHpResource;
		}
	}

	// Token: 0x170021C0 RID: 8640
	// (get) Token: 0x0600CAD4 RID: 51924 RVA: 0x001FDE80 File Offset: 0x001FC080
	public float HpResourceRate
	{
		get
		{
			return this.HpResourceRate;
		}
	}

	// Token: 0x170021C1 RID: 8641
	// (get) Token: 0x0600CAD5 RID: 51925 RVA: 0x001FDE88 File Offset: 0x001FC088
	public EBodyPart[] BodyPartPriority
	{
		get
		{
			return this.BodyPartPriority;
		}
	}

	// Token: 0x04009E7F RID: 40575
	[JsonProperty("medUseTime")]
	public float UseTime;

	// Token: 0x04009E80 RID: 40576
	[JsonProperty("bodyPartTimeMults")]
	public KeyValuePair<EBodyPart, float>[] BodyPartTimeMults;

	// Token: 0x04009E81 RID: 40577
	[JsonProperty("effects_health")]
	public Dictionary<EHealthFactorType, GClass1444> HealthEffects;

	// Token: 0x04009E82 RID: 40578
	[JsonProperty("effects_damage")]
	public Dictionary<EDamageEffectType, GClass1443> DamageEffects;

	// Token: 0x04009E83 RID: 40579
	public string StimulatorBuffs;

	// Token: 0x04009E84 RID: 40580
	[JsonProperty("MaxHpResource")]
	public int MaxHpResource;

	// Token: 0x04009E85 RID: 40581
	[JsonProperty("hpResourceRate")]
	public float HpResourceRate;

	// Token: 0x04009E86 RID: 40582
	[JsonProperty("bodyPartPriority")]
	public EBodyPart[] BodyPartPriority;
}
