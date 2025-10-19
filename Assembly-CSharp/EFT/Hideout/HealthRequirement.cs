using System;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x02001459 RID: 5209
	[Serializable]
	public class HealthRequirement : Requirement
	{
		// Token: 0x17001915 RID: 6421
		// (get) Token: 0x0600A6DE RID: 42718 RVA: 0x001E6CA2 File Offset: 0x001E4EA2
		public override ERequirementType Type
		{
			get
			{
				return ERequirementType.Health;
			}
		}

		// Token: 0x17001916 RID: 6422
		// (get) Token: 0x0600A6DF RID: 42719 RVA: 0x001E6CA5 File Offset: 0x001E4EA5
		public override bool Fulfilled
		{
			get
			{
				return this.HealthController.Energy.Current >= (float)this.EnergyValue && this.HealthController.Hydration.Current >= (float)this.HydrationValue;
			}
		}

		// Token: 0x0600A6E0 RID: 42720 RVA: 0x001E6CDE File Offset: 0x001E4EDE
		public void Test(HealthControllerClass healthController)
		{
			this.HealthController = healthController;
		}

		// Token: 0x040086FD RID: 34557
		[JsonProperty("Energy")]
		public int EnergyValue;

		// Token: 0x040086FE RID: 34558
		[JsonProperty("Hydration")]
		public int HydrationValue;

		// Token: 0x040086FF RID: 34559
		[NonSerialized]
		public HealthControllerClass HealthController;
	}
}
