using System;
using BitPacking;
using EFT.Airdrop;
using EFT.SynchronizableObjects;

// Token: 0x02000674 RID: 1652
public abstract class GClass793
{
	// Token: 0x06003712 RID: 14098 RVA: 0x00347EA0 File Offset: 0x003460A0
	public static void Serialize(this ISerializer stream, ref AirplaneDataPacketStruct packet)
	{
		stream.Serialize(ref packet.Develop);
		if (packet.Develop)
		{
			stream.Serialize(ref packet.PacketData.DevelopDataPacket);
			return;
		}
		stream.Serialize<SynchronizableObjectType>(ref packet.ObjectType);
		switch (packet.ObjectType)
		{
		case SynchronizableObjectType.AirDrop:
			stream.Serialize(ref packet.PacketData.AirdropDataPacket);
			break;
		case SynchronizableObjectType.AirPlane:
			stream.Serialize(ref packet.PacketData.AirplaneDataPacket);
			break;
		case SynchronizableObjectType.Tripwire:
			stream.Serialize(ref packet.PacketData.TripwireDataPacket);
			break;
		}
		stream.SerializeLimitedInt32(ref packet.ObjectId, 0, 127, BitPackingTag.SyncPacketObjectId);
		stream.Serialize(ref packet.Position);
		stream.Serialize(ref packet.Rotation);
		stream.Serialize<SynchronizableObjectType>(ref packet.ObjectType);
		stream.Serialize(ref packet.Outdated);
		stream.Serialize(ref packet.IsStatic);
		stream.Serialize(ref packet.IsActive);
	}

	// Token: 0x06003713 RID: 14099 RVA: 0x0019B5FB File Offset: 0x001997FB
	public static void Serialize(this ISerializer stream, ref AirdropDataPacketStruct packet)
	{
		stream.Serialize(ref packet.SignalFire);
		stream.Serialize<EAirdropFallingStage>(ref packet.FallingStage);
		stream.Serialize<EAirdropType>(ref packet.AirdropType);
		stream.SerializeLimitedInt32(ref packet.UniqueId, 0, 15, BitPackingTag.Airdrop);
	}

	// Token: 0x06003714 RID: 14100 RVA: 0x0019B635 File Offset: 0x00199835
	public static void Serialize(this ISerializer stream, ref GStruct43 packet)
	{
		stream.SerializeLimitedInt32(ref packet.AirplanePercent, 0, 100, BitPackingTag.Airplane);
	}

	// Token: 0x06003715 RID: 14101 RVA: 0x0019B64B File Offset: 0x0019984B
	public static void Serialize(this ISerializer stream, ref GStruct44 packet)
	{
		stream.SerializeLimitedInt32(ref packet.NextAirdropTimeRemaining, 0, 8191, BitPackingTag.DevelopSynchronizableData);
		stream.Serialize(ref packet.NextAirdropTimeByFlare);
	}

	// Token: 0x06003716 RID: 14102 RVA: 0x00347F90 File Offset: 0x00346190
	public static void Serialize(this ISerializer stream, ref GStruct45 packet)
	{
		stream.Serialize<ETripwireState>(ref packet.State);
		stream.Serialize(ref packet.GrenadeTemplateId, new uint?(1600U));
		stream.Serialize(ref packet.GrenadeItemId, new uint?(1600U));
		stream.Serialize(ref packet.PlayerId, new uint?(1600U));
		stream.Serialize(ref packet.FromPosition);
		stream.Serialize(ref packet.ToPosition);
	}

	// Token: 0x04002BC8 RID: 11208
	[NonSerialized]
	public static GClass1378 Gclass1378_0;
}
