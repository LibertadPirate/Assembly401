using System;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001AC5 RID: 6853
public class StashItemClass : CompoundItem
{
	// Token: 0x17002397 RID: 9111
	// (get) Token: 0x0600D0FF RID: 53503 RVA: 0x00201AF4 File Offset: 0x001FFCF4
	public override ItemTemplate Template
	{
		get
		{
			return this.StashTemplateClass ?? base.Template;
		}
	}

	// Token: 0x17002398 RID: 9112
	// (get) Token: 0x0600D100 RID: 53504 RVA: 0x00201B06 File Offset: 0x001FFD06
	public StashGridClass Grid
	{
		get
		{
			return this.Grids[0];
		}
	}

	// Token: 0x17002399 RID: 9113
	// (get) Token: 0x0600D101 RID: 53505 RVA: 0x00201B10 File Offset: 0x001FFD10
	public override bool IsContainer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700239A RID: 9114
	// (get) Token: 0x0600D102 RID: 53506 RVA: 0x00201B13 File Offset: 0x001FFD13
	public override bool CanBePickedUp
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600D103 RID: 53507 RVA: 0x00201B16 File Offset: 0x001FFD16
	public StashItemClass(string id, StashTemplateClass template) : base(id, template)
	{
		this.StashTemplateClass = template;
		this.Class2312_0 = new StashItemClass.Class2312(template.Grids[0], this);
		this.Grids = new StashGridClass[]
		{
			this.Class2312_0
		};
	}

	// Token: 0x0600D104 RID: 53508 RVA: 0x0056A1C8 File Offset: 0x005683C8
	public void UpdateBonuses(BonusController bonusController)
	{
		string stashTemplateId = bonusController.StashTemplateId;
		if (!string.IsNullOrEmpty(stashTemplateId) && stashTemplateId != this.StashTemplateClass._id)
		{
			StashTemplateClass stashTemplateClass = (StashTemplateClass)Singleton<ItemFactoryClass>.Instance.ItemTemplates[stashTemplateId];
			if (stashTemplateClass.Grids[0].GridHeight > this.StashTemplateClass.Grids[0].GridHeight)
			{
				this.StashTemplateClass = stashTemplateClass;
			}
		}
		int num = (int)bonusController.Calculate(EBonusType.StashRows, 0.0);
		int newHeight = this.StashTemplateClass.Grids[0].GridHeight + num;
		this.Class2312_0.Expand(newHeight);
	}

	// Token: 0x0400A22B RID: 41515
	public const string STASH_ITEM_ID = "hideout";

	// Token: 0x0400A22C RID: 41516
	public const string STASH_TEMPLATE_ID = "566abbc34bdc2d92178b4576";

	// Token: 0x0400A22D RID: 41517
	[NonSerialized]
	public StashTemplateClass StashTemplateClass;

	// Token: 0x0400A22E RID: 41518
	[NonSerialized]
	public StashItemClass.Class2312 Class2312_0;

	// Token: 0x020031DE RID: 12766
	public class Class2312 : StashGridClass
	{
		// Token: 0x17003291 RID: 12945
		// (get) Token: 0x060142F3 RID: 82675 RVA: 0x0025376F File Offset: 0x0025196F
		public override bool CanStretchVertically
		{
			get
			{
				return this.Bool_3;
			}
		}

		// Token: 0x060142F4 RID: 82676 RVA: 0x00253777 File Offset: 0x00251977
		public Class2312(StashGridClass grid, StashItemClass parentItem) : base(grid, parentItem)
		{
			this.Bool_3 = base.CanStretchVertically;
			this.Bool_2 = this.Bool_3;
		}

		// Token: 0x060142F5 RID: 82677 RVA: 0x00253799 File Offset: 0x00251999
		public override GStruct154<GClass3415> AddInternal(Item item, LocationInGrid location, bool simulate, bool ignoreRestrictions)
		{
			if (ignoreRestrictions)
			{
				this.Bool_3 = true;
			}
			GStruct154<GClass3415> result = base.AddInternal(item, location, simulate, ignoreRestrictions);
			if (ignoreRestrictions)
			{
				this.Bool_3 = this.Bool_2;
			}
			return result;
		}

		// Token: 0x060142F6 RID: 82678 RVA: 0x006E4A80 File Offset: 0x006E2C80
		public void Expand(int newHeight)
		{
			int gridHeight = base.GridHeight;
			int num = newHeight - gridHeight;
			if (num <= 0)
			{
				return;
			}
			int count = num * base.GridWidth;
			this.List_0.AddRange(Enumerable.Repeat<bool>(false, count));
			this.List_1.AddRange(Enumerable.Repeat<int>(0, count));
			this.List_2.AddRange(Enumerable.Repeat<int>(-1, count));
			base.GridHeight = newHeight;
			base.RevalidateSpaceBuffer();
			base.RaiseResizeEvent();
		}

		// Token: 0x04010D05 RID: 68869
		[NonSerialized]
		public bool Bool_2;

		// Token: 0x04010D06 RID: 68870
		[NonSerialized]
		public bool Bool_3;
	}
}
