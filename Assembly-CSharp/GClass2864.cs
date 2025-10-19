using System;
using EFT.NextObservedPlayer;

// Token: 0x02001736 RID: 5942
public class GClass2864 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DDB RID: 7643
	// (get) Token: 0x0600BB10 RID: 47888 RVA: 0x001F3968 File Offset: 0x001F1B68
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.InsertMagazine;
		}
	}

	// Token: 0x0600BB11 RID: 47889 RVA: 0x001F396C File Offset: 0x001F1B6C
	public static ICommandMessage CreateInstance()
	{
		return new GClass2864();
	}

	// Token: 0x0600BB12 RID: 47890 RVA: 0x0052C75C File Offset: 0x0052A95C
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.InMisfireMalfunction);
		writer.WriteInt(this.MagTypeCurrent);
		writer.WriteInt(this.MagTypeNew);
		writer.WriteInt(this.AmmoInChamberCurrent);
		writer.WriteInt(this.AmmoInChamberResult);
		writer.WriteInt(this.AmmoInMag);
		writer.WriteBool(this.NeedToAddAmmoInChamber);
		writer.WriteInt(this.ShellsInWeapon);
		writer.WriteInt(this.WeaponLevel);
		writer.WriteBool(this.ForceEmptyChamber);
		writer.WriteBool(this.Boltcatch);
		writer.WriteString(this.WeaponItemID);
		writer.WriteString(this.SlotModeID);
		writer.WriteEFTItemDescriptor(this.Items);
	}

	// Token: 0x0600BB13 RID: 47891 RVA: 0x0052C814 File Offset: 0x0052AA14
	public void Deserialize(EFTReaderClass reader)
	{
		this.InMisfireMalfunction = reader.ReadBool();
		this.MagTypeCurrent = reader.ReadInt();
		this.MagTypeNew = reader.ReadInt();
		this.AmmoInChamberCurrent = reader.ReadInt();
		this.AmmoInChamberResult = reader.ReadInt();
		this.AmmoInMag = reader.ReadInt();
		this.NeedToAddAmmoInChamber = reader.ReadBool();
		this.ShellsInWeapon = reader.ReadInt();
		this.WeaponLevel = reader.ReadInt();
		this.ForceEmptyChamber = reader.ReadBool();
		this.Boltcatch = reader.ReadBool();
		this.WeaponItemID = reader.ReadString();
		this.SlotModeID = reader.ReadString();
		this.Items = reader.ReadEFTItemDescriptor();
	}

	// Token: 0x0600BB14 RID: 47892 RVA: 0x0052C8CC File Offset: 0x0052AACC
	public ICommandMessage CloneCommand()
	{
		GClass2864 command = GClass2902.GetCommand<GClass2864>(this.Type);
		command.InMisfireMalfunction = this.InMisfireMalfunction;
		command.MagTypeCurrent = this.MagTypeCurrent;
		command.MagTypeNew = this.MagTypeNew;
		command.AmmoInChamberCurrent = this.AmmoInChamberCurrent;
		command.AmmoInChamberResult = this.AmmoInChamberResult;
		command.AmmoInMag = this.AmmoInMag;
		command.NeedToAddAmmoInChamber = this.NeedToAddAmmoInChamber;
		command.ShellsInWeapon = this.ShellsInWeapon;
		command.WeaponLevel = this.WeaponLevel;
		command.Boltcatch = this.Boltcatch;
		command.ForceEmptyChamber = this.ForceEmptyChamber;
		command.WeaponItemID = this.WeaponItemID;
		command.SlotModeID = this.SlotModeID;
		command.Items = this.Items.Clone();
		return command;
	}

	// Token: 0x0600BB15 RID: 47893 RVA: 0x0052C994 File Offset: 0x0052AB94
	public void Dispose()
	{
		this.InMisfireMalfunction = false;
		this.MagTypeCurrent = 0;
		this.MagTypeNew = 0;
		this.AmmoInChamberCurrent = 0;
		this.AmmoInChamberResult = 0;
		this.AmmoInMag = 0;
		this.NeedToAddAmmoInChamber = false;
		this.ShellsInWeapon = 0;
		this.WeaponLevel = 0;
		this.Boltcatch = false;
		this.ForceEmptyChamber = false;
		this.WeaponItemID = null;
		this.SlotModeID = null;
		this.Items = null;
	}

	// Token: 0x040095B8 RID: 38328
	public bool InMisfireMalfunction;

	// Token: 0x040095B9 RID: 38329
	public int MagTypeCurrent;

	// Token: 0x040095BA RID: 38330
	public int MagTypeNew;

	// Token: 0x040095BB RID: 38331
	public int AmmoInChamberCurrent;

	// Token: 0x040095BC RID: 38332
	public int AmmoInChamberResult;

	// Token: 0x040095BD RID: 38333
	public int AmmoInMag;

	// Token: 0x040095BE RID: 38334
	public bool NeedToAddAmmoInChamber;

	// Token: 0x040095BF RID: 38335
	public int ShellsInWeapon;

	// Token: 0x040095C0 RID: 38336
	public int WeaponLevel;

	// Token: 0x040095C1 RID: 38337
	public bool Boltcatch;

	// Token: 0x040095C2 RID: 38338
	public bool ForceEmptyChamber;

	// Token: 0x040095C3 RID: 38339
	public string WeaponItemID;

	// Token: 0x040095C4 RID: 38340
	public string SlotModeID;

	// Token: 0x040095C5 RID: 38341
	public InventoryDescriptorClass Items;
}
