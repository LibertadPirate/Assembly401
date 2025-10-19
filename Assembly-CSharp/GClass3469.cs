using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;

// Token: 0x02001AE6 RID: 6886
public class GClass3469 : GClass3467
{
	// Token: 0x0600D1E4 RID: 53732 RVA: 0x002026E4 File Offset: 0x002008E4
	public GClass3469(InventoryController controller, CompoundItem[] collections) : base(collections, controller)
	{
	}

	// Token: 0x0600D1E5 RID: 53733 RVA: 0x0056B80C File Offset: 0x00569A0C
	public override IEnumerable<Item> GetItemCollections(Slot slot)
	{
		GClass3469.Class2491 @class = new GClass3469.Class2491();
		@class.slot = slot;
		return base.CompoundItem_0.GetAllItemsFromCollections().Where(new Func<Item, bool>(GClass3469.Class2490.class2490_0.method_0)).Where(new Func<Item, bool>(@class.slot.CanAccept)).Where(new Func<Item, bool>(@class.method_0));
	}

	// Token: 0x0600D1E6 RID: 53734 RVA: 0x0056B87C File Offset: 0x00569A7C
	public override bool Select(Item item, Slot slot, bool simulate, out Error error)
	{
		error = null;
		Item containedItem = slot.ContainedItem;
		GStruct153 gstruct = default(GStruct153);
		bool result;
		try
		{
			if (item == containedItem)
			{
				result = true;
			}
			else if (containedItem == null)
			{
				gstruct = InteractionsHandlerClass.Move(item, slot.CreateItemAddress(), base.InventoryController_0, true);
				result = gstruct.Succeeded;
			}
			else
			{
				GStruct154<GInterface424> gstruct2 = InteractionsHandlerClass.QuickFindAppropriatePlace(containedItem, base.InventoryController_0, base.CompoundItem_0, InteractionsHandlerClass.EMoveItemOrder.PrioritizeTargetsOrder, true);
				gstruct = gstruct2;
				if (gstruct2.Failed)
				{
					result = false;
				}
				else
				{
					GInterface428 ginterface = gstruct2.Value as GInterface428;
					if (ginterface == null)
					{
						gstruct = new GClass1549(item);
						result = false;
					}
					else
					{
						ItemAddress to = ginterface.To;
						if (item == null)
						{
							result = true;
						}
						else
						{
							gstruct = InteractionsHandlerClass.Swap(containedItem, to, item, slot.CreateItemAddress(), base.InventoryController_0, true);
							result = gstruct.Succeeded;
						}
					}
				}
			}
		}
		finally
		{
			error = gstruct.Error;
			if (!simulate && gstruct.Succeeded && gstruct.Value != null)
			{
				base.InventoryController_0.TryRunNetworkTransaction(gstruct, null);
			}
		}
		return result;
	}

	// Token: 0x0600D1E7 RID: 53735 RVA: 0x002026EE File Offset: 0x002008EE
	public override EEditBuildItemAvailability GetItemAvailability(Item item)
	{
		return EEditBuildItemAvailability.InInventory;
	}

	// Token: 0x020031EE RID: 12782
	[CompilerGenerated]
	[Serializable]
	public class Class2490
	{
		// Token: 0x06014330 RID: 82736 RVA: 0x00253A26 File Offset: 0x00251C26
		public bool method_0(Item topLevelItem)
		{
			return topLevelItem.CurrentAddress is GClass3393;
		}

		// Token: 0x04010D26 RID: 68902
		public static readonly GClass3469.Class2490 class2490_0 = new GClass3469.Class2490();

		// Token: 0x04010D27 RID: 68903
		public static Func<Item, bool> func_0;
	}

	// Token: 0x020031EF RID: 12783
	[CompilerGenerated]
	public class Class2491
	{
		// Token: 0x06014332 RID: 82738 RVA: 0x00253A3E File Offset: 0x00251C3E
		public bool method_0(Item item)
		{
			return this.slot.ContainedItem != item;
		}

		// Token: 0x04010D28 RID: 68904
		public Slot slot;
	}
}
