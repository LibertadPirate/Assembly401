using System;
using System.Linq;
using EFT;
using EFT.Dialogs;
using EFT.InventoryLogic;

// Token: 0x02001C33 RID: 7219
public class GClass3618 : GClass3617
{
	// Token: 0x0600DAF3 RID: 56051 RVA: 0x00208CD7 File Offset: 0x00206ED7
	public GClass3618(Profile profile, AbstractQuestControllerClass quests, InventoryController inventoryController) : base(profile, quests, inventoryController)
	{
	}

	// Token: 0x0600DAF4 RID: 56052 RVA: 0x00208CE2 File Offset: 0x00206EE2
	public override void SetUp()
	{
	}

	// Token: 0x0600DAF5 RID: 56053 RVA: 0x00581BE8 File Offset: 0x0057FDE8
	public override void SetCurrentDialog(GClass3620 dialog)
	{
		base.SetCurrentDialog(dialog);
		if (base.CurrentDialog != dialog && dialog != null)
		{
			if (dialog.DialogSide == EDialogSide.Npc)
			{
				base.LastNpcLine = dialog.Lines.FirstOrDefault<GClass3625>();
				GClass3625 lastNpcLine = base.LastNpcLine;
				if (lastNpcLine == null)
				{
					return;
				}
				lastNpcLine.Execute();
				return;
			}
		}
	}

	// Token: 0x0600DAF6 RID: 56054 RVA: 0x00208CE4 File Offset: 0x00206EE4
	public override void StartDialog(MongoID traderId, MongoID? entryDialogId = null, GInterface462 animationController = null)
	{
	}
}
