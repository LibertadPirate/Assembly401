using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;

// Token: 0x02001E31 RID: 7729
public class GClass3831 : GClass3829
{
	// Token: 0x140003DB RID: 987
	// (add) Token: 0x0600ED15 RID: 60693 RVA: 0x005C3884 File Offset: 0x005C1A84
	// (remove) Token: 0x0600ED16 RID: 60694 RVA: 0x005C38BC File Offset: 0x005C1ABC
	public event Action<bool> OnSelectedAsTarget
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_2;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_2;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600ED17 RID: 60695 RVA: 0x00216C43 File Offset: 0x00214E43
	public void SetSelectedAsTarget(bool status)
	{
		Action<bool> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(status);
	}

	// Token: 0x0600ED18 RID: 60696 RVA: 0x005C38F4 File Offset: 0x005C1AF4
	public static bool CanSelectGridWindow(ItemContextAbstractClass itemContext)
	{
		if (((itemContext != null) ? itemContext.Item : null) == null)
		{
			return false;
		}
		EItemViewType viewType = itemContext.ViewType;
		return viewType == EItemViewType.Inventory || viewType == EItemViewType.TransferPlayer || viewType - EItemViewType.InventoryWithoutDiscard <= 1;
	}

	// Token: 0x0400B40A RID: 46090
	[CompilerGenerated]
	private Action<bool> action_2;
}
