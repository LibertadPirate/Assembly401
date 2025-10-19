using System;
using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;

// Token: 0x02001ACC RID: 6860
public class GClass3366 : Item
{
	// Token: 0x1700239F RID: 9119
	// (get) Token: 0x0600D11F RID: 53535 RVA: 0x00201D26 File Offset: 0x001FFF26
	public override float TotalWeight
	{
		get
		{
			return this.Float_0;
		}
	}

	// Token: 0x170023A0 RID: 9120
	// (get) Token: 0x0600D120 RID: 53536 RVA: 0x00201D2E File Offset: 0x001FFF2E
	public override bool SpawnedInSession
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x170023A1 RID: 9121
	// (get) Token: 0x0600D121 RID: 53537 RVA: 0x00201D36 File Offset: 0x001FFF36
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			return GClass3366.Ienumerable_0;
		}
	}

	// Token: 0x0600D122 RID: 53538 RVA: 0x0056A5E0 File Offset: 0x005687E0
	public GClass3366(ItemTemplate template, IReadOnlyCollection<Item> items) : base(template._id, template)
	{
		this.Items = items;
		this.StackObjectsCount = 0;
		if (this.Items.IsNullOrEmpty<Item>())
		{
			throw new Exception("CollectiveItem must contain at least one real item");
		}
		this.MainItem = this.Items.First<Item>();
		base.CurrentAddress = new GClass3366.Class2460(this.MainItem.Parent);
		foreach (Item item in this.Items)
		{
			if (item.PinLockState == EItemPinLockState.Locked)
			{
				throw new Exception("CollectiveItem cannot contain locked items");
			}
			this.Float_0 += item.TotalWeight;
			this.StackObjectsCount += item.StackObjectsCount;
			this.Bool_0 |= item.SpawnedInSession;
		}
	}

	// Token: 0x0600D123 RID: 53539 RVA: 0x00201D3D File Offset: 0x001FFF3D
	public override int GetHashCode()
	{
		return this.MainItem.GetHashCode();
	}

	// Token: 0x0600D124 RID: 53540 RVA: 0x0056A6D8 File Offset: 0x005688D8
	public override bool Equals(object obj)
	{
		Item item = obj as Item;
		return item != null && this.method_5(item);
	}

	// Token: 0x0600D125 RID: 53541 RVA: 0x00201D4A File Offset: 0x001FFF4A
	public bool method_5(Item obj)
	{
		return obj == this || obj == this.MainItem;
	}

	// Token: 0x0600D126 RID: 53542 RVA: 0x00201D5B File Offset: 0x001FFF5B
	public static bool smethod_1(GClass3366 a, Item b)
	{
		return (a == null && b == null) || (a != null && a.method_5(b));
	}

	// Token: 0x0600D127 RID: 53543 RVA: 0x00201D71 File Offset: 0x001FFF71
	public static bool operator ==(GClass3366 a, Item b)
	{
		return GClass3366.smethod_1(a, b);
	}

	// Token: 0x0600D128 RID: 53544 RVA: 0x00201D7A File Offset: 0x001FFF7A
	public static bool operator !=(GClass3366 a, Item b)
	{
		return !GClass3366.smethod_1(a, b);
	}

	// Token: 0x0600D129 RID: 53545 RVA: 0x00201D86 File Offset: 0x001FFF86
	public static bool operator ==(Item b, GClass3366 a)
	{
		return GClass3366.smethod_1(a, b);
	}

	// Token: 0x0600D12A RID: 53546 RVA: 0x00201D8F File Offset: 0x001FFF8F
	public static bool operator !=(Item b, GClass3366 a)
	{
		return !GClass3366.smethod_1(a, b);
	}

	// Token: 0x0400A241 RID: 41537
	public readonly IReadOnlyCollection<Item> Items;

	// Token: 0x0400A242 RID: 41538
	public readonly Item MainItem;

	// Token: 0x0400A243 RID: 41539
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400A244 RID: 41540
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A245 RID: 41541
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_0 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect,
		EItemInfoButton.FilterSearch,
		EItemInfoButton.LinkedSearch,
		EItemInfoButton.NeededSearch,
		EItemInfoButton.AddToFavorites,
		EItemInfoButton.RemoveFromFavorites,
		EItemInfoButton.AddToWishlist,
		EItemInfoButton.SetUnLock
	};

	// Token: 0x020031E3 RID: 12771
	public class Class2460 : ItemAddress
	{
		// Token: 0x06014304 RID: 82692 RVA: 0x0025385C File Offset: 0x00251A5C
		public Class2460(ItemAddress realItemAddress) : base(realItemAddress.Container)
		{
			this.ItemAddress_0 = realItemAddress;
		}

		// Token: 0x17003292 RID: 12946
		// (get) Token: 0x06014305 RID: 82693 RVA: 0x00253871 File Offset: 0x00251A71
		public override string ContainerName
		{
			get
			{
				return this.ItemAddress_0.ContainerName;
			}
		}

		// Token: 0x06014306 RID: 82694 RVA: 0x0025387E File Offset: 0x00251A7E
		public override GStruct156<int> GetMaxAddCount(Item item)
		{
			return 0;
		}

		// Token: 0x06014307 RID: 82695 RVA: 0x006E4AF0 File Offset: 0x006E2CF0
		public override GStruct154<GClass3414> Add(Item item, bool simulate)
		{
			GClass3366 gclass = (GClass3366)item;
			item = gclass.MainItem;
			GStruct154<GClass3414> gstruct = this.ItemAddress_0.Add(item, simulate);
			if (gstruct.Failed)
			{
				return gstruct;
			}
			if (!simulate)
			{
				gclass.CurrentAddress = new GClass3366.Class2460(this.ItemAddress_0);
			}
			return new GClass3366.Class2460.Class2479(gclass, this, gstruct.Value, simulate);
		}

		// Token: 0x06014308 RID: 82696 RVA: 0x006E4B50 File Offset: 0x006E2D50
		public override GStruct154<GClass3414> AddWithoutRestrictions(Item item)
		{
			GClass3366 gclass = (GClass3366)item;
			item = gclass.MainItem;
			GStruct154<GClass3414> gstruct = this.ItemAddress_0.AddWithoutRestrictions(item);
			if (gstruct.Failed)
			{
				return gstruct;
			}
			gclass.CurrentAddress = new GClass3366.Class2460(this.ItemAddress_0);
			return new GClass3366.Class2460.Class2479(gclass, this, gstruct.Value, false);
		}

		// Token: 0x06014309 RID: 82697 RVA: 0x006E4BAC File Offset: 0x006E2DAC
		public override GStruct154<GClass3413> Remove(Item item, bool simulate)
		{
			GClass3366 gclass = (GClass3366)item;
			item = gclass.MainItem;
			GStruct154<GClass3413> gstruct = this.ItemAddress_0.Remove(item, simulate);
			if (gstruct.Failed)
			{
				return gstruct;
			}
			if (!simulate)
			{
				gclass.CurrentAddress = null;
			}
			return new GClass3366.Class2460.Class2478(gclass, this, gstruct.Value, simulate);
		}

		// Token: 0x0601430A RID: 82698 RVA: 0x006E4C00 File Offset: 0x006E2E00
		public override GStruct154<GClass3413> RemoveWithoutRestrictions(Item item)
		{
			GClass3366 gclass = (GClass3366)item;
			item = gclass.MainItem;
			GStruct154<GClass3413> gstruct = this.ItemAddress_0.RemoveWithoutRestrictions(item);
			if (gstruct.Failed)
			{
				return gstruct;
			}
			gclass.CurrentAddress = null;
			return new GClass3366.Class2460.Class2478(gclass, this, gstruct.Value, false);
		}

		// Token: 0x0601430B RID: 82699 RVA: 0x00253886 File Offset: 0x00251A86
		public override GClass1950 ToDescriptor()
		{
			return this.ItemAddress_0.ToDescriptor();
		}

		// Token: 0x04010D15 RID: 68885
		[NonSerialized]
		public ItemAddress ItemAddress_0;

		// Token: 0x02003AAE RID: 15022
		public class Class2479 : GClass3414
		{
			// Token: 0x0601618B RID: 90507 RVA: 0x002699CC File Offset: 0x00267BCC
			public Class2479(GClass3366 item, GClass3366.Class2460 to, GClass3414 realResult, bool simulated) : base(item, to, 1, simulated)
			{
				this.Gclass3414_0 = realResult;
			}

			// Token: 0x0601618C RID: 90508 RVA: 0x002699E0 File Offset: 0x00267BE0
			public override void RaiseEventsInternal(IItemOwner controller, CommandStatus status)
			{
				this.Gclass3414_0.RaiseEvents(controller, status);
			}

			// Token: 0x0601618D RID: 90509 RVA: 0x002699EF File Offset: 0x00267BEF
			public override void RollBackInternal()
			{
				this.Gclass3414_0.RollBack();
				this.Item.CurrentAddress = null;
			}

			// Token: 0x04012BDA RID: 76762
			[NonSerialized]
			public GClass3414 Gclass3414_0;
		}

		// Token: 0x02003AAF RID: 15023
		public class Class2478 : GClass3413
		{
			// Token: 0x0601618E RID: 90510 RVA: 0x00269A08 File Offset: 0x00267C08
			public Class2478(GClass3366 item, GClass3366.Class2460 from, GClass3413 realResult, bool simulated) : base(item, from, simulated)
			{
				this.Gclass3413_0 = realResult;
			}

			// Token: 0x0601618F RID: 90511 RVA: 0x00269A1B File Offset: 0x00267C1B
			public override void RaiseEventsInternal(IItemOwner controller, CommandStatus status)
			{
				this.Gclass3413_0.RaiseEvents(controller, status);
			}

			// Token: 0x06016190 RID: 90512 RVA: 0x00269A2A File Offset: 0x00267C2A
			public override void RollBackInternal()
			{
				this.Gclass3413_0.RollBack();
				this.Item.CurrentAddress = new GClass3366.Class2460(this.Gclass3413_0.Address);
			}

			// Token: 0x04012BDB RID: 76763
			[NonSerialized]
			public GClass3413 Gclass3413_0;
		}
	}
}
