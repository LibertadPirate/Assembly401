using System;
using System.Collections.Generic;
using System.Linq;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A5F RID: 6751
	[Serializable]
	public class AmmoBox : GClass3248, IAmmoContainer
	{
		// Token: 0x17002301 RID: 8961
		// (get) Token: 0x0600CDEA RID: 52714 RVA: 0x001FF9B2 File Offset: 0x001FDBB2
		// (set) Token: 0x0600CDEB RID: 52715 RVA: 0x001FF9BA File Offset: 0x001FDBBA
		public StackSlot Cartridges { get; set; }

		// Token: 0x17002302 RID: 8962
		// (get) Token: 0x0600CDEC RID: 52716 RVA: 0x001FF9C3 File Offset: 0x001FDBC3
		public int Count
		{
			get
			{
				return this.Cartridges.Count;
			}
		}

		// Token: 0x17002303 RID: 8963
		// (get) Token: 0x0600CDED RID: 52717 RVA: 0x001FF9D0 File Offset: 0x001FDBD0
		public int MaxCount
		{
			get
			{
				return this.Cartridges.MaxCount;
			}
		}

		// Token: 0x17002304 RID: 8964
		// (get) Token: 0x0600CDEE RID: 52718 RVA: 0x001FF9DD File Offset: 0x001FDBDD
		public override bool CanSellOnRagfair
		{
			get
			{
				return base.CanSellOnRagfair && this.Count > 0;
			}
		}

		// Token: 0x17002305 RID: 8965
		// (get) Token: 0x0600CDEF RID: 52719 RVA: 0x001FF9F2 File Offset: 0x001FDBF2
		public override bool MergesWithChildren
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002306 RID: 8966
		// (get) Token: 0x0600CDF0 RID: 52720 RVA: 0x001FF9F5 File Offset: 0x001FDBF5
		public override IEnumerable<IContainer> Containers
		{
			get
			{
				AmmoBox.Class2416 @class = new AmmoBox.Class2416(-2);
				@class.ammoBox_0 = this;
				return @class;
			}
		}

		// Token: 0x0600CDF1 RID: 52721 RVA: 0x001FFA05 File Offset: 0x001FDC05
		public override bool TryFindItem(string itemId, out Item item)
		{
			return base.method_5(itemId, out item) || this.Cartridges.TryFindItem(itemId, out item);
		}

		// Token: 0x0600CDF2 RID: 52722 RVA: 0x001FFA20 File Offset: 0x001FDC20
		public override bool TryFindItem(Func<Item, bool> predicate, out Item item)
		{
			if (predicate(this))
			{
				item = this;
				return true;
			}
			return this.Cartridges.TryFindItem(predicate, out item);
		}

		// Token: 0x17002307 RID: 8967
		// (get) Token: 0x0600CDF3 RID: 52723 RVA: 0x001FFA3D File Offset: 0x001FDC3D
		public override IEnumerable<EItemInfoButton> ItemInteractionButtons
		{
			get
			{
				return base.ItemInteractionButtons.Append(EItemInfoButton.UnloadAmmo);
			}
		}

		// Token: 0x0600CDF4 RID: 52724 RVA: 0x001FFA4C File Offset: 0x001FDC4C
		public AmmoBox(string id, AmmoBoxTemplate template) : base(id, template)
		{
			this.Cartridges = new StackSlot(template.StackSlots[0], this);
		}

		// Token: 0x0600CDF5 RID: 52725 RVA: 0x001FFA6A File Offset: 0x001FDC6A
		public override IContainer GetContainer(string containerId)
		{
			if (this.Cartridges != null && this.Cartridges.ID == containerId)
			{
				return this.Cartridges;
			}
			return null;
		}

		// Token: 0x0600CDF6 RID: 52726 RVA: 0x001FFA8F File Offset: 0x001FDC8F
		public AmmoItemClass GetBulletAtPosition(int index)
		{
			return (AmmoItemClass)this.Cartridges.GetItemAtPosition(index);
		}

		// Token: 0x0600CDF7 RID: 52727 RVA: 0x0055F8AC File Offset: 0x0055DAAC
		public override int GetHashSum()
		{
			int num = base.GetHashSum();
			if (this.Cartridges == null)
			{
				return num;
			}
			foreach (Item item in this.Cartridges.Items)
			{
				num = num * 23 + item.GetHashSum();
			}
			return num;
		}
	}
}
