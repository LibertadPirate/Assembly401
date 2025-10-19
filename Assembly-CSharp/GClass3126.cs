using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x0200192D RID: 6445
public class GClass3126 : ISerializer<Slot>
{
	// Token: 0x0600C825 RID: 51237 RVA: 0x00552934 File Offset: 0x00550B34
	public Slot Deserialize()
	{
		if ("64479fdf9731c8fadc0642c1".Equals(this._proto, StringComparison.InvariantCultureIgnoreCase))
		{
			return new GClass3125(this._name, this._props.filters, this._required, (this._name == "patron_in_weapon") ? EParentMergeType.DontMerge : (this._mergeSlotWithChildren ? EParentMergeType.Merge : EParentMergeType.InheritFromItem));
		}
		return new Slot(this._name, this._props.filters, this._required, (this._name == "patron_in_weapon") ? EParentMergeType.DontMerge : (this._mergeSlotWithChildren ? EParentMergeType.Merge : EParentMergeType.InheritFromItem));
	}

	// Token: 0x0600C826 RID: 51238 RVA: 0x001FC022 File Offset: 0x001FA222
	public object Serialize(Slot t)
	{
		return this;
	}

	// Token: 0x04009CC4 RID: 40132
	[NonSerialized]
	public const string String_0 = "64479fdf9731c8fadc0642c1";

	// Token: 0x04009CC5 RID: 40133
	public string _name;

	// Token: 0x04009CC6 RID: 40134
	public bool _required;

	// Token: 0x04009CC7 RID: 40135
	public GClass3126.GClass3127 _props;

	// Token: 0x04009CC8 RID: 40136
	public bool _mergeSlotWithChildren;

	// Token: 0x04009CC9 RID: 40137
	public string _proto;

	// Token: 0x0200311D RID: 12573
	public class GClass3127
	{
		// Token: 0x040109F8 RID: 68088
		public ItemFilter[] filters;
	}
}
