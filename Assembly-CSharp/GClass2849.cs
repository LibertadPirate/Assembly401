using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x02001727 RID: 5927
public class GClass2849 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600BAA7 RID: 47783 RVA: 0x001F344D File Offset: 0x001F164D
	public static GClass2849 CreateInstance()
	{
		return new GClass2849();
	}

	// Token: 0x17001DCC RID: 7628
	// (get) Token: 0x0600BAA8 RID: 47784 RVA: 0x001F3454 File Offset: 0x001F1654
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.VoIP;
		}
	}

	// Token: 0x0600BAA9 RID: 47785 RVA: 0x001F3457 File Offset: 0x001F1657
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.VoIPState);
	}

	// Token: 0x0600BAAA RID: 47786 RVA: 0x001F3465 File Offset: 0x001F1665
	public void Deserialize(EFTReaderClass reader)
	{
		this.VoIPState = (Player.EVoipState)reader.ReadByte();
	}

	// Token: 0x0600BAAB RID: 47787 RVA: 0x001F3473 File Offset: 0x001F1673
	public ICommandMessage CloneCommand()
	{
		GClass2849 command = GClass2902.GetCommand<GClass2849>(this.Type);
		command.VoIPState = this.VoIPState;
		return command;
	}

	// Token: 0x0600BAAC RID: 47788 RVA: 0x001F348C File Offset: 0x001F168C
	public void Dispose()
	{
		this.VoIPState = Player.EVoipState.NotAvailable;
	}

	// Token: 0x040095A1 RID: 38305
	public Player.EVoipState VoIPState;
}
