using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x0200174C RID: 5964
public class GClass2886 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DF1 RID: 7665
	// (get) Token: 0x0600BBAA RID: 48042 RVA: 0x001F4319 File Offset: 0x001F2519
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SingleBarrelReloadStart;
		}
	}

	// Token: 0x0600BBAB RID: 48043 RVA: 0x001F431D File Offset: 0x001F251D
	public static ICommandMessage CreateInstance()
	{
		return new GClass2886();
	}

	// Token: 0x0600BBAC RID: 48044 RVA: 0x001F4324 File Offset: 0x001F2524
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteMongoId(this.AmmoToLoad);
		writer.WriteNullableMongoId(this.ShellToUnload);
		writer.WriteNullableMongoId(this.AmmoToUnload);
		writer.WriteInt(this.WeaponLevel);
		writer.WriteBool(this.InInventory);
	}

	// Token: 0x0600BBAD RID: 48045 RVA: 0x001F4362 File Offset: 0x001F2562
	public void Deserialize(EFTReaderClass reader)
	{
		this.AmmoToLoad = reader.ReadMongoId();
		this.ShellToUnload = reader.ReadNullableMongoId();
		this.AmmoToUnload = reader.ReadNullableMongoId();
		this.WeaponLevel = reader.ReadInt();
		this.InInventory = reader.ReadBool();
	}

	// Token: 0x0600BBAE RID: 48046 RVA: 0x0052D6A4 File Offset: 0x0052B8A4
	public ICommandMessage CloneCommand()
	{
		GClass2886 command = GClass2902.GetCommand<GClass2886>(this.Type);
		command.AmmoToLoad = this.AmmoToLoad;
		command.ShellToUnload = this.ShellToUnload;
		command.AmmoToUnload = this.AmmoToUnload;
		command.WeaponLevel = this.WeaponLevel;
		command.InInventory = this.InInventory;
		return command;
	}

	// Token: 0x0600BBAF RID: 48047 RVA: 0x001F43A0 File Offset: 0x001F25A0
	public void Dispose()
	{
		this.AmmoToLoad = default(MongoID);
		this.ShellToUnload = null;
		this.AmmoToUnload = null;
		this.WeaponLevel = 0;
		this.InInventory = false;
	}

	// Token: 0x04009628 RID: 38440
	public MongoID AmmoToLoad;

	// Token: 0x04009629 RID: 38441
	public MongoID? ShellToUnload;

	// Token: 0x0400962A RID: 38442
	public MongoID? AmmoToUnload;

	// Token: 0x0400962B RID: 38443
	public int WeaponLevel;

	// Token: 0x0400962C RID: 38444
	public bool InInventory;
}
