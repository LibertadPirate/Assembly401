using System;
using EFT.NextObservedPlayer;

// Token: 0x02001749 RID: 5961
public class GClass2883 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DEE RID: 7662
	// (get) Token: 0x0600BB95 RID: 48021 RVA: 0x001F41F4 File Offset: 0x001F23F4
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SetChamberState;
		}
	}

	// Token: 0x0600BB96 RID: 48022 RVA: 0x001F41F8 File Offset: 0x001F23F8
	public static ICommandMessage CreateInstance()
	{
		return new GClass2883();
	}

	// Token: 0x0600BB97 RID: 48023 RVA: 0x0052D484 File Offset: 0x0052B684
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.CanReload);
		writer.WriteBool(this.Active);
		writer.WriteBool(this.ResetLeftHand);
		writer.WriteInt(this.AmmoInChamber);
		writer.WriteInt(this.ShellsInWeapon);
		writer.WriteBool(this.InInventory);
	}

	// Token: 0x0600BB98 RID: 48024 RVA: 0x0052D4DC File Offset: 0x0052B6DC
	public void Deserialize(EFTReaderClass reader)
	{
		this.CanReload = reader.ReadBool();
		this.Active = reader.ReadBool();
		this.ResetLeftHand = reader.ReadBool();
		this.AmmoInChamber = reader.ReadInt();
		this.ShellsInWeapon = reader.ReadInt();
		this.InInventory = reader.ReadBool();
	}

	// Token: 0x0600BB99 RID: 48025 RVA: 0x0052D534 File Offset: 0x0052B734
	public ICommandMessage CloneCommand()
	{
		GClass2883 command = GClass2902.GetCommand<GClass2883>(this.Type);
		command.CanReload = this.CanReload;
		command.Active = this.Active;
		command.ResetLeftHand = this.ResetLeftHand;
		command.AmmoInChamber = this.AmmoInChamber;
		command.ShellsInWeapon = this.ShellsInWeapon;
		command.InInventory = this.InInventory;
		return command;
	}

	// Token: 0x0600BB9A RID: 48026 RVA: 0x001F41FF File Offset: 0x001F23FF
	public void Dispose()
	{
		this.CanReload = false;
		this.Active = false;
		this.ResetLeftHand = false;
		this.AmmoInChamber = 0;
		this.ShellsInWeapon = 0;
		this.InInventory = false;
	}

	// Token: 0x04009619 RID: 38425
	public bool CanReload;

	// Token: 0x0400961A RID: 38426
	public bool Active;

	// Token: 0x0400961B RID: 38427
	public bool ResetLeftHand;

	// Token: 0x0400961C RID: 38428
	public int AmmoInChamber;

	// Token: 0x0400961D RID: 38429
	public int ShellsInWeapon;

	// Token: 0x0400961E RID: 38430
	public bool InInventory;
}
