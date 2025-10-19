using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001A8F RID: 6799
public class GClass3403 : IDestroyResult, IRaiseEvents, IRollback
{
	// Token: 0x1700235A RID: 9050
	// (get) Token: 0x0600CFE9 RID: 53225 RVA: 0x002009B4 File Offset: 0x001FEBB4
	public ItemAddress From { get; }

	// Token: 0x1700235B RID: 9051
	// (get) Token: 0x0600CFEA RID: 53226 RVA: 0x002009BC File Offset: 0x001FEBBC
	public ItemAddress To { get; }

	// Token: 0x1700235C RID: 9052
	// (get) Token: 0x0600CFEB RID: 53227 RVA: 0x002009C4 File Offset: 0x001FEBC4
	public bool ItemsDestroyRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700235D RID: 9053
	// (get) Token: 0x0600CFEC RID: 53228 RVA: 0x002009C7 File Offset: 0x001FEBC7
	public bool DestroysMainItem
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700235E RID: 9054
	// (get) Token: 0x0600CFED RID: 53229 RVA: 0x002009CA File Offset: 0x001FEBCA
	public IEnumerable<DestroyedItemsStruct> ItemsToDestroy
	{
		get
		{
			GClass3403.Class2476 @class = new GClass3403.Class2476(-2);
			@class.gclass3403_0 = this;
			return @class;
		}
	}

	// Token: 0x0600CFEE RID: 53230 RVA: 0x00568AB8 File Offset: 0x00566CB8
	public GClass3403(Item item, int numberToTransfer, [CanBeNull] GInterface416 from, [CanBeNull] ItemAddress to)
	{
		this.Item_0 = item;
		this.Ginterface416_0 = from;
		this.From = item.CurrentAddress;
		this.To = to;
		ItemAddress to2 = this.To;
		this.Ginterface416_1 = (((to2 != null) ? to2.GetOwnerOrNull() : null) as GInterface416);
		this.DestroyedItemsStruct = new DestroyedItemsStruct(item, 0, numberToTransfer);
	}

	// Token: 0x0600CFEF RID: 53231 RVA: 0x002009DA File Offset: 0x001FEBDA
	public bool Contains(Item item, out DestroyedItemsStruct numberToDestroy)
	{
		numberToDestroy = this.DestroyedItemsStruct;
		return this.Item_0 == item;
	}

	// Token: 0x0600CFF0 RID: 53232 RVA: 0x002009F1 File Offset: 0x001FEBF1
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0600CFF1 RID: 53233 RVA: 0x002009F4 File Offset: 0x001FEBF4
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600CFF2 RID: 53234 RVA: 0x002009F6 File Offset: 0x001FEBF6
	public void RollBack()
	{
		GInterface416 ginterface416_ = this.Ginterface416_0;
		if (ginterface416_ != null)
		{
			ginterface416_.AddDiscardLimits(this.Item_0, this.ItemsToDestroy);
		}
		GInterface416 ginterface416_2 = this.Ginterface416_1;
		if (ginterface416_2 == null)
		{
			return;
		}
		ginterface416_2.SubtractFromDiscardLimits(this.Item_0, this.ItemsToDestroy);
	}

	// Token: 0x0400A16C RID: 41324
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A16D RID: 41325
	[NonSerialized]
	public DestroyedItemsStruct DestroyedItemsStruct;

	// Token: 0x0400A16E RID: 41326
	[CanBeNull]
	[NonSerialized]
	public GInterface416 Ginterface416_0;

	// Token: 0x0400A16F RID: 41327
	[CanBeNull]
	[NonSerialized]
	public GInterface416 Ginterface416_1;

	// Token: 0x0400A170 RID: 41328
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A171 RID: 41329
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_1;
}
