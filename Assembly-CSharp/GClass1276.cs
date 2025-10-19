using System;
using Dissonance.Integrations.MirrorIgnorance;
using Dissonance.Networking;
using EFT.Network;
using JetBrains.Annotations;

// Token: 0x02000C79 RID: 3193
public class GClass1276 : BaseClient<GClass1277, GClass1276, GStruct117>
{
	// Token: 0x060062E5 RID: 25317 RVA: 0x001B9D58 File Offset: 0x001B7F58
	public GClass1276([NotNull] MirrorIgnoranceCommsNetwork network) : base(network)
	{
		if (network == null)
		{
			throw new ArgumentNullException("network");
		}
		this.MirrorIgnoranceCommsNetwork_0 = network;
		this.EFTWriterClass = new EFTWriterClass();
	}

	// Token: 0x060062E6 RID: 25318 RVA: 0x001B9D97 File Offset: 0x001B7F97
	public override void Connect()
	{
		if (!this.MirrorIgnoranceCommsNetwork_0.Mode.IsServerEnabled())
		{
			GClass3064.Default.AddMessageListener(this.MirrorIgnoranceCommsNetwork_0.TypeCode, new Action<GStruct416>(this.method_0));
		}
		base.Connected();
	}

	// Token: 0x060062E7 RID: 25319 RVA: 0x001B9DD2 File Offset: 0x001B7FD2
	public override void Disconnect()
	{
		if (!this.MirrorIgnoranceCommsNetwork_0.Mode.IsServerEnabled())
		{
			GClass3064.Default.AddMessageListener(this.MirrorIgnoranceCommsNetwork_0.TypeCode, new Action<GStruct416>(MirrorIgnoranceCommsNetwork.NullMessageReceivedHandler));
		}
		base.Disconnect();
	}

	// Token: 0x060062E8 RID: 25320 RVA: 0x001B9E0D File Offset: 0x001B800D
	public override void SendVoiceData(ArraySegment<byte> encodedAudio)
	{
		TalkClass.SetTalkDateTime();
		if (!TalkClass.Blocked)
		{
			base.SendVoiceData(encodedAudio);
		}
	}

	// Token: 0x060062E9 RID: 25321 RVA: 0x001B9E22 File Offset: 0x001B8022
	public void method_0([CanBeNull] GStruct416 netMsg)
	{
		base.NetworkReceivedPacket(this.MirrorIgnoranceCommsNetwork_0.CopyToArraySegment(new EFTReaderClass(netMsg.buffer), new ArraySegment<byte>(this.Byte_0)));
	}

	// Token: 0x060062EA RID: 25322 RVA: 0x001B9E4D File Offset: 0x001B804D
	public override void ReadMessages()
	{
	}

	// Token: 0x060062EB RID: 25323 RVA: 0x001B9E4F File Offset: 0x001B804F
	public override void SendReliable(ArraySegment<byte> packet)
	{
		if (!this.method_1(packet, NetworkChannel.Reliable))
		{
			base.FatalError("Failed to send reliable packet (unknown Mirror error)");
		}
	}

	// Token: 0x060062EC RID: 25324 RVA: 0x001B9E66 File Offset: 0x001B8066
	public override void SendUnreliable(ArraySegment<byte> packet)
	{
		this.method_1(packet, NetworkChannel.Unreliable);
	}

	// Token: 0x060062ED RID: 25325 RVA: 0x004161F8 File Offset: 0x004143F8
	public bool method_1(ArraySegment<byte> packet, NetworkChannel channel)
	{
		if (this.MirrorIgnoranceCommsNetwork_0.PreprocessPacketToServer(packet))
		{
			return true;
		}
		int bufferCount = this.MirrorIgnoranceCommsNetwork_0.CopyPacketToNetworkWriter(packet, this.EFTWriterClass);
		GClass3064.Default.Connection.Send(channel, this.EFTWriterClass.Byte_0, bufferCount);
		return true;
	}

	// Token: 0x04005830 RID: 22576
	[NonSerialized]
	public MirrorIgnoranceCommsNetwork MirrorIgnoranceCommsNetwork_0;

	// Token: 0x04005831 RID: 22577
	[NonSerialized]
	public EFTWriterClass EFTWriterClass;

	// Token: 0x04005832 RID: 22578
	[NonSerialized]
	public byte[] Byte_0 = new byte[1024];
}
