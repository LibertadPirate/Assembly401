using System;
using EFT.UI.Chat;
using TMPro;
using UnityEngine;

// Token: 0x02002045 RID: 8261
public class GClass3933
{
	// Token: 0x0601011A RID: 65818 RVA: 0x00611960 File Offset: 0x0060FB60
	public static int Comparer(GClass3933 data1, GClass3933 data2)
	{
		if (data1.Pinned && !data2.Pinned)
		{
			return -1;
		}
		if (!data1.Pinned && data2.Pinned)
		{
			return 1;
		}
		if (data1.LocalDateTime < data2.LocalDateTime)
		{
			return 1;
		}
		if (data1.LocalDateTime > data2.LocalDateTime)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x0400C505 RID: 50437
	public DateTime LocalDateTime;

	// Token: 0x0400C506 RID: 50438
	public bool Pinned;

	// Token: 0x0400C507 RID: 50439
	public TMP_Text UsersCountLabel;

	// Token: 0x0400C508 RID: 50440
	public ChatMessageSendBlock ChatMessageSendBlock;

	// Token: 0x0400C509 RID: 50441
	public Action<bool, DialogueClass, DialogueView> OnDialogueSelected;

	// Token: 0x0400C50A RID: 50442
	public Action<DialogueClass> OnDialogueRemoved;

	// Token: 0x0400C50B RID: 50443
	public SocialNetworkClass SocialNetwork;

	// Token: 0x0400C50C RID: 50444
	public DialogueClass Dialogue;

	// Token: 0x0400C50D RID: 50445
	public Action<bool, DialogueClass> OnPinned;

	// Token: 0x0400C50E RID: 50446
	public Action<DialogueClass> OnTransferAll;

	// Token: 0x0400C50F RID: 50447
	public Action<DialogueClass, Vector2> OnContextMenuCalled;

	// Token: 0x0400C510 RID: 50448
	public Action<Vector2> OnChannelListCalled;
}
