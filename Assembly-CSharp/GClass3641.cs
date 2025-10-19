using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02001C50 RID: 7248
public class GClass3641 : GClass3632
{
	// Token: 0x0600DBA0 RID: 56224 RVA: 0x002094D0 File Offset: 0x002076D0
	public GClass3641()
	{
	}

	// Token: 0x0600DBA1 RID: 56225 RVA: 0x002094D8 File Offset: 0x002076D8
	public GClass3641(MongoID targetDialogId)
	{
		this.TargetDialogId = targetDialogId;
	}

	// Token: 0x17002607 RID: 9735
	// (get) Token: 0x0600DBA2 RID: 56226 RVA: 0x002094E7 File Offset: 0x002076E7
	// (set) Token: 0x0600DBA3 RID: 56227 RVA: 0x002094EF File Offset: 0x002076EF
	public MongoID TargetDialogId { get; set; }

	// Token: 0x17002608 RID: 9736
	// (get) Token: 0x0600DBA4 RID: 56228 RVA: 0x002094F8 File Offset: 0x002076F8
	public override GClass3629.EActionType Type
	{
		get
		{
			return GClass3629.EActionType.EmbedQuestDialog;
		}
	}

	// Token: 0x17002609 RID: 9737
	// (get) Token: 0x0600DBA5 RID: 56229 RVA: 0x002094FB File Offset: 0x002076FB
	public override bool Queued
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600DBA6 RID: 56230 RVA: 0x002094FE File Offset: 0x002076FE
	public override string ToString()
	{
		return string.Format("{0}: {1}", "TargetDialogId", this.TargetDialogId);
	}

	// Token: 0x0400A795 RID: 42901
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_1;
}
