using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F3E RID: 3902
public class GClass1690 : GInterface382
{
	// Token: 0x1700119F RID: 4511
	// (get) Token: 0x06007A2E RID: 31278 RVA: 0x001C9B79 File Offset: 0x001C7D79
	// (set) Token: 0x06007A2F RID: 31279 RVA: 0x001C9B81 File Offset: 0x001C7D81
	public float PastTime { get; set; }

	// Token: 0x170011A0 RID: 4512
	// (get) Token: 0x06007A30 RID: 31280 RVA: 0x001C9B8A File Offset: 0x001C7D8A
	// (set) Token: 0x06007A31 RID: 31281 RVA: 0x001C9B92 File Offset: 0x001C7D92
	public int SessionSeconds { get; set; }

	// Token: 0x06007A32 RID: 31282 RVA: 0x001C9B9B File Offset: 0x001C7D9B
	public GClass1690()
	{
	}

	// Token: 0x06007A33 RID: 31283 RVA: 0x001C9BA3 File Offset: 0x001C7DA3
	public GClass1690(float pastTime, int sessionSeconds)
	{
		this.PastTime = pastTime;
		this.SessionSeconds = sessionSeconds;
	}

	// Token: 0x06007A34 RID: 31284 RVA: 0x001C9BB9 File Offset: 0x001C7DB9
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteFloat(this.PastTime);
		writer.WriteInt(this.SessionSeconds);
	}

	// Token: 0x06007A35 RID: 31285 RVA: 0x001C9BD3 File Offset: 0x001C7DD3
	public void Deserialize(EFTReaderClass reader)
	{
		this.PastTime = reader.ReadFloat();
		this.SessionSeconds = reader.ReadInt();
	}

	// Token: 0x040066E4 RID: 26340
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x040066E5 RID: 26341
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;
}
