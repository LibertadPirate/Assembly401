using System;
using EFT.NextObservedPlayer;

// Token: 0x0200174F RID: 5967
public class GClass2889 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DF4 RID: 7668
	// (get) Token: 0x0600BBBF RID: 48063 RVA: 0x001F44E3 File Offset: 0x001F26E3
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ToggleUnderbarrel;
		}
	}

	// Token: 0x0600BBC0 RID: 48064 RVA: 0x001F44E7 File Offset: 0x001F26E7
	public static ICommandMessage CreateInstance()
	{
		return new GClass2889();
	}

	// Token: 0x0600BBC1 RID: 48065 RVA: 0x001F44EE File Offset: 0x001F26EE
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.ToggleOn);
	}

	// Token: 0x0600BBC2 RID: 48066 RVA: 0x001F44FC File Offset: 0x001F26FC
	public void Deserialize(EFTReaderClass reader)
	{
		this.ToggleOn = reader.ReadBool();
	}

	// Token: 0x0600BBC3 RID: 48067 RVA: 0x001F450A File Offset: 0x001F270A
	public ICommandMessage CloneCommand()
	{
		GClass2889 command = GClass2902.GetCommand<GClass2889>(this.Type);
		command.ToggleOn = this.ToggleOn;
		return command;
	}

	// Token: 0x0600BBC4 RID: 48068 RVA: 0x001F4523 File Offset: 0x001F2723
	public void Dispose()
	{
		this.ToggleOn = false;
	}

	// Token: 0x04009633 RID: 38451
	public bool ToggleOn;
}
