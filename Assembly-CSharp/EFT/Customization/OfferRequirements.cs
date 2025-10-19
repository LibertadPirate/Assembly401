using System;

namespace EFT.Customization
{
	// Token: 0x02001C7A RID: 7290
	[Serializable]
	public class OfferRequirements
	{
		// Token: 0x0400A817 RID: 43031
		public int loyaltyLevel;

		// Token: 0x0400A818 RID: 43032
		public int profileLevel;

		// Token: 0x0400A819 RID: 43033
		public int prestigeLevel;

		// Token: 0x0400A81A RID: 43034
		public float standing;

		// Token: 0x0400A81B RID: 43035
		public SkillRequirements[] skillRequirements;

		// Token: 0x0400A81C RID: 43036
		public string[] questRequirements;

		// Token: 0x0400A81D RID: 43037
		public ItemRequirements[] itemRequirements;

		// Token: 0x0400A81E RID: 43038
		public string requiredTid;

		// Token: 0x0400A81F RID: 43039
		public string[] achievementRequirements;
	}
}
