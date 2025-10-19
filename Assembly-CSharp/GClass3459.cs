using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001AD8 RID: 6872
public class GClass3459 : GClass3458, GInterface436
{
	// Token: 0x170023AE RID: 9134
	// (get) Token: 0x0600D152 RID: 53586 RVA: 0x0056A998 File Offset: 0x00568B98
	public override ItemRotation? RotationLock
	{
		get
		{
			if (!this.Boolean_0)
			{
				return new ItemRotation?(ItemRotation.Horizontal);
			}
			return null;
		}
	}

	// Token: 0x170023AF RID: 9135
	// (get) Token: 0x0600D153 RID: 53587 RVA: 0x00201F74 File Offset: 0x00200174
	public bool Boolean_0
	{
		get
		{
			return this.EitemType_0 == GClass3459.EItemType.Inventory;
		}
	}

	// Token: 0x170023B0 RID: 9136
	// (get) Token: 0x0600D154 RID: 53588 RVA: 0x00201F7F File Offset: 0x0020017F
	public override bool ModificationAvailable { get; }

	// Token: 0x170023B1 RID: 9137
	// (get) Token: 0x0600D155 RID: 53589 RVA: 0x00201F87 File Offset: 0x00200187
	public bool AddingToFavoriteAvailable { get; }

	// Token: 0x170023B2 RID: 9138
	// (get) Token: 0x0600D156 RID: 53590 RVA: 0x00201F8F File Offset: 0x0020018F
	public GClass2181 FavoriteItems
	{
		get
		{
			return this.Gclass2181_0;
		}
	}

	// Token: 0x0600D157 RID: 53591 RVA: 0x00201F97 File Offset: 0x00200197
	public bool ShouldSetFavoriteIcon(Item item, out bool isFavorite)
	{
		isFavorite = this.Gclass2181_0.Contains(item.Id);
		return this.EitemType_0 == GClass3459.EItemType.AreaStash && this.AddingToFavoriteAvailable;
	}

	// Token: 0x170023B3 RID: 9139
	// (get) Token: 0x0600D158 RID: 53592 RVA: 0x00201FC2 File Offset: 0x002001C2
	public override bool DragAvailable
	{
		get
		{
			return ((this.ModificationAvailable || base.ItemContextAbstractClass == null) ? this.ModificationAvailable : base.ItemContextAbstractClass.ModificationAvailable) && base.DragAvailable;
		}
	}

	// Token: 0x170023B4 RID: 9140
	// (get) Token: 0x0600D159 RID: 53593 RVA: 0x00201FF1 File Offset: 0x002001F1
	public override IEnumerable<EItemViewComponent> ViewComponents
	{
		get
		{
			if (this.EitemType_0 != GClass3459.EItemType.AreaStash)
			{
				return ItemContextAbstractClass.EitemViewComponent_0;
			}
			return this.EitemViewComponent_1;
		}
	}

	// Token: 0x0600D15A RID: 53594 RVA: 0x00202008 File Offset: 0x00200208
	public override ItemInfoInteractionsAbstractClass<EItemInfoButton> GetItemContextInteractions(Action closeAction)
	{
		return new GClass3769(this, ItemUiContext.Instance, this.Boolean_0, this.AddingToFavoriteAvailable, closeAction);
	}

	// Token: 0x0600D15B RID: 53595 RVA: 0x0056A9C0 File Offset: 0x00568BC0
	public override bool CanQuickMoveTo(ETargetContainer targetContainer)
	{
		bool result;
		if (this.EitemType_0 == GClass3459.EItemType.AreaStash)
		{
			result = (targetContainer == ETargetContainer.Stash);
		}
		else
		{
			result = (targetContainer == ETargetContainer.Stash || targetContainer == ETargetContainer.Equipment);
		}
		return result;
	}

	// Token: 0x0600D15C RID: 53596 RVA: 0x0056A9EC File Offset: 0x00568BEC
	public GClass3459(Item item, GClass3459.EItemType itemType, GClass2181 favoriteItems, bool addingToFavoriteAvailable) : base(item, (itemType == GClass3459.EItemType.Inventory) ? EItemViewType.Inventory : EItemViewType.HideoutAreaStash)
	{
		this.Gclass2181_0 = favoriteItems;
		this.EitemType_0 = itemType;
		this.ModificationAvailable = 1;
		this.AddingToFavoriteAvailable = addingToFavoriteAvailable;
	}

	// Token: 0x0600D15D RID: 53597 RVA: 0x00202022 File Offset: 0x00200222
	public GClass3459(Item item, bool modificationAvailable, GClass3459.EItemType itemType, GClass2181 favoriteItems, bool addingToFavoriteAvailable, GClass3459 source) : base(item, source)
	{
		this.Gclass2181_0 = favoriteItems;
		this.EitemType_0 = itemType;
		this.ModificationAvailable = modificationAvailable;
		this.AddingToFavoriteAvailable = addingToFavoriteAvailable;
	}

	// Token: 0x0600D15E RID: 53598 RVA: 0x0020205F File Offset: 0x0020025F
	public override ItemContextAbstractClass CreateChild(Item item)
	{
		return new GClass3459(item, this.Boolean_0, this.EitemType_0, this.Gclass2181_0, this.AddingToFavoriteAvailable, this);
	}

	// Token: 0x0400A278 RID: 41592
	[NonSerialized]
	public EItemViewComponent[] EitemViewComponent_1 = new EItemViewComponent[]
	{
		EItemViewComponent.WeaponSkill,
		EItemViewComponent.QuestItem,
		EItemViewComponent.TogglableComponent
	};

	// Token: 0x0400A279 RID: 41593
	[NonSerialized]
	public GClass3459.EItemType EitemType_0;

	// Token: 0x0400A27A RID: 41594
	[NonSerialized]
	public GClass2181 Gclass2181_0;

	// Token: 0x0400A27B RID: 41595
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400A27C RID: 41596
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x020031E5 RID: 12773
	public enum EItemType
	{
		// Token: 0x04010D17 RID: 68887
		Inventory,
		// Token: 0x04010D18 RID: 68888
		AreaStash,
		// Token: 0x04010D19 RID: 68889
		HandoverWindow
	}
}
