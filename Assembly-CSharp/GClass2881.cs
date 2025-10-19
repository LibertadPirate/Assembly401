using System;
using EFT.NextObservedPlayer;

// Token: 0x02001747 RID: 5959
public class GClass2881 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DEC RID: 7660
	// (get) Token: 0x0600BB87 RID: 48007 RVA: 0x001F41A8 File Offset: 0x001F23A8
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.RollCylinder;
		}
	}

	// Token: 0x0600BB88 RID: 48008 RVA: 0x001F41AC File Offset: 0x001F23AC
	public static ICommandMessage CreateInstance()
	{
		return new GClass2881();
	}

	// Token: 0x0600BB89 RID: 48009 RVA: 0x001F41B3 File Offset: 0x001F23B3
	public void Serialize(EFTWriterClass writer)
	{
	}

	// Token: 0x0600BB8A RID: 48010 RVA: 0x001F41B5 File Offset: 0x001F23B5
	public void Deserialize(EFTReaderClass reader)
	{
	}

	// Token: 0x0600BB8B RID: 48011 RVA: 0x001F41B7 File Offset: 0x001F23B7
	public ICommandMessage CloneCommand()
	{
		return GClass2902.GetCommand<GClass2881>(this.Type);
	}

	// Token: 0x0600BB8C RID: 48012 RVA: 0x001F41C4 File Offset: 0x001F23C4
	public void Dispose()
	{
	}
}
