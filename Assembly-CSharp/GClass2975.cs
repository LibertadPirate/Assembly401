using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020017A5 RID: 6053
public class GClass2975 : IInventoryProfileInfo
{
	// Token: 0x17001E5E RID: 7774
	// (get) Token: 0x0600BF4B RID: 48971 RVA: 0x001F6D86 File Offset: 0x001F4F86
	// (set) Token: 0x0600BF4C RID: 48972 RVA: 0x001F6D8E File Offset: 0x001F4F8E
	public Inventory InventoryInfo { get; set; }

	// Token: 0x17001E5F RID: 7775
	// (get) Token: 0x0600BF4D RID: 48973 RVA: 0x001F6D97 File Offset: 0x001F4F97
	public string ProfileId
	{
		get
		{
			return this.Gclass2974_0.Id;
		}
	}

	// Token: 0x17001E60 RID: 7776
	// (get) Token: 0x0600BF4E RID: 48974 RVA: 0x001F6DA4 File Offset: 0x001F4FA4
	public EPlayerSide Side
	{
		get
		{
			return this.Gclass2974_0.Side;
		}
	}

	// Token: 0x17001E61 RID: 7777
	// (get) Token: 0x0600BF4F RID: 48975 RVA: 0x001F6DB1 File Offset: 0x001F4FB1
	public string Nickname
	{
		get
		{
			return this.Gclass2974_0.NickName;
		}
	}

	// Token: 0x17001E62 RID: 7778
	// (get) Token: 0x0600BF50 RID: 48976 RVA: 0x001F6DBE File Offset: 0x001F4FBE
	public IInventoryProfileSkillInfo SkillsInfo { get; } = new GClass2975.Class2199();

	// Token: 0x17001E63 RID: 7779
	// (get) Token: 0x0600BF51 RID: 48977 RVA: 0x001F6DC6 File Offset: 0x001F4FC6
	// (set) Token: 0x0600BF52 RID: 48978 RVA: 0x001F6DCE File Offset: 0x001F4FCE
	public int Experience { get; set; }

	// Token: 0x17001E64 RID: 7780
	// (get) Token: 0x0600BF53 RID: 48979 RVA: 0x001F6DD7 File Offset: 0x001F4FD7
	public int MagDrillsMastering { get; }

	// Token: 0x17001E65 RID: 7781
	// (get) Token: 0x0600BF54 RID: 48980 RVA: 0x001F6DDF File Offset: 0x001F4FDF
	public Dictionary<MongoID, Profile.TraderInfo> TradersInfo { get; } = new Dictionary<MongoID, Profile.TraderInfo>();

	// Token: 0x0600BF55 RID: 48981 RVA: 0x001F6DE7 File Offset: 0x001F4FE7
	public GClass2975(GClass2974 infoContainer, Inventory inventory)
	{
		this.Gclass2974_0 = infoContainer;
		this.InventoryInfo = inventory;
	}

	// Token: 0x0600BF56 RID: 48982 RVA: 0x001F6E13 File Offset: 0x001F5013
	public void ReplaceInventory(Inventory inventory)
	{
		this.InventoryInfo = inventory;
	}

	// Token: 0x0600BF57 RID: 48983 RVA: 0x001F6E1C File Offset: 0x001F501C
	public bool ForgetInEncyclopedia(MongoID itemId)
	{
		return true;
	}

	// Token: 0x0600BF58 RID: 48984 RVA: 0x001F6E1F File Offset: 0x001F501F
	public void LearnInEncyclopedia(MongoID itemId)
	{
	}

	// Token: 0x0600BF59 RID: 48985 RVA: 0x001F6E21 File Offset: 0x001F5021
	public bool IsCheckedChambers(MongoID weaponId)
	{
		return false;
	}

	// Token: 0x0600BF5A RID: 48986 RVA: 0x001F6E24 File Offset: 0x001F5024
	public void CheckChamber(MongoID weaponId)
	{
	}

	// Token: 0x0600BF5B RID: 48987 RVA: 0x001F6E26 File Offset: 0x001F5026
	public void UnCheckChamber(MongoID weaponId)
	{
	}

	// Token: 0x0600BF5C RID: 48988 RVA: 0x001F6E28 File Offset: 0x001F5028
	public bool IsCheckedMagazines(MongoID magazineId)
	{
		return false;
	}

	// Token: 0x0600BF5D RID: 48989 RVA: 0x001F6E2B File Offset: 0x001F502B
	public void CheckMagazines(MongoID magazineId, int value)
	{
	}

	// Token: 0x0600BF5E RID: 48990 RVA: 0x001F6E2D File Offset: 0x001F502D
	public void UnCheckMagazines(MongoID magazineId)
	{
	}

	// Token: 0x0600BF5F RID: 48991 RVA: 0x001F6E2F File Offset: 0x001F502F
	public int CheckMagazinesValue(MongoID magazineId)
	{
		return 0;
	}

	// Token: 0x0600BF60 RID: 48992 RVA: 0x001F6E32 File Offset: 0x001F5032
	public void AddToCarriedQuestItems(string itemTemplateId)
	{
	}

	// Token: 0x0600BF61 RID: 48993 RVA: 0x001F6E34 File Offset: 0x001F5034
	public bool Examined(MongoID templateId)
	{
		return true;
	}

	// Token: 0x0400981B RID: 38939
	[CompilerGenerated]
	[NonSerialized]
	public Inventory Inventory_0;

	// Token: 0x0400981C RID: 38940
	[CompilerGenerated]
	[NonSerialized]
	public IInventoryProfileSkillInfo IinventoryProfileSkillInfo_0;

	// Token: 0x0400981D RID: 38941
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400981E RID: 38942
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400981F RID: 38943
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<MongoID, Profile.TraderInfo> Dictionary_0;

	// Token: 0x04009820 RID: 38944
	[NonSerialized]
	public GClass2974 Gclass2974_0;

	// Token: 0x02002FB4 RID: 12212
	public class Class2199 : IInventoryProfileSkillInfo
	{
		// Token: 0x17003101 RID: 12545
		// (get) Token: 0x060139B2 RID: 80306 RVA: 0x0024CD3E File Offset: 0x0024AF3E
		public bool IsSearchDouble
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003102 RID: 12546
		// (get) Token: 0x060139B3 RID: 80307 RVA: 0x0024CD41 File Offset: 0x0024AF41
		public float AttentionExamineValue
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17003103 RID: 12547
		// (get) Token: 0x060139B4 RID: 80308 RVA: 0x0024CD48 File Offset: 0x0024AF48
		public float AttentionEliteLuckySearchValue
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17003104 RID: 12548
		// (get) Token: 0x060139B5 RID: 80309 RVA: 0x0024CD4F File Offset: 0x0024AF4F
		public float AttentionLootSpeedValue
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17003105 RID: 12549
		// (get) Token: 0x060139B6 RID: 80310 RVA: 0x0024CD56 File Offset: 0x0024AF56
		public float SearchBuffSpeedValue
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17003106 RID: 12550
		// (get) Token: 0x060139B7 RID: 80311 RVA: 0x0024CD5D File Offset: 0x0024AF5D
		public bool IsTroubleFixingExamineMalfElite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003107 RID: 12551
		// (get) Token: 0x060139B8 RID: 80312 RVA: 0x0024CD60 File Offset: 0x0024AF60
		public bool IsMagDrillsInstantCheck
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003108 RID: 12552
		// (get) Token: 0x060139B9 RID: 80313 RVA: 0x0024CD63 File Offset: 0x0024AF63
		public int MagDrillsLevel
		{
			get
			{
				return 0;
			}
		}
	}
}
