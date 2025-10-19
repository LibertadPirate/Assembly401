using System;
using EFT.NextObservedPlayer;

// Token: 0x02001724 RID: 5924
public class GClass2846 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600BA92 RID: 47762 RVA: 0x001F32EF File Offset: 0x001F14EF
	public static GClass2846 CreateInstance()
	{
		return new GClass2846();
	}

	// Token: 0x17001DC9 RID: 7625
	// (get) Token: 0x0600BA93 RID: 47763 RVA: 0x001F32F6 File Offset: 0x001F14F6
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.TripwireSoundInteraction;
		}
	}

	// Token: 0x0600BA94 RID: 47764 RVA: 0x001F32FA File Offset: 0x001F14FA
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.interactionStatus);
		writer.WriteBool(this.isSuccess);
		writer.WriteBool(this.hasMultiTool);
	}

	// Token: 0x0600BA95 RID: 47765 RVA: 0x001F3321 File Offset: 0x001F1521
	public void Deserialize(EFTReaderClass reader)
	{
		this.interactionStatus = (EInteractionStatus)reader.ReadByte();
		this.isSuccess = reader.ReadBool();
		this.hasMultiTool = reader.ReadBool();
	}

	// Token: 0x0600BA96 RID: 47766 RVA: 0x001F3347 File Offset: 0x001F1547
	public ICommandMessage CloneCommand()
	{
		GClass2846 command = GClass2902.GetCommand<GClass2846>(this.Type);
		command.isSuccess = this.isSuccess;
		command.hasMultiTool = this.hasMultiTool;
		return command;
	}

	// Token: 0x0600BA97 RID: 47767 RVA: 0x001F336C File Offset: 0x001F156C
	public void Dispose()
	{
		this.isSuccess = false;
		this.hasMultiTool = false;
	}

	// Token: 0x04009594 RID: 38292
	public bool isSuccess;

	// Token: 0x04009595 RID: 38293
	public bool hasMultiTool;

	// Token: 0x04009596 RID: 38294
	public EInteractionStatus interactionStatus;
}
