using System;
using EFT.NextObservedPlayer;

// Token: 0x0200171C RID: 5916
public class GClass2839 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DC2 RID: 7618
	// (get) Token: 0x0600BA61 RID: 47713 RVA: 0x001F2FBD File Offset: 0x001F11BD
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.StopSearchContent;
		}
	}

	// Token: 0x0600BA62 RID: 47714 RVA: 0x001F2FC1 File Offset: 0x001F11C1
	public static ICommandMessage CreateInstance()
	{
		return new GClass2839();
	}

	// Token: 0x0600BA63 RID: 47715 RVA: 0x001F2FC8 File Offset: 0x001F11C8
	public void Serialize(EFTWriterClass writer)
	{
	}

	// Token: 0x0600BA64 RID: 47716 RVA: 0x001F2FCA File Offset: 0x001F11CA
	public void Deserialize(EFTReaderClass reader)
	{
	}

	// Token: 0x0600BA65 RID: 47717 RVA: 0x001F2FCC File Offset: 0x001F11CC
	public void Dispose()
	{
	}

	// Token: 0x0600BA66 RID: 47718 RVA: 0x001F2FCE File Offset: 0x001F11CE
	public ICommandMessage CloneCommand()
	{
		return GClass2902.GetCommand<GClass2839>(this.Type);
	}
}
