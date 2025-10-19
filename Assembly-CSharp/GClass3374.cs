using System;
using EFT.HealthSystem;
using EFT.InventoryLogic;

// Token: 0x02001A61 RID: 6753
public abstract class GClass3374
{
	// Token: 0x0600CDF8 RID: 52728 RVA: 0x0055F918 File Offset: 0x0055DB18
	public static string GetName(this EItemAttributeId id)
	{
		switch (id)
		{
		case EItemAttributeId.Undefined:
		case EItemAttributeId.FoodResource:
		case EItemAttributeId.FuelResource:
		case EItemAttributeId.PoisonedWeapon:
			return id.ToStringNoBox<EItemAttributeId>();
		case EItemAttributeId.ArmorZone:
			return "ARMOR ZONE(S)";
		case EItemAttributeId.Ricochet:
			return "RICOCHET CHANCE";
		case EItemAttributeId.ArmorClass:
			return "ARMOR CLASS";
		case EItemAttributeId.ArmorMaterial:
			return "MATERIAL";
		case EItemAttributeId.ChangeMovementSpeed:
			return "CHANGE MOVEMENT SPEED";
		case EItemAttributeId.ChangeTurningSpeed:
			return "CHANGE TURNING SPEED";
		case EItemAttributeId.Ergonomics:
			return "ERGONOMICS";
		case EItemAttributeId.Mastering:
			return "WEAPON MASTERING";
		case EItemAttributeId.ArmorPoints:
			return "ARMOR POINTS";
		case EItemAttributeId.CompatibleWith:
			return "COMPATIBLE WITH AVAILABLE";
		case EItemAttributeId.Weight:
			return "Weight";
		case EItemAttributeId.ContainerSize:
			return "ContainerSize";
		case EItemAttributeId.Size:
			return "Size change";
		case EItemAttributeId.MoneySum:
			return "MONEY AMOUNT";
		case EItemAttributeId.KeyUses:
			return "key_uses";
		case EItemAttributeId.Keys:
			return "keycard_type";
		case EItemAttributeId.UseTime:
			return "USE TIME";
		case EItemAttributeId.Nickname:
			return "NICKNAME";
		case EItemAttributeId.Side:
			return "SIDE";
		case EItemAttributeId.Level:
			return "LEVEL";
		case EItemAttributeId.DeathTime:
			return "DEATH TIME";
		case EItemAttributeId.Status:
			return "STATUS";
		case EItemAttributeId.Weapon:
			return "WEAPON";
		case EItemAttributeId.KnifeHitRadius:
			return "KNIFE HIT RADIUS";
		case EItemAttributeId.KnifeHitSlashDam:
			return "KNIFE HIT SLASH DAM";
		case EItemAttributeId.KnifeHitStabDam:
			return "KNIFE HIT STAB DAM";
		case EItemAttributeId.HpResource:
			return "HP RESOURCE";
		case EItemAttributeId.MaxDurability:
			return "MaxDurability";
		case EItemAttributeId.Durability:
			return "Durability";
		case EItemAttributeId.BulletSpeed:
			return "BULLET SPEED";
		case EItemAttributeId.Caliber:
			return "CALIBER";
		case EItemAttributeId.CenterOfImpact:
			return "ACCURACY";
		case EItemAttributeId.Recoil:
			return "RECOIL";
		case EItemAttributeId.MaxCount:
			return "MaxCount";
		case EItemAttributeId.LoadUnloadSpeed:
			return "LoadUnloadSpeed";
		case EItemAttributeId.CheckTimeSpeed:
			return "CheckTimeSpeed";
		case EItemAttributeId.MinCheckLevel:
			return "MinCheckLevel";
		case EItemAttributeId.RaidModdable:
			return "RaidModdable";
		case EItemAttributeId.EffectiveDistance:
			return "EffectiveDistance";
		case EItemAttributeId.Loudness:
			return "Loudness";
		case EItemAttributeId.Accuracy:
			return "Accuracy";
		case EItemAttributeId.Velocity:
			return "Velocity";
		case EItemAttributeId.SightingRange:
			return "SightingRange";
		case EItemAttributeId.Resource:
			return "Resource";
		case EItemAttributeId.ExplosionDelay:
			return "EXPLOSION DELAY";
		case EItemAttributeId.MaximumThrowDamage:
			return "MAXIMUM THROW DAMAGE";
		case EItemAttributeId.ExplosionDistance:
			return "EXPLOSION DISTANCE";
		case EItemAttributeId.FragmentsCount:
			return "FRAGMENTS COUNT";
		case EItemAttributeId.RecoilUp:
			return "Recoil up";
		case EItemAttributeId.RecoilBack:
			return "Recoil back";
		case EItemAttributeId.WeaponFireType:
			return "TYPES OF FIRE";
		case EItemAttributeId.AmmoCaliber:
			return "CALIBER";
		case EItemAttributeId.FireRate:
			return "FIRE RATE";
		case EItemAttributeId.EffectiveDist:
			return "EFFECTIVE DISTANCE";
		case EItemAttributeId.OpticCrate:
			return "SIGHT CRATE";
		case EItemAttributeId.BlindnessProtection:
			return "EYES PROTECTION";
		case EItemAttributeId.SingleFireRate:
			return "SingleFireRate";
		case EItemAttributeId.DurabilityBurn:
		case EItemAttributeId.MalfMisfireChance:
		case EItemAttributeId.MalfFeedChance:
		case EItemAttributeId.PyrotechnicDelay:
		case EItemAttributeId.LimitedDiscard:
		case EItemAttributeId.HeatFactor:
		case EItemAttributeId.CoolFactor:
			return id.LocalizationKey<EItemAttributeId>();
		case EItemAttributeId.CanBeUsedInRaid:
			return "CAN BE USED IN RAID";
		case EItemAttributeId.RepairResource:
			return "REPAIR RESOURCE";
		case EItemAttributeId.MalfunctionProtectionCommonBuff:
			return "MALFUNCTION PROTECTIONS COMMON BUFF";
		case EItemAttributeId.WeaponSpreadCommonBuff:
			return "WEAPON SPREAD COMMON BUFF";
		case EItemAttributeId.DamageReductionCommonBuff:
			return "DAMAGE REDUCTION COMMON BUFF";
		case EItemAttributeId.MalfunctionProtectionRareBuff:
			return "MALFUNCTION PROTECTIONS RARE BUFF";
		case EItemAttributeId.WeaponSpreadRareBuff:
			return "WEAPON SPREAD RARE BUFF";
		case EItemAttributeId.DamageReductionRareBuff:
			return "DAMAGE REDUCTION RARE BUFF";
		case EItemAttributeId.ArmorType:
			return "ARMOR TYPE";
		case EItemAttributeId.DestroyedAfterUnpacking:
			return "WILL BE DESTROYED AFTER UNPACKING";
		case EItemAttributeId.EncodeState:
			return "RecodableItem/Attributes/EncodeState";
		case EItemAttributeId.UsedInRaid:
			return "USED IN RAID";
		case EItemAttributeId.CannotDroppedInRaid:
			return "UnremovableItem/Attributes/CannotDroppedInRaid";
		case EItemAttributeId.CompatibleWithArmor:
			return "COMPATIBLE WITH AVAILABLE";
		case EItemAttributeId.MaxAmmoDamage:
			return "MAX AMMO DAMAGE";
		case EItemAttributeId.AmmoProjectileCount:
			return "AMMO PROJECTILE COUNT";
		case EItemAttributeId.AmmoPenetrationPower:
			return "AMMO PENETRATION POWER";
		case EItemAttributeId.BipodRecoilMultiplier:
			return "BIPOD RECOIL BUFF";
		case EItemAttributeId.SecretExitRequirementComponent:
			return "EXIT REQUIREMENT COMPONENT";
		}
		return id.ToStringNoBox<EItemAttributeId>();
	}

	// Token: 0x0600CDF9 RID: 52729 RVA: 0x001FFAA2 File Offset: 0x001FDCA2
	public static string GetName(this EStimulatorBuffType buffType)
	{
		if (buffType - EStimulatorBuffType.LightBleeding <= 3)
		{
			return "SideEffects/" + buffType.ToStringNoBox<EStimulatorBuffType>();
		}
		return buffType.ToStringNoBox<EStimulatorBuffType>();
	}
}
