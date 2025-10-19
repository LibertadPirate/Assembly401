using System;
using EFT.NextObservedPlayer;

// Token: 0x02001714 RID: 5908
public class GClass2831 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DB8 RID: 7608
	// (get) Token: 0x0600BA25 RID: 47653 RVA: 0x001F2C7D File Offset: 0x001F0E7D
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SetLeftStance;
		}
	}

	// Token: 0x0600BA26 RID: 47654 RVA: 0x001F2C81 File Offset: 0x001F0E81
	public static ICommandMessage CreateInstance()
	{
		return new GClass2831();
	}

	// Token: 0x0600BA27 RID: 47655 RVA: 0x001F2C88 File Offset: 0x001F0E88
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.SetLeftStance);
	}

	// Token: 0x0600BA28 RID: 47656 RVA: 0x001F2C96 File Offset: 0x001F0E96
	public void Deserialize(EFTReaderClass reader)
	{
		this.SetLeftStance = reader.ReadBool();
	}

	// Token: 0x0600BA29 RID: 47657 RVA: 0x001F2CA4 File Offset: 0x001F0EA4
	public ICommandMessage CloneCommand()
	{
		GClass2831 command = GClass2902.GetCommand<GClass2831>(this.Type);
		command.SetLeftStance = this.SetLeftStance;
		return command;
	}

	// Token: 0x0600BA2A RID: 47658 RVA: 0x001F2CBD File Offset: 0x001F0EBD
	public void Dispose()
	{
		this.SetLeftStance = false;
	}

	// Token: 0x04009565 RID: 38245
	public bool SetLeftStance;
}
