using System;
using EFT.NextObservedPlayer;

// Token: 0x020016FE RID: 5886
public class GClass2809 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DA1 RID: 7585
	// (get) Token: 0x0600B987 RID: 47495 RVA: 0x001F223D File Offset: 0x001F043D
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.DryShotFirearm;
		}
	}

	// Token: 0x0600B988 RID: 47496 RVA: 0x001F2241 File Offset: 0x001F0441
	public static ICommandMessage CreateInstance()
	{
		return new GClass2809();
	}

	// Token: 0x0600B989 RID: 47497 RVA: 0x001F2248 File Offset: 0x001F0448
	public void Serialize(EFTWriterClass writer)
	{
	}

	// Token: 0x0600B98A RID: 47498 RVA: 0x001F224A File Offset: 0x001F044A
	public void Deserialize(EFTReaderClass reader)
	{
	}

	// Token: 0x0600B98B RID: 47499 RVA: 0x001F224C File Offset: 0x001F044C
	public ICommandMessage CloneCommand()
	{
		return GClass2902.GetCommand<GClass2809>(this.Type);
	}

	// Token: 0x0600B98C RID: 47500 RVA: 0x001F2259 File Offset: 0x001F0459
	public void Dispose()
	{
	}
}
