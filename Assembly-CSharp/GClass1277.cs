using System;
using System.Collections.Generic;
using Dissonance.Integrations.MirrorIgnorance;
using Dissonance.Networking;
using Dissonance.Networking.Server;
using EFT.Network;
using JetBrains.Annotations;

// Token: 0x02000C7C RID: 3196
public class GClass1277 : BaseServer<GClass1277, GClass1276, GStruct117>
{
	// Token: 0x060062FD RID: 25341 RVA: 0x00416580 File Offset: 0x00414780
	public GClass1277([NotNull] MirrorIgnoranceCommsNetwork network)
	{
		if (network == null)
		{
			throw new ArgumentNullException("network");
		}
		this.MirrorIgnoranceCommsNetwork_0 = network;
	}

	// Token: 0x060062FE RID: 25342 RVA: 0x001B9F13 File Offset: 0x001B8113
	public override void Connect()
	{
		GClass3065.Default.AddMessageListener(this.MirrorIgnoranceCommsNetwork_0.TypeCode, new Action<GStruct416>(this.method_0));
		base.Connect();
	}

	// Token: 0x060062FF RID: 25343 RVA: 0x001B9F3C File Offset: 0x001B813C
	public void method_0([NotNull] GStruct416 netmsg)
	{
		base.NetworkReceivedPacket(new GStruct117(netmsg.Connection), this.MirrorIgnoranceCommsNetwork_0.CopyToArraySegment(new EFTReaderClass(netmsg.buffer), new ArraySegment<byte>(this.Byte_0)));
	}

	// Token: 0x06006300 RID: 25344 RVA: 0x001B9F72 File Offset: 0x001B8172
	public override void AddClient([NotNull] ClientInfo<GStruct117> client)
	{
		base.AddClient(client);
		if (client.PlayerName != this.MirrorIgnoranceCommsNetwork_0.PlayerName)
		{
			this.List_0.Add(client.Connection.Connection);
		}
	}

	// Token: 0x06006301 RID: 25345 RVA: 0x001B9FA9 File Offset: 0x001B81A9
	public override void Disconnect()
	{
		base.Disconnect();
		GClass3065.Default.AddMessageListener(this.MirrorIgnoranceCommsNetwork_0.TypeCode, new Action<GStruct416>(MirrorIgnoranceCommsNetwork.NullMessageReceivedHandler));
	}

	// Token: 0x06006302 RID: 25346 RVA: 0x001B9FD2 File Offset: 0x001B81D2
	public override void ReadMessages()
	{
	}

	// Token: 0x06006303 RID: 25347 RVA: 0x004165D4 File Offset: 0x004147D4
	public override ServerState Update()
	{
		for (int i = this.List_0.Count - 1; i >= 0; i--)
		{
			if (!this.List_0[i].IsConnected)
			{
				base.ClientDisconnected(new GStruct117(this.List_0[i]));
				this.List_0.RemoveAt(i);
			}
		}
		return base.Update();
	}

	// Token: 0x06006304 RID: 25348 RVA: 0x001B9FD4 File Offset: 0x001B81D4
	public override void SendReliable(GStruct117 connection, ArraySegment<byte> packet)
	{
		if (!this.method_1(packet, connection, NetworkChannel.Reliable))
		{
			base.FatalError("Failed to send reliable packet (unknown Mirror error)");
		}
	}

	// Token: 0x06006305 RID: 25349 RVA: 0x001B9FEC File Offset: 0x001B81EC
	public override void SendUnreliable(GStruct117 connection, ArraySegment<byte> packet)
	{
		this.method_1(packet, connection, NetworkChannel.Unreliable);
	}

	// Token: 0x06006306 RID: 25350 RVA: 0x00416638 File Offset: 0x00414838
	public bool method_1(ArraySegment<byte> packet, GStruct117 connection, NetworkChannel channel)
	{
		if (this.MirrorIgnoranceCommsNetwork_0.PreprocessPacketToClient(packet, connection))
		{
			return true;
		}
		if (!connection.Connection.IsConnected)
		{
			return true;
		}
		int bufferCount = this.MirrorIgnoranceCommsNetwork_0.CopyPacketToNetworkWriter(packet, this.EFTWriterClass);
		if (connection.Connection == null)
		{
			this.Log.Error("Cannot send to a null destination");
			return false;
		}
		connection.Connection.Send(channel, this.EFTWriterClass.Byte_0, bufferCount);
		return true;
	}

	// Token: 0x04005838 RID: 22584
	[NotNull]
	[NonSerialized]
	public MirrorIgnoranceCommsNetwork MirrorIgnoranceCommsNetwork_0;

	// Token: 0x04005839 RID: 22585
	[NonSerialized]
	public EFTWriterClass EFTWriterClass = new EFTWriterClass();

	// Token: 0x0400583A RID: 22586
	[NonSerialized]
	public byte[] Byte_0 = new byte[1024];

	// Token: 0x0400583B RID: 22587
	[NonSerialized]
	public List<GClass3071> List_0 = new List<GClass3071>();
}
