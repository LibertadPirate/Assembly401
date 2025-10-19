using System;
using EFT;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;

// Token: 0x02001746 RID: 5958
public class GClass2880 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DEB RID: 7659
	// (get) Token: 0x0600BB80 RID: 48000 RVA: 0x001F40E4 File Offset: 0x001F22E4
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.RepairMalfunction;
		}
	}

	// Token: 0x0600BB81 RID: 48001 RVA: 0x001F40E8 File Offset: 0x001F22E8
	public static ICommandMessage CreateInstance()
	{
		return new GClass2880();
	}

	// Token: 0x0600BB82 RID: 48002 RVA: 0x001F40EF File Offset: 0x001F22EF
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.MalfunctionState);
		writer.WriteNullableMongoId(this.AmmoToFire);
		writer.WriteNullableMongoId(this.MalfunctionedAmmo);
		writer.WriteNullableMongoId(this.AmmoToLoadAfterRepair);
		writer.WriteInt(this.AmmoInMag);
	}

	// Token: 0x0600BB83 RID: 48003 RVA: 0x001F412E File Offset: 0x001F232E
	public void Deserialize(EFTReaderClass reader)
	{
		this.MalfunctionState = (Weapon.EMalfunctionState)reader.ReadByte();
		this.AmmoToFire = reader.ReadNullableMongoId();
		this.MalfunctionedAmmo = reader.ReadNullableMongoId();
		this.AmmoToLoadAfterRepair = reader.ReadNullableMongoId();
		this.AmmoInMag = reader.ReadInt();
	}

	// Token: 0x0600BB84 RID: 48004 RVA: 0x0052D430 File Offset: 0x0052B630
	public ICommandMessage CloneCommand()
	{
		GClass2880 command = GClass2902.GetCommand<GClass2880>(this.Type);
		command.MalfunctionState = this.MalfunctionState;
		command.AmmoToFire = this.AmmoToFire;
		command.MalfunctionedAmmo = this.MalfunctionedAmmo;
		command.AmmoToLoadAfterRepair = this.AmmoToLoadAfterRepair;
		command.AmmoInMag = this.AmmoInMag;
		return command;
	}

	// Token: 0x0600BB85 RID: 48005 RVA: 0x001F416C File Offset: 0x001F236C
	public void Dispose()
	{
		this.MalfunctionState = Weapon.EMalfunctionState.None;
		this.AmmoToFire = null;
		this.MalfunctionedAmmo = null;
		this.AmmoToLoadAfterRepair = null;
		this.AmmoInMag = 0;
	}

	// Token: 0x04009614 RID: 38420
	public Weapon.EMalfunctionState MalfunctionState;

	// Token: 0x04009615 RID: 38421
	public MongoID? AmmoToFire;

	// Token: 0x04009616 RID: 38422
	public MongoID? MalfunctionedAmmo;

	// Token: 0x04009617 RID: 38423
	public MongoID? AmmoToLoadAfterRepair;

	// Token: 0x04009618 RID: 38424
	public int AmmoInMag;
}
