using System;

// Token: 0x0200210D RID: 8461
public class GClass3987 : GInterface510
{
	// Token: 0x06010894 RID: 67732 RVA: 0x0022C249 File Offset: 0x0022A449
	public void Initialize(GInterface510 settings)
	{
		this.method_0(settings.ComputableUnitSettings);
		this.method_1(settings.PhysicalSettings);
		this.method_2(settings.VisualSettings);
		this.method_3(settings.BackBlastSettings);
	}

	// Token: 0x17002BB3 RID: 11187
	// (get) Token: 0x06010895 RID: 67733 RVA: 0x0022C27B File Offset: 0x0022A47B
	public GInterface509 ComputableUnitSettings
	{
		get
		{
			return this.Gclass3986_0;
		}
	}

	// Token: 0x17002BB4 RID: 11188
	// (get) Token: 0x06010896 RID: 67734 RVA: 0x0022C283 File Offset: 0x0022A483
	public GInterface511 PhysicalSettings
	{
		get
		{
			return this.Gclass3988_0;
		}
	}

	// Token: 0x17002BB5 RID: 11189
	// (get) Token: 0x06010897 RID: 67735 RVA: 0x0022C28B File Offset: 0x0022A48B
	public GInterface512 VisualSettings
	{
		get
		{
			return this.Gclass3989_0;
		}
	}

	// Token: 0x17002BB6 RID: 11190
	// (get) Token: 0x06010898 RID: 67736 RVA: 0x0022C293 File Offset: 0x0022A493
	public GInterface508 BackBlastSettings
	{
		get
		{
			return this.Gclass3985_0;
		}
	}

	// Token: 0x06010899 RID: 67737 RVA: 0x0022C29B File Offset: 0x0022A49B
	public void method_0(GInterface509 settings)
	{
		this.Gclass3986_0 = new GClass3986();
		this.Gclass3986_0.Size = settings.Size;
		this.Gclass3986_0.Type = settings.Type;
		this.Gclass3986_0.UnitDamage = settings.UnitDamage;
	}

	// Token: 0x0601089A RID: 67738 RVA: 0x00630B30 File Offset: 0x0062ED30
	public void method_1(GInterface511 settings)
	{
		this.Gclass3988_0 = new GClass3988();
		this.Gclass3988_0.ExplosionRadius = settings.ExplosionRadius;
		this.Gclass3988_0.PropagationSpeed = settings.PropagationSpeed;
		this.Gclass3988_0.ArmingTime = settings.ArmingTime;
		this.Gclass3988_0.WeightMultipliers = settings.WeightMultipliers;
	}

	// Token: 0x0601089B RID: 67739 RVA: 0x0022C2DB File Offset: 0x0022A4DB
	public void method_2(GInterface512 settings)
	{
		this.Gclass3989_0 = new GClass3989();
		this.Gclass3989_0.Duration = settings.Duration;
		this.Gclass3989_0.ParticleSize = settings.ParticleSize;
		this.Gclass3989_0.Capacity = settings.Capacity;
	}

	// Token: 0x0601089C RID: 67740 RVA: 0x0022C31B File Offset: 0x0022A51B
	public void method_3(GInterface508 settings)
	{
		this.Gclass3985_0 = new GClass3985();
		this.Gclass3985_0.BackBlastDistance = settings.BackBlastDistance;
		this.Gclass3985_0.BackBlastDamage = settings.BackBlastDamage;
		this.Gclass3985_0.BackBlastConeAngle = settings.BackBlastConeAngle;
	}

	// Token: 0x0400CBA9 RID: 52137
	[NonSerialized]
	public GClass3986 Gclass3986_0;

	// Token: 0x0400CBAA RID: 52138
	[NonSerialized]
	public GClass3988 Gclass3988_0;

	// Token: 0x0400CBAB RID: 52139
	[NonSerialized]
	public GClass3989 Gclass3989_0;

	// Token: 0x0400CBAC RID: 52140
	[NonSerialized]
	public GClass3985 Gclass3985_0;
}
