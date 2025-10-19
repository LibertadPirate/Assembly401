using System;
using BitPacking;

// Token: 0x02001810 RID: 6160
public abstract class GClass2993
{
	// Token: 0x0600C1D0 RID: 49616 RVA: 0x00540900 File Offset: 0x0053EB00
	public static void Serialize(this ISerializer writer, ref GStruct381 info)
	{
		writer.Serialize(ref info.Reload);
		if (info.Reload)
		{
			int num = 0;
			if (writer.StreamMode == EBitStreamMode.Writing)
			{
				num = info.AmmoIds.Length;
			}
			writer.SerializeLimitedInt32(ref num, 0, 15, BitPackingTag.HandsChangePacket12);
			if (writer.StreamMode == EBitStreamMode.Reading)
			{
				info.AmmoIds = new string[num];
			}
			for (int i = 0; i < info.AmmoIds.Length; i++)
			{
				writer.SerializeLimitedString(ref info.AmmoIds[i], ' ', 'z', BitPackingTag.LauncherReloadInfoAmmoIds, new uint?(1600U));
			}
		}
	}

	// Token: 0x040099CB RID: 39371
	[NonSerialized]
	public const int Int_0 = 15;
}
