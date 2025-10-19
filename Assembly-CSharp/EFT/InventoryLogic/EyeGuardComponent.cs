using System;

namespace EFT.InventoryLogic
{
	// Token: 0x02001952 RID: 6482
	public class EyeGuardComponent : GClass3379
	{
		// Token: 0x0600C906 RID: 51462 RVA: 0x001FCB02 File Offset: 0x001FAD02
		public EyeGuardComponent(Item item, AuxiliaryModTemplateClass template) : base(item)
		{
			this.Template = template;
		}

		// Token: 0x04009D7D RID: 40317
		public readonly AuxiliaryModTemplateClass Template;
	}
}
