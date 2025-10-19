using System;
using System.Collections.Generic;
using EFT;
using EFT.UI.Ragfair;
using Newtonsoft.Json;

// Token: 0x0200125E RID: 4702
public class ProfileChangesPocoClass
{
	// Token: 0x04007BBF RID: 31679
	[JsonProperty("experience")]
	public int Experience;

	// Token: 0x04007BC0 RID: 31680
	[JsonProperty("items")]
	public GClass2337 Stash;

	// Token: 0x04007BC1 RID: 31681
	[JsonProperty("quests")]
	public RawQuestClass[] Quests;

	// Token: 0x04007BC2 RID: 31682
	[JsonProperty("repeatableQuests")]
	public DailyQuestClass[] RepeatableQuests;

	// Token: 0x04007BC3 RID: 31683
	[JsonProperty("ragFairOffers")]
	public Offer[] RagFairOffers;

	// Token: 0x04007BC4 RID: 31684
	[JsonProperty("traderRelations")]
	public Dictionary<string, TraderData> TradersData;

	// Token: 0x04007BC5 RID: 31685
	[JsonProperty("recipeUnlocked")]
	public Dictionary<string, bool> UnlockedRecipes;

	// Token: 0x04007BC6 RID: 31686
	[JsonProperty("production")]
	public Dictionary<string, HideoutProductionsDataClass> Production;

	// Token: 0x04007BC7 RID: 31687
	[JsonProperty("improvements")]
	public Dictionary<string, HideoutImprovementsDataClass> Improvements;

	// Token: 0x04007BC8 RID: 31688
	[JsonProperty("skills")]
	public SkillsDescriptorClass Skills;

	// Token: 0x04007BC9 RID: 31689
	[JsonProperty("questsStatus")]
	public QuestDataClass[] QuestsStatus;

	// Token: 0x04007BCA RID: 31690
	[JsonProperty("changedHideoutStashes")]
	public Dictionary<EAreaType, HideoutAreaStashInfo> HideoutAreaStashes;

	// Token: 0x04007BCB RID: 31691
	[JsonProperty("moneyTransferLimitData")]
	public TransferLimitsData TransferLimitsData;
}
