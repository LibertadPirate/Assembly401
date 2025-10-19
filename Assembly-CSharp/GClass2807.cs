using System;
using EFT.NextObservedPlayer;

// Token: 0x020016FC RID: 5884
public class GClass2807 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001D9F RID: 7583
	// (get) Token: 0x0600B979 RID: 47481 RVA: 0x001F211A File Offset: 0x001F031A
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.DoorBreachInteraction;
		}
	}

	// Token: 0x0600B97A RID: 47482 RVA: 0x001F211E File Offset: 0x001F031E
	public static GClass2807 CreateInstance()
	{
		return new GClass2807();
	}

	// Token: 0x0600B97B RID: 47483 RVA: 0x001F2125 File Offset: 0x001F0325
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.InteractionDoor);
		writer.WriteBool(this.InteractionDoorResult);
	}

	// Token: 0x0600B97C RID: 47484 RVA: 0x001F213F File Offset: 0x001F033F
	public void Deserialize(EFTReaderClass reader)
	{
		this.InteractionDoor = reader.ReadString();
		this.InteractionDoorResult = reader.ReadBool();
	}

	// Token: 0x0600B97D RID: 47485 RVA: 0x001F2159 File Offset: 0x001F0359
	public ICommandMessage CloneCommand()
	{
		GClass2807 command = GClass2902.GetCommand<GClass2807>(this.Type);
		command.InteractionDoor = this.InteractionDoor;
		command.InteractionDoorResult = this.InteractionDoorResult;
		return command;
	}

	// Token: 0x0600B97E RID: 47486 RVA: 0x001F217E File Offset: 0x001F037E
	public void Dispose()
	{
		this.InteractionDoor = null;
		this.InteractionDoorResult = false;
	}

	// Token: 0x04009520 RID: 38176
	public string InteractionDoor;

	// Token: 0x04009521 RID: 38177
	public bool InteractionDoorResult;
}
