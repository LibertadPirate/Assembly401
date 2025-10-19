using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E03 RID: 3587
public class GClass1471 : IOnNetworkEvent, GInterface139, GInterface140
{
	// Token: 0x1400013B RID: 315
	// (add) Token: 0x06006EFA RID: 28410 RVA: 0x00444EF8 File Offset: 0x004430F8
	// (remove) Token: 0x06006EFB RID: 28411 RVA: 0x00444F30 File Offset: 0x00443130
	public event GClass1471.GDelegate51 PeerConnectedEvent
	{
		[CompilerGenerated]
		add
		{
			GClass1471.GDelegate51 gdelegate = this.gdelegate51_0;
			GClass1471.GDelegate51 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate51 value2 = (GClass1471.GDelegate51)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate51>(ref this.gdelegate51_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GClass1471.GDelegate51 gdelegate = this.gdelegate51_0;
			GClass1471.GDelegate51 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate51 value2 = (GClass1471.GDelegate51)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate51>(ref this.gdelegate51_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x1400013C RID: 316
	// (add) Token: 0x06006EFC RID: 28412 RVA: 0x00444F68 File Offset: 0x00443168
	// (remove) Token: 0x06006EFD RID: 28413 RVA: 0x00444FA0 File Offset: 0x004431A0
	public event GClass1471.GDelegate52 PeerDisconnectedEvent
	{
		[CompilerGenerated]
		add
		{
			GClass1471.GDelegate52 gdelegate = this.gdelegate52_0;
			GClass1471.GDelegate52 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate52 value2 = (GClass1471.GDelegate52)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate52>(ref this.gdelegate52_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GClass1471.GDelegate52 gdelegate = this.gdelegate52_0;
			GClass1471.GDelegate52 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate52 value2 = (GClass1471.GDelegate52)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate52>(ref this.gdelegate52_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x1400013D RID: 317
	// (add) Token: 0x06006EFE RID: 28414 RVA: 0x00444FD8 File Offset: 0x004431D8
	// (remove) Token: 0x06006EFF RID: 28415 RVA: 0x00445010 File Offset: 0x00443210
	public event GClass1471.GDelegate53 NetworkErrorEvent
	{
		[CompilerGenerated]
		add
		{
			GClass1471.GDelegate53 gdelegate = this.gdelegate53_0;
			GClass1471.GDelegate53 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate53 value2 = (GClass1471.GDelegate53)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate53>(ref this.gdelegate53_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GClass1471.GDelegate53 gdelegate = this.gdelegate53_0;
			GClass1471.GDelegate53 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate53 value2 = (GClass1471.GDelegate53)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate53>(ref this.gdelegate53_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x1400013E RID: 318
	// (add) Token: 0x06006F00 RID: 28416 RVA: 0x00445048 File Offset: 0x00443248
	// (remove) Token: 0x06006F01 RID: 28417 RVA: 0x00445080 File Offset: 0x00443280
	public event GClass1471.GDelegate54 NetworkReceiveEvent
	{
		[CompilerGenerated]
		add
		{
			GClass1471.GDelegate54 gdelegate = this.gdelegate54_0;
			GClass1471.GDelegate54 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate54 value2 = (GClass1471.GDelegate54)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate54>(ref this.gdelegate54_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GClass1471.GDelegate54 gdelegate = this.gdelegate54_0;
			GClass1471.GDelegate54 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate54 value2 = (GClass1471.GDelegate54)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate54>(ref this.gdelegate54_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x1400013F RID: 319
	// (add) Token: 0x06006F02 RID: 28418 RVA: 0x004450B8 File Offset: 0x004432B8
	// (remove) Token: 0x06006F03 RID: 28419 RVA: 0x004450F0 File Offset: 0x004432F0
	public event GClass1471.GDelegate55 NetworkReceiveUnconnectedEvent
	{
		[CompilerGenerated]
		add
		{
			GClass1471.GDelegate55 gdelegate = this.gdelegate55_0;
			GClass1471.GDelegate55 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate55 value2 = (GClass1471.GDelegate55)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate55>(ref this.gdelegate55_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GClass1471.GDelegate55 gdelegate = this.gdelegate55_0;
			GClass1471.GDelegate55 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate55 value2 = (GClass1471.GDelegate55)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate55>(ref this.gdelegate55_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000140 RID: 320
	// (add) Token: 0x06006F04 RID: 28420 RVA: 0x00445128 File Offset: 0x00443328
	// (remove) Token: 0x06006F05 RID: 28421 RVA: 0x00445160 File Offset: 0x00443360
	public event GClass1471.GDelegate56 NetworkLatencyUpdateEvent
	{
		[CompilerGenerated]
		add
		{
			GClass1471.GDelegate56 gdelegate = this.gdelegate56_0;
			GClass1471.GDelegate56 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate56 value2 = (GClass1471.GDelegate56)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate56>(ref this.gdelegate56_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GClass1471.GDelegate56 gdelegate = this.gdelegate56_0;
			GClass1471.GDelegate56 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate56 value2 = (GClass1471.GDelegate56)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate56>(ref this.gdelegate56_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000141 RID: 321
	// (add) Token: 0x06006F06 RID: 28422 RVA: 0x00445198 File Offset: 0x00443398
	// (remove) Token: 0x06006F07 RID: 28423 RVA: 0x004451D0 File Offset: 0x004433D0
	public event GClass1471.GDelegate57 ConnectionRequestEvent
	{
		[CompilerGenerated]
		add
		{
			GClass1471.GDelegate57 gdelegate = this.gdelegate57_0;
			GClass1471.GDelegate57 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate57 value2 = (GClass1471.GDelegate57)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate57>(ref this.gdelegate57_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GClass1471.GDelegate57 gdelegate = this.gdelegate57_0;
			GClass1471.GDelegate57 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate57 value2 = (GClass1471.GDelegate57)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate57>(ref this.gdelegate57_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000142 RID: 322
	// (add) Token: 0x06006F08 RID: 28424 RVA: 0x00445208 File Offset: 0x00443408
	// (remove) Token: 0x06006F09 RID: 28425 RVA: 0x00445240 File Offset: 0x00443440
	public event GClass1471.GDelegate58 DeliveryEvent
	{
		[CompilerGenerated]
		add
		{
			GClass1471.GDelegate58 gdelegate = this.gdelegate58_0;
			GClass1471.GDelegate58 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate58 value2 = (GClass1471.GDelegate58)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate58>(ref this.gdelegate58_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GClass1471.GDelegate58 gdelegate = this.gdelegate58_0;
			GClass1471.GDelegate58 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate58 value2 = (GClass1471.GDelegate58)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate58>(ref this.gdelegate58_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000143 RID: 323
	// (add) Token: 0x06006F0A RID: 28426 RVA: 0x00445278 File Offset: 0x00443478
	// (remove) Token: 0x06006F0B RID: 28427 RVA: 0x004452B0 File Offset: 0x004434B0
	public event GClass1471.GDelegate59 NtpResponseEvent
	{
		[CompilerGenerated]
		add
		{
			GClass1471.GDelegate59 gdelegate = this.gdelegate59_0;
			GClass1471.GDelegate59 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate59 value2 = (GClass1471.GDelegate59)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate59>(ref this.gdelegate59_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GClass1471.GDelegate59 gdelegate = this.gdelegate59_0;
			GClass1471.GDelegate59 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GClass1471.GDelegate59 value2 = (GClass1471.GDelegate59)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GClass1471.GDelegate59>(ref this.gdelegate59_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x06006F0C RID: 28428 RVA: 0x001C20B3 File Offset: 0x001C02B3
	public void ClearPeerConnectedEvent()
	{
		this.gdelegate51_0 = null;
	}

	// Token: 0x06006F0D RID: 28429 RVA: 0x001C20BC File Offset: 0x001C02BC
	public void ClearPeerDisconnectedEvent()
	{
		this.gdelegate52_0 = null;
	}

	// Token: 0x06006F0E RID: 28430 RVA: 0x001C20C5 File Offset: 0x001C02C5
	public void ClearNetworkErrorEvent()
	{
		this.gdelegate53_0 = null;
	}

	// Token: 0x06006F0F RID: 28431 RVA: 0x001C20CE File Offset: 0x001C02CE
	public void ClearNetworkReceiveEvent()
	{
		this.gdelegate54_0 = null;
	}

	// Token: 0x06006F10 RID: 28432 RVA: 0x001C20D7 File Offset: 0x001C02D7
	public void ClearNetworkReceiveUnconnectedEvent()
	{
		this.gdelegate55_0 = null;
	}

	// Token: 0x06006F11 RID: 28433 RVA: 0x001C20E0 File Offset: 0x001C02E0
	public void ClearNetworkLatencyUpdateEvent()
	{
		this.gdelegate56_0 = null;
	}

	// Token: 0x06006F12 RID: 28434 RVA: 0x001C20E9 File Offset: 0x001C02E9
	public void ClearConnectionRequestEvent()
	{
		this.gdelegate57_0 = null;
	}

	// Token: 0x06006F13 RID: 28435 RVA: 0x001C20F2 File Offset: 0x001C02F2
	public void ClearDeliveryEvent()
	{
		this.gdelegate58_0 = null;
	}

	// Token: 0x06006F14 RID: 28436 RVA: 0x001C20FB File Offset: 0x001C02FB
	public void ClearNtpResponseEvent()
	{
		this.gdelegate59_0 = null;
	}

	// Token: 0x06006F15 RID: 28437 RVA: 0x001C2104 File Offset: 0x001C0304
	public void OnPeerConnected(GClass1477 peer)
	{
		if (this.gdelegate51_0 != null)
		{
			this.gdelegate51_0(peer);
		}
	}

	// Token: 0x06006F16 RID: 28438 RVA: 0x001C211A File Offset: 0x001C031A
	public void OnPeerDisconnected(GClass1477 peer, DisconnectionInfoStruct disconnectInfo)
	{
		if (this.gdelegate52_0 != null)
		{
			this.gdelegate52_0(peer, disconnectInfo);
		}
	}

	// Token: 0x06006F17 RID: 28439 RVA: 0x001C2131 File Offset: 0x001C0331
	public void OnNetworkError(IPEndPoint endPoint, SocketError socketErrorCode)
	{
		if (this.gdelegate53_0 != null)
		{
			this.gdelegate53_0(endPoint, socketErrorCode);
		}
	}

	// Token: 0x06006F18 RID: 28440 RVA: 0x001C2148 File Offset: 0x001C0348
	public void OnNetworkReceive(GClass1477 peer, GClass1483 reader, DeliveryMethod deliveryMethod)
	{
		if (this.gdelegate54_0 != null)
		{
			this.gdelegate54_0(peer, reader, deliveryMethod);
		}
	}

	// Token: 0x06006F19 RID: 28441 RVA: 0x001C2160 File Offset: 0x001C0360
	public void OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, GClass1483 reader, UnconnectedMessageType messageType)
	{
		if (this.gdelegate55_0 != null)
		{
			this.gdelegate55_0(remoteEndPoint, reader, messageType);
		}
	}

	// Token: 0x06006F1A RID: 28442 RVA: 0x001C2178 File Offset: 0x001C0378
	public void OnNetworkLatencyUpdate(GClass1477 peer, int latency)
	{
		if (this.gdelegate56_0 != null)
		{
			this.gdelegate56_0(peer, latency);
		}
	}

	// Token: 0x06006F1B RID: 28443 RVA: 0x001C218F File Offset: 0x001C038F
	public void OnConnectionRequest(GClass1470 request)
	{
		if (this.gdelegate57_0 != null)
		{
			this.gdelegate57_0(request);
		}
	}

	// Token: 0x06006F1C RID: 28444 RVA: 0x001C21A5 File Offset: 0x001C03A5
	public void OnMessageDelivered(GClass1477 peer, object userData)
	{
		if (this.gdelegate58_0 != null)
		{
			this.gdelegate58_0(peer, userData);
		}
	}

	// Token: 0x06006F1D RID: 28445 RVA: 0x001C21BC File Offset: 0x001C03BC
	public void OnNtpResponse(GClass1487 packet)
	{
		if (this.gdelegate59_0 != null)
		{
			this.gdelegate59_0(packet);
		}
	}

	// Token: 0x040060F4 RID: 24820
	[CompilerGenerated]
	private GClass1471.GDelegate51 gdelegate51_0;

	// Token: 0x040060F5 RID: 24821
	[CompilerGenerated]
	private GClass1471.GDelegate52 gdelegate52_0;

	// Token: 0x040060F6 RID: 24822
	[CompilerGenerated]
	private GClass1471.GDelegate53 gdelegate53_0;

	// Token: 0x040060F7 RID: 24823
	[CompilerGenerated]
	private GClass1471.GDelegate54 gdelegate54_0;

	// Token: 0x040060F8 RID: 24824
	[CompilerGenerated]
	private GClass1471.GDelegate55 gdelegate55_0;

	// Token: 0x040060F9 RID: 24825
	[CompilerGenerated]
	private GClass1471.GDelegate56 gdelegate56_0;

	// Token: 0x040060FA RID: 24826
	[CompilerGenerated]
	private GClass1471.GDelegate57 gdelegate57_0;

	// Token: 0x040060FB RID: 24827
	[CompilerGenerated]
	private GClass1471.GDelegate58 gdelegate58_0;

	// Token: 0x040060FC RID: 24828
	[CompilerGenerated]
	private GClass1471.GDelegate59 gdelegate59_0;

	// Token: 0x020027D3 RID: 10195
	// (Invoke) Token: 0x06011DE5 RID: 73189
	public delegate void GDelegate51(GClass1477 peer);

	// Token: 0x020027D4 RID: 10196
	// (Invoke) Token: 0x06011DE9 RID: 73193
	public delegate void GDelegate52(GClass1477 peer, DisconnectionInfoStruct disconnectInfo);

	// Token: 0x020027D5 RID: 10197
	// (Invoke) Token: 0x06011DED RID: 73197
	public delegate void GDelegate53(IPEndPoint endPoint, SocketError socketError);

	// Token: 0x020027D6 RID: 10198
	// (Invoke) Token: 0x06011DF1 RID: 73201
	public delegate void GDelegate54(GClass1477 peer, GClass1483 reader, DeliveryMethod deliveryMethod);

	// Token: 0x020027D7 RID: 10199
	// (Invoke) Token: 0x06011DF5 RID: 73205
	public delegate void GDelegate55(IPEndPoint remoteEndPoint, GClass1483 reader, UnconnectedMessageType messageType);

	// Token: 0x020027D8 RID: 10200
	// (Invoke) Token: 0x06011DF9 RID: 73209
	public delegate void GDelegate56(GClass1477 peer, int latency);

	// Token: 0x020027D9 RID: 10201
	// (Invoke) Token: 0x06011DFD RID: 73213
	public delegate void GDelegate57(GClass1470 request);

	// Token: 0x020027DA RID: 10202
	// (Invoke) Token: 0x06011E01 RID: 73217
	public delegate void GDelegate58(GClass1477 peer, object userData);

	// Token: 0x020027DB RID: 10203
	// (Invoke) Token: 0x06011E05 RID: 73221
	public delegate void GDelegate59(GClass1487 packet);
}
