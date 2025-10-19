using System;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E06 RID: 3590
public class GClass1472 : INATIntroductionListener
{
	// Token: 0x14000144 RID: 324
	// (add) Token: 0x06006F21 RID: 28449 RVA: 0x004452E8 File Offset: 0x004434E8
	// (remove) Token: 0x06006F22 RID: 28450 RVA: 0x00445320 File Offset: 0x00443520
	public event GClass1472.GDelegate60 NatIntroductionRequest
	{
		[CompilerGenerated]
		add
		{
			GClass1472.GDelegate60 gdelegate = this.gdelegate60_0;
			GClass1472.GDelegate60 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1472.GDelegate60 value2 = (GClass1472.GDelegate60)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1472.GDelegate60>(ref this.gdelegate60_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GClass1472.GDelegate60 gdelegate = this.gdelegate60_0;
			GClass1472.GDelegate60 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1472.GDelegate60 value2 = (GClass1472.GDelegate60)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1472.GDelegate60>(ref this.gdelegate60_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000145 RID: 325
	// (add) Token: 0x06006F23 RID: 28451 RVA: 0x00445358 File Offset: 0x00443558
	// (remove) Token: 0x06006F24 RID: 28452 RVA: 0x00445390 File Offset: 0x00443590
	public event GClass1472.GDelegate61 NatIntroductionSuccess
	{
		[CompilerGenerated]
		add
		{
			GClass1472.GDelegate61 gdelegate = this.gdelegate61_0;
			GClass1472.GDelegate61 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1472.GDelegate61 value2 = (GClass1472.GDelegate61)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1472.GDelegate61>(ref this.gdelegate61_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GClass1472.GDelegate61 gdelegate = this.gdelegate61_0;
			GClass1472.GDelegate61 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1472.GDelegate61 value2 = (GClass1472.GDelegate61)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1472.GDelegate61>(ref this.gdelegate61_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x06006F25 RID: 28453 RVA: 0x001C21DA File Offset: 0x001C03DA
	public void OnNatIntroductionRequest(IPEndPoint localEndPoint, IPEndPoint remoteEndPoint, string token)
	{
		if (this.gdelegate60_0 != null)
		{
			this.gdelegate60_0(localEndPoint, remoteEndPoint, token);
		}
	}

	// Token: 0x06006F26 RID: 28454 RVA: 0x001C21F2 File Offset: 0x001C03F2
	public void OnNatIntroductionSuccess(IPEndPoint targetEndPoint, NatAddressType type, string token)
	{
		if (this.gdelegate61_0 != null)
		{
			this.gdelegate61_0(targetEndPoint, type, token);
		}
	}

	// Token: 0x04006100 RID: 24832
	[CompilerGenerated]
	private GClass1472.GDelegate60 gdelegate60_0;

	// Token: 0x04006101 RID: 24833
	[CompilerGenerated]
	private GClass1472.GDelegate61 gdelegate61_0;

	// Token: 0x020027DC RID: 10204
	// (Invoke) Token: 0x06011E09 RID: 73225
	public delegate void GDelegate60(IPEndPoint localEndPoint, IPEndPoint remoteEndPoint, string token);

	// Token: 0x020027DD RID: 10205
	// (Invoke) Token: 0x06011E0D RID: 73229
	public delegate void GDelegate61(IPEndPoint targetEndPoint, NatAddressType type, string token);
}
