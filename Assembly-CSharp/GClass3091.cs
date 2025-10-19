using System;
using System.Collections.Generic;
using System.Linq;
using EFT.Network;

// Token: 0x0200189A RID: 6298
public class GClass3091
{
	// Token: 0x17001F69 RID: 8041
	// (get) Token: 0x0600C530 RID: 50480 RVA: 0x001FA343 File Offset: 0x001F8543
	public static GClass3091 instance
	{
		get
		{
			if (GClass3091.Gclass3091_0 == null)
			{
				GClass3091.Gclass3091_0 = new GClass3091();
			}
			return GClass3091.Gclass3091_0;
		}
	}

	// Token: 0x0600C531 RID: 50481 RVA: 0x0054BBC8 File Offset: 0x00549DC8
	public int AddHost(GClass3070 configuration, int port)
	{
		int int_ = this.Int_0;
		this.Int_0 = int_ + 1;
		GClass3087 gclass = new GClass3087(configuration, int_, port);
		this.Dictionary_0.Add(gclass.Index, gclass);
		return gclass.Index;
	}

	// Token: 0x0600C532 RID: 50482 RVA: 0x0054BC08 File Offset: 0x00549E08
	public void RemoveHost(int hostIndex)
	{
		GClass3087 gclass;
		if (this.Dictionary_0.TryGetValue(hostIndex, out gclass))
		{
			gclass.Shutdown();
			this.Dictionary_0.Remove(hostIndex);
		}
	}

	// Token: 0x0600C533 RID: 50483 RVA: 0x0054BC38 File Offset: 0x00549E38
	public int Connect(int hostIndex, string address, int port)
	{
		GClass3087 gclass;
		if (!this.Dictionary_0.TryGetValue(hostIndex, out gclass))
		{
			throw new Exception();
		}
		return gclass.Connect(address, port);
	}

	// Token: 0x0600C534 RID: 50484 RVA: 0x0054BC64 File Offset: 0x00549E64
	public void Disconnect(int hostIndex, int connectionIndex)
	{
		GClass3087 gclass;
		if (this.Dictionary_0.TryGetValue(hostIndex, out gclass))
		{
			gclass.Disconnect(connectionIndex);
		}
	}

	// Token: 0x0600C535 RID: 50485 RVA: 0x0054BC8C File Offset: 0x00549E8C
	public void Send(int hostIndex, int connectionIndex, NetworkChannel channel, byte[] buffer, int bufferCount)
	{
		GClass3087 gclass;
		if (this.Dictionary_0.TryGetValue(hostIndex, out gclass))
		{
			gclass.Send(connectionIndex, channel, buffer, bufferCount);
		}
	}

	// Token: 0x0600C536 RID: 50486 RVA: 0x0054BCB8 File Offset: 0x00549EB8
	public bool Receive(int hostIndex, out int connectionIndex, out NetworkChannel channel, out NetworkSystemMessageType messageType, ref byte[] buffer, out int bufferCount)
	{
		GClass3087 gclass;
		if (this.Dictionary_0.TryGetValue(hostIndex, out gclass) && gclass.Receive(out connectionIndex, out channel, out messageType, ref GClass3091.Byte_0, out bufferCount))
		{
			GClass3069.EnsureCapacity(ref buffer, bufferCount);
			Array.Copy(GClass3091.Byte_0, 0, buffer, 0, bufferCount);
			return true;
		}
		connectionIndex = 0;
		channel = NetworkChannel.None;
		messageType = NetworkSystemMessageType.None;
		bufferCount = 0;
		return false;
	}

	// Token: 0x0600C537 RID: 50487 RVA: 0x0054BD18 File Offset: 0x00549F18
	public void GetConnectionInfo(int hostIndex, int connectionIndex, out string address, out int port)
	{
		GClass3087 gclass;
		if (this.Dictionary_0.TryGetValue(hostIndex, out gclass))
		{
			byte b;
			gclass.GetConnectionInfo(connectionIndex, out address, out port, out b);
			return;
		}
		address = null;
		port = 0;
	}

	// Token: 0x0600C538 RID: 50488 RVA: 0x0054BD4C File Offset: 0x00549F4C
	public GStruct420 GetStatistics(int hostIndex, int connectionIndex)
	{
		GClass3087 gclass;
		if (this.Dictionary_0.TryGetValue(hostIndex, out gclass))
		{
			return gclass.GetStatistics(connectionIndex);
		}
		return default(GStruct420);
	}

	// Token: 0x0600C539 RID: 50489 RVA: 0x0054BD7C File Offset: 0x00549F7C
	public GStruct418 GetDisconnectionReason(int hostIndex, int connectionIndex)
	{
		GClass3087 gclass;
		if (this.Dictionary_0.TryGetValue(hostIndex, out gclass))
		{
			return gclass.GetDisconnectionInformation(connectionIndex);
		}
		return default(GStruct418);
	}

	// Token: 0x0600C53A RID: 50490 RVA: 0x0054BDAC File Offset: 0x00549FAC
	public int GetRtt(int hostIndex, int connectionIndex)
	{
		GClass3087 gclass;
		if (this.Dictionary_0.TryGetValue(hostIndex, out gclass))
		{
			byte b;
			return gclass.GetRtt(connectionIndex, out b);
		}
		return 0;
	}

	// Token: 0x0600C53B RID: 50491 RVA: 0x0054BDD4 File Offset: 0x00549FD4
	public int GetLossPercent(int hostIndex, int connectionIndex)
	{
		GClass3087 gclass;
		if (this.Dictionary_0.TryGetValue(hostIndex, out gclass))
		{
			byte b;
			return gclass.GetLossPercent(connectionIndex, out b);
		}
		return 0;
	}

	// Token: 0x0600C53C RID: 50492 RVA: 0x0054BDFC File Offset: 0x00549FFC
	public int GetLossCount(int hostIndex, int connectionIndex)
	{
		GClass3087 gclass;
		if (this.Dictionary_0.TryGetValue(hostIndex, out gclass))
		{
			byte b;
			return gclass.GetLossCount(connectionIndex, out b);
		}
		return 0;
	}

	// Token: 0x0600C53D RID: 50493 RVA: 0x0054BE24 File Offset: 0x0054A024
	public void Shutdown()
	{
		foreach (KeyValuePair<int, GClass3087> keyValuePair in this.Dictionary_0.ToArray<KeyValuePair<int, GClass3087>>())
		{
			int num;
			GClass3087 gclass;
			keyValuePair.Deconstruct(out num, out gclass);
			int key = num;
			gclass.Shutdown();
			this.Dictionary_0.Remove(key);
		}
	}

	// Token: 0x04009B6F RID: 39791
	[NonSerialized]
	public static GClass3091 Gclass3091_0;

	// Token: 0x04009B70 RID: 39792
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009B71 RID: 39793
	[NonSerialized]
	public Dictionary<int, GClass3087> Dictionary_0 = new Dictionary<int, GClass3087>();

	// Token: 0x04009B72 RID: 39794
	[NonSerialized]
	public static byte[] Byte_0 = new byte[32767];
}
