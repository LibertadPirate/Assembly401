using System;
using BitPacking;

// Token: 0x020011C8 RID: 4552
public struct GStruct268
{
	// Token: 0x06008F04 RID: 36612 RVA: 0x001D7CB6 File Offset: 0x001D5EB6
	public static void DeserializeDiffUsing(IDataReader reader, ref GStruct268 current)
	{
		current.WeaponOverlap = reader.ReadLimitedFloat(0f, 1f, 0.2f);
	}

	// Token: 0x06008F05 RID: 36613 RVA: 0x001D7CD3 File Offset: 0x001D5ED3
	public static void SerializeDiffUsing(GInterface131 writer, ref GStruct268 current)
	{
		writer.WriteLimitedFloat(current.WeaponOverlap, 0f, 1f, 0.2f, BitPackingTag.WeaponOverlap);
	}

	// Token: 0x040076B0 RID: 30384
	public float WeaponOverlap;
}
