using System;
using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;

// Token: 0x02001AAC RID: 6828
public class GClass3426 : IExecute, IRollback, GInterface427, IRaiseEvents
{
	// Token: 0x17002391 RID: 9105
	// (get) Token: 0x0600D08C RID: 53388 RVA: 0x00201278 File Offset: 0x001FF478
	public bool ItemsDestroyRequired
	{
		get
		{
			return this.IDestroyResult.ItemsDestroyRequired || this.IDestroyResult_1.ItemsDestroyRequired;
		}
	}

	// Token: 0x17002392 RID: 9106
	// (get) Token: 0x0600D08D RID: 53389 RVA: 0x00201294 File Offset: 0x001FF494
	public ItemAddress From
	{
		get
		{
			return this.ItemAddress_0;
		}
	}

	// Token: 0x17002393 RID: 9107
	// (get) Token: 0x0600D08E RID: 53390 RVA: 0x0020129C File Offset: 0x001FF49C
	public ItemAddress To
	{
		get
		{
			return this.To;
		}
	}

	// Token: 0x17002394 RID: 9108
	// (get) Token: 0x0600D08F RID: 53391 RVA: 0x002012A4 File Offset: 0x001FF4A4
	public bool DestroysMainItem
	{
		get
		{
			return this.IDestroyResult.DestroysMainItem || this.IDestroyResult_1.DestroysMainItem;
		}
	}

	// Token: 0x17002395 RID: 9109
	// (get) Token: 0x0600D090 RID: 53392 RVA: 0x002012C0 File Offset: 0x001FF4C0
	public IEnumerable<DestroyedItemsStruct> ItemsToDestroy
	{
		get
		{
			return this.IDestroyResult.ItemsToDestroy.Concat(this.IDestroyResult_1.ItemsToDestroy);
		}
	}

	// Token: 0x0600D091 RID: 53393 RVA: 0x0056998C File Offset: 0x00567B8C
	public GClass3426(Item item, ItemAddress fromAddress, ItemAddress toAddress, Item item2, ItemAddress fromAddress1, ItemAddress toAddress1, TraderControllerClass itemController, IDestroyResult destroyResult1, IDestroyResult destroyResult2, GClass3410 removeResult1, GClass3410 removeResult2, GClass3405 addResult1, GClass3405 addResult2)
	{
		this.Item = item;
		this.ItemAddress_0 = fromAddress;
		this.To = toAddress;
		this.Item2 = item2;
		this.ItemAddress_1 = fromAddress1;
		this.To2 = toAddress1;
		this.TraderControllerClass = itemController;
		this.IDestroyResult = destroyResult1;
		this.IDestroyResult_1 = destroyResult2;
		this.Gclass3410_0 = removeResult1;
		this.Gclass3410_1 = removeResult2;
		this.Gclass3405_0 = addResult1;
		this.Gclass3405_1 = addResult2;
	}

	// Token: 0x0600D092 RID: 53394 RVA: 0x002012DD File Offset: 0x001FF4DD
	public GStruct153 Execute()
	{
		return InteractionsHandlerClass.Swap(this.Item, this.To, this.Item2, this.To2, this.TraderControllerClass, false);
	}

	// Token: 0x0600D093 RID: 53395 RVA: 0x00569A04 File Offset: 0x00567C04
	public void RollBack()
	{
		this.Gclass3405_1.RollBack();
		this.Gclass3405_0.RollBack();
		this.Gclass3410_1.RollBack();
		this.Gclass3410_0.RollBack();
		this.IDestroyResult_1.RollBack();
		this.IDestroyResult.RollBack();
	}

	// Token: 0x0600D094 RID: 53396 RVA: 0x00569A54 File Offset: 0x00567C54
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		this.IDestroyResult.RaiseEvents(controller, status);
		this.IDestroyResult_1.RaiseEvents(controller, status);
		this.Gclass3410_0.RaiseEvents(controller, status);
		this.Gclass3410_1.RaiseEvents(controller, status);
		bool flag = this.To.Equals(this.ItemAddress_1);
		bool flag2 = this.To2.Equals(this.ItemAddress_0);
		bool flag3 = status == CommandStatus.Succeed;
		object obj;
		if (flag3 && flag)
		{
			this.Gclass3405_0.RaiseEvents(controller, CommandStatus.Begin);
			obj = flag3;
			if (flag3)
			{
				goto IL_79;
			}
		}
		else
		{
			obj = flag3;
			if (flag3)
			{
				goto IL_79;
			}
		}
		if (flag)
		{
			goto IL_86;
		}
		IL_79:
		this.Gclass3405_0.RaiseEvents(controller, status);
		IL_86:
		object obj2 = obj;
		if ((obj2 & flag2) != null)
		{
			this.Gclass3405_1.RaiseEvents(controller, CommandStatus.Begin);
		}
		if (obj2 != null || !flag2)
		{
			this.Gclass3405_1.RaiseEvents(controller, status);
		}
	}

	// Token: 0x0600D095 RID: 53397 RVA: 0x00569B0C File Offset: 0x00567D0C
	public bool CanExecute(TraderControllerClass controller)
	{
		return this.Item != this.Item2 && !this.Item.CheckAction(this.To).Failed && !this.Item2.CheckAction(this.To2).Failed;
	}

	// Token: 0x0400A1CA RID: 41418
	public readonly Item Item;

	// Token: 0x0400A1CB RID: 41419
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A1CC RID: 41420
	public readonly ItemAddress To;

	// Token: 0x0400A1CD RID: 41421
	public readonly Item Item2;

	// Token: 0x0400A1CE RID: 41422
	[NonSerialized]
	public ItemAddress ItemAddress_1;

	// Token: 0x0400A1CF RID: 41423
	public readonly ItemAddress To2;

	// Token: 0x0400A1D0 RID: 41424
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;

	// Token: 0x0400A1D1 RID: 41425
	[NonSerialized]
	public IDestroyResult IDestroyResult;

	// Token: 0x0400A1D2 RID: 41426
	[NonSerialized]
	public IDestroyResult IDestroyResult_1;

	// Token: 0x0400A1D3 RID: 41427
	[NonSerialized]
	public GClass3410 Gclass3410_0;

	// Token: 0x0400A1D4 RID: 41428
	[NonSerialized]
	public GClass3410 Gclass3410_1;

	// Token: 0x0400A1D5 RID: 41429
	[NonSerialized]
	public GClass3405 Gclass3405_0;

	// Token: 0x0400A1D6 RID: 41430
	[NonSerialized]
	public GClass3405 Gclass3405_1;
}
