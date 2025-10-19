using System;
using EFT.NextObservedPlayer;

// Token: 0x0200172E RID: 5934
public class GClass2856 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DD3 RID: 7635
	// (get) Token: 0x0600BAD8 RID: 47832 RVA: 0x001F3635 File Offset: 0x001F1835
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.BreakMeleeCombo;
		}
	}

	// Token: 0x0600BAD9 RID: 47833 RVA: 0x001F3639 File Offset: 0x001F1839
	public static GClass2856 CreateInstance()
	{
		return new GClass2856();
	}

	// Token: 0x0600BADA RID: 47834 RVA: 0x001F3640 File Offset: 0x001F1840
	public void Serialize(EFTWriterClass writer)
	{
	}

	// Token: 0x0600BADB RID: 47835 RVA: 0x001F3642 File Offset: 0x001F1842
	public void Deserialize(EFTReaderClass reader)
	{
	}

	// Token: 0x0600BADC RID: 47836 RVA: 0x001F3644 File Offset: 0x001F1844
	public ICommandMessage CloneCommand()
	{
		return GClass2902.GetCommand<GClass2856>(this.Type);
	}

	// Token: 0x0600BADD RID: 47837 RVA: 0x001F3651 File Offset: 0x001F1851
	public void Dispose()
	{
	}
}
