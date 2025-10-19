using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001A90 RID: 6800
public class GClass3404 : IExecute, IRollback, IDestroyResult, IRaiseEvents
{
	// Token: 0x1700235F RID: 9055
	// (get) Token: 0x0600CFF3 RID: 53235 RVA: 0x00200A31 File Offset: 0x001FEC31
	public bool ItemsDestroyRequired { get; }

	// Token: 0x17002360 RID: 9056
	// (get) Token: 0x0600CFF4 RID: 53236 RVA: 0x00200A39 File Offset: 0x001FEC39
	public ItemAddress From { get; }

	// Token: 0x17002361 RID: 9057
	// (get) Token: 0x0600CFF5 RID: 53237 RVA: 0x00200A41 File Offset: 0x001FEC41
	public ItemAddress To { get; }

	// Token: 0x17002362 RID: 9058
	// (get) Token: 0x0600CFF6 RID: 53238 RVA: 0x00200A49 File Offset: 0x001FEC49
	public IEnumerable<DestroyedItemsStruct> ItemsToDestroy
	{
		get
		{
			GClass3404.Class2477 @class = new GClass3404.Class2477(-2);
			@class.gclass3404_0 = this;
			return @class;
		}
	}

	// Token: 0x0600CFF7 RID: 53239 RVA: 0x00568B18 File Offset: 0x00566D18
	public GClass3404(Item item, int originalStackSize, GInterface416 from, [CanBeNull] ItemAddress to, IReadOnlyList<GInterface425> destroyItemResults, TraderControllerClass itemController)
	{
		this.Item_0 = item;
		this.Int_0 = originalStackSize;
		this.From = item.CurrentAddress;
		this.To = to;
		this.IreadOnlyList_0 = destroyItemResults;
		this.TraderControllerClass = itemController;
		this.Ginterface416_0 = from;
		ItemAddress to2 = this.To;
		this.Ginterface416_1 = (((to2 != null) ? to2.GetOwnerOrNull() : null) as GInterface416);
		foreach (GInterface425 ginterface in this.IreadOnlyList_0)
		{
			this.ItemsDestroyRequired |= (ginterface.ItemsCount.NumberToDestroy > 0);
		}
	}

	// Token: 0x17002363 RID: 9059
	// (get) Token: 0x0600CFF8 RID: 53240 RVA: 0x00568BD8 File Offset: 0x00566DD8
	public bool DestroysMainItem
	{
		get
		{
			DestroyedItemsStruct destroyedItemsStruct;
			return this.Contains(this.Item_0, out destroyedItemsStruct) && destroyedItemsStruct.NumberToDestroy == this.Int_0;
		}
	}

	// Token: 0x0600CFF9 RID: 53241 RVA: 0x00200A59 File Offset: 0x001FEC59
	public bool Contains(Item item, out DestroyedItemsStruct numberToDestroy)
	{
		return this.ItemsToDestroy.Contains(item, out numberToDestroy);
	}

	// Token: 0x0600CFFA RID: 53242 RVA: 0x00568C08 File Offset: 0x00566E08
	public GStruct153 Execute()
	{
		foreach (GInterface425 ginterface in this.IreadOnlyList_0)
		{
			ginterface.Execute();
		}
		return new GStruct153(this);
	}

	// Token: 0x0600CFFB RID: 53243 RVA: 0x00200A68 File Offset: 0x001FEC68
	public void RollBack()
	{
		this.Ginterface416_0.AddDiscardLimits(this.Item_0, this.ItemsToDestroy);
		this.IreadOnlyList_0.RollBack<GInterface425>();
		GInterface416 ginterface416_ = this.Ginterface416_1;
		if (ginterface416_ == null)
		{
			return;
		}
		ginterface416_.SubtractFromDiscardLimits(this.Item_0, this.ItemsToDestroy);
	}

	// Token: 0x0600CFFC RID: 53244 RVA: 0x00568C5C File Offset: 0x00566E5C
	public void RaiseEvents(IItemOwner itemController, CommandStatus status)
	{
		if (status != CommandStatus.Succeed)
		{
			return;
		}
		foreach (GInterface425 ginterface in this.IreadOnlyList_0)
		{
			ginterface.RaiseEvents(this.TraderControllerClass, CommandStatus.Begin);
			ginterface.RaiseEvents(this.TraderControllerClass, CommandStatus.Succeed);
		}
	}

	// Token: 0x0600CFFD RID: 53245 RVA: 0x00568CC0 File Offset: 0x00566EC0
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.Item_0.CheckAction(this.To).Succeeded;
	}

	// Token: 0x0400A172 RID: 41330
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A173 RID: 41331
	[NonSerialized]
	public GInterface416 Ginterface416_0;

	// Token: 0x0400A174 RID: 41332
	[CanBeNull]
	[NonSerialized]
	public GInterface416 Ginterface416_1;

	// Token: 0x0400A175 RID: 41333
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A176 RID: 41334
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;

	// Token: 0x0400A177 RID: 41335
	[NonSerialized]
	public IReadOnlyList<GInterface425> IreadOnlyList_0;

	// Token: 0x0400A178 RID: 41336
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A179 RID: 41337
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A17A RID: 41338
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_1;
}
