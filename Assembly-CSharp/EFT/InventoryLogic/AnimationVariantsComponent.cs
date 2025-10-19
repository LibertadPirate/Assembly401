using System;

namespace EFT.InventoryLogic
{
	// Token: 0x020018B2 RID: 6322
	public class AnimationVariantsComponent : GClass3379
	{
		// Token: 0x17001F80 RID: 8064
		// (get) Token: 0x0600C5B6 RID: 50614 RVA: 0x001FA97E File Offset: 0x001F8B7E
		public int VariantsNumber
		{
			get
			{
				return this.IanimationVariantsComponentTemplate_0.AnimationVariantsNumber;
			}
		}

		// Token: 0x0600C5B7 RID: 50615 RVA: 0x001FA98B File Offset: 0x001F8B8B
		public AnimationVariantsComponent(Item item, IAnimationVariantsComponentTemplate template) : base(item)
		{
			this.IanimationVariantsComponentTemplate_0 = template;
		}

		// Token: 0x04009BD0 RID: 39888
		[NonSerialized]
		public IAnimationVariantsComponentTemplate IanimationVariantsComponentTemplate_0;
	}
}
