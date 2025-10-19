using System;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;

// Token: 0x02001734 RID: 5940
public class GClass2862 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DD9 RID: 7641
	// (get) Token: 0x0600BB02 RID: 47874 RVA: 0x001F38A6 File Offset: 0x001F1AA6
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ExamineWeapon;
		}
	}

	// Token: 0x0600BB03 RID: 47875 RVA: 0x001F38AA File Offset: 0x001F1AAA
	public static ICommandMessage CreateInstance()
	{
		return new GClass2862();
	}

	// Token: 0x0600BB04 RID: 47876 RVA: 0x0052C628 File Offset: 0x0052A828
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.CheckAmmo);
		writer.WriteBool(this.CheckChamber);
		writer.WriteBool(this.Look);
		writer.WriteByte((byte)this.MalfunctionState);
		writer.WriteBool(this.CheckFireMode);
		writer.WriteBool(this.InInventory);
		writer.WriteInt(this.AmmoInMag);
	}

	// Token: 0x0600BB05 RID: 47877 RVA: 0x0052C68C File Offset: 0x0052A88C
	public void Deserialize(EFTReaderClass reader)
	{
		this.CheckAmmo = reader.ReadBool();
		this.CheckChamber = reader.ReadBool();
		this.Look = reader.ReadBool();
		this.MalfunctionState = (Weapon.EMalfunctionState)reader.ReadByte();
		this.CheckFireMode = reader.ReadBool();
		this.InInventory = reader.ReadBool();
		this.AmmoInMag = reader.ReadInt();
	}

	// Token: 0x0600BB06 RID: 47878 RVA: 0x0052C6F0 File Offset: 0x0052A8F0
	public ICommandMessage CloneCommand()
	{
		GClass2862 command = GClass2902.GetCommand<GClass2862>(this.Type);
		command.CheckAmmo = this.CheckAmmo;
		command.CheckChamber = this.CheckChamber;
		command.Look = this.Look;
		command.MalfunctionState = this.MalfunctionState;
		command.CheckFireMode = this.CheckFireMode;
		command.InInventory = this.InInventory;
		command.AmmoInMag = this.AmmoInMag;
		return command;
	}

	// Token: 0x0600BB07 RID: 47879 RVA: 0x001F38B1 File Offset: 0x001F1AB1
	public void Dispose()
	{
		this.CheckAmmo = false;
		this.CheckChamber = false;
		this.Look = false;
		this.MalfunctionState = Weapon.EMalfunctionState.None;
		this.CheckFireMode = false;
		this.InInventory = false;
		this.AmmoInMag = 0;
	}

	// Token: 0x040095AF RID: 38319
	public bool CheckAmmo;

	// Token: 0x040095B0 RID: 38320
	public bool CheckChamber;

	// Token: 0x040095B1 RID: 38321
	public bool Look;

	// Token: 0x040095B2 RID: 38322
	public Weapon.EMalfunctionState MalfunctionState;

	// Token: 0x040095B3 RID: 38323
	public bool CheckFireMode;

	// Token: 0x040095B4 RID: 38324
	public bool InInventory;

	// Token: 0x040095B5 RID: 38325
	public int AmmoInMag;
}
