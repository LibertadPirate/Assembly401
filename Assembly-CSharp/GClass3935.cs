using System;
using ChatShared;
using EFT.UI.Chat;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02002050 RID: 8272
public class GClass3935
{
	// Token: 0x06010164 RID: 65892 RVA: 0x00226B24 File Offset: 0x00224D24
	public static int Comparer(GClass3935 data1, GClass3935 data2)
	{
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

	// Token: 0x0400C584 RID: 50564
	public DateTime LocalDateTime;

	// Token: 0x0400C585 RID: 50565
	public ChatMessageClass Message;

	// Token: 0x0400C586 RID: 50566
	public SocialNetworkClass SocialNetwork;

	// Token: 0x0400C587 RID: 50567
	public EMessageType DialogueType;

	// Token: 0x0400C588 RID: 50568
	public EMessageViewType MessageType;

	// Token: 0x0400C589 RID: 50569
	public UpdatableChatMember Member;

	// Token: 0x0400C58A RID: 50570
	[CanBeNull]
	public GClass1068 Quote;

	// Token: 0x0400C58B RID: 50571
	public Action<ChatMessageClass> ItemsTransfer;

	// Token: 0x0400C58C RID: 50572
	public Action<ChatMessageClass, Vector2> ContextMenuClicked;

	// Token: 0x0400C58D RID: 50573
	public Action<ChatMessageClass> MessageDoubleClicked;

	// Token: 0x0400C58E RID: 50574
	public Action<string> OfferSelected;
}
