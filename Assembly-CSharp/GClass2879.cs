using System;
using System.Linq;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x02001745 RID: 5957
public class GClass2879 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DEA RID: 7658
	// (get) Token: 0x0600BB79 RID: 47993 RVA: 0x001F40B3 File Offset: 0x001F22B3
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ReloadMultiBarrelWeapon;
		}
	}

	// Token: 0x0600BB7A RID: 47994 RVA: 0x001F40B7 File Offset: 0x001F22B7
	public static ICommandMessage CreateInstance()
	{
		return new GClass2879();
	}

	// Token: 0x0600BB7B RID: 47995 RVA: 0x0052D2C8 File Offset: 0x0052B4C8
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.AmmoToLoad.Length);
		foreach (MongoID mongoId in this.AmmoToLoad)
		{
			writer.WriteNullableMongoId(mongoId);
		}
		writer.WriteInt(this.ShellToUnload.Length);
		foreach (MongoID mongoId2 in this.ShellToUnload)
		{
			writer.WriteNullableMongoId(mongoId2);
		}
		writer.WriteInt(this.AmmoInChambers);
		writer.WriteBool(this.InInventory);
	}

	// Token: 0x0600BB7C RID: 47996 RVA: 0x0052D354 File Offset: 0x0052B554
	public void Deserialize(EFTReaderClass reader)
	{
		int num = reader.ReadInt();
		this.AmmoToLoad = new MongoID?[num];
		for (int i = 0; i < num; i++)
		{
			this.AmmoToLoad[i] = reader.ReadNullableMongoId();
		}
		int num2 = reader.ReadInt();
		this.ShellToUnload = new MongoID?[num2];
		for (int j = 0; j < num2; j++)
		{
			this.ShellToUnload[j] = reader.ReadNullableMongoId();
		}
		this.AmmoInChambers = reader.ReadInt();
		this.InInventory = reader.ReadBool();
	}

	// Token: 0x0600BB7D RID: 47997 RVA: 0x0052D3DC File Offset: 0x0052B5DC
	public ICommandMessage CloneCommand()
	{
		GClass2879 command = GClass2902.GetCommand<GClass2879>(this.Type);
		command.AmmoToLoad = this.AmmoToLoad.ToArray<MongoID?>();
		command.ShellToUnload = this.ShellToUnload.ToArray<MongoID?>();
		command.AmmoInChambers = this.AmmoInChambers;
		command.InInventory = this.InInventory;
		return command;
	}

	// Token: 0x0600BB7E RID: 47998 RVA: 0x001F40BE File Offset: 0x001F22BE
	public void Dispose()
	{
		this.AmmoToLoad = null;
		this.ShellToUnload = null;
		this.AmmoInChambers = 0;
		this.InInventory = false;
	}

	// Token: 0x04009610 RID: 38416
	public MongoID?[] AmmoToLoad;

	// Token: 0x04009611 RID: 38417
	public MongoID?[] ShellToUnload;

	// Token: 0x04009612 RID: 38418
	public int AmmoInChambers;

	// Token: 0x04009613 RID: 38419
	public bool InInventory;
}
