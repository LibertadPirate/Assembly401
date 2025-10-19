using System;

namespace EFT.InventoryLogic
{
	// Token: 0x020018B9 RID: 6329
	public class BarrelComponent : GClass3379
	{
		// Token: 0x0600C5EE RID: 50670 RVA: 0x001FAB9E File Offset: 0x001F8D9E
		public BarrelComponent(Item item, GInterface384 template) : base(item)
		{
			this.Template = template;
		}

		// Token: 0x04009BE4 RID: 39908
		public readonly GInterface384 Template;
	}
}
