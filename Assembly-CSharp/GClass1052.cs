using System;
using System.Reflection;
using ChatShared;
using Comfort.Communication;

// Token: 0x02000A0D RID: 2573
public class GClass1052 : Proxy4Interface<IChatHandle>, IChatHandle
{
	// Token: 0x060053BF RID: 21439 RVA: 0x001AFEF2 File Offset: 0x001AE0F2
	public static GClass1052 Create(Delegate[] delegates)
	{
		return new GClass1052(delegates);
	}

	// Token: 0x060053C0 RID: 21440 RVA: 0x001AFEFA File Offset: 0x001AE0FA
	public GClass1052(Delegate[] delegates) : base(delegates)
	{
	}

	// Token: 0x060053C1 RID: 21441 RVA: 0x001AFF03 File Offset: 0x001AE103
	public GClass1052(Delegate[] delegates, object obj) : base(delegates, obj)
	{
	}

	// Token: 0x060053C2 RID: 21442 RVA: 0x001AFF0D File Offset: 0x001AE10D
	public void Send(string text)
	{
		base.Call(MethodBase.GetCurrentMethod(), new object[]
		{
			text
		});
	}

	// Token: 0x060053C3 RID: 21443 RVA: 0x001AFF24 File Offset: 0x001AE124
	public void Replay(string text, string replayMessageId)
	{
		base.Call(MethodBase.GetCurrentMethod(), new object[]
		{
			text,
			replayMessageId
		});
	}

	// Token: 0x060053C4 RID: 21444 RVA: 0x001AFF3F File Offset: 0x001AE13F
	public void Close(Action callback)
	{
		base.Call(MethodBase.GetCurrentMethod(), new object[]
		{
			callback
		});
	}
}
