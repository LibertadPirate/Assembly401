using System;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001AB2 RID: 6834
public class GClass3432 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D0B0 RID: 53424 RVA: 0x00569EEC File Offset: 0x005680EC
	public static GStruct154<GClass3432> Run(InventoryController controller, Item item, EBoundItem index, bool simulate)
	{
		Item item2;
		if (controller.Inventory.FastAccess.BoundItems.TryGetValue(index, out item2))
		{
			if (item == item2)
			{
				if (!simulate)
				{
					controller.Inventory.FastAccess.BoundItems.Remove(index);
				}
				return new GClass3432(controller, item, index);
			}
		}
		return new GClass1522(((item != null) ? item.ToString() : null) + " is not bound to " + index.ToString());
	}

	// Token: 0x0600D0B1 RID: 53425 RVA: 0x0020154A File Offset: 0x001FF74A
	public GClass3432(InventoryController controller, Item item, EBoundItem index)
	{
		this.InventoryController_0 = controller;
		this.Item = item;
		this.Index = index;
	}

	// Token: 0x0600D0B2 RID: 53426 RVA: 0x00201567 File Offset: 0x001FF767
	public GStruct153 Execute()
	{
		return GClass3432.Run(this.InventoryController_0, this.Item, this.Index, false);
	}

	// Token: 0x0600D0B3 RID: 53427 RVA: 0x00569F70 File Offset: 0x00568170
	public void RollBack()
	{
		if (!this.InventoryController_0.Inventory.FastAccess.BoundItems.ContainsKey(this.Index))
		{
			this.InventoryController_0.Inventory.FastAccess.BoundItems.Add(this.Index, this.Item);
			return;
		}
		string str = "Critical error: could not roll back UnbindResult: Slot ";
		string str2 = this.Index.ToString();
		string str3 = " is already taken by ";
		Item item = this.InventoryController_0.Inventory.FastAccess.BoundItems[this.Index];
		Debug.LogError(str + str2 + str3 + ((item != null) ? item.ToString() : null));
	}

	// Token: 0x0600D0B4 RID: 53428 RVA: 0x00201586 File Offset: 0x001FF786
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		if (status != CommandStatus.Succeed)
		{
			return;
		}
		controller.RaiseUnbindItemEvent(new GEventArgs12(this.Item, this.Index, CommandStatus.Begin, controller));
		controller.RaiseUnbindItemEvent(new GEventArgs12(this.Item, this.Index, CommandStatus.Succeed, controller));
	}

	// Token: 0x0600D0B5 RID: 53429 RVA: 0x002015BF File Offset: 0x001FF7BF
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A1E7 RID: 41447
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x0400A1E8 RID: 41448
	public readonly Item Item;

	// Token: 0x0400A1E9 RID: 41449
	public readonly EBoundItem Index;
}
