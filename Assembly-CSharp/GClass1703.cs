using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F4B RID: 3915
public class GClass1703 : GInterface382
{
	// Token: 0x170011B2 RID: 4530
	// (get) Token: 0x06007A8A RID: 31370 RVA: 0x001C9FFC File Offset: 0x001C81FC
	// (set) Token: 0x06007A8B RID: 31371 RVA: 0x001CA004 File Offset: 0x001C8204
	public int ShellingFinished { get; set; }

	// Token: 0x170011B3 RID: 4531
	// (get) Token: 0x06007A8C RID: 31372 RVA: 0x001CA00D File Offset: 0x001C820D
	// (set) Token: 0x06007A8D RID: 31373 RVA: 0x001CA015 File Offset: 0x001C8215
	public int TimeToNextShelling { get; set; }

	// Token: 0x06007A8E RID: 31374 RVA: 0x001CA01E File Offset: 0x001C821E
	public GClass1703()
	{
	}

	// Token: 0x06007A8F RID: 31375 RVA: 0x001CA026 File Offset: 0x001C8226
	public GClass1703(int shellingFinished, int timeToNextShelling)
	{
		this.ShellingFinished = shellingFinished;
		this.TimeToNextShelling = timeToNextShelling;
	}

	// Token: 0x06007A90 RID: 31376 RVA: 0x001CA03C File Offset: 0x001C823C
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.ShellingFinished);
		writer.WriteInt(this.TimeToNextShelling);
	}

	// Token: 0x06007A91 RID: 31377 RVA: 0x001CA056 File Offset: 0x001C8256
	public void Deserialize(EFTReaderClass reader)
	{
		this.ShellingFinished = reader.ReadInt();
		this.TimeToNextShelling = reader.ReadInt();
	}

	// Token: 0x040066F7 RID: 26359
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x040066F8 RID: 26360
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;
}
