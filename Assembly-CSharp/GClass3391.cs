using System;
using EFT.InventoryLogic;

// Token: 0x02001A7C RID: 6780
public abstract class GClass3391 : ItemAddress
{
	// Token: 0x17002337 RID: 9015
	// (get) Token: 0x0600CF38 RID: 53048 RVA: 0x002004FF File Offset: 0x001FE6FF
	public override string ContainerName
	{
		get
		{
			Slot slot = this.Slot;
			if (slot == null)
			{
				return null;
			}
			return slot.ParentItem.ShortName;
		}
	}

	// Token: 0x0600CF39 RID: 53049 RVA: 0x00200517 File Offset: 0x001FE717
	public GClass3391(Slot slot) : base(slot)
	{
		this.Slot = slot;
	}

	// Token: 0x0600CF3A RID: 53050 RVA: 0x00200527 File Offset: 0x001FE727
	public override GStruct156<int> GetMaxAddCount(Item item)
	{
		return 1;
	}

	// Token: 0x0600CF3B RID: 53051 RVA: 0x0020052F File Offset: 0x001FE72F
	public override bool IsSpecialSlotAddress()
	{
		return this.Slot.IsSpecial || this.Container.ParentItem.NotShownInSlot;
	}

	// Token: 0x0600CF3C RID: 53052 RVA: 0x00200550 File Offset: 0x001FE750
	public override void RaiseAddEvent(Item item, CommandStatus status, IItemOwner itemOwner)
	{
		base.RaiseAddEvent(item, status, itemOwner);
		if (status == CommandStatus.Succeed)
		{
			this.Slot.ApplyContainedItem();
		}
	}

	// Token: 0x0600CF3D RID: 53053 RVA: 0x0020056A File Offset: 0x001FE76A
	public override void RaiseRemoveEvent(Item item, CommandStatus status, IItemOwner owner)
	{
		base.RaiseRemoveEvent(item, status, owner);
		if (status == CommandStatus.Succeed)
		{
			this.Slot.ApplyContainedItem();
		}
	}

	// Token: 0x0600CF3E RID: 53054 RVA: 0x00200584 File Offset: 0x001FE784
	public override GStruct154<GClass3414> Add(Item item, bool simulate)
	{
		return this.Slot.Add(item, simulate, false);
	}

	// Token: 0x0600CF3F RID: 53055 RVA: 0x00200594 File Offset: 0x001FE794
	public override GStruct154<GClass3414> AddWithoutRestrictions(Item item)
	{
		return this.Slot.AddWithoutRestrictions(item);
	}

	// Token: 0x0600CF40 RID: 53056 RVA: 0x002005A2 File Offset: 0x001FE7A2
	public override GStruct154<GClass3413> Remove(Item item, bool simulate)
	{
		return this.Slot.RemoveItem(simulate);
	}

	// Token: 0x0600CF41 RID: 53057 RVA: 0x002005B0 File Offset: 0x001FE7B0
	public override GStruct154<GClass3413> RemoveWithoutRestrictions(Item item)
	{
		return this.Slot.RemoveItemWithoutRestrictions();
	}

	// Token: 0x0600CF42 RID: 53058 RVA: 0x002005BD File Offset: 0x001FE7BD
	public override GClass1950 ToDescriptor()
	{
		return new GClass1952
		{
			Container = GClass2061.FromContainer(this.Container)
		};
	}

	// Token: 0x0600CF43 RID: 53059 RVA: 0x002005D5 File Offset: 0x001FE7D5
	public override string ToString()
	{
		return this.Slot.ToString();
	}

	// Token: 0x0400A158 RID: 41304
	public readonly Slot Slot;
}
