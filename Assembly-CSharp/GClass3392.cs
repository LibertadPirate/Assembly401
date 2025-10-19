using System;
using EFT.InventoryLogic;

// Token: 0x02001A7D RID: 6781
public abstract class GClass3392 : ItemAddress
{
	// Token: 0x17002338 RID: 9016
	// (get) Token: 0x0600CF44 RID: 53060 RVA: 0x002005E2 File Offset: 0x001FE7E2
	public override string ContainerName
	{
		get
		{
			StackSlot stackSlot = this.StackSlot;
			if (stackSlot == null)
			{
				return null;
			}
			return stackSlot.ParentItem.ShortName;
		}
	}

	// Token: 0x0600CF45 RID: 53061 RVA: 0x002005FA File Offset: 0x001FE7FA
	public GClass3392(StackSlot stackSlot) : base(stackSlot)
	{
		this.StackSlot = stackSlot;
	}

	// Token: 0x0600CF46 RID: 53062 RVA: 0x0020060A File Offset: 0x001FE80A
	public override GStruct156<int> GetMaxAddCount(Item item)
	{
		return this.StackSlot.GetMaxAddCount(item);
	}

	// Token: 0x0600CF47 RID: 53063 RVA: 0x00200618 File Offset: 0x001FE818
	public override GStruct154<GClass3414> Add(Item item, bool simulate)
	{
		return this.StackSlot.Add(item, simulate);
	}

	// Token: 0x0600CF48 RID: 53064 RVA: 0x00200627 File Offset: 0x001FE827
	public override GStruct154<GClass3414> AddWithoutRestrictions(Item item)
	{
		return this.Add(item, false);
	}

	// Token: 0x0600CF49 RID: 53065 RVA: 0x00200631 File Offset: 0x001FE831
	public override GStruct154<GClass3413> Remove(Item item, bool simulate)
	{
		return this.StackSlot.Remove(item, simulate);
	}

	// Token: 0x0600CF4A RID: 53066 RVA: 0x00200640 File Offset: 0x001FE840
	public override GStruct154<GClass3413> RemoveWithoutRestrictions(Item item)
	{
		return this.Remove(item, false);
	}

	// Token: 0x0600CF4B RID: 53067 RVA: 0x0020064A File Offset: 0x001FE84A
	public override GClass1950 ToDescriptor()
	{
		return new GClass1953
		{
			Container = GClass2061.FromContainer(this.Container)
		};
	}

	// Token: 0x0600CF4C RID: 53068 RVA: 0x00200662 File Offset: 0x001FE862
	public override string ToString()
	{
		return this.StackSlot.ToString();
	}

	// Token: 0x0400A159 RID: 41305
	public readonly StackSlot StackSlot;
}
