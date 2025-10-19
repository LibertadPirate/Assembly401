using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02000D52 RID: 3410
public class GClass1416 : GInterface214
{
	// Token: 0x06006904 RID: 26884 RVA: 0x00429738 File Offset: 0x00427938
	public GClass1416(GClass2213 descriptor)
	{
		this.AccountId = descriptor.AccountId;
		this.Info = descriptor.Info;
		this.Equipment = descriptor.Equipment.ToEquipment();
		this.Skills = new SkillManager(descriptor.Skills);
		this.Customization = new GClass2197(descriptor.Customization);
		this.FavoriteItems = Singleton<ItemFactoryClass>.Instance.FlatItemsToStash(descriptor.FavoriteItems);
		this.ItemController = new TraderControllerClass(this.FavoriteItems, MongoID.Generate(true), "favoriteItemsController", true, EOwnerType.Profile);
		this.AchievementsData = descriptor.AchievementsData;
		this.PmcStats = new GClass789(descriptor.PmcStats);
		this.ScavStats = new GClass789(descriptor.ScavStats);
		this.OverallCounters = this.PmcStats.Eft.OverallCounters.SumCounters(this.ScavStats.Eft.OverallCounters);
		this.HideoutData = descriptor.HideoutData;
	}

	// Token: 0x17000ECF RID: 3791
	// (get) Token: 0x06006905 RID: 26885 RVA: 0x00429834 File Offset: 0x00427A34
	public LastPlayerStateClass PlayerVisualRepresentation
	{
		get
		{
			if (this.LastPlayerStateClass != null)
			{
				return this.LastPlayerStateClass;
			}
			this.LastPlayerStateClass = new LastPlayerStateClass(new GClass1410
			{
				Nickname = this.Info.Nickname,
				Level = InfoClass.GetLevel(this.Info.Experience),
				PrestigeLevel = this.Info.PrestigeLevel,
				MemberCategory = this.Info.MemberCategory,
				SelectedMemberCategory = this.Info.SelectedMemberCategory,
				Side = this.Info.Side
			}, this.Customization, this.Equipment);
			return this.LastPlayerStateClass;
		}
	}

	// Token: 0x17000ED0 RID: 3792
	// (get) Token: 0x06006906 RID: 26886 RVA: 0x001BDF31 File Offset: 0x001BC131
	public string ProfileId
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x17000ED1 RID: 3793
	// (get) Token: 0x06006907 RID: 26887 RVA: 0x001BDF38 File Offset: 0x001BC138
	public string Nickname
	{
		get
		{
			return this.Info.Nickname;
		}
	}

	// Token: 0x17000ED2 RID: 3794
	// (get) Token: 0x06006908 RID: 26888 RVA: 0x001BDF45 File Offset: 0x001BC145
	public EPlayerSide Side
	{
		get
		{
			return this.Info.Side;
		}
	}

	// Token: 0x17000ED3 RID: 3795
	// (get) Token: 0x06006909 RID: 26889 RVA: 0x001BDF52 File Offset: 0x001BC152
	public int PrestigeLevel
	{
		get
		{
			return this.Info.PrestigeLevel;
		}
	}

	// Token: 0x04005C75 RID: 23669
	public readonly string AccountId;

	// Token: 0x04005C76 RID: 23670
	public readonly GClass1416.GClass1417 Info;

	// Token: 0x04005C77 RID: 23671
	public readonly SkillManager Skills;

	// Token: 0x04005C78 RID: 23672
	public readonly SessionCountersClass OverallCounters;

	// Token: 0x04005C79 RID: 23673
	public readonly StashItemClass FavoriteItems;

	// Token: 0x04005C7A RID: 23674
	public readonly InventoryEquipment Equipment;

	// Token: 0x04005C7B RID: 23675
	public readonly GClass2197 Customization;

	// Token: 0x04005C7C RID: 23676
	public readonly TraderControllerClass ItemController;

	// Token: 0x04005C7D RID: 23677
	public readonly IReadOnlyDictionary<MongoID, int> AchievementsData;

	// Token: 0x04005C7E RID: 23678
	public readonly GClass789 PmcStats;

	// Token: 0x04005C7F RID: 23679
	public readonly GClass789 ScavStats;

	// Token: 0x04005C80 RID: 23680
	public readonly GClass2212 HideoutData;

	// Token: 0x04005C81 RID: 23681
	[NonSerialized]
	public LastPlayerStateClass LastPlayerStateClass;

	// Token: 0x0200277F RID: 10111
	public class GClass1417
	{
		// Token: 0x0400E504 RID: 58628
		[JsonProperty("Nickname")]
		public string Nickname;

		// Token: 0x0400E505 RID: 58629
		[JsonProperty("Side")]
		public EPlayerSide Side;

		// Token: 0x0400E506 RID: 58630
		[JsonProperty("Experience")]
		public int Experience;

		// Token: 0x0400E507 RID: 58631
		[JsonProperty("PrestigeLevel")]
		public int PrestigeLevel;

		// Token: 0x0400E508 RID: 58632
		[JsonProperty("MemberCategory")]
		public EMemberCategory MemberCategory;

		// Token: 0x0400E509 RID: 58633
		[JsonProperty("SelectedMemberCategory")]
		public EMemberCategory SelectedMemberCategory;

		// Token: 0x0400E50A RID: 58634
		[JsonProperty("RegistrationDate")]
		public int RegistrationDate;
	}
}
