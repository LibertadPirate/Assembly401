using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F4C RID: 3916
public class GClass1704 : GInterface382
{
	// Token: 0x170011B4 RID: 4532
	// (get) Token: 0x06007A92 RID: 31378 RVA: 0x001CA070 File Offset: 0x001C8270
	// (set) Token: 0x06007A93 RID: 31379 RVA: 0x001CA078 File Offset: 0x001C8278
	public byte[] Data { get; set; }

	// Token: 0x06007A94 RID: 31380 RVA: 0x001CA081 File Offset: 0x001C8281
	public GClass1704()
	{
	}

	// Token: 0x06007A95 RID: 31381 RVA: 0x001CA089 File Offset: 0x001C8289
	public GClass1704(byte[] data)
	{
		this.Data = data;
	}

	// Token: 0x06007A96 RID: 31382 RVA: 0x001CA098 File Offset: 0x001C8298
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBytesAndSize(this.Data, 0, this.Data.Length);
	}

	// Token: 0x06007A97 RID: 31383 RVA: 0x001CA0AF File Offset: 0x001C82AF
	public void Deserialize(EFTReaderClass reader)
	{
		this.Data = reader.ReadBytesAndSize();
	}

	// Token: 0x040066F9 RID: 26361
	[CompilerGenerated]
	[NonSerialized]
	public byte[] Byte_0;
}
