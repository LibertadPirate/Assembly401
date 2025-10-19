using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001AE2 RID: 6882
public class ItemContextClass : ItemContextAbstractClass
{
	// Token: 0x170023C7 RID: 9159
	// (get) Token: 0x0600D1BC RID: 53692 RVA: 0x002024F2 File Offset: 0x002006F2
	// (set) Token: 0x0600D1BD RID: 53693 RVA: 0x002024FA File Offset: 0x002006FA
	public Vector2 CursorPosition { get; set; }

	// Token: 0x170023C8 RID: 9160
	// (get) Token: 0x0600D1BE RID: 53694 RVA: 0x00202503 File Offset: 0x00200703
	// (set) Token: 0x0600D1BF RID: 53695 RVA: 0x0020250B File Offset: 0x0020070B
	public Vector2 ItemPosition { get; set; }

	// Token: 0x170023C9 RID: 9161
	// (get) Token: 0x0600D1C0 RID: 53696 RVA: 0x00202514 File Offset: 0x00200714
	// (set) Token: 0x0600D1C1 RID: 53697 RVA: 0x0020251C File Offset: 0x0020071C
	public bool Cancelled { get; set; }

	// Token: 0x170023CA RID: 9162
	// (get) Token: 0x0600D1C2 RID: 53698 RVA: 0x00202525 File Offset: 0x00200725
	public override bool SplitAvailable
	{
		get
		{
			ItemContextAbstractClass gclass3449_ = base.ItemContextAbstractClass;
			return gclass3449_ != null && gclass3449_.SplitAvailable;
		}
	}

	// Token: 0x170023CB RID: 9163
	// (get) Token: 0x0600D1C3 RID: 53699 RVA: 0x00202538 File Offset: 0x00200738
	public override bool MergeAvailable
	{
		get
		{
			ItemContextAbstractClass gclass3449_ = base.ItemContextAbstractClass;
			return gclass3449_ != null && gclass3449_.MergeAvailable;
		}
	}

	// Token: 0x170023CC RID: 9164
	// (get) Token: 0x0600D1C4 RID: 53700 RVA: 0x0020254B File Offset: 0x0020074B
	public override bool DragAvailable
	{
		get
		{
			ItemContextAbstractClass gclass3449_ = base.ItemContextAbstractClass;
			return gclass3449_ != null && gclass3449_.DragAvailable;
		}
	}

	// Token: 0x0600D1C5 RID: 53701 RVA: 0x0020255E File Offset: 0x0020075E
	public ItemContextClass(ItemContextAbstractClass itemContext, ItemRotation rotation) : base(itemContext.Item, EItemViewType.Drag, itemContext)
	{
		this.ItemAddress = this.Item.Parent;
		this.ItemRotation = rotation;
	}

	// Token: 0x0600D1C6 RID: 53702 RVA: 0x00202587 File Offset: 0x00200787
	public ItemContextClass(ItemContextClass source, Item newItem) : base(newItem, EItemViewType.Drag, source.ItemContextAbstractClass)
	{
		this.ItemAddress = newItem.Parent;
		this.ItemRotation = source.ItemRotation;
		this.IgnoreLocation = true;
	}

	// Token: 0x0600D1C7 RID: 53703 RVA: 0x002025B7 File Offset: 0x002007B7
	public override ItemContextAbstractClass CreateChild(Item item)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600D1C8 RID: 53704 RVA: 0x0056B0EC File Offset: 0x005692EC
	public bool CanAccept(Slot slot, TraderControllerClass itemController, out GStruct153 operation, bool simulate = true)
	{
		operation = default(GStruct153);
		if (((slot != null) ? slot.ParentItem.Owner : null) == null)
		{
			return false;
		}
		if (this.ItemAddress.Container == slot)
		{
			return false;
		}
		ItemAddress itemAddress = slot.CreateItemAddress();
		if (this.Item.CheckAction(itemAddress).Failed)
		{
			return false;
		}
		Item containedItem = slot.ContainedItem;
		bool partialTransferOnly = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
		operation = ((containedItem != null) ? itemController.ExecutePossibleAction(base.ItemContextAbstractClass, containedItem, partialTransferOnly, simulate) : itemController.ExecutePossibleAction(base.ItemContextAbstractClass, itemAddress, partialTransferOnly, simulate));
		GStruct155 gstruct = default(GStruct155);
		if (this.Item.IsSpecialSlotOnly)
		{
			gstruct = default(GStruct155);
		}
		else
		{
			CompoundItem compoundItem = containedItem as CompoundItem;
			if (compoundItem != null)
			{
				using (IEnumerator<Slot> enumerator = compoundItem.AllSlots.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Slot targetSlot = enumerator.Current;
						gstruct = this.method_2(targetSlot);
						if (gstruct.Failed)
						{
							break;
						}
					}
					goto IL_110;
				}
			}
			gstruct = this.method_2(slot);
		}
		IL_110:
		if (gstruct.Failed && gstruct.Error is GClass1561)
		{
			operation = new GStruct153(gstruct.Error);
		}
		return operation.Succeeded;
	}

	// Token: 0x0600D1C9 RID: 53705 RVA: 0x002025BE File Offset: 0x002007BE
	public override bool IsDropAvailable(ItemContextClass itemContext)
	{
		ItemContextAbstractClass gclass3449_ = base.ItemContextAbstractClass;
		return gclass3449_ != null && gclass3449_.IsDropAvailable(itemContext);
	}

	// Token: 0x0600D1CA RID: 53706 RVA: 0x002025D2 File Offset: 0x002007D2
	public override void CloseDependentWindows()
	{
		base.CloseDependentWindows();
		if (base.ItemContextAbstractClass == null)
		{
			return;
		}
		base.ItemContextAbstractClass.OnCloseDependentWindow -= this.CloseDependentWindows;
		base.ItemContextAbstractClass.CloseDependentWindows();
	}

	// Token: 0x0600D1CB RID: 53707 RVA: 0x00202606 File Offset: 0x00200806
	public void SetPosition(Vector2 globalPosition, Vector2 itemPosition)
	{
		this.CursorPosition = globalPosition;
		this.ItemPosition = itemPosition;
	}

	// Token: 0x0600D1CC RID: 53708 RVA: 0x00202616 File Offset: 0x00200816
	public override void UpdateView()
	{
		ItemContextAbstractClass gclass3449_ = base.ItemContextAbstractClass;
		if (gclass3449_ == null)
		{
			return;
		}
		gclass3449_.UpdateView();
	}

	// Token: 0x0600D1CD RID: 53709 RVA: 0x00202628 File Offset: 0x00200828
	public override void DragStarted()
	{
		ItemContextAbstractClass gclass3449_ = base.ItemContextAbstractClass;
		if (gclass3449_ == null)
		{
			return;
		}
		gclass3449_.DragStarted();
	}

	// Token: 0x0600D1CE RID: 53710 RVA: 0x0020263A File Offset: 0x0020083A
	public override void DragCancelled()
	{
		if (this.Cancelled)
		{
			return;
		}
		ItemContextAbstractClass gclass3449_ = base.ItemContextAbstractClass;
		if (gclass3449_ != null)
		{
			gclass3449_.DragCancelled();
		}
		this.Cancelled = true;
	}

	// Token: 0x0600D1CF RID: 53711 RVA: 0x0020265D File Offset: 0x0020085D
	public override void CheckAccept(ItemContextClass itemContext)
	{
		ItemContextAbstractClass gclass3449_ = base.ItemContextAbstractClass;
		if (gclass3449_ == null)
		{
			return;
		}
		gclass3449_.CheckAccept(itemContext);
	}

	// Token: 0x0600D1D0 RID: 53712 RVA: 0x00202670 File Offset: 0x00200870
	public override void InventoryErrorHandler(InventoryError error)
	{
	}

	// Token: 0x0600D1D1 RID: 53713 RVA: 0x00202672 File Offset: 0x00200872
	[CompilerGenerated]
	public GStruct155 method_2(Slot targetSlot)
	{
		return this.Item.CheckAction(targetSlot.ParentItem.CurrentAddress);
	}

	// Token: 0x0400A299 RID: 41625
	public ItemRotation ItemRotation;

	// Token: 0x0400A29A RID: 41626
	public readonly ItemAddress ItemAddress;

	// Token: 0x0400A29B RID: 41627
	public readonly bool IgnoreLocation;

	// Token: 0x0400A29C RID: 41628
	[CompilerGenerated]
	[NonSerialized]
	public Vector2 Vector2_0;

	// Token: 0x0400A29D RID: 41629
	[CompilerGenerated]
	[NonSerialized]
	public Vector2 Vector2_1;

	// Token: 0x0400A29E RID: 41630
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
