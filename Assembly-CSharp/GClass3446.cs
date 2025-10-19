using System;
using System.Linq;
using EFT.InventoryLogic;

// Token: 0x02001AC2 RID: 6850
public abstract class GClass3446
{
	// Token: 0x0600D0F9 RID: 53497 RVA: 0x00201AC7 File Offset: 0x001FFCC7
	public static bool IsPersonalizedOwner(this EOwnerType ownerType)
	{
		return GClass3446.EownerType_0.Contains(ownerType);
	}

	// Token: 0x0400A22A RID: 41514
	[NonSerialized]
	public static EOwnerType[] EownerType_0 = new EOwnerType[]
	{
		EOwnerType.Profile,
		EOwnerType.Mail,
		EOwnerType.Trader,
		EOwnerType.RagFair
	};
}
