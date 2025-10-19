using System;

namespace EFT.InventoryLogic
{
	// Token: 0x020018D6 RID: 6358
	public class KeycardComponent : GClass3379
	{
		// Token: 0x0600C664 RID: 50788 RVA: 0x001FB000 File Offset: 0x001F9200
		public KeycardComponent(Item item, GInterface394 template) : base(item)
		{
			this.Key = item.GetItemComponent<KeyComponent>();
			this.Template = template;
		}

		// Token: 0x04009C22 RID: 39970
		public readonly GInterface394 Template;

		// Token: 0x04009C23 RID: 39971
		public readonly KeyComponent Key;
	}
}
