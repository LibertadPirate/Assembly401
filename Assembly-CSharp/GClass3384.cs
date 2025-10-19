using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001A42 RID: 6722
public abstract class GClass3384 : TraderControllerClass
{
	// Token: 0x0600CD57 RID: 52567 RVA: 0x001FF3C0 File Offset: 0x001FD5C0
	public GClass3384(Item rootItem, EPlayerSide side, string profileId, string name, bool canBeLocalized = true, EOwnerType type = EOwnerType.Profile) : base(rootItem, profileId, name, canBeLocalized, type)
	{
		this.Side = side;
	}

	// Token: 0x0400A012 RID: 40978
	public readonly EPlayerSide Side;
}
