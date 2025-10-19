using System;
using EFT.NextObservedPlayer;

// Token: 0x02001742 RID: 5954
public class GClass2876 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DE7 RID: 7655
	// (get) Token: 0x0600BB64 RID: 47972 RVA: 0x001F400F File Offset: 0x001F220F
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ReloadExternalMagazine;
		}
	}

	// Token: 0x0600BB65 RID: 47973 RVA: 0x001F4013 File Offset: 0x001F2213
	public static ICommandMessage CreateInstance()
	{
		return new GClass2876();
	}

	// Token: 0x0600BB66 RID: 47974 RVA: 0x0052CD60 File Offset: 0x0052AF60
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.AmmoInChamberCurrent);
		writer.WriteInt(this.AmmoInChamberResult);
		writer.WriteBool(this.NeedToAddAmmoInChamber);
		writer.WriteInt(this.ShellsInWeapon);
		writer.WriteInt(this.WeaponLevel);
		writer.WriteBool(this.InInventory);
		writer.WriteBool(this.MagInWeapon);
		writer.WriteInt(this.AmmoInMag);
		writer.WriteBool(this.Malfunction);
		writer.WriteBool(this.MagOutFromInventory);
		writer.WriteString(this.SlotModeID);
		writer.WriteEFTItemDescriptor(this.NextMag);
		writer.WriteBool(this.IsQuickReload);
		writer.WriteInt(this.OldMagAnimIndex);
		writer.WriteInt(this.NewMagAnimIndex);
		writer.WriteBool(this.InMisfireMalfunction);
	}

	// Token: 0x0600BB67 RID: 47975 RVA: 0x0052CE30 File Offset: 0x0052B030
	public void Deserialize(EFTReaderClass reader)
	{
		this.AmmoInChamberCurrent = reader.ReadInt();
		this.AmmoInChamberResult = reader.ReadInt();
		this.NeedToAddAmmoInChamber = reader.ReadBool();
		this.ShellsInWeapon = reader.ReadInt();
		this.WeaponLevel = reader.ReadInt();
		this.InInventory = reader.ReadBool();
		this.MagInWeapon = reader.ReadBool();
		this.AmmoInMag = reader.ReadInt();
		this.Malfunction = reader.ReadBool();
		this.MagOutFromInventory = reader.ReadBool();
		this.SlotModeID = reader.ReadString();
		this.NextMag = reader.ReadEFTItemDescriptor();
		this.IsQuickReload = reader.ReadBool();
		this.OldMagAnimIndex = reader.ReadInt();
		this.NewMagAnimIndex = reader.ReadInt();
		this.InMisfireMalfunction = reader.ReadBool();
	}

	// Token: 0x0600BB68 RID: 47976 RVA: 0x0052CF00 File Offset: 0x0052B100
	public ICommandMessage CloneCommand()
	{
		GClass2876 command = GClass2902.GetCommand<GClass2876>(this.Type);
		command.AmmoInChamberCurrent = this.AmmoInChamberCurrent;
		command.AmmoInChamberResult = this.AmmoInChamberResult;
		command.NeedToAddAmmoInChamber = this.NeedToAddAmmoInChamber;
		command.ShellsInWeapon = this.ShellsInWeapon;
		command.WeaponLevel = this.WeaponLevel;
		command.InInventory = this.InInventory;
		command.MagInWeapon = this.MagInWeapon;
		command.AmmoInMag = this.AmmoInMag;
		command.Malfunction = this.Malfunction;
		command.MagOutFromInventory = this.MagOutFromInventory;
		command.SlotModeID = this.SlotModeID;
		command.NextMag = this.NextMag.Clone();
		command.IsQuickReload = this.IsQuickReload;
		command.OldMagAnimIndex = this.OldMagAnimIndex;
		command.NewMagAnimIndex = this.NewMagAnimIndex;
		command.InMisfireMalfunction = this.InMisfireMalfunction;
		return command;
	}

	// Token: 0x0600BB69 RID: 47977 RVA: 0x0052CFE0 File Offset: 0x0052B1E0
	public void Dispose()
	{
		this.AmmoInChamberCurrent = 0;
		this.AmmoInChamberResult = 0;
		this.NeedToAddAmmoInChamber = false;
		this.ShellsInWeapon = 0;
		this.WeaponLevel = 0;
		this.InInventory = false;
		this.MagInWeapon = false;
		this.AmmoInMag = 0;
		this.Malfunction = false;
		this.MagOutFromInventory = false;
		this.SlotModeID = null;
		this.NextMag = null;
		this.IsQuickReload = false;
		this.OldMagAnimIndex = 0;
		this.NewMagAnimIndex = 0;
		this.InMisfireMalfunction = false;
	}

	// Token: 0x040095F2 RID: 38386
	public int AmmoInChamberCurrent;

	// Token: 0x040095F3 RID: 38387
	public int AmmoInChamberResult;

	// Token: 0x040095F4 RID: 38388
	public bool NeedToAddAmmoInChamber;

	// Token: 0x040095F5 RID: 38389
	public int ShellsInWeapon;

	// Token: 0x040095F6 RID: 38390
	public int WeaponLevel;

	// Token: 0x040095F7 RID: 38391
	public bool InInventory;

	// Token: 0x040095F8 RID: 38392
	public bool MagInWeapon;

	// Token: 0x040095F9 RID: 38393
	public int AmmoInMag;

	// Token: 0x040095FA RID: 38394
	public bool Malfunction;

	// Token: 0x040095FB RID: 38395
	public bool MagOutFromInventory;

	// Token: 0x040095FC RID: 38396
	public string SlotModeID;

	// Token: 0x040095FD RID: 38397
	public InventoryDescriptorClass NextMag;

	// Token: 0x040095FE RID: 38398
	public bool IsQuickReload;

	// Token: 0x040095FF RID: 38399
	public int OldMagAnimIndex;

	// Token: 0x04009600 RID: 38400
	public int NewMagAnimIndex;

	// Token: 0x04009601 RID: 38401
	public bool InMisfireMalfunction;
}
