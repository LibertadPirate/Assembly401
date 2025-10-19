using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E1C RID: 3612
public class GClass1477
{
	// Token: 0x17000F93 RID: 3987
	// (get) Token: 0x06006FB9 RID: 28601 RVA: 0x001C28C6 File Offset: 0x001C0AC6
	// (set) Token: 0x06006FBA RID: 28602 RVA: 0x001C28CE File Offset: 0x001C0ACE
	public byte Byte_0
	{
		get
		{
			return this.Byte_0_1;
		}
		set
		{
			this.Byte_0_1 = value;
			this.Class941_0.ConnectionNumber = value;
			this.Class941_2.ConnectionNumber = value;
			this.Class941_3.ConnectionNumber = value;
		}
	}

	// Token: 0x17000F94 RID: 3988
	// (get) Token: 0x06006FBB RID: 28603 RVA: 0x001C28FB File Offset: 0x001C0AFB
	public ConnectionState ConnectionState
	{
		get
		{
			return this.ConnectionState_0;
		}
	}

	// Token: 0x17000F95 RID: 3989
	// (get) Token: 0x06006FBC RID: 28604 RVA: 0x001C2903 File Offset: 0x001C0B03
	public long Int64_0
	{
		get
		{
			return this.Long_1;
		}
	}

	// Token: 0x17000F96 RID: 3990
	// (get) Token: 0x06006FBD RID: 28605 RVA: 0x001C290B File Offset: 0x001C0B0B
	public int Ping
	{
		get
		{
			return this.Int_1 / 2;
		}
	}

	// Token: 0x17000F97 RID: 3991
	// (get) Token: 0x06006FBE RID: 28606 RVA: 0x001C2915 File Offset: 0x001C0B15
	public int Mtu
	{
		get
		{
			return this.Int_6;
		}
	}

	// Token: 0x17000F98 RID: 3992
	// (get) Token: 0x06006FBF RID: 28607 RVA: 0x001C291D File Offset: 0x001C0B1D
	public long RemoteTimeDelta
	{
		get
		{
			return this.Long_0;
		}
	}

	// Token: 0x17000F99 RID: 3993
	// (get) Token: 0x06006FC0 RID: 28608 RVA: 0x00447480 File Offset: 0x00445680
	public DateTime RemoteUtcTime
	{
		get
		{
			return new DateTime(DateTime.UtcNow.Ticks + this.Long_0);
		}
	}

	// Token: 0x17000F9A RID: 3994
	// (get) Token: 0x06006FC1 RID: 28609 RVA: 0x001C2925 File Offset: 0x001C0B25
	public int TimeSinceLastPacket
	{
		get
		{
			return this.Int_5;
		}
	}

	// Token: 0x17000F9B RID: 3995
	// (get) Token: 0x06006FC2 RID: 28610 RVA: 0x001C292D File Offset: 0x001C0B2D
	public double Double_0
	{
		get
		{
			return this.Double_0_1;
		}
	}

	// Token: 0x06006FC3 RID: 28611 RVA: 0x004474A8 File Offset: 0x004456A8
	public GClass1477(GClass1476 netManager, IPEndPoint remoteEndPoint, int id)
	{
		this.Id = id;
		this.Statistics = new GClass1478();
		this.Class944_0 = netManager.Class944_0;
		this.NetManager = netManager;
		if (netManager.MtuOverride > 0)
		{
			this.method_1(netManager.MtuOverride);
		}
		else if (netManager.UseSafeMtu)
		{
			this.method_0(0);
		}
		else
		{
			this.method_0(1);
		}
		this.EndPoint = remoteEndPoint;
		this.ConnectionState_0 = ConnectionState.Connected;
		this.Class941_0 = new Class941(PacketProperty.Merged, GClass1474.Int_3);
		this.Class941_3 = new Class941(PacketProperty.Pong, 0);
		this.Class941_2 = new Class941(PacketProperty.Ping, 0)
		{
			Sequence = 1
		};
		this.Queue_0 = new Queue<Class941>(64);
		this.Dictionary_0 = new Dictionary<ushort, GClass1477.Class945>();
		this.Dictionary_1 = new Dictionary<ushort, ushort>();
		this.Class933_0 = new Class933[(int)(netManager.ChannelsCount * 4)];
		this.Queue_1 = new Queue<Class933>((int)(netManager.ChannelsCount * 4));
	}

	// Token: 0x06006FC4 RID: 28612 RVA: 0x001C2935 File Offset: 0x001C0B35
	public void method_0(int mtuIdx)
	{
		this.Int_7 = mtuIdx;
		this.Int_6 = GClass1474.Int_2[mtuIdx] - this.NetManager.ExtraPacketSizeForLayer;
	}

	// Token: 0x06006FC5 RID: 28613 RVA: 0x001C2957 File Offset: 0x001C0B57
	public void method_1(int mtuValue)
	{
		this.Int_6 = mtuValue;
		this.Bool_0 = true;
	}

	// Token: 0x06006FC6 RID: 28614 RVA: 0x004475CC File Offset: 0x004457CC
	public int GetPacketsCountInReliableQueue(byte channelNumber, bool ordered)
	{
		int num = (int)(channelNumber * 4 + (ordered ? 2 : 0));
		Class933 @class = this.Class933_0[num];
		if (@class == null)
		{
			return 0;
		}
		return ((Class934)@class).PacketsInQueue;
	}

	// Token: 0x06006FC7 RID: 28615 RVA: 0x00447600 File Offset: 0x00445800
	public Class933 method_2(byte idx)
	{
		Class933 @class = this.Class933_0[(int)idx];
		if (@class != null)
		{
			return @class;
		}
		switch (idx % 4)
		{
		case 0:
			@class = new Class934(this, false, idx);
			break;
		case 1:
			@class = new Class935(this, false, idx);
			break;
		case 2:
			@class = new Class934(this, true, idx);
			break;
		case 3:
			@class = new Class935(this, true, idx);
			break;
		}
		Class933 class2 = Interlocked.CompareExchange<Class933>(ref this.Class933_0[(int)idx], @class, null);
		if (class2 != null)
		{
			return class2;
		}
		return @class;
	}

	// Token: 0x06006FC8 RID: 28616 RVA: 0x0044767C File Offset: 0x0044587C
	public GClass1477(GClass1476 netManager, IPEndPoint remoteEndPoint, int id, byte connectNum, GClass1484 connectData) : this(netManager, remoteEndPoint, id)
	{
		this.Long_1 = DateTime.UtcNow.Ticks;
		this.ConnectionState_0 = ConnectionState.Outgoing;
		this.Byte_0 = connectNum;
		this.Class941_4 = Class942.Make(connectData, remoteEndPoint.Serialize(), this.Long_1);
		this.Class941_4.ConnectionNumber = connectNum;
		this.NetManager.method_7(this.Class941_4, this.EndPoint);
	}

	// Token: 0x06006FC9 RID: 28617 RVA: 0x004476F4 File Offset: 0x004458F4
	public GClass1477(GClass1476 netManager, IPEndPoint remoteEndPoint, int id, long connectId, byte connectNum) : this(netManager, remoteEndPoint, id)
	{
		this.Long_1 = connectId;
		this.ConnectionState_0 = ConnectionState.Connected;
		this.Byte_0 = connectNum;
		this.Class941_5 = Class943.Make(this.Long_1, connectNum, false);
		this.NetManager.method_7(this.Class941_5, this.EndPoint);
	}

	// Token: 0x06006FCA RID: 28618 RVA: 0x001C2967 File Offset: 0x001C0B67
	public void method_3(long connectionId, byte connectionNumber, byte[] data, int start, int length)
	{
		this.Long_1 = connectionId;
		this.Byte_0_1 = connectionNumber;
		this.method_8(data, start, length, false);
	}

	// Token: 0x06006FCB RID: 28619 RVA: 0x001C2984 File Offset: 0x001C0B84
	public bool method_4(Class943 packet)
	{
		if (this.ConnectionState_0 != ConnectionState.Outgoing)
		{
			return false;
		}
		if (packet.ConnectionId != this.Long_1)
		{
			return false;
		}
		this.Byte_0 = packet.ConnectionNumber;
		Interlocked.Exchange(ref this.Int_5, 0);
		this.ConnectionState_0 = ConnectionState.Connected;
		return true;
	}

	// Token: 0x06006FCC RID: 28620 RVA: 0x001C29C2 File Offset: 0x001C0BC2
	public int GetMaxSinglePacketSize(DeliveryMethod options)
	{
		return this.Int_6 - Class941.GetHeaderSize((options == DeliveryMethod.Unreliable) ? PacketProperty.Unreliable : PacketProperty.Channeled);
	}

	// Token: 0x06006FCD RID: 28621 RVA: 0x001C29D8 File Offset: 0x001C0BD8
	public void SendWithDeliveryEvent(byte[] data, byte channelNumber, DeliveryMethod deliveryMethod, object userData)
	{
		if (deliveryMethod != DeliveryMethod.ReliableOrdered && deliveryMethod != DeliveryMethod.ReliableUnordered)
		{
			throw new ArgumentException("Delivery event will work only for ReliableOrdered/Unordered packets");
		}
		this.method_5(data, 0, data.Length, channelNumber, deliveryMethod, userData);
	}

	// Token: 0x06006FCE RID: 28622 RVA: 0x001C29FB File Offset: 0x001C0BFB
	public void SendWithDeliveryEvent(byte[] data, int start, int length, byte channelNumber, DeliveryMethod deliveryMethod, object userData)
	{
		if (deliveryMethod != DeliveryMethod.ReliableOrdered && deliveryMethod != DeliveryMethod.ReliableUnordered)
		{
			throw new ArgumentException("Delivery event will work only for ReliableOrdered/Unordered packets");
		}
		this.method_5(data, start, length, channelNumber, deliveryMethod, userData);
	}

	// Token: 0x06006FCF RID: 28623 RVA: 0x001C2A20 File Offset: 0x001C0C20
	public void SendWithDeliveryEvent(GClass1484 dataWriter, byte channelNumber, DeliveryMethod deliveryMethod, object userData)
	{
		if (deliveryMethod != DeliveryMethod.ReliableOrdered && deliveryMethod != DeliveryMethod.ReliableUnordered)
		{
			throw new ArgumentException("Delivery event will work only for ReliableOrdered/Unordered packets");
		}
		this.method_5(dataWriter.Data, 0, dataWriter.Length, channelNumber, deliveryMethod, userData);
	}

	// Token: 0x06006FD0 RID: 28624 RVA: 0x001C2A4B File Offset: 0x001C0C4B
	public void Send(byte[] data, DeliveryMethod deliveryMethod)
	{
		this.method_5(data, 0, data.Length, 0, deliveryMethod, null);
	}

	// Token: 0x06006FD1 RID: 28625 RVA: 0x001C2A5B File Offset: 0x001C0C5B
	public void Send(GClass1484 dataWriter, DeliveryMethod deliveryMethod)
	{
		this.method_5(dataWriter.Data, 0, dataWriter.Length, 0, deliveryMethod, null);
	}

	// Token: 0x06006FD2 RID: 28626 RVA: 0x001C2A73 File Offset: 0x001C0C73
	public void Send(byte[] data, int start, int length, DeliveryMethod options)
	{
		this.method_5(data, start, length, 0, options, null);
	}

	// Token: 0x06006FD3 RID: 28627 RVA: 0x001C2A82 File Offset: 0x001C0C82
	public void Send(byte[] data, byte channelNumber, DeliveryMethod deliveryMethod)
	{
		this.method_5(data, 0, data.Length, channelNumber, deliveryMethod, null);
	}

	// Token: 0x06006FD4 RID: 28628 RVA: 0x001C2A92 File Offset: 0x001C0C92
	public void Send(GClass1484 dataWriter, byte channelNumber, DeliveryMethod deliveryMethod)
	{
		this.method_5(dataWriter.Data, 0, dataWriter.Length, channelNumber, deliveryMethod, null);
	}

	// Token: 0x06006FD5 RID: 28629 RVA: 0x001C2AAA File Offset: 0x001C0CAA
	public void Send(byte[] data, int start, int length, byte channelNumber, DeliveryMethod deliveryMethod)
	{
		this.method_5(data, start, length, channelNumber, deliveryMethod, null);
	}

	// Token: 0x06006FD6 RID: 28630 RVA: 0x00447750 File Offset: 0x00445950
	public void method_5(byte[] data, int start, int length, byte channelNumber, DeliveryMethod deliveryMethod, object userData)
	{
		if (this.ConnectionState_0 != ConnectionState.Connected || (int)channelNumber >= this.Class933_0.Length)
		{
			return;
		}
		Class933 @class = null;
		PacketProperty property;
		if (deliveryMethod == DeliveryMethod.Unreliable)
		{
			property = PacketProperty.Unreliable;
		}
		else
		{
			property = PacketProperty.Channeled;
			@class = this.method_2((byte)(channelNumber * 4 + deliveryMethod));
		}
		int headerSize = Class941.GetHeaderSize(property);
		int int_ = this.Int_6;
		if (length + headerSize <= int_)
		{
			Class941 packet = this.Class944_0.GetPacket(headerSize + length);
			packet.Property = property;
			Buffer.BlockCopy(data, start, packet.RawData, headerSize, length);
			packet.UserData = userData;
			if (@class == null)
			{
				Queue<Class941> queue_ = this.Queue_0;
				lock (queue_)
				{
					this.Queue_0.Enqueue(packet);
					return;
				}
			}
			@class.AddToQueue(packet);
			return;
		}
		if (deliveryMethod != DeliveryMethod.ReliableOrdered && deliveryMethod != DeliveryMethod.ReliableUnordered)
		{
			throw new GException12("Unreliable or ReliableSequenced packet size exceeded maximum of " + (int_ - headerSize).ToString() + " bytes, Check allowed size by GetMaxSinglePacketSize()");
		}
		int num = int_ - headerSize - 6;
		int num2 = length / num + ((length % num == 0) ? 0 : 1);
		if (num2 > 65535)
		{
			throw new GException12("Data was split in " + num2.ToString() + " fragments, which exceeds " + ushort.MaxValue.ToString());
		}
		ushort fragmentId = (ushort)Interlocked.Increment(ref this.Int_12);
		ushort num3 = 0;
		while ((int)num3 < num2)
		{
			int num4 = (length > num) ? num : length;
			Class941 packet2 = this.Class944_0.GetPacket(headerSize + num4 + 6);
			packet2.Property = property;
			packet2.UserData = userData;
			packet2.FragmentId = fragmentId;
			packet2.FragmentPart = num3;
			packet2.FragmentsTotal = (ushort)num2;
			packet2.MarkFragmented();
			Buffer.BlockCopy(data, start + (int)num3 * num, packet2.RawData, 10, num4);
			@class.AddToQueue(packet2);
			length -= num4;
			num3 += 1;
		}
	}

	// Token: 0x06006FD7 RID: 28631 RVA: 0x001C2ABA File Offset: 0x001C0CBA
	public void Disconnect(byte[] data)
	{
		this.NetManager.DisconnectPeer(this, data);
	}

	// Token: 0x06006FD8 RID: 28632 RVA: 0x001C2AC9 File Offset: 0x001C0CC9
	public void Disconnect(GClass1484 writer)
	{
		this.NetManager.DisconnectPeer(this, writer);
	}

	// Token: 0x06006FD9 RID: 28633 RVA: 0x001C2AD8 File Offset: 0x001C0CD8
	public void Disconnect(byte[] data, int start, int count)
	{
		this.NetManager.DisconnectPeer(this, data, start, count);
	}

	// Token: 0x06006FDA RID: 28634 RVA: 0x001C2AE9 File Offset: 0x001C0CE9
	public void Disconnect()
	{
		this.NetManager.DisconnectPeer(this);
	}

	// Token: 0x06006FDB RID: 28635 RVA: 0x00447940 File Offset: 0x00445B40
	public DisconnectResult method_6(Class941 packet)
	{
		if ((this.ConnectionState_0 != ConnectionState.Connected && this.ConnectionState_0 != ConnectionState.Outgoing) || packet.Size < 9 || BitConverter.ToInt64(packet.RawData, 1) != this.Long_1 || packet.ConnectionNumber != this.Byte_0_1)
		{
			return DisconnectResult.None;
		}
		if (this.ConnectionState_0 != ConnectionState.Connected)
		{
			return DisconnectResult.Reject;
		}
		return DisconnectResult.Disconnect;
	}

	// Token: 0x06006FDC RID: 28636 RVA: 0x0044799C File Offset: 0x00445B9C
	public void method_7(Class933 channel)
	{
		Queue<Class933> queue_ = this.Queue_1;
		lock (queue_)
		{
			this.Queue_1.Enqueue(channel);
		}
	}

	// Token: 0x06006FDD RID: 28637 RVA: 0x004479E4 File Offset: 0x00445BE4
	public ShutdownResult method_8(byte[] data, int start, int length, bool force)
	{
		object object_ = this.Object_0;
		ShutdownResult result2;
		lock (object_)
		{
			if (this.ConnectionState_0 != ConnectionState.Disconnected)
			{
				if (this.ConnectionState_0 != ConnectionState.ShutdownRequested)
				{
					ShutdownResult result = (this.ConnectionState_0 == ConnectionState.Connected) ? ShutdownResult.WasConnected : ShutdownResult.Success;
					if (force)
					{
						this.ConnectionState_0 = ConnectionState.Disconnected;
						return result;
					}
					Interlocked.Exchange(ref this.Int_5, 0);
					this.Class941_1 = new Class941(PacketProperty.Disconnect, length)
					{
						ConnectionNumber = this.Byte_0_1
					};
					GClass1481.GetBytes(this.Class941_1.RawData, 1, this.Long_1);
					if (this.Class941_1.Size >= this.Int_6)
					{
						GClass1475.smethod_5("[Peer] Disconnect additional data size more than MTU - 8!", Array.Empty<object>());
					}
					else if (data != null && length > 0)
					{
						Buffer.BlockCopy(data, start, this.Class941_1.RawData, 9, length);
					}
					this.ConnectionState_0 = ConnectionState.ShutdownRequested;
					this.NetManager.method_7(this.Class941_1, this.EndPoint);
					return result;
				}
			}
			result2 = ShutdownResult.None;
		}
		return result2;
	}

	// Token: 0x06006FDE RID: 28638 RVA: 0x00447B00 File Offset: 0x00445D00
	public void method_9(int roundTripTime)
	{
		this.Int_0 += roundTripTime;
		this.Int_2++;
		this.Int_1 = this.Int_0 / this.Int_2;
		this.Double_0_1 = 25.0 + (double)this.Int_1 * 2.1;
	}

	// Token: 0x06006FDF RID: 28639 RVA: 0x00447B60 File Offset: 0x00445D60
	public void method_10(DeliveryMethod method, Class941 p)
	{
		if (p.IsFragmented)
		{
			ushort fragmentId = p.FragmentId;
			GClass1477.Class945 @class;
			if (!this.Dictionary_0.TryGetValue(fragmentId, out @class))
			{
				@class = new GClass1477.Class945
				{
					Fragments = new Class941[(int)p.FragmentsTotal],
					ChannelId = p.ChannelId
				};
				this.Dictionary_0.Add(fragmentId, @class);
			}
			Class941[] fragments = @class.Fragments;
			if ((int)p.FragmentPart < fragments.Length && fragments[(int)p.FragmentPart] == null)
			{
				if (p.ChannelId == @class.ChannelId)
				{
					fragments[(int)p.FragmentPart] = p;
					@class.ReceivedCount++;
					@class.TotalSize += p.Size - 10;
					if (@class.ReceivedCount != fragments.Length)
					{
						return;
					}
					Class941 packet = this.Class944_0.GetPacket(@class.TotalSize);
					int num = 0;
					for (int i = 0; i < @class.ReceivedCount; i++)
					{
						Class941 class2 = fragments[i];
						int num2 = class2.Size - 10;
						if (num + num2 > packet.RawData.Length)
						{
							this.Dictionary_0.Remove(fragmentId);
							GClass1475.smethod_5("Fragment error pos: {0} >= resultPacketSize: {1} , totalSize: {2}", new object[]
							{
								num + num2,
								packet.RawData.Length,
								@class.TotalSize
							});
							return;
						}
						Buffer.BlockCopy(class2.RawData, 10, packet.RawData, num, num2);
						num += num2;
						this.Class944_0.Recycle(class2);
						fragments[i] = null;
					}
					this.Dictionary_0.Remove(fragmentId);
					this.NetManager.method_22(packet, method, 0, this);
					return;
				}
			}
			this.Class944_0.Recycle(p);
			GClass1475.smethod_5("Invalid fragment packet", Array.Empty<object>());
			return;
		}
		this.NetManager.method_22(p, method, 4, this);
	}

	// Token: 0x06006FE0 RID: 28640 RVA: 0x00447D3C File Offset: 0x00445F3C
	public void method_11(Class941 packet)
	{
		if (packet.Size < GClass1474.Int_2[0])
		{
			return;
		}
		int num = BitConverter.ToInt32(packet.RawData, 1);
		int num2 = BitConverter.ToInt32(packet.RawData, packet.Size - 4);
		if (num != packet.Size || num != num2 || num > GClass1474.Int_3)
		{
			GClass1475.smethod_5("[MTU] Broken packet. RMTU {0}, EMTU {1}, PSIZE {2}", new object[]
			{
				num,
				num2,
				packet.Size
			});
			return;
		}
		if (packet.Property == PacketProperty.MtuCheck)
		{
			this.Int_9 = 0;
			packet.Property = PacketProperty.MtuOk;
			this.NetManager.method_6(packet, this.EndPoint);
			return;
		}
		if (num > this.Int_6 && !this.Bool_0)
		{
			if (num != GClass1474.Int_2[this.Int_7 + 1])
			{
				return;
			}
			object object_ = this.Object_1;
			lock (object_)
			{
				this.method_0(this.Int_7 + 1);
			}
			if (this.Int_7 == GClass1474.Int_2.Length - 1)
			{
				this.Bool_0 = true;
			}
		}
	}

	// Token: 0x06006FE1 RID: 28641 RVA: 0x00447E6C File Offset: 0x0044606C
	public void method_12(int deltaTime)
	{
		if (this.Bool_0)
		{
			return;
		}
		this.Int_8 += deltaTime;
		if (this.Int_8 < 1000)
		{
			return;
		}
		this.Int_8 = 0;
		this.Int_9++;
		if (this.Int_9 >= 4)
		{
			this.Bool_0 = true;
			return;
		}
		object object_ = this.Object_1;
		lock (object_)
		{
			if (this.Int_7 < GClass1474.Int_2.Length - 1)
			{
				int num = GClass1474.Int_2[this.Int_7 + 1] - this.NetManager.ExtraPacketSizeForLayer;
				Class941 packet = this.Class944_0.GetPacket(num);
				packet.Property = PacketProperty.MtuCheck;
				GClass1481.GetBytes(packet.RawData, 1, num);
				GClass1481.GetBytes(packet.RawData, packet.Size - 4, num);
				if (this.NetManager.method_6(packet, this.EndPoint) <= 0)
				{
					this.Bool_0 = true;
				}
			}
		}
	}

	// Token: 0x06006FE2 RID: 28642 RVA: 0x00447F74 File Offset: 0x00446174
	public ConnectRequestResult method_13(Class942 connRequest)
	{
		ConnectionState connectionState_ = this.ConnectionState_0;
		if (connectionState_ <= ConnectionState.Connected)
		{
			if (connectionState_ != ConnectionState.Outgoing)
			{
				if (connectionState_ == ConnectionState.Connected)
				{
					if (connRequest.ConnectionTime == this.Long_1)
					{
						this.NetManager.method_7(this.Class941_5, this.EndPoint);
					}
					else if (connRequest.ConnectionTime > this.Long_1)
					{
						return ConnectRequestResult.Reconnection;
					}
				}
			}
			else
			{
				if (connRequest.ConnectionTime < this.Long_1)
				{
					return ConnectRequestResult.P2PLose;
				}
				if (connRequest.ConnectionTime == this.Long_1)
				{
					SocketAddress socketAddress = this.EndPoint.Serialize();
					byte[] targetAddress = connRequest.TargetAddress;
					for (int i = socketAddress.Size - 1; i >= 0; i--)
					{
						byte b = socketAddress[i];
						if (b != targetAddress[i] && b < targetAddress[i])
						{
							return ConnectRequestResult.P2PLose;
						}
					}
				}
			}
		}
		else if (connectionState_ == ConnectionState.ShutdownRequested || connectionState_ == ConnectionState.Disconnected)
		{
			if (connRequest.ConnectionTime >= this.Long_1)
			{
				return ConnectRequestResult.NewConnection;
			}
		}
		return ConnectRequestResult.None;
	}

	// Token: 0x06006FE3 RID: 28643 RVA: 0x00448054 File Offset: 0x00446254
	public void method_14(Class941 packet)
	{
		if (this.ConnectionState_0 != ConnectionState.Outgoing)
		{
			if (this.ConnectionState_0 != ConnectionState.Disconnected)
			{
				if (packet.Property == PacketProperty.ShutdownOk)
				{
					if (this.ConnectionState_0 == ConnectionState.ShutdownRequested)
					{
						this.ConnectionState_0 = ConnectionState.Disconnected;
					}
					this.Class944_0.Recycle(packet);
					return;
				}
				if (packet.ConnectionNumber != this.Byte_0_1)
				{
					this.Class944_0.Recycle(packet);
					return;
				}
				Interlocked.Exchange(ref this.Int_5, 0);
				switch (packet.Property)
				{
				case PacketProperty.Unreliable:
					this.NetManager.method_22(packet, DeliveryMethod.Unreliable, 1, this);
					return;
				case PacketProperty.Channeled:
				case PacketProperty.Ack:
				{
					if ((int)packet.ChannelId > this.Class933_0.Length)
					{
						this.Class944_0.Recycle(packet);
						return;
					}
					Class933 @class = this.Class933_0[(int)packet.ChannelId] ?? ((packet.Property == PacketProperty.Ack) ? null : this.method_2(packet.ChannelId));
					if (@class != null && !@class.ProcessPacket(packet))
					{
						this.Class944_0.Recycle(packet);
						return;
					}
					return;
				}
				case PacketProperty.Ping:
					if (GClass1479.smethod_1((int)packet.Sequence, (int)this.Class941_3.Sequence) > 0)
					{
						GClass1481.GetBytes(this.Class941_3.RawData, 3, DateTime.UtcNow.Ticks);
						this.Class941_3.Sequence = packet.Sequence;
						this.NetManager.method_7(this.Class941_3, this.EndPoint);
					}
					this.Class944_0.Recycle(packet);
					return;
				case PacketProperty.Pong:
					if (packet.Sequence == this.Class941_2.Sequence)
					{
						this.Stopwatch_0.Stop();
						int num = (int)this.Stopwatch_0.ElapsedMilliseconds;
						this.Long_0 = BitConverter.ToInt64(packet.RawData, 3) + (long)num * 10000L / 2L - DateTime.UtcNow.Ticks;
						this.method_9(num);
						this.NetManager.method_4(this, num / 2);
					}
					this.Class944_0.Recycle(packet);
					return;
				case PacketProperty.MtuCheck:
				case PacketProperty.MtuOk:
					this.method_11(packet);
					return;
				case PacketProperty.Merged:
				{
					int i = 1;
					while (i < packet.Size)
					{
						ushort num2 = BitConverter.ToUInt16(packet.RawData, i);
						i += 2;
						if (packet.RawData.Length - i < (int)num2)
						{
							break;
						}
						Class941 packet2 = this.Class944_0.GetPacket((int)num2);
						Buffer.BlockCopy(packet.RawData, i, packet2.RawData, 0, (int)num2);
						packet2.Size = (int)num2;
						if (!packet2.Verify())
						{
							break;
						}
						i += (int)num2;
						this.method_14(packet2);
					}
					this.Class944_0.Recycle(packet);
					return;
				}
				}
				GClass1475.smethod_5("Error! Unexpected packet type: " + packet.Property.ToString(), Array.Empty<object>());
				return;
			}
		}
		this.Class944_0.Recycle(packet);
	}

	// Token: 0x06006FE4 RID: 28644 RVA: 0x00448338 File Offset: 0x00446538
	public void method_15()
	{
		if (this.Int_14 == 0)
		{
			return;
		}
		int num;
		if (this.Int_14 > 1)
		{
			num = this.NetManager.method_8(this.Class941_0.RawData, 0, 1 + this.Int_13, this.EndPoint);
		}
		else
		{
			num = this.NetManager.method_8(this.Class941_0.RawData, 3, this.Int_13 - 2, this.EndPoint);
		}
		if (this.NetManager.EnableStatistics)
		{
			this.Statistics.IncrementPacketsSent();
			this.Statistics.AddBytesSent((long)num);
		}
		this.Int_13 = 0;
		this.Int_14 = 0;
	}

	// Token: 0x06006FE5 RID: 28645 RVA: 0x004483D8 File Offset: 0x004465D8
	public void method_16(Class941 packet)
	{
		packet.ConnectionNumber = this.Byte_0_1;
		int num = 1 + packet.Size + 2;
		if (num + 20 >= this.Int_6)
		{
			int num2 = this.NetManager.method_7(packet, this.EndPoint);
			if (this.NetManager.EnableStatistics)
			{
				this.Statistics.IncrementPacketsSent();
				this.Statistics.AddBytesSent((long)num2);
			}
			return;
		}
		if (this.Int_13 + num > this.Int_6)
		{
			this.method_15();
		}
		GClass1481.GetBytes(this.Class941_0.RawData, this.Int_13 + 1, (ushort)packet.Size);
		Buffer.BlockCopy(packet.RawData, 0, this.Class941_0.RawData, this.Int_13 + 1 + 2, packet.Size);
		this.Int_13 += packet.Size + 2;
		this.Int_14++;
	}

	// Token: 0x06006FE6 RID: 28646 RVA: 0x004484C0 File Offset: 0x004466C0
	public void Update(int deltaTime)
	{
		Interlocked.Add(ref this.Int_5, deltaTime);
		ConnectionState connectionState_ = this.ConnectionState_0;
		if (connectionState_ <= ConnectionState.Connected)
		{
			if (connectionState_ == ConnectionState.Outgoing)
			{
				this.Int_16 += deltaTime;
				if (this.Int_16 > this.NetManager.ReconnectDelay)
				{
					this.Int_16 = 0;
					this.Int_15++;
					if (this.Int_15 > this.NetManager.MaxConnectAttempts)
					{
						this.NetManager.method_9(this, DisconnectReason.ConnectionFailed, SocketError.Success, null);
						return;
					}
					this.NetManager.method_7(this.Class941_4, this.EndPoint);
				}
				return;
			}
			if (connectionState_ == ConnectionState.Connected)
			{
				if (this.Int_5 > this.NetManager.DisconnectTimeout)
				{
					this.NetManager.method_9(this, DisconnectReason.Timeout, SocketError.Success, null);
					return;
				}
			}
		}
		else if (connectionState_ != ConnectionState.ShutdownRequested)
		{
			if (connectionState_ == ConnectionState.Disconnected)
			{
				return;
			}
		}
		else
		{
			if (this.Int_5 > this.NetManager.DisconnectTimeout)
			{
				this.ConnectionState_0 = ConnectionState.Disconnected;
				return;
			}
			this.Int_18 += deltaTime;
			if (this.Int_18 >= 300)
			{
				this.Int_18 = 0;
				this.NetManager.method_7(this.Class941_1, this.EndPoint);
			}
			return;
		}
		this.Int_3 += deltaTime;
		if (this.Int_3 >= this.NetManager.PingInterval)
		{
			this.Int_3 = 0;
			Class941 class941_ = this.Class941_2;
			ushort sequence = class941_.Sequence;
			class941_.Sequence = sequence + 1;
			if (this.Stopwatch_0.IsRunning)
			{
				this.method_9((int)this.Stopwatch_0.ElapsedMilliseconds);
			}
			this.Stopwatch_0.Reset();
			this.Stopwatch_0.Start();
			this.NetManager.method_7(this.Class941_2, this.EndPoint);
		}
		this.Int_4 += deltaTime;
		if (this.Int_4 >= this.NetManager.PingInterval * 3)
		{
			this.Int_4 = 0;
			this.Int_0 = this.Int_1;
			this.Int_2 = 1;
		}
		this.method_12(deltaTime);
		if (this.Queue_1.Count > 0)
		{
			Queue<Class933> queue_ = this.Queue_1;
			lock (queue_)
			{
				int count = this.Queue_1.Count;
				while (count-- > 0)
				{
					Class933 @class = this.Queue_1.Dequeue();
					if (@class.SendAndCheckQueue())
					{
						this.Queue_1.Enqueue(@class);
					}
				}
			}
		}
		if (this.Queue_0.Count > 0)
		{
			Queue<Class941> queue_2 = this.Queue_0;
			lock (queue_2)
			{
				while (this.Queue_0.Count > 0)
				{
					Class941 packet = this.Queue_0.Dequeue();
					this.method_16(packet);
					this.NetManager.Class944_0.Recycle(packet);
				}
			}
		}
		this.method_15();
	}

	// Token: 0x06006FE7 RID: 28647 RVA: 0x004487B4 File Offset: 0x004469B4
	public void method_17(Class941 packet)
	{
		if (packet.UserData != null)
		{
			if (packet.IsFragmented)
			{
				ushort num;
				this.Dictionary_1.TryGetValue(packet.FragmentId, out num);
				num += 1;
				if (num == packet.FragmentsTotal)
				{
					this.NetManager.method_5(this, packet.UserData);
					this.Dictionary_1.Remove(packet.FragmentId);
				}
				else
				{
					this.Dictionary_1[packet.FragmentId] = num;
				}
			}
			else
			{
				this.NetManager.method_5(this, packet.UserData);
			}
			packet.UserData = null;
		}
		this.Class944_0.Recycle(packet);
	}

	// Token: 0x040061A0 RID: 24992
	[NonSerialized]
	public int Int_0;

	// Token: 0x040061A1 RID: 24993
	[NonSerialized]
	public int Int_1;

	// Token: 0x040061A2 RID: 24994
	[NonSerialized]
	public int Int_2;

	// Token: 0x040061A3 RID: 24995
	[NonSerialized]
	public double Double_0_1 = 27.0;

	// Token: 0x040061A4 RID: 24996
	[NonSerialized]
	public int Int_3;

	// Token: 0x040061A5 RID: 24997
	[NonSerialized]
	public int Int_4;

	// Token: 0x040061A6 RID: 24998
	[NonSerialized]
	public Stopwatch Stopwatch_0 = new Stopwatch();

	// Token: 0x040061A7 RID: 24999
	[NonSerialized]
	public int Int_5;

	// Token: 0x040061A8 RID: 25000
	[NonSerialized]
	public long Long_0;

	// Token: 0x040061A9 RID: 25001
	[NonSerialized]
	public Class944 Class944_0;

	// Token: 0x040061AA RID: 25002
	[NonSerialized]
	public object Object_0 = new object();

	// Token: 0x040061AB RID: 25003
	[NonSerialized]
	public volatile GClass1477 Gclass1477_0;

	// Token: 0x040061AC RID: 25004
	[NonSerialized]
	public GClass1477 Gclass1477_1;

	// Token: 0x040061AD RID: 25005
	[NonSerialized]
	public Queue<Class941> Queue_0;

	// Token: 0x040061AE RID: 25006
	[NonSerialized]
	public Queue<Class933> Queue_1;

	// Token: 0x040061AF RID: 25007
	[NonSerialized]
	public Class933[] Class933_0;

	// Token: 0x040061B0 RID: 25008
	[NonSerialized]
	public int Int_6;

	// Token: 0x040061B1 RID: 25009
	[NonSerialized]
	public int Int_7;

	// Token: 0x040061B2 RID: 25010
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040061B3 RID: 25011
	[NonSerialized]
	public int Int_8;

	// Token: 0x040061B4 RID: 25012
	[NonSerialized]
	public int Int_9;

	// Token: 0x040061B5 RID: 25013
	[NonSerialized]
	public const int Int_10 = 1000;

	// Token: 0x040061B6 RID: 25014
	[NonSerialized]
	public const int Int_11 = 4;

	// Token: 0x040061B7 RID: 25015
	[NonSerialized]
	public object Object_1 = new object();

	// Token: 0x040061B8 RID: 25016
	[NonSerialized]
	public int Int_12;

	// Token: 0x040061B9 RID: 25017
	[NonSerialized]
	public Dictionary<ushort, GClass1477.Class945> Dictionary_0;

	// Token: 0x040061BA RID: 25018
	[NonSerialized]
	public Dictionary<ushort, ushort> Dictionary_1;

	// Token: 0x040061BB RID: 25019
	[NonSerialized]
	public Class941 Class941_0;

	// Token: 0x040061BC RID: 25020
	[NonSerialized]
	public int Int_13;

	// Token: 0x040061BD RID: 25021
	[NonSerialized]
	public int Int_14;

	// Token: 0x040061BE RID: 25022
	[NonSerialized]
	public int Int_15;

	// Token: 0x040061BF RID: 25023
	[NonSerialized]
	public int Int_16;

	// Token: 0x040061C0 RID: 25024
	[NonSerialized]
	public long Long_1;

	// Token: 0x040061C1 RID: 25025
	[NonSerialized]
	public byte Byte_0_1;

	// Token: 0x040061C2 RID: 25026
	[NonSerialized]
	public ConnectionState ConnectionState_0;

	// Token: 0x040061C3 RID: 25027
	[NonSerialized]
	public Class941 Class941_1;

	// Token: 0x040061C4 RID: 25028
	[NonSerialized]
	public const int Int_17 = 300;

	// Token: 0x040061C5 RID: 25029
	[NonSerialized]
	public int Int_18;

	// Token: 0x040061C6 RID: 25030
	[NonSerialized]
	public Class941 Class941_2;

	// Token: 0x040061C7 RID: 25031
	[NonSerialized]
	public Class941 Class941_3;

	// Token: 0x040061C8 RID: 25032
	[NonSerialized]
	public Class941 Class941_4;

	// Token: 0x040061C9 RID: 25033
	[NonSerialized]
	public Class941 Class941_5;

	// Token: 0x040061CA RID: 25034
	public readonly IPEndPoint EndPoint;

	// Token: 0x040061CB RID: 25035
	public readonly GClass1476 NetManager;

	// Token: 0x040061CC RID: 25036
	public readonly int Id;

	// Token: 0x040061CD RID: 25037
	public object Tag;

	// Token: 0x040061CE RID: 25038
	public readonly GClass1478 Statistics;

	// Token: 0x020027E6 RID: 10214
	public class Class945
	{
		// Token: 0x0400E6F0 RID: 59120
		public Class941[] Fragments;

		// Token: 0x0400E6F1 RID: 59121
		public int ReceivedCount;

		// Token: 0x0400E6F2 RID: 59122
		public int TotalSize;

		// Token: 0x0400E6F3 RID: 59123
		public byte ChannelId;
	}
}
