using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x02001452 RID: 5202
	[Serializable]
	public class ItemRequirement : Requirement, IExchangeRequirement
	{
		// Token: 0x17001901 RID: 6401
		// (get) Token: 0x0600A6B2 RID: 42674 RVA: 0x001E6AFB File Offset: 0x001E4CFB
		public override ERequirementType Type
		{
			get
			{
				return ERequirementType.Item;
			}
		}

		// Token: 0x17001902 RID: 6402
		// (get) Token: 0x0600A6B3 RID: 42675 RVA: 0x001E6AFE File Offset: 0x001E4CFE
		// (set) Token: 0x0600A6B4 RID: 42676 RVA: 0x001E6B06 File Offset: 0x001E4D06
		[JsonProperty("templateId")]
		public string TemplateId { get; set; }

		// Token: 0x17001903 RID: 6403
		// (get) Token: 0x0600A6B5 RID: 42677 RVA: 0x001E6B0F File Offset: 0x001E4D0F
		// (set) Token: 0x0600A6B6 RID: 42678 RVA: 0x001E6B17 File Offset: 0x001E4D17
		[JsonProperty("count")]
		public int BaseCount
		{
			get
			{
				return this.BaseCount_1;
			}
			set
			{
				this.BaseCount_1 = value;
				this.IntCount = value;
			}
		}

		// Token: 0x17001904 RID: 6404
		// (get) Token: 0x0600A6B7 RID: 42679 RVA: 0x001E6B27 File Offset: 0x001E4D27
		public double PreciseCount
		{
			get
			{
				return (double)this.IntCount;
			}
		}

		// Token: 0x17001905 RID: 6405
		// (get) Token: 0x0600A6B8 RID: 42680 RVA: 0x001E6B30 File Offset: 0x001E4D30
		// (set) Token: 0x0600A6B9 RID: 42681 RVA: 0x001E6B38 File Offset: 0x001E4D38
		[JsonProperty("isSpawnedInSession")]
		public bool IsSpawnedInSession { get; set; }

		// Token: 0x17001906 RID: 6406
		// (get) Token: 0x0600A6BA RID: 42682 RVA: 0x001E6B41 File Offset: 0x001E4D41
		// (set) Token: 0x0600A6BB RID: 42683 RVA: 0x001E6B49 File Offset: 0x001E4D49
		[JsonProperty("isFunctional")]
		public bool OnlyFunctional { get; set; }

		// Token: 0x17001907 RID: 6407
		// (get) Token: 0x0600A6BC RID: 42684 RVA: 0x001E6B52 File Offset: 0x001E4D52
		// (set) Token: 0x0600A6BD RID: 42685 RVA: 0x001E6B5A File Offset: 0x001E4D5A
		[JsonProperty("isEncoded")]
		public bool IsEncoded { get; set; }

		// Token: 0x17001908 RID: 6408
		// (get) Token: 0x0600A6BE RID: 42686 RVA: 0x001E6B63 File Offset: 0x001E4D63
		// (set) Token: 0x0600A6BF RID: 42687 RVA: 0x001E6B6B File Offset: 0x001E4D6B
		[JsonIgnore]
		public int UserItemsCount { get; set; }

		// Token: 0x17001909 RID: 6409
		// (get) Token: 0x0600A6C0 RID: 42688 RVA: 0x001E6B74 File Offset: 0x001E4D74
		// (set) Token: 0x0600A6C1 RID: 42689 RVA: 0x001E6B7C File Offset: 0x001E4D7C
		[JsonIgnore]
		public int IntCount { get; set; } = 1;

		// Token: 0x1700190A RID: 6410
		// (get) Token: 0x0600A6C2 RID: 42690 RVA: 0x004F5030 File Offset: 0x004F3230
		[JsonIgnore]
		public Item Item
		{
			get
			{
				Item result;
				if ((result = this.Item_1) == null)
				{
					result = (this.Item_1 = Singleton<ItemFactoryClass>.Instance.CreateItem(MongoID.Generate(true), this.TemplateId, null));
				}
				return result;
			}
		}

		// Token: 0x1700190B RID: 6411
		// (get) Token: 0x0600A6C3 RID: 42691 RVA: 0x001E6B85 File Offset: 0x001E4D85
		[JsonIgnore]
		public string ItemName
		{
			get
			{
				return (this.TemplateId + " ShortName").Localized(null);
			}
		}

		// Token: 0x1700190C RID: 6412
		// (set) Token: 0x0600A6C4 RID: 42692 RVA: 0x004F506C File Offset: 0x004F326C
		public float CountModifier
		{
			set
			{
				int num = Convert.ToInt32(Math.Max((float)this.BaseCount * (1f - value), 1f));
				if (this.IntCount == num)
				{
					return;
				}
				this.IntCount = num;
				this.Retest();
			}
		}

		// Token: 0x0600A6C5 RID: 42693 RVA: 0x004F50B0 File Offset: 0x004F32B0
		public static bool IsSuitableItem(IExchangeRequirement requirement, Item item)
		{
			if (item.TemplateId != requirement.TemplateId)
			{
				return false;
			}
			if (item.PinLockState == EItemPinLockState.Locked)
			{
				return false;
			}
			if (requirement.OnlyFunctional)
			{
				Weapon weapon = item as Weapon;
				if (weapon != null && weapon.MissingVitalParts.Any<Slot>())
				{
					return false;
				}
			}
			if (requirement.IsSpawnedInSession && !item.SpawnedInSession)
			{
				return false;
			}
			GInterface412 ginterface = item as GInterface412;
			return ginterface == null || !(requirement.Item is GInterface412) || ginterface.IsEncoded() == requirement.IsEncoded;
		}

		// Token: 0x0600A6C6 RID: 42694 RVA: 0x001E6B9D File Offset: 0x001E4D9D
		public bool IsSuitableItem(Item item)
		{
			return ItemRequirement.IsSuitableItem(this, item);
		}

		// Token: 0x0600A6C7 RID: 42695 RVA: 0x004F513C File Offset: 0x004F333C
		public void Retest()
		{
			if (this.UserItemsCount >= this.IntCount && this.NotEmptyCompoundItems > 0 && this.UserItemsCount - this.NotEmptyCompoundItems < this.IntCount)
			{
				base.Error = new GClass1563();
			}
			else
			{
				base.Error = null;
			}
			base.TestRequirement(this.UserItemsCount, this.IntCount);
		}

		// Token: 0x0600A6C8 RID: 42696 RVA: 0x004F519C File Offset: 0x004F339C
		public void Test(IEnumerable<Item> value)
		{
			this.UserItemsCount = 0;
			this.NotEmptyCompoundItems = 0;
			foreach (Item item in value)
			{
				if (this.IsSuitableItem(item))
				{
					this.UserItemsCount += item.StackObjectsCount;
					CompoundItem compoundItem = item as CompoundItem;
					if (compoundItem != null && !compoundItem.IsEmpty)
					{
						this.NotEmptyCompoundItems++;
					}
				}
			}
			this.Retest();
		}

		// Token: 0x040086E8 RID: 34536
		[NonSerialized]
		public int NotEmptyCompoundItems;

		// Token: 0x040086E9 RID: 34537
		[NonSerialized]
		public Item Item_1;

		// Token: 0x040086F0 RID: 34544
		[NonSerialized]
		public int BaseCount_1 = 1;
	}
}
