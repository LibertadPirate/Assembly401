using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x02001744 RID: 5956
public class GClass2878 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DE9 RID: 7657
	// (get) Token: 0x0600BB72 RID: 47986 RVA: 0x001F4061 File Offset: 0x001F2261
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ReloadInternalMagWithOpenBolt;
		}
	}

	// Token: 0x0600BB73 RID: 47987 RVA: 0x001F4065 File Offset: 0x001F2265
	public static ICommandMessage CreateInstance()
	{
		return new GClass2878();
	}

	// Token: 0x0600BB74 RID: 47988 RVA: 0x0052D170 File Offset: 0x0052B370
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteNullableMongoId(this.AmmoToLoadTemplate);
		writer.WriteBool(this.InInventory);
		writer.WriteBool(this.MagInWeapon);
		writer.WriteBool(this.IsExternalMag);
		writer.WriteInt(this.AmmoPackCount);
		writer.WriteInt(this.MagFreeSpace);
		writer.WriteBool(this.InMisfireMalfunction);
		writer.WriteBool(this.HasAmmoInChamber);
	}

	// Token: 0x0600BB75 RID: 47989 RVA: 0x0052D1E0 File Offset: 0x0052B3E0
	public void Deserialize(EFTReaderClass reader)
	{
		this.AmmoToLoadTemplate = reader.ReadNullableMongoId();
		this.InInventory = reader.ReadBool();
		this.MagInWeapon = reader.ReadBool();
		this.IsExternalMag = reader.ReadBool();
		this.AmmoPackCount = reader.ReadInt();
		this.MagFreeSpace = reader.ReadInt();
		this.InMisfireMalfunction = reader.ReadBool();
		this.HasAmmoInChamber = reader.ReadBool();
	}

	// Token: 0x0600BB76 RID: 47990 RVA: 0x0052D250 File Offset: 0x0052B450
	public ICommandMessage CloneCommand()
	{
		GClass2878 command = GClass2902.GetCommand<GClass2878>(this.Type);
		command.AmmoToLoadTemplate = this.AmmoToLoadTemplate;
		command.InInventory = this.InInventory;
		command.MagInWeapon = this.MagInWeapon;
		command.IsExternalMag = this.IsExternalMag;
		command.AmmoPackCount = this.AmmoPackCount;
		command.MagFreeSpace = this.MagFreeSpace;
		command.InMisfireMalfunction = this.InMisfireMalfunction;
		command.HasAmmoInChamber = this.HasAmmoInChamber;
		return command;
	}

	// Token: 0x0600BB77 RID: 47991 RVA: 0x001F406C File Offset: 0x001F226C
	public void Dispose()
	{
		this.AmmoToLoadTemplate = null;
		this.InInventory = false;
		this.MagInWeapon = false;
		this.IsExternalMag = false;
		this.AmmoPackCount = 0;
		this.MagFreeSpace = 0;
		this.InMisfireMalfunction = false;
		this.HasAmmoInChamber = false;
	}

	// Token: 0x04009608 RID: 38408
	public MongoID? AmmoToLoadTemplate;

	// Token: 0x04009609 RID: 38409
	public bool InInventory;

	// Token: 0x0400960A RID: 38410
	public bool MagInWeapon;

	// Token: 0x0400960B RID: 38411
	public bool IsExternalMag;

	// Token: 0x0400960C RID: 38412
	public int AmmoPackCount;

	// Token: 0x0400960D RID: 38413
	public int MagFreeSpace;

	// Token: 0x0400960E RID: 38414
	public bool InMisfireMalfunction;

	// Token: 0x0400960F RID: 38415
	public bool HasAmmoInChamber;
}
