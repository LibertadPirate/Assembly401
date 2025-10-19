using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x0200173F RID: 5951
public class GClass2873 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DE4 RID: 7652
	// (get) Token: 0x0600BB4F RID: 47951 RVA: 0x001F3EE7 File Offset: 0x001F20E7
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.RadioTransmitterStatus;
		}
	}

	// Token: 0x0600BB50 RID: 47952 RVA: 0x001F3EEB File Offset: 0x001F20EB
	public static ICommandMessage CreateInstance()
	{
		return new GClass2873();
	}

	// Token: 0x0600BB51 RID: 47953 RVA: 0x001F3EF2 File Offset: 0x001F20F2
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.RadioTransmitterStatus);
	}

	// Token: 0x0600BB52 RID: 47954 RVA: 0x001F3F01 File Offset: 0x001F2101
	public void Deserialize(EFTReaderClass reader)
	{
		this.RadioTransmitterStatus = (RadioTransmitterStatus)reader.ReadByte();
	}

	// Token: 0x0600BB53 RID: 47955 RVA: 0x001F3F0F File Offset: 0x001F210F
	public ICommandMessage CloneCommand()
	{
		GClass2873 command = GClass2902.GetCommand<GClass2873>(this.Type);
		command.RadioTransmitterStatus = this.RadioTransmitterStatus;
		return command;
	}

	// Token: 0x0600BB54 RID: 47956 RVA: 0x001F3F28 File Offset: 0x001F2128
	public void Dispose()
	{
		this.RadioTransmitterStatus = RadioTransmitterStatus.NotInitialized;
	}

	// Token: 0x040095E2 RID: 38370
	public RadioTransmitterStatus RadioTransmitterStatus;
}
