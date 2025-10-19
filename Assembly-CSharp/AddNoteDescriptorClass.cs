using System;
using EFT;

// Token: 0x0200106C RID: 4204
public class AddNoteDescriptorClass : BaseDescriptorClass
{
	// Token: 0x0600841C RID: 33820 RVA: 0x004877B0 File Offset: 0x004859B0
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct154<GClass3435> gstruct = player.Profile.Notes.AddNote(this.Note, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return new GClass3480(base.OperationId, player.InventoryController, gstruct.Value);
	}

	// Token: 0x0600841D RID: 33821 RVA: 0x001CFF37 File Offset: 0x001CE137
	public override string ToString()
	{
		return string.Format("{0}, Note: {1}", base.ToString(), this.Note);
	}

	// Token: 0x04006E6E RID: 28270
	public GClass3107 Note;
}
