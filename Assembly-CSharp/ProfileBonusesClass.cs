using System;
using System.Collections.Generic;
using EFT;
using Newtonsoft.Json;

// Token: 0x020011A9 RID: 4521
[GAttribute29]
public class ProfileBonusesClass
{
	// Token: 0x06008E37 RID: 36407 RVA: 0x004A45B0 File Offset: 0x004A27B0
	public SkillBonusAbstractClass ToBonus()
	{
		SkillBonusAbstractClass result;
		switch (this.BonusType)
		{
		case EBonusType.EnergyRegeneration:
			result = new GClass1819(this);
			break;
		case EBonusType.HydrationRegeneration:
			result = new GClass1820(this);
			break;
		case EBonusType.HealthRegeneration:
			result = new GClass1821(this);
			break;
		case EBonusType.MaximumEnergyReserve:
			result = new GClass1834(this);
			break;
		case EBonusType.ExperienceRate:
			result = new GClass1829(this);
			break;
		case EBonusType.QuestMoneyReward:
			result = new GClass1823(this);
			break;
		case EBonusType.ScavCooldownTimer:
			result = new GClass1825(this);
			break;
		case EBonusType.StashSize:
			result = new GClass1816(this);
			break;
		case EBonusType.UnlockItemCraft:
			result = new GClass1844(this);
			break;
		case EBonusType.UnlockItemPassiveCreation:
			result = new GClass1845(this);
			break;
		case EBonusType.UnlockRandomItemCreation:
			result = new GClass1846(this);
			break;
		case EBonusType.SkillGroupLevelingBoost:
			result = new GClass1827(this);
			break;
		case EBonusType.SkillLevelingBoost:
			result = new GClass1828(this);
			break;
		case EBonusType.DebuffEndDelay:
			result = new GClass1822(this);
			break;
		case EBonusType.RagfairCommission:
			result = new GClass1826(this);
			break;
		case EBonusType.InsuranceReturnTime:
			result = new GClass1824(this);
			break;
		case EBonusType.UnlockWeaponModification:
			result = new GClass1841(this);
			break;
		case EBonusType.UnlockScavPlay:
			result = new GClass1840(this);
			break;
		case EBonusType.UnlockAddOffer:
			result = new GClass1842(this);
			break;
		case EBonusType.UnlockItemCharge:
			result = new GClass1847(this);
			break;
		case EBonusType.ReceiveItemBonus:
			result = new GClass1836(this);
			break;
		case EBonusType.UnlockUniqueId:
			result = new GClass1843(this);
			break;
		case EBonusType.IncreaseCanisterSlots:
			result = new GClass1837(this);
			break;
		case EBonusType.AdditionalSlots:
			result = new GClass1838(this);
			break;
		case EBonusType.FuelConsumption:
			result = new GClass1830(this);
			break;
		case EBonusType.TextBonus:
			result = new GClass1850(this, null);
			break;
		case EBonusType.RepairWeaponBonus:
			result = new GClass1831(this);
			break;
		case EBonusType.RepairArmorBonus:
			result = new GClass1832(this);
			break;
		case EBonusType.UnlockWeaponRepair:
			result = new GClass1848(this);
			break;
		case EBonusType.UnlockArmorRepair:
			result = new GClass1849(this);
			break;
		case EBonusType.StashRows:
			result = new GClass1835(this);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return result;
	}

	// Token: 0x04007612 RID: 30226
	[JsonProperty("type")]
	public EBonusType BonusType;

	// Token: 0x04007613 RID: 30227
	[JsonProperty("id")]
	public MongoID Id;

	// Token: 0x04007614 RID: 30228
	[JsonProperty("value")]
	public double Value;

	// Token: 0x04007615 RID: 30229
	[JsonProperty("visible")]
	public bool IsVisible = true;

	// Token: 0x04007616 RID: 30230
	[JsonProperty("passive")]
	public bool Passive = true;

	// Token: 0x04007617 RID: 30231
	[JsonProperty("production")]
	public bool Production;

	// Token: 0x04007618 RID: 30232
	[JsonProperty("icon")]
	public string Icon;

	// Token: 0x04007619 RID: 30233
	[GAttribute30]
	[JsonProperty("filter", NullValueHandling = NullValueHandling.Ignore)]
	public List<MongoID> Filters;

	// Token: 0x0400761A RID: 30234
	[JsonProperty("skillType", NullValueHandling = NullValueHandling.Ignore)]
	public ESkillClass? SkillType;

	// Token: 0x0400761B RID: 30235
	[JsonProperty("skillName", NullValueHandling = NullValueHandling.Ignore)]
	public ESkillId? SkillName;

	// Token: 0x0400761C RID: 30236
	[JsonProperty("templateId", NullValueHandling = NullValueHandling.Ignore)]
	public MongoID? TemplateId;
}
