using System;
using System.Runtime.CompilerServices;
using EFT.NextObservedPlayer;

// Token: 0x02001707 RID: 5895
public class GClass2818 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DAA RID: 7594
	// (get) Token: 0x0600B9C7 RID: 47559 RVA: 0x001F26AA File Offset: 0x001F08AA
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.Interaction;
		}
	}

	// Token: 0x17001DAB RID: 7595
	// (get) Token: 0x0600B9C8 RID: 47560 RVA: 0x001F26AE File Offset: 0x001F08AE
	// (set) Token: 0x0600B9C9 RID: 47561 RVA: 0x001F26B6 File Offset: 0x001F08B6
	public EInteraction Interaction { get; set; }

	// Token: 0x0600B9CA RID: 47562 RVA: 0x001F26BF File Offset: 0x001F08BF
	public static ICommandMessage CreateInstance()
	{
		return new GClass2818();
	}

	// Token: 0x0600B9CB RID: 47563 RVA: 0x001F26C6 File Offset: 0x001F08C6
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.Interaction);
	}

	// Token: 0x0600B9CC RID: 47564 RVA: 0x001F26D4 File Offset: 0x001F08D4
	public void Deserialize(EFTReaderClass reader)
	{
		this.Interaction = (EInteraction)reader.ReadByte();
	}

	// Token: 0x0600B9CD RID: 47565 RVA: 0x001F26E2 File Offset: 0x001F08E2
	public ICommandMessage CloneCommand()
	{
		GClass2818 command = GClass2902.GetCommand<GClass2818>(this.Type);
		command.Interaction = this.Interaction;
		return command;
	}

	// Token: 0x0600B9CE RID: 47566 RVA: 0x001F26FB File Offset: 0x001F08FB
	public void Dispose()
	{
		this.Interaction = EInteraction.None;
	}

	// Token: 0x04009536 RID: 38198
	[CompilerGenerated]
	[NonSerialized]
	public EInteraction Einteraction_0;
}
