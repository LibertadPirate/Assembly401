using System;

namespace EFT.Quests
{
	// Token: 0x02002166 RID: 8550
	public class ConditionWeaponAssembly : ConditionItem, GInterface516
	{
		// Token: 0x17002C1F RID: 11295
		// (get) Token: 0x06010A0D RID: 68109 RVA: 0x00634B64 File Offset: 0x00632D64
		public override string FormattedDescription
		{
			get
			{
				return string.Format(base.FormattedDescription, new object[]
				{
					this.durability,
					this.ergonomics,
					this.baseAccuracy,
					this.recoil,
					this.muzzleVelocity,
					this.height,
					this.magazineCapacity,
					this.width,
					this.weight,
					this.effectiveDistance,
					this.emptyTacticalSlot
				});
			}
		}

		// Token: 0x0400CC48 RID: 52296
		public GClass4021 durability;

		// Token: 0x0400CC49 RID: 52297
		public GClass4021 ergonomics;

		// Token: 0x0400CC4A RID: 52298
		public GClass4021 baseAccuracy;

		// Token: 0x0400CC4B RID: 52299
		public GClass4021 recoil;

		// Token: 0x0400CC4C RID: 52300
		public GClass4021 muzzleVelocity;

		// Token: 0x0400CC4D RID: 52301
		public GClass4021 height;

		// Token: 0x0400CC4E RID: 52302
		public GClass4021 magazineCapacity;

		// Token: 0x0400CC4F RID: 52303
		public GClass4021 width;

		// Token: 0x0400CC50 RID: 52304
		public GClass4021 weight;

		// Token: 0x0400CC51 RID: 52305
		public GClass4021 effectiveDistance;

		// Token: 0x0400CC52 RID: 52306
		public GClass4021 emptyTacticalSlot;

		// Token: 0x0400CC53 RID: 52307
		public string[] hasItemFromCategory;

		// Token: 0x0400CC54 RID: 52308
		public string[] containsItems;
	}
}
