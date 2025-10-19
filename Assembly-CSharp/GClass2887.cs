using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x0200174D RID: 5965
public class GClass2887 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DF2 RID: 7666
	// (get) Token: 0x0600BBB1 RID: 48049 RVA: 0x001F43DC File Offset: 0x001F25DC
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SyncCylinderMagazine;
		}
	}

	// Token: 0x0600BBB2 RID: 48050 RVA: 0x001F43E0 File Offset: 0x001F25E0
	public static ICommandMessage CreateInstance()
	{
		return new GClass2887();
	}

	// Token: 0x0600BBB3 RID: 48051 RVA: 0x0052D6F8 File Offset: 0x0052B8F8
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.CurrentCamoraIndex);
		writer.WriteInt(this.AmmoInChambers.Length);
		foreach (MongoID mongoId in this.AmmoInChambers)
		{
			writer.WriteNullableMongoId(mongoId);
		}
		writer.WriteInt(this.ShellsInChambers.Length);
		foreach (MongoID mongoId2 in this.ShellsInChambers)
		{
			writer.WriteNullableMongoId(mongoId2);
		}
	}

	// Token: 0x0600BBB4 RID: 48052 RVA: 0x0052D778 File Offset: 0x0052B978
	public void Deserialize(EFTReaderClass reader)
	{
		this.CurrentCamoraIndex = reader.ReadInt();
		int num = reader.ReadInt();
		this.AmmoInChambers = new MongoID?[num];
		for (int i = 0; i < num; i++)
		{
			this.AmmoInChambers[i] = reader.ReadNullableMongoId();
		}
		int num2 = reader.ReadInt();
		this.ShellsInChambers = new MongoID?[num2];
		for (int j = 0; j < num2; j++)
		{
			this.ShellsInChambers[j] = reader.ReadNullableMongoId();
		}
	}

	// Token: 0x0600BBB5 RID: 48053 RVA: 0x001F43E7 File Offset: 0x001F25E7
	public ICommandMessage CloneCommand()
	{
		GClass2887 command = GClass2902.GetCommand<GClass2887>(this.Type);
		command.CurrentCamoraIndex = this.CurrentCamoraIndex;
		command.AmmoInChambers = this.AmmoInChambers;
		command.ShellsInChambers = this.ShellsInChambers;
		return command;
	}

	// Token: 0x0600BBB6 RID: 48054 RVA: 0x001F4418 File Offset: 0x001F2618
	public void Dispose()
	{
		this.CurrentCamoraIndex = 0;
		this.AmmoInChambers = null;
		this.ShellsInChambers = null;
	}

	// Token: 0x0400962D RID: 38445
	public int CurrentCamoraIndex;

	// Token: 0x0400962E RID: 38446
	public MongoID?[] AmmoInChambers;

	// Token: 0x0400962F RID: 38447
	public MongoID?[] ShellsInChambers;
}
