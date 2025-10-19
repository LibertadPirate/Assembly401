using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001AB1 RID: 6833
public class GClass3431 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D0AA RID: 53418 RVA: 0x00569CA8 File Offset: 0x00567EA8
	public static GStruct154<GClass3431> Run(InventoryController controller, Item item, EBoundItem index, bool simulate)
	{
		GClass3431.Class2480 @class = new GClass3431.Class2480();
		@class.item = item;
		if (!controller.IsAtBindablePlace(@class.item))
		{
			return new GClass1522("Cannot bind item");
		}
		Dictionary<EBoundItem, Item> boundItems = controller.Inventory.FastAccess.BoundItems;
		List<GClass3432> list = null;
		if (boundItems.Any(new Func<KeyValuePair<EBoundItem, Item>, bool>(@class.method_0)))
		{
			GStruct154<GClass3432> gstruct = controller.UnbindItemDirect(@class.item, simulate);
			if (gstruct.Succeeded)
			{
				list = new List<GClass3432>
				{
					gstruct.Value
				};
			}
		}
		Item item2;
		if (boundItems.TryGetValue(index, out item2))
		{
			GStruct154<GClass3432> gstruct2 = controller.UnbindItemDirect(item2, simulate);
			if (gstruct2.Succeeded)
			{
				if (list == null)
				{
					list = new List<GClass3432>();
				}
				list.Add(gstruct2.Value);
			}
		}
		if (!simulate)
		{
			controller.Inventory.FastAccess.BoundItems[index] = @class.item;
		}
		return new GClass3431(controller, @class.item, index, list);
	}

	// Token: 0x0600D0AB RID: 53419 RVA: 0x00201503 File Offset: 0x001FF703
	public GClass3431(InventoryController controller, Item item, EBoundItem index, [CanBeNull] List<GClass3432> unbindResults)
	{
		this.Controller = controller;
		this.Item = item;
		this.Index = index;
		this.List_0 = unbindResults;
	}

	// Token: 0x0600D0AC RID: 53420 RVA: 0x00201528 File Offset: 0x001FF728
	public GStruct153 Execute()
	{
		return GClass3431.Run(this.Controller, this.Item, this.Index, false);
	}

	// Token: 0x0600D0AD RID: 53421 RVA: 0x00569D94 File Offset: 0x00567F94
	public void RollBack()
	{
		if (this.Controller.Inventory.FastAccess.BoundItems.ContainsKey(this.Index))
		{
			this.Controller.Inventory.FastAccess.BoundItems.Remove(this.Index);
		}
		else
		{
			Debug.LogError("Critical error: could not roll back BindResult: Slot " + this.Index.ToString() + " is empty.");
		}
		if (this.List_0 == null)
		{
			return;
		}
		foreach (GClass3432 gclass in this.List_0)
		{
			gclass.RollBack();
		}
	}

	// Token: 0x0600D0AE RID: 53422 RVA: 0x00569E58 File Offset: 0x00568058
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		if (this.List_0 != null)
		{
			foreach (GClass3432 gclass in this.List_0)
			{
				gclass.RaiseEvents(controller, status);
			}
		}
		if (status != CommandStatus.Succeed)
		{
			return;
		}
		controller.RaiseBindItemEvent(new GEventArgs11(this.Item, this.Index, CommandStatus.Begin, controller));
		controller.RaiseBindItemEvent(new GEventArgs11(this.Item, this.Index, CommandStatus.Succeed, controller));
	}

	// Token: 0x0600D0AF RID: 53423 RVA: 0x00201547 File Offset: 0x001FF747
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A1E3 RID: 41443
	public readonly InventoryController Controller;

	// Token: 0x0400A1E4 RID: 41444
	public readonly Item Item;

	// Token: 0x0400A1E5 RID: 41445
	public readonly EBoundItem Index;

	// Token: 0x0400A1E6 RID: 41446
	[CanBeNull]
	[NonSerialized]
	public List<GClass3432> List_0;

	// Token: 0x020031DD RID: 12765
	[CompilerGenerated]
	public class Class2480
	{
		// Token: 0x060142F2 RID: 82674 RVA: 0x0025375E File Offset: 0x0025195E
		public bool method_0(KeyValuePair<EBoundItem, Item> pair)
		{
			return pair.Value == this.item;
		}

		// Token: 0x04010D04 RID: 68868
		public Item item;
	}
}
