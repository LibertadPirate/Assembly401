using System;
using EFT.InventoryLogic;

// Token: 0x02001ACE RID: 6862
public class GClass3118 : StashGridClass
{
	// Token: 0x0600D136 RID: 53558 RVA: 0x0056A750 File Offset: 0x00568950
	public GClass3118(string id, CompoundItem parentItem) : base(id, 10, 10, true, false, Array.Empty<ItemFilter>(), parentItem, -1)
	{
	}

	// Token: 0x0600D137 RID: 53559 RVA: 0x00201E2E File Offset: 0x0020002E
	public override GStruct154<GClass3415> AddInternal(Item item, LocationInGrid location, bool simulate, bool ignoreRestrictions)
	{
		return base.AddInternal(item, this.FindFreeSpace(item), simulate, true);
	}
}
