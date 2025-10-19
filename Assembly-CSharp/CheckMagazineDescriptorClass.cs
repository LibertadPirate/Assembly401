using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x0200106F RID: 4207
public class CheckMagazineDescriptorClass : BaseDescriptorClass
{
	// Token: 0x06008425 RID: 33829 RVA: 0x00487984 File Offset: 0x00485B84
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return new CheckMagazineOperationClass(base.OperationId, player.InventoryController, this.CheckStatus, (int)this.SkillLevel, gstruct.Value, player.Profile);
	}

	// Token: 0x06008426 RID: 33830 RVA: 0x001CFFC2 File Offset: 0x001CE1C2
	public override string ToString()
	{
		return string.Format("{0}, ItemId: {1}", base.ToString(), this.ItemId);
	}

	// Token: 0x04006E73 RID: 28275
	public MongoID ItemId;

	// Token: 0x04006E74 RID: 28276
	public bool CheckStatus;

	// Token: 0x04006E75 RID: 28277
	public byte SkillLevel;
}
