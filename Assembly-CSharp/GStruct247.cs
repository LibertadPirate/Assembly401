using System;
using BitPacking;

// Token: 0x02001103 RID: 4355
public struct GStruct247
{
	// Token: 0x06008749 RID: 34633 RVA: 0x0048F52C File Offset: 0x0048D72C
	public static void Serialize(ISerializer stream, ref GStruct247 packet)
	{
		stream.Serialize(ref packet.Reload);
		if (packet.Reload)
		{
			int num = (packet.AmmoIds == null) ? 0 : packet.AmmoIds.Length;
			stream.SerializeLimitedInt32(ref num, 0, 63, BitPackingTag.AmmoIdsLength);
			if (packet.AmmoIds == null && num > 0)
			{
				packet.AmmoIds = new string[num];
			}
			for (int i = 0; i < num; i++)
			{
				stream.SerializeLimitedString(ref packet.AmmoIds[i], ' ', 'z', BitPackingTag.ReloadWithAmmoAmmoIds, new uint?(1600U));
			}
			stream.SerializeBytesAndSize(ref packet.LocationDescription, new uint?(1600U));
		}
	}

	// Token: 0x04007109 RID: 28937
	[NonSerialized]
	public const int Int_0 = 63;

	// Token: 0x0400710A RID: 28938
	public bool Reload;

	// Token: 0x0400710B RID: 28939
	public string[] AmmoIds;

	// Token: 0x0400710C RID: 28940
	public byte[] LocationDescription;
}
