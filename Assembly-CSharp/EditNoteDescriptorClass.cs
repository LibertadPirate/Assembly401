using System;
using EFT;

// Token: 0x02001074 RID: 4212
public class EditNoteDescriptorClass : BaseDescriptorClass
{
	// Token: 0x06008434 RID: 33844 RVA: 0x00487C2C File Offset: 0x00485E2C
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct154<GClass3436> gstruct = player.Profile.Notes.EditNote(this.Index, this.Note, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return new GClass3489(base.OperationId, player.InventoryController, gstruct.Value);
	}

	// Token: 0x06008435 RID: 33845 RVA: 0x001D0082 File Offset: 0x001CE282
	public override string ToString()
	{
		return string.Format("{0}, Index: {1}, Note: {2}", base.ToString(), this.Index, this.Note);
	}

	// Token: 0x04006E80 RID: 28288
	public int Index;

	// Token: 0x04006E81 RID: 28289
	public GClass3107 Note;
}
