using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001447 RID: 5191
[JsonObject(MemberSerialization.OptIn)]
public struct GStruct299 : GInterface234
{
	// Token: 0x170018ED RID: 6381
	// (get) Token: 0x0600A67A RID: 42618 RVA: 0x001E6864 File Offset: 0x001E4A64
	// (set) Token: 0x0600A67B RID: 42619 RVA: 0x001E686C File Offset: 0x001E4A6C
	public IExchangeRequirement[] Requirements { readonly get; set; }

	// Token: 0x170018EE RID: 6382
	// (get) Token: 0x0600A67C RID: 42620 RVA: 0x001E6875 File Offset: 0x001E4A75
	public EMemberCategory MemberType
	{
		get
		{
			return EMemberCategory.Trader;
		}
	}

	// Token: 0x170018EF RID: 6383
	// (get) Token: 0x0600A67D RID: 42621 RVA: 0x001E6878 File Offset: 0x001E4A78
	public int CurrentItemCount
	{
		get
		{
			if (this.BuyRestrictionMax <= 0)
			{
				return this.Item.StackObjectsCount;
			}
			return Mathf.Min(this.Item.StackObjectsCount, this.BuyRestrictionMax - this.BuyRestrictionCurrent);
		}
	}

	// Token: 0x170018F0 RID: 6384
	// (get) Token: 0x0600A67E RID: 42622 RVA: 0x001E68AC File Offset: 0x001E4AAC
	// (set) Token: 0x0600A67F RID: 42623 RVA: 0x001E68B4 File Offset: 0x001E4AB4
	public Item Item { readonly get; set; }

	// Token: 0x170018F1 RID: 6385
	// (get) Token: 0x0600A680 RID: 42624 RVA: 0x001E68BD File Offset: 0x001E4ABD
	[JsonProperty("id")]
	public string Id
	{
		get
		{
			Item item = this.Item;
			if (item == null)
			{
				return null;
			}
			return item.Id;
		}
	}

	// Token: 0x170018F2 RID: 6386
	// (get) Token: 0x0600A681 RID: 42625 RVA: 0x004F4C1C File Offset: 0x004F2E1C
	public string TemplateId
	{
		get
		{
			Item item = this.Item;
			MongoID? mongoID = (item != null) ? new MongoID?(item.TemplateId) : null;
			if (mongoID == null)
			{
				return null;
			}
			return mongoID.GetValueOrDefault();
		}
	}

	// Token: 0x170018F3 RID: 6387
	// (get) Token: 0x0600A682 RID: 42626 RVA: 0x001E68D0 File Offset: 0x001E4AD0
	public readonly bool OnlyMoney { get; }

	// Token: 0x170018F4 RID: 6388
	// (get) Token: 0x0600A683 RID: 42627 RVA: 0x001E68D8 File Offset: 0x001E4AD8
	public readonly bool SellInOnePiece { get; }

	// Token: 0x170018F5 RID: 6389
	// (get) Token: 0x0600A684 RID: 42628 RVA: 0x001E68E0 File Offset: 0x001E4AE0
	public DateTime EndTime
	{
		get
		{
			return DateTime.MaxValue;
		}
	}

	// Token: 0x170018F6 RID: 6390
	// (get) Token: 0x0600A685 RID: 42629 RVA: 0x001E68E7 File Offset: 0x001E4AE7
	// (set) Token: 0x0600A686 RID: 42630 RVA: 0x001E68EF File Offset: 0x001E4AEF
	public int BuyRestrictionMax { readonly get; set; }

	// Token: 0x170018F7 RID: 6391
	// (get) Token: 0x0600A687 RID: 42631 RVA: 0x001E68F8 File Offset: 0x001E4AF8
	// (set) Token: 0x0600A688 RID: 42632 RVA: 0x001E6900 File Offset: 0x001E4B00
	public int BuyRestrictionCurrent { readonly get; set; }

	// Token: 0x040086B1 RID: 34481
	[CompilerGenerated]
	[NonSerialized]
	public IExchangeRequirement[] IexchangeRequirement_0;

	// Token: 0x040086B2 RID: 34482
	[CompilerGenerated]
	[NonSerialized]
	public Item Item_0;

	// Token: 0x040086B3 RID: 34483
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040086B4 RID: 34484
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040086B5 RID: 34485
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x040086B6 RID: 34486
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x040086B7 RID: 34487
	[JsonProperty("count")]
	public int Count;

	// Token: 0x040086B8 RID: 34488
	public bool RemoveReferenceItem;

	// Token: 0x040086B9 RID: 34489
	[JsonIgnore]
	public bool IsTool;
}
