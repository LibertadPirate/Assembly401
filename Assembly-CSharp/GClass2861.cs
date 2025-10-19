using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x02001733 RID: 5939
public class GClass2861 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DD8 RID: 7640
	// (get) Token: 0x0600BAFB RID: 47867 RVA: 0x001F3850 File Offset: 0x001F1A50
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.DischargeAmmoFromUnderbarrel;
		}
	}

	// Token: 0x0600BAFC RID: 47868 RVA: 0x001F3854 File Offset: 0x001F1A54
	public static ICommandMessage CreateInstance()
	{
		return new GClass2861();
	}

	// Token: 0x0600BAFD RID: 47869 RVA: 0x001F385B File Offset: 0x001F1A5B
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteMongoId(this.AmmoTemplate);
	}

	// Token: 0x0600BAFE RID: 47870 RVA: 0x001F3869 File Offset: 0x001F1A69
	public void Deserialize(EFTReaderClass reader)
	{
		this.AmmoTemplate = reader.ReadMongoId();
	}

	// Token: 0x0600BAFF RID: 47871 RVA: 0x001F3877 File Offset: 0x001F1A77
	public ICommandMessage CloneCommand()
	{
		GClass2861 command = GClass2902.GetCommand<GClass2861>(this.Type);
		command.AmmoTemplate = this.AmmoTemplate;
		return command;
	}

	// Token: 0x0600BB00 RID: 47872 RVA: 0x001F3890 File Offset: 0x001F1A90
	public void Dispose()
	{
		this.AmmoTemplate = default(MongoID);
	}

	// Token: 0x040095AE RID: 38318
	public MongoID AmmoTemplate;
}
