using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x02001751 RID: 5969
public class GClass2891 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600BBCD RID: 48077 RVA: 0x001F45B0 File Offset: 0x001F27B0
	public static ICommandMessage CreateInstance()
	{
		return new GClass2891();
	}

	// Token: 0x17001DF6 RID: 7670
	// (get) Token: 0x0600BBCE RID: 48078 RVA: 0x001F45B7 File Offset: 0x001F27B7
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.UnderbarrelReload;
		}
	}

	// Token: 0x0600BBCF RID: 48079 RVA: 0x001F45BB File Offset: 0x001F27BB
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteMongoId(this.AmmoToLoad);
		writer.WriteNullableMongoId(this.ShellToUnload);
	}

	// Token: 0x0600BBD0 RID: 48080 RVA: 0x001F45D5 File Offset: 0x001F27D5
	public void Deserialize(EFTReaderClass reader)
	{
		this.AmmoToLoad = reader.ReadMongoId();
		this.ShellToUnload = reader.ReadNullableMongoId();
	}

	// Token: 0x0600BBD1 RID: 48081 RVA: 0x001F45EF File Offset: 0x001F27EF
	public ICommandMessage CloneCommand()
	{
		GClass2891 command = GClass2902.GetCommand<GClass2891>(this.Type);
		command.AmmoToLoad = this.AmmoToLoad;
		command.ShellToUnload = this.ShellToUnload;
		return command;
	}

	// Token: 0x0600BBD2 RID: 48082 RVA: 0x001F4614 File Offset: 0x001F2814
	public void Dispose()
	{
		this.AmmoToLoad = default(MongoID);
		this.ShellToUnload = null;
	}

	// Token: 0x04009636 RID: 38454
	public MongoID AmmoToLoad;

	// Token: 0x04009637 RID: 38455
	public MongoID? ShellToUnload;
}
