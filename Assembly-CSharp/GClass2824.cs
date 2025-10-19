using System;
using EFT.NextObservedPlayer;

// Token: 0x0200170D RID: 5901
public class GClass2824 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600B9F3 RID: 47603 RVA: 0x001F298E File Offset: 0x001F0B8E
	public static GClass2824 CreateInstance()
	{
		return new GClass2824();
	}

	// Token: 0x17001DB1 RID: 7601
	// (get) Token: 0x0600B9F4 RID: 47604 RVA: 0x001F2995 File Offset: 0x001F0B95
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.Phrase;
		}
	}

	// Token: 0x0600B9F5 RID: 47605 RVA: 0x001F2998 File Offset: 0x001F0B98
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.PhraseId);
		writer.WriteByte((byte)this.PhraseCommand);
	}

	// Token: 0x0600B9F6 RID: 47606 RVA: 0x001F29B3 File Offset: 0x001F0BB3
	public void Deserialize(EFTReaderClass reader)
	{
		this.PhraseId = reader.ReadInt();
		this.PhraseCommand = (EPhraseTrigger)reader.ReadByte();
	}

	// Token: 0x0600B9F7 RID: 47607 RVA: 0x001F29CD File Offset: 0x001F0BCD
	public ICommandMessage CloneCommand()
	{
		GClass2824 command = GClass2902.GetCommand<GClass2824>(this.Type);
		command.PhraseId = this.PhraseId;
		command.PhraseCommand = this.PhraseCommand;
		return command;
	}

	// Token: 0x0600B9F8 RID: 47608 RVA: 0x001F29F2 File Offset: 0x001F0BF2
	public void Dispose()
	{
		this.PhraseId = 0;
		this.PhraseCommand = EPhraseTrigger.None;
	}

	// Token: 0x04009546 RID: 38214
	public int PhraseId;

	// Token: 0x04009547 RID: 38215
	public EPhraseTrigger PhraseCommand;
}
