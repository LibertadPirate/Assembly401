using System;
using EFT.NextObservedPlayer;

// Token: 0x02001721 RID: 5921
public class GClass2843 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600BA7D RID: 47741 RVA: 0x001F3189 File Offset: 0x001F1389
	public static GClass2843 CreateInstance()
	{
		return new GClass2843();
	}

	// Token: 0x17001DC6 RID: 7622
	// (get) Token: 0x0600BA7E RID: 47742 RVA: 0x001F3190 File Offset: 0x001F1390
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.Temperature;
		}
	}

	// Token: 0x0600BA7F RID: 47743 RVA: 0x001F3193 File Offset: 0x001F1393
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteFloat(this.Temperature);
	}

	// Token: 0x0600BA80 RID: 47744 RVA: 0x001F31A1 File Offset: 0x001F13A1
	public void Deserialize(EFTReaderClass reader)
	{
		this.Temperature = reader.ReadFloat();
	}

	// Token: 0x0600BA81 RID: 47745 RVA: 0x001F31AF File Offset: 0x001F13AF
	public ICommandMessage CloneCommand()
	{
		GClass2843 command = GClass2902.GetCommand<GClass2843>(this.Type);
		command.Temperature = this.Temperature;
		return command;
	}

	// Token: 0x0600BA82 RID: 47746 RVA: 0x001F31C8 File Offset: 0x001F13C8
	public void Dispose()
	{
		this.Temperature = 0f;
	}

	// Token: 0x0400958D RID: 38285
	public float Temperature;
}
