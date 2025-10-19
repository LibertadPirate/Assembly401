using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using EFT.Network;

// Token: 0x02001881 RID: 6273
public class GClass3071
{
	// Token: 0x17001F51 RID: 8017
	// (get) Token: 0x0600C460 RID: 50272 RVA: 0x001F9939 File Offset: 0x001F7B39
	// (set) Token: 0x0600C461 RID: 50273 RVA: 0x001F9941 File Offset: 0x001F7B41
	public int HostIndex { get; set; }

	// Token: 0x17001F52 RID: 8018
	// (get) Token: 0x0600C462 RID: 50274 RVA: 0x001F994A File Offset: 0x001F7B4A
	// (set) Token: 0x0600C463 RID: 50275 RVA: 0x001F9952 File Offset: 0x001F7B52
	public int ConnectionIndex { get; set; }

	// Token: 0x17001F53 RID: 8019
	// (get) Token: 0x0600C464 RID: 50276 RVA: 0x001F995B File Offset: 0x001F7B5B
	// (set) Token: 0x0600C465 RID: 50277 RVA: 0x001F9963 File Offset: 0x001F7B63
	public string Address { get; set; }

	// Token: 0x17001F54 RID: 8020
	// (get) Token: 0x0600C466 RID: 50278 RVA: 0x001F996C File Offset: 0x001F7B6C
	// (set) Token: 0x0600C467 RID: 50279 RVA: 0x001F9974 File Offset: 0x001F7B74
	public int Port { get; set; }

	// Token: 0x17001F55 RID: 8021
	// (get) Token: 0x0600C468 RID: 50280 RVA: 0x001F997D File Offset: 0x001F7B7D
	// (set) Token: 0x0600C469 RID: 50281 RVA: 0x001F9985 File Offset: 0x001F7B85
	public bool IsConnected { get; set; }

	// Token: 0x0600C46A RID: 50282 RVA: 0x001F998E File Offset: 0x001F7B8E
	public GClass3071(int hostIndex, int connectionIndex, string address, int port)
	{
		this.HostIndex = hostIndex;
		this.ConnectionIndex = connectionIndex;
		this.Address = address;
		this.Port = port;
	}

	// Token: 0x0600C46B RID: 50283 RVA: 0x00549528 File Offset: 0x00547728
	public void InvokeMessageListener(NetworkChannel channel, short messageType, byte[] buffer, int bufferCount)
	{
		if (messageType != 1)
		{
			if (messageType == 5)
			{
				this.IsConnected = false;
			}
		}
		else
		{
			this.IsConnected = true;
		}
		Action<NetworkChannel, short, byte[], int> action_ = this.Action_0;
		if (action_ == null)
		{
			return;
		}
		action_(channel, messageType, buffer, bufferCount);
	}

	// Token: 0x0600C46C RID: 50284 RVA: 0x001F99B3 File Offset: 0x001F7BB3
	public void AddMessageListener(Action<NetworkChannel, short, byte[], int> listener)
	{
		this.Action_0 = (Action<NetworkChannel, short, byte[], int>)Delegate.Combine(this.Action_0, listener);
	}

	// Token: 0x0600C46D RID: 50285 RVA: 0x001F99CC File Offset: 0x001F7BCC
	public void RemoveMessageListener(Action<NetworkChannel, short, byte[], int> listener)
	{
		this.Action_0 = (Action<NetworkChannel, short, byte[], int>)Delegate.Remove(this.Action_0, listener);
	}

	// Token: 0x0600C46E RID: 50286 RVA: 0x00549568 File Offset: 0x00547768
	public void Send(NetworkChannel channel, short messageType, GInterface382 message)
	{
		using (GClass1288 gclass = GClass1291.Get())
		{
			message.Serialize(gclass);
			this.Send(channel, messageType, gclass);
		}
	}

	// Token: 0x0600C46F RID: 50287 RVA: 0x001F99E5 File Offset: 0x001F7BE5
	public void Send(NetworkChannel channel, short messageType, ArraySegment<byte> buffer)
	{
		this.Send(channel, messageType, buffer.Array, buffer.Offset, buffer.Count);
	}

	// Token: 0x0600C470 RID: 50288 RVA: 0x005495AC File Offset: 0x005477AC
	public void Send(NetworkChannel channel, short messageType, byte[] buffer, int bufferOffset, int bufferCount)
	{
		int destinationIndex = 2;
		int bufferCount2 = 2 + bufferCount;
		byte[] array;
		using (ArrayPool<byte>.Shared.Rent(65535, out array))
		{
			array[0] = (byte)messageType;
			array[1] = (byte)(messageType << 8);
			Array.Copy(buffer, bufferOffset, array, destinationIndex, bufferCount);
			this.Send(channel, array, bufferCount2);
		}
	}

	// Token: 0x0600C471 RID: 50289 RVA: 0x001F9A04 File Offset: 0x001F7C04
	public void Send(NetworkChannel channel, short messageType, byte[] buffer, int bufferCount)
	{
		this.Send(channel, messageType, buffer, 0, bufferCount);
	}

	// Token: 0x0600C472 RID: 50290 RVA: 0x001F9A12 File Offset: 0x001F7C12
	public void Send(NetworkChannel channel, short messageType)
	{
		this.Send(channel, messageType, Array.Empty<byte>(), 0);
	}

	// Token: 0x0600C473 RID: 50291 RVA: 0x001F9A22 File Offset: 0x001F7C22
	public void Send(NetworkChannel channel, byte[] buffer, int bufferCount)
	{
		GClass3091.instance.Send(this.HostIndex, this.ConnectionIndex, channel, buffer, bufferCount);
	}

	// Token: 0x0600C474 RID: 50292 RVA: 0x001F9A3D File Offset: 0x001F7C3D
	public void Disconnect()
	{
		GClass3091.instance.Disconnect(this.HostIndex, this.ConnectionIndex);
	}

	// Token: 0x0600C475 RID: 50293 RVA: 0x001F9A55 File Offset: 0x001F7C55
	public GStruct420 GetStatistics()
	{
		return GClass3091.instance.GetStatistics(this.HostIndex, this.ConnectionIndex);
	}

	// Token: 0x0600C476 RID: 50294 RVA: 0x001F9A6D File Offset: 0x001F7C6D
	public GStruct418 GetDisconnectionReason()
	{
		return GClass3091.instance.GetDisconnectionReason(this.HostIndex, this.ConnectionIndex);
	}

	// Token: 0x0600C477 RID: 50295 RVA: 0x001F9A85 File Offset: 0x001F7C85
	public int GetRtt()
	{
		return GClass3091.instance.GetRtt(this.HostIndex, this.ConnectionIndex);
	}

	// Token: 0x0600C478 RID: 50296 RVA: 0x001F9A9D File Offset: 0x001F7C9D
	public int GetLossPercent()
	{
		return GClass3091.instance.GetLossPercent(this.HostIndex, this.ConnectionIndex);
	}

	// Token: 0x0600C479 RID: 50297 RVA: 0x001F9AB5 File Offset: 0x001F7CB5
	public int GetLossCount()
	{
		return GClass3091.instance.GetLossCount(this.HostIndex, this.ConnectionIndex);
	}

	// Token: 0x04009AFD RID: 39677
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009AFE RID: 39678
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x04009AFF RID: 39679
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x04009B00 RID: 39680
	[CompilerGenerated]
	[NonSerialized]
	public int Int_2;

	// Token: 0x04009B01 RID: 39681
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009B02 RID: 39682
	public const int MESSAGE_TYPE_OVERHEAD = 2;

	// Token: 0x04009B03 RID: 39683
	[NonSerialized]
	public Action<NetworkChannel, short, byte[], int> Action_0;
}
