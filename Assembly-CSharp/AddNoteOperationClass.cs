using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001D4D RID: 7501
public class AddNoteOperationClass : IDisposable
{
	// Token: 0x0600E5A7 RID: 58791 RVA: 0x005A9C54 File Offset: 0x005A7E54
	public AddNoteOperationClass(IEnumerable<Item> items, int width, int height, bool isFlexible)
	{
		StashItemClass stashItemClass = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(null);
		this.Grid = new GClass3116(Guid.NewGuid().ToString(), width, height, isFlexible, false, new ItemFilter[0], stashItemClass, false);
		stashItemClass.Grids[0] = this.Grid;
		new TraderControllerClass(stashItemClass, "transfer stash", string.Empty, true, EOwnerType.Mail);
		foreach (Item item in items)
		{
			this.Grid.AddAnywhere(item, EErrorHandlingType.Throw);
			IItemOwner owner = item.Owner;
			if (!this.HashSet_0.Contains(owner))
			{
				this.HashSet_0.Add(owner);
				owner.RemoveItemEvent += this.method_0;
			}
		}
	}

	// Token: 0x0600E5A8 RID: 58792 RVA: 0x005A9D50 File Offset: 0x005A7F50
	public void method_0(GEventArgs3 eventArgs)
	{
		if (eventArgs.Status != CommandStatus.Succeed)
		{
			return;
		}
		Item item = eventArgs.Item;
		if (!this.Grid.Contains(item))
		{
			return;
		}
		GStruct154<GClass3413> gstruct = this.Grid.Remove(item, false);
		if (gstruct.Failed)
		{
			Debug.LogError(gstruct.Error);
			return;
		}
		IItemOwner owner = this.Grid.ParentItem.Owner;
		gstruct.Value.RaiseEvents(owner, CommandStatus.Begin);
		gstruct.Value.RaiseEvents(owner, CommandStatus.Succeed);
	}

	// Token: 0x0600E5A9 RID: 58793 RVA: 0x005A9DCC File Offset: 0x005A7FCC
	public void Dispose()
	{
		foreach (IItemOwner itemOwner in this.HashSet_0)
		{
			itemOwner.RemoveItemEvent -= this.method_0;
		}
		this.HashSet_0.Clear();
		StashGridClass grid = this.Grid;
		if (grid == null)
		{
			return;
		}
		grid.RemoveAll();
	}

	// Token: 0x0400ADCE RID: 44494
	public readonly StashGridClass Grid;

	// Token: 0x0400ADCF RID: 44495
	[NonSerialized]
	public HashSet<IItemOwner> HashSet_0 = new HashSet<IItemOwner>();
}
