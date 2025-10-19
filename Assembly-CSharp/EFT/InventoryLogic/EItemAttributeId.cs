using System;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A60 RID: 6752
	public enum EItemAttributeId
	{
		// Token: 0x0400A061 RID: 41057
		[GAttribute24("Undefined")]
		Undefined,
		// Token: 0x0400A062 RID: 41058
		[GAttribute24("ArmorZone")]
		ArmorZone,
		// Token: 0x0400A063 RID: 41059
		[GAttribute24("Ricochet")]
		Ricochet,
		// Token: 0x0400A064 RID: 41060
		[GAttribute24("ArmorClass")]
		ArmorClass,
		// Token: 0x0400A065 RID: 41061
		[GAttribute24("ArmorMaterial")]
		ArmorMaterial,
		// Token: 0x0400A066 RID: 41062
		[GAttribute24("ChangeMovementSpeed")]
		ChangeMovementSpeed,
		// Token: 0x0400A067 RID: 41063
		[GAttribute24("ChangeTurningSpeed")]
		ChangeTurningSpeed,
		// Token: 0x0400A068 RID: 41064
		[GAttribute24("Ergonomics")]
		Ergonomics,
		// Token: 0x0400A069 RID: 41065
		[GAttribute24("Mastering")]
		Mastering,
		// Token: 0x0400A06A RID: 41066
		[GAttribute24("ArmorPoints")]
		ArmorPoints,
		// Token: 0x0400A06B RID: 41067
		[GAttribute24("CompatibleWith")]
		CompatibleWith,
		// Token: 0x0400A06C RID: 41068
		[GAttribute24("Weight")]
		Weight,
		// Token: 0x0400A06D RID: 41069
		[GAttribute24("ContainerSize")]
		ContainerSize,
		// Token: 0x0400A06E RID: 41070
		[GAttribute24("Size")]
		Size,
		// Token: 0x0400A06F RID: 41071
		[GAttribute24("MoneySum")]
		MoneySum,
		// Token: 0x0400A070 RID: 41072
		[GAttribute24("KeyUses")]
		KeyUses,
		// Token: 0x0400A071 RID: 41073
		[GAttribute24("Keys")]
		Keys,
		// Token: 0x0400A072 RID: 41074
		[GAttribute24("UseTime")]
		UseTime,
		// Token: 0x0400A073 RID: 41075
		[GAttribute24("Nickname")]
		Nickname,
		// Token: 0x0400A074 RID: 41076
		[GAttribute24("Side")]
		Side,
		// Token: 0x0400A075 RID: 41077
		[GAttribute24("Level")]
		Level,
		// Token: 0x0400A076 RID: 41078
		[GAttribute24("DeathTime")]
		DeathTime,
		// Token: 0x0400A077 RID: 41079
		[GAttribute24("Status")]
		Status,
		// Token: 0x0400A078 RID: 41080
		[GAttribute24("Weapon")]
		Weapon,
		// Token: 0x0400A079 RID: 41081
		[GAttribute24("KnifeHitRadius")]
		KnifeHitRadius,
		// Token: 0x0400A07A RID: 41082
		[GAttribute24("KnifeHitSlashDam")]
		KnifeHitSlashDam,
		// Token: 0x0400A07B RID: 41083
		[GAttribute24("KnifeHitStabDam")]
		KnifeHitStabDam,
		// Token: 0x0400A07C RID: 41084
		[GAttribute24("HpResource")]
		HpResource,
		// Token: 0x0400A07D RID: 41085
		[GAttribute24("MaxDurability")]
		MaxDurability,
		// Token: 0x0400A07E RID: 41086
		[GAttribute24("Durability")]
		Durability,
		// Token: 0x0400A07F RID: 41087
		[GAttribute24("BulletSpeed")]
		BulletSpeed,
		// Token: 0x0400A080 RID: 41088
		[GAttribute24("Caliber")]
		Caliber,
		// Token: 0x0400A081 RID: 41089
		[GAttribute24("CenterOfImpact")]
		CenterOfImpact,
		// Token: 0x0400A082 RID: 41090
		[GAttribute24("Recoil")]
		Recoil,
		// Token: 0x0400A083 RID: 41091
		[GAttribute24("HeavyBleedingDelta")]
		HeavyBleedingDelta = 71,
		// Token: 0x0400A084 RID: 41092
		[GAttribute24("LightBleedingDelta")]
		LightBleedingDelta,
		// Token: 0x0400A085 RID: 41093
		[GAttribute24("MaxAmmoDamage")]
		MaxAmmoDamage = 90,
		// Token: 0x0400A086 RID: 41094
		[GAttribute24("AmmoProjectileCount")]
		AmmoProjectileCount,
		// Token: 0x0400A087 RID: 41095
		[GAttribute24("AmmoPenetrationPower")]
		AmmoPenetrationPower,
		// Token: 0x0400A088 RID: 41096
		[GAttribute24("MaxCount")]
		MaxCount = 34,
		// Token: 0x0400A089 RID: 41097
		[GAttribute24("LoadUnloadSpeed")]
		LoadUnloadSpeed,
		// Token: 0x0400A08A RID: 41098
		[GAttribute24("CheckTimeSpeed")]
		CheckTimeSpeed,
		// Token: 0x0400A08B RID: 41099
		[GAttribute24("MinCheckLevel")]
		MinCheckLevel,
		// Token: 0x0400A08C RID: 41100
		[GAttribute24("RaidModdable")]
		RaidModdable,
		// Token: 0x0400A08D RID: 41101
		[GAttribute24("EffectiveDistance")]
		EffectiveDistance,
		// Token: 0x0400A08E RID: 41102
		[GAttribute24("Loudness")]
		Loudness,
		// Token: 0x0400A08F RID: 41103
		[GAttribute24("Accuracy")]
		Accuracy,
		// Token: 0x0400A090 RID: 41104
		[GAttribute24("Velocity")]
		Velocity,
		// Token: 0x0400A091 RID: 41105
		[GAttribute24("SightingRange")]
		SightingRange,
		// Token: 0x0400A092 RID: 41106
		[GAttribute24("OpticCrate")]
		OpticCrate = 57,
		// Token: 0x0400A093 RID: 41107
		[GAttribute24("BipodRecoilMultiplier")]
		BipodRecoilMultiplier = 93,
		// Token: 0x0400A094 RID: 41108
		[GAttribute24("Resource")]
		Resource = 44,
		// Token: 0x0400A095 RID: 41109
		[GAttribute24("FoodResource")]
		FoodResource = 55,
		// Token: 0x0400A096 RID: 41110
		[GAttribute24("FuelResource")]
		FuelResource,
		// Token: 0x0400A097 RID: 41111
		[GAttribute24("PoisonedWeapon")]
		PoisonedWeapon = 58,
		// Token: 0x0400A098 RID: 41112
		[GAttribute24("ExplosionDelay")]
		ExplosionDelay = 45,
		// Token: 0x0400A099 RID: 41113
		[GAttribute24("MaximumThrowDamag")]
		MaximumThrowDamage,
		// Token: 0x0400A09A RID: 41114
		[GAttribute24("ExplosionDistance")]
		ExplosionDistance,
		// Token: 0x0400A09B RID: 41115
		[GAttribute24("FragmentsCount")]
		FragmentsCount,
		// Token: 0x0400A09C RID: 41116
		[GAttribute24("RecoilUp")]
		RecoilUp,
		// Token: 0x0400A09D RID: 41117
		[GAttribute24("RecoilBack")]
		RecoilBack,
		// Token: 0x0400A09E RID: 41118
		[GAttribute24("WeaponFireType")]
		WeaponFireType,
		// Token: 0x0400A09F RID: 41119
		[GAttribute24("AmmoCaliber")]
		AmmoCaliber,
		// Token: 0x0400A0A0 RID: 41120
		[GAttribute24("FireRate")]
		FireRate,
		// Token: 0x0400A0A1 RID: 41121
		[GAttribute24("EffectiveDist")]
		EffectiveDist,
		// Token: 0x0400A0A2 RID: 41122
		[GAttribute24("SingleFireRate")]
		SingleFireRate = 61,
		// Token: 0x0400A0A3 RID: 41123
		[GAttribute24("BlindnessProtection")]
		BlindnessProtection = 60,
		// Token: 0x0400A0A4 RID: 41124
		[GAttribute24("DurabilityBurn")]
		DurabilityBurn = 65,
		// Token: 0x0400A0A5 RID: 41125
		[GAttribute24("MalfMisfireChance")]
		MalfMisfireChance,
		// Token: 0x0400A0A6 RID: 41126
		[GAttribute24("MalfFeedChance")]
		MalfFeedChance,
		// Token: 0x0400A0A7 RID: 41127
		[GAttribute24("HeatFactor")]
		HeatFactor = 73,
		// Token: 0x0400A0A8 RID: 41128
		[GAttribute24("CoolFactor")]
		CoolFactor,
		// Token: 0x0400A0A9 RID: 41129
		[GAttribute24("PyrotechnicDelay")]
		PyrotechnicDelay = 68,
		// Token: 0x0400A0AA RID: 41130
		[GAttribute24("LimitedDiscard")]
		LimitedDiscard,
		// Token: 0x0400A0AB RID: 41131
		[GAttribute24("CanBeUsedInRaid")]
		CanBeUsedInRaid = 75,
		// Token: 0x0400A0AC RID: 41132
		[GAttribute24("RepairKitResource")]
		RepairResource,
		// Token: 0x0400A0AD RID: 41133
		[GAttribute24("MalfunctionProtectionsCommonBuff")]
		MalfunctionProtectionCommonBuff,
		// Token: 0x0400A0AE RID: 41134
		[GAttribute24("WeaponSpreadCommonBuff")]
		WeaponSpreadCommonBuff,
		// Token: 0x0400A0AF RID: 41135
		[GAttribute24("DamageReductionCommonBuff")]
		DamageReductionCommonBuff,
		// Token: 0x0400A0B0 RID: 41136
		[GAttribute24("MalfunctionProtectionsRareBuff")]
		MalfunctionProtectionRareBuff,
		// Token: 0x0400A0B1 RID: 41137
		[GAttribute24("WeaponSpreadRareBuff")]
		WeaponSpreadRareBuff,
		// Token: 0x0400A0B2 RID: 41138
		[GAttribute24("DamageReductionRareBuff")]
		DamageReductionRareBuff,
		// Token: 0x0400A0B3 RID: 41139
		[GAttribute24("ArmorType")]
		ArmorType,
		// Token: 0x0400A0B4 RID: 41140
		[GAttribute24("DestroyedAfterUnpacking")]
		DestroyedAfterUnpacking,
		// Token: 0x0400A0B5 RID: 41141
		[GAttribute24("EncodeState")]
		EncodeState,
		// Token: 0x0400A0B6 RID: 41142
		[GAttribute24("UsedInRaid")]
		UsedInRaid,
		// Token: 0x0400A0B7 RID: 41143
		[GAttribute24("CannotDroppedInRaid")]
		CannotDroppedInRaid,
		// Token: 0x0400A0B8 RID: 41144
		[GAttribute24("ArmorPlate")]
		ArmorPlate,
		// Token: 0x0400A0B9 RID: 41145
		[GAttribute24("CompatibleWithArmor")]
		CompatibleWithArmor,
		// Token: 0x0400A0BA RID: 41146
		[GAttribute24("AvailableOnlyInRaid")]
		SecretExitRequirementComponent = 94
	}
}
