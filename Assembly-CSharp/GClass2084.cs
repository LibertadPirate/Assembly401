using System;
using BitPacking;
using EFT;
using EFT.NetworkPackets;
using EFT.Quests;

// Token: 0x0200110A RID: 4362
public abstract class GClass2084
{
	// Token: 0x06008753 RID: 34643 RVA: 0x0048F978 File Offset: 0x0048DB78
	public static void Serialize<T>(this GInterface131 writer, GInterface217<T> nestable, GClass2084.GDelegate67<T> serializeDelegate) where T : struct, GInterface217<T>
	{
		T? t = (T?)nestable;
		serializeDelegate(writer, ref t);
	}

	// Token: 0x06008754 RID: 34644 RVA: 0x0048F998 File Offset: 0x0048DB98
	public static GInterface217<T> Deserialize<T>(this IDataReader reader, GClass2084.GDelegate68<T> deserializeDelegate) where T : struct, GInterface217<T>
	{
		T? t = deserializeDelegate(reader);
		if (t != null)
		{
			return t.GetValueOrDefault();
		}
		return null;
	}

	// Token: 0x06008755 RID: 34645 RVA: 0x001D2382 File Offset: 0x001D0582
	public static void SerializePacket(this GInterface131 writer, ref GStruct187? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			writer.Write<EBodyPart>(packet.Value.BodyPart);
			writer.Write(packet.Value.Value);
		}
	}

	// Token: 0x06008756 RID: 34646 RVA: 0x0048F9C4 File Offset: 0x0048DBC4
	public static void DeserializePacket(this IDataReader reader, ref GStruct187? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct187?(new GStruct187
			{
				BodyPart = reader.ReadEnum<EBodyPart>(),
				Value = reader.ReadFloat()
			});
			return;
		}
		packet = null;
	}

	// Token: 0x06008757 RID: 34647 RVA: 0x001D23BA File Offset: 0x001D05BA
	public static void SerializePacket(this GInterface131 writer, ref GStruct190? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			writer.Write(packet.Value.FriendlyUsecs);
			writer.Write(packet.Value.FriendlyZryachiy);
		}
	}

	// Token: 0x06008758 RID: 34648 RVA: 0x001D23F2 File Offset: 0x001D05F2
	public static void SerializePacket(this GInterface131 writer, ref GStruct191? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			writer.Write(packet.Value.btrSupportValue);
		}
	}

	// Token: 0x06008759 RID: 34649 RVA: 0x001D2419 File Offset: 0x001D0619
	public static void SerializePacket(this GInterface131 writer, ref GStruct207? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			writer.Write(packet.Value.Value);
		}
	}

	// Token: 0x0600875A RID: 34650 RVA: 0x001D2440 File Offset: 0x001D0640
	public static void SerializePacket(this GInterface131 writer, ref GStruct208? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			writer.Write(packet.Value.Value);
		}
	}

	// Token: 0x0600875B RID: 34651 RVA: 0x001D2467 File Offset: 0x001D0667
	public static void SerializePacket(this GInterface131 writer, ref GStruct209? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			writer.Write(packet.Value.Value);
		}
	}

	// Token: 0x0600875C RID: 34652 RVA: 0x0048FA10 File Offset: 0x0048DC10
	public static void DeserializePacket(this IDataReader reader, ref GStruct190? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct190?(new GStruct190
			{
				FriendlyUsecs = reader.ReadBool(),
				FriendlyZryachiy = reader.ReadBool()
			});
			return;
		}
		packet = null;
	}

	// Token: 0x0600875D RID: 34653 RVA: 0x0048FA5C File Offset: 0x0048DC5C
	public static void DeserializePacket(this IDataReader reader, ref GStruct191? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct191?(new GStruct191
			{
				btrSupportValue = reader.ReadInt32()
			});
			return;
		}
		packet = null;
	}

	// Token: 0x0600875E RID: 34654 RVA: 0x0048FA9C File Offset: 0x0048DC9C
	public static void DeserializePacket(this IDataReader reader, ref GStruct207? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct207?(new GStruct207
			{
				Value = reader.ReadBool()
			});
			return;
		}
		packet = null;
	}

	// Token: 0x0600875F RID: 34655 RVA: 0x0048FADC File Offset: 0x0048DCDC
	public static void DeserializePacket(this IDataReader reader, ref GStruct208? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct208?(new GStruct208
			{
				Value = reader.ReadString(new uint?(1600U))
			});
			return;
		}
		packet = null;
	}

	// Token: 0x06008760 RID: 34656 RVA: 0x0048FB24 File Offset: 0x0048DD24
	public static void DeserializePacket(this IDataReader reader, ref GStruct209? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct209?(new GStruct209
			{
				Value = reader.ReadVector3()
			});
			return;
		}
		packet = null;
	}

	// Token: 0x06008761 RID: 34657 RVA: 0x0048FB64 File Offset: 0x0048DD64
	public static void SerializePacket(this GInterface131 writer, ref GStruct188? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			GStruct188 valueOrDefault = packet.GetValueOrDefault();
			writer.Write(valueOrDefault.Position);
		}
	}

	// Token: 0x06008762 RID: 34658 RVA: 0x0048FB98 File Offset: 0x0048DD98
	public static void DeserializePacket(this IDataReader reader, ref GStruct188? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct188?(new GStruct188
			{
				Position = reader.ReadVector3()
			});
			return;
		}
		packet = null;
	}

	// Token: 0x06008763 RID: 34659 RVA: 0x0048FBD8 File Offset: 0x0048DDD8
	public static void DeserializePacket(this IDataReader reader, ref GStruct194? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct194?(default(GStruct194));
			return;
		}
		packet = null;
	}

	// Token: 0x06008764 RID: 34660 RVA: 0x0048FC0C File Offset: 0x0048DE0C
	public static void SerializePacket(this GInterface131 writer, ref GStruct196? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct196 valueOrDefault = packet.GetValueOrDefault();
		writer.Write<EEventState>(valueOrDefault.EventState);
	}

	// Token: 0x06008765 RID: 34661 RVA: 0x001D248E File Offset: 0x001D068E
	public static void DeserializePacket(this IDataReader reader, ref GStruct196? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct196?(new GStruct196(reader.ReadEnum<EEventState>()));
			return;
		}
		packet = null;
	}

	// Token: 0x06008766 RID: 34662 RVA: 0x001D24B6 File Offset: 0x001D06B6
	public static void SerializePacket(this GInterface131 writer, ref GStruct194? packet)
	{
		writer.Write(packet != null);
	}

	// Token: 0x06008767 RID: 34663 RVA: 0x0048FC44 File Offset: 0x0048DE44
	public static void DeserializePacket(this IDataReader reader, ref GStruct195? packet)
	{
		if (reader.ReadBool())
		{
			int count = reader.ReadInt32();
			packet = new GStruct195?(new GStruct195
			{
				Count = count
			});
			return;
		}
		packet = null;
	}

	// Token: 0x06008768 RID: 34664 RVA: 0x001D24C4 File Offset: 0x001D06C4
	public static void SerializePacket(this GInterface131 writer, ref GStruct195? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			writer.Write(packet.Value.Count);
		}
	}

	// Token: 0x06008769 RID: 34665 RVA: 0x0048FC84 File Offset: 0x0048DE84
	public static void DeserializePacket(this IDataReader reader, ref GStruct197? packet)
	{
		if (reader.ReadBool())
		{
			bool openDoors = reader.ReadBool();
			packet = new GStruct197?(new GStruct197
			{
				OpenDoors = openDoors
			});
			return;
		}
		packet = null;
	}

	// Token: 0x0600876A RID: 34666 RVA: 0x001D24EB File Offset: 0x001D06EB
	public static void SerializePacket(this GInterface131 writer, ref GStruct197? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			writer.Write(packet.Value.OpenDoors);
		}
	}

	// Token: 0x0600876B RID: 34667 RVA: 0x0048FCC4 File Offset: 0x0048DEC4
	public static void SerializePacket(this GInterface131 writer, ref GStruct189? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			GStruct189 valueOrDefault = packet.GetValueOrDefault();
			writer.Write(valueOrDefault.Value);
		}
	}

	// Token: 0x0600876C RID: 34668 RVA: 0x0048FCF8 File Offset: 0x0048DEF8
	public static void DeserializePacket(this IDataReader reader, ref GStruct189? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct189?(new GStruct189
			{
				Value = reader.ReadFloat()
			});
			return;
		}
		packet = null;
	}

	// Token: 0x0600876D RID: 34669 RVA: 0x0048FD38 File Offset: 0x0048DF38
	public static void SerializePacket(this GInterface131 writer, ref GStruct192? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			GStruct192 valueOrDefault = packet.GetValueOrDefault();
			writer.Write(valueOrDefault.Command);
			writer.Write(valueOrDefault.ContainerId);
		}
	}

	// Token: 0x0600876E RID: 34670 RVA: 0x0048FD78 File Offset: 0x0048DF78
	public static void DeserializePacket(this IDataReader reader, ref GStruct192? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct192?(new GStruct192
			{
				Command = reader.ReadInt32(),
				ContainerId = reader.ReadString(new uint?(1600U))
			});
			return;
		}
		packet = null;
	}

	// Token: 0x0600876F RID: 34671 RVA: 0x0048FDD0 File Offset: 0x0048DFD0
	public static void SerializePacket(this GInterface131 writer, ref GStruct202? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			GStruct202 valueOrDefault = packet.GetValueOrDefault();
			writer.Write(valueOrDefault.AccessLevel);
		}
	}

	// Token: 0x06008770 RID: 34672 RVA: 0x0048FE04 File Offset: 0x0048E004
	public static void DeserializePacket(this IDataReader reader, ref GStruct202? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct202?(new GStruct202
			{
				AccessLevel = reader.ReadInt32()
			});
			return;
		}
		packet = null;
	}

	// Token: 0x06008771 RID: 34673 RVA: 0x001D2512 File Offset: 0x001D0712
	public static void SerializePacket(this GInterface131 writer, ref GStruct203? packet)
	{
		writer.Write(packet != null);
	}

	// Token: 0x06008772 RID: 34674 RVA: 0x0048FE44 File Offset: 0x0048E044
	public static void DeserializePacket(this IDataReader reader, ref GStruct203? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct203?(default(GStruct203));
			return;
		}
		packet = null;
	}

	// Token: 0x06008773 RID: 34675 RVA: 0x0048FE78 File Offset: 0x0048E078
	public static void DeserializePacket(this IDataReader reader, ref GStruct198? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct198?(default(GStruct198));
			return;
		}
		packet = null;
	}

	// Token: 0x06008774 RID: 34676 RVA: 0x0048FEAC File Offset: 0x0048E0AC
	public static void DeserializePacket(this IDataReader reader, ref GStruct199? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct199?(new GStruct199
			{
				SpawnNearPlayer = reader.ReadBool(),
				PlayerPosition = reader.ReadVector3()
			});
			return;
		}
		packet = null;
	}

	// Token: 0x06008775 RID: 34677 RVA: 0x001D2520 File Offset: 0x001D0720
	public static void SerializePacket(this GInterface131 writer, ref GStruct198? packet)
	{
		writer.Write(packet != null);
	}

	// Token: 0x06008776 RID: 34678 RVA: 0x0048FEF8 File Offset: 0x0048E0F8
	public static void SerializePacket(this GInterface131 writer, ref GStruct199? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			GStruct199 valueOrDefault = packet.GetValueOrDefault();
			writer.Write(valueOrDefault.SpawnNearPlayer);
			writer.Write(valueOrDefault.PlayerPosition);
		}
	}

	// Token: 0x06008777 RID: 34679 RVA: 0x001D252E File Offset: 0x001D072E
	public static void SerializePacket(this GInterface131 writer, ref GStruct193? packet)
	{
		writer.Write(packet != null);
	}

	// Token: 0x06008778 RID: 34680 RVA: 0x0048FF38 File Offset: 0x0048E138
	public static void DeserializePacket(this IDataReader reader, ref GStruct193? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct193?(default(GStruct193));
			return;
		}
		packet = null;
	}

	// Token: 0x06008779 RID: 34681 RVA: 0x0048FF6C File Offset: 0x0048E16C
	public static void SerializePacket(this GInterface131 writer, ref GStruct200? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			GStruct200 valueOrDefault = packet.GetValueOrDefault();
			writer.Write((byte)valueOrDefault.Part);
			writer.Write(valueOrDefault.Damage);
		}
	}

	// Token: 0x0600877A RID: 34682 RVA: 0x0048FFB0 File Offset: 0x0048E1B0
	public static void DeserializePacket(this IDataReader reader, ref GStruct200? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct200?(new GStruct200
			{
				Part = (EBodyPartColliderType)reader.ReadByte(),
				Damage = reader.ReadFloat()
			});
			return;
		}
		packet = null;
	}

	// Token: 0x0600877B RID: 34683 RVA: 0x001D253C File Offset: 0x001D073C
	public static void SerializePacket(this GInterface131 writer, ref GStruct201? packet)
	{
		writer.Write(packet != null);
	}

	// Token: 0x0600877C RID: 34684 RVA: 0x0048FFFC File Offset: 0x0048E1FC
	public static void DeserializePacket(this IDataReader reader, ref GStruct201? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct201?(default(GStruct201));
			return;
		}
		packet = null;
	}

	// Token: 0x0600877D RID: 34685 RVA: 0x00490030 File Offset: 0x0048E230
	public static void SerializePacket(this GInterface131 writer, ref GStruct204? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			GStruct204 valueOrDefault = packet.GetValueOrDefault();
			writer.Write(valueOrDefault.IsEncoded);
		}
	}

	// Token: 0x0600877E RID: 34686 RVA: 0x00490064 File Offset: 0x0048E264
	public static void DeserializePacket(this IDataReader reader, ref GStruct204? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct204?(new GStruct204
			{
				IsEncoded = reader.ReadBool()
			});
			return;
		}
		packet = null;
	}

	// Token: 0x0600877F RID: 34687 RVA: 0x004900A4 File Offset: 0x0048E2A4
	public static void SerializePacket(this GInterface131 writer, ref GStruct205? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			GStruct205 valueOrDefault = packet.GetValueOrDefault();
			writer.Write(valueOrDefault.Active);
		}
	}

	// Token: 0x06008780 RID: 34688 RVA: 0x004900D8 File Offset: 0x0048E2D8
	public static void DeserializePacket(this IDataReader reader, ref GStruct205? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct205?(new GStruct205
			{
				Active = reader.ReadBool()
			});
			return;
		}
		packet = null;
	}

	// Token: 0x06008781 RID: 34689 RVA: 0x00490118 File Offset: 0x0048E318
	public static void SerializePacket(this GInterface131 writer, ref GStruct238? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			GStruct238 valueOrDefault = packet.GetValueOrDefault();
			writer.Write(valueOrDefault.ToggleTacticalCombo);
			if (valueOrDefault.ToggleTacticalCombo)
			{
				int num = valueOrDefault.TacticalComboStatuses.Length;
				writer.SerializeLimitedInt32(ref num, 0, 7, BitPackingTag.ToggleTacticalComboPacket0);
				for (int i = 0; i < num; i++)
				{
					GStruct239.Serialize(writer, ref valueOrDefault.TacticalComboStatuses[i]);
				}
			}
		}
	}

	// Token: 0x06008782 RID: 34690 RVA: 0x0049018C File Offset: 0x0048E38C
	public static void DeserializePacket(this IDataReader reader, ref GStruct238? packet)
	{
		if (!reader.ReadBool())
		{
			packet = null;
			return;
		}
		GStruct238 gstruct = default(GStruct238);
		bool flag = reader.ReadBool();
		gstruct.ToggleTacticalCombo = flag;
		int num = 0;
		reader.SerializeLimitedInt32(ref num, 0, 7, BitPackingTag.ToggleTacticalComboPacket0);
		if (flag)
		{
			gstruct.TacticalComboStatuses = new GStruct239[num];
			for (int i = 0; i < num; i++)
			{
				GStruct239.Serialize(reader, ref gstruct.TacticalComboStatuses[i]);
			}
		}
		packet = new GStruct238?(gstruct);
	}

	// Token: 0x06008783 RID: 34691 RVA: 0x0049020C File Offset: 0x0048E40C
	public static void SerializePacket(this GInterface131 writer, ref GStruct237? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			GStruct237 valueOrDefault = packet.GetValueOrDefault();
			writer.Write(valueOrDefault.IsSilent);
			int num = valueOrDefault.LightStates.Length;
			writer.SerializeLimitedInt32(ref num, 0, 7, BitPackingTag.ToggleTacticalComboPacket0);
			for (int i = 0; i < num; i++)
			{
				FirearmLightStateStruct.Serialize(writer, ref valueOrDefault.LightStates[i]);
			}
		}
	}

	// Token: 0x06008784 RID: 34692 RVA: 0x00490278 File Offset: 0x0048E478
	public static void DeserializePacket(this IDataReader reader, ref GStruct237? packet)
	{
		if (!reader.ReadBool())
		{
			packet = null;
			return;
		}
		GStruct237 gstruct = default(GStruct237);
		bool isSilent = reader.ReadBool();
		gstruct.IsSilent = isSilent;
		int num = 0;
		reader.SerializeLimitedInt32(ref num, 0, 7, BitPackingTag.ToggleTacticalComboPacket0);
		gstruct.LightStates = new FirearmLightStateStruct[num];
		for (int i = 0; i < num; i++)
		{
			FirearmLightStateStruct.Serialize(reader, ref gstruct.LightStates[i]);
		}
		packet = new GStruct237?(gstruct);
	}

	// Token: 0x06008785 RID: 34693 RVA: 0x004902F4 File Offset: 0x0048E4F4
	public static void SerializePacket(this GInterface131 writer, ref GStruct183? packet)
	{
		writer.Write(packet != null);
		if (packet != null)
		{
			GStruct183 valueOrDefault = packet.GetValueOrDefault();
			writer.Write(valueOrDefault.ItemId);
		}
	}

	// Token: 0x06008786 RID: 34694 RVA: 0x00490328 File Offset: 0x0048E528
	public static void DeserializePacket(this IDataReader reader, ref GStruct183? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct183?(new GStruct183
			{
				ItemId = reader.ReadString(new uint?(1600U))
			});
			return;
		}
		packet = null;
	}

	// Token: 0x06008787 RID: 34695 RVA: 0x001D254A File Offset: 0x001D074A
	public static void SerializePacket(this GInterface131 writer, ref GStruct184? packet)
	{
		writer.Write(packet != null);
	}

	// Token: 0x06008788 RID: 34696 RVA: 0x00490370 File Offset: 0x0048E570
	public static void DeserializePacket(this IDataReader reader, ref GStruct184? packet)
	{
		packet = new GStruct184?(reader.ReadBool() ? default(GStruct184) : default(GStruct184));
	}

	// Token: 0x06008789 RID: 34697 RVA: 0x004903A4 File Offset: 0x0048E5A4
	public static void SerializePacket(this GInterface131 writer, ref GStruct186? packet)
	{
		if (packet != null)
		{
			GStruct186 valueOrDefault = packet.GetValueOrDefault();
			writer.Write(valueOrDefault.CutsceneSceneNameHash);
			writer.Write(valueOrDefault.CutsceneID);
			writer.Write(valueOrDefault.IsStarted);
			writer.Write(valueOrDefault.TransformPosition);
		}
	}

	// Token: 0x0600878A RID: 34698 RVA: 0x004903F0 File Offset: 0x0048E5F0
	public static void DeserializePacket(this IDataReader reader, ref GStruct186? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct186?(new GStruct186
			{
				CutsceneSceneNameHash = reader.ReadInt32(),
				CutsceneID = reader.ReadInt32(),
				IsStarted = reader.ReadBool(),
				TransformPosition = reader.ReadVector3()
			});
			return;
		}
		packet = null;
	}

	// Token: 0x0600878B RID: 34699 RVA: 0x00490458 File Offset: 0x0048E658
	public static void SerializePacket(this GInterface131 writer, ref GStruct185? packet)
	{
		if (packet != null)
		{
			GStruct185 valueOrDefault = packet.GetValueOrDefault();
			writer.Write(valueOrDefault.origin);
			writer.Write(valueOrDefault.direction);
		}
	}

	// Token: 0x0600878C RID: 34700 RVA: 0x0049048C File Offset: 0x0048E68C
	public static void DeserializePacket(this IDataReader reader, ref GStruct185? packet)
	{
		if (reader.ReadBool())
		{
			packet = new GStruct185?(new GStruct185
			{
				origin = reader.ReadVector3(),
				direction = reader.ReadVector3()
			});
			return;
		}
		packet = null;
	}

	// Token: 0x0600878D RID: 34701 RVA: 0x004904D8 File Offset: 0x0048E6D8
	public static void SerializePacket(this GInterface131 writer, ref GStruct387? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct387 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.Iteration);
		writer.Write(valueOrDefault.Position);
		writer.Write<SyncPositionReason>(valueOrDefault.Reason);
	}

	// Token: 0x0600878E RID: 34702 RVA: 0x00490528 File Offset: 0x0048E728
	public static GStruct387? DeserializeSyncPositionPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct387?(new GStruct387
		{
			Iteration = reader.ReadByte(),
			Position = reader.ReadVector3(),
			Reason = reader.ReadEnum<SyncPositionReason>()
		});
	}

	// Token: 0x0600878F RID: 34703 RVA: 0x001D2558 File Offset: 0x001D0758
	public static GClass2244 DeserializeCommonPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return GClass2244.Deserialize(reader);
	}

	// Token: 0x06008790 RID: 34704 RVA: 0x0049057C File Offset: 0x0048E77C
	public static void SerializePacket(this GInterface131 writer, ref GStruct389? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct389 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.Hash);
		writer.Write(valueOrDefault.PrimarySlotHash);
		writer.Write(valueOrDefault.PrimarySlotMagHash);
		writer.Write(valueOrDefault.PrimarySlotChamberHash);
		writer.Write(valueOrDefault.SecondarySlotHash);
		writer.Write(valueOrDefault.SecondarySlotMagHash);
		writer.Write(valueOrDefault.SecondarySlotChamberHash);
		writer.Write(valueOrDefault.PistolSlotHash);
		writer.Write(valueOrDefault.PistolSlotMagHash);
		writer.Write(valueOrDefault.PistolSlotChamberHash);
		writer.Write(valueOrDefault.VestSlotHash);
		writer.Write(valueOrDefault.BackpackSlotHash);
		writer.Write(valueOrDefault.SafeContainerSlotHash);
		writer.Write(valueOrDefault.PocketsSlotHash);
	}

	// Token: 0x06008791 RID: 34705 RVA: 0x00490650 File Offset: 0x0048E850
	public static GStruct389? DeserializeInventoryHashPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct389?(new GStruct389
		{
			Hash = reader.ReadInt32(),
			PrimarySlotHash = reader.ReadInt32(),
			PrimarySlotMagHash = reader.ReadInt32(),
			PrimarySlotChamberHash = reader.ReadInt32(),
			SecondarySlotHash = reader.ReadInt32(),
			SecondarySlotMagHash = reader.ReadInt32(),
			SecondarySlotChamberHash = reader.ReadInt32(),
			PistolSlotHash = reader.ReadInt32(),
			PistolSlotMagHash = reader.ReadInt32(),
			PistolSlotChamberHash = reader.ReadInt32(),
			VestSlotHash = reader.ReadInt32(),
			BackpackSlotHash = reader.ReadInt32(),
			SafeContainerSlotHash = reader.ReadInt32(),
			PocketsSlotHash = reader.ReadInt32()
		});
	}

	// Token: 0x06008792 RID: 34706 RVA: 0x00490734 File Offset: 0x0048E934
	public static void SerializePacket(this GInterface131 writer, ref GStruct390? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct390 valueOrDefault = packet.GetValueOrDefault();
		writer.WriteBytesAndSize(valueOrDefault.Bytes);
	}

	// Token: 0x06008793 RID: 34707 RVA: 0x0049076C File Offset: 0x0048E96C
	public static GStruct390? DeserializeDeathInventorySyncPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct390?(new GStruct390
		{
			Bytes = reader.ReadBytesAlloc(new uint?(1600U))
		});
	}

	// Token: 0x06008794 RID: 34708 RVA: 0x004907B0 File Offset: 0x0048E9B0
	public static void SerializePacket(this GInterface131 writer, ref GStruct269? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct269 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.ClientShots.Length);
		for (int i = 0; i < valueOrDefault.ClientShots.Length; i++)
		{
			NetworkPlayer.ClientShot clientShot = valueOrDefault.ClientShots[i];
			writer.Write(clientShot.Approved);
			writer.Write(clientShot.BodyPart);
			writer.Write(clientShot.Damage);
			writer.Write(clientShot.LeftBodyPartHealth);
			writer.Write(clientShot.TargetName);
		}
		writer.Serialize(valueOrDefault.Nested, new GClass2084.GDelegate67<GStruct269>(GClass2084.SerializePacket));
	}

	// Token: 0x06008795 RID: 34709 RVA: 0x0049085C File Offset: 0x0048EA5C
	public static GStruct269? DeserializeAcceptHitDebugDataPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		int num = reader.ReadInt32();
		NetworkPlayer.ClientShot[] array = new NetworkPlayer.ClientShot[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = new NetworkPlayer.ClientShot
			{
				Approved = reader.ReadBool(),
				BodyPart = reader.ReadInt32(),
				Damage = reader.ReadFloat(),
				LeftBodyPartHealth = reader.ReadFloat(),
				TargetName = reader.ReadString(new uint?(1600U))
			};
		}
		return new GStruct269?(new GStruct269
		{
			ClientShots = array,
			Nested = reader.Deserialize(new GClass2084.GDelegate68<GStruct269>(GClass2084.DeserializeAcceptHitDebugDataPacket))
		});
	}

	// Token: 0x06008796 RID: 34710 RVA: 0x00490924 File Offset: 0x0048EB24
	public static void SerializePacket(this GInterface131 writer, ref GStruct270? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		writer.Write(packet.Value.ProgressData.ConditionalIdHash);
		GStruct382<GStruct274> conditions = packet.Value.ProgressData.Conditions;
		writer.WriteLimitedInt32(conditions.Length, 0, 64, BitPackingTag.HandsChangePacket22);
		for (int i = 0; i < conditions.Length; i++)
		{
			GStruct274 gstruct = conditions[i];
			writer.Serialize(ref gstruct);
		}
		writer.Serialize(packet.Value.Nested, new GClass2084.GDelegate67<GStruct270>(GClass2084.SerializePacket));
	}

	// Token: 0x06008797 RID: 34711 RVA: 0x004909C4 File Offset: 0x0048EBC4
	public static GStruct270? DeserializeConditionValueChangedPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		int conditionalIdHash = reader.ReadInt32();
		int num = reader.ReadLimitedInt32(0, 64);
		GStruct382<GStruct274> conditions = default(GStruct382<GStruct274>);
		for (int i = 0; i < num; i++)
		{
			GStruct274 item = default(GStruct274);
			reader.Serialize(ref item);
			conditions.Add(item);
		}
		return new GStruct270?(new GStruct270
		{
			ProgressData = new GStruct273
			{
				ConditionalIdHash = conditionalIdHash,
				Conditions = conditions
			},
			Nested = reader.Deserialize(new GClass2084.GDelegate68<GStruct270>(GClass2084.DeserializeConditionValueChangedPacket))
		});
	}

	// Token: 0x06008798 RID: 34712 RVA: 0x00490A70 File Offset: 0x0048EC70
	public static void Serialize(this ISerializer stream, ref GStruct274 condition)
	{
		stream.Serialize(ref condition.ConditionId);
		stream.Serialize<EQuestStatus>(ref condition.Status);
		bool flag = condition.Value <= 15.0;
		float num = (float)condition.Value;
		stream.Serialize(ref flag);
		if (flag)
		{
			stream.SerializeLimitedFloat(ref num, -1f, 15f, 0.01f, BitPackingTag.ConditionValue1);
		}
		else
		{
			stream.SerializeLimitedFloat(ref num, 15f, 5000000f, 0.01f, BitPackingTag.ConditionValue2);
		}
		stream.Serialize(ref condition.Notify);
		if (stream.StreamMode == EBitStreamMode.Reading)
		{
			condition.Value = (double)num;
		}
	}

	// Token: 0x06008799 RID: 34713 RVA: 0x00490B14 File Offset: 0x0048ED14
	public static void SerializePacket(this GInterface131 writer, ref GStruct275? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct275 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.LocalizationKey1);
		writer.Write(valueOrDefault.LocalizationKey2);
		writer.Write(valueOrDefault.Value);
		writer.Serialize(valueOrDefault.Nested, new GClass2084.GDelegate67<GStruct275>(GClass2084.SerializePacket));
	}

	// Token: 0x0600879A RID: 34714 RVA: 0x00490B7C File Offset: 0x0048ED7C
	public static GStruct275? DeserializeShowStatNotificationPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct275?(new GStruct275
		{
			LocalizationKey1 = reader.ReadUInt32(),
			LocalizationKey2 = reader.ReadUInt32(),
			Value = reader.ReadInt32(),
			Nested = reader.Deserialize(new GClass2084.GDelegate68<GStruct275>(GClass2084.DeserializeShowStatNotificationPacket))
		});
	}

	// Token: 0x0600879B RID: 34715 RVA: 0x00490BEC File Offset: 0x0048EDEC
	public static void SerializePacket(this GInterface131 writer, ref GStruct276? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct276 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.Aggressor);
		writer.Write(valueOrDefault.AggressorMainProfileName);
		writer.Write((byte)valueOrDefault.AggressorSide);
		writer.Write((byte)valueOrDefault.ColliderType);
		writer.Write(valueOrDefault.WeaponName);
		writer.Write((byte)valueOrDefault.MemberCategory);
		writer.Write((byte)valueOrDefault.Role);
	}

	// Token: 0x0600879C RID: 34716 RVA: 0x00490C70 File Offset: 0x0048EE70
	public static GStruct276? DeserializePlayerDiedPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct276?(new GStruct276
		{
			Aggressor = reader.ReadString(new uint?(1600U)),
			AggressorMainProfileName = reader.ReadString(new uint?(1600U)),
			AggressorSide = (EPlayerSide)reader.ReadByte(),
			ColliderType = (EBodyPartColliderType)reader.ReadByte(),
			WeaponName = reader.ReadString(new uint?(1600U)),
			MemberCategory = (EMemberCategory)reader.ReadByte(),
			Role = (WildSpawnType)reader.ReadByte()
		});
	}

	// Token: 0x0600879D RID: 34717 RVA: 0x00490D18 File Offset: 0x0048EF18
	public static void SerializePacket(this GInterface131 writer, ref GStruct277? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct277 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.CallbackId);
		writer.Write(valueOrDefault.Error);
		writer.Serialize(valueOrDefault.Nested, new GClass2084.GDelegate67<GStruct277>(GClass2084.SerializePacket));
	}

	// Token: 0x0600879E RID: 34718 RVA: 0x00490D74 File Offset: 0x0048EF74
	public static GStruct277? DeserializeClientConfirmCallbackPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct277?(new GStruct277
		{
			CallbackId = reader.ReadUInt32(),
			Error = reader.ReadString(new uint?(1600U)),
			Nested = reader.Deserialize(new GClass2084.GDelegate68<GStruct277>(GClass2084.DeserializeClientConfirmCallbackPacket))
		});
	}

	// Token: 0x0600879F RID: 34719 RVA: 0x00490DE0 File Offset: 0x0048EFE0
	public static void SerializePacket(this GInterface131 writer, ref GStruct261? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct261 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.SkillId);
		writer.Write(valueOrDefault.Value);
		writer.Write(valueOrDefault.Effectiveness);
		writer.Write(valueOrDefault.PointsEarned);
		writer.Serialize(valueOrDefault.Nested, new GClass2084.GDelegate67<GStruct261>(GClass2084.SerializePacket));
	}

	// Token: 0x060087A0 RID: 34720 RVA: 0x00490E54 File Offset: 0x0048F054
	public static GStruct261? DeserializeChangeSkillExperiencePacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct261?(new GStruct261
		{
			SkillId = reader.ReadByte(),
			Value = reader.ReadFloat(),
			Effectiveness = reader.ReadFloat(),
			PointsEarned = reader.ReadFloat(),
			Nested = reader.Deserialize(new GClass2084.GDelegate68<GStruct261>(GClass2084.DeserializeChangeSkillExperiencePacket))
		});
	}

	// Token: 0x060087A1 RID: 34721 RVA: 0x00490ED0 File Offset: 0x0048F0D0
	public static void SerializePacket(this GInterface131 writer, ref GStruct262? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct262 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.GroupName);
		writer.Write(valueOrDefault.Value);
		writer.Serialize(valueOrDefault.Nested, new GClass2084.GDelegate67<GStruct262>(GClass2084.SerializePacket));
	}

	// Token: 0x060087A2 RID: 34722 RVA: 0x00490F2C File Offset: 0x0048F12C
	public static GStruct262? DeserializeChangeMasteringLevelPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct262?(new GStruct262
		{
			GroupName = reader.ReadString(new uint?(1600U)),
			Value = reader.ReadFloat(),
			Nested = reader.Deserialize(new GClass2084.GDelegate68<GStruct262>(GClass2084.DeserializeChangeMasteringLevelPacket))
		});
	}

	// Token: 0x060087A3 RID: 34723 RVA: 0x00490F98 File Offset: 0x0048F198
	public static void SerializePacket(this GInterface131 writer, ref GStruct263? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct263 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.Value);
	}

	// Token: 0x060087A4 RID: 34724 RVA: 0x00490FD0 File Offset: 0x0048F1D0
	public static GStruct263? DeserializeSwitchRenderersPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct263?(new GStruct263
		{
			Value = reader.ReadBool()
		});
	}

	// Token: 0x060087A5 RID: 34725 RVA: 0x0049100C File Offset: 0x0048F20C
	public static void SerializePacket(this GInterface131 writer, ref GStruct264? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct264 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.TraderId);
		writer.Write(valueOrDefault.Standing);
		writer.Serialize(valueOrDefault.Nested, new GClass2084.GDelegate67<GStruct264>(GClass2084.SerializePacket));
	}

	// Token: 0x060087A6 RID: 34726 RVA: 0x001D256A File Offset: 0x001D076A
	public static void SerializePacket(this GInterface131 writer, ref GStruct265? packet)
	{
		writer.Write(false);
	}

	// Token: 0x060087A7 RID: 34727 RVA: 0x00491068 File Offset: 0x0048F268
	public static void SerializePacket(this GInterface131 writer, ref GStruct266? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct266 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.IsEncoded);
		writer.Write<RadioTransmitterStatus>(valueOrDefault.Status);
		writer.Write(valueOrDefault.IsAggressor);
	}

	// Token: 0x060087A8 RID: 34728 RVA: 0x004910B8 File Offset: 0x0048F2B8
	public static void SerializePacket(this GInterface131 writer, ref GStruct179? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct179 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.AllowedPlayers.Length);
		for (int i = 0; i < valueOrDefault.AllowedPlayers.Length; i++)
		{
			GStruct434 gstruct = valueOrDefault.AllowedPlayers[i];
			writer.Write(gstruct.Nickname);
			writer.Write<RadioTransmitterStatus>(gstruct.Status);
		}
		writer.Write(valueOrDefault.UnallowedPlayers.Length);
		for (int j = 0; j < valueOrDefault.UnallowedPlayers.Length; j++)
		{
			GStruct434 gstruct2 = valueOrDefault.UnallowedPlayers[j];
			writer.Write(gstruct2.Nickname);
			writer.Write<RadioTransmitterStatus>(gstruct2.Status);
		}
	}

	// Token: 0x060087A9 RID: 34729 RVA: 0x00491170 File Offset: 0x0048F370
	public static void SerializePacket(this GInterface131 writer, ref GStruct267? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct267 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.Active);
	}

	// Token: 0x060087AA RID: 34730 RVA: 0x004911A8 File Offset: 0x0048F3A8
	public static GStruct264? DeserializeTradersInfoPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct264?(new GStruct264
		{
			TraderId = reader.ReadString(new uint?(1600U)),
			Standing = reader.ReadDouble(),
			Nested = reader.Deserialize(new GClass2084.GDelegate68<GStruct264>(GClass2084.DeserializeTradersInfoPacket))
		});
	}

	// Token: 0x060087AB RID: 34731 RVA: 0x00491214 File Offset: 0x0048F414
	public static GStruct265? DeserializeStringNotificationPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct265?(new GStruct265
		{
			Message = reader.ReadString(new uint?(1600U)),
			Nested = reader.Deserialize(new GClass2084.GDelegate68<GStruct265>(GClass2084.DeserializeStringNotificationPacket))
		});
	}

	// Token: 0x060087AC RID: 34732 RVA: 0x00491274 File Offset: 0x0048F474
	public static GStruct266? DeserializeRadioTransmitterPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct266?(new GStruct266
		{
			IsEncoded = reader.ReadBool(),
			Status = reader.ReadEnum<RadioTransmitterStatus>(),
			IsAggressor = reader.ReadBool()
		});
	}

	// Token: 0x060087AD RID: 34733 RVA: 0x004912C8 File Offset: 0x0048F4C8
	public static GStruct179? DeserializeLighthouseTraderZonePacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		int num = reader.ReadInt32();
		GStruct434[] array = new GStruct434[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = new GStruct434
			{
				Nickname = reader.ReadString(new uint?(1600U)),
				Status = reader.ReadEnum<RadioTransmitterStatus>()
			};
		}
		int num2 = reader.ReadInt32();
		GStruct434[] array2 = new GStruct434[num2];
		for (int j = 0; j < num2; j++)
		{
			array2[j] = new GStruct434
			{
				Nickname = reader.ReadString(new uint?(1600U)),
				Status = reader.ReadEnum<RadioTransmitterStatus>()
			};
		}
		return new GStruct179?(new GStruct179
		{
			AllowedPlayers = array,
			UnallowedPlayers = array2
		});
	}

	// Token: 0x060087AE RID: 34734 RVA: 0x004913B0 File Offset: 0x0048F5B0
	public static GStruct267? DeserializeighthouseTraderZoneDebugToolPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct267?(new GStruct267
		{
			Active = reader.ReadBool()
		});
	}

	// Token: 0x060087AF RID: 34735 RVA: 0x004913EC File Offset: 0x0048F5EC
	public static void SerializePacket(this GInterface131 writer, ref GStruct278? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct278 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.WeaponId);
		writer.Write(valueOrDefault.LastShotTime);
		writer.Write(valueOrDefault.LastOverheat);
		writer.Write(valueOrDefault.SlideOnOverheatReached);
	}

	// Token: 0x060087B0 RID: 34736 RVA: 0x00491448 File Offset: 0x0048F648
	public static GStruct278? DeserializeWeaponOverheatPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct278?(new GStruct278
		{
			WeaponId = reader.ReadString(new uint?(1600U)),
			LastShotTime = reader.ReadFloat(),
			LastOverheat = reader.ReadFloat(),
			SlideOnOverheatReached = reader.ReadBool()
		});
	}

	// Token: 0x060087B1 RID: 34737 RVA: 0x004914B4 File Offset: 0x0048F6B4
	public static void SerializePacket(this GInterface131 writer, ref PlayerInteractPacket? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		PlayerInteractPacket valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.HasInteraction);
		writer.Write((byte)valueOrDefault.InteractionType);
		writer.Write(valueOrDefault.SideId);
		writer.Write(valueOrDefault.SlotId);
		writer.Write(valueOrDefault.Fast);
	}

	// Token: 0x060087B2 RID: 34738 RVA: 0x0049151C File Offset: 0x0048F71C
	public static PlayerInteractPacket? DeserializeInteractWithBtrPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new PlayerInteractPacket?(new PlayerInteractPacket
		{
			HasInteraction = reader.ReadBool(),
			InteractionType = (EInteractionType)reader.ReadByte(),
			SideId = reader.ReadByte(),
			SlotId = reader.ReadByte(),
			Fast = reader.ReadBool()
		});
	}

	// Token: 0x060087B3 RID: 34739 RVA: 0x0049158C File Offset: 0x0048F78C
	public static void SerializePacket(this GInterface131 writer, ref GStruct216? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct216 valueOrDefault = packet.GetValueOrDefault();
		writer.Write(valueOrDefault.HasInteraction);
		writer.Write(valueOrDefault.Id);
	}

	// Token: 0x060087B4 RID: 34740 RVA: 0x004915D0 File Offset: 0x0048F7D0
	public static GStruct216? DeserializeInteractWithTripwirePacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new GStruct216?(new GStruct216
		{
			HasInteraction = reader.ReadBool(),
			Id = reader.ReadInt32()
		});
	}

	// Token: 0x020029FC RID: 10748
	// (Invoke) Token: 0x06012843 RID: 75843
	public delegate void GDelegate67<T>(GInterface131 writer, ref T? t) where T : struct;

	// Token: 0x020029FD RID: 10749
	// (Invoke) Token: 0x06012847 RID: 75847
	public delegate T? GDelegate68<T>(IDataReader reader) where T : struct;
}
