using System;
using EFT;

// Token: 0x02001072 RID: 4210
public class GClass1963 : BaseDescriptorClass
{
	// Token: 0x0600842E RID: 33838 RVA: 0x00487AF0 File Offset: 0x00485CF0
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct154<GClass3437> gstruct = player.Profile.Notes.DeleteNote(this.Index, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return new GClass3487(base.OperationId, player.InventoryController, gstruct.Value);
	}

	// Token: 0x0600842F RID: 33839 RVA: 0x001D0055 File Offset: 0x001CE255
	public override string ToString()
	{
		return string.Format("{0}, Index: {1}", base.ToString(), this.Index);
	}

	// Token: 0x04006E7B RID: 28283
	public int Index;
}
