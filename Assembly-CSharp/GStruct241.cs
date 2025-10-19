using System;
using BitPacking;

// Token: 0x020010FD RID: 4349
public struct GStruct241
{
	// Token: 0x06008735 RID: 34613 RVA: 0x0048EBE0 File Offset: 0x0048CDE0
	public static void Serialize(ISerializer stream, ref GStruct241 packet)
	{
		stream.Serialize(ref packet.ChangeSightMode);
		if (packet.ChangeSightMode)
		{
			int num = (stream.StreamMode == EBitStreamMode.Writing) ? packet.SightModeStatuses.Length : 0;
			stream.SerializeLimitedInt32(ref num, 0, 7, BitPackingTag.SightsModePacketLength);
			if (stream.StreamMode == EBitStreamMode.Reading)
			{
				packet.SightModeStatuses = new GStruct242[num];
			}
			for (int i = 0; i < num; i++)
			{
				GStruct242.Serialize(stream, ref packet.SightModeStatuses[i]);
			}
		}
	}

	// Token: 0x040070D8 RID: 28888
	public bool ChangeSightMode;

	// Token: 0x040070D9 RID: 28889
	public GStruct242[] SightModeStatuses;
}
