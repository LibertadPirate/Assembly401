using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x0200145A RID: 5210
	[Serializable]
	public class BodyPartBuffRequirement : Requirement
	{
		// Token: 0x17001917 RID: 6423
		// (get) Token: 0x0600A6E2 RID: 42722 RVA: 0x001E6CEF File Offset: 0x001E4EEF
		public override ERequirementType Type
		{
			get
			{
				return ERequirementType.BodyPartBuff;
			}
		}

		// Token: 0x17001918 RID: 6424
		// (get) Token: 0x0600A6E3 RID: 42723 RVA: 0x001E6CF3 File Offset: 0x001E4EF3
		[JsonIgnore]
		public EBodyPart EBodyPart_0
		{
			get
			{
				return (EBodyPart)Enum.Parse(typeof(EBodyPart), this.BodyPart);
			}
		}

		// Token: 0x17001919 RID: 6425
		// (get) Token: 0x0600A6E4 RID: 42724 RVA: 0x001E6D0F File Offset: 0x001E4F0F
		public override bool Fulfilled
		{
			get
			{
				return this.method_0() == !this.Excluded;
			}
		}

		// Token: 0x0600A6E5 RID: 42725 RVA: 0x001E6D22 File Offset: 0x001E4F22
		public bool method_0()
		{
			return this.HealthController.GetAllActiveEffects(this.EBodyPart_0).Select(new Func<IEffect, bool>(this.method_1)).FirstOrDefault<bool>();
		}

		// Token: 0x0600A6E6 RID: 42726 RVA: 0x001E6D4B File Offset: 0x001E4F4B
		public void Test(HealthControllerClass healthController)
		{
			this.HealthController = healthController;
		}

		// Token: 0x0600A6E8 RID: 42728 RVA: 0x001E6D5C File Offset: 0x001E4F5C
		[CompilerGenerated]
		public bool method_1(IEffect effect)
		{
			return effect.Type.ToString() == this.EffectName;
		}

		// Token: 0x04008700 RID: 34560
		[JsonProperty("EffectName")]
		public string EffectName;

		// Token: 0x04008701 RID: 34561
		[JsonProperty("BodyPart")]
		public string BodyPart;

		// Token: 0x04008702 RID: 34562
		[JsonProperty("Excluded")]
		public bool Excluded;

		// Token: 0x04008703 RID: 34563
		[NonSerialized]
		public HealthControllerClass HealthController;
	}
}
