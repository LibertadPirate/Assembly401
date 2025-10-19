using System;
using EFT.InventoryLogic;

// Token: 0x02001922 RID: 6434
public class GClass1562 : InventoryError
{
	// Token: 0x0600C7D4 RID: 51156 RVA: 0x001FBC98 File Offset: 0x001F9E98
	public GClass1562(IAmmoContainer container)
	{
		this.IammoContainer_0 = container;
	}

	// Token: 0x0600C7D5 RID: 51157 RVA: 0x00551D90 File Offset: 0x0054FF90
	public override string ToString()
	{
		IAmmoContainer iammoContainer_ = this.IammoContainer_0;
		if (iammoContainer_ is MagazineItemClass)
		{
			return "InventoryError/MagIsEmpty";
		}
		if (!(iammoContainer_ is AmmoBox))
		{
			throw new ArgumentOutOfRangeException();
		}
		return "InventoryError/AmmoBoxIsEmpty";
	}

	// Token: 0x0600C7D6 RID: 51158 RVA: 0x001FBCA7 File Offset: 0x001F9EA7
	public override string GetLocalizedDescription()
	{
		return this.ToString().Localized(null);
	}

	// Token: 0x04009C9E RID: 40094
	[NonSerialized]
	public IAmmoContainer IammoContainer_0;
}
