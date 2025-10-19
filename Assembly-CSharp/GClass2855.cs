using System;
using EFT.NextObservedPlayer;

// Token: 0x0200172D RID: 5933
public class GClass2855 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DD2 RID: 7634
	// (get) Token: 0x0600BAD1 RID: 47825 RVA: 0x001F360F File Offset: 0x001F180F
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.BoltActionReloadAfterFire;
		}
	}

	// Token: 0x0600BAD2 RID: 47826 RVA: 0x001F3613 File Offset: 0x001F1813
	public static ICommandMessage CreateInstance()
	{
		return new GClass2855();
	}

	// Token: 0x0600BAD3 RID: 47827 RVA: 0x001F361A File Offset: 0x001F181A
	public void Serialize(EFTWriterClass writer)
	{
	}

	// Token: 0x0600BAD4 RID: 47828 RVA: 0x001F361C File Offset: 0x001F181C
	public void Deserialize(EFTReaderClass reader)
	{
	}

	// Token: 0x0600BAD5 RID: 47829 RVA: 0x001F361E File Offset: 0x001F181E
	public ICommandMessage CloneCommand()
	{
		return GClass2902.GetCommand<GClass2855>(this.Type);
	}

	// Token: 0x0600BAD6 RID: 47830 RVA: 0x001F362B File Offset: 0x001F182B
	public void Dispose()
	{
	}
}
