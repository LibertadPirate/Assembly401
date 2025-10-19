using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001AD6 RID: 6870
public class GClass3452<T> : GClass3451<T>, GInterface435 where T : Item
{
	// Token: 0x170023AA RID: 9130
	// (get) Token: 0x0600D145 RID: 53573 RVA: 0x00201EC1 File Offset: 0x002000C1
	public override IEnumerable<EItemViewComponent> ViewComponents
	{
		get
		{
			return this.EitemViewComponent_1;
		}
	}

	// Token: 0x170023AB RID: 9131
	// (get) Token: 0x0600D146 RID: 53574 RVA: 0x00201EC9 File Offset: 0x002000C9
	public bool HasMissingChildren
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x170023AC RID: 9132
	// (get) Token: 0x0600D147 RID: 53575 RVA: 0x00201ED1 File Offset: 0x002000D1
	public GClass1612 Error
	{
		get
		{
			return this.Gclass1612_0;
		}
	}

	// Token: 0x170023AD RID: 9133
	// (get) Token: 0x0600D148 RID: 53576 RVA: 0x00201ED9 File Offset: 0x002000D9
	// (set) Token: 0x0600D149 RID: 53577 RVA: 0x00201EE1 File Offset: 0x002000E1
	public override GClass1540 Error { get; set; }

	// Token: 0x0600D14A RID: 53578 RVA: 0x00201EEA File Offset: 0x002000EA
	public GClass3452(T item, IReadOnlyDictionary<string, int> missingItems, EItemViewType viewType) : base(item, viewType)
	{
		this.IreadOnlyDictionary_0 = missingItems;
		this.method_2();
	}

	// Token: 0x0600D14B RID: 53579 RVA: 0x00201F11 File Offset: 0x00200111
	public GClass3452(T item, ItemContextAbstractClass sourceContext, IReadOnlyDictionary<string, int> missingItems) : base(item, sourceContext)
	{
		this.IreadOnlyDictionary_0 = missingItems;
		this.method_2();
	}

	// Token: 0x0600D14C RID: 53580 RVA: 0x00201F38 File Offset: 0x00200138
	public override ItemContextAbstractClass CreateChild(Item item)
	{
		return new GClass3452<Item>(item, this, this.IreadOnlyDictionary_0);
	}

	// Token: 0x0600D14D RID: 53581 RVA: 0x0056A89C File Offset: 0x00568A9C
	public void method_2()
	{
		bool flag = this.IreadOnlyDictionary_0.ContainsKey(this.Item.Id);
		Dictionary<Item, int> dictionary = null;
		CompoundItem compoundItem = this.Item as CompoundItem;
		if (compoundItem != null)
		{
			foreach (Item item in compoundItem.GetAllItems())
			{
				if (item != this.Item && this.IreadOnlyDictionary_0.ContainsKey(item.Id))
				{
					if (dictionary == null)
					{
						dictionary = new Dictionary<Item, int>();
					}
					dictionary[item] = this.IreadOnlyDictionary_0[item.Id];
				}
			}
		}
		this.Bool_0 = !dictionary.IsNullOrEmpty<KeyValuePair<Item, int>>();
		if (flag || this.Bool_0)
		{
			GClass1612 gclass = new GClass1612(flag ? this.Item : null, dictionary);
			if (flag)
			{
				this.Error = gclass;
			}
			if (this.Bool_0)
			{
				this.Gclass1612_0 = gclass;
			}
		}
	}

	// Token: 0x0400A273 RID: 41587
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A274 RID: 41588
	[NonSerialized]
	public GClass1612 Gclass1612_0;

	// Token: 0x0400A275 RID: 41589
	[NonSerialized]
	public EItemViewComponent[] EitemViewComponent_1 = new EItemViewComponent[]
	{
		EItemViewComponent.ResourceInfo
	};

	// Token: 0x0400A276 RID: 41590
	[CompilerGenerated]
	[NonSerialized]
	public GClass1540 Gclass1540_1;

	// Token: 0x0400A277 RID: 41591
	[NonSerialized]
	public IReadOnlyDictionary<string, int> IreadOnlyDictionary_0;
}
