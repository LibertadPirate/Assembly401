using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001517 RID: 5399
public class RepairControllerClass
{
	// Token: 0x14000293 RID: 659
	// (add) Token: 0x0600ABB5 RID: 43957 RVA: 0x005004F0 File Offset: 0x004FE6F0
	// (remove) Token: 0x0600ABB6 RID: 43958 RVA: 0x00500528 File Offset: 0x004FE728
	public event Action OnSuccessfulRepairChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001A19 RID: 6681
	// (get) Token: 0x0600ABB7 RID: 43959 RVA: 0x001EA3BE File Offset: 0x001E85BE
	public IEnumerable<TraderClass> TraderRepairers { get; }

	// Token: 0x17001A1A RID: 6682
	// (get) Token: 0x0600ABB8 RID: 43960 RVA: 0x001EA3C6 File Offset: 0x001E85C6
	public HideoutClass HideoutClass
	{
		get
		{
			return Singleton<HideoutClass>.Instance;
		}
	}

	// Token: 0x0600ABB9 RID: 43961 RVA: 0x00500560 File Offset: 0x004FE760
	public RepairControllerClass(Profile profile, ISession backEndSession)
	{
		this.Inventory_0 = profile.Inventory;
		this.ISession = backEndSession;
		this.SkillManager_0 = profile.Skills;
		this.Profile_0 = profile;
		this.TraderRepairers = this.ISession.Repairers;
		if (Mathf.Approximately(RepairControllerClass.IntellectWearChanceReducePerLevel, 1f))
		{
			Debug.LogError("Global intellect setting IntellectWearChanceReducePerLevel might be missing");
		}
		if (Mathf.Approximately(RepairControllerClass.WeaponTreatmentWearChanceReducePerLevel, 1f))
		{
			Debug.LogError("Global WeaponTreatment setting WeaponTreatmentWearChanceReducePerLevel might be missing");
		}
		this.Class2073_1 = new RepairControllerClass.Class2073(this.SkillManager_0, EBonusType.UnlockArmorRepair, EBonusType.RepairArmorBonus, ESkillId.LightVests, (double)RepairControllerClass.LightVestWearChanceReducePerLevel, RepairControllerClass.SkillsSettings.LightVests.BuffSettings, this.SkillManager_0.LightVestDeteriorationChanceOnRepairReduce);
		this.Class2073_2 = new RepairControllerClass.Class2073(this.SkillManager_0, EBonusType.UnlockArmorRepair, EBonusType.RepairArmorBonus, ESkillId.HeavyVests, (double)RepairControllerClass.HeavyVestWearChanceReducePerLevel, RepairControllerClass.SkillsSettings.HeavyVests.BuffSettings, this.SkillManager_0.HeavyVestDeteriorationChanceOnRepairReduce);
		this.Class2073_0 = new RepairControllerClass.Class2073(this.SkillManager_0, EBonusType.UnlockWeaponRepair, EBonusType.RepairWeaponBonus, ESkillId.WeaponTreatment, (double)RepairControllerClass.WeaponTreatmentWearChanceReducePerLevel, RepairControllerClass.SkillsSettings.WeaponTreatment.BuffSettings, this.SkillManager_0.WearChanceRepairGunsReduceEliteLevel);
		this.Class2073_3 = new RepairControllerClass.Class2073(this.SkillManager_0, EBonusType.UnlockArmorRepair, EBonusType.RepairArmorBonus, ESkillId.Intellect, (double)RepairControllerClass.IntellectWearChanceReducePerLevel, null, null);
	}

	// Token: 0x0600ABBA RID: 43962 RVA: 0x005006B0 File Offset: 0x004FE8B0
	public bool HasEliteNoWearRepair(Item item)
	{
		RepairControllerClass.Class2073 @class;
		return this.method_0(item, out @class) && @class.HasEliteNoWearRepair;
	}

	// Token: 0x0600ABBB RID: 43963 RVA: 0x005006D0 File Offset: 0x004FE8D0
	public bool method_0(Item item, out RepairControllerClass.Class2073 repairParameters)
	{
		if (item.Template.IsChildOf("5422acb9af1c889c16000029"))
		{
			repairParameters = this.Class2073_0;
			return true;
		}
		if (!item.Template.IsChildOf("57bef4c42459772e8d35a53b") && !item.Template.IsChildOf("5448e5284bdc2dcb718b4567"))
		{
			repairParameters = null;
			return false;
		}
		ArmorComponent armorComponent;
		if (!item.TryGetItemComponent<ArmorComponent>(out armorComponent))
		{
			repairParameters = null;
			return false;
		}
		switch (armorComponent.ArmorType)
		{
		case EArmorType.None:
			repairParameters = this.Class2073_3;
			return true;
		case EArmorType.Light:
			repairParameters = this.Class2073_1;
			return true;
		case EArmorType.Heavy:
			repairParameters = this.Class2073_2;
			return true;
		default:
			throw new NotImplementedException();
		}
	}

	// Token: 0x0600ABBC RID: 43964 RVA: 0x00500770 File Offset: 0x004FE970
	public bool IsRepairUnlocked(Item item)
	{
		RepairControllerClass.Class2073 @class;
		return this.method_0(item, out @class) && this.SkillManager_0.BonusController.HasBonus(@class.UnlockBonus);
	}

	// Token: 0x0600ABBD RID: 43965 RVA: 0x005007A0 File Offset: 0x004FE9A0
	public bool IsEligibleForBuff(Item item)
	{
		RepairControllerClass.Class2073 @class;
		return this.method_0(item, out @class) && (float)@class.GetSkillLevel >= RepairControllerClass.MinimumLevelToApplyBuff && @class.HasBuffs;
	}

	// Token: 0x0600ABBE RID: 43966 RVA: 0x005007D0 File Offset: 0x004FE9D0
	public IEnumerable<GClass904> GetSuitableRepairersCollections(Item itemToRepair)
	{
		RepairControllerClass.Class2074 @class = new RepairControllerClass.Class2074();
		@class.itemToRepair = itemToRepair;
		return this.method_1(new Predicate<RepairKitsItemClass>(@class.method_0));
	}

	// Token: 0x0600ABBF RID: 43967 RVA: 0x005007FC File Offset: 0x004FE9FC
	public IEnumerable<GClass904> GetSuitableRepairersCollections(IEnumerable<Item> itemsToRepair)
	{
		RepairControllerClass.Class2075 @class = new RepairControllerClass.Class2075();
		@class.itemsToRepair = itemsToRepair;
		return this.method_1(new Predicate<RepairKitsItemClass>(@class.method_0));
	}

	// Token: 0x0600ABC0 RID: 43968 RVA: 0x00500828 File Offset: 0x004FEA28
	public double GetRepairPrice(RepairKitsTemplateClass repairKitTemplate, double repairValue, Item itemToRepair)
	{
		BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
		BonusController bonusController = this.Profile_0.BonusController;
		foreach (MongoID mongoID in repairKitTemplate.TargetItemFilter)
		{
			RepairControllerClass.Class2073 @class;
			if (this.method_0(itemToRepair, out @class))
			{
				if (@class.UnlockBonus == EBonusType.UnlockArmorRepair)
				{
					ArmorComponent itemComponent = itemToRepair.GetItemComponent<ArmorComponent>();
					float destructibility = instance.ArmorMaterials[itemComponent.Template.ArmorMaterial].Destructibility;
					double num = bonusController.Calculate(EBonusType.RepairArmorBonus, 1.0) - 1.0;
					return repairValue * (double)instance.RepairSettings.durabilityPointCostArmor * (1.0 - num - (double)this.Profile_0.Skills.IntellectRepairPointsCostReduction) * (double)(1f + destructibility) * (1.0 + (double)itemComponent.ArmorClass / (double)instance.RepairSettings.armorClassDivisor);
				}
				if (@class.UnlockBonus == EBonusType.UnlockWeaponRepair)
				{
					double num2 = bonusController.Calculate(EBonusType.RepairWeaponBonus, 1.0) - 1.0;
					return repairValue * (double)instance.RepairSettings.durabilityPointCostGuns * (1.0 - num2 - (double)this.Profile_0.Skills.IntellectRepairPointsCostReduction);
				}
			}
			else
			{
				Debug.LogError(string.Format("Can not find targetId in template table. ID : {0}", mongoID));
			}
		}
		return repairValue;
	}

	// Token: 0x0600ABC1 RID: 43969 RVA: 0x00500994 File Offset: 0x004FEB94
	public Task<IResult> RepairItemsByRepairKit(RepairItem[] repairKitsInfo, string targetItem)
	{
		RepairControllerClass.Struct784 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.RepairControllerClass = this;
		@struct.repairKitsInfo = repairKitsInfo;
		@struct.targetItem = targetItem;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<RepairControllerClass.Struct784>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600ABC2 RID: 43970 RVA: 0x005009E8 File Offset: 0x004FEBE8
	public double GetBaseRepairQuality(Item item)
	{
		RepairControllerClass.Class2073 @class;
		if (!this.method_0(item, out @class))
		{
			Debug.LogError(string.Format("Can't get repair parameters for Item {0}. Returning zero", item));
			return 0.0;
		}
		return 1.0 - @class.GetWearReduce;
	}

	// Token: 0x0600ABC3 RID: 43971 RVA: 0x00500A2C File Offset: 0x004FEC2C
	public double GetBaseRepairQualityForDisplay(Item item)
	{
		RepairControllerClass.Class2073 @class;
		if (!this.method_0(item, out @class))
		{
			Debug.LogError(string.Format("Can't get repair parameters for Item {0}. Returning zero", item));
			return 0.0;
		}
		return (@class.GetMaxWearReduce - @class.GetWearReduce) / (2.0 * @class.GetMaxWearReduce) + 0.5;
	}

	// Token: 0x0600ABC4 RID: 43972 RVA: 0x00500A88 File Offset: 0x004FEC88
	public double GetBaseRepairPriceCoefficient(Item item)
	{
		RepairControllerClass.Class2073 @class;
		if (!this.method_0(item, out @class))
		{
			Debug.LogError(string.Format("Can't get repair parameters for Item {0}. Returning zero", item));
			return 0.0;
		}
		double num = this.HideoutClass.GetMaxBonus(@class.EfficiencyBonus, 1.0) - 1.0 + @class.GetMaxWearReduce;
		double num2 = this.SkillManager_0.BonusController.Calculate(@class.EfficiencyBonus, 1.0) - 1.0 + @class.GetWearReduce;
		return (num - num2) * 120.0 / num;
	}

	// Token: 0x0600ABC5 RID: 43973 RVA: 0x00500B28 File Offset: 0x004FED28
	public bool TryGetEnhancementChance(Item item, float durabilityToRestorePercent, out double enhancementChance)
	{
		enhancementChance = 0.0;
		RepairControllerClass.Class2073 @class;
		if (!this.method_0(item, out @class))
		{
			Debug.LogError(string.Format("Can't get repair parameters for Item {0}. Returning zero", item));
			return true;
		}
		if (!@class.HasBuffs)
		{
			return false;
		}
		enhancementChance = @class.GetEnhancementBonus(durabilityToRestorePercent);
		return true;
	}

	// Token: 0x0600ABC6 RID: 43974 RVA: 0x001EA3CD File Offset: 0x001E85CD
	public GClass904 CreateRepairKitsCollection(RepairKitsItemClass repairKit)
	{
		GClass904 gclass = new GClass904(repairKit.RepairKitTemplate, this);
		gclass.AddRepairKit(repairKit);
		return gclass;
	}

	// Token: 0x0600ABC7 RID: 43975 RVA: 0x00500B74 File Offset: 0x004FED74
	public IEnumerable<GClass904> method_1(Predicate<RepairKitsItemClass> predicate)
	{
		this.List_0.Clear();
		this.Inventory_0.Stash.GetAllAssembledItems(this.List_0);
		Dictionary<RepairKitsTemplateClass, GClass904> dictionary = new Dictionary<RepairKitsTemplateClass, GClass904>();
		foreach (RepairKitsItemClass repairKitsItemClass in this.List_0)
		{
			if (repairKitsItemClass.Resource.Positive() && this.Profile_0.Examined(repairKitsItemClass) && predicate(repairKitsItemClass) && repairKitsItemClass.PinLockState != EItemPinLockState.Locked)
			{
				RepairKitsTemplateClass repairKitTemplate = repairKitsItemClass.RepairKitTemplate;
				GClass904 gclass;
				if (dictionary.TryGetValue(repairKitTemplate, out gclass))
				{
					gclass.AddRepairKit(repairKitsItemClass);
				}
				else
				{
					dictionary.Add(repairKitTemplate, this.CreateRepairKitsCollection(repairKitsItemClass));
				}
			}
		}
		return dictionary.Values;
	}

	// Token: 0x04008A1D RID: 35357
	[NonSerialized]
	public const string String_0 = "5422acb9af1c889c16000029";

	// Token: 0x04008A1E RID: 35358
	[NonSerialized]
	public const string String_1 = "57bef4c42459772e8d35a53b";

	// Token: 0x04008A1F RID: 35359
	[NonSerialized]
	public const string String_2 = "5448e5284bdc2dcb718b4567";

	// Token: 0x04008A20 RID: 35360
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04008A21 RID: 35361
	public static readonly BackendConfigSettingsClass.GlobalSkillsSettings SkillsSettings = Singleton<BackendConfigSettingsClass>.Instance.SkillsSettings;

	// Token: 0x04008A22 RID: 35362
	public static readonly float IntellectWearChanceReducePerLevel = RepairControllerClass.SkillsSettings.Intellect.WearAmountReducePerLevel;

	// Token: 0x04008A23 RID: 35363
	public static readonly float WeaponTreatmentWearChanceReducePerLevel = RepairControllerClass.SkillsSettings.WeaponTreatment.WearAmountRepairGunsReducePerLevel;

	// Token: 0x04008A24 RID: 35364
	public static readonly float MinimumLevelToApplyBuff = (float)Singleton<BackendConfigSettingsClass>.Instance.RepairSettings.minimumLevelToApplyBuff;

	// Token: 0x04008A25 RID: 35365
	public static readonly float LightVestWearChanceReducePerLevel = RepairControllerClass.SkillsSettings.LightVests.WearAmountRepairLVestsReducePerLevel;

	// Token: 0x04008A26 RID: 35366
	public static readonly float HeavyVestWearChanceReducePerLevel = RepairControllerClass.SkillsSettings.HeavyVests.WearAmountRepairHVestsReducePerLevel;

	// Token: 0x04008A27 RID: 35367
	[NonSerialized]
	public RepairControllerClass.Class2073 Class2073_0;

	// Token: 0x04008A28 RID: 35368
	[NonSerialized]
	public RepairControllerClass.Class2073 Class2073_1;

	// Token: 0x04008A29 RID: 35369
	[NonSerialized]
	public RepairControllerClass.Class2073 Class2073_2;

	// Token: 0x04008A2A RID: 35370
	[NonSerialized]
	public RepairControllerClass.Class2073 Class2073_3;

	// Token: 0x04008A2B RID: 35371
	[NonSerialized]
	public Profile Profile_0;

	// Token: 0x04008A2C RID: 35372
	[NonSerialized]
	public Inventory Inventory_0;

	// Token: 0x04008A2D RID: 35373
	[NonSerialized]
	public Dictionary<string, bool> Dictionary_0;

	// Token: 0x04008A2E RID: 35374
	[NonSerialized]
	public ISession ISession;

	// Token: 0x04008A2F RID: 35375
	[NonSerialized]
	public SkillManager SkillManager_0;

	// Token: 0x04008A30 RID: 35376
	[NonSerialized]
	public List<RepairKitsItemClass> List_0 = new List<RepairKitsItemClass>();

	// Token: 0x04008A31 RID: 35377
	[CompilerGenerated]
	[NonSerialized]
	public IEnumerable<TraderClass> Ienumerable_0;

	// Token: 0x02002EBD RID: 11965
	public class Class2073
	{
		// Token: 0x170030B3 RID: 12467
		// (get) Token: 0x06013704 RID: 79620 RVA: 0x0024B1BF File Offset: 0x002493BF
		public double GetWearReduce
		{
			get
			{
				return (double)this.GetSkillLevel * this.Double_0;
			}
		}

		// Token: 0x170030B4 RID: 12468
		// (get) Token: 0x06013705 RID: 79621 RVA: 0x0024B1CF File Offset: 0x002493CF
		public double GetMaxWearReduce
		{
			get
			{
				return 50.0 * this.Double_0;
			}
		}

		// Token: 0x170030B5 RID: 12469
		// (get) Token: 0x06013706 RID: 79622 RVA: 0x0024B1E1 File Offset: 0x002493E1
		public bool HasBuffs
		{
			get
			{
				return this.Gclass1786_0 != null;
			}
		}

		// Token: 0x170030B6 RID: 12470
		// (get) Token: 0x06013707 RID: 79623 RVA: 0x0024B1EC File Offset: 0x002493EC
		public int GetSkillLevel
		{
			get
			{
				return this.SkillManager_0.GetSkill(this.SkillType).Level;
			}
		}

		// Token: 0x170030B7 RID: 12471
		// (get) Token: 0x06013708 RID: 79624 RVA: 0x006C9B70 File Offset: 0x006C7D70
		public bool HasEliteNoWearRepair
		{
			get
			{
				SkillManager.GClass2257 gclass2257_ = this.Gclass2257_0;
				return gclass2257_ != null && gclass2257_;
			}
		}

		// Token: 0x06013709 RID: 79625 RVA: 0x0024B204 File Offset: 0x00249404
		public Class2073(SkillManager skillManager, EBonusType unlockBonus, EBonusType efficiencyBonus, ESkillId skillType, double getWearReducePerLevel, [CanBeNull] BackendConfigSettingsClass.GClass1786 buffSettings, SkillManager.GClass2257 noWearEliteRepair)
		{
			this.UnlockBonus = unlockBonus;
			this.EfficiencyBonus = efficiencyBonus;
			this.SkillType = skillType;
			this.SkillManager_0 = skillManager;
			this.Double_0 = getWearReducePerLevel;
			this.Gclass1786_0 = buffSettings;
			this.Gclass2257_0 = noWearEliteRepair;
		}

		// Token: 0x0601370A RID: 79626 RVA: 0x006C9B90 File Offset: 0x006C7D90
		public double GetEnhancementBonus(float durabilityToRestorePercent)
		{
			if (this.Gclass1786_0 == null)
			{
				return 0.0;
			}
			return (double)(this.Gclass1786_0.CommonBuffMinChanceValue + this.Gclass1786_0.CommonBuffChanceLevelBonus * (float)this.GetSkillLevel) * this.method_0(this.Gclass1786_0.ReceivedDurabilityMaxPercent, durabilityToRestorePercent);
		}

		// Token: 0x0601370B RID: 79627 RVA: 0x006C9BE4 File Offset: 0x006C7DE4
		public double method_0(float receiveDurabilityMaxPercent, float receiveDurabilityPercent)
		{
			receiveDurabilityMaxPercent = ((receiveDurabilityMaxPercent > 0f) ? receiveDurabilityMaxPercent : 0.01f);
			float num = receiveDurabilityPercent / receiveDurabilityMaxPercent;
			if (num > 1f)
			{
				return 1.0;
			}
			if ((double)num < 0.01)
			{
				return 0.01;
			}
			return (double)num;
		}

		// Token: 0x040102E8 RID: 66280
		public readonly EBonusType UnlockBonus;

		// Token: 0x040102E9 RID: 66281
		public readonly EBonusType EfficiencyBonus;

		// Token: 0x040102EA RID: 66282
		public readonly ESkillId SkillType;

		// Token: 0x040102EB RID: 66283
		[NonSerialized]
		public SkillManager SkillManager_0;

		// Token: 0x040102EC RID: 66284
		[NonSerialized]
		public double Double_0;

		// Token: 0x040102ED RID: 66285
		[CanBeNull]
		[NonSerialized]
		public BackendConfigSettingsClass.GClass1786 Gclass1786_0;

		// Token: 0x040102EE RID: 66286
		[NonSerialized]
		public SkillManager.GClass2257 Gclass2257_0;
	}

	// Token: 0x02002EBE RID: 11966
	[CompilerGenerated]
	public class Class2074
	{
		// Token: 0x0601370D RID: 79629 RVA: 0x0024B249 File Offset: 0x00249449
		public bool method_0(RepairKitsItemClass repairKit)
		{
			return repairKit.CanRepair(this.itemToRepair);
		}

		// Token: 0x040102EF RID: 66287
		public Item itemToRepair;
	}

	// Token: 0x02002EBF RID: 11967
	[CompilerGenerated]
	public class Class2075
	{
		// Token: 0x0601370F RID: 79631 RVA: 0x0024B25F File Offset: 0x0024945F
		public bool method_0(RepairKitsItemClass repairKit)
		{
			return this.itemsToRepair.All(new Func<Item, bool>(repairKit.CanRepair));
		}

		// Token: 0x040102F0 RID: 66288
		public IEnumerable<Item> itemsToRepair;
	}
}
