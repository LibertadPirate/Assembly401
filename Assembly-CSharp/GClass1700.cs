using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02000F48 RID: 3912
public class GClass1700 : GInterface382
{
	// Token: 0x170011AE RID: 4526
	// (get) Token: 0x06007A74 RID: 31348 RVA: 0x001C9F14 File Offset: 0x001C8114
	// (set) Token: 0x06007A75 RID: 31349 RVA: 0x001C9F1C File Offset: 0x001C811C
	public GStruct179 Data { get; set; }

	// Token: 0x06007A76 RID: 31350 RVA: 0x001C9F25 File Offset: 0x001C8125
	public GClass1700()
	{
	}

	// Token: 0x06007A77 RID: 31351 RVA: 0x001C9F2D File Offset: 0x001C812D
	public GClass1700(GStruct179 data)
	{
		this.Data = data;
	}

	// Token: 0x06007A78 RID: 31352 RVA: 0x004659F4 File Offset: 0x00463BF4
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.Data.AllowedPlayers.Length);
		foreach (GStruct434 lighthouseTraderZonePlayerData in this.Data.AllowedPlayers)
		{
			this.SerializeLighthouse(writer, lighthouseTraderZonePlayerData);
		}
		writer.WriteInt(this.Data.UnallowedPlayers.Length);
		foreach (GStruct434 lighthouseTraderZonePlayerData2 in this.Data.UnallowedPlayers)
		{
			this.SerializeLighthouse(writer, lighthouseTraderZonePlayerData2);
		}
	}

	// Token: 0x06007A79 RID: 31353 RVA: 0x001C9F3C File Offset: 0x001C813C
	public void SerializeLighthouse(EFTWriterClass writer, GStruct434 lighthouseTraderZonePlayerData)
	{
		writer.WriteString(lighthouseTraderZonePlayerData.Nickname);
		writer.WriteByte((byte)lighthouseTraderZonePlayerData.Status);
	}

	// Token: 0x06007A7A RID: 31354 RVA: 0x00465A7C File Offset: 0x00463C7C
	public void Deserialize(EFTReaderClass reader)
	{
		int num = reader.ReadInt();
		GStruct434[] array = new GStruct434[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = this.DeserializeLighthouse(reader);
		}
		int num2 = reader.ReadInt();
		GStruct434[] array2 = new GStruct434[num2];
		for (int j = 0; j < num2; j++)
		{
			array2[j] = this.DeserializeLighthouse(reader);
		}
		this.Data = new GStruct179
		{
			AllowedPlayers = array,
			UnallowedPlayers = array2
		};
	}

	// Token: 0x06007A7B RID: 31355 RVA: 0x00465B04 File Offset: 0x00463D04
	public GStruct434 DeserializeLighthouse(EFTReaderClass reader)
	{
		return new GStruct434
		{
			Nickname = reader.ReadString(),
			Status = (RadioTransmitterStatus)reader.ReadByte()
		};
	}

	// Token: 0x040066F3 RID: 26355
	[CompilerGenerated]
	[NonSerialized]
	public GStruct179 Gstruct179_0;
}
