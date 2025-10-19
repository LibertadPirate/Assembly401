using System;

// Token: 0x020010FC RID: 4348
public struct GStruct240
{
	// Token: 0x06008734 RID: 34612 RVA: 0x001D21E0 File Offset: 0x001D03E0
	public static void Serialize(ISerializer stream, ref GStruct240 packet)
	{
		stream.Serialize(ref packet.ChangeLauncherRange);
		if (packet.ChangeLauncherRange)
		{
			stream.Serialize(ref packet.RangeValue);
			stream.Serialize(ref packet.LastRangeValue);
		}
	}

	// Token: 0x040070D5 RID: 28885
	public bool ChangeLauncherRange;

	// Token: 0x040070D6 RID: 28886
	public int RangeValue;

	// Token: 0x040070D7 RID: 28887
	public int LastRangeValue;
}
