using System;

// Token: 0x020010EC RID: 4332
public struct GStruct229
{
	// Token: 0x06008703 RID: 34563 RVA: 0x001D1F68 File Offset: 0x001D0168
	public void Serialize(GInterface131 writer)
	{
		writer.Write(this.hasCriticalData);
		if (this.hasCriticalData)
		{
			writer.Write((byte)this.interactionStatus);
			writer.Write(this.isSuccess);
			writer.Write(this.hasMultiTool);
		}
	}

	// Token: 0x06008704 RID: 34564 RVA: 0x001D1FA3 File Offset: 0x001D01A3
	public void Deserialize(IDataReader reader)
	{
		this.hasCriticalData = reader.ReadBool();
		if (this.hasCriticalData)
		{
			this.interactionStatus = (EInteractionStatus)reader.ReadByte();
			this.isSuccess = reader.ReadBool();
			this.hasMultiTool = reader.ReadBool();
		}
	}

	// Token: 0x04007093 RID: 28819
	public bool hasCriticalData;

	// Token: 0x04007094 RID: 28820
	public EInteractionStatus interactionStatus;

	// Token: 0x04007095 RID: 28821
	public bool isSuccess;

	// Token: 0x04007096 RID: 28822
	public bool hasMultiTool;
}
