using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x020019A5 RID: 6565
public class HideoutAreaContainerItemClass : CompoundItem
{
	// Token: 0x1700211F RID: 8479
	// (get) Token: 0x0600C9AD RID: 51629 RVA: 0x001FD268 File Offset: 0x001FB468
	public override bool CanBePickedUp
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600C9AE RID: 51630 RVA: 0x0055510C File Offset: 0x0055330C
	public HideoutAreaContainerItemClass(string id, HideoutAreaContainerTemplateClass template) : base(id, template)
	{
		if (!string.IsNullOrEmpty(template.LayoutName))
		{
			this.Components.Add(new GridLayoutComponent(this, template));
		}
		this.Grids = Array.ConvertAll<StashGridClass, StashGridClass>(template.Grids, new Converter<StashGridClass, StashGridClass>(this.method_9));
	}

	// Token: 0x0600C9AF RID: 51631 RVA: 0x001FD26B File Offset: 0x001FB46B
	[CompilerGenerated]
	public StashGridClass method_9(StashGridClass x)
	{
		return new HideoutAreaContainerItemClass.Class2311(x, this);
	}

	// Token: 0x02003134 RID: 12596
	public class Class2311 : StashGridClass
	{
		// Token: 0x06013F4B RID: 81739 RVA: 0x00250D0B File Offset: 0x0024EF0B
		public Class2311(StashGridClass grid, CompoundItem parentItem) : base(grid, parentItem)
		{
			if (grid.ID.Contains("CircleOfCultists"))
			{
				base.MaxItemsCount = new int?(5);
			}
		}

		// Token: 0x06013F4C RID: 81740 RVA: 0x006DF868 File Offset: 0x006DDA68
		public override GStruct154<GClass3415> AddInternal(Item item, LocationInGrid location, bool simulate, bool ignoreRestrictions)
		{
			if (base.ParentItem.ForbidMissingVitalParts && !ignoreRestrictions)
			{
				CompoundItem compoundItem = item as CompoundItem;
				if (compoundItem != null && compoundItem.MissingVitalParts.Any<Slot>())
				{
					return new Slot.GClass1577(item, this, compoundItem.MissingVitalParts.ToList<Slot>());
				}
			}
			return base.AddInternal(item, location, simulate, ignoreRestrictions);
		}

		// Token: 0x06013F4D RID: 81741 RVA: 0x00250D33 File Offset: 0x0024EF33
		public override bool CheckCompatibility(Item item)
		{
			return base.CheckCompatibility(item);
		}

		// Token: 0x06013F4E RID: 81742 RVA: 0x006DF8C0 File Offset: 0x006DDAC0
		public override LocationInGrid FindFreeSpace(Item item)
		{
			if (!base.Filters.CheckItemFilter(item))
			{
				return null;
			}
			LocationInGrid locationInGrid = null;
			bool flag = base.Contains(item);
			if (flag)
			{
				locationInGrid = this.ItemCollection[item];
				this.ItemCollection.Remove(item, this);
				base.method_2(item, locationInGrid, false, false);
				base.method_8();
			}
			XYCellSizeStruct xycellSizeStruct = item.CalculateCellSize();
			LocationInGrid result = base.method_6(xycellSizeStruct.X, xycellSizeStruct.Y, ItemRotation.Horizontal);
			if (!flag)
			{
				return result;
			}
			this.ItemCollection.Add(item, this, locationInGrid);
			base.method_2(item, locationInGrid, true, false);
			base.method_8();
			return result;
		}
	}
}
