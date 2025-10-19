using System;
using EFT.NextObservedPlayer;
using JetBrains.Annotations;

// Token: 0x02001715 RID: 5909
public class GClass2832 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DB9 RID: 7609
	// (get) Token: 0x0600BA2C RID: 47660 RVA: 0x001F2CCE File Offset: 0x001F0ECE
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SetStationaryWeapon;
		}
	}

	// Token: 0x0600BA2D RID: 47661 RVA: 0x001F2CD2 File Offset: 0x001F0ED2
	public static ICommandMessage CreateInstance()
	{
		return new GClass2832();
	}

	// Token: 0x0600BA2E RID: 47662 RVA: 0x0052C0D4 File Offset: 0x0052A2D4
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.StationaryCommand);
		writer.WriteString(this.StationaryWeaponId);
		writer.WriteInt(this.AmmoInMagCount);
		writer.WriteString(this.MagazineSlotModeID);
		writer.WritePolymorph(this.Magazine);
		writer.WriteString(this.ChamberSlotModeID);
		writer.WritePolymorph(this.ChamberAmmo);
	}

	// Token: 0x0600BA2F RID: 47663 RVA: 0x0052C138 File Offset: 0x0052A338
	public void Deserialize(EFTReaderClass reader)
	{
		this.StationaryCommand = (StationaryPacketStruct.EStationaryCommand)reader.ReadByte();
		this.StationaryWeaponId = reader.ReadString();
		this.AmmoInMagCount = reader.ReadInt();
		this.MagazineSlotModeID = reader.ReadString();
		this.Magazine = reader.ReadPolymorph<InventoryDescriptorClass>();
		this.ChamberSlotModeID = reader.ReadString();
		this.ChamberAmmo = reader.ReadPolymorph<InventoryDescriptorClass>();
	}

	// Token: 0x0600BA30 RID: 47664 RVA: 0x0052C19C File Offset: 0x0052A39C
	public ICommandMessage CloneCommand()
	{
		GClass2832 command = GClass2902.GetCommand<GClass2832>(this.Type);
		command.StationaryWeaponId = this.StationaryWeaponId;
		command.StationaryCommand = this.StationaryCommand;
		command.AmmoInMagCount = this.AmmoInMagCount;
		command.MagazineSlotModeID = this.MagazineSlotModeID;
		InventoryDescriptorClass magazine = this.Magazine;
		command.Magazine = ((magazine != null) ? magazine.Clone() : null);
		command.ChamberSlotModeID = this.ChamberSlotModeID;
		InventoryDescriptorClass chamberAmmo = this.ChamberAmmo;
		command.ChamberAmmo = ((chamberAmmo != null) ? chamberAmmo.Clone() : null);
		return command;
	}

	// Token: 0x0600BA31 RID: 47665 RVA: 0x001F2CD9 File Offset: 0x001F0ED9
	public void Dispose()
	{
		this.StationaryWeaponId = null;
		this.StationaryCommand = StationaryPacketStruct.EStationaryCommand.Occupy;
		this.AmmoInMagCount = 0;
		this.StationaryCommand = StationaryPacketStruct.EStationaryCommand.Occupy;
		this.AmmoInMagCount = 0;
	}

	// Token: 0x04009566 RID: 38246
	public string StationaryWeaponId;

	// Token: 0x04009567 RID: 38247
	public StationaryPacketStruct.EStationaryCommand StationaryCommand;

	// Token: 0x04009568 RID: 38248
	public int AmmoInMagCount;

	// Token: 0x04009569 RID: 38249
	public string MagazineSlotModeID;

	// Token: 0x0400956A RID: 38250
	public InventoryDescriptorClass Magazine;

	// Token: 0x0400956B RID: 38251
	public string ChamberSlotModeID;

	// Token: 0x0400956C RID: 38252
	[CanBeNull]
	public InventoryDescriptorClass ChamberAmmo;
}
