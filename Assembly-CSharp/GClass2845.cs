using System;
using EFT.NextObservedPlayer;

// Token: 0x02001723 RID: 5923
public class GClass2845 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DC8 RID: 7624
	// (get) Token: 0x0600BA8B RID: 47755 RVA: 0x001F32A5 File Offset: 0x001F14A5
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ToggleBipod;
		}
	}

	// Token: 0x0600BA8C RID: 47756 RVA: 0x001F32A9 File Offset: 0x001F14A9
	public static ICommandMessage CreateInstance()
	{
		return new GClass2845();
	}

	// Token: 0x0600BA8D RID: 47757 RVA: 0x001F32B0 File Offset: 0x001F14B0
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.BipodState);
	}

	// Token: 0x0600BA8E RID: 47758 RVA: 0x001F32BE File Offset: 0x001F14BE
	public void Deserialize(EFTReaderClass reader)
	{
		this.BipodState = reader.ReadBool();
	}

	// Token: 0x0600BA8F RID: 47759 RVA: 0x001F32CC File Offset: 0x001F14CC
	public ICommandMessage CloneCommand()
	{
		GClass2845 command = GClass2902.GetCommand<GClass2845>(this.Type);
		command.BipodState = this.BipodState;
		return command;
	}

	// Token: 0x0600BA90 RID: 47760 RVA: 0x001F32E5 File Offset: 0x001F14E5
	public void Dispose()
	{
	}

	// Token: 0x04009593 RID: 38291
	public bool BipodState;
}
