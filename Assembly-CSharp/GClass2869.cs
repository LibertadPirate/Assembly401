using System;
using EFT.NextObservedPlayer;

// Token: 0x0200173B RID: 5947
public class GClass2869 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DE0 RID: 7648
	// (get) Token: 0x0600BB33 RID: 47923 RVA: 0x001F3B97 File Offset: 0x001F1D97
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.MagAndChamberState;
		}
	}

	// Token: 0x0600BB34 RID: 47924 RVA: 0x001F3B9B File Offset: 0x001F1D9B
	public static ICommandMessage CreateInstance()
	{
		return new GClass2869();
	}

	// Token: 0x0600BB35 RID: 47925 RVA: 0x001F3BA2 File Offset: 0x001F1DA2
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.AmmoInMag);
		writer.WriteInt(this.AmmoInChamber);
		writer.WriteBool(this.MagInWeapon);
		writer.WriteBool(this.Armed);
	}

	// Token: 0x0600BB36 RID: 47926 RVA: 0x001F3BD4 File Offset: 0x001F1DD4
	public void Deserialize(EFTReaderClass reader)
	{
		this.AmmoInMag = reader.ReadInt();
		this.AmmoInChamber = reader.ReadInt();
		this.MagInWeapon = reader.ReadBool();
		this.Armed = reader.ReadBool();
	}

	// Token: 0x0600BB37 RID: 47927 RVA: 0x001F3C06 File Offset: 0x001F1E06
	public ICommandMessage CloneCommand()
	{
		GClass2869 command = GClass2902.GetCommand<GClass2869>(this.Type);
		command.AmmoInMag = this.AmmoInMag;
		command.AmmoInChamber = this.AmmoInChamber;
		command.MagInWeapon = this.MagInWeapon;
		command.Armed = this.Armed;
		return command;
	}

	// Token: 0x0600BB38 RID: 47928 RVA: 0x001F3C43 File Offset: 0x001F1E43
	public void Dispose()
	{
		this.AmmoInMag = 0;
		this.AmmoInChamber = 0;
		this.MagInWeapon = false;
		this.Armed = false;
	}

	// Token: 0x040095CF RID: 38351
	public int AmmoInMag;

	// Token: 0x040095D0 RID: 38352
	public int AmmoInChamber;

	// Token: 0x040095D1 RID: 38353
	public bool MagInWeapon;

	// Token: 0x040095D2 RID: 38354
	public bool Armed;
}
