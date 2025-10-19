using System;
using EFT.NextObservedPlayer;

// Token: 0x02001748 RID: 5960
public class GClass2882 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DED RID: 7661
	// (get) Token: 0x0600BB8E RID: 48014 RVA: 0x001F41CE File Offset: 0x001F23CE
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SetAbortReloadInternalMagWithOpenBolt;
		}
	}

	// Token: 0x0600BB8F RID: 48015 RVA: 0x001F41D2 File Offset: 0x001F23D2
	public static ICommandMessage CreateInstance()
	{
		return new GClass2882();
	}

	// Token: 0x0600BB90 RID: 48016 RVA: 0x001F41D9 File Offset: 0x001F23D9
	public void Serialize(EFTWriterClass writer)
	{
	}

	// Token: 0x0600BB91 RID: 48017 RVA: 0x001F41DB File Offset: 0x001F23DB
	public void Deserialize(EFTReaderClass reader)
	{
	}

	// Token: 0x0600BB92 RID: 48018 RVA: 0x001F41DD File Offset: 0x001F23DD
	public ICommandMessage CloneCommand()
	{
		return GClass2902.GetCommand<GClass2882>(this.Type);
	}

	// Token: 0x0600BB93 RID: 48019 RVA: 0x001F41EA File Offset: 0x001F23EA
	public void Dispose()
	{
	}
}
