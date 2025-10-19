using System;
using EFT.InventoryLogic;

// Token: 0x02001923 RID: 6435
public class GClass1563 : InventoryError
{
	// Token: 0x0600C7D7 RID: 51159 RVA: 0x001FBCB5 File Offset: 0x001F9EB5
	public override string ToString()
	{
		return "ragfair/container_must_be_empty_notification";
	}

	// Token: 0x0600C7D8 RID: 51160 RVA: 0x001FBCBC File Offset: 0x001F9EBC
	public override string GetLocalizedDescription()
	{
		return this.ToString().Localized(null);
	}

	// Token: 0x04009C9F RID: 40095
	public const string CONTAINER_MUST_BE_EMPTY = "ragfair/container_must_be_empty_notification";
}
