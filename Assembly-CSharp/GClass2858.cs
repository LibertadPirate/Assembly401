using System;
using EFT.NextObservedPlayer;

// Token: 0x02001730 RID: 5936
public class GClass2858 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DD5 RID: 7637
	// (get) Token: 0x0600BAE6 RID: 47846 RVA: 0x001F36AC File Offset: 0x001F18AC
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.CylinderCamoraIndex;
		}
	}

	// Token: 0x0600BAE7 RID: 47847 RVA: 0x001F36B0 File Offset: 0x001F18B0
	public static ICommandMessage CreateInstance()
	{
		return new GClass2858();
	}

	// Token: 0x0600BAE8 RID: 47848 RVA: 0x001F36B7 File Offset: 0x001F18B7
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.CamoraIndex);
		writer.WriteBool(this.HammerClosed);
	}

	// Token: 0x0600BAE9 RID: 47849 RVA: 0x001F36D1 File Offset: 0x001F18D1
	public void Deserialize(EFTReaderClass reader)
	{
		this.CamoraIndex = reader.ReadInt();
		this.HammerClosed = reader.ReadBool();
	}

	// Token: 0x0600BAEA RID: 47850 RVA: 0x001F36EB File Offset: 0x001F18EB
	public ICommandMessage CloneCommand()
	{
		GClass2858 command = GClass2902.GetCommand<GClass2858>(this.Type);
		command.CamoraIndex = this.CamoraIndex;
		command.HammerClosed = this.HammerClosed;
		return command;
	}

	// Token: 0x0600BAEB RID: 47851 RVA: 0x001F3710 File Offset: 0x001F1910
	public void Dispose()
	{
		this.CamoraIndex = 0;
		this.HammerClosed = false;
	}

	// Token: 0x040095A7 RID: 38311
	public int CamoraIndex;

	// Token: 0x040095A8 RID: 38312
	public bool HammerClosed;
}
