using System;
using BitPacking;

// Token: 0x02001105 RID: 4357
public struct GStruct249
{
	// Token: 0x0600874B RID: 34635 RVA: 0x001D230F File Offset: 0x001D050F
	public static void Serialize(ISerializer serializer, ref GStruct249 magStatus)
	{
		serializer.Serialize(ref magStatus.StatusChanged);
		if (magStatus.StatusChanged)
		{
			serializer.SerializeLimitedInt32(ref magStatus.CamoraIndex, 0, 6, BitPackingTag.CamoraIndex);
			serializer.Serialize(ref magStatus.HammerClosed);
		}
	}

	// Token: 0x0400710F RID: 28943
	[NonSerialized]
	public const int Int_0 = 6;

	// Token: 0x04007110 RID: 28944
	public bool StatusChanged;

	// Token: 0x04007111 RID: 28945
	public int CamoraIndex;

	// Token: 0x04007112 RID: 28946
	public bool HammerClosed;
}
