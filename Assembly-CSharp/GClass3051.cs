using System;
using EFT;
using EFT.HealthSystem;

// Token: 0x0200182E RID: 6190
public abstract class GClass3051
{
	// Token: 0x0600C36C RID: 50028 RVA: 0x001F92CB File Offset: 0x001F74CB
	public static bool IsSelfInflicted(this EDamageType damageType)
	{
		return (damageType & GClass3051.EdamageType_1) > (EDamageType)0;
	}

	// Token: 0x0600C36D RID: 50029 RVA: 0x001F92D7 File Offset: 0x001F74D7
	public static bool IsWeaponInduced(this EDamageType damageType)
	{
		return (damageType & GClass3051.EdamageType_2) > (EDamageType)0;
	}

	// Token: 0x0600C36E RID: 50030 RVA: 0x001F92E3 File Offset: 0x001F74E3
	public static bool IsEnemyDamage(this EDamageType damageType)
	{
		return (damageType & GClass3051.EdamageType_3) > (EDamageType)0;
	}

	// Token: 0x0600C36F RID: 50031 RVA: 0x001F92EF File Offset: 0x001F74EF
	public static bool IsBleeding(this EDamageType damageType)
	{
		return (damageType & GClass3051.EdamageType_0) > (EDamageType)0;
	}

	// Token: 0x0600C370 RID: 50032 RVA: 0x001F92FB File Offset: 0x001F74FB
	public static bool IsEnvironmental(this EDamageType damageType)
	{
		return (damageType & GClass3051.EdamageType_4) > (EDamageType)0;
	}

	// Token: 0x04009A8A RID: 39562
	public static EHealthFactorType[] HealthFactors = new EHealthFactorType[]
	{
		EHealthFactorType.Hydration,
		EHealthFactorType.Energy,
		EHealthFactorType.Temperature
	};

	// Token: 0x04009A8B RID: 39563
	public static readonly DamageInfoStruct UndefinedDamage = new DamageInfoStruct
	{
		DamageType = EDamageType.Undefined
	};

	// Token: 0x04009A8C RID: 39564
	public static readonly DamageInfoStruct FallDamage = new DamageInfoStruct
	{
		DamageType = EDamageType.Fall
	};

	// Token: 0x04009A8D RID: 39565
	public static readonly DamageInfoStruct PoisonDamage = new DamageInfoStruct
	{
		DamageType = EDamageType.Poison
	};

	// Token: 0x04009A8E RID: 39566
	public static readonly DamageInfoStruct LethalPoisonDamage = new DamageInfoStruct
	{
		DamageType = EDamageType.LethalToxin
	};

	// Token: 0x04009A8F RID: 39567
	public static readonly DamageInfoStruct LightBleedingDamage = new DamageInfoStruct
	{
		DamageType = EDamageType.LightBleeding
	};

	// Token: 0x04009A90 RID: 39568
	public static readonly DamageInfoStruct HeavyBleedingDamage = new DamageInfoStruct
	{
		DamageType = EDamageType.HeavyBleeding
	};

	// Token: 0x04009A91 RID: 39569
	public static readonly DamageInfoStruct DehydrationDamage = new DamageInfoStruct
	{
		DamageType = EDamageType.Dehydration
	};

	// Token: 0x04009A92 RID: 39570
	public static readonly DamageInfoStruct ExhaustionDamage = new DamageInfoStruct
	{
		DamageType = EDamageType.Exhaustion
	};

	// Token: 0x04009A93 RID: 39571
	public static readonly DamageInfoStruct RadiationDamage = new DamageInfoStruct
	{
		DamageType = EDamageType.RadExposure
	};

	// Token: 0x04009A94 RID: 39572
	public static readonly DamageInfoStruct MedKitUse = new DamageInfoStruct
	{
		DamageType = EDamageType.Medicine
	};

	// Token: 0x04009A95 RID: 39573
	public static readonly DamageInfoStruct Existence = new DamageInfoStruct
	{
		DamageType = EDamageType.Existence
	};

	// Token: 0x04009A96 RID: 39574
	public static readonly DamageInfoStruct StimulatorUse = new DamageInfoStruct
	{
		DamageType = EDamageType.Stimulator
	};

	// Token: 0x04009A97 RID: 39575
	[NonSerialized]
	public static EDamageType EdamageType_0 = EDamageType.LightBleeding | EDamageType.HeavyBleeding;

	// Token: 0x04009A98 RID: 39576
	[NonSerialized]
	public static EDamageType EdamageType_1 = GClass3051.EdamageType_0 | EDamageType.Poison | EDamageType.Dehydration | EDamageType.Exhaustion | EDamageType.RadExposure | EDamageType.Stimulator | EDamageType.Existence | EDamageType.LethalToxin;

	// Token: 0x04009A99 RID: 39577
	[NonSerialized]
	public static EDamageType EdamageType_2 = EDamageType.Bullet | EDamageType.Melee | EDamageType.Landmine | EDamageType.Sniper | EDamageType.Blunt;

	// Token: 0x04009A9A RID: 39578
	[NonSerialized]
	public static EDamageType EdamageType_3 = GClass3051.EdamageType_2 | EDamageType.Explosion | EDamageType.GrenadeFragment | EDamageType.Artillery;

	// Token: 0x04009A9B RID: 39579
	[NonSerialized]
	public static EDamageType EdamageType_4 = EDamageType.Barbed | EDamageType.Flame;
}
