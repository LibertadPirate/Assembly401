using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DDB RID: 7643
	public class ArenaEftItemTransferGridView : GridView
	{
		// Token: 0x140003CC RID: 972
		// (add) Token: 0x0600EA3C RID: 59964 RVA: 0x005B8F68 File Offset: 0x005B7168
		// (remove) Token: 0x0600EA3D RID: 59965 RVA: 0x005B8FA0 File Offset: 0x005B71A0
		public event Action<Item, GClass3393> OnItemSelected
		{
			[CompilerGenerated]
			add
			{
				Action<Item, GClass3393> action = this.action_0;
				Action<Item, GClass3393> action2;
				do
				{
					action2 = action;
					Action<Item, GClass3393> value2 = (Action<Item, GClass3393>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Item, GClass3393>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Item, GClass3393> action = this.action_0;
				Action<Item, GClass3393> action2;
				do
				{
					action2 = action;
					Action<Item, GClass3393> value2 = (Action<Item, GClass3393>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Item, GClass3393>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600EA3E RID: 59966 RVA: 0x005B8FD8 File Offset: 0x005B71D8
		public override bool CanAccept(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, out GStruct153 operation)
		{
			if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
			{
				operation = default(GStruct153);
				return false;
			}
			if (!base.SourceContext.IsDropAvailable(itemContext))
			{
				operation = new GClass1564();
				return false;
			}
			CompoundItem compoundItem = itemContext.Item as CompoundItem;
			if (compoundItem != null && !compoundItem.IsEmpty)
			{
				operation = new GClass1563();
				return false;
			}
			operation = default(GStruct153);
			ItemAddress itemAddress = itemContext.ItemAddress;
			if (targetItemContext != null || this.Grid == null || itemAddress == null)
			{
				return false;
			}
			Item item = itemContext.Item;
			LocationInGrid locationInGrid = base.CalculateItemLocation(itemContext);
			GClass3393 to = this.Grid.CreateItemAddress(locationInGrid);
			if (itemAddress.Container == this.Grid && this.Grid.GetItemLocation(item) == locationInGrid)
			{
				return false;
			}
			operation = InteractionsHandlerClass.Move(item, to, this._itemController, true);
			return operation.Succeeded;
		}

		// Token: 0x0600EA3F RID: 59967 RVA: 0x005B90D4 File Offset: 0x005B72D4
		public override Task AcceptItem(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext)
		{
			GStruct153 gstruct;
			if (!this.CanAccept(itemContext, targetItemContext, out gstruct))
			{
				return Task.CompletedTask;
			}
			Item item = itemContext.Item;
			LocationInGrid location = base.CalculateItemLocation(itemContext);
			GClass3393 arg = this.Grid.CreateItemAddress(location);
			Action<Item, GClass3393> action = this.action_0;
			if (action != null)
			{
				action(item, arg);
			}
			return Task.CompletedTask;
		}

		// Token: 0x0400B1BE RID: 45502
		[CompilerGenerated]
		private Action<Item, GClass3393> action_0;
	}
}
