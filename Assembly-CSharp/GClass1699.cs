using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02000F47 RID: 3911
public class GClass1699 : GInterface382
{
	// Token: 0x170011AD RID: 4525
	// (get) Token: 0x06007A6E RID: 31342 RVA: 0x001C9EEC File Offset: 0x001C80EC
	// (set) Token: 0x06007A6F RID: 31343 RVA: 0x001C9EF4 File Offset: 0x001C80F4
	public GStruct180 Data { get; set; }

	// Token: 0x06007A70 RID: 31344 RVA: 0x001C9EFD File Offset: 0x001C80FD
	public GClass1699()
	{
	}

	// Token: 0x06007A71 RID: 31345 RVA: 0x001C9F05 File Offset: 0x001C8105
	public GClass1699(GStruct180 data)
	{
		this.Data = data;
	}

	// Token: 0x06007A72 RID: 31346 RVA: 0x00465930 File Offset: 0x00463B30
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.Data.PlayerProfileIDForSend);
		writer.WriteInt(this.Data.PlayerID);
		writer.WriteBool(this.Data.IsEncoded);
		writer.WriteByte((byte)this.Data.Status);
		writer.WriteBool(this.Data.IsAgressor);
	}

	// Token: 0x06007A73 RID: 31347 RVA: 0x00465994 File Offset: 0x00463B94
	public void Deserialize(EFTReaderClass reader)
	{
		this.Data = new GStruct180
		{
			PlayerProfileIDForSend = reader.ReadString(),
			PlayerID = reader.ReadInt(),
			IsEncoded = reader.ReadBool(),
			Status = (RadioTransmitterStatus)reader.ReadByte(),
			IsAgressor = reader.ReadBool()
		};
	}

	// Token: 0x040066F2 RID: 26354
	[CompilerGenerated]
	[NonSerialized]
	public GStruct180 Gstruct180_0;
}
