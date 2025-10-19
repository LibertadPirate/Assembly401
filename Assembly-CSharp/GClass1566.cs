using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001926 RID: 6438
public class GClass1566 : InventoryError
{
	// Token: 0x0600C7E0 RID: 51168 RVA: 0x001FBD28 File Offset: 0x001F9F28
	public GClass1566(Item item, EObserverItemState state)
	{
		this.Item_0 = item;
		this.EobserverItemState_0 = state;
	}

	// Token: 0x0600C7E1 RID: 51169 RVA: 0x001FBD3E File Offset: 0x001F9F3E
	public override string ToString()
	{
		return string.Format("({0}) Cannot manipulate unknown or not found item.\r\nItemState: {1} Item: {2}", base.GetType().Name, this.EobserverItemState_0, this.Item_0);
	}

	// Token: 0x0600C7E2 RID: 51170 RVA: 0x001FBD66 File Offset: 0x001F9F66
	public override string GetLocalizedDescription()
	{
		return "InventoryError/UnknownItemManipulation".Localized(null);
	}

	// Token: 0x04009CA3 RID: 40099
	[NonSerialized]
	public const string String_0 = "InventoryError/UnknownItemManipulation";

	// Token: 0x04009CA4 RID: 40100
	[NonSerialized]
	public Item Item_0;

	// Token: 0x04009CA5 RID: 40101
	[NonSerialized]
	public EObserverItemState EobserverItemState_0;
}
