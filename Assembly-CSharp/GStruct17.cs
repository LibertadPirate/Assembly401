using System;

// Token: 0x020001EC RID: 492
public struct GStruct17
{
	// Token: 0x170002A9 RID: 681
	// (get) Token: 0x06000B31 RID: 2865 RVA: 0x0017D0CE File Offset: 0x0017B2CE
	// (set) Token: 0x06000B32 RID: 2866 RVA: 0x0017D0D6 File Offset: 0x0017B2D6
	public EDebugBotEffect Effects
	{
		get
		{
			return (EDebugBotEffect)this.EffectsUint;
		}
		set
		{
			this.EffectsUint = (uint)value;
		}
	}

	// Token: 0x040009C1 RID: 2497
	public bool Inited;

	// Token: 0x040009C2 RID: 2498
	public int HealthHead;

	// Token: 0x040009C3 RID: 2499
	public int HealthBody;

	// Token: 0x040009C4 RID: 2500
	public int HealthStomach;

	// Token: 0x040009C5 RID: 2501
	public int HealthLeftArm;

	// Token: 0x040009C6 RID: 2502
	public int HealthRightArm;

	// Token: 0x040009C7 RID: 2503
	public int HealthLeftLeg;

	// Token: 0x040009C8 RID: 2504
	public int HealthRightLeg;

	// Token: 0x040009C9 RID: 2505
	public int MaxHealthHead;

	// Token: 0x040009CA RID: 2506
	public int MaxHealthBody;

	// Token: 0x040009CB RID: 2507
	public int MaxHealthStomach;

	// Token: 0x040009CC RID: 2508
	public int MaxHealthLeftArm;

	// Token: 0x040009CD RID: 2509
	public int MaxHealthRightArm;

	// Token: 0x040009CE RID: 2510
	public int MaxHealthLeftLeg;

	// Token: 0x040009CF RID: 2511
	public int MaxHealthRightLeg;

	// Token: 0x040009D0 RID: 2512
	public bool HealthHeadBL;

	// Token: 0x040009D1 RID: 2513
	public bool HealthBodyBL;

	// Token: 0x040009D2 RID: 2514
	public bool HealthStomachBL;

	// Token: 0x040009D3 RID: 2515
	public bool HealthLeftArmBL;

	// Token: 0x040009D4 RID: 2516
	public bool HealthRightArmBL;

	// Token: 0x040009D5 RID: 2517
	public bool HealthLeftLegBL;

	// Token: 0x040009D6 RID: 2518
	public bool HealthRightLegBL;

	// Token: 0x040009D7 RID: 2519
	public bool HealthHeadBroken;

	// Token: 0x040009D8 RID: 2520
	public bool HealthBodyBroken;

	// Token: 0x040009D9 RID: 2521
	public bool HealthStomachBroken;

	// Token: 0x040009DA RID: 2522
	public bool HealthLeftArmBroken;

	// Token: 0x040009DB RID: 2523
	public bool HealthRightArmBroken;

	// Token: 0x040009DC RID: 2524
	public bool HealthLeftLegBroken;

	// Token: 0x040009DD RID: 2525
	public bool HealthRightLegBroken;

	// Token: 0x040009DE RID: 2526
	public uint EffectsUint;

	// Token: 0x040009DF RID: 2527
	public float Energy;

	// Token: 0x040009E0 RID: 2528
	public float Hydration;
}
