using System;
using System.Reflection;
using ChatShared;
using Comfort.Common;
using Comfort.Communication;

// Token: 0x02000A0F RID: 2575
public class GClass1054 : Proxy4Interface<IChatsSession>, IChatsSession
{
	// Token: 0x060053CF RID: 21455 RVA: 0x001B001A File Offset: 0x001AE21A
	public static GClass1054 Create(Delegate[] delegates)
	{
		return new GClass1054(delegates);
	}

	// Token: 0x060053D0 RID: 21456 RVA: 0x001B0022 File Offset: 0x001AE222
	public GClass1054(Delegate[] delegates) : base(delegates)
	{
	}

	// Token: 0x060053D1 RID: 21457 RVA: 0x001B002B File Offset: 0x001AE22B
	public GClass1054(Delegate[] delegates, object obj) : base(delegates, obj)
	{
	}

	// Token: 0x060053D2 RID: 21458 RVA: 0x001B0035 File Offset: 0x001AE235
	public void Start(IChatMember member, Callback<IChatHandle, ChatInfo> callback)
	{
		base.Call(MethodBase.GetCurrentMethod(), new object[]
		{
			member,
			callback
		});
	}

	// Token: 0x060053D3 RID: 21459 RVA: 0x001B0050 File Offset: 0x001AE250
	public void Start_1(IChatMember member, string chatId, Callback<IChatHandle, ChatInfo> callback)
	{
		base.Call(MethodBase.GetCurrentMethod(), new object[]
		{
			member,
			chatId,
			callback
		});
	}

	// Token: 0x060053D4 RID: 21460 RVA: 0x001B006F File Offset: 0x001AE26F
	public void Close(Action callback)
	{
		base.Call(MethodBase.GetCurrentMethod(), new object[]
		{
			callback
		});
	}

	// Token: 0x060053D5 RID: 21461 RVA: 0x001B0086 File Offset: 0x001AE286
	public void Ban(string profileId, TimeSpan timeSpan, string description, Callback<DateTime> callback)
	{
		base.Call(MethodBase.GetCurrentMethod(), new object[]
		{
			profileId,
			timeSpan,
			description,
			callback
		});
	}

	// Token: 0x060053D6 RID: 21462 RVA: 0x001B00AF File Offset: 0x001AE2AF
	public void Unban(string profileId, string description, Callback callback)
	{
		base.Call(MethodBase.GetCurrentMethod(), new object[]
		{
			profileId,
			description,
			callback
		});
	}
}
