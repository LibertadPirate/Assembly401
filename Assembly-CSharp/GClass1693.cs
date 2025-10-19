using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F41 RID: 3905
public class GClass1693 : GInterface382
{
	// Token: 0x170011A5 RID: 4517
	// (get) Token: 0x06007A46 RID: 31302 RVA: 0x001C9CD6 File Offset: 0x001C7ED6
	// (set) Token: 0x06007A47 RID: 31303 RVA: 0x001C9CDE File Offset: 0x001C7EDE
	public byte[] Data { get; set; }

	// Token: 0x06007A48 RID: 31304 RVA: 0x001C9CE7 File Offset: 0x001C7EE7
	public GClass1693()
	{
	}

	// Token: 0x06007A49 RID: 31305 RVA: 0x001C9CEF File Offset: 0x001C7EEF
	public GClass1693(byte[] data)
	{
		this.Data = data;
	}

	// Token: 0x06007A4A RID: 31306 RVA: 0x001C9CFE File Offset: 0x001C7EFE
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBytesAndSize(this.Data, 0, this.Data.Length);
	}

	// Token: 0x06007A4B RID: 31307 RVA: 0x001C9D15 File Offset: 0x001C7F15
	public void Deserialize(EFTReaderClass reader)
	{
		this.Data = reader.ReadBytesAndSize();
	}

	// Token: 0x040066EA RID: 26346
	[CompilerGenerated]
	[NonSerialized]
	public byte[] Byte_0;
}
