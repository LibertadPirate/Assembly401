using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E12 RID: 3602
public class GClass1476 : IEnumerable<GClass1477>, IEnumerable
{
	// Token: 0x17000F84 RID: 3972
	// (get) Token: 0x06006F43 RID: 28483 RVA: 0x001C2356 File Offset: 0x001C0556
	public bool IsRunning
	{
		get
		{
			return this.Class946_0.IsRunning;
		}
	}

	// Token: 0x17000F85 RID: 3973
	// (get) Token: 0x06006F44 RID: 28484 RVA: 0x001C2365 File Offset: 0x001C0565
	public int LocalPort
	{
		get
		{
			return this.Class946_0.LocalPort;
		}
	}

	// Token: 0x17000F86 RID: 3974
	// (get) Token: 0x06006F45 RID: 28485 RVA: 0x001C2372 File Offset: 0x001C0572
	public GClass1477 FirstPeer
	{
		get
		{
			return this.Gclass1477_0;
		}
	}

	// Token: 0x17000F87 RID: 3975
	// (get) Token: 0x06006F46 RID: 28486 RVA: 0x001C237C File Offset: 0x001C057C
	// (set) Token: 0x06006F47 RID: 28487 RVA: 0x001C2384 File Offset: 0x001C0584
	public byte ChannelsCount
	{
		get
		{
			return this.Byte_0;
		}
		set
		{
			if (value < 1 || value > 64)
			{
				throw new ArgumentException("Channels count must be between 1 and 64");
			}
			this.Byte_0 = value;
		}
	}

	// Token: 0x17000F88 RID: 3976
	// (get) Token: 0x06006F48 RID: 28488 RVA: 0x001C23A1 File Offset: 0x001C05A1
	public List<GClass1477> ConnectedPeerList
	{
		get
		{
			this.GetPeersNonAlloc(this.List_0, ConnectionState.Connected);
			return this.List_0;
		}
	}

	// Token: 0x06006F49 RID: 28489 RVA: 0x001C23B6 File Offset: 0x001C05B6
	public GClass1477 GetPeerById(int id)
	{
		return this.Gclass1477_1[id];
	}

	// Token: 0x17000F89 RID: 3977
	// (get) Token: 0x06006F4A RID: 28490 RVA: 0x001C23C0 File Offset: 0x001C05C0
	public int ConnectedPeersCount
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17000F8A RID: 3978
	// (get) Token: 0x06006F4B RID: 28491 RVA: 0x001C23CA File Offset: 0x001C05CA
	public int ExtraPacketSizeForLayer
	{
		get
		{
			if (this.Gclass1488_0 == null)
			{
				return 0;
			}
			return this.Gclass1488_0.ExtraPacketSizeForLayer;
		}
	}

	// Token: 0x06006F4C RID: 28492 RVA: 0x001C23E1 File Offset: 0x001C05E1
	public bool method_0(IPEndPoint endPoint, out GClass1477 peer)
	{
		this.ReaderWriterLockSlim_0.EnterReadLock();
		bool result = this.Dictionary_0.TryGetValue(endPoint, out peer);
		this.ReaderWriterLockSlim_0.ExitReadLock();
		return result;
	}

	// Token: 0x06006F4D RID: 28493 RVA: 0x0044588C File Offset: 0x00443A8C
	public void method_1(GClass1477 peer)
	{
		this.ReaderWriterLockSlim_0.EnterWriteLock();
		if (this.Gclass1477_0 != null)
		{
			peer.Gclass1477_0 = this.Gclass1477_0;
			this.Gclass1477_0.Gclass1477_1 = peer;
		}
		this.Gclass1477_0 = peer;
		this.Dictionary_0.Add(peer.EndPoint, peer);
		if (peer.Id >= this.Gclass1477_1.Length)
		{
			int num = this.Gclass1477_1.Length * 2;
			while (peer.Id >= num)
			{
				num *= 2;
			}
			Array.Resize<GClass1477>(ref this.Gclass1477_1, num);
		}
		this.Gclass1477_1[peer.Id] = peer;
		this.ReaderWriterLockSlim_0.ExitWriteLock();
	}

	// Token: 0x06006F4E RID: 28494 RVA: 0x001C2406 File Offset: 0x001C0606
	public void method_2(GClass1477 peer)
	{
		this.ReaderWriterLockSlim_0.EnterWriteLock();
		this.method_3(peer);
		this.ReaderWriterLockSlim_0.ExitWriteLock();
	}

	// Token: 0x06006F4F RID: 28495 RVA: 0x00445938 File Offset: 0x00443B38
	public void method_3(GClass1477 peer)
	{
		if (!this.Dictionary_0.Remove(peer.EndPoint))
		{
			return;
		}
		if (peer == this.Gclass1477_0)
		{
			this.Gclass1477_0 = peer.Gclass1477_0;
		}
		if (peer.Gclass1477_1 != null)
		{
			peer.Gclass1477_1.Gclass1477_0 = peer.Gclass1477_0;
		}
		if (peer.Gclass1477_0 != null)
		{
			peer.Gclass1477_0.Gclass1477_1 = peer.Gclass1477_1;
		}
		peer.Gclass1477_1 = null;
		this.Gclass1477_1[peer.Id] = null;
		Queue<int> queue_ = this.Queue_1;
		lock (queue_)
		{
			this.Queue_1.Enqueue(peer.Id);
		}
	}

	// Token: 0x06006F50 RID: 28496 RVA: 0x00445A04 File Offset: 0x00443C04
	public GClass1476(IOnNetworkEvent listener, GClass1488 extraPacketLayer = null)
	{
		this.Class946_0 = new Class946(this);
		this.IOnNetworkEvent = listener;
		this.Ginterface139_0 = (listener as GInterface139);
		this.Ginterface140_0 = (listener as GInterface140);
		this.Queue_0 = new Queue<Class939>();
		this.Class944_0 = new Class944();
		this.NatPunchModule = new GClass1473(this.Class946_0);
		this.Statistics = new GClass1478();
		this.List_0 = new List<GClass1477>();
		this.Dictionary_0 = new Dictionary<IPEndPoint, GClass1477>(new GClass1476.Class940());
		this.Dictionary_1 = new Dictionary<IPEndPoint, GClass1470>(new GClass1476.Class940());
		this.Dictionary_2 = new Dictionary<IPEndPoint, Class983>(new GClass1476.Class940());
		this.ReaderWriterLockSlim_0 = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);
		this.Queue_1 = new Queue<int>();
		this.Gclass1477_1 = new GClass1477[32];
		this.Gclass1488_0 = extraPacketLayer;
	}

	// Token: 0x06006F51 RID: 28497 RVA: 0x00445B48 File Offset: 0x00443D48
	public void method_4(GClass1477 fromPeer, int latency)
	{
		this.method_11(Class939.EType.ConnectionLatencyUpdated, fromPeer, null, SocketError.Success, latency, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, null);
	}

	// Token: 0x06006F52 RID: 28498 RVA: 0x00445B68 File Offset: 0x00443D68
	public void method_5(GClass1477 fromPeer, object userData)
	{
		if (this.Ginterface139_0 != null)
		{
			this.method_11(Class939.EType.MessageDelivered, fromPeer, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, userData);
		}
	}

	// Token: 0x06006F53 RID: 28499 RVA: 0x001C2425 File Offset: 0x001C0625
	public int method_6(Class941 packet, IPEndPoint remoteEndPoint)
	{
		int result = this.method_8(packet.RawData, 0, packet.Size, remoteEndPoint);
		this.Class944_0.Recycle(packet);
		return result;
	}

	// Token: 0x06006F54 RID: 28500 RVA: 0x001C2447 File Offset: 0x001C0647
	public int method_7(Class941 packet, IPEndPoint remoteEndPoint)
	{
		return this.method_8(packet.RawData, 0, packet.Size, remoteEndPoint);
	}

	// Token: 0x06006F55 RID: 28501 RVA: 0x00445B90 File Offset: 0x00443D90
	public int method_8(byte[] message, int start, int length, IPEndPoint remoteEndPoint)
	{
		if (!this.Class946_0.IsRunning)
		{
			return 0;
		}
		SocketError socketError = SocketError.Success;
		int num;
		if (this.Gclass1488_0 != null)
		{
			Class941 packet = this.Class944_0.GetPacket(length + this.Gclass1488_0.ExtraPacketSizeForLayer);
			Buffer.BlockCopy(message, start, packet.RawData, 0, length);
			int offset = 0;
			this.Gclass1488_0.ProcessOutBoundPacket(remoteEndPoint, ref packet.RawData, ref offset, ref length);
			num = this.Class946_0.SendTo(packet.RawData, offset, length, remoteEndPoint, ref socketError);
			this.Class944_0.Recycle(packet);
		}
		else
		{
			num = this.Class946_0.SendTo(message, start, length, remoteEndPoint, ref socketError);
		}
		if (socketError == SocketError.MessageSize)
		{
			return -1;
		}
		if (socketError == SocketError.NetworkUnreachable || socketError == SocketError.HostUnreachable)
		{
			GClass1477 peer;
			if (this.DisconnectOnUnreachable && this.method_0(remoteEndPoint, out peer))
			{
				this.method_9(peer, (socketError == SocketError.HostUnreachable) ? DisconnectReason.HostUnreachable : DisconnectReason.NetworkUnreachable, socketError, null);
			}
			this.method_11(Class939.EType.Error, null, remoteEndPoint, socketError, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, null);
			return -1;
		}
		if (num <= 0)
		{
			return 0;
		}
		if (this.EnableStatistics)
		{
			this.Statistics.IncrementPacketsSent();
			this.Statistics.AddBytesSent((long)length);
		}
		return num;
	}

	// Token: 0x06006F56 RID: 28502 RVA: 0x00445CB0 File Offset: 0x00443EB0
	public void method_9(GClass1477 peer, DisconnectReason reason, SocketError socketErrorCode, Class941 eventData)
	{
		this.method_10(peer, reason, socketErrorCode, true, null, 0, 0, eventData);
	}

	// Token: 0x06006F57 RID: 28503 RVA: 0x00445CCC File Offset: 0x00443ECC
	public void method_10(GClass1477 peer, DisconnectReason reason, SocketError socketErrorCode, bool force, byte[] data, int start, int count, Class941 eventData)
	{
		ShutdownResult shutdownResult = peer.method_8(data, start, count, force);
		if (shutdownResult == ShutdownResult.None)
		{
			return;
		}
		if (shutdownResult == ShutdownResult.WasConnected)
		{
			Interlocked.Decrement(ref this.Int_0);
		}
		Thread.MemoryBarrier();
		this.method_11(Class939.EType.Disconnect, peer, null, socketErrorCode, 0, reason, null, DeliveryMethod.Unreliable, eventData, null);
	}

	// Token: 0x06006F58 RID: 28504 RVA: 0x00445D14 File Offset: 0x00443F14
	public void method_11(Class939.EType type, GClass1477 peer = null, IPEndPoint remoteEndPoint = null, SocketError errorCode = SocketError.Success, int latency = 0, DisconnectReason disconnectReason = DisconnectReason.ConnectionFailed, GClass1470 connectionRequest = null, DeliveryMethod deliveryMethod = DeliveryMethod.Unreliable, Class941 readerSource = null, object userData = null)
	{
		bool flag = this.UnsyncedEvents;
		if (type == Class939.EType.Connect)
		{
			Interlocked.Increment(ref this.Int_0);
		}
		else if (type == Class939.EType.MessageDelivered)
		{
			flag = this.UnsyncedDeliveryEvent;
		}
		object object_ = this.Object_0;
		Class939 @class;
		lock (object_)
		{
			@class = this.Class939_0;
			if (@class == null)
			{
				@class = new Class939(this);
			}
			else
			{
				this.Class939_0 = @class.Next;
			}
		}
		@class.Type = type;
		@class.DataReader.method_0(readerSource, (readerSource == null) ? 0 : readerSource.GetHeaderSize());
		@class.Peer = peer;
		@class.RemoteEndPoint = remoteEndPoint;
		@class.Latency = latency;
		@class.ErrorCode = errorCode;
		@class.DisconnectReason = disconnectReason;
		@class.ConnectionRequest = connectionRequest;
		@class.DeliveryMethod = deliveryMethod;
		@class.UserData = userData;
		if (!flag && !this.Bool_0)
		{
			Queue<Class939> queue_ = this.Queue_0;
			lock (queue_)
			{
				this.Queue_0.Enqueue(@class);
			}
			return;
		}
		this.method_12(@class);
	}

	// Token: 0x06006F59 RID: 28505 RVA: 0x00445E3C File Offset: 0x0044403C
	public void method_12(Class939 evt)
	{
		bool isNull = evt.DataReader.IsNull;
		switch (evt.Type)
		{
		case Class939.EType.Connect:
			this.IOnNetworkEvent.OnPeerConnected(evt.Peer);
			break;
		case Class939.EType.Disconnect:
		{
			DisconnectionInfoStruct disconnectInfo = new DisconnectionInfoStruct
			{
				Reason = evt.DisconnectReason,
				AdditionalData = evt.DataReader,
				SocketErrorCode = evt.ErrorCode
			};
			this.IOnNetworkEvent.OnPeerDisconnected(evt.Peer, disconnectInfo);
			break;
		}
		case Class939.EType.Receive:
			this.IOnNetworkEvent.OnNetworkReceive(evt.Peer, evt.DataReader, evt.DeliveryMethod);
			break;
		case Class939.EType.ReceiveUnconnected:
			this.IOnNetworkEvent.OnNetworkReceiveUnconnected(evt.RemoteEndPoint, evt.DataReader, UnconnectedMessageType.BasicMessage);
			break;
		case Class939.EType.Error:
			this.IOnNetworkEvent.OnNetworkError(evt.RemoteEndPoint, evt.ErrorCode);
			break;
		case Class939.EType.ConnectionLatencyUpdated:
			this.IOnNetworkEvent.OnNetworkLatencyUpdate(evt.Peer, evt.Latency);
			break;
		case Class939.EType.Broadcast:
			this.IOnNetworkEvent.OnNetworkReceiveUnconnected(evt.RemoteEndPoint, evt.DataReader, UnconnectedMessageType.Broadcast);
			break;
		case Class939.EType.ConnectionRequest:
			this.IOnNetworkEvent.OnConnectionRequest(evt.ConnectionRequest);
			break;
		case Class939.EType.MessageDelivered:
			this.Ginterface139_0.OnMessageDelivered(evt.Peer, evt.UserData);
			break;
		}
		if (isNull)
		{
			this.method_13(evt);
			return;
		}
		if (this.AutoRecycle)
		{
			evt.DataReader.method_1();
		}
	}

	// Token: 0x06006F5A RID: 28506 RVA: 0x00445FBC File Offset: 0x004441BC
	public void method_13(Class939 evt)
	{
		evt.Peer = null;
		evt.ErrorCode = SocketError.Success;
		evt.RemoteEndPoint = null;
		evt.ConnectionRequest = null;
		object object_ = this.Object_0;
		lock (object_)
		{
			evt.Next = this.Class939_0;
			this.Class939_0 = evt;
		}
	}

	// Token: 0x06006F5B RID: 28507 RVA: 0x00446028 File Offset: 0x00444228
	public void method_14()
	{
		List<GClass1477> list = new List<GClass1477>();
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (this.Class946_0.IsRunning)
		{
			int num = (int)stopwatch.ElapsedMilliseconds;
			num = ((num <= 0) ? 1 : num);
			stopwatch.Reset();
			stopwatch.Start();
			for (GClass1477 gclass1477_ = this.Gclass1477_0; gclass1477_ != null; gclass1477_ = gclass1477_.Gclass1477_0)
			{
				if (gclass1477_.ConnectionState == ConnectionState.Disconnected && gclass1477_.TimeSinceLastPacket > this.DisconnectTimeout)
				{
					list.Add(gclass1477_);
				}
				else
				{
					gclass1477_.Update(num);
				}
			}
			if (list.Count > 0)
			{
				this.ReaderWriterLockSlim_0.EnterWriteLock();
				for (int i = 0; i < list.Count; i++)
				{
					this.method_3(list[i]);
				}
				this.ReaderWriterLockSlim_0.ExitWriteLock();
				list.Clear();
			}
			this.method_16(num);
			int num2 = this.UpdateTime - (int)stopwatch.ElapsedMilliseconds;
			if (num2 > 0)
			{
				this.AutoResetEvent_0.WaitOne(num2);
			}
		}
		stopwatch.Stop();
	}

	// Token: 0x06006F5C RID: 28508 RVA: 0x001C245D File Offset: 0x001C065D
	[Conditional("DEBUG")]
	public void method_15()
	{
	}

	// Token: 0x06006F5D RID: 28509 RVA: 0x00446138 File Offset: 0x00444338
	public void method_16(int elapsedMilliseconds)
	{
		List<IPEndPoint> list = null;
		foreach (KeyValuePair<IPEndPoint, Class983> keyValuePair in this.Dictionary_2)
		{
			keyValuePair.Value.Send(this.Class946_0, elapsedMilliseconds);
			if (keyValuePair.Value.NeedToKill)
			{
				if (list == null)
				{
					list = new List<IPEndPoint>();
				}
				list.Add(keyValuePair.Key);
			}
		}
		if (list != null)
		{
			foreach (IPEndPoint key in list)
			{
				this.Dictionary_2.Remove(key);
			}
		}
	}

	// Token: 0x06006F5E RID: 28510 RVA: 0x00446208 File Offset: 0x00444408
	public void ManualUpdate(int elapsedMilliseconds)
	{
		if (!this.Bool_0)
		{
			return;
		}
		for (GClass1477 gclass1477_ = this.Gclass1477_0; gclass1477_ != null; gclass1477_ = gclass1477_.Gclass1477_0)
		{
			if (gclass1477_.ConnectionState == ConnectionState.Disconnected && gclass1477_.TimeSinceLastPacket > this.DisconnectTimeout)
			{
				this.method_3(gclass1477_);
			}
			else
			{
				gclass1477_.Update(elapsedMilliseconds);
			}
		}
		this.method_16(elapsedMilliseconds);
	}

	// Token: 0x06006F5F RID: 28511 RVA: 0x001C245F File Offset: 0x001C065F
	public void ManualReceive()
	{
		if (!this.Bool_0)
		{
			return;
		}
		this.Class946_0.ManualReceive();
	}

	// Token: 0x06006F60 RID: 28512 RVA: 0x00446264 File Offset: 0x00444464
	public void method_17(Class941 packet, SocketError errorCode, IPEndPoint remoteEndPoint)
	{
		if (errorCode != SocketError.Success)
		{
			this.method_11(Class939.EType.Error, null, null, errorCode, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, null);
			GClass1475.smethod_5("[NM] Receive error: {0}", new object[]
			{
				errorCode
			});
			return;
		}
		try
		{
			this.method_21(packet, remoteEndPoint);
		}
		catch (Exception ex)
		{
			string str = "[NM] SocketReceiveThread error: ";
			Exception ex2 = ex;
			GClass1475.smethod_5(str + ((ex2 != null) ? ex2.ToString() : null), Array.Empty<object>());
		}
	}

	// Token: 0x06006F61 RID: 28513 RVA: 0x004462E0 File Offset: 0x004444E0
	public GClass1477 method_18(GClass1470 request, byte[] rejectData, int start, int length)
	{
		GClass1477 gclass = null;
		if (request.ConnectionRequestResult_0 == ConnectionRequestResult.RejectForce)
		{
			if (rejectData != null && length > 0)
			{
				Class941 withProperty = this.Class944_0.GetWithProperty(PacketProperty.Disconnect, length);
				withProperty.ConnectionNumber = request.Byte_0;
				GClass1481.GetBytes(withProperty.RawData, 1, request.Long_0);
				if (withProperty.Size >= GClass1474.Int_2[0])
				{
					GClass1475.smethod_5("[Peer] Disconnect additional data size more than MTU!", Array.Empty<object>());
				}
				else
				{
					Buffer.BlockCopy(rejectData, start, withProperty.RawData, 9, length);
				}
				this.method_6(withProperty, request.RemoteEndPoint);
			}
		}
		else
		{
			this.ReaderWriterLockSlim_0.EnterUpgradeableReadLock();
			if (this.Dictionary_0.TryGetValue(request.RemoteEndPoint, out gclass))
			{
				this.ReaderWriterLockSlim_0.ExitUpgradeableReadLock();
			}
			else if (request.ConnectionRequestResult_0 == ConnectionRequestResult.Reject)
			{
				gclass = new GClass1477(this, request.RemoteEndPoint, this.method_19());
				gclass.method_3(request.Long_0, request.Byte_0, rejectData, start, length);
				this.method_1(gclass);
				this.ReaderWriterLockSlim_0.ExitUpgradeableReadLock();
			}
			else
			{
				gclass = new GClass1477(this, request.RemoteEndPoint, this.method_19(), request.Long_0, request.Byte_0);
				this.method_1(gclass);
				this.ReaderWriterLockSlim_0.ExitUpgradeableReadLock();
				this.method_11(Class939.EType.Connect, gclass, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, null);
			}
		}
		Dictionary<IPEndPoint, GClass1470> dictionary_ = this.Dictionary_1;
		lock (dictionary_)
		{
			this.Dictionary_1.Remove(request.RemoteEndPoint);
		}
		return gclass;
	}

	// Token: 0x06006F62 RID: 28514 RVA: 0x00446470 File Offset: 0x00444670
	public int method_19()
	{
		Queue<int> queue_ = this.Queue_1;
		int num2;
		lock (queue_)
		{
			int num;
			if (this.Queue_1.Count != 0)
			{
				num = this.Queue_1.Dequeue();
			}
			else
			{
				num2 = this.Int_1;
				this.Int_1 = num2 + 1;
				num = num2;
			}
			num2 = num;
		}
		return num2;
	}

	// Token: 0x06006F63 RID: 28515 RVA: 0x004464D8 File Offset: 0x004446D8
	public void method_20(IPEndPoint remoteEndPoint, GClass1477 netPeer, Class942 connRequest)
	{
		byte connectionNumber = connRequest.ConnectionNumber;
		if (netPeer != null)
		{
			ConnectRequestResult connectRequestResult = netPeer.method_13(connRequest);
			switch (connectRequestResult)
			{
			case ConnectRequestResult.P2PLose:
				this.method_9(netPeer, DisconnectReason.PeerToPeerConnection, SocketError.Success, null);
				this.method_2(netPeer);
				break;
			case ConnectRequestResult.Reconnection:
				this.method_9(netPeer, DisconnectReason.Reconnect, SocketError.Success, null);
				this.method_2(netPeer);
				break;
			case ConnectRequestResult.NewConnection:
				this.method_2(netPeer);
				break;
			default:
				return;
			}
			if (connectRequestResult != ConnectRequestResult.P2PLose)
			{
				connectionNumber = (netPeer.Byte_0 + 1) % 4;
			}
		}
		Dictionary<IPEndPoint, GClass1470> dictionary_ = this.Dictionary_1;
		GClass1470 gclass;
		lock (dictionary_)
		{
			if (this.Dictionary_1.TryGetValue(remoteEndPoint, out gclass))
			{
				gclass.method_1(connRequest);
				return;
			}
			gclass = new GClass1470(connRequest.ConnectionTime, connectionNumber, connRequest.Data, remoteEndPoint, this);
			this.Dictionary_1.Add(remoteEndPoint, gclass);
		}
		this.method_11(Class939.EType.ConnectionRequest, null, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, gclass, DeliveryMethod.Unreliable, null, null);
	}

	// Token: 0x06006F64 RID: 28516 RVA: 0x004465C8 File Offset: 0x004447C8
	public void method_21(Class941 packet, IPEndPoint remoteEndPoint)
	{
		if (this.EnableStatistics)
		{
			this.Statistics.IncrementPacketsReceived();
			this.Statistics.AddBytesReceived((long)packet.Size);
		}
		Class983 @class;
		if (this.Dictionary_2.Count > 0 && this.Dictionary_2.TryGetValue(remoteEndPoint, out @class))
		{
			if (packet.Size < 48)
			{
				return;
			}
			byte[] array = new byte[packet.Size];
			Buffer.BlockCopy(packet.RawData, 0, array, 0, packet.Size);
			GClass1487 gclass = GClass1487.FromServerResponse(array, DateTime.UtcNow);
			try
			{
				gclass.method_1();
			}
			catch (InvalidOperationException)
			{
				gclass = null;
			}
			if (gclass != null)
			{
				this.Dictionary_2.Remove(remoteEndPoint);
				if (this.Ginterface140_0 != null)
				{
					this.Ginterface140_0.OnNtpResponse(gclass);
				}
			}
			return;
		}
		else
		{
			if (this.Gclass1488_0 != null)
			{
				int num = 0;
				this.Gclass1488_0.ProcessInboundPacket(remoteEndPoint, ref packet.RawData, ref num, ref packet.Size);
				if (packet.Size == 0)
				{
					return;
				}
			}
			if (!packet.Verify())
			{
				GClass1475.smethod_5("[NM] DataReceived: bad!", Array.Empty<object>());
				this.Class944_0.Recycle(packet);
				return;
			}
			PacketProperty property = packet.Property;
			if (property <= PacketProperty.UnconnectedMessage)
			{
				if (property != PacketProperty.ConnectRequest)
				{
					if (property == PacketProperty.UnconnectedMessage)
					{
						if (!this.UnconnectedMessagesEnabled)
						{
							return;
						}
						this.method_11(Class939.EType.ReceiveUnconnected, null, remoteEndPoint, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, packet, null);
						return;
					}
				}
				else if (Class942.GetProtocolId(packet) != 11)
				{
					this.method_6(this.Class944_0.GetWithProperty(PacketProperty.InvalidProtocol), remoteEndPoint);
					return;
				}
			}
			else if (property != PacketProperty.Broadcast)
			{
				if (property == PacketProperty.NatMessage)
				{
					if (this.NatPunchEnabled)
					{
						this.NatPunchModule.method_0(remoteEndPoint, packet);
					}
					return;
				}
			}
			else
			{
				if (!this.BroadcastReceiveEnabled)
				{
					return;
				}
				this.method_11(Class939.EType.Broadcast, null, remoteEndPoint, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, packet, null);
				return;
			}
			this.ReaderWriterLockSlim_0.EnterReadLock();
			GClass1477 gclass2;
			bool flag = this.Dictionary_0.TryGetValue(remoteEndPoint, out gclass2);
			this.ReaderWriterLockSlim_0.ExitReadLock();
			property = packet.Property;
			switch (property)
			{
			case PacketProperty.ConnectRequest:
			{
				Class942 class2 = Class942.FromData(packet);
				if (class2 != null)
				{
					this.method_20(remoteEndPoint, gclass2, class2);
					return;
				}
				break;
			}
			case PacketProperty.ConnectAccept:
			{
				if (!flag)
				{
					return;
				}
				Class943 class3 = Class943.FromData(packet);
				if (class3 != null && gclass2.method_4(class3))
				{
					this.method_11(Class939.EType.Connect, gclass2, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, null);
					return;
				}
				break;
			}
			case PacketProperty.Disconnect:
				if (flag)
				{
					DisconnectResult disconnectResult = gclass2.method_6(packet);
					if (disconnectResult == DisconnectResult.None)
					{
						this.Class944_0.Recycle(packet);
						return;
					}
					this.method_9(gclass2, (disconnectResult == DisconnectResult.Disconnect) ? DisconnectReason.RemoteConnectionClose : DisconnectReason.ConnectionRejected, SocketError.Success, packet);
				}
				else
				{
					this.Class944_0.Recycle(packet);
				}
				this.method_6(this.Class944_0.GetWithProperty(PacketProperty.ShutdownOk), remoteEndPoint);
				return;
			default:
				if (property != PacketProperty.PeerNotFound)
				{
					if (property != PacketProperty.InvalidProtocol)
					{
						if (flag)
						{
							gclass2.method_14(packet);
							return;
						}
						this.method_6(this.Class944_0.GetWithProperty(PacketProperty.PeerNotFound), remoteEndPoint);
					}
					else if (flag && gclass2.ConnectionState == ConnectionState.Outgoing)
					{
						this.method_9(gclass2, DisconnectReason.InvalidProtocol, SocketError.Success, null);
						return;
					}
				}
				else if (flag)
				{
					if (gclass2.ConnectionState != ConnectionState.Connected)
					{
						return;
					}
					if (packet.Size == 1)
					{
						Class941 withProperty = this.Class944_0.GetWithProperty(PacketProperty.PeerNotFound, 9);
						withProperty.RawData[1] = 0;
						GClass1481.GetBytes(withProperty.RawData, 2, gclass2.Int64_0);
						this.method_6(withProperty, remoteEndPoint);
						return;
					}
					if (packet.Size == 10 && packet.RawData[1] == 1 && BitConverter.ToInt64(packet.RawData, 2) == gclass2.Int64_0)
					{
						this.method_9(gclass2, DisconnectReason.RemoteConnectionClose, SocketError.Success, null);
						return;
					}
				}
				else if (packet.Size == 10 && packet.RawData[1] == 0)
				{
					packet.RawData[1] = 1;
					this.method_6(packet, remoteEndPoint);
					return;
				}
				break;
			}
			return;
		}
	}

	// Token: 0x06006F65 RID: 28517 RVA: 0x00446958 File Offset: 0x00444B58
	public void method_22(Class941 packet, DeliveryMethod method, int headerSize, GClass1477 fromPeer)
	{
		object object_ = this.Object_0;
		Class939 @class;
		lock (object_)
		{
			@class = this.Class939_0;
			if (@class == null)
			{
				@class = new Class939(this);
			}
			else
			{
				this.Class939_0 = @class.Next;
			}
		}
		@class.Type = Class939.EType.Receive;
		@class.DataReader.method_0(packet, headerSize);
		@class.Peer = fromPeer;
		@class.DeliveryMethod = method;
		if (!this.UnsyncedEvents && !this.UnsyncedReceiveEvent && !this.Bool_0)
		{
			Queue<Class939> queue_ = this.Queue_0;
			lock (queue_)
			{
				this.Queue_0.Enqueue(@class);
			}
			return;
		}
		this.method_12(@class);
	}

	// Token: 0x06006F66 RID: 28518 RVA: 0x001C2475 File Offset: 0x001C0675
	public void SendToAll(GClass1484 writer, DeliveryMethod options)
	{
		this.SendToAll(writer.Data, 0, writer.Length, options);
	}

	// Token: 0x06006F67 RID: 28519 RVA: 0x001C248B File Offset: 0x001C068B
	public void SendToAll(byte[] data, DeliveryMethod options)
	{
		this.SendToAll(data, 0, data.Length, options);
	}

	// Token: 0x06006F68 RID: 28520 RVA: 0x001C2499 File Offset: 0x001C0699
	public void SendToAll(byte[] data, int start, int length, DeliveryMethod options)
	{
		this.SendToAll(data, start, length, 0, options);
	}

	// Token: 0x06006F69 RID: 28521 RVA: 0x001C24A7 File Offset: 0x001C06A7
	public void SendToAll(GClass1484 writer, byte channelNumber, DeliveryMethod options)
	{
		this.SendToAll(writer.Data, 0, writer.Length, channelNumber, options);
	}

	// Token: 0x06006F6A RID: 28522 RVA: 0x001C24BE File Offset: 0x001C06BE
	public void SendToAll(byte[] data, byte channelNumber, DeliveryMethod options)
	{
		this.SendToAll(data, 0, data.Length, channelNumber, options);
	}

	// Token: 0x06006F6B RID: 28523 RVA: 0x00446A2C File Offset: 0x00444C2C
	public void SendToAll(byte[] data, int start, int length, byte channelNumber, DeliveryMethod options)
	{
		try
		{
			this.ReaderWriterLockSlim_0.EnterReadLock();
			for (GClass1477 gclass1477_ = this.Gclass1477_0; gclass1477_ != null; gclass1477_ = gclass1477_.Gclass1477_0)
			{
				gclass1477_.Send(data, start, length, channelNumber, options);
			}
		}
		finally
		{
			this.ReaderWriterLockSlim_0.ExitReadLock();
		}
	}

	// Token: 0x06006F6C RID: 28524 RVA: 0x001C24CD File Offset: 0x001C06CD
	public void SendToAll(GClass1484 writer, DeliveryMethod options, GClass1477 excludePeer)
	{
		this.SendToAll(writer.Data, 0, writer.Length, 0, options, excludePeer);
	}

	// Token: 0x06006F6D RID: 28525 RVA: 0x001C24E5 File Offset: 0x001C06E5
	public void SendToAll(byte[] data, DeliveryMethod options, GClass1477 excludePeer)
	{
		this.SendToAll(data, 0, data.Length, 0, options, excludePeer);
	}

	// Token: 0x06006F6E RID: 28526 RVA: 0x001C24F5 File Offset: 0x001C06F5
	public void SendToAll(byte[] data, int start, int length, DeliveryMethod options, GClass1477 excludePeer)
	{
		this.SendToAll(data, start, length, 0, options, excludePeer);
	}

	// Token: 0x06006F6F RID: 28527 RVA: 0x001C2505 File Offset: 0x001C0705
	public void SendToAll(GClass1484 writer, byte channelNumber, DeliveryMethod options, GClass1477 excludePeer)
	{
		this.SendToAll(writer.Data, 0, writer.Length, channelNumber, options, excludePeer);
	}

	// Token: 0x06006F70 RID: 28528 RVA: 0x001C251E File Offset: 0x001C071E
	public void SendToAll(byte[] data, byte channelNumber, DeliveryMethod options, GClass1477 excludePeer)
	{
		this.SendToAll(data, 0, data.Length, channelNumber, options, excludePeer);
	}

	// Token: 0x06006F71 RID: 28529 RVA: 0x00446A88 File Offset: 0x00444C88
	public void SendToAll(byte[] data, int start, int length, byte channelNumber, DeliveryMethod options, GClass1477 excludePeer)
	{
		try
		{
			this.ReaderWriterLockSlim_0.EnterReadLock();
			for (GClass1477 gclass1477_ = this.Gclass1477_0; gclass1477_ != null; gclass1477_ = gclass1477_.Gclass1477_0)
			{
				if (gclass1477_ != excludePeer)
				{
					gclass1477_.Send(data, start, length, channelNumber, options);
				}
			}
		}
		finally
		{
			this.ReaderWriterLockSlim_0.ExitReadLock();
		}
	}

	// Token: 0x06006F72 RID: 28530 RVA: 0x001C252F File Offset: 0x001C072F
	public bool Start()
	{
		return this.Start(0);
	}

	// Token: 0x06006F73 RID: 28531 RVA: 0x00446AE8 File Offset: 0x00444CE8
	public bool Start(IPAddress addressIPv4, IPAddress addressIPv6, int port)
	{
		this.Bool_0 = false;
		if (!this.Class946_0.Bind(addressIPv4, addressIPv6, port, this.ReuseAddress, this.IPv6Enabled, false))
		{
			return false;
		}
		this.Thread_0 = new Thread(new ThreadStart(this.method_14))
		{
			Name = "LogicThread",
			IsBackground = true
		};
		this.Thread_0.Start();
		return true;
	}

	// Token: 0x06006F74 RID: 28532 RVA: 0x00446B50 File Offset: 0x00444D50
	public bool Start(string addressIPv4, string addressIPv6, int port)
	{
		IPAddress addressIPv7 = GClass1479.ResolveAddress(addressIPv4);
		IPAddress addressIPv8 = GClass1479.ResolveAddress(addressIPv6);
		return this.Start(addressIPv7, addressIPv8, port);
	}

	// Token: 0x06006F75 RID: 28533 RVA: 0x001C2538 File Offset: 0x001C0738
	public bool Start(int port)
	{
		return this.Start(IPAddress.Any, IPAddress.IPv6Any, port);
	}

	// Token: 0x06006F76 RID: 28534 RVA: 0x001C254B File Offset: 0x001C074B
	public bool StartInManualMode(IPAddress addressIPv4, IPAddress addressIPv6, int port)
	{
		this.Bool_0 = true;
		return this.Class946_0.Bind(addressIPv4, addressIPv6, port, this.ReuseAddress, this.IPv6Enabled, true);
	}

	// Token: 0x06006F77 RID: 28535 RVA: 0x00446B74 File Offset: 0x00444D74
	public bool StartInManualMode(string addressIPv4, string addressIPv6, int port)
	{
		IPAddress addressIPv7 = GClass1479.ResolveAddress(addressIPv4);
		IPAddress addressIPv8 = GClass1479.ResolveAddress(addressIPv6);
		return this.StartInManualMode(addressIPv7, addressIPv8, port);
	}

	// Token: 0x06006F78 RID: 28536 RVA: 0x001C2574 File Offset: 0x001C0774
	public bool StartInManualMode(int port)
	{
		return this.StartInManualMode(IPAddress.Any, IPAddress.IPv6Any, port);
	}

	// Token: 0x06006F79 RID: 28537 RVA: 0x001C2587 File Offset: 0x001C0787
	public bool SendUnconnectedMessage(byte[] message, IPEndPoint remoteEndPoint)
	{
		return this.SendUnconnectedMessage(message, 0, message.Length, remoteEndPoint);
	}

	// Token: 0x06006F7A RID: 28538 RVA: 0x001C2595 File Offset: 0x001C0795
	public bool SendUnconnectedMessage(GClass1484 writer, IPEndPoint remoteEndPoint)
	{
		return this.SendUnconnectedMessage(writer.Data, 0, writer.Length, remoteEndPoint);
	}

	// Token: 0x06006F7B RID: 28539 RVA: 0x00446B98 File Offset: 0x00444D98
	public bool SendUnconnectedMessage(byte[] message, int start, int length, IPEndPoint remoteEndPoint)
	{
		Class941 withData = this.Class944_0.GetWithData(PacketProperty.UnconnectedMessage, message, start, length);
		return this.method_6(withData, remoteEndPoint) > 0;
	}

	// Token: 0x06006F7C RID: 28540 RVA: 0x001C25AB File Offset: 0x001C07AB
	public bool SendBroadcast(GClass1484 writer, int port)
	{
		return this.SendBroadcast(writer.Data, 0, writer.Length, port);
	}

	// Token: 0x06006F7D RID: 28541 RVA: 0x001C25C1 File Offset: 0x001C07C1
	public bool SendBroadcast(byte[] data, int port)
	{
		return this.SendBroadcast(data, 0, data.Length, port);
	}

	// Token: 0x06006F7E RID: 28542 RVA: 0x00446BC4 File Offset: 0x00444DC4
	public bool SendBroadcast(byte[] data, int start, int length, int port)
	{
		Class941 @class;
		if (this.Gclass1488_0 != null)
		{
			int headerSize = Class941.GetHeaderSize(PacketProperty.Broadcast);
			@class = this.Class944_0.GetPacket(headerSize + length + this.Gclass1488_0.ExtraPacketSizeForLayer);
			@class.Property = PacketProperty.Broadcast;
			Buffer.BlockCopy(data, start, @class.RawData, headerSize, length);
			int num = 0;
			int num2 = length + headerSize;
			this.Gclass1488_0.ProcessOutBoundPacket(null, ref @class.RawData, ref num, ref num2);
		}
		else
		{
			@class = this.Class944_0.GetWithData(PacketProperty.Broadcast, data, start, length);
		}
		bool result = this.Class946_0.SendBroadcast(@class.RawData, 0, @class.Size, port);
		this.Class944_0.Recycle(@class);
		return result;
	}

	// Token: 0x06006F7F RID: 28543 RVA: 0x001C25CF File Offset: 0x001C07CF
	public void TriggerUpdate()
	{
		this.AutoResetEvent_0.Set();
	}

	// Token: 0x06006F80 RID: 28544 RVA: 0x00446C68 File Offset: 0x00444E68
	public void PollEvents()
	{
		if (this.UnsyncedEvents)
		{
			return;
		}
		Queue<Class939> queue_ = this.Queue_0;
		int count;
		lock (queue_)
		{
			count = this.Queue_0.Count;
		}
		for (int i = 0; i < count; i++)
		{
			queue_ = this.Queue_0;
			Class939 evt;
			lock (queue_)
			{
				evt = this.Queue_0.Dequeue();
			}
			this.method_12(evt);
		}
	}

	// Token: 0x06006F81 RID: 28545 RVA: 0x001C25DD File Offset: 0x001C07DD
	public GClass1477 Connect(string address, int port, string key)
	{
		return this.Connect(address, port, GClass1484.FromString(key));
	}

	// Token: 0x06006F82 RID: 28546 RVA: 0x00446D04 File Offset: 0x00444F04
	public GClass1477 Connect(string address, int port, GClass1484 connectionData)
	{
		IPEndPoint target;
		GClass1477 result;
		try
		{
			target = GClass1479.MakeEndPoint(address, port);
			goto IL_21;
		}
		catch
		{
			this.method_11(Class939.EType.Disconnect, null, null, SocketError.Success, 0, DisconnectReason.UnknownHost, null, DeliveryMethod.Unreliable, null, null);
			result = null;
		}
		return result;
		IL_21:
		return this.Connect(target, connectionData);
	}

	// Token: 0x06006F83 RID: 28547 RVA: 0x001C25ED File Offset: 0x001C07ED
	public GClass1477 Connect(IPEndPoint target, string key)
	{
		return this.Connect(target, GClass1484.FromString(key));
	}

	// Token: 0x06006F84 RID: 28548 RVA: 0x00446D4C File Offset: 0x00444F4C
	public GClass1477 Connect(IPEndPoint target, GClass1484 connectionData)
	{
		if (!this.Class946_0.IsRunning)
		{
			throw new InvalidOperationException("Client is not running");
		}
		byte connectNum = 0;
		Dictionary<IPEndPoint, GClass1470> dictionary_ = this.Dictionary_1;
		lock (dictionary_)
		{
			if (this.Dictionary_1.ContainsKey(target))
			{
				return null;
			}
		}
		this.ReaderWriterLockSlim_0.EnterUpgradeableReadLock();
		GClass1477 gclass;
		if (this.Dictionary_0.TryGetValue(target, out gclass))
		{
			ConnectionState connectionState = gclass.ConnectionState;
			if (connectionState != ConnectionState.Outgoing)
			{
				if (connectionState != ConnectionState.Connected)
				{
					connectNum = (gclass.Byte_0 + 1) % 4;
					this.method_2(gclass);
					goto IL_A0;
				}
			}
			this.ReaderWriterLockSlim_0.ExitUpgradeableReadLock();
			return gclass;
		}
		IL_A0:
		gclass = new GClass1477(this, target, this.method_19(), connectNum, connectionData);
		this.method_1(gclass);
		this.ReaderWriterLockSlim_0.ExitUpgradeableReadLock();
		return gclass;
	}

	// Token: 0x06006F85 RID: 28549 RVA: 0x001C25FC File Offset: 0x001C07FC
	public void Stop()
	{
		this.Stop(true);
	}

	// Token: 0x06006F86 RID: 28550 RVA: 0x00446E30 File Offset: 0x00445030
	public void Stop(bool sendDisconnectMessages)
	{
		if (!this.Class946_0.IsRunning)
		{
			return;
		}
		for (GClass1477 gclass1477_ = this.Gclass1477_0; gclass1477_ != null; gclass1477_ = gclass1477_.Gclass1477_0)
		{
			gclass1477_.method_8(null, 0, 0, !sendDisconnectMessages);
		}
		this.Class946_0.Close(false);
		this.AutoResetEvent_0.Set();
		if (!this.Bool_0)
		{
			this.Thread_0.Join();
			this.Thread_0 = null;
		}
		this.ReaderWriterLockSlim_0.EnterWriteLock();
		this.Gclass1477_0 = null;
		this.Dictionary_0.Clear();
		this.Gclass1477_1 = new GClass1477[32];
		this.ReaderWriterLockSlim_0.ExitWriteLock();
		Queue<int> queue_ = this.Queue_1;
		lock (queue_)
		{
			this.Queue_1.Clear();
		}
		this.Int_0 = 0;
		Queue<Class939> queue_2 = this.Queue_0;
		lock (queue_2)
		{
			this.Queue_0.Clear();
		}
	}

	// Token: 0x06006F87 RID: 28551 RVA: 0x00446F50 File Offset: 0x00445150
	public int GetPeersCount(ConnectionState peerState)
	{
		int num = 0;
		this.ReaderWriterLockSlim_0.EnterReadLock();
		for (GClass1477 gclass1477_ = this.Gclass1477_0; gclass1477_ != null; gclass1477_ = gclass1477_.Gclass1477_0)
		{
			if ((gclass1477_.ConnectionState & peerState) != (ConnectionState)0)
			{
				num++;
			}
		}
		this.ReaderWriterLockSlim_0.ExitReadLock();
		return num;
	}

	// Token: 0x06006F88 RID: 28552 RVA: 0x00446F9C File Offset: 0x0044519C
	public void GetPeersNonAlloc(List<GClass1477> peers, ConnectionState peerState)
	{
		peers.Clear();
		this.ReaderWriterLockSlim_0.EnterReadLock();
		for (GClass1477 gclass1477_ = this.Gclass1477_0; gclass1477_ != null; gclass1477_ = gclass1477_.Gclass1477_0)
		{
			if ((gclass1477_.ConnectionState & peerState) != (ConnectionState)0)
			{
				peers.Add(gclass1477_);
			}
		}
		this.ReaderWriterLockSlim_0.ExitReadLock();
	}

	// Token: 0x06006F89 RID: 28553 RVA: 0x001C2605 File Offset: 0x001C0805
	public void DisconnectAll()
	{
		this.DisconnectAll(null, 0, 0);
	}

	// Token: 0x06006F8A RID: 28554 RVA: 0x00446FF0 File Offset: 0x004451F0
	public void DisconnectAll(byte[] data, int start, int count)
	{
		this.ReaderWriterLockSlim_0.EnterReadLock();
		for (GClass1477 gclass1477_ = this.Gclass1477_0; gclass1477_ != null; gclass1477_ = gclass1477_.Gclass1477_0)
		{
			this.method_10(gclass1477_, DisconnectReason.DisconnectPeerCalled, SocketError.Success, false, data, start, count, null);
		}
		this.ReaderWriterLockSlim_0.ExitReadLock();
	}

	// Token: 0x06006F8B RID: 28555 RVA: 0x001C2610 File Offset: 0x001C0810
	public void DisconnectPeerForce(GClass1477 peer)
	{
		this.method_9(peer, DisconnectReason.DisconnectPeerCalled, SocketError.Success, null);
	}

	// Token: 0x06006F8C RID: 28556 RVA: 0x001C261C File Offset: 0x001C081C
	public void DisconnectPeer(GClass1477 peer)
	{
		this.DisconnectPeer(peer, null, 0, 0);
	}

	// Token: 0x06006F8D RID: 28557 RVA: 0x001C2628 File Offset: 0x001C0828
	public void DisconnectPeer(GClass1477 peer, byte[] data)
	{
		this.DisconnectPeer(peer, data, 0, data.Length);
	}

	// Token: 0x06006F8E RID: 28558 RVA: 0x001C2636 File Offset: 0x001C0836
	public void DisconnectPeer(GClass1477 peer, GClass1484 writer)
	{
		this.DisconnectPeer(peer, writer.Data, 0, writer.Length);
	}

	// Token: 0x06006F8F RID: 28559 RVA: 0x00447038 File Offset: 0x00445238
	public void DisconnectPeer(GClass1477 peer, byte[] data, int start, int count)
	{
		this.method_10(peer, DisconnectReason.DisconnectPeerCalled, SocketError.Success, false, data, start, count, null);
	}

	// Token: 0x06006F90 RID: 28560 RVA: 0x001C264C File Offset: 0x001C084C
	public void CreateNtpRequest(IPEndPoint endPoint)
	{
		this.Dictionary_2.Add(endPoint, new Class983(endPoint));
	}

	// Token: 0x06006F91 RID: 28561 RVA: 0x00447054 File Offset: 0x00445254
	public void CreateNtpRequest(string ntpServerAddress, int port)
	{
		IPEndPoint ipendPoint = GClass1479.MakeEndPoint(ntpServerAddress, port);
		this.Dictionary_2.Add(ipendPoint, new Class983(ipendPoint));
	}

	// Token: 0x06006F92 RID: 28562 RVA: 0x0044707C File Offset: 0x0044527C
	public void CreateNtpRequest(string ntpServerAddress)
	{
		IPEndPoint ipendPoint = GClass1479.MakeEndPoint(ntpServerAddress, 123);
		this.Dictionary_2.Add(ipendPoint, new Class983(ipendPoint));
	}

	// Token: 0x06006F93 RID: 28563 RVA: 0x001C2660 File Offset: 0x001C0860
	public GClass1476.GStruct149 GetEnumerator()
	{
		return new GClass1476.GStruct149(this.Gclass1477_0);
	}

	// Token: 0x06006F94 RID: 28564 RVA: 0x001C266F File Offset: 0x001C086F
	public IEnumerator<GClass1477> GetEnumerator_1()
	{
		return new GClass1476.GStruct149(this.Gclass1477_0);
	}

	// Token: 0x06006F95 RID: 28565 RVA: 0x001C2683 File Offset: 0x001C0883
	public IEnumerator GetEnumerator_1()
	{
		return new GClass1476.GStruct149(this.Gclass1477_0);
	}

	// Token: 0x04006138 RID: 24888
	[NonSerialized]
	public Class946 Class946_0;

	// Token: 0x04006139 RID: 24889
	[NonSerialized]
	public Thread Thread_0;

	// Token: 0x0400613A RID: 24890
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400613B RID: 24891
	[NonSerialized]
	public AutoResetEvent AutoResetEvent_0 = new AutoResetEvent(true);

	// Token: 0x0400613C RID: 24892
	[NonSerialized]
	public Queue<Class939> Queue_0;

	// Token: 0x0400613D RID: 24893
	[NonSerialized]
	public Class939 Class939_0;

	// Token: 0x0400613E RID: 24894
	[NonSerialized]
	public IOnNetworkEvent IOnNetworkEvent;

	// Token: 0x0400613F RID: 24895
	[NonSerialized]
	public GInterface139 Ginterface139_0;

	// Token: 0x04006140 RID: 24896
	[NonSerialized]
	public GInterface140 Ginterface140_0;

	// Token: 0x04006141 RID: 24897
	[NonSerialized]
	public Dictionary<IPEndPoint, GClass1477> Dictionary_0;

	// Token: 0x04006142 RID: 24898
	[NonSerialized]
	public Dictionary<IPEndPoint, GClass1470> Dictionary_1;

	// Token: 0x04006143 RID: 24899
	[NonSerialized]
	public Dictionary<IPEndPoint, Class983> Dictionary_2;

	// Token: 0x04006144 RID: 24900
	[NonSerialized]
	public ReaderWriterLockSlim ReaderWriterLockSlim_0;

	// Token: 0x04006145 RID: 24901
	[NonSerialized]
	public volatile GClass1477 Gclass1477_0;

	// Token: 0x04006146 RID: 24902
	[NonSerialized]
	public volatile int Int_0;

	// Token: 0x04006147 RID: 24903
	[NonSerialized]
	public List<GClass1477> List_0;

	// Token: 0x04006148 RID: 24904
	[NonSerialized]
	public GClass1477[] Gclass1477_1;

	// Token: 0x04006149 RID: 24905
	[NonSerialized]
	public GClass1488 Gclass1488_0;

	// Token: 0x0400614A RID: 24906
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400614B RID: 24907
	[NonSerialized]
	public Queue<int> Queue_1;

	// Token: 0x0400614C RID: 24908
	[NonSerialized]
	public byte Byte_0 = 1;

	// Token: 0x0400614D RID: 24909
	[NonSerialized]
	public object Object_0 = new object();

	// Token: 0x0400614E RID: 24910
	[NonSerialized]
	public Class944 Class944_0;

	// Token: 0x0400614F RID: 24911
	public bool UnconnectedMessagesEnabled;

	// Token: 0x04006150 RID: 24912
	public bool NatPunchEnabled;

	// Token: 0x04006151 RID: 24913
	public int UpdateTime = 15;

	// Token: 0x04006152 RID: 24914
	public int PingInterval = 1000;

	// Token: 0x04006153 RID: 24915
	public int DisconnectTimeout = 5000;

	// Token: 0x04006154 RID: 24916
	public bool SimulatePacketLoss;

	// Token: 0x04006155 RID: 24917
	public bool SimulateLatency;

	// Token: 0x04006156 RID: 24918
	public int SimulationPacketLossChance = 10;

	// Token: 0x04006157 RID: 24919
	public int SimulationMinLatency = 30;

	// Token: 0x04006158 RID: 24920
	public int SimulationMaxLatency = 100;

	// Token: 0x04006159 RID: 24921
	public bool UnsyncedEvents;

	// Token: 0x0400615A RID: 24922
	public bool UnsyncedReceiveEvent;

	// Token: 0x0400615B RID: 24923
	public bool UnsyncedDeliveryEvent;

	// Token: 0x0400615C RID: 24924
	public bool BroadcastReceiveEnabled;

	// Token: 0x0400615D RID: 24925
	public int ReconnectDelay = 500;

	// Token: 0x0400615E RID: 24926
	public int MaxConnectAttempts = 10;

	// Token: 0x0400615F RID: 24927
	public bool ReuseAddress;

	// Token: 0x04006160 RID: 24928
	public readonly GClass1478 Statistics;

	// Token: 0x04006161 RID: 24929
	public bool EnableStatistics;

	// Token: 0x04006162 RID: 24930
	public readonly GClass1473 NatPunchModule;

	// Token: 0x04006163 RID: 24931
	public bool AutoRecycle;

	// Token: 0x04006164 RID: 24932
	public IPv6Mode IPv6Enabled = IPv6Mode.SeparateSocket;

	// Token: 0x04006165 RID: 24933
	public int MtuOverride;

	// Token: 0x04006166 RID: 24934
	public bool UseSafeMtu;

	// Token: 0x04006167 RID: 24935
	public bool DisconnectOnUnreachable;

	// Token: 0x020027E4 RID: 10212
	public class Class940 : IEqualityComparer<IPEndPoint>
	{
		// Token: 0x06011E21 RID: 73249 RVA: 0x0023A439 File Offset: 0x00238639
		public bool Equals(IPEndPoint x, IPEndPoint y)
		{
			return x.Address.Equals(y.Address) && x.Port == y.Port;
		}

		// Token: 0x06011E22 RID: 73250 RVA: 0x0023A45E File Offset: 0x0023865E
		public int GetHashCode(IPEndPoint obj)
		{
			return obj.GetHashCode();
		}
	}

	// Token: 0x020027E5 RID: 10213
	public struct GStruct149 : IEnumerator<GClass1477>, IEnumerator, IDisposable
	{
		// Token: 0x06011E24 RID: 73252 RVA: 0x0023A46E File Offset: 0x0023866E
		public GStruct149(GClass1477 p)
		{
			this.Gclass1477_0 = p;
			this.Gclass1477_1 = null;
		}

		// Token: 0x06011E25 RID: 73253 RVA: 0x0023A47E File Offset: 0x0023867E
		public void Dispose()
		{
		}

		// Token: 0x06011E26 RID: 73254 RVA: 0x0023A480 File Offset: 0x00238680
		public bool MoveNext()
		{
			this.Gclass1477_1 = ((this.Gclass1477_1 == null) ? this.Gclass1477_0 : this.Gclass1477_1.Gclass1477_0);
			return this.Gclass1477_1 != null;
		}

		// Token: 0x06011E27 RID: 73255 RVA: 0x0023A4AE File Offset: 0x002386AE
		public void Reset()
		{
			throw new NotSupportedException();
		}

		// Token: 0x17002EB1 RID: 11953
		// (get) Token: 0x06011E28 RID: 73256 RVA: 0x0023A4B5 File Offset: 0x002386B5
		public GClass1477 Current
		{
			get
			{
				return this.Gclass1477_1;
			}
		}

		// Token: 0x17002EB2 RID: 11954
		// (get) Token: 0x06011E29 RID: 73257 RVA: 0x0023A4BD File Offset: 0x002386BD
		public object Current
		{
			get
			{
				return this.Gclass1477_1;
			}
		}

		// Token: 0x0400E6EE RID: 59118
		[NonSerialized]
		public GClass1477 Gclass1477_0;

		// Token: 0x0400E6EF RID: 59119
		[NonSerialized]
		public GClass1477 Gclass1477_1;
	}
}
