using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001A94 RID: 6804
public class GClass3408 : GInterface433, IExecute, IRollback, IRaiseEvents, GInterface424
{
	// Token: 0x1700236F RID: 9071
	// (get) Token: 0x0600D018 RID: 53272 RVA: 0x00200BDB File Offset: 0x001FEDDB
	public Item Item
	{
		get
		{
			return this.Gclass3410_0.Item;
		}
	}

	// Token: 0x17002370 RID: 9072
	// (get) Token: 0x0600D019 RID: 53273 RVA: 0x00200BE8 File Offset: 0x001FEDE8
	public ItemAddress From
	{
		get
		{
			return this.Gclass3410_0.From;
		}
	}

	// Token: 0x17002371 RID: 9073
	// (get) Token: 0x0600D01A RID: 53274 RVA: 0x00200BF5 File Offset: 0x001FEDF5
	public Item ResultItem
	{
		get
		{
			return this.Item;
		}
	}

	// Token: 0x0600D01B RID: 53275 RVA: 0x00200BFD File Offset: 0x001FEDFD
	public GClass3408(GClass3410 removeResult, TraderControllerClass itemController, [CanBeNull] List<GClass3432> unbindResults, [CanBeNull] List<GClass3441> setTagResults)
	{
		this.Gclass3410_0 = removeResult;
		this.TraderControllerClass = itemController;
		this.List_0 = unbindResults;
		this.List_1 = setTagResults;
	}

	// Token: 0x0600D01C RID: 53276 RVA: 0x00200C22 File Offset: 0x001FEE22
	public GStruct153 Execute()
	{
		return InteractionsHandlerClass.Discard(this.Item, this.TraderControllerClass, false);
	}

	// Token: 0x0600D01D RID: 53277 RVA: 0x00568F38 File Offset: 0x00567138
	public void RollBack()
	{
		this.Gclass3410_0.RollBack();
		if (this.List_0 != null)
		{
			foreach (GClass3432 gclass in this.List_0)
			{
				gclass.RollBack();
			}
		}
		if (this.List_1 != null)
		{
			foreach (GClass3441 gclass2 in this.List_1)
			{
				gclass2.RollBack();
			}
		}
	}

	// Token: 0x0600D01E RID: 53278 RVA: 0x00568FE4 File Offset: 0x005671E4
	public void RaiseEvents(IItemOwner itemController, CommandStatus status)
	{
		if (this.List_1 != null)
		{
			foreach (GClass3441 gclass in this.List_1)
			{
				gclass.RaiseEvents(itemController, status);
			}
		}
		if (this.List_0 != null)
		{
			foreach (GClass3432 gclass2 in this.List_0)
			{
				gclass2.RaiseEvents(itemController, status);
			}
		}
		this.Gclass3410_0.RaiseEvents(itemController, status);
	}

	// Token: 0x0600D01F RID: 53279 RVA: 0x00569098 File Offset: 0x00567298
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.Item.CheckAction(null).Succeeded;
	}

	// Token: 0x0400A18A RID: 41354
	[NonSerialized]
	public GClass3410 Gclass3410_0;

	// Token: 0x0400A18B RID: 41355
	[CanBeNull]
	[NonSerialized]
	public List<GClass3432> List_0;

	// Token: 0x0400A18C RID: 41356
	[CanBeNull]
	[NonSerialized]
	public List<GClass3441> List_1;

	// Token: 0x0400A18D RID: 41357
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;
}
