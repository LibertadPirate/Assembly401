using System;

namespace EFT.InventoryLogic
{
	// Token: 0x02001900 RID: 6400
	public class UnlootableComponent : GClass3379
	{
		// Token: 0x0600C730 RID: 50992 RVA: 0x001FB671 File Offset: 0x001F9871
		public UnlootableComponent(Item item, IUnlootableComponentTemplate template) : base(item)
		{
			this.Template = template;
		}

		// Token: 0x0600C731 RID: 50993 RVA: 0x005501C4 File Offset: 0x0054E3C4
		public bool IsUnlootableFrom(IContainer container)
		{
			if (!container.ID.Contains(this.Template.SlotName))
			{
				return false;
			}
			GClass3384 gclass = container.ParentItem.Owner as GClass3384;
			return gclass != null && this.Template.Side.CheckSide(gclass.Side);
		}

		// Token: 0x04009C6D RID: 40045
		public readonly IUnlootableComponentTemplate Template;
	}
}
