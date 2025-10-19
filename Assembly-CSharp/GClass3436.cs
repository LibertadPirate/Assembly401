using System;
using EFT.InventoryLogic;

// Token: 0x02001AB7 RID: 6839
public class GClass3436 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D0C7 RID: 53447 RVA: 0x0020169F File Offset: 0x001FF89F
	public GClass3436(NotesManagerClass notesManager, int index, GClass3107 note, GClass3107 changedNote, string oldText)
	{
		this.NotesManager = notesManager;
		this.Index = index;
		this.Note = note;
		this.Gclass3107_0 = changedNote;
		this.String_0 = oldText;
	}

	// Token: 0x0600D0C8 RID: 53448 RVA: 0x002016CC File Offset: 0x001FF8CC
	public GStruct153 Execute()
	{
		return this.NotesManager.EditNote(this.Index, this.Note, false);
	}

	// Token: 0x0600D0C9 RID: 53449 RVA: 0x002016EB File Offset: 0x001FF8EB
	public void RollBack()
	{
		this.Gclass3107_0.Text = this.String_0;
	}

	// Token: 0x0600D0CA RID: 53450 RVA: 0x002016FE File Offset: 0x001FF8FE
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600D0CB RID: 53451 RVA: 0x00201700 File Offset: 0x001FF900
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A1F8 RID: 41464
	public readonly NotesManagerClass NotesManager;

	// Token: 0x0400A1F9 RID: 41465
	public readonly int Index;

	// Token: 0x0400A1FA RID: 41466
	public readonly GClass3107 Note;

	// Token: 0x0400A1FB RID: 41467
	[NonSerialized]
	public GClass3107 Gclass3107_0;

	// Token: 0x0400A1FC RID: 41468
	[NonSerialized]
	public string String_0;
}
