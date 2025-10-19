using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x02001739 RID: 5945
public class GClass2867 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DDE RID: 7646
	// (get) Token: 0x0600BB25 RID: 47909 RVA: 0x001F3AA3 File Offset: 0x001F1CA3
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.LoadAmmoToChamber;
		}
	}

	// Token: 0x0600BB26 RID: 47910 RVA: 0x001F3AA7 File Offset: 0x001F1CA7
	public static ICommandMessage CreateInstance()
	{
		return new GClass2867();
	}

	// Token: 0x0600BB27 RID: 47911 RVA: 0x001F3AAE File Offset: 0x001F1CAE
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteMongoId(this.AmmoTemplate);
		writer.WriteInt(this.ChamberIndex);
	}

	// Token: 0x0600BB28 RID: 47912 RVA: 0x001F3AC8 File Offset: 0x001F1CC8
	public void Deserialize(EFTReaderClass reader)
	{
		this.AmmoTemplate = reader.ReadMongoId();
		this.ChamberIndex = reader.ReadInt();
	}

	// Token: 0x0600BB29 RID: 47913 RVA: 0x001F3AE2 File Offset: 0x001F1CE2
	public ICommandMessage CloneCommand()
	{
		GClass2867 command = GClass2902.GetCommand<GClass2867>(this.Type);
		command.AmmoTemplate = this.AmmoTemplate;
		return command;
	}

	// Token: 0x0600BB2A RID: 47914 RVA: 0x001F3AFB File Offset: 0x001F1CFB
	public void Dispose()
	{
		this.AmmoTemplate = default(MongoID);
	}

	// Token: 0x040095CB RID: 38347
	public MongoID AmmoTemplate;

	// Token: 0x040095CC RID: 38348
	public int ChamberIndex;
}
