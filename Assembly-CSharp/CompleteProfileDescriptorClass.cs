using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;
using Newtonsoft.Json;

// Token: 0x020011AB RID: 4523
[GAttribute29]
public class CompleteProfileDescriptorClass
{
	// Token: 0x06008E3B RID: 36411 RVA: 0x004A47F0 File Offset: 0x004A29F0
	public CompleteProfileDescriptorClass()
	{
	}

	// Token: 0x06008E3C RID: 36412 RVA: 0x004A48EC File Offset: 0x004A2AEC
	public CompleteProfileDescriptorClass(Profile profile, ISearchController searchController)
	{
		this.Id = profile.ProfileId;
		this.AccountId = profile.AccountId;
		this.PetId = profile.PetId;
		this.KarmaValue = profile.KarmaValue;
		this.Info = new ProfileInfoClass(profile.Info);
		Dictionary<MongoID, bool> encyclopedia = profile.Encyclopedia;
		Dictionary<MongoID, bool> encyclopedia2;
		if (encyclopedia != null)
		{
			if ((encyclopedia2 = encyclopedia.ToDictionary(new Func<KeyValuePair<MongoID, bool>, MongoID>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_0), new Func<KeyValuePair<MongoID, bool>, bool>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_1))) != null)
			{
				goto IL_18D;
			}
		}
		encyclopedia2 = new Dictionary<MongoID, bool>();
		IL_18D:
		this.Encyclopedia = encyclopedia2;
		this.Customization = profile.Customization.ToDictionary(new Func<KeyValuePair<EBodyModelPart, MongoID>, EBodyModelPart>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_2), new Func<KeyValuePair<EBodyModelPart, MongoID>, MongoID>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_3));
		this.Health = GClass3694.ClonePolymorph<Profile.ProfileHealthClass>(profile.Health);
		this.Inventory = new EFTInventoryClass(profile.Inventory, searchController);
		this.Skills = new SkillsDescriptorClass(profile.Skills);
		this.Stats = new ProfileStatsClass(profile.Stats);
		Dictionary<MongoID, TaskConditionCounterClass> taskConditionCounters = profile.TaskConditionCounters;
		Dictionary<MongoID, GClass2227> taskConditionCounters2;
		if (taskConditionCounters == null)
		{
			taskConditionCounters2 = null;
		}
		else
		{
			taskConditionCounters2 = taskConditionCounters.ToDictionary(new Func<KeyValuePair<MongoID, TaskConditionCounterClass>, MongoID>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_4), new Func<KeyValuePair<MongoID, TaskConditionCounterClass>, GClass2227>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_5));
		}
		this.TaskConditionCounters = taskConditionCounters2;
		InsuredItemClass[] insuredItems = profile.InsuredItems;
		InsuredItemClass[] insuredItems2;
		if (insuredItems != null)
		{
			if ((insuredItems2 = insuredItems.Select(new Func<InsuredItemClass, InsuredItemClass>(GClass3694.ClonePolymorph<InsuredItemClass>)).ToArray<InsuredItemClass>()) != null)
			{
				goto IL_2A9;
			}
		}
		insuredItems2 = Array.Empty<InsuredItemClass>();
		IL_2A9:
		this.InsuredItems = insuredItems2;
		this.Bonuses = profile.BonusController.ToDescriptor();
		this.WishList = profile.WishlistManager.UserItems.ToDictionary(new Func<KeyValuePair<MongoID, EWishlistGroup>, MongoID>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_6), new Func<KeyValuePair<MongoID, EWishlistGroup>, byte>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_7));
		this.Notes = new NotesManagerClass.GClass3109(profile.Notes);
		this.QuestsData = profile.QuestsData.ToList<QuestDataClass>();
		this.AchievementsData = profile.AchievementsData.ToDictionary(new Func<KeyValuePair<MongoID, int>, MongoID>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_8), new Func<KeyValuePair<MongoID, int>, int>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_9));
		this.PrestigeData = profile.PrestigeData.ToDictionary(new Func<GClass2660, MongoID>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_10), new Func<GClass2660, int>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_11));
		this.VariableData = profile.ProfileVariables.Values.ToDictionary(new Func<KeyValuePair<MongoID, int>, MongoID>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_12), new Func<KeyValuePair<MongoID, int>, int>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_13));
		this.UnlockedRecipeInfo = profile.UnlockedRecipeInfo;
		this.TransferLimitData = profile.TransferLimitData;
		this.TradersInfo = profile.TradersInfo.ToDictionary(new Func<KeyValuePair<MongoID, Profile.TraderInfo>, MongoID>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_14), new Func<KeyValuePair<MongoID, Profile.TraderInfo>, TraderInfoClass>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_15));
		this.CheckedMagazines = profile.CheckedMagazines.ToDictionary(new Func<KeyValuePair<MongoID, int>, MongoID>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_16), new Func<KeyValuePair<MongoID, int>, int>(CompleteProfileDescriptorClass.Class1419.class1419_0.method_17));
		this.CheckedChambers = profile.CheckedChambers.ToList<MongoID>();
		this.Hideout = profile.Hideout;
		this.RagfairInfo = profile.RagfairInfo;
	}

	// Token: 0x04007623 RID: 30243
	[JsonProperty("_id")]
	public MongoID Id;

	// Token: 0x04007624 RID: 30244
	[JsonProperty("aid")]
	public string AccountId;

	// Token: 0x04007625 RID: 30245
	[JsonProperty("savage")]
	public MongoID? PetId;

	// Token: 0x04007626 RID: 30246
	[JsonProperty("karmaValue")]
	public float KarmaValue;

	// Token: 0x04007627 RID: 30247
	[JsonProperty("Info")]
	public ProfileInfoClass Info;

	// Token: 0x04007628 RID: 30248
	[JsonProperty("Customization")]
	public Dictionary<EBodyModelPart, MongoID> Customization = new Dictionary<EBodyModelPart, MongoID>();

	// Token: 0x04007629 RID: 30249
	[JsonProperty("Encyclopedia")]
	[GAttribute30]
	[CanBeNull]
	public Dictionary<MongoID, bool> Encyclopedia = new Dictionary<MongoID, bool>();

	// Token: 0x0400762A RID: 30250
	[JsonProperty("Health")]
	[GAttribute30]
	[CanBeNull]
	public Profile.ProfileHealthClass Health = new Profile.ProfileHealthClass();

	// Token: 0x0400762B RID: 30251
	[JsonProperty("Inventory")]
	public EFTInventoryClass Inventory;

	// Token: 0x0400762C RID: 30252
	[JsonProperty("InsuredItems")]
	public InsuredItemClass[] InsuredItems = Array.Empty<InsuredItemClass>();

	// Token: 0x0400762D RID: 30253
	[JsonProperty("Skills")]
	public SkillsDescriptorClass Skills = new SkillsDescriptorClass();

	// Token: 0x0400762E RID: 30254
	[JsonProperty("Notes")]
	public NotesManagerClass.GClass3109 Notes = new NotesManagerClass.GClass3109();

	// Token: 0x0400762F RID: 30255
	[JsonProperty("TaskConditionCounters")]
	public Dictionary<MongoID, GClass2227> TaskConditionCounters = new Dictionary<MongoID, GClass2227>();

	// Token: 0x04007630 RID: 30256
	[JsonProperty("Quests")]
	public List<QuestDataClass> QuestsData = new List<QuestDataClass>();

	// Token: 0x04007631 RID: 30257
	[JsonProperty("Achievements")]
	public Dictionary<MongoID, int> AchievementsData = new Dictionary<MongoID, int>();

	// Token: 0x04007632 RID: 30258
	[JsonProperty("Prestige")]
	public Dictionary<MongoID, int> PrestigeData = new Dictionary<MongoID, int>();

	// Token: 0x04007633 RID: 30259
	[JsonProperty("Variables")]
	public Dictionary<MongoID, int> VariableData = new Dictionary<MongoID, int>();

	// Token: 0x04007634 RID: 30260
	[JsonProperty("UnlockedInfo")]
	public Profile.GClass2208 UnlockedRecipeInfo = new Profile.GClass2208();

	// Token: 0x04007635 RID: 30261
	[JsonProperty("moneyTransferLimitData")]
	public Profile.GClass2209 TransferLimitData = new Profile.GClass2209();

	// Token: 0x04007636 RID: 30262
	[JsonProperty("Bonuses")]
	public ProfileBonusesClass[] Bonuses = Array.Empty<ProfileBonusesClass>();

	// Token: 0x04007637 RID: 30263
	[JsonProperty("Hideout")]
	[GAttribute31]
	public HideoutProfileDescriptorClass Hideout = new HideoutProfileDescriptorClass();

	// Token: 0x04007638 RID: 30264
	[JsonProperty("RagfairInfo")]
	[GAttribute31]
	public RagfairInfoClass RagfairInfo = new RagfairInfoClass();

	// Token: 0x04007639 RID: 30265
	[JsonProperty("WishList")]
	public Dictionary<MongoID, byte> WishList = new Dictionary<MongoID, byte>();

	// Token: 0x0400763A RID: 30266
	[JsonProperty("Stats")]
	public ProfileStatsClass Stats = new ProfileStatsClass();

	// Token: 0x0400763B RID: 30267
	[JsonProperty("CheckedMagazines")]
	public Dictionary<MongoID, int> CheckedMagazines = new Dictionary<MongoID, int>();

	// Token: 0x0400763C RID: 30268
	[JsonProperty("CheckedChambers")]
	public List<MongoID> CheckedChambers = new List<MongoID>();

	// Token: 0x0400763D RID: 30269
	[JsonProperty("TradersInfo")]
	public Dictionary<MongoID, TraderInfoClass> TradersInfo = new Dictionary<MongoID, TraderInfoClass>();

	// Token: 0x02002A44 RID: 10820
	[CompilerGenerated]
	[Serializable]
	public class Class1419
	{
		// Token: 0x06012965 RID: 76133 RVA: 0x00242400 File Offset: 0x00240600
		public MongoID method_0(KeyValuePair<MongoID, bool> item)
		{
			return item.Key;
		}

		// Token: 0x06012966 RID: 76134 RVA: 0x00242409 File Offset: 0x00240609
		public bool method_1(KeyValuePair<MongoID, bool> item)
		{
			return item.Value;
		}

		// Token: 0x06012967 RID: 76135 RVA: 0x00242412 File Offset: 0x00240612
		public EBodyModelPart method_2(KeyValuePair<EBodyModelPart, MongoID> item)
		{
			return item.Key;
		}

		// Token: 0x06012968 RID: 76136 RVA: 0x0024241B File Offset: 0x0024061B
		public MongoID method_3(KeyValuePair<EBodyModelPart, MongoID> item)
		{
			return item.Value;
		}

		// Token: 0x06012969 RID: 76137 RVA: 0x00242424 File Offset: 0x00240624
		public MongoID method_4(KeyValuePair<MongoID, TaskConditionCounterClass> item)
		{
			return item.Key;
		}

		// Token: 0x0601296A RID: 76138 RVA: 0x0024242D File Offset: 0x0024062D
		public GClass2227 method_5(KeyValuePair<MongoID, TaskConditionCounterClass> item)
		{
			return new GClass2227(item.Value);
		}

		// Token: 0x0601296B RID: 76139 RVA: 0x0024243B File Offset: 0x0024063B
		public MongoID method_6(KeyValuePair<MongoID, EWishlistGroup> pair)
		{
			return pair.Key;
		}

		// Token: 0x0601296C RID: 76140 RVA: 0x00242444 File Offset: 0x00240644
		public byte method_7(KeyValuePair<MongoID, EWishlistGroup> pair)
		{
			return (byte)pair.Value;
		}

		// Token: 0x0601296D RID: 76141 RVA: 0x0024244E File Offset: 0x0024064E
		public MongoID method_8(KeyValuePair<MongoID, int> pair)
		{
			return pair.Key;
		}

		// Token: 0x0601296E RID: 76142 RVA: 0x00242457 File Offset: 0x00240657
		public int method_9(KeyValuePair<MongoID, int> pair)
		{
			return pair.Value;
		}

		// Token: 0x0601296F RID: 76143 RVA: 0x00242460 File Offset: 0x00240660
		public MongoID method_10(GClass2660 data)
		{
			return data.TemplateId;
		}

		// Token: 0x06012970 RID: 76144 RVA: 0x00242468 File Offset: 0x00240668
		public int method_11(GClass2660 data)
		{
			return data.Timestamp;
		}

		// Token: 0x06012971 RID: 76145 RVA: 0x00242470 File Offset: 0x00240670
		public MongoID method_12(KeyValuePair<MongoID, int> pair)
		{
			return pair.Key;
		}

		// Token: 0x06012972 RID: 76146 RVA: 0x00242479 File Offset: 0x00240679
		public int method_13(KeyValuePair<MongoID, int> pair)
		{
			return pair.Value;
		}

		// Token: 0x06012973 RID: 76147 RVA: 0x00242482 File Offset: 0x00240682
		public MongoID method_14(KeyValuePair<MongoID, Profile.TraderInfo> pair)
		{
			return pair.Key;
		}

		// Token: 0x06012974 RID: 76148 RVA: 0x0024248B File Offset: 0x0024068B
		public TraderInfoClass method_15(KeyValuePair<MongoID, Profile.TraderInfo> pair)
		{
			return new TraderInfoClass(pair.Value);
		}

		// Token: 0x06012975 RID: 76149 RVA: 0x00242499 File Offset: 0x00240699
		public MongoID method_16(KeyValuePair<MongoID, int> pair)
		{
			return pair.Key;
		}

		// Token: 0x06012976 RID: 76150 RVA: 0x002424A2 File Offset: 0x002406A2
		public int method_17(KeyValuePair<MongoID, int> pair)
		{
			return pair.Value;
		}

		// Token: 0x0400F05E RID: 61534
		public static readonly CompleteProfileDescriptorClass.Class1419 class1419_0 = new CompleteProfileDescriptorClass.Class1419();

		// Token: 0x0400F05F RID: 61535
		public static Func<KeyValuePair<MongoID, bool>, MongoID> func_0;

		// Token: 0x0400F060 RID: 61536
		public static Func<KeyValuePair<MongoID, bool>, bool> func_1;

		// Token: 0x0400F061 RID: 61537
		public static Func<KeyValuePair<EBodyModelPart, MongoID>, EBodyModelPart> func_2;

		// Token: 0x0400F062 RID: 61538
		public static Func<KeyValuePair<EBodyModelPart, MongoID>, MongoID> func_3;

		// Token: 0x0400F063 RID: 61539
		public static Func<KeyValuePair<MongoID, TaskConditionCounterClass>, MongoID> func_4;

		// Token: 0x0400F064 RID: 61540
		public static Func<KeyValuePair<MongoID, TaskConditionCounterClass>, GClass2227> func_5;

		// Token: 0x0400F065 RID: 61541
		public static Func<KeyValuePair<MongoID, EWishlistGroup>, MongoID> func_6;

		// Token: 0x0400F066 RID: 61542
		public static Func<KeyValuePair<MongoID, EWishlistGroup>, byte> func_7;

		// Token: 0x0400F067 RID: 61543
		public static Func<KeyValuePair<MongoID, int>, MongoID> func_8;

		// Token: 0x0400F068 RID: 61544
		public static Func<KeyValuePair<MongoID, int>, int> func_9;

		// Token: 0x0400F069 RID: 61545
		public static Func<GClass2660, MongoID> func_10;

		// Token: 0x0400F06A RID: 61546
		public static Func<GClass2660, int> func_11;

		// Token: 0x0400F06B RID: 61547
		public static Func<KeyValuePair<MongoID, int>, MongoID> func_12;

		// Token: 0x0400F06C RID: 61548
		public static Func<KeyValuePair<MongoID, int>, int> func_13;

		// Token: 0x0400F06D RID: 61549
		public static Func<KeyValuePair<MongoID, Profile.TraderInfo>, MongoID> func_14;

		// Token: 0x0400F06E RID: 61550
		public static Func<KeyValuePair<MongoID, Profile.TraderInfo>, TraderInfoClass> func_15;

		// Token: 0x0400F06F RID: 61551
		public static Func<KeyValuePair<MongoID, int>, MongoID> func_16;

		// Token: 0x0400F070 RID: 61552
		public static Func<KeyValuePair<MongoID, int>, int> func_17;
	}
}
