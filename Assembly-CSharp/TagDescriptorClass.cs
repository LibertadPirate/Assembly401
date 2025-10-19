using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001089 RID: 4233
public class TagDescriptorClass : BaseDescriptorClass
{
	// Token: 0x0600846D RID: 33901 RVA: 0x004888DC File Offset: 0x00486ADC
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		TagComponent itemComponent = gstruct.Value.GetItemComponent<TagComponent>();
		if (itemComponent == null)
		{
			return new Player.GClass1537(gstruct.Value, typeof(TagComponent));
		}
		GStruct154<GClass3441> gstruct2 = itemComponent.Set(this.TagName, this.TagColor, true);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		return new GClass3501(base.OperationId, player.InventoryController, gstruct2.Value);
	}

	// Token: 0x0600846E RID: 33902 RVA: 0x001D0369 File Offset: 0x001CE569
	public override string ToString()
	{
		return string.Format("{0}, ItemId {1}, Name: {2}, Color: {3}", new object[]
		{
			base.ToString(),
			this.ItemId,
			this.TagName,
			this.TagColor
		});
	}

	// Token: 0x04006EA9 RID: 28329
	public string ItemId;

	// Token: 0x04006EAA RID: 28330
	public string TagName;

	// Token: 0x04006EAB RID: 28331
	public int TagColor;
}
