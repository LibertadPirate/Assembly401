using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F35 RID: 3893
public class GClass1681 : GInterface382
{
	// Token: 0x1700118E RID: 4494
	// (get) Token: 0x060079E8 RID: 31208 RVA: 0x001C9795 File Offset: 0x001C7995
	// (set) Token: 0x060079E9 RID: 31209 RVA: 0x001C979D File Offset: 0x001C799D
	public int PlayerId { get; set; }

	// Token: 0x060079EA RID: 31210 RVA: 0x001C97A6 File Offset: 0x001C79A6
	public GClass1681()
	{
	}

	// Token: 0x060079EB RID: 31211 RVA: 0x001C97AE File Offset: 0x001C79AE
	public GClass1681(int playerId)
	{
		this.PlayerId = playerId;
	}

	// Token: 0x060079EC RID: 31212 RVA: 0x001C97BD File Offset: 0x001C79BD
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.PlayerId);
	}

	// Token: 0x060079ED RID: 31213 RVA: 0x001C97CB File Offset: 0x001C79CB
	public void Deserialize(EFTReaderClass reader)
	{
		this.PlayerId = reader.ReadInt();
	}

	// Token: 0x040066D3 RID: 26323
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;
}
