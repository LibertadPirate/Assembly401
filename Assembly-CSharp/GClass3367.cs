using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001ACD RID: 6861
public class GClass3367 : Item, GInterface171
{
	// Token: 0x170023A2 RID: 9122
	// (get) Token: 0x0600D12C RID: 53548 RVA: 0x00201D9B File Offset: 0x001FFF9B
	public override float Weight
	{
		get
		{
			return this.Gclass1802_0.TotalWeight;
		}
	}

	// Token: 0x170023A3 RID: 9123
	// (get) Token: 0x0600D12D RID: 53549 RVA: 0x00201DA8 File Offset: 0x001FFFA8
	public override float TotalWeight
	{
		get
		{
			return this.Gclass1802_0.TotalWeight;
		}
	}

	// Token: 0x170023A4 RID: 9124
	// (get) Token: 0x0600D12E RID: 53550 RVA: 0x00201DB5 File Offset: 0x001FFFB5
	public override int Width
	{
		get
		{
			return this.Gclass1802_0.Width;
		}
	}

	// Token: 0x170023A5 RID: 9125
	// (get) Token: 0x0600D12F RID: 53551 RVA: 0x00201DC2 File Offset: 0x001FFFC2
	public override int Height
	{
		get
		{
			return this.Gclass1802_0.Height;
		}
	}

	// Token: 0x170023A6 RID: 9126
	// (get) Token: 0x0600D130 RID: 53552 RVA: 0x00201DCF File Offset: 0x001FFFCF
	public override ResourceKey Prefab
	{
		get
		{
			return ResourceKey.EmptyResourceKey;
		}
	}

	// Token: 0x0600D131 RID: 53553 RVA: 0x00201DD6 File Offset: 0x001FFFD6
	public GClass3367(GClass1802 info) : base(info.Id, GClass3367.Class2349_0)
	{
		this.Gclass1802_0 = info;
		this.StackObjectsCount = 1;
	}

	// Token: 0x0600D132 RID: 53554 RVA: 0x00201DFC File Offset: 0x001FFFFC
	public void SetItemInfo(GClass1802 itemInfo)
	{
		this.Gclass1802_0 = itemInfo;
		base.RaiseRefreshEvent(false, false);
	}

	// Token: 0x0600D133 RID: 53555 RVA: 0x00201E0D File Offset: 0x0020000D
	public override int GetHashSum()
	{
		return this.Gclass1802_0.Hash;
	}

	// Token: 0x0600D134 RID: 53556 RVA: 0x00201E1A File Offset: 0x0020001A
	public override GClass1802 GetInfo()
	{
		return this.Gclass1802_0;
	}

	// Token: 0x0400A246 RID: 41542
	[NonSerialized]
	public static GClass3367.Class2349 Class2349_0 = new GClass3367.Class2349();

	// Token: 0x0400A247 RID: 41543
	[NonSerialized]
	public GClass1802 Gclass1802_0;

	// Token: 0x020031E4 RID: 12772
	public class Class2349 : ItemTemplate
	{
		// Token: 0x17003293 RID: 12947
		// (get) Token: 0x0601430C RID: 82700 RVA: 0x00253893 File Offset: 0x00251A93
		public override IEnumerable<ResourceKey> AllResources
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x0601430D RID: 82701 RVA: 0x0025389C File Offset: 0x00251A9C
		public Class2349() : base(ItemFactoryClass.UNKNOWN_TEMPLATE_ID)
		{
			base._name = "UnknownItem";
			base._type = NodeType.Item;
		}
	}
}
