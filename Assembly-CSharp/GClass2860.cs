using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x02001732 RID: 5938
public class GClass2860 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DD7 RID: 7639
	// (get) Token: 0x0600BAF4 RID: 47860 RVA: 0x001F37A4 File Offset: 0x001F19A4
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.DischargeChamber;
		}
	}

	// Token: 0x0600BAF5 RID: 47861 RVA: 0x001F37A8 File Offset: 0x001F19A8
	public static ICommandMessage CreateInstance()
	{
		return new GClass2860();
	}

	// Token: 0x0600BAF6 RID: 47862 RVA: 0x001F37AF File Offset: 0x001F19AF
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteMongoId(this.AmmoTemplate);
		writer.WriteInt(this.ChamberIndex);
		writer.WriteBool(this.InMisfireMalfunction);
	}

	// Token: 0x0600BAF7 RID: 47863 RVA: 0x001F37D5 File Offset: 0x001F19D5
	public void Deserialize(EFTReaderClass reader)
	{
		this.AmmoTemplate = reader.ReadMongoId();
		this.ChamberIndex = reader.ReadInt();
		this.InMisfireMalfunction = reader.ReadBool();
	}

	// Token: 0x0600BAF8 RID: 47864 RVA: 0x001F37FB File Offset: 0x001F19FB
	public ICommandMessage CloneCommand()
	{
		GClass2860 command = GClass2902.GetCommand<GClass2860>(this.Type);
		command.AmmoTemplate = this.AmmoTemplate;
		command.ChamberIndex = this.ChamberIndex;
		command.InMisfireMalfunction = this.InMisfireMalfunction;
		return command;
	}

	// Token: 0x0600BAF9 RID: 47865 RVA: 0x001F382C File Offset: 0x001F1A2C
	public void Dispose()
	{
		this.AmmoTemplate = default(MongoID);
		this.ChamberIndex = 0;
		this.InMisfireMalfunction = false;
	}

	// Token: 0x040095AB RID: 38315
	public MongoID AmmoTemplate;

	// Token: 0x040095AC RID: 38316
	public int ChamberIndex;

	// Token: 0x040095AD RID: 38317
	public bool InMisfireMalfunction;
}
