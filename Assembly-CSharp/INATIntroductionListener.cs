using System;
using System.Net;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E05 RID: 3589
public interface INATIntroductionListener
{
	// Token: 0x06006F1F RID: 28447
	void OnNatIntroductionRequest(IPEndPoint localEndPoint, IPEndPoint remoteEndPoint, string token);

	// Token: 0x06006F20 RID: 28448
	void OnNatIntroductionSuccess(IPEndPoint targetEndPoint, NatAddressType type, string token);
}
