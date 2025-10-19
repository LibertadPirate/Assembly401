using System;
using System.Collections.Generic;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x02001741 RID: 5953
public class GClass2875 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DE6 RID: 7654
	// (get) Token: 0x0600BB5D RID: 47965 RVA: 0x001F3FFC File Offset: 0x001F21FC
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ReloadCylinderMagazine;
		}
	}

	// Token: 0x0600BB5E RID: 47966 RVA: 0x001F4000 File Offset: 0x001F2200
	public static ICommandMessage CreateInstance()
	{
		return new GClass2875();
	}

	// Token: 0x0600BB5F RID: 47967 RVA: 0x0052CAAC File Offset: 0x0052ACAC
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteMongoId(this.AmmoForLoad);
		writer.WriteBool(this.ReloadFast);
		writer.WriteInt(this.CurrentCamoraIndex);
		writer.WriteInt(this.WeaponLevel);
		writer.WriteBool(this.InInventory);
		writer.WriteInt(this.AmmoInMag);
		writer.WriteInt(this.FreeCamoras.Count);
		foreach (int value in this.FreeCamoras)
		{
			writer.WriteInt(value);
		}
		writer.WriteInt(this.Shells.Count);
		foreach (int value2 in this.Shells)
		{
			writer.WriteInt(value2);
		}
	}

	// Token: 0x0600BB60 RID: 47968 RVA: 0x0052CBB0 File Offset: 0x0052ADB0
	public void Deserialize(EFTReaderClass reader)
	{
		this.AmmoForLoad = reader.ReadMongoId();
		this.ReloadFast = reader.ReadBool();
		this.CurrentCamoraIndex = reader.ReadInt();
		this.WeaponLevel = reader.ReadInt();
		this.InInventory = reader.ReadBool();
		this.AmmoInMag = reader.ReadInt();
		this.FreeCamorasCount = reader.ReadInt();
		this.FreeCamoras = new List<int>();
		for (int i = 0; i < this.FreeCamorasCount; i++)
		{
			this.FreeCamoras.Add(reader.ReadInt());
		}
		this.ShellsCount = reader.ReadInt();
		this.Shells = new List<int>();
		for (int j = 0; j < this.ShellsCount; j++)
		{
			this.Shells.Add(reader.ReadInt());
		}
	}

	// Token: 0x0600BB61 RID: 47969 RVA: 0x0052CC78 File Offset: 0x0052AE78
	public ICommandMessage CloneCommand()
	{
		GClass2875 command = GClass2902.GetCommand<GClass2875>(this.Type);
		command.AmmoForLoad = this.AmmoForLoad;
		command.ReloadFast = this.ReloadFast;
		command.CurrentCamoraIndex = this.CurrentCamoraIndex;
		command.WeaponLevel = this.WeaponLevel;
		command.InInventory = this.InInventory;
		command.AmmoInMag = this.AmmoInMag;
		command.FreeCamorasCount = this.FreeCamorasCount;
		command.FreeCamoras = this.FreeCamoras;
		command.ShellsCount = this.ShellsCount;
		command.Shells = this.Shells;
		return command;
	}

	// Token: 0x0600BB62 RID: 47970 RVA: 0x0052CD08 File Offset: 0x0052AF08
	public void Dispose()
	{
		this.AmmoForLoad = default(MongoID);
		this.ReloadFast = false;
		this.CurrentCamoraIndex = 0;
		this.WeaponLevel = 0;
		this.InInventory = false;
		this.AmmoInMag = 0;
		this.FreeCamorasCount = 0;
		this.FreeCamoras = null;
		this.ShellsCount = 0;
		this.Shells = null;
	}

	// Token: 0x040095E8 RID: 38376
	public MongoID AmmoForLoad;

	// Token: 0x040095E9 RID: 38377
	public bool ReloadFast;

	// Token: 0x040095EA RID: 38378
	public int CurrentCamoraIndex;

	// Token: 0x040095EB RID: 38379
	public int WeaponLevel;

	// Token: 0x040095EC RID: 38380
	public bool InInventory;

	// Token: 0x040095ED RID: 38381
	public int AmmoInMag;

	// Token: 0x040095EE RID: 38382
	public int FreeCamorasCount;

	// Token: 0x040095EF RID: 38383
	public List<int> FreeCamoras;

	// Token: 0x040095F0 RID: 38384
	public int ShellsCount;

	// Token: 0x040095F1 RID: 38385
	public List<int> Shells;
}
