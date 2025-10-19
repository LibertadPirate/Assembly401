using System;
using System.Collections.Generic;
using EFT.Dialogs;
using EFT.Quests;

// Token: 0x02001C56 RID: 7254
public class GClass3654 : GClass3652
{
	// Token: 0x0600DBB8 RID: 56248 RVA: 0x002095A8 File Offset: 0x002077A8
	public GClass3654()
	{
	}

	// Token: 0x0600DBB9 RID: 56249 RVA: 0x002095B0 File Offset: 0x002077B0
	public GClass3654(IReadOnlyList<GClass3651> conditions) : base(conditions)
	{
	}

	// Token: 0x17002610 RID: 9744
	// (get) Token: 0x0600DBBA RID: 56250 RVA: 0x002095B9 File Offset: 0x002077B9
	public override ELogicalCompareMethod LogicalCompareMethod
	{
		get
		{
			return ELogicalCompareMethod.And;
		}
	}

	// Token: 0x17002611 RID: 9745
	// (get) Token: 0x0600DBBB RID: 56251 RVA: 0x002095BC File Offset: 0x002077BC
	public override EDialogConditionType Type
	{
		get
		{
			return EDialogConditionType.LogicalSubGroup;
		}
	}
}
