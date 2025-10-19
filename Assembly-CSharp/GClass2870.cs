using System;
using EFT;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;

// Token: 0x0200173C RID: 5948
public class GClass2870 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DE1 RID: 7649
	// (get) Token: 0x0600BB3A RID: 47930 RVA: 0x001F3C69 File Offset: 0x001F1E69
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.Malfunction;
		}
	}

	// Token: 0x0600BB3B RID: 47931 RVA: 0x001F3C6D File Offset: 0x001F1E6D
	public static ICommandMessage CreateInstance()
	{
		return new GClass2870();
	}

	// Token: 0x0600BB3C RID: 47932 RVA: 0x001F3C74 File Offset: 0x001F1E74
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.MalfunctionState);
		if (this.MalfunctionState == Weapon.EMalfunctionState.None)
		{
			return;
		}
		writer.WriteNullableMongoId(this.AmmoToFire);
		writer.WriteNullableMongoId(this.MalfunctionedAmmo);
		writer.WriteNullableMongoId(this.AmmoWillBeLoadedToChamber);
	}

	// Token: 0x0600BB3D RID: 47933 RVA: 0x001F3CB0 File Offset: 0x001F1EB0
	public void Deserialize(EFTReaderClass reader)
	{
		this.MalfunctionState = (Weapon.EMalfunctionState)reader.ReadByte();
		if (this.MalfunctionState == Weapon.EMalfunctionState.None)
		{
			return;
		}
		this.AmmoToFire = reader.ReadNullableMongoId();
		this.MalfunctionedAmmo = reader.ReadNullableMongoId();
		this.AmmoWillBeLoadedToChamber = reader.ReadNullableMongoId();
	}

	// Token: 0x0600BB3E RID: 47934 RVA: 0x001F3CEB File Offset: 0x001F1EEB
	public ICommandMessage CloneCommand()
	{
		GClass2870 command = GClass2902.GetCommand<GClass2870>(this.Type);
		command.MalfunctionState = this.MalfunctionState;
		command.AmmoToFire = this.AmmoToFire;
		command.MalfunctionedAmmo = this.MalfunctionedAmmo;
		command.AmmoWillBeLoadedToChamber = this.AmmoWillBeLoadedToChamber;
		return command;
	}

	// Token: 0x0600BB3F RID: 47935 RVA: 0x001F3D28 File Offset: 0x001F1F28
	public void Dispose()
	{
		this.MalfunctionState = Weapon.EMalfunctionState.None;
		this.AmmoToFire = null;
		this.MalfunctionedAmmo = null;
		this.AmmoWillBeLoadedToChamber = null;
	}

	// Token: 0x040095D3 RID: 38355
	public Weapon.EMalfunctionState MalfunctionState;

	// Token: 0x040095D4 RID: 38356
	public MongoID? AmmoToFire;

	// Token: 0x040095D5 RID: 38357
	public MongoID? MalfunctionedAmmo;

	// Token: 0x040095D6 RID: 38358
	public MongoID? AmmoWillBeLoadedToChamber;
}
