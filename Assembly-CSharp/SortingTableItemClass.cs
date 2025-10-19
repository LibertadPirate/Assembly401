using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001A17 RID: 6679
public class SortingTableItemClass : StashItemClass
{
	// Token: 0x0600CBC8 RID: 52168 RVA: 0x001FE748 File Offset: 0x001FC948
	public SortingTableItemClass(string id, SortingTableTemplateClass template) : base(id, template)
	{
		this.BuildSlot = this.Slots.First(new Func<Slot, bool>(SortingTableItemClass.Class2385.class2385_0.method_0));
	}

	// Token: 0x17002231 RID: 8753
	// (get) Token: 0x0600CBC9 RID: 52169 RVA: 0x001FE782 File Offset: 0x001FC982
	public bool IsNotEmpty
	{
		get
		{
			return base.Grid.GridWidth != 0 && base.Grid.GridHeight != 0;
		}
	}

	// Token: 0x17002232 RID: 8754
	// (get) Token: 0x0600CBCA RID: 52170 RVA: 0x001FE7A1 File Offset: 0x001FC9A1
	public bool IsActive
	{
		get
		{
			return base.Grid.ItemCollection.Any<KeyValuePair<Item, LocationInGrid>>();
		}
	}

	// Token: 0x17002233 RID: 8755
	// (get) Token: 0x0600CBCB RID: 52171 RVA: 0x001FE7B3 File Offset: 0x001FC9B3
	public override IEnumerable<EFT.InventoryLogic.IContainer> Containers
	{
		get
		{
			int num;
			for (int i = 0; i < this.Grids.Length; i = num + 1)
			{
				yield return this.Grids[i];
				num = i;
			}
			yield return this.BuildSlot;
			yield break;
		}
	}

	// Token: 0x0600CBCC RID: 52172 RVA: 0x001FE7C3 File Offset: 0x001FC9C3
	public void ClampSize(int width, int height)
	{
		base.Grid.ClampSize(width, height, false);
	}

	// Token: 0x0600CBCD RID: 52173 RVA: 0x001FE7D3 File Offset: 0x001FC9D3
	public void Close()
	{
		if (!this.IsActive)
		{
			base.Grid.ClampSize(0, 0, false);
		}
	}

	// Token: 0x04009EF1 RID: 40689
	public readonly Slot BuildSlot;

	// Token: 0x0200315C RID: 12636
	[CompilerGenerated]
	[Serializable]
	public class Class2385
	{
		// Token: 0x060140AC RID: 82092 RVA: 0x00251C4F File Offset: 0x0024FE4F
		public bool method_0(Slot slot)
		{
			return slot.ID == "BuildSlot";
		}

		// Token: 0x04010AF0 RID: 68336
		public static readonly SortingTableItemClass.Class2385 class2385_0 = new SortingTableItemClass.Class2385();

		// Token: 0x04010AF1 RID: 68337
		public static Func<Slot, bool> func_0;
	}
}
