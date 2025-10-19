using System;
using EFT.NextObservedPlayer;

// Token: 0x02001729 RID: 5929
public class GClass2851 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DCE RID: 7630
	// (get) Token: 0x0600BAB5 RID: 47797 RVA: 0x001F34F2 File Offset: 0x001F16F2
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ZombieLost;
		}
	}

	// Token: 0x0600BAB6 RID: 47798 RVA: 0x001F34F6 File Offset: 0x001F16F6
	public static ICommandMessage CreateInstance()
	{
		return new GClass2851();
	}

	// Token: 0x0600BAB7 RID: 47799 RVA: 0x001F34FD File Offset: 0x001F16FD
	public void Serialize(EFTWriterClass writer)
	{
	}

	// Token: 0x0600BAB8 RID: 47800 RVA: 0x001F34FF File Offset: 0x001F16FF
	public void Deserialize(EFTReaderClass reader)
	{
	}

	// Token: 0x0600BAB9 RID: 47801 RVA: 0x001F3501 File Offset: 0x001F1701
	public void Dispose()
	{
	}

	// Token: 0x0600BABA RID: 47802 RVA: 0x001F3503 File Offset: 0x001F1703
	public ICommandMessage CloneCommand()
	{
		return GClass2902.GetCommand<GClass2851>(this.Type);
	}
}
