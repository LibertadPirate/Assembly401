using System;

// Token: 0x0200180B RID: 6155
public abstract class GClass2988
{
	// Token: 0x0600C1CB RID: 49611 RVA: 0x001F890A File Offset: 0x001F6B0A
	public static void Serialize(this ISerializer stream, ref GStruct367 packet)
	{
		stream.Serialize(ref packet.Toggle);
		if (packet.Toggle)
		{
			stream.Serialize(ref packet.Status);
		}
	}
}
