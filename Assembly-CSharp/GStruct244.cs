using System;

// Token: 0x02001100 RID: 4352
public struct GStruct244
{
	// Token: 0x0600873E RID: 34622 RVA: 0x001D221C File Offset: 0x001D041C
	public static void Serialize(ISerializer stream, ref GStruct244 packet)
	{
		stream.Serialize(ref packet.HasNewValue);
		if (packet.HasNewValue)
		{
			stream.Serialize(ref packet.LeftStanceState);
		}
	}

	// Token: 0x04007102 RID: 28930
	public bool HasNewValue;

	// Token: 0x04007103 RID: 28931
	public bool LeftStanceState;
}
