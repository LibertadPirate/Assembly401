using System;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x020013E4 RID: 5092
	public class QteEffect
	{
		// Token: 0x17001854 RID: 6228
		// (get) Token: 0x0600A3BF RID: 41919 RVA: 0x001E4B92 File Offset: 0x001E2D92
		// (set) Token: 0x0600A3C0 RID: 41920 RVA: 0x001E4B9A File Offset: 0x001E2D9A
		[JsonProperty("Type")]
		public QteEffect.EQteRewardType Type { get; set; }

		// Token: 0x17001855 RID: 6229
		// (get) Token: 0x0600A3C1 RID: 41921 RVA: 0x001E4BA3 File Offset: 0x001E2DA3
		// (set) Token: 0x0600A3C2 RID: 41922 RVA: 0x001E4BAB File Offset: 0x001E2DAB
		[JsonProperty("SkillId")]
		public ESkillId Skill { get; set; }

		// Token: 0x17001856 RID: 6230
		// (get) Token: 0x0600A3C3 RID: 41923 RVA: 0x001E4BB4 File Offset: 0x001E2DB4
		// (set) Token: 0x0600A3C4 RID: 41924 RVA: 0x001E4BBC File Offset: 0x001E2DBC
		[JsonProperty("levelMultipliers")]
		public QteEffect.SkillExperienceMultiplierData[] SkillExpMultiplierData { get; set; }

		// Token: 0x17001857 RID: 6231
		// (get) Token: 0x0600A3C5 RID: 41925 RVA: 0x001E4BC5 File Offset: 0x001E2DC5
		// (set) Token: 0x0600A3C6 RID: 41926 RVA: 0x001E4BCD File Offset: 0x001E2DCD
		[JsonProperty("Time")]
		public float Duration { get; set; }

		// Token: 0x17001858 RID: 6232
		// (get) Token: 0x0600A3C7 RID: 41927 RVA: 0x001E4BD6 File Offset: 0x001E2DD6
		// (set) Token: 0x0600A3C8 RID: 41928 RVA: 0x001E4BDE File Offset: 0x001E2DDE
		[JsonProperty("Weight")]
		public float Weight { get; set; }

		// Token: 0x17001859 RID: 6233
		// (get) Token: 0x0600A3C9 RID: 41929 RVA: 0x001E4BE7 File Offset: 0x001E2DE7
		// (set) Token: 0x0600A3CA RID: 41930 RVA: 0x001E4BEF File Offset: 0x001E2DEF
		[JsonProperty("Result")]
		public QteEffect.EQteResultType Result { get; set; }

		// Token: 0x02002DB3 RID: 11699
		public enum EQteRewardType
		{
			// Token: 0x0400FEB7 RID: 65207
			Skill,
			// Token: 0x0400FEB8 RID: 65208
			HealthEffect,
			// Token: 0x0400FEB9 RID: 65209
			MusclePain,
			// Token: 0x0400FEBA RID: 65210
			GymArmTrauma
		}

		// Token: 0x02002DB4 RID: 11700
		public enum EQteResultType
		{
			// Token: 0x0400FEBC RID: 65212
			None,
			// Token: 0x0400FEBD RID: 65213
			Exit
		}

		// Token: 0x02002DB5 RID: 11701
		public struct SkillExperienceMultiplierData
		{
			// Token: 0x0400FEBE RID: 65214
			[JsonProperty("level")]
			public int level;

			// Token: 0x0400FEBF RID: 65215
			[JsonProperty("multiplier")]
			public float value;
		}
	}
}
