using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x02001740 RID: 5952
public class GClass2874 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DE5 RID: 7653
	// (get) Token: 0x0600BB56 RID: 47958 RVA: 0x001F3F39 File Offset: 0x001F2139
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.Rechamber;
		}
	}

	// Token: 0x0600BB57 RID: 47959 RVA: 0x001F3F3D File Offset: 0x001F213D
	public static ICommandMessage CreateInstance()
	{
		return new GClass2874();
	}

	// Token: 0x0600BB58 RID: 47960 RVA: 0x001F3F44 File Offset: 0x001F2144
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteNullableMongoId(this.AmmoToLoad);
		writer.WriteNullableMongoId(this.ShellToUnload);
		writer.WriteNullableMongoId(this.AmmoToUnload);
		writer.WriteBool(this.InInventory);
		writer.WriteBool(this.InMisfireMalfunction);
	}

	// Token: 0x0600BB59 RID: 47961 RVA: 0x001F3F82 File Offset: 0x001F2182
	public void Deserialize(EFTReaderClass reader)
	{
		this.AmmoToLoad = reader.ReadNullableMongoId();
		this.ShellToUnload = reader.ReadNullableMongoId();
		this.AmmoToUnload = reader.ReadNullableMongoId();
		this.InInventory = reader.ReadBool();
		this.InMisfireMalfunction = reader.ReadBool();
	}

	// Token: 0x0600BB5A RID: 47962 RVA: 0x0052CA58 File Offset: 0x0052AC58
	public ICommandMessage CloneCommand()
	{
		GClass2874 command = GClass2902.GetCommand<GClass2874>(this.Type);
		command.AmmoToLoad = this.AmmoToLoad;
		command.ShellToUnload = this.ShellToUnload;
		command.AmmoToUnload = this.AmmoToUnload;
		command.InInventory = this.InInventory;
		command.InMisfireMalfunction = this.InMisfireMalfunction;
		return command;
	}

	// Token: 0x0600BB5B RID: 47963 RVA: 0x001F3FC0 File Offset: 0x001F21C0
	public void Dispose()
	{
		this.AmmoToLoad = null;
		this.ShellToUnload = null;
		this.AmmoToUnload = null;
		this.InInventory = false;
		this.InMisfireMalfunction = false;
	}

	// Token: 0x040095E3 RID: 38371
	public MongoID? AmmoToLoad;

	// Token: 0x040095E4 RID: 38372
	public MongoID? ShellToUnload;

	// Token: 0x040095E5 RID: 38373
	public MongoID? AmmoToUnload;

	// Token: 0x040095E6 RID: 38374
	public bool InInventory;

	// Token: 0x040095E7 RID: 38375
	public bool InMisfireMalfunction;
}
