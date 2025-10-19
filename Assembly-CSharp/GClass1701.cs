using System;
using System.Runtime.CompilerServices;
using EFT.Quests;

// Token: 0x02000F49 RID: 3913
public class GClass1701 : GInterface382
{
	// Token: 0x170011AF RID: 4527
	// (get) Token: 0x06007A7C RID: 31356 RVA: 0x001C9F57 File Offset: 0x001C8157
	// (set) Token: 0x06007A7D RID: 31357 RVA: 0x001C9F5F File Offset: 0x001C815F
	public GStruct271 Data { get; set; }

	// Token: 0x06007A7E RID: 31358 RVA: 0x001C9F68 File Offset: 0x001C8168
	public GClass1701()
	{
	}

	// Token: 0x06007A7F RID: 31359 RVA: 0x001C9F70 File Offset: 0x001C8170
	public GClass1701(GStruct271 data)
	{
		this.Data = data;
	}

	// Token: 0x06007A80 RID: 31360 RVA: 0x00465B34 File Offset: 0x00463D34
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.Data.Data.Length);
		for (int i = 0; i < this.Data.Data.Length; i++)
		{
			writer.WriteInt(this.Data.Data[i].QuestId);
			writer.WriteByte((byte)this.Data.Data[i].Status);
			writer.WriteMongoId(this.Data.Data[i].ConditionId);
			writer.WriteDouble(this.Data.Data[i].Value);
			writer.WriteBool(this.Data.Data[i].Notify);
		}
	}

	// Token: 0x06007A81 RID: 31361 RVA: 0x00465C00 File Offset: 0x00463E00
	public void Deserialize(EFTReaderClass reader)
	{
		int num = reader.ReadInt();
		GStruct272[] array = new GStruct272[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = default(GStruct272);
			array[i].QuestId = reader.ReadInt();
			array[i].Status = (EQuestStatus)reader.ReadByte();
			array[i].ConditionId = reader.ReadMongoId();
			array[i].Value = reader.ReadDouble();
			array[i].Notify = reader.ReadBool();
		}
		this.Data = new GStruct271
		{
			Data = array
		};
	}

	// Token: 0x040066F4 RID: 26356
	[CompilerGenerated]
	[NonSerialized]
	public GStruct271 Gstruct271_0;
}
