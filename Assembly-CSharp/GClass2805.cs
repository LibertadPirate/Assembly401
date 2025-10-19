using System;
using EFT.NextObservedPlayer;

// Token: 0x020016FA RID: 5882
public class GClass2805 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001D9E RID: 7582
	// (get) Token: 0x0600B96F RID: 47471 RVA: 0x001F20C1 File Offset: 0x001F02C1
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.CompassState;
		}
	}

	// Token: 0x0600B970 RID: 47472 RVA: 0x001F20C5 File Offset: 0x001F02C5
	public static ICommandMessage CreateInstance()
	{
		return new GClass2805();
	}

	// Token: 0x0600B971 RID: 47473 RVA: 0x001F20CC File Offset: 0x001F02CC
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.IsActive);
	}

	// Token: 0x0600B972 RID: 47474 RVA: 0x001F20DA File Offset: 0x001F02DA
	public void Deserialize(EFTReaderClass reader)
	{
		this.IsActive = reader.ReadBool();
	}

	// Token: 0x0600B973 RID: 47475 RVA: 0x001F20E8 File Offset: 0x001F02E8
	public ICommandMessage CloneCommand()
	{
		GClass2805 command = GClass2902.GetCommand<GClass2805>(this.Type);
		command.IsActive = this.IsActive;
		return command;
	}

	// Token: 0x0600B974 RID: 47476 RVA: 0x001F2101 File Offset: 0x001F0301
	public void Dispose()
	{
		this.IsActive = false;
	}

	// Token: 0x0400951A RID: 38170
	public bool IsActive;
}
