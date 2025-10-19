using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x02001738 RID: 5944
public class GClass2866 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DDD RID: 7645
	// (get) Token: 0x0600BB1E RID: 47902 RVA: 0x001F39CC File Offset: 0x001F1BCC
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.LoadAmmoToCamora;
		}
	}

	// Token: 0x0600BB1F RID: 47903 RVA: 0x001F39D0 File Offset: 0x001F1BD0
	public static ICommandMessage CreateInstance()
	{
		return new GClass2866();
	}

	// Token: 0x0600BB20 RID: 47904 RVA: 0x001F39D7 File Offset: 0x001F1BD7
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.LoadAmmo);
		writer.WriteBool(this.RemoveShell);
		writer.WriteInt(this.CamoraIndex);
		writer.WriteMongoId(this.AmmoToLoad);
	}

	// Token: 0x0600BB21 RID: 47905 RVA: 0x001F3A09 File Offset: 0x001F1C09
	public void Deserialize(EFTReaderClass reader)
	{
		this.LoadAmmo = reader.ReadBool();
		this.RemoveShell = reader.ReadBool();
		this.CamoraIndex = reader.ReadInt();
		this.AmmoToLoad = reader.ReadMongoId();
	}

	// Token: 0x0600BB22 RID: 47906 RVA: 0x001F3A3B File Offset: 0x001F1C3B
	public ICommandMessage CloneCommand()
	{
		GClass2866 command = GClass2902.GetCommand<GClass2866>(this.Type);
		command.LoadAmmo = this.LoadAmmo;
		command.RemoveShell = this.RemoveShell;
		command.CamoraIndex = this.CamoraIndex;
		command.AmmoToLoad = this.AmmoToLoad;
		return command;
	}

	// Token: 0x0600BB23 RID: 47907 RVA: 0x001F3A78 File Offset: 0x001F1C78
	public void Dispose()
	{
		this.LoadAmmo = false;
		this.RemoveShell = false;
		this.CamoraIndex = 0;
		this.AmmoToLoad = default(MongoID);
	}

	// Token: 0x040095C7 RID: 38343
	public bool LoadAmmo;

	// Token: 0x040095C8 RID: 38344
	public bool RemoveShell;

	// Token: 0x040095C9 RID: 38345
	public int CamoraIndex;

	// Token: 0x040095CA RID: 38346
	public MongoID AmmoToLoad;
}
