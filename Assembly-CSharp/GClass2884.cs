using System;
using EFT.NextObservedPlayer;

// Token: 0x0200174A RID: 5962
public class GClass2884 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DEF RID: 7663
	// (get) Token: 0x0600BB9C RID: 48028 RVA: 0x001F4233 File Offset: 0x001F2433
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SetExternalMagazineState;
		}
	}

	// Token: 0x0600BB9D RID: 48029 RVA: 0x001F4237 File Offset: 0x001F2437
	public static ICommandMessage CreateInstance()
	{
		return new GClass2884();
	}

	// Token: 0x0600BB9E RID: 48030 RVA: 0x0052D594 File Offset: 0x0052B794
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.CanReload);
		writer.WriteBool(this.Active);
		writer.WriteBool(this.ResetLeftHand);
		writer.WriteInt(this.ShellsInWeapon);
		writer.WriteBool(this.InInventory);
		writer.WriteBool(this.MagInWeapon);
	}

	// Token: 0x0600BB9F RID: 48031 RVA: 0x0052D5EC File Offset: 0x0052B7EC
	public void Deserialize(EFTReaderClass reader)
	{
		this.CanReload = reader.ReadBool();
		this.Active = reader.ReadBool();
		this.ResetLeftHand = reader.ReadBool();
		this.ShellsInWeapon = reader.ReadInt();
		this.InInventory = reader.ReadBool();
		this.MagInWeapon = reader.ReadBool();
	}

	// Token: 0x0600BBA0 RID: 48032 RVA: 0x0052D644 File Offset: 0x0052B844
	public ICommandMessage CloneCommand()
	{
		GClass2884 command = GClass2902.GetCommand<GClass2884>(this.Type);
		command.CanReload = this.CanReload;
		command.Active = this.Active;
		command.ResetLeftHand = this.ResetLeftHand;
		command.ShellsInWeapon = this.ShellsInWeapon;
		command.InInventory = this.InInventory;
		command.MagInWeapon = this.MagInWeapon;
		return command;
	}

	// Token: 0x0600BBA1 RID: 48033 RVA: 0x001F423E File Offset: 0x001F243E
	public void Dispose()
	{
		this.CanReload = false;
		this.Active = false;
		this.ResetLeftHand = false;
		this.ShellsInWeapon = 0;
		this.InInventory = false;
		this.MagInWeapon = false;
	}

	// Token: 0x0400961F RID: 38431
	public bool CanReload;

	// Token: 0x04009620 RID: 38432
	public bool Active;

	// Token: 0x04009621 RID: 38433
	public bool ResetLeftHand;

	// Token: 0x04009622 RID: 38434
	public int ShellsInWeapon;

	// Token: 0x04009623 RID: 38435
	public bool InInventory;

	// Token: 0x04009624 RID: 38436
	public bool MagInWeapon;
}
