using System;
using System.Threading;
using EFT.Quests;
using Newtonsoft.Json;
using UnityEngine.UI;

// Token: 0x020015D0 RID: 5584
public class GClass4050 : QuestRewardDataClass
{
	// Token: 0x0600B0AC RID: 45228 RVA: 0x005154DC File Offset: 0x005136DC
	[JsonConstructor]
	public GClass4050([JsonProperty("type")] ERewardType type, [JsonProperty("gameMode")] GClass4050.ERewardGameMode[] gameModes, [JsonProperty("illustrationConfig")] GClass4050.Struct817 extraData, [JsonProperty("target")] string target, [JsonProperty("traderId")] string traderId, [JsonProperty("loyaltyLevel")] int loyaltyLevel, [JsonProperty("value")] float value, [JsonProperty("findInRaid")] bool findInRaid, [JsonProperty("items")] FlatItemsDataClass[] items, [JsonProperty("unknown")] bool unknown)
	{
		this.type = type;
		this.GameMode = (GClass4050.ERewardGameMode)0;
		this.String_0 = extraData.IconUrl;
		this.String_1 = extraData.ImageUrl;
		this.IsBigImage = extraData.IsBigImage;
		foreach (GClass4050.ERewardGameMode erewardGameMode in gameModes)
		{
			this.GameMode |= erewardGameMode;
		}
		this.target = target;
		this.traderId = traderId;
		this.loyaltyLevel = loyaltyLevel;
		this.value = value;
		this.findInRaid = findInRaid;
		this.items = items;
		this.unknown = unknown;
	}

	// Token: 0x0600B0AD RID: 45229 RVA: 0x001ED8F1 File Offset: 0x001EBAF1
	public void GetAndAssignIcon(GInterface221 session, Image image, bool resetImage, CancellationToken cancellationToken)
	{
		session.LoadAndAssignSprite(this.String_0, image, resetImage, cancellationToken).HandleExceptions();
	}

	// Token: 0x0600B0AE RID: 45230 RVA: 0x001ED908 File Offset: 0x001EBB08
	public void GetAndAssignImage(GInterface221 session, Image image, bool resetImage, CancellationToken cancellationToken)
	{
		session.LoadAndAssignSprite(this.String_1, image, resetImage, cancellationToken).HandleExceptions();
	}

	// Token: 0x04008F16 RID: 36630
	public readonly GClass4050.ERewardGameMode GameMode;

	// Token: 0x04008F17 RID: 36631
	[NonSerialized]
	public string String_0;

	// Token: 0x04008F18 RID: 36632
	[NonSerialized]
	public string String_1;

	// Token: 0x04008F19 RID: 36633
	public readonly bool IsBigImage;

	// Token: 0x02002F28 RID: 12072
	public readonly struct Struct817
	{
		// Token: 0x0601383F RID: 79935 RVA: 0x0024BE2E File Offset: 0x0024A02E
		[JsonConstructor]
		public Struct817([JsonProperty("image")] string iconUrl, [JsonProperty("bigImage")] string imageUrl, [JsonProperty("isBigImage")] bool isBigImage)
		{
			this.IconUrl = iconUrl;
			this.ImageUrl = imageUrl;
			this.IsBigImage = isBigImage;
		}

		// Token: 0x0401047A RID: 66682
		public readonly string IconUrl;

		// Token: 0x0401047B RID: 66683
		public readonly string ImageUrl;

		// Token: 0x0401047C RID: 66684
		public readonly bool IsBigImage;
	}

	// Token: 0x02002F29 RID: 12073
	[Flags]
	public enum ERewardGameMode
	{
		// Token: 0x0401047E RID: 66686
		[GAttribute24("regular")]
		EFT_PvP = 1,
		// Token: 0x0401047F RID: 66687
		[GAttribute24("pve")]
		EFT_PvE = 2,
		// Token: 0x04010480 RID: 66688
		[GAttribute24("arena")]
		Arena = 4,
		// Token: 0x04010481 RID: 66689
		[GAttribute24("season")]
		Season = 8
	}
}
