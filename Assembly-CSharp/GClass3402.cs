using System;
using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;

// Token: 0x02001A8E RID: 6798
public class GClass3402 : IDestroyResult, IRaiseEvents, IRollback
{
	// Token: 0x17002355 RID: 9045
	// (get) Token: 0x0600CFDF RID: 53215 RVA: 0x00200988 File Offset: 0x001FEB88
	public ItemAddress From
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17002356 RID: 9046
	// (get) Token: 0x0600CFE0 RID: 53216 RVA: 0x0020098B File Offset: 0x001FEB8B
	public ItemAddress To
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17002357 RID: 9047
	// (get) Token: 0x0600CFE1 RID: 53217 RVA: 0x0020098E File Offset: 0x001FEB8E
	public bool ItemsDestroyRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17002358 RID: 9048
	// (get) Token: 0x0600CFE2 RID: 53218 RVA: 0x00200991 File Offset: 0x001FEB91
	public bool DestroysMainItem
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17002359 RID: 9049
	// (get) Token: 0x0600CFE3 RID: 53219 RVA: 0x00200994 File Offset: 0x001FEB94
	public IEnumerable<DestroyedItemsStruct> ItemsToDestroy
	{
		get
		{
			return Enumerable.Empty<DestroyedItemsStruct>();
		}
	}

	// Token: 0x0600CFE4 RID: 53220 RVA: 0x0020099B File Offset: 0x001FEB9B
	public bool Contains(Item item, out DestroyedItemsStruct numberToDestroy)
	{
		numberToDestroy = default(DestroyedItemsStruct);
		return false;
	}

	// Token: 0x0600CFE5 RID: 53221 RVA: 0x002009A5 File Offset: 0x001FEBA5
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0600CFE6 RID: 53222 RVA: 0x002009A8 File Offset: 0x001FEBA8
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600CFE7 RID: 53223 RVA: 0x002009AA File Offset: 0x001FEBAA
	public void RollBack()
	{
	}
}
