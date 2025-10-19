using System;
using EFT.InventoryLogic;

// Token: 0x02001A7B RID: 6779
public abstract class GClass3390 : ItemAddress
{
	// Token: 0x17002336 RID: 9014
	// (get) Token: 0x0600CF2F RID: 53039 RVA: 0x00200451 File Offset: 0x001FE651
	public override string ContainerName
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x0600CF30 RID: 53040 RVA: 0x00200458 File Offset: 0x001FE658
	public GClass3390(IItemOwner owner) : base(owner)
	{
		this.IitemOwner_0 = owner;
	}

	// Token: 0x0600CF31 RID: 53041 RVA: 0x00200468 File Offset: 0x001FE668
	public override GStruct156<int> GetMaxAddCount(Item item)
	{
		return item.StackObjectsCount;
	}

	// Token: 0x0600CF32 RID: 53042 RVA: 0x00200475 File Offset: 0x001FE675
	public override GStruct154<GClass3414> Add(Item item, bool simulate)
	{
		if (!simulate)
		{
			item.CurrentAddress = this;
		}
		return new GClass3414(item, this, item.StackObjectsCount, simulate);
	}

	// Token: 0x0600CF33 RID: 53043 RVA: 0x00200494 File Offset: 0x001FE694
	public override GStruct154<GClass3414> AddWithoutRestrictions(Item item)
	{
		return this.Add(item, false);
	}

	// Token: 0x0600CF34 RID: 53044 RVA: 0x0020049E File Offset: 0x001FE69E
	public override GStruct154<GClass3413> Remove(Item item, bool simulate)
	{
		if (!simulate)
		{
			item.CurrentAddress = null;
		}
		return new GClass3413(item, this, simulate);
	}

	// Token: 0x0600CF35 RID: 53045 RVA: 0x002004B7 File Offset: 0x001FE6B7
	public override GStruct154<GClass3413> RemoveWithoutRestrictions(Item item)
	{
		return this.Remove(item, false);
	}

	// Token: 0x0600CF36 RID: 53046 RVA: 0x002004C1 File Offset: 0x001FE6C1
	public override GClass1950 ToDescriptor()
	{
		return new GClass1951
		{
			Container = new GClass1949
			{
				ContainerId = this.Container.ID,
				ParentId = this.Container.ParentItem.Id
			}
		};
	}

	// Token: 0x0600CF37 RID: 53047 RVA: 0x00563874 File Offset: 0x00561A74
	public override bool Equals(object obj)
	{
		if (this != obj)
		{
			GClass3390 gclass = obj as GClass3390;
			return gclass != null && this.IitemOwner_0 == gclass.IitemOwner_0;
		}
		return true;
	}

	// Token: 0x0400A157 RID: 41303
	[NonSerialized]
	public IItemOwner IitemOwner_0;
}
