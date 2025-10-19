using System;

// Token: 0x02001D30 RID: 7472
public abstract class GClass3724
{
	// Token: 0x0600E4D3 RID: 58579 RVA: 0x00210233 File Offset: 0x0020E433
	public static void Serialize(this GClass3723 setupInfo, EFTWriterClass writer)
	{
		writer.WriteInt(setupInfo.Count);
		writer.WriteInt(setupInfo.Seed);
		writer.WriteInt(setupInfo.Index);
	}

	// Token: 0x0600E4D4 RID: 58580 RVA: 0x00210259 File Offset: 0x0020E459
	public static void Deserialize(this GClass3723 setupInfo, EFTReaderClass reader)
	{
		setupInfo.Count = reader.ReadInt();
		setupInfo.Seed = reader.ReadInt();
		setupInfo.Index = reader.ReadInt();
	}
}
