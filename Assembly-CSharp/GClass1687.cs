using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F3B RID: 3899
public class GClass1687 : GInterface382
{
	// Token: 0x17001198 RID: 4504
	// (get) Token: 0x06007A14 RID: 31252 RVA: 0x001C99ED File Offset: 0x001C7BED
	// (set) Token: 0x06007A15 RID: 31253 RVA: 0x001C99F5 File Offset: 0x001C7BF5
	public ushort ActivitiesCounter { get; set; }

	// Token: 0x17001199 RID: 4505
	// (get) Token: 0x06007A16 RID: 31254 RVA: 0x001C99FE File Offset: 0x001C7BFE
	// (set) Token: 0x06007A17 RID: 31255 RVA: 0x001C9A06 File Offset: 0x001C7C06
	public ushort MinCounter { get; set; }

	// Token: 0x1700119A RID: 4506
	// (get) Token: 0x06007A18 RID: 31256 RVA: 0x001C9A0F File Offset: 0x001C7C0F
	// (set) Token: 0x06007A19 RID: 31257 RVA: 0x001C9A17 File Offset: 0x001C7C17
	public int Seconds { get; set; }

	// Token: 0x06007A1A RID: 31258 RVA: 0x001C9A20 File Offset: 0x001C7C20
	public GClass1687()
	{
	}

	// Token: 0x06007A1B RID: 31259 RVA: 0x001C9A28 File Offset: 0x001C7C28
	public GClass1687(ushort activitiesCounter, ushort minCounter, int seconds)
	{
		this.ActivitiesCounter = activitiesCounter;
		this.MinCounter = minCounter;
		this.Seconds = seconds;
	}

	// Token: 0x06007A1C RID: 31260 RVA: 0x001C9A45 File Offset: 0x001C7C45
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteUShort(this.ActivitiesCounter);
		writer.WriteUShort(this.MinCounter);
		writer.WriteInt(this.Seconds);
	}

	// Token: 0x06007A1D RID: 31261 RVA: 0x001C9A6B File Offset: 0x001C7C6B
	public void Deserialize(EFTReaderClass reader)
	{
		this.ActivitiesCounter = reader.ReadUShort();
		this.MinCounter = reader.ReadUShort();
		this.Seconds = reader.ReadInt();
	}

	// Token: 0x040066DD RID: 26333
	[CompilerGenerated]
	[NonSerialized]
	public ushort Ushort_0;

	// Token: 0x040066DE RID: 26334
	[CompilerGenerated]
	[NonSerialized]
	public ushort Ushort_1;

	// Token: 0x040066DF RID: 26335
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;
}
