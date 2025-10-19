using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020011B6 RID: 4534
public class GClass2240 : GClass2239
{
	// Token: 0x06008E92 RID: 36498 RVA: 0x001D78A6 File Offset: 0x001D5AA6
	public GClass2240() : base(true)
	{
	}

	// Token: 0x06008E93 RID: 36499 RVA: 0x001D78AF File Offset: 0x001D5AAF
	public override bool IsItemKnown(Item item, ItemAddress itemAddress = null)
	{
		return true;
	}

	// Token: 0x06008E94 RID: 36500 RVA: 0x001D78B2 File Offset: 0x001D5AB2
	public override bool TryFindChangedContainer(ItemAddress address, out GClass1802 changedContainer)
	{
		changedContainer = null;
		return false;
	}

	// Token: 0x06008E95 RID: 36501 RVA: 0x001D78B8 File Offset: 0x001D5AB8
	public override EObserverItemState GetObserverItemState(Item item, ItemAddress address)
	{
		return EObserverItemState.Known;
	}

	// Token: 0x04007669 RID: 30313
	public static readonly GClass2240 Instance = new GClass2240();
}
