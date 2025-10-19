using System;
using System.Reflection;
using ChatShared;
using Comfort.Communication;

// Token: 0x02000A0E RID: 2574
public class GClass1053 : Proxy4Interface<IChatMember>, IChatMember
{
	// Token: 0x060053C5 RID: 21445 RVA: 0x001AFF56 File Offset: 0x001AE156
	public static GClass1053 Create(Delegate[] delegates)
	{
		return new GClass1053(delegates);
	}

	// Token: 0x060053C6 RID: 21446 RVA: 0x001AFF5E File Offset: 0x001AE15E
	public GClass1053(Delegate[] delegates) : base(delegates)
	{
	}

	// Token: 0x060053C7 RID: 21447 RVA: 0x001AFF67 File Offset: 0x001AE167
	public GClass1053(Delegate[] delegates, object obj) : base(delegates, obj)
	{
	}

	// Token: 0x060053C8 RID: 21448 RVA: 0x001AFF71 File Offset: 0x001AE171
	public void Add(ChatRoomMember[] members)
	{
		base.Call(MethodBase.GetCurrentMethod(), new object[]
		{
			members
		});
	}

	// Token: 0x060053C9 RID: 21449 RVA: 0x001AFF88 File Offset: 0x001AE188
	public void Remove(string[] members)
	{
		base.Call(MethodBase.GetCurrentMethod(), new object[]
		{
			members
		});
	}

	// Token: 0x060053CA RID: 21450 RVA: 0x001AFF9F File Offset: 0x001AE19F
	public void Receive(Message message)
	{
		base.Call(MethodBase.GetCurrentMethod(), new object[]
		{
			message
		});
	}

	// Token: 0x060053CB RID: 21451 RVA: 0x001AFFB6 File Offset: 0x001AE1B6
	public void ReceiveReplay(Message message, Message replayMessage)
	{
		base.Call(MethodBase.GetCurrentMethod(), new object[]
		{
			message,
			replayMessage
		});
	}

	// Token: 0x060053CC RID: 21452 RVA: 0x001AFFD1 File Offset: 0x001AE1D1
	public void SetBanned(string memberId, DateTime toDateTime)
	{
		base.Call(MethodBase.GetCurrentMethod(), new object[]
		{
			memberId,
			toDateTime
		});
	}

	// Token: 0x060053CD RID: 21453 RVA: 0x001AFFF1 File Offset: 0x001AE1F1
	public void SetUnbanned(string memberId)
	{
		base.Call(MethodBase.GetCurrentMethod(), new object[]
		{
			memberId
		});
	}

	// Token: 0x060053CE RID: 21454 RVA: 0x001B0008 File Offset: 0x001AE208
	public void Drop()
	{
		base.Call(MethodBase.GetCurrentMethod(), Array.Empty<object>());
	}
}
