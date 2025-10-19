using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;

// Token: 0x0200119B RID: 4507
public class GClass2212
{
	// Token: 0x06008E1A RID: 36378 RVA: 0x001D7530 File Offset: 0x001D5730
	public GClass2212(HideoutProfileDescriptorClass info, Dictionary<EAreaType, CompoundItem> areasStashes, CompoundItem customizationStash, bool isGuest, string ownerAccountId, string ownerName = "")
	{
		this.Info = info;
		this.AreasStashes = areasStashes;
		this.CustomizationStash = customizationStash;
		this.IsGuest = isGuest;
		this.OwnerName = ownerName;
		this.OwnerAccountId = ownerAccountId;
	}

	// Token: 0x040075BC RID: 30140
	public readonly Dictionary<EAreaType, CompoundItem> AreasStashes;

	// Token: 0x040075BD RID: 30141
	public readonly CompoundItem CustomizationStash;

	// Token: 0x040075BE RID: 30142
	public readonly HideoutProfileDescriptorClass Info;

	// Token: 0x040075BF RID: 30143
	public readonly bool IsGuest;

	// Token: 0x040075C0 RID: 30144
	public readonly string OwnerName;

	// Token: 0x040075C1 RID: 30145
	public readonly string OwnerAccountId;
}
