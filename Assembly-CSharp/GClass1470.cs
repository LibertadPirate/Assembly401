using System;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000DFC RID: 3580
public class GClass1470
{
	// Token: 0x17000F83 RID: 3971
	// (get) Token: 0x06006EE1 RID: 28385 RVA: 0x001C1F78 File Offset: 0x001C0178
	// (set) Token: 0x06006EE2 RID: 28386 RVA: 0x001C1F80 File Offset: 0x001C0180
	public ConnectionRequestResult ConnectionRequestResult_0 { get; set; }

	// Token: 0x06006EE3 RID: 28387 RVA: 0x001C1F89 File Offset: 0x001C0189
	public bool method_0()
	{
		return Interlocked.CompareExchange(ref this.Int_0, 1, 0) == 0;
	}

	// Token: 0x06006EE4 RID: 28388 RVA: 0x001C1F9B File Offset: 0x001C019B
	public void method_1(Class942 connRequest)
	{
		if (connRequest.ConnectionTime >= this.Long_0)
		{
			this.Long_0 = connRequest.ConnectionTime;
			this.Byte_0 = connRequest.ConnectionNumber;
		}
	}

	// Token: 0x06006EE5 RID: 28389 RVA: 0x001C1FC3 File Offset: 0x001C01C3
	public GClass1470(long connectionId, byte connectionNumber, GClass1482 netDataReader, IPEndPoint endPoint, GClass1476 listener)
	{
		this.Long_0 = connectionId;
		this.Byte_0 = connectionNumber;
		this.RemoteEndPoint = endPoint;
		this.Data = netDataReader;
		this.Gclass1476_0 = listener;
	}

	// Token: 0x06006EE6 RID: 28390 RVA: 0x00444E70 File Offset: 0x00443070
	public GClass1477 AcceptIfKey(string key)
	{
		if (!this.method_0())
		{
			return null;
		}
		try
		{
			if (this.Data.GetString() == key)
			{
				this.ConnectionRequestResult_0 = ConnectionRequestResult.Accept;
			}
		}
		catch
		{
			GClass1475.smethod_5("[AC] Invalid incoming data", Array.Empty<object>());
		}
		if (this.ConnectionRequestResult_0 == ConnectionRequestResult.Accept)
		{
			return this.Gclass1476_0.method_18(this, null, 0, 0);
		}
		this.ConnectionRequestResult_0 = ConnectionRequestResult.Reject;
		this.Gclass1476_0.method_18(this, null, 0, 0);
		return null;
	}

	// Token: 0x06006EE7 RID: 28391 RVA: 0x001C1FF0 File Offset: 0x001C01F0
	public GClass1477 Accept()
	{
		if (!this.method_0())
		{
			return null;
		}
		this.ConnectionRequestResult_0 = ConnectionRequestResult.Accept;
		return this.Gclass1476_0.method_18(this, null, 0, 0);
	}

	// Token: 0x06006EE8 RID: 28392 RVA: 0x001C2012 File Offset: 0x001C0212
	public void Reject(byte[] rejectData, int start, int length, bool force)
	{
		if (!this.method_0())
		{
			return;
		}
		this.ConnectionRequestResult_0 = (force ? ConnectionRequestResult.RejectForce : ConnectionRequestResult.Reject);
		this.Gclass1476_0.method_18(this, rejectData, start, length);
	}

	// Token: 0x06006EE9 RID: 28393 RVA: 0x001C203B File Offset: 0x001C023B
	public void Reject(byte[] rejectData, int start, int length)
	{
		this.Reject(rejectData, start, length, false);
	}

	// Token: 0x06006EEA RID: 28394 RVA: 0x001C2047 File Offset: 0x001C0247
	public void RejectForce(byte[] rejectData, int start, int length)
	{
		this.Reject(rejectData, start, length, true);
	}

	// Token: 0x06006EEB RID: 28395 RVA: 0x001C2053 File Offset: 0x001C0253
	public void RejectForce()
	{
		this.Reject(null, 0, 0, true);
	}

	// Token: 0x06006EEC RID: 28396 RVA: 0x001C205F File Offset: 0x001C025F
	public void RejectForce(byte[] rejectData)
	{
		this.Reject(rejectData, 0, rejectData.Length, true);
	}

	// Token: 0x06006EED RID: 28397 RVA: 0x001C206D File Offset: 0x001C026D
	public void RejectForce(GClass1484 rejectData)
	{
		this.Reject(rejectData.Data, 0, rejectData.Length, true);
	}

	// Token: 0x06006EEE RID: 28398 RVA: 0x001C2083 File Offset: 0x001C0283
	public void Reject()
	{
		this.Reject(null, 0, 0, false);
	}

	// Token: 0x06006EEF RID: 28399 RVA: 0x001C208F File Offset: 0x001C028F
	public void Reject(byte[] rejectData)
	{
		this.Reject(rejectData, 0, rejectData.Length, false);
	}

	// Token: 0x06006EF0 RID: 28400 RVA: 0x001C209D File Offset: 0x001C029D
	public void Reject(GClass1484 rejectData)
	{
		this.Reject(rejectData.Data, 0, rejectData.Length, false);
	}

	// Token: 0x040060DB RID: 24795
	[NonSerialized]
	public GClass1476 Gclass1476_0;

	// Token: 0x040060DC RID: 24796
	[NonSerialized]
	public int Int_0;

	// Token: 0x040060DD RID: 24797
	public readonly GClass1482 Data;

	// Token: 0x040060DE RID: 24798
	[CompilerGenerated]
	[NonSerialized]
	public ConnectionRequestResult ConnectionRequestResult_0_1;

	// Token: 0x040060DF RID: 24799
	[NonSerialized]
	public long Long_0;

	// Token: 0x040060E0 RID: 24800
	[NonSerialized]
	public byte Byte_0;

	// Token: 0x040060E1 RID: 24801
	public readonly IPEndPoint RemoteEndPoint;
}
