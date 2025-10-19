using System;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;

// Token: 0x02001743 RID: 5955
public class GClass2877 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DE8 RID: 7656
	// (get) Token: 0x0600BB6B RID: 47979 RVA: 0x001F4022 File Offset: 0x001F2222
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ReloadInternalMagazine;
		}
	}

	// Token: 0x0600BB6C RID: 47980 RVA: 0x001F4026 File Offset: 0x001F2226
	public static ICommandMessage CreateInstance()
	{
		return new GClass2877();
	}

	// Token: 0x0600BB6D RID: 47981 RVA: 0x0052D060 File Offset: 0x0052B260
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.AmmoInChamber);
		writer.WriteInt(this.ShellsInWeapon);
		writer.WriteInt(this.WeaponLevel);
		writer.WriteBool(this.InInventory);
		writer.WriteByte((byte)this.MalfunctionState);
		writer.WriteInt(this.AmmoInStack);
	}

	// Token: 0x0600BB6E RID: 47982 RVA: 0x0052D0B8 File Offset: 0x0052B2B8
	public void Deserialize(EFTReaderClass reader)
	{
		this.AmmoInChamber = reader.ReadInt();
		this.ShellsInWeapon = reader.ReadInt();
		this.WeaponLevel = reader.ReadInt();
		this.InInventory = reader.ReadBool();
		this.MalfunctionState = (Weapon.EMalfunctionState)reader.ReadByte();
		this.AmmoInStack = reader.ReadInt();
	}

	// Token: 0x0600BB6F RID: 47983 RVA: 0x0052D110 File Offset: 0x0052B310
	public ICommandMessage CloneCommand()
	{
		GClass2877 command = GClass2902.GetCommand<GClass2877>(this.Type);
		command.AmmoInChamber = this.AmmoInChamber;
		command.ShellsInWeapon = this.ShellsInWeapon;
		command.WeaponLevel = this.WeaponLevel;
		command.InInventory = this.InInventory;
		command.MalfunctionState = this.MalfunctionState;
		command.AmmoInStack = this.AmmoInStack;
		return command;
	}

	// Token: 0x0600BB70 RID: 47984 RVA: 0x001F402D File Offset: 0x001F222D
	public void Dispose()
	{
		this.AmmoInChamber = 0;
		this.ShellsInWeapon = 0;
		this.WeaponLevel = 0;
		this.InInventory = false;
		this.MalfunctionState = Weapon.EMalfunctionState.None;
		this.AmmoInStack = 0;
	}

	// Token: 0x04009602 RID: 38402
	public int AmmoInChamber;

	// Token: 0x04009603 RID: 38403
	public int ShellsInWeapon;

	// Token: 0x04009604 RID: 38404
	public int WeaponLevel;

	// Token: 0x04009605 RID: 38405
	public bool InInventory;

	// Token: 0x04009606 RID: 38406
	public Weapon.EMalfunctionState MalfunctionState;

	// Token: 0x04009607 RID: 38407
	public int AmmoInStack;
}
