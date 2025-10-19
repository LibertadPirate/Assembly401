using System;
using System.Runtime.CompilerServices;
using EFT.NextObservedPlayer;

// Token: 0x0200171B RID: 5915
public class GClass2838 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DC0 RID: 7616
	// (get) Token: 0x0600BA58 RID: 47704 RVA: 0x001F2F57 File Offset: 0x001F1157
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.StartSearchContent;
		}
	}

	// Token: 0x17001DC1 RID: 7617
	// (get) Token: 0x0600BA59 RID: 47705 RVA: 0x001F2F5B File Offset: 0x001F115B
	// (set) Token: 0x0600BA5A RID: 47706 RVA: 0x001F2F63 File Offset: 0x001F1163
	public string SearchSoundName { get; set; }

	// Token: 0x0600BA5B RID: 47707 RVA: 0x001F2F6C File Offset: 0x001F116C
	public static ICommandMessage CreateInstance()
	{
		return new GClass2838();
	}

	// Token: 0x0600BA5C RID: 47708 RVA: 0x001F2F73 File Offset: 0x001F1173
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.SearchSoundName);
	}

	// Token: 0x0600BA5D RID: 47709 RVA: 0x001F2F81 File Offset: 0x001F1181
	public void Deserialize(EFTReaderClass reader)
	{
		this.SearchSoundName = reader.ReadString();
	}

	// Token: 0x0600BA5E RID: 47710 RVA: 0x001F2F8F File Offset: 0x001F118F
	public void Dispose()
	{
		this.SearchSoundName = string.Empty;
	}

	// Token: 0x0600BA5F RID: 47711 RVA: 0x001F2F9C File Offset: 0x001F119C
	public ICommandMessage CloneCommand()
	{
		GClass2838 command = GClass2902.GetCommand<GClass2838>(this.Type);
		command.SearchSoundName = this.SearchSoundName;
		return command;
	}

	// Token: 0x0400957D RID: 38269
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
