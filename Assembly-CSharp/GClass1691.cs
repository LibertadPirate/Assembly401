using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02000F3F RID: 3903
public class GClass1691 : GInterface382
{
	// Token: 0x170011A1 RID: 4513
	// (get) Token: 0x06007A36 RID: 31286 RVA: 0x001C9BED File Offset: 0x001C7DED
	// (set) Token: 0x06007A37 RID: 31287 RVA: 0x001C9BF5 File Offset: 0x001C7DF5
	public ExitStatus ExitStatus { get; set; }

	// Token: 0x170011A2 RID: 4514
	// (get) Token: 0x06007A38 RID: 31288 RVA: 0x001C9BFE File Offset: 0x001C7DFE
	// (set) Token: 0x06007A39 RID: 31289 RVA: 0x001C9C06 File Offset: 0x001C7E06
	public int PlaySeconds { get; set; }

	// Token: 0x170011A3 RID: 4515
	// (get) Token: 0x06007A3A RID: 31290 RVA: 0x001C9C0F File Offset: 0x001C7E0F
	// (set) Token: 0x06007A3B RID: 31291 RVA: 0x001C9C17 File Offset: 0x001C7E17
	public int ErrorCode { get; set; }

	// Token: 0x06007A3C RID: 31292 RVA: 0x001C9C20 File Offset: 0x001C7E20
	public GClass1691()
	{
	}

	// Token: 0x06007A3D RID: 31293 RVA: 0x001C9C28 File Offset: 0x001C7E28
	public GClass1691(ExitStatus exitStatus, int playSeconds, int errorCode)
	{
		this.ExitStatus = exitStatus;
		this.PlaySeconds = playSeconds;
		this.ErrorCode = errorCode;
	}

	// Token: 0x06007A3E RID: 31294 RVA: 0x001C9C45 File Offset: 0x001C7E45
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.ExitStatus);
		writer.WriteInt(this.PlaySeconds);
		writer.WriteInt(this.ErrorCode);
	}

	// Token: 0x06007A3F RID: 31295 RVA: 0x001C9C6C File Offset: 0x001C7E6C
	public void Deserialize(EFTReaderClass reader)
	{
		this.ExitStatus = (ExitStatus)reader.ReadByte();
		this.PlaySeconds = reader.ReadInt();
		this.ErrorCode = reader.ReadInt();
	}

	// Token: 0x040066E6 RID: 26342
	[CompilerGenerated]
	[NonSerialized]
	public ExitStatus ExitStatus_0;

	// Token: 0x040066E7 RID: 26343
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x040066E8 RID: 26344
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;
}
