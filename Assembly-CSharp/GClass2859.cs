using System;
using EFT.NextObservedPlayer;

// Token: 0x02001731 RID: 5937
public class GClass2859 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DD6 RID: 7638
	// (get) Token: 0x0600BAED RID: 47853 RVA: 0x001F3728 File Offset: 0x001F1928
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.DischargeAmmoFromCamora;
		}
	}

	// Token: 0x0600BAEE RID: 47854 RVA: 0x001F372C File Offset: 0x001F192C
	public static ICommandMessage CreateInstance()
	{
		return new GClass2859();
	}

	// Token: 0x0600BAEF RID: 47855 RVA: 0x001F3733 File Offset: 0x001F1933
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.DischargeAmmo);
		writer.WriteInt(this.CamoraIndex);
	}

	// Token: 0x0600BAF0 RID: 47856 RVA: 0x001F374D File Offset: 0x001F194D
	public void Deserialize(EFTReaderClass reader)
	{
		this.DischargeAmmo = reader.ReadBool();
		this.CamoraIndex = reader.ReadInt();
	}

	// Token: 0x0600BAF1 RID: 47857 RVA: 0x001F3767 File Offset: 0x001F1967
	public ICommandMessage CloneCommand()
	{
		GClass2859 command = GClass2902.GetCommand<GClass2859>(this.Type);
		command.DischargeAmmo = this.DischargeAmmo;
		command.CamoraIndex = this.CamoraIndex;
		return command;
	}

	// Token: 0x0600BAF2 RID: 47858 RVA: 0x001F378C File Offset: 0x001F198C
	public void Dispose()
	{
		this.DischargeAmmo = false;
		this.CamoraIndex = 0;
	}

	// Token: 0x040095A9 RID: 38313
	public bool DischargeAmmo;

	// Token: 0x040095AA RID: 38314
	public int CamoraIndex;
}
