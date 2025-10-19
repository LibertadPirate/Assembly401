using System;
using System.Collections.Generic;
using BitPacking;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.MovingPlatforms;

// Token: 0x02000F71 RID: 3953
public abstract class GClass1712
{
	// Token: 0x06007C13 RID: 31763 RVA: 0x00469C48 File Offset: 0x00467E48
	public static void UpdatePriority(ref GStruct164 packet, GStruct164 previousPacket)
	{
		if (packet.InteractiveObjectsStatusPacket != null || packet.UpdateExfiltrationPointPacket != null || packet.LampChangeStatePacket != null || packet.WindowHitPacket != null || packet.GrenadeSyncPackets.smethod_0() || packet.CorpseSyncPackets.smethod_1() || packet.LootSyncPackets.smethod_2() || packet.ArtilleryShellSyncPackets.Count > 0 || packet.BorderZonePackets.Count > 0)
		{
			packet.PriorityCounter = 0;
			return;
		}
		packet.PriorityCounter = previousPacket.PriorityCounter + 1;
		if (packet.PriorityCounter < 5)
		{
			return;
		}
		packet.PriorityCounter = 0;
	}

	// Token: 0x06007C14 RID: 31764 RVA: 0x00469CF8 File Offset: 0x00467EF8
	public static bool smethod_0(this IReadOnlyList<GrenadeDataPacketStruct> list)
	{
		if (list != null && list.Count != 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].Done)
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x06007C15 RID: 31765 RVA: 0x00469D34 File Offset: 0x00467F34
	public static bool smethod_1(this IReadOnlyList<RagdollPacketStruct> list)
	{
		if (list != null && list.Count != 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].Done)
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x06007C16 RID: 31766 RVA: 0x00469D70 File Offset: 0x00467F70
	public static bool smethod_2(this IReadOnlyList<LootSyncStruct> list)
	{
		if (list != null && list.Count != 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].Done)
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x06007C17 RID: 31767 RVA: 0x00469DAC File Offset: 0x00467FAC
	public static void SerializePacket(this GInterface131 writer, ref GStruct164 packet, GameWorld gameWorld)
	{
		writer.Write(packet.RemoteTime);
		writer.smethod_3(ref packet.InteractiveObjectsStatusPacket);
		writer.smethod_5(ref packet.UpdateExfiltrationPointPacket);
		writer.smethod_7(ref packet.LampChangeStatePacket);
		writer.smethod_9(ref packet.WindowHitPacket);
		writer.smethod_11(packet.LootSyncPackets);
		writer.smethod_13(packet.CorpseSyncPackets);
		writer.smethod_15(packet.GrenadeSyncPackets);
		writer.SerializePackets(packet.ArtilleryShellSyncPackets);
		writer.smethod_18(packet.PlatformSyncPackets, gameWorld.PlatformAdapters);
		writer.smethod_20(packet.BorderZonePackets, gameWorld.BorderZones);
		writer.smethod_22(packet.SynchronizableObjectPackets);
	}

	// Token: 0x06007C18 RID: 31768 RVA: 0x00469E58 File Offset: 0x00468058
	public static GStruct164 DeserializeGameWorldPacket(this IDataReader reader)
	{
		GStruct164 gstruct = GStruct164.Create();
		gstruct.RemoteTime = reader.ReadFloat();
		gstruct.InteractiveObjectsStatusPacket = reader.smethod_4();
		gstruct.UpdateExfiltrationPointPacket = reader.smethod_6();
		gstruct.LampChangeStatePacket = reader.smethod_8();
		gstruct.WindowHitPacket = reader.smethod_10();
		reader.smethod_12(gstruct.LootSyncPackets);
		reader.smethod_14(gstruct.CorpseSyncPackets);
		reader.smethod_16(gstruct.GrenadeSyncPackets);
		reader.DeserializeArtillerySyncPackets(gstruct.ArtilleryShellSyncPackets);
		reader.smethod_19(gstruct.PlatformSyncPackets);
		reader.smethod_21(gstruct.BorderZonePackets);
		reader.smethod_22(gstruct.SynchronizableObjectPackets);
		return gstruct;
	}

	// Token: 0x06007C19 RID: 31769 RVA: 0x00469F04 File Offset: 0x00468104
	public static void smethod_3(this GInterface131 writer, ref GStruct165? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		ArraySegment<byte> segment = packet.GetValueOrDefault().Segment;
		writer.Write((short)segment.Count);
		writer.WriteBytes(segment.Array, segment.Offset, segment.Count);
	}

	// Token: 0x06007C1A RID: 31770 RVA: 0x00469F5C File Offset: 0x0046815C
	public static GStruct165? smethod_4(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		short num = reader.ReadInt16();
		GClass1369.CheckMaxSize((int)num, 1600U);
		byte[] array = new byte[(int)num];
		reader.ReadBytes(array, 0, (int)num);
		return new GStruct165?(new GStruct165
		{
			Segment = new ArraySegment<byte>(array)
		});
	}

	// Token: 0x06007C1B RID: 31771 RVA: 0x00469FB8 File Offset: 0x004681B8
	public static void smethod_5(this GInterface131 writer, ref GStruct166? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct166 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.PointName);
		writer.Write((byte)valueOrDefault.Command);
		writer.Write((byte)valueOrDefault.QueuedPlayers.Count);
		foreach (string value in valueOrDefault.QueuedPlayers)
		{
			writer.Write(value);
		}
		writer.Write(valueOrDefault.ItemTransferred);
		writer.Serialize(valueOrDefault.Nested, new GClass2084.GDelegate67<GStruct166>(GClass1712.smethod_5));
	}

	// Token: 0x06007C1C RID: 31772 RVA: 0x0046A078 File Offset: 0x00468278
	public static GStruct166? smethod_6(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		string pointName = reader.ReadString(new uint?(1600U));
		EExfiltrationStatus command = (EExfiltrationStatus)reader.ReadByte();
		byte b = reader.ReadByte();
		List<string> list = new List<string>();
		for (int i = 0; i < (int)b; i++)
		{
			list.Add(reader.ReadString(new uint?(1600U)));
		}
		bool itemTransferred = reader.ReadBool();
		GInterface217<GStruct166> nested = reader.Deserialize(new GClass2084.GDelegate68<GStruct166>(GClass1712.smethod_6));
		return new GStruct166?(new GStruct166
		{
			PointName = pointName,
			Command = command,
			QueuedPlayers = list,
			ItemTransferred = itemTransferred,
			Nested = nested
		});
	}

	// Token: 0x06007C1D RID: 31773 RVA: 0x0046A138 File Offset: 0x00468338
	public static void smethod_7(this GInterface131 writer, ref GStruct167? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct167 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.NetId);
		writer.Write((byte)valueOrDefault.State);
		writer.Serialize(valueOrDefault.Nested, new GClass2084.GDelegate67<GStruct167>(GClass1712.smethod_7));
	}

	// Token: 0x06007C1E RID: 31774 RVA: 0x0046A194 File Offset: 0x00468394
	public static GStruct167? smethod_8(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct167?(new GStruct167
		{
			NetId = reader.ReadInt32(),
			State = (Turnable.EState)reader.ReadByte(),
			Nested = reader.Deserialize(new GClass2084.GDelegate68<GStruct167>(GClass1712.smethod_8))
		});
	}

	// Token: 0x06007C1F RID: 31775 RVA: 0x0046A1F4 File Offset: 0x004683F4
	public static void smethod_9(this GInterface131 writer, ref GStruct168? packet)
	{
		bool flag = packet != null;
		writer.Serialize(ref flag);
		if (!flag)
		{
			return;
		}
		GStruct168 valueOrDefault = packet.GetValueOrDefault();
		writer.Serialize(ref valueOrDefault.NetId);
		writer.Serialize(ref valueOrDefault.HitPosition);
		writer.Serialize(valueOrDefault.Nested, new GClass2084.GDelegate67<GStruct168>(GClass1712.smethod_9));
	}

	// Token: 0x06007C20 RID: 31776 RVA: 0x0046A250 File Offset: 0x00468450
	public static GStruct168? smethod_10(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct168?(new GStruct168
		{
			NetId = reader.ReadInt32(),
			HitPosition = reader.ReadVector3(),
			Nested = reader.Deserialize(new GClass2084.GDelegate68<GStruct168>(GClass1712.smethod_10))
		});
	}

	// Token: 0x06007C21 RID: 31777 RVA: 0x0046A2B0 File Offset: 0x004684B0
	public static void smethod_11(this GInterface131 writer, List<LootSyncStruct> packets)
	{
		bool flag = packets.Count > 0;
		writer.Write(flag);
		if (!flag)
		{
			return;
		}
		int num = packets.Count;
		if (num > 64)
		{
			num = 64;
		}
		writer.WriteLimitedInt32(num, 1, 64, BitPackingTag.GameWorldPacketExtension1);
		for (int i = 0; i < num; i++)
		{
			LootSyncStruct lootSyncStruct = packets[i];
			writer.Write(lootSyncStruct.Id);
			lootSyncStruct.Serialize(writer);
		}
	}

	// Token: 0x06007C22 RID: 31778 RVA: 0x0046A318 File Offset: 0x00468518
	public static void smethod_12(this IDataReader reader, List<LootSyncStruct> packets)
	{
		if (!reader.ReadBool())
		{
			return;
		}
		int num = reader.ReadLimitedInt32(1, 64);
		for (int i = 0; i < num; i++)
		{
			LootSyncStruct item = default(LootSyncStruct);
			item.Id = reader.ReadInt32();
			item.Deserialize(reader);
			packets.Add(item);
		}
	}

	// Token: 0x06007C23 RID: 31779 RVA: 0x0046A368 File Offset: 0x00468568
	public static void smethod_13(this GInterface131 writer, List<RagdollPacketStruct> packets)
	{
		bool flag = packets.Count > 0;
		writer.Write(flag);
		if (!flag)
		{
			return;
		}
		writer.WriteLimitedInt32(packets.Count, 1, 32, BitPackingTag.GameWorldPacketExtension2);
		foreach (RagdollPacketStruct ragdollPacketStruct in packets)
		{
			writer.Write(ragdollPacketStruct.Id);
			ragdollPacketStruct.Serialize(writer);
		}
	}

	// Token: 0x06007C24 RID: 31780 RVA: 0x0046A3EC File Offset: 0x004685EC
	public static void smethod_14(this IDataReader reader, List<RagdollPacketStruct> packets)
	{
		if (!reader.ReadBool())
		{
			return;
		}
		int num = reader.ReadLimitedInt32(1, 32);
		for (int i = 0; i < num; i++)
		{
			RagdollPacketStruct item = default(RagdollPacketStruct);
			item.Id = reader.ReadInt32();
			item.Deserialize(reader);
			packets.Add(item);
		}
	}

	// Token: 0x06007C25 RID: 31781 RVA: 0x0046A43C File Offset: 0x0046863C
	public static void smethod_15(this GInterface131 writer, List<GrenadeDataPacketStruct> packets)
	{
		bool flag = packets.Count > 0;
		writer.Write(flag);
		if (!flag)
		{
			return;
		}
		int num = packets.Count;
		if (num > 32)
		{
			num = 32;
		}
		writer.WriteLimitedInt32(num, 1, 32, BitPackingTag.GameWorldPacketExtension3);
		for (int i = 0; i < num; i++)
		{
			GrenadeDataPacketStruct grenadeDataPacketStruct = packets[i];
			writer.Write(grenadeDataPacketStruct.Id);
			grenadeDataPacketStruct.Serialize(writer);
		}
	}

	// Token: 0x06007C26 RID: 31782 RVA: 0x0046A4A4 File Offset: 0x004686A4
	public static void smethod_16(this IDataReader reader, List<GrenadeDataPacketStruct> packets)
	{
		if (!reader.ReadBool())
		{
			return;
		}
		int num = reader.ReadLimitedInt32(1, 32);
		for (int i = 0; i < num; i++)
		{
			GrenadeDataPacketStruct item = default(GrenadeDataPacketStruct);
			item.Id = reader.ReadInt32();
			item.Deserialize(reader);
			packets.Add(item);
		}
	}

	// Token: 0x06007C27 RID: 31783 RVA: 0x0046A4F4 File Offset: 0x004686F4
	public static void SerializePackets(this GInterface131 writer, List<ArtilleryPacketStruct> packets)
	{
		bool flag = packets.Count > 0;
		writer.Write(flag);
		if (!flag)
		{
			return;
		}
		int num = packets.Count;
		if (num > 32)
		{
			num = 32;
		}
		writer.WriteLimitedInt32(num, 1, 32, BitPackingTag.GameWorldPacketExtension3);
		for (int i = 0; i < num; i++)
		{
			ArtilleryPacketStruct artilleryPacketStruct = packets[i];
			writer.Write(artilleryPacketStruct.id);
			artilleryPacketStruct.Serialize(writer);
		}
	}

	// Token: 0x06007C28 RID: 31784 RVA: 0x0046A55C File Offset: 0x0046875C
	public static void DeserializeArtillerySyncPackets(this IDataReader reader, List<ArtilleryPacketStruct> packets)
	{
		if (!reader.ReadBool())
		{
			return;
		}
		int num = reader.ReadLimitedInt32(1, 32);
		for (int i = 0; i < num; i++)
		{
			ArtilleryPacketStruct item = default(ArtilleryPacketStruct);
			item.id = reader.ReadInt32();
			item.Deserialize(reader);
			packets.Add(item);
		}
	}

	// Token: 0x06007C29 RID: 31785 RVA: 0x0046A5AC File Offset: 0x004687AC
	public static bool smethod_17(List<ArtilleryPacketStruct> packets, int id, out ArtilleryPacketStruct found)
	{
		for (int i = 0; i < packets.Count; i++)
		{
			ArtilleryPacketStruct artilleryPacketStruct = packets[i];
			if (artilleryPacketStruct.id == id)
			{
				found = artilleryPacketStruct;
				return true;
			}
		}
		found = default(ArtilleryPacketStruct);
		return false;
	}

	// Token: 0x06007C2A RID: 31786 RVA: 0x0046A5F0 File Offset: 0x004687F0
	public static void smethod_18(this GInterface131 writer, List<GStruct173> packets, MovingPlatform.GClass3596[] platformAdapters)
	{
		if (packets.Count > 0)
		{
			writer.Write(true);
			writer.WriteLimitedInt32(packets.Count, 0, platformAdapters.Length, BitPackingTag.GameWorldPacketExtension4);
			using (List<GStruct173>.Enumerator enumerator = packets.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GStruct173 gstruct = enumerator.Current;
					writer.Write(gstruct.Id);
					writer.Write(gstruct.Position);
				}
				return;
			}
		}
		writer.Write(false);
	}

	// Token: 0x06007C2B RID: 31787 RVA: 0x0046A67C File Offset: 0x0046887C
	public static void smethod_19(this IDataReader reader, List<GStruct173> packets)
	{
		if (reader.ReadBool())
		{
			int num = reader.ReadLimitedInt32(0, Singleton<GameWorld>.Instance.PlatformAdapters.Length);
			for (int i = 0; i < num; i++)
			{
				packets.Add(new GStruct173
				{
					Id = reader.ReadByte(),
					Position = reader.ReadFloat()
				});
			}
		}
	}

	// Token: 0x06007C2C RID: 31788 RVA: 0x0046A6DC File Offset: 0x004688DC
	public static void smethod_20(this GInterface131 writer, List<GStruct174> packets, BorderZone[] borderZones)
	{
		if (packets.Count > 0)
		{
			writer.Write(true);
			writer.WriteLimitedInt32(packets.Count, 0, borderZones.Length, BitPackingTag.GameWorldPacketExtension4);
			using (List<GStruct174>.Enumerator enumerator = packets.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GStruct174 gstruct = enumerator.Current;
					writer.WriteLimitedInt32(gstruct.Id, 0, borderZones.Length, BitPackingTag.BorderZonePacketPacketId);
					writer.Write(gstruct.PlayerId);
					writer.Write(gstruct.WillHit);
				}
				return;
			}
		}
		writer.Write(false);
	}

	// Token: 0x06007C2D RID: 31789 RVA: 0x0046A77C File Offset: 0x0046897C
	public static void smethod_21(this IDataReader reader, List<GStruct174> packets)
	{
		if (reader.ReadBool())
		{
			int num = reader.ReadLimitedInt32(0, Singleton<GameWorld>.Instance.BorderZones.Length);
			for (int i = 0; i < num; i++)
			{
				packets.Add(new GStruct174
				{
					Id = reader.ReadLimitedInt32(0, Singleton<GameWorld>.Instance.BorderZones.Length),
					PlayerId = reader.ReadInt32(),
					WillHit = reader.ReadBool()
				});
			}
		}
	}

	// Token: 0x06007C2E RID: 31790 RVA: 0x0046A7F4 File Offset: 0x004689F4
	public static void smethod_22(this ISerializer stream, List<AirplaneDataPacketStruct> packets)
	{
		int num = (packets != null) ? packets.Count : 0;
		bool flag = num > 0;
		stream.Serialize(ref flag);
		if (flag)
		{
			stream.SerializeLimitedInt32(ref num, 1, 64, BitPackingTag.GameWorldPacketSyncObjectsPacketsCount);
			if (stream.StreamMode == EBitStreamMode.Writing)
			{
				for (int i = 0; i < num; i++)
				{
					AirplaneDataPacketStruct airplaneDataPacketStruct = packets[i];
					stream.Serialize(ref airplaneDataPacketStruct);
				}
				return;
			}
			for (int j = 0; j < num; j++)
			{
				AirplaneDataPacketStruct item = default(AirplaneDataPacketStruct);
				stream.Serialize(ref item);
				packets.Add(item);
			}
		}
	}

	// Token: 0x0400686A RID: 26730
	public const int LOW_PRIORITY_LIMIT = 5;

	// Token: 0x0400686B RID: 26731
	[NonSerialized]
	public const int Int_0 = 32;

	// Token: 0x0400686C RID: 26732
	[NonSerialized]
	public const int Int_1 = 32;

	// Token: 0x0400686D RID: 26733
	[NonSerialized]
	public const int Int_2 = 64;

	// Token: 0x0400686E RID: 26734
	[NonSerialized]
	public const int Int_3 = 32;
}
