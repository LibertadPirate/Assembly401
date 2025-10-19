using System;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000F7F RID: 3967
	[Serializable]
	public class FenceLoyaltyLevel
	{
		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x06007C43 RID: 31811 RVA: 0x001CAFB5 File Offset: 0x001C91B5
		// (set) Token: 0x06007C44 RID: 31812 RVA: 0x001CAFBD File Offset: 0x001C91BD
		public double StandingRequired { get; set; }

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x06007C45 RID: 31813 RVA: 0x001CAFC6 File Offset: 0x001C91C6
		// (set) Token: 0x06007C46 RID: 31814 RVA: 0x001CAFCE File Offset: 0x001C91CE
		public bool IsMaxLevel { get; set; }

		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x06007C47 RID: 31815 RVA: 0x001CAFD7 File Offset: 0x001C91D7
		// (set) Token: 0x06007C48 RID: 31816 RVA: 0x001CAFDF File Offset: 0x001C91DF
		public bool IsMinLevel { get; set; }

		// Token: 0x06007C49 RID: 31817 RVA: 0x001CAFE8 File Offset: 0x001C91E8
		public void Init(double minStanding, bool first, bool last)
		{
			this.StandingRequired = minStanding;
			this.IsMinLevel = first;
			this.IsMaxLevel = last;
		}

		// Token: 0x040068FE RID: 26878
		[JsonProperty("HostileBosses")]
		public readonly bool HostileBosses = true;

		// Token: 0x040068FF RID: 26879
		[JsonProperty("ScavAttackSupport")]
		public readonly bool ScavAttackSupport;

		// Token: 0x04006900 RID: 26880
		[JsonProperty("ReactOnMarkOnUnknowns")]
		public readonly bool ReactOnMarkOnUnknowns;

		// Token: 0x04006901 RID: 26881
		[JsonProperty("HostileScavs")]
		public readonly bool HostileScavs;

		// Token: 0x04006902 RID: 26882
		[JsonProperty("BotSpreadoutChance")]
		public readonly float BotSpreadoutChance;

		// Token: 0x04006903 RID: 26883
		[JsonProperty("BotGetInCoverChance")]
		public readonly float BotGetInCoverChance;

		// Token: 0x04006904 RID: 26884
		[JsonProperty("BotApplySilenceChance")]
		public readonly float BotApplySilenceChance;

		// Token: 0x04006905 RID: 26885
		[JsonProperty("BotStopChance")]
		public readonly float BotStopChance;

		// Token: 0x04006906 RID: 26886
		[JsonProperty("BotHelpChance")]
		public readonly float BotHelpChance;

		// Token: 0x04006907 RID: 26887
		[JsonProperty("BotFollowChance")]
		public readonly float BotFollowChance;

		// Token: 0x04006908 RID: 26888
		[JsonProperty("SavageCooldownModifier")]
		public readonly float SavageCooldownModifier = 1f;

		// Token: 0x04006909 RID: 26889
		[JsonProperty("ScavCaseTimeModifier")]
		public readonly float ScavCaseTimeModifier = 1f;

		// Token: 0x0400690A RID: 26890
		[JsonProperty("PaidExitCostModifier")]
		public readonly float PaidExitCostModifier = 1f;

		// Token: 0x0400690B RID: 26891
		[JsonProperty("ScavEquipmentSpawnChanceModifier")]
		public readonly float ScavEquipmentSpawnChanceModifier = 1f;

		// Token: 0x0400690C RID: 26892
		[JsonProperty("PriceModifier")]
		public readonly float PriceModifier = 1f;

		// Token: 0x0400690D RID: 26893
		[JsonProperty("ExfiltrationPriceModifier")]
		public readonly float ExfiltrationPriceModifier = 1f;

		// Token: 0x0400690E RID: 26894
		[JsonProperty("AvailableExits")]
		public readonly int AvailableExits = 2;

		// Token: 0x0400690F RID: 26895
		[JsonProperty("PriceModTaxi")]
		public readonly float PriceModTaxi = 1f;

		// Token: 0x04006910 RID: 26896
		[JsonProperty("PriceModDelivery")]
		public readonly float PriceModDelivery = 1f;

		// Token: 0x04006911 RID: 26897
		[JsonProperty("PriceModCleanUp")]
		public readonly float PriceModCleanUp = 1f;

		// Token: 0x04006912 RID: 26898
		[JsonProperty("CanInteractWithBtr")]
		public readonly bool CanInteractWithBtr = true;

		// Token: 0x04006913 RID: 26899
		[JsonProperty("DeliveryGridSize")]
		public readonly Vector3 DeliveryGridSize = new Vector3(1f, 1f, 0f);

		// Token: 0x04006914 RID: 26900
		[JsonProperty("CircleOfCultistsBonusPercent")]
		public readonly float CircleOfCultistsBonusPercent;

		// Token: 0x04006915 RID: 26901
		[JsonProperty("TransitGridSize")]
		public readonly Vector3 TransitGridSize = new Vector3(1f, 1f, 0f);
	}
}
