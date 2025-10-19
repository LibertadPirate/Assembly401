using System;
using EFT.NextObservedPlayer;

// Token: 0x020016FD RID: 5885
public class GClass2808 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DA0 RID: 7584
	// (get) Token: 0x0600B980 RID: 47488 RVA: 0x001F2196 File Offset: 0x001F0396
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.DoorUnlockInteraction;
		}
	}

	// Token: 0x0600B981 RID: 47489 RVA: 0x001F219A File Offset: 0x001F039A
	public static GClass2808 CreateInstance()
	{
		return new GClass2808();
	}

	// Token: 0x0600B982 RID: 47490 RVA: 0x001F21A1 File Offset: 0x001F03A1
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.InteractionDoor);
		writer.WriteString(this.InteractionDoorKey);
		writer.WriteBool(this.InteractionDoorResult);
	}

	// Token: 0x0600B983 RID: 47491 RVA: 0x001F21C7 File Offset: 0x001F03C7
	public void Deserialize(EFTReaderClass reader)
	{
		this.InteractionDoor = reader.ReadString();
		this.InteractionDoorKey = reader.ReadString();
		this.InteractionDoorResult = reader.ReadBool();
	}

	// Token: 0x0600B984 RID: 47492 RVA: 0x001F21ED File Offset: 0x001F03ED
	public ICommandMessage CloneCommand()
	{
		GClass2808 command = GClass2902.GetCommand<GClass2808>(this.Type);
		command.InteractionDoor = this.InteractionDoor;
		command.InteractionDoorKey = this.InteractionDoorKey;
		command.InteractionDoorResult = this.InteractionDoorResult;
		return command;
	}

	// Token: 0x0600B985 RID: 47493 RVA: 0x001F221E File Offset: 0x001F041E
	public void Dispose()
	{
		this.InteractionDoor = null;
		this.InteractionDoorKey = null;
		this.InteractionDoorResult = false;
	}

	// Token: 0x04009522 RID: 38178
	public string InteractionDoor;

	// Token: 0x04009523 RID: 38179
	public string InteractionDoorKey;

	// Token: 0x04009524 RID: 38180
	public bool InteractionDoorResult;
}
