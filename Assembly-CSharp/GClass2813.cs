using System;
using EFT.NextObservedPlayer;

// Token: 0x02001702 RID: 5890
public class GClass2813 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600B9A4 RID: 47524 RVA: 0x001F2464 File Offset: 0x001F0664
	public static GClass2813 CreateInstance()
	{
		return new GClass2813();
	}

	// Token: 0x17001DA5 RID: 7589
	// (get) Token: 0x0600B9A5 RID: 47525 RVA: 0x001F246B File Offset: 0x001F066B
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.Gesture;
		}
	}

	// Token: 0x0600B9A6 RID: 47526 RVA: 0x001F246F File Offset: 0x001F066F
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.Gesture);
	}

	// Token: 0x0600B9A7 RID: 47527 RVA: 0x001F247D File Offset: 0x001F067D
	public void Deserialize(EFTReaderClass reader)
	{
		this.Gesture = (EInteraction)reader.ReadByte();
	}

	// Token: 0x0600B9A8 RID: 47528 RVA: 0x001F248B File Offset: 0x001F068B
	public ICommandMessage CloneCommand()
	{
		GClass2813 command = GClass2902.GetCommand<GClass2813>(this.Type);
		command.Gesture = this.Gesture;
		return command;
	}

	// Token: 0x0600B9A9 RID: 47529 RVA: 0x001F24A4 File Offset: 0x001F06A4
	public void Dispose()
	{
		this.Gesture = EInteraction.None;
	}

	// Token: 0x0400952D RID: 38189
	public EInteraction Gesture;
}
