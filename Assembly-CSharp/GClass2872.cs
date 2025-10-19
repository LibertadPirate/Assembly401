using System;
using EFT.NextObservedPlayer;

// Token: 0x0200173E RID: 5950
public class GClass2872 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DE3 RID: 7651
	// (get) Token: 0x0600BB48 RID: 47944 RVA: 0x001F3E33 File Offset: 0x001F2033
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.PullOutMagazine;
		}
	}

	// Token: 0x0600BB49 RID: 47945 RVA: 0x001F3E37 File Offset: 0x001F2037
	public static ICommandMessage CreateInstance()
	{
		return new GClass2872();
	}

	// Token: 0x0600BB4A RID: 47946 RVA: 0x001F3E3E File Offset: 0x001F203E
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.SlotModeID);
		writer.WriteInt(this.AmmoInChamber);
		writer.WriteInt(this.MagTypeCurrent);
		writer.WriteBool(this.Boltcatch);
		writer.WriteBool(this.InMisfireMalfunction);
	}

	// Token: 0x0600BB4B RID: 47947 RVA: 0x001F3E7C File Offset: 0x001F207C
	public void Deserialize(EFTReaderClass reader)
	{
		this.SlotModeID = reader.ReadString();
		this.AmmoInChamber = reader.ReadInt();
		this.MagTypeCurrent = reader.ReadInt();
		this.Boltcatch = reader.ReadBool();
		this.InMisfireMalfunction = reader.ReadBool();
	}

	// Token: 0x0600BB4C RID: 47948 RVA: 0x0052CA04 File Offset: 0x0052AC04
	public ICommandMessage CloneCommand()
	{
		GClass2872 command = GClass2902.GetCommand<GClass2872>(this.Type);
		command.SlotModeID = this.SlotModeID;
		command.AmmoInChamber = this.AmmoInChamber;
		command.MagTypeCurrent = this.MagTypeCurrent;
		command.Boltcatch = this.Boltcatch;
		command.InMisfireMalfunction = this.InMisfireMalfunction;
		return command;
	}

	// Token: 0x0600BB4D RID: 47949 RVA: 0x001F3EBA File Offset: 0x001F20BA
	public void Dispose()
	{
		this.SlotModeID = null;
		this.AmmoInChamber = 0;
		this.MagTypeCurrent = 0;
		this.Boltcatch = false;
		this.InMisfireMalfunction = false;
	}

	// Token: 0x040095DD RID: 38365
	public string SlotModeID;

	// Token: 0x040095DE RID: 38366
	public int AmmoInChamber;

	// Token: 0x040095DF RID: 38367
	public int MagTypeCurrent;

	// Token: 0x040095E0 RID: 38368
	public bool Boltcatch;

	// Token: 0x040095E1 RID: 38369
	public bool InMisfireMalfunction;
}
