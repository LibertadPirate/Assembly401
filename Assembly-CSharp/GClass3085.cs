using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using EFT.Network;
using kcp2k;
using UnityEngine;

// Token: 0x02001892 RID: 6290
public class GClass3085
{
	// Token: 0x0600C4D3 RID: 50387 RVA: 0x001F9F6D File Offset: 0x001F816D
	public static int CreateHash(EndPoint address)
	{
		return address.GetHashCode();
	}

	// Token: 0x0600C4D4 RID: 50388 RVA: 0x001F9F75 File Offset: 0x001F8175
	public void ChangeState(GClass3077 state)
	{
		GClass3077 gclass3077_ = this.Gclass3077_0;
		if (gclass3077_ != null)
		{
			gclass3077_.Exit();
		}
		this.Gclass3077_0 = state;
		this.Gclass3077_0.Enter();
	}

	// Token: 0x17001F5F RID: 8031
	// (get) Token: 0x0600C4D5 RID: 50389 RVA: 0x001F9F9A File Offset: 0x001F819A
	public uint CurrentTime
	{
		get
		{
			return (uint)this.Stopwatch_0.ElapsedMilliseconds;
		}
	}

	// Token: 0x17001F60 RID: 8032
	// (get) Token: 0x0600C4D6 RID: 50390 RVA: 0x001F9FA8 File Offset: 0x001F81A8
	public string Address { get; }

	// Token: 0x17001F61 RID: 8033
	// (get) Token: 0x0600C4D7 RID: 50391 RVA: 0x001F9FB0 File Offset: 0x001F81B0
	public int Port { get; }

	// Token: 0x17001F62 RID: 8034
	// (get) Token: 0x0600C4D8 RID: 50392 RVA: 0x001F9FB8 File Offset: 0x001F81B8
	public GClass3070 Configuration { get; }

	// Token: 0x17001F63 RID: 8035
	// (get) Token: 0x0600C4D9 RID: 50393 RVA: 0x001F9FC0 File Offset: 0x001F81C0
	public int Index { get; }

	// Token: 0x17001F64 RID: 8036
	// (get) Token: 0x0600C4DA RID: 50394 RVA: 0x001F9FC8 File Offset: 0x001F81C8
	public int Hash { get; }

	// Token: 0x0600C4DB RID: 50395 RVA: 0x0054A348 File Offset: 0x00548548
	public GClass3085(int index, GClass3092 socket, GClass3083 socketAddress, GClass3070 configuration)
	{
		this.Gclass3077_0 = new GClass3081(this);
		this.Index = index;
		this.Hash = GClass3085.CreateHash(socketAddress);
		this.Gclass3092_0 = socket;
		this.Gclass3083_0 = socketAddress;
		this.Address = this.Gclass3083_0.Address.ToString();
		this.Port = this.Gclass3083_0.Port;
		this.Configuration = configuration;
		this.Stopwatch_0.Start();
		this.method_0();
	}

	// Token: 0x0600C4DC RID: 50396 RVA: 0x0054A42C File Offset: 0x0054862C
	public void method_0()
	{
		this.Kcp_0 = new Kcp(0U, new Action<byte[], int>(this.method_3));
		this.Kcp_0.SetNoDelay(1U, 30U, 3, true);
		this.Kcp_0.SetWindowSize(this.Configuration.SendWindowSize, this.Configuration.ReceiveWindowSize);
		this.Kcp_0.SetMtu(1197U);
	}

	// Token: 0x0600C4DD RID: 50397 RVA: 0x001F9FD0 File Offset: 0x001F81D0
	public void Connect()
	{
		this.Logger.LogInfo(string.Format("Connect (address: {0}:{1})", this.Address, this.Port), Array.Empty<object>());
		this.Gclass3077_0.Connect();
	}

	// Token: 0x0600C4DE RID: 50398 RVA: 0x001FA008 File Offset: 0x001F8208
	public void Disconnect(byte reason)
	{
		this.Logger.LogInfo(string.Format("Disconnect (address: {0}:{1})", this.Address, this.Port), Array.Empty<object>());
		this.Gclass3077_0.Disconnect(reason);
	}

	// Token: 0x0600C4DF RID: 50399 RVA: 0x001FA041 File Offset: 0x001F8241
	public void Update()
	{
		this.HandelReceiveReliableFinite();
		this.method_1();
		this.Gclass3077_0.Update();
	}

	// Token: 0x0600C4E0 RID: 50400 RVA: 0x001FA05A File Offset: 0x001F825A
	public void LateUpdate()
	{
		this.Gclass3077_0.LateUpdate();
	}

	// Token: 0x0600C4E1 RID: 50401 RVA: 0x001FA067 File Offset: 0x001F8267
	public void KcpUpdate()
	{
		this.Kcp_0.Update(this.CurrentTime);
	}

	// Token: 0x0600C4E2 RID: 50402 RVA: 0x001FA07A File Offset: 0x001F827A
	public void HandlePingReceiving(byte[] buffer, int count)
	{
		this.SendFinite(GClass3090.Get(NetworkChannel.Unreliable, NetworkSystemMessageType.Pong, buffer, 0, count));
	}

	// Token: 0x0600C4E3 RID: 50403 RVA: 0x0054A494 File Offset: 0x00548694
	public void HandlePongReceiving(byte[] buffer, int count)
	{
		uint num = GClass3069.Read<uint>(buffer, 0);
		uint num2 = this.CurrentTime - num;
		this.Gclass3097_0.rtt.Set(num2);
	}

	// Token: 0x0600C4E4 RID: 50404 RVA: 0x0054A4C8 File Offset: 0x005486C8
	public void HandleDisconnectReceiving(byte[] buffer, int count)
	{
		this.Logger.LogInfo(string.Format("Receive disconnect (address: {0}:{1})", this.Address, this.Port), Array.Empty<object>());
		byte reason = GClass3069.Read<byte>(buffer, 0);
		this.ChangeState(new GClass3080(this, reason));
	}

	// Token: 0x0600C4E5 RID: 50405 RVA: 0x001FA08C File Offset: 0x001F828C
	public void ReturnConnect()
	{
		this.ReceiveQueue.Enqueue(GClass3090.Get(NetworkChannel.Unreliable, NetworkSystemMessageType.Connect, Array.Empty<byte>()));
	}

	// Token: 0x0600C4E6 RID: 50406 RVA: 0x0054A518 File Offset: 0x00548718
	public void ReturnDisconnect(byte reason)
	{
		int count = 0;
		GClass3069.Write<byte>(this.Byte_1, reason, ref count);
		this.ReceiveQueue.Enqueue(GClass3090.Get(NetworkChannel.Unreliable, NetworkSystemMessageType.Disconnect, this.Byte_1, 0, count));
	}

	// Token: 0x0600C4E7 RID: 50407 RVA: 0x001FA0A5 File Offset: 0x001F82A5
	public void Clear()
	{
		this.SendQueue.Clear();
		this.Kcp_0.Flush();
		this.Kcp_0.SendClear();
	}

	// Token: 0x0600C4E8 RID: 50408 RVA: 0x0054A550 File Offset: 0x00548750
	public void SendConnect(bool syn, bool asc)
	{
		this.Logger.LogInfo(string.Format("Send connect (address: {0}:{1}, syn: {2}, asc: {3})", new object[]
		{
			this.Address,
			this.Port,
			syn,
			asc
		}), Array.Empty<object>());
		int count = 0;
		GClass3069.Write<byte>(this.Byte_1, Convert.ToByte(syn), ref count);
		GClass3069.Write<byte>(this.Byte_1, Convert.ToByte(asc), ref count);
		this.SendFinite(GClass3090.Get(NetworkChannel.Unreliable, NetworkSystemMessageType.Connect, this.Byte_1, 0, count));
	}

	// Token: 0x0600C4E9 RID: 50409 RVA: 0x0054A5E4 File Offset: 0x005487E4
	public void SendDisconnect(byte reason)
	{
		this.Logger.LogInfo(string.Format("Send disconnect (address: {0}:{1}, reason: {2})", this.Address, this.Port, reason), Array.Empty<object>());
		int count = 0;
		GClass3069.Write<byte>(this.Byte_1, reason, ref count);
		this.SendFinite(GClass3090.Get(NetworkChannel.Unreliable, NetworkSystemMessageType.Disconnect, this.Byte_1, 0, count));
	}

	// Token: 0x0600C4EA RID: 50410 RVA: 0x0054A648 File Offset: 0x00548848
	public void SendPing()
	{
		int count = 0;
		GClass3069.Write<uint>(this.Byte_1, this.CurrentTime, ref count);
		this.SendFinite(GClass3090.Get(NetworkChannel.Unreliable, NetworkSystemMessageType.Ping, this.Byte_1, 0, count));
	}

	// Token: 0x0600C4EB RID: 50411 RVA: 0x0054A680 File Offset: 0x00548880
	public void HandleDeadLink()
	{
		if (this.Kcp_0.State == -1)
		{
			this.Logger.LogError(string.Format("Deadlink: a message was retransmitted times without ack. Disconnecting (address: {0}:{1})", this.Address, this.Port), Array.Empty<object>());
			this.Disconnect(1);
		}
	}

	// Token: 0x0600C4EC RID: 50412 RVA: 0x001FA0C8 File Offset: 0x001F82C8
	public void HandlePing()
	{
		if (this.CurrentTime - this.Uint_0 > this.Configuration.PingInterval)
		{
			this.SendPing();
			this.Uint_0 = this.CurrentTime;
		}
	}

	// Token: 0x0600C4ED RID: 50413 RVA: 0x0054A6D0 File Offset: 0x005488D0
	public void HandleOverflow()
	{
		if (this.Configuration.SendPoolLimit < this.Kcp_0.WaitSnd || this.Configuration.ReceivePoolLimit < this.Kcp_0.WaitRcv)
		{
			this.Logger.LogWarn("Congestion: disconnecting connection because it can't process data fast enough.\n" + string.Format("Pool limit (send: [{0}/{1}], receive: [{2}/{3}], address: {4}:{5})", new object[]
			{
				this.Configuration.SendPoolLimit,
				this.Kcp_0.WaitSnd,
				this.Configuration.ReceivePoolLimit,
				this.Kcp_0.WaitRcv,
				this.Address,
				this.Port
			}), Array.Empty<object>());
		}
	}

	// Token: 0x0600C4EE RID: 50414 RVA: 0x0054A7A0 File Offset: 0x005489A0
	public void method_1()
	{
		if (this.CurrentTime - this.Uint_1 > TimeSpan.FromSeconds(1.0).TotalMilliseconds)
		{
			this.Gclass3097_0.receivedQueue.Set((float)this.Kcp_0.WaitRcv);
			this.Gclass3097_0.sentQueue.Set((float)this.Kcp_0.WaitSnd);
			this.Gclass3097_0.Commit();
			this.Uint_1 = this.CurrentTime;
		}
	}

	// Token: 0x0600C4EF RID: 50415 RVA: 0x0054A824 File Offset: 0x00548A24
	public void WriteStatistics()
	{
		this.Logger.LogInfo(string.Format("Statistics (address: {0}:{1}, rtt: {2}, lose: {3}, sent: {4}, received: {5})", new object[]
		{
			this.Address,
			this.Port,
			this.Gclass3097_0.rtt.averageValue,
			this.Gclass3097_0.lose.averageLosePercentValue,
			this.Gclass3097_0.sent.messages.totalValue,
			this.Gclass3097_0.received.messages.totalValue
		}), Array.Empty<object>());
	}

	// Token: 0x0600C4F0 RID: 50416 RVA: 0x001FA0F6 File Offset: 0x001F82F6
	public void GetInformation(out string address, out int port, out byte error)
	{
		address = this.Address;
		port = this.Port;
		error = 0;
	}

	// Token: 0x0600C4F1 RID: 50417 RVA: 0x001FA10B File Offset: 0x001F830B
	public int GetRtt()
	{
		return Mathf.RoundToInt(this.Gclass3097_0.rtt.averageValue);
	}

	// Token: 0x0600C4F2 RID: 50418 RVA: 0x001FA122 File Offset: 0x001F8322
	public int GetLossPercent()
	{
		return Mathf.RoundToInt(this.Gclass3097_0.lose.averageLosePercentValue * 100f);
	}

	// Token: 0x0600C4F3 RID: 50419 RVA: 0x001FA13F File Offset: 0x001F833F
	public int GetLossCount()
	{
		return Mathf.RoundToInt(this.Gclass3097_0.lose.averageLoseCountValue);
	}

	// Token: 0x0600C4F4 RID: 50420 RVA: 0x001FA156 File Offset: 0x001F8356
	public void Send(GClass3089 message)
	{
		this.Gclass3077_0.Send(message);
	}

	// Token: 0x0600C4F5 RID: 50421 RVA: 0x0054A8D4 File Offset: 0x00548AD4
	public void SendFinite(GClass3089 message)
	{
		NetworkChannel channel = message.Channel;
		if (channel == NetworkChannel.Reliable)
		{
			this.method_2(message);
			return;
		}
		if (channel != NetworkChannel.Unreliable)
		{
			return;
		}
		this.SendUnreliable(message);
	}

	// Token: 0x0600C4F6 RID: 50422 RVA: 0x0054A900 File Offset: 0x00548B00
	public void SendUnreliable(GClass3089 message)
	{
		try
		{
			int num = 4;
			int num2 = this.Byte_1.Length - 4;
			int count = message.Buffer.Count;
			if (count > num2)
			{
				this.Logger.LogError(string.Format("Unreliable message size to send exceeded [{0}/{1}] (address: {2}:{3})", new object[]
				{
					count,
					num2,
					this.Address,
					this.Port
				}), Array.Empty<object>());
				message.Dispose();
				return;
			}
			this.Ushort_0 += 1;
			int num3 = 0;
			GClass3069.Write<byte>(this.Byte_1, (byte)message.Channel, ref num3);
			GClass3069.Write<ushort>(this.Byte_1, this.Ushort_0, ref num3);
			GClass3069.Write<byte>(this.Byte_1, (byte)message.Type, ref num3);
			Array.Copy(message.Buffer.Array, message.Buffer.Offset, this.Byte_1, num, message.Buffer.Count);
			int count2 = message.Buffer.Count + num;
			this.method_4(this.Byte_1, count2);
			this.Gclass3097_0.unreliableSent.Increment(message.Buffer.Count);
		}
		catch (Exception arg)
		{
			this.Logger.LogError(string.Format("Error sending an reliable message(address: {0}:{1}): {2}", this.Address, this.Port, arg), Array.Empty<object>());
		}
		message.Dispose();
	}

	// Token: 0x0600C4F7 RID: 50423 RVA: 0x0054AA84 File Offset: 0x00548C84
	public void method_2(GClass3089 message)
	{
		try
		{
			int num = 1;
			int num2 = this.Byte_0.Length - 1;
			int count = message.Buffer.Count;
			if (count > num2)
			{
				this.Logger.LogError(string.Format("Reliable message size to send exceeded [{0}/{1}] (address: {2}:{3})", new object[]
				{
					count,
					num2,
					this.Address,
					this.Port
				}), Array.Empty<object>());
				message.Dispose();
				return;
			}
			GClass3069.Write<byte>(this.Byte_0, (byte)message.Type, 0);
			Array.Copy(message.Buffer.Array, message.Buffer.Offset, this.Byte_0, num, message.Buffer.Count);
			this.Kcp_0.Send(this.Byte_0, 0, message.Buffer.Count + num);
			this.Gclass3097_0.reliableSent.Increment(message.Buffer.Count);
		}
		catch (Exception arg)
		{
			this.Logger.LogError(string.Format("Error initial sending an reliable message(address: {0}:{1}): {2}", this.Address, this.Port, arg), Array.Empty<object>());
		}
		message.Dispose();
	}

	// Token: 0x0600C4F8 RID: 50424 RVA: 0x0054ABC4 File Offset: 0x00548DC4
	public void method_3(byte[] buffer, int count)
	{
		try
		{
			int count2 = count + 3;
			this.Ushort_0 += 1;
			int num = 0;
			GClass3069.Write<byte>(this.Byte_1, 1, ref num);
			GClass3069.Write<ushort>(this.Byte_1, this.Ushort_0, ref num);
			Array.Copy(buffer, 0, this.Byte_1, 3, count);
			this.method_4(this.Byte_1, count2);
			this.Gclass3097_0.reliableSegmentalSent.Increment(count);
		}
		catch (Exception arg)
		{
			this.Logger.LogError(string.Format("Error finite sending an unreliable message(address: {0}:{1}): {2}", this.Address, this.Port, arg), Array.Empty<object>());
		}
	}

	// Token: 0x0600C4F9 RID: 50425 RVA: 0x0054AC78 File Offset: 0x00548E78
	public void method_4(byte[] buffer, int count)
	{
		try
		{
			this.Gclass3092_0.Send(buffer, 0, count, this.Gclass3083_0);
			this.Gclass3097_0.sent.Increment(count);
		}
		catch (Exception arg)
		{
			this.Logger.LogWarn(string.Format("Error sending data to socket (address: {0}:{1}): {2}", this.Address, this.Port, arg), Array.Empty<object>());
		}
	}

	// Token: 0x0600C4FA RID: 50426 RVA: 0x001FA164 File Offset: 0x001F8364
	public bool Receive(out GClass3089 message)
	{
		if (this.ReceiveQueue.Count > 0)
		{
			message = this.ReceiveQueue.Dequeue();
			return true;
		}
		message = null;
		return false;
	}

	// Token: 0x0600C4FB RID: 50427 RVA: 0x0054ACEC File Offset: 0x00548EEC
	public void HandelReceive(byte[] buffer, int count)
	{
		this.LastReceiveTime = this.CurrentTime;
		try
		{
			int num = 0;
			NetworkChannel networkChannel = (NetworkChannel)GClass3069.Read<byte>(buffer, ref num);
			ushort num2 = GClass3069.Read<ushort>(buffer, ref num);
			if (this.Ushort_1 == num2)
			{
				this.Gclass3097_0.duplicated.Increment();
			}
			else
			{
				int num3;
				if (this.Ushort_1 < num2)
				{
					num3 = (int)(num2 - this.Ushort_1);
					this.Ushort_1 = num2;
				}
				else
				{
					num3 = (int)(num2 - this.Ushort_1 + ushort.MaxValue);
					if (num3 < 32767)
					{
						this.Ushort_1 = num2;
					}
					else
					{
						this.Gclass3097_0.disordered.Increment();
						num3 = 1;
					}
				}
				this.Gclass3097_0.lose.Increment(num3, num3 - 1);
				if (networkChannel != NetworkChannel.Reliable)
				{
					if (networkChannel == NetworkChannel.Unreliable)
					{
						this.method_5(buffer, count);
					}
				}
				else
				{
					this.method_6(buffer, count);
				}
				this.Gclass3097_0.received.Increment(count);
			}
		}
		catch (Exception arg)
		{
			this.Logger.LogError(string.Format("Error receiving message(address: {0}:{1}): {2}", this.Address, this.Port, arg), Array.Empty<object>());
		}
	}

	// Token: 0x0600C4FC RID: 50428 RVA: 0x0054AE0C File Offset: 0x0054900C
	public void method_5(byte[] buffer, int bufferSize)
	{
		try
		{
			int count = bufferSize - 4;
			NetworkChannel channel = (NetworkChannel)GClass3069.Read<byte>(buffer, 0);
			NetworkSystemMessageType type = (NetworkSystemMessageType)GClass3069.Read<byte>(buffer, 3);
			this.Gclass3077_0.HandelReceive(GClass3090.Get(channel, type, buffer, 4, count));
			this.Gclass3097_0.unreliableReceived.Increment(bufferSize);
		}
		catch (Exception arg)
		{
			this.Logger.LogError(string.Format("Error receiving an unreliable message(address: {0}:{1}): {2}", this.Address, this.Port, arg), Array.Empty<object>());
		}
	}

	// Token: 0x0600C4FD RID: 50429 RVA: 0x0054AE98 File Offset: 0x00549098
	public void method_6(byte[] buffer, int bufferSize)
	{
		try
		{
			int num = bufferSize - 3;
			int num2 = this.Kcp_0.Input(buffer, 3, num);
			if (num2 < 0)
			{
				this.Logger.LogError(string.Format("Input failed with error={0} for buffer with length={1} (address: {2}:{3})", new object[]
				{
					num2,
					num,
					this.Address,
					this.Port
				}), Array.Empty<object>());
			}
			this.Gclass3097_0.reliableSegmentalReceived.Increment(bufferSize);
		}
		catch (Exception arg)
		{
			this.Logger.LogError(string.Format("Error initial receiving an reliable message(address: {0}:{1}): {2}", this.Address, this.Port, arg), Array.Empty<object>());
		}
	}

	// Token: 0x0600C4FE RID: 50430 RVA: 0x0054AF58 File Offset: 0x00549158
	public void HandelReceiveReliableFinite()
	{
		try
		{
			int num;
			while ((num = this.Kcp_0.PeekSize()) > 0)
			{
				int num2 = this.Kcp_0.Receive(this.Byte_0, this.Byte_0.Length);
				if (num2 < 0)
				{
					this.Logger.LogError(string.Format("Receive failed with error={0}. closing connection (address: {1}:{2})", num2, this.Address, this.Port), Array.Empty<object>());
				}
				NetworkSystemMessageType type = (NetworkSystemMessageType)GClass3069.Read<byte>(this.Byte_0, 0);
				this.Gclass3077_0.HandelReceive(GClass3090.Get(NetworkChannel.Reliable, type, this.Byte_0, 1, num - 1));
				this.Gclass3097_0.reliableReceived.Increment(num);
			}
		}
		catch (Exception arg)
		{
			this.Logger.LogError(string.Format("Error finite receiving an reliable message(address: {0}:{1}): {2}", this.Address, this.Port, arg), Array.Empty<object>());
		}
	}

	// Token: 0x0600C4FF RID: 50431 RVA: 0x0054B048 File Offset: 0x00549248
	public GStruct420 GetStatistics()
	{
		return new GStruct420
		{
			Rtt = this.Gclass3097_0.rtt.averageValue,
			Lose = this.Gclass3097_0.lose.averageLosePercentValue,
			Disordered = this.Gclass3097_0.disordered.totalValue,
			Duplicated = this.Gclass3097_0.duplicated.totalValue,
			ReliableReceivedAverage = this.Gclass3097_0.reliableReceived.bytes.averageValue,
			ReliableSentAverage = this.Gclass3097_0.reliableSent.bytes.averageValue,
			UnreliableReceivedAverage = this.Gclass3097_0.unreliableReceived.bytes.averageValue,
			UnreliableSentAverage = this.Gclass3097_0.unreliableSent.bytes.averageValue,
			ReceivedAverage = this.Gclass3097_0.received.bytes.averageValue,
			SentAverage = this.Gclass3097_0.sent.bytes.averageValue,
			ReceivedTotal = this.Gclass3097_0.received.bytes.totalValue,
			SentTotal = this.Gclass3097_0.sent.bytes.totalValue
		};
	}

	// Token: 0x04009B35 RID: 39733
	[NonSerialized]
	public GClass3077 Gclass3077_0;

	// Token: 0x04009B36 RID: 39734
	public GClass727 Logger = new GClass727();

	// Token: 0x04009B37 RID: 39735
	[NonSerialized]
	public GClass3092 Gclass3092_0;

	// Token: 0x04009B38 RID: 39736
	[NonSerialized]
	public GClass3083 Gclass3083_0;

	// Token: 0x04009B39 RID: 39737
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x04009B3A RID: 39738
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009B3B RID: 39739
	[NonSerialized]
	public Kcp Kcp_0;

	// Token: 0x04009B3C RID: 39740
	[CompilerGenerated]
	[NonSerialized]
	public GClass3070 Gclass3070_0;

	// Token: 0x04009B3D RID: 39741
	[NonSerialized]
	public Stopwatch Stopwatch_0 = new Stopwatch();

	// Token: 0x04009B3E RID: 39742
	[NonSerialized]
	public GClass3097 Gclass3097_0 = new GClass3097();

	// Token: 0x04009B3F RID: 39743
	public uint LastReceiveTime;

	// Token: 0x04009B40 RID: 39744
	[NonSerialized]
	public uint Uint_0;

	// Token: 0x04009B41 RID: 39745
	[NonSerialized]
	public uint Uint_1;

	// Token: 0x04009B42 RID: 39746
	[NonSerialized]
	public const int Int_1 = 1;

	// Token: 0x04009B43 RID: 39747
	[NonSerialized]
	public const int Int_2 = 2;

	// Token: 0x04009B44 RID: 39748
	[NonSerialized]
	public const int Int_3 = 1;

	// Token: 0x04009B45 RID: 39749
	[NonSerialized]
	public byte[] Byte_0 = new byte[149224];

	// Token: 0x04009B46 RID: 39750
	[NonSerialized]
	public byte[] Byte_1 = new byte[1200];

	// Token: 0x04009B47 RID: 39751
	[NonSerialized]
	public const int Int_4 = 1;

	// Token: 0x04009B48 RID: 39752
	[NonSerialized]
	public const int Int_5 = 30;

	// Token: 0x04009B49 RID: 39753
	[NonSerialized]
	public const int Int_6 = 3;

	// Token: 0x04009B4A RID: 39754
	[CompilerGenerated]
	[NonSerialized]
	public int Int_7;

	// Token: 0x04009B4B RID: 39755
	[CompilerGenerated]
	[NonSerialized]
	public int Int_8;

	// Token: 0x04009B4C RID: 39756
	[NonSerialized]
	public ushort Ushort_0;

	// Token: 0x04009B4D RID: 39757
	[NonSerialized]
	public ushort Ushort_1 = ushort.MaxValue;

	// Token: 0x04009B4E RID: 39758
	public Queue<GClass3089> SendQueue = new Queue<GClass3089>();

	// Token: 0x04009B4F RID: 39759
	public readonly Queue<GClass3089> ReceiveQueue = new Queue<GClass3089>(16);
}
