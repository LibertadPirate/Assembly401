using System;
using ChatShared;
using Comfort.Communication;

// Token: 0x02000A06 RID: 2566
public abstract class GClass1049
{
	// Token: 0x060053AC RID: 21420 RVA: 0x001AFE9C File Offset: 0x001AE09C
	public static CommunicatorFactory Create(Action<string> errorCallback = null)
	{
		CommunicatorFactory communicatorFactory = CommunicatorFactory.Create<ChatRPC>(errorCallback);
		communicatorFactory.RegisterProxyFactory<IChatHandle>(new InterfaceFactory<IChatHandle>(GClass1052.Create));
		communicatorFactory.RegisterProxyFactory<IChatMember>(new InterfaceFactory<IChatMember>(GClass1053.Create));
		communicatorFactory.RegisterProxyFactory<IChatsSession>(new InterfaceFactory<IChatsSession>(GClass1054.Create));
		return communicatorFactory;
	}
}
