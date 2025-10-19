using System;
using EFT.InventoryLogic;

// Token: 0x02001AB8 RID: 6840
public class GClass3437 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D0CC RID: 53452 RVA: 0x00201703 File Offset: 0x001FF903
	public GClass3437(NotesManagerClass notesManager, int index, GClass3107 deletedNote)
	{
		this.NotesManager = notesManager;
		this.Index = index;
		this.Gclass3107_0 = deletedNote;
	}

	// Token: 0x0600D0CD RID: 53453 RVA: 0x00201720 File Offset: 0x001FF920
	public GStruct153 Execute()
	{
		return this.NotesManager.DeleteNote(this.Index, false);
	}

	// Token: 0x0600D0CE RID: 53454 RVA: 0x00201739 File Offset: 0x001FF939
	public void RollBack()
	{
		this.NotesManager.InsertNote(this.Index, this.Gclass3107_0);
	}

	// Token: 0x0600D0CF RID: 53455 RVA: 0x00201752 File Offset: 0x001FF952
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600D0D0 RID: 53456 RVA: 0x00201754 File Offset: 0x001FF954
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A1FD RID: 41469
	public readonly NotesManagerClass NotesManager;

	// Token: 0x0400A1FE RID: 41470
	public readonly int Index;

	// Token: 0x0400A1FF RID: 41471
	[NonSerialized]
	public GClass3107 Gclass3107_0;
}
