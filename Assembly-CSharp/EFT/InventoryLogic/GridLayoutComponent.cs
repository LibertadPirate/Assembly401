using System;

namespace EFT.InventoryLogic
{
	// Token: 0x020018CE RID: 6350
	public class GridLayoutComponent : GClass3379
	{
		// Token: 0x0600C64D RID: 50765 RVA: 0x001FAF26 File Offset: 0x001F9126
		public GridLayoutComponent(Item item, GInterface391 template) : base(item)
		{
			this.Template = template;
		}

		// Token: 0x04009C15 RID: 39957
		public readonly GInterface391 Template;
	}
}
