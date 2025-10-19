using System;
using EFT.InventoryLogic;

// Token: 0x0200191C RID: 6428
public class GClass1556 : InventoryError
{
	// Token: 0x0600C7C5 RID: 51141 RVA: 0x001FBB46 File Offset: 0x001F9D46
	public GClass1556(Slot slot)
	{
		this.Slot = slot;
	}

	// Token: 0x0600C7C6 RID: 51142 RVA: 0x001FBB55 File Offset: 0x001F9D55
	public override string ToString()
	{
		string str = "Cannot modify vital part ";
		Slot slot = this.Slot;
		return str + ((slot != null) ? slot.ToString() : null) + " in raid";
	}

	// Token: 0x0600C7C7 RID: 51143 RVA: 0x001FBB78 File Offset: 0x001F9D78
	public override string GetLocalizedDescription()
	{
		return "Inventory Errors/Not moddable in raid".Localized(null);
	}

	// Token: 0x04009C95 RID: 40085
	public readonly Slot Slot;
}
