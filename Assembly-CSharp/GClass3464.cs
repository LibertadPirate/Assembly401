using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x02002026 RID: 8230
public class GClass3464 : ItemContextAbstractClass
{
	// Token: 0x0600FFF9 RID: 65529 RVA: 0x002257B3 File Offset: 0x002239B3
	public GClass3464(IReadOnlyDictionary<Item, TimeSpan> itemExpirationTimeDict, Item item, EItemViewType viewType) : base(item, viewType, null)
	{
		this.IreadOnlyDictionary_0 = itemExpirationTimeDict;
	}

	// Token: 0x0600FFFA RID: 65530 RVA: 0x002257C5 File Offset: 0x002239C5
	public GClass3464(Item item, GClass3464 sourceContext) : base(item, sourceContext.ViewType, sourceContext)
	{
		this.IreadOnlyDictionary_0 = sourceContext.IreadOnlyDictionary_0;
	}

	// Token: 0x0600FFFB RID: 65531 RVA: 0x002257E1 File Offset: 0x002239E1
	public override ItemContextAbstractClass CreateChild(Item item)
	{
		return new GClass3464(item, this);
	}

	// Token: 0x0600FFFC RID: 65532 RVA: 0x002257EA File Offset: 0x002239EA
	public bool TryGetExpirationTime(Item item, out TimeSpan time)
	{
		return this.IreadOnlyDictionary_0.TryGetValue(item, out time);
	}

	// Token: 0x0400C434 RID: 50228
	[NonSerialized]
	public IReadOnlyDictionary<Item, TimeSpan> IreadOnlyDictionary_0;
}
