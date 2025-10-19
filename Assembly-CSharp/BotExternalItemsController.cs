using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;

// Token: 0x0200044A RID: 1098
public class BotExternalItemsController : GClass429
{
	// Token: 0x060023A3 RID: 9123 RVA: 0x0018EA21 File Offset: 0x0018CC21
	public BotExternalItemsController(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060023A4 RID: 9124 RVA: 0x0018EA35 File Offset: 0x0018CC35
	public void Activate()
	{
		this.BotOwner_0.ItemTaker.OnItemTaken += this.method_1;
		this.BotOwner_0.ItemDropper.OnItemDrop += this.method_0;
	}

	// Token: 0x060023A5 RID: 9125 RVA: 0x0018EA6F File Offset: 0x0018CC6F
	public bool HaveItemsToDrop()
	{
		return this.PickUpedItems.Count > 0;
	}

	// Token: 0x060023A6 RID: 9126 RVA: 0x0018EA7F File Offset: 0x0018CC7F
	public string GetRandomItemToDrop()
	{
		return this.PickUpedItems.RandomElement<string>();
	}

	// Token: 0x060023A7 RID: 9127 RVA: 0x0018EA8C File Offset: 0x0018CC8C
	public void method_0(Item obj)
	{
		this.PickUpedItems.Remove(obj.Id);
	}

	// Token: 0x060023A8 RID: 9128 RVA: 0x0018EAA0 File Offset: 0x0018CCA0
	public void method_1(Item obj, IPlayer itemLastOwner)
	{
		this.PickUpedItems.Add(obj.Id);
	}

	// Token: 0x060023A9 RID: 9129 RVA: 0x00305DD4 File Offset: 0x00303FD4
	public void Dispose()
	{
		if (this.BotOwner_0.ItemTaker != null)
		{
			this.BotOwner_0.ItemTaker.OnItemTaken -= this.method_1;
		}
		if (this.BotOwner_0.ItemDropper != null)
		{
			this.BotOwner_0.ItemDropper.OnItemDrop -= this.method_0;
		}
	}

	// Token: 0x0400193A RID: 6458
	[NonSerialized]
	public HashSet<string> PickUpedItems = new HashSet<string>();
}
