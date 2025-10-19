using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F4A RID: 3914
public class GClass1702 : GInterface382
{
	// Token: 0x170011B0 RID: 4528
	// (get) Token: 0x06007A82 RID: 31362 RVA: 0x001C9F7F File Offset: 0x001C817F
	// (set) Token: 0x06007A83 RID: 31363 RVA: 0x001C9F87 File Offset: 0x001C8187
	public string Id { get; set; }

	// Token: 0x170011B1 RID: 4529
	// (get) Token: 0x06007A84 RID: 31364 RVA: 0x001C9F90 File Offset: 0x001C8190
	// (set) Token: 0x06007A85 RID: 31365 RVA: 0x001C9F98 File Offset: 0x001C8198
	public byte[] Data { get; set; }

	// Token: 0x06007A86 RID: 31366 RVA: 0x001C9FA1 File Offset: 0x001C81A1
	public GClass1702()
	{
	}

	// Token: 0x06007A87 RID: 31367 RVA: 0x001C9FA9 File Offset: 0x001C81A9
	public GClass1702(string id, byte[] data)
	{
		this.Id = id;
		this.Data = data;
	}

	// Token: 0x06007A88 RID: 31368 RVA: 0x001C9FBF File Offset: 0x001C81BF
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.Id);
		writer.WriteBytesAndSize(this.Data, 0, this.Data.Length);
	}

	// Token: 0x06007A89 RID: 31369 RVA: 0x001C9FE2 File Offset: 0x001C81E2
	public void Deserialize(EFTReaderClass reader)
	{
		this.Id = reader.ReadString();
		this.Data = reader.ReadBytesAndSize();
	}

	// Token: 0x040066F5 RID: 26357
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x040066F6 RID: 26358
	[CompilerGenerated]
	[NonSerialized]
	public byte[] Byte_0;
}
