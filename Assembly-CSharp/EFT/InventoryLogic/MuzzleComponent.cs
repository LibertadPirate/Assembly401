using System;

namespace EFT.InventoryLogic
{
	// Token: 0x020018E8 RID: 6376
	public class MuzzleComponent : GClass3379
	{
		// Token: 0x0600C6B0 RID: 50864 RVA: 0x001FB22E File Offset: 0x001F942E
		public MuzzleComponent(Item item, GInterface400 template) : base(item)
		{
			this.Template = template;
		}

		// Token: 0x04009C47 RID: 40007
		public readonly GInterface400 Template;
	}
}
