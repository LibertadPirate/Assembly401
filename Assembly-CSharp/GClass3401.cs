using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001A8D RID: 6797
public class GClass3401 : IDestroyResult, IRaiseEvents, IRollback
{
	// Token: 0x17002350 RID: 9040
	// (get) Token: 0x0600CFD5 RID: 53205 RVA: 0x0020090F File Offset: 0x001FEB0F
	public ItemAddress From { get; }

	// Token: 0x17002351 RID: 9041
	// (get) Token: 0x0600CFD6 RID: 53206 RVA: 0x00200917 File Offset: 0x001FEB17
	public ItemAddress To
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17002352 RID: 9042
	// (get) Token: 0x0600CFD7 RID: 53207 RVA: 0x0020091A File Offset: 0x001FEB1A
	public bool ItemsDestroyRequired
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17002353 RID: 9043
	// (get) Token: 0x0600CFD8 RID: 53208 RVA: 0x0020091D File Offset: 0x001FEB1D
	public bool DestroysMainItem
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17002354 RID: 9044
	// (get) Token: 0x0600CFD9 RID: 53209 RVA: 0x00200920 File Offset: 0x001FEB20
	public IEnumerable<DestroyedItemsStruct> ItemsToDestroy { get; }

	// Token: 0x0600CFDA RID: 53210 RVA: 0x00200928 File Offset: 0x001FEB28
	public GClass3401(Item item, ItemAddress from)
	{
		this.DestroyedItemsStruct = new DestroyedItemsStruct(item, item.StackObjectsCount, 0);
		this.From = from;
		this.ItemsToDestroy = this.DestroyedItemsStruct.ToEnumerable<DestroyedItemsStruct>();
	}

	// Token: 0x0600CFDB RID: 53211 RVA: 0x0020095B File Offset: 0x001FEB5B
	public bool Contains(Item item, out DestroyedItemsStruct numberToDestroy)
	{
		if (this.DestroyedItemsStruct.Item == item)
		{
			numberToDestroy = this.DestroyedItemsStruct;
			return true;
		}
		numberToDestroy = default(DestroyedItemsStruct);
		return false;
	}

	// Token: 0x0600CFDC RID: 53212 RVA: 0x00200981 File Offset: 0x001FEB81
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0600CFDD RID: 53213 RVA: 0x00200984 File Offset: 0x001FEB84
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600CFDE RID: 53214 RVA: 0x00200986 File Offset: 0x001FEB86
	public void RollBack()
	{
	}

	// Token: 0x0400A169 RID: 41321
	[NonSerialized]
	public DestroyedItemsStruct DestroyedItemsStruct;

	// Token: 0x0400A16A RID: 41322
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A16B RID: 41323
	[CompilerGenerated]
	[NonSerialized]
	public IEnumerable<DestroyedItemsStruct> Ienumerable_0;
}
