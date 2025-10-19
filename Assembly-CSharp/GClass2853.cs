using System;
using EFT.NextObservedPlayer;

// Token: 0x0200172B RID: 5931
public class GClass2853 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DD0 RID: 7632
	// (get) Token: 0x0600BAC3 RID: 47811 RVA: 0x001F356D File Offset: 0x001F176D
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.AbortReloadCylinderMagazine;
		}
	}

	// Token: 0x0600BAC4 RID: 47812 RVA: 0x001F3571 File Offset: 0x001F1771
	public static ICommandMessage CreateInstance()
	{
		return new GClass2853();
	}

	// Token: 0x0600BAC5 RID: 47813 RVA: 0x001F3578 File Offset: 0x001F1778
	public void Serialize(EFTWriterClass writer)
	{
	}

	// Token: 0x0600BAC6 RID: 47814 RVA: 0x001F357A File Offset: 0x001F177A
	public void Deserialize(EFTReaderClass reader)
	{
	}

	// Token: 0x0600BAC7 RID: 47815 RVA: 0x001F357C File Offset: 0x001F177C
	public ICommandMessage CloneCommand()
	{
		return GClass2902.GetCommand<GClass2853>(this.Type);
	}

	// Token: 0x0600BAC8 RID: 47816 RVA: 0x001F3589 File Offset: 0x001F1789
	public void Dispose()
	{
	}
}
