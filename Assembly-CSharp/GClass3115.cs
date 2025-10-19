using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001904 RID: 6404
public class GClass3115 : StashGridClass
{
	// Token: 0x0600C741 RID: 51009 RVA: 0x001FB6D1 File Offset: 0x001F98D1
	public GClass3115(string id, int gridWidth, int gridHeight, bool canStretchVertically, ItemFilter[] filters, CompoundItem parentItem) : base(id, gridWidth, gridHeight, canStretchVertically, filters, parentItem)
	{
	}

	// Token: 0x0600C742 RID: 51010 RVA: 0x005504B4 File Offset: 0x0054E6B4
	public override GStruct154<GClass3413> RemoveInternal(Item item, bool simulate, bool ignoreRestrictions)
	{
		GClass3115.Class2310 @class = new GClass3115.Class2310();
		@class.item = item;
		GStruct154<GClass3413> gstruct = base.RemoveInternal(@class.item, simulate, ignoreRestrictions);
		if (gstruct.Failed || simulate || this.ItemCollection.Keys.Any(new Func<Item, bool>(@class.method_0)))
		{
			return gstruct;
		}
		Item item2 = @class.item.CloneItemWithSameId<Item>();
		GStruct154<GClass3415> gstruct2 = base.AddAnywhere(item2, EErrorHandlingType.Ignore);
		if (gstruct2.Succeeded)
		{
			return gstruct;
		}
		gstruct.Value.RollBack();
		return gstruct2.Error;
	}

	// Token: 0x020030F7 RID: 12535
	[CompilerGenerated]
	public class Class2310
	{
		// Token: 0x06013E5B RID: 81499 RVA: 0x002500CD File Offset: 0x0024E2CD
		public bool method_0(Item existingItem)
		{
			return existingItem.TemplateId == this.item.TemplateId;
		}

		// Token: 0x040109A4 RID: 68004
		public Item item;
	}
}
