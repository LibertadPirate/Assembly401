using System;
using System.Runtime.CompilerServices;

// Token: 0x02001955 RID: 6485
public class BarrelTemplateClass : MasterModTemplateClass, GInterface384
{
	// Token: 0x170020EC RID: 8428
	// (get) Token: 0x0600C90D RID: 51469 RVA: 0x001FCB3A File Offset: 0x001FAD3A
	// (set) Token: 0x0600C90E RID: 51470 RVA: 0x001FCB41 File Offset: 0x001FAD41
	public static float MaxCenterOfImpact { get; set; }

	// Token: 0x170020ED RID: 8429
	// (get) Token: 0x0600C90F RID: 51471 RVA: 0x001FCB49 File Offset: 0x001FAD49
	public float CenterOfImpact
	{
		get
		{
			return this.CenterOfImpact;
		}
	}

	// Token: 0x170020EE RID: 8430
	// (get) Token: 0x0600C910 RID: 51472 RVA: 0x001FCB51 File Offset: 0x001FAD51
	public float ShotgunDispersion
	{
		get
		{
			return this.ShotgunDispersion;
		}
	}

	// Token: 0x170020EF RID: 8431
	// (get) Token: 0x0600C911 RID: 51473 RVA: 0x001FCB59 File Offset: 0x001FAD59
	public float DeviationMax
	{
		get
		{
			return this.DeviationMax;
		}
	}

	// Token: 0x170020F0 RID: 8432
	// (get) Token: 0x0600C912 RID: 51474 RVA: 0x001FCB61 File Offset: 0x001FAD61
	public float DeviationCurve
	{
		get
		{
			return this.DeviationCurve;
		}
	}

	// Token: 0x0600C913 RID: 51475 RVA: 0x001FCB69 File Offset: 0x001FAD69
	public override void OnInit()
	{
		BarrelTemplateClass.MaxCenterOfImpact = Math.Max(this.CenterOfImpact, BarrelTemplateClass.MaxCenterOfImpact);
	}

	// Token: 0x04009D83 RID: 40323
	public bool IsSilencer;

	// Token: 0x04009D84 RID: 40324
	public float DurabilityBurnModificator = 1f;

	// Token: 0x04009D85 RID: 40325
	public float HeatFactor = 1f;

	// Token: 0x04009D86 RID: 40326
	public float CoolFactor = 1f;

	// Token: 0x04009D87 RID: 40327
	[CompilerGenerated]
	[NonSerialized]
	public static float Float_0;

	// Token: 0x04009D88 RID: 40328
	public float CenterOfImpact;

	// Token: 0x04009D89 RID: 40329
	public float ShotgunDispersion;

	// Token: 0x04009D8A RID: 40330
	public float DeviationMax;

	// Token: 0x04009D8B RID: 40331
	public float DeviationCurve;
}
