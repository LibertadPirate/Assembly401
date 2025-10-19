using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x0200173A RID: 5946
public class GClass2868 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DDF RID: 7647
	// (get) Token: 0x0600BB2C RID: 47916 RVA: 0x001F3B11 File Offset: 0x001F1D11
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.LoadAmmoToUnderbarrel;
		}
	}

	// Token: 0x0600BB2D RID: 47917 RVA: 0x001F3B15 File Offset: 0x001F1D15
	public static ICommandMessage CreateInstance()
	{
		return new GClass2868();
	}

	// Token: 0x0600BB2E RID: 47918 RVA: 0x001F3B1C File Offset: 0x001F1D1C
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteMongoId(this.AmmoToLoad);
		writer.WriteNullableMongoId(this.ShellToUnload);
	}

	// Token: 0x0600BB2F RID: 47919 RVA: 0x001F3B36 File Offset: 0x001F1D36
	public void Deserialize(EFTReaderClass reader)
	{
		this.AmmoToLoad = reader.ReadMongoId();
		this.ShellToUnload = reader.ReadNullableMongoId();
	}

	// Token: 0x0600BB30 RID: 47920 RVA: 0x001F3B50 File Offset: 0x001F1D50
	public ICommandMessage CloneCommand()
	{
		GClass2868 command = GClass2902.GetCommand<GClass2868>(this.Type);
		command.AmmoToLoad = this.AmmoToLoad;
		command.ShellToUnload = this.ShellToUnload;
		return command;
	}

	// Token: 0x0600BB31 RID: 47921 RVA: 0x001F3B75 File Offset: 0x001F1D75
	public void Dispose()
	{
		this.AmmoToLoad = default(MongoID);
		this.ShellToUnload = null;
	}

	// Token: 0x040095CD RID: 38349
	public MongoID AmmoToLoad;

	// Token: 0x040095CE RID: 38350
	public MongoID? ShellToUnload;
}
