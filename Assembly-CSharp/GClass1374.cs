using System;

// Token: 0x02000D23 RID: 3363
public abstract class GClass1374
{
	// Token: 0x060068AF RID: 26799 RVA: 0x001BDB1C File Offset: 0x001BBD1C
	public static void Serialize(this ISerializer stream, ref float value, GStruct136 settings)
	{
		stream.SerializeLimitedFloat(ref value, settings.Min, settings.Max, settings.Resolution, settings.Tag);
	}

	// Token: 0x060068B0 RID: 26800 RVA: 0x001BDB3D File Offset: 0x001BBD3D
	public static void Serialize(this ISerializer stream, ref int value, GStruct137 settings)
	{
		stream.SerializeLimitedInt32(ref value, settings.Min, settings.Max, settings.Tag);
	}
}
