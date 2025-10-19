using System;
using EFT.NextObservedPlayer;

// Token: 0x02001717 RID: 5911
public class GClass2834 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DBC RID: 7612
	// (get) Token: 0x0600BA3C RID: 47676 RVA: 0x001F2D5E File Offset: 0x001F0F5E
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SetVoiceMuffledStatus;
		}
	}

	// Token: 0x0600BA3D RID: 47677 RVA: 0x001F2D62 File Offset: 0x001F0F62
	public static ICommandMessage CreateInstance()
	{
		return new GClass2834();
	}

	// Token: 0x0600BA3E RID: 47678 RVA: 0x001F2D69 File Offset: 0x001F0F69
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.IsVoiceMuffled != null);
		if (this.IsVoiceMuffled != null)
		{
			writer.WriteBool(this.IsVoiceMuffled.Value);
		}
	}

	// Token: 0x0600BA3F RID: 47679 RVA: 0x001F2D9A File Offset: 0x001F0F9A
	public void Deserialize(EFTReaderClass reader)
	{
		if (reader.ReadBool())
		{
			this.IsVoiceMuffled = new bool?(reader.ReadBool());
		}
	}

	// Token: 0x0600BA40 RID: 47680 RVA: 0x001F2DB5 File Offset: 0x001F0FB5
	public ICommandMessage CloneCommand()
	{
		GClass2834 command = GClass2902.GetCommand<GClass2834>(this.Type);
		command.IsVoiceMuffled = this.IsVoiceMuffled;
		return command;
	}

	// Token: 0x0600BA41 RID: 47681 RVA: 0x001F2DCE File Offset: 0x001F0FCE
	public void Dispose()
	{
		this.IsVoiceMuffled = null;
	}

	// Token: 0x0400956E RID: 38254
	public bool? IsVoiceMuffled;
}
