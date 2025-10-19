using System;
using EFT.InventoryLogic;

// Token: 0x02001AB6 RID: 6838
public class GClass3435 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D0C2 RID: 53442 RVA: 0x00201658 File Offset: 0x001FF858
	public GClass3435(NotesManagerClass notesManager, GClass3107 note)
	{
		this.NotesManager = notesManager;
		this.Note = note;
	}

	// Token: 0x0600D0C3 RID: 53443 RVA: 0x0020166E File Offset: 0x001FF86E
	public GStruct153 Execute()
	{
		return this.NotesManager.AddNote(this.Note, false);
	}

	// Token: 0x0600D0C4 RID: 53444 RVA: 0x00201687 File Offset: 0x001FF887
	public void RollBack()
	{
		this.NotesManager.RemoveNote(this.Note);
	}

	// Token: 0x0600D0C5 RID: 53445 RVA: 0x0020169A File Offset: 0x001FF89A
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600D0C6 RID: 53446 RVA: 0x0020169C File Offset: 0x001FF89C
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A1F6 RID: 41462
	public readonly NotesManagerClass NotesManager;

	// Token: 0x0400A1F7 RID: 41463
	public readonly GClass3107 Note;
}
