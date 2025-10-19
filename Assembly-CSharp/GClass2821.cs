using System;
using EFT.NextObservedPlayer;

// Token: 0x0200170A RID: 5898
public class GClass2821 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600B9DE RID: 47582 RVA: 0x001F2848 File Offset: 0x001F0A48
	public static GClass2821 CreateInstance()
	{
		return new GClass2821();
	}

	// Token: 0x17001DAE RID: 7598
	// (get) Token: 0x0600B9DF RID: 47583 RVA: 0x001F284F File Offset: 0x001F0A4F
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.MedEffectResource;
		}
	}

	// Token: 0x0600B9E0 RID: 47584 RVA: 0x001F2852 File Offset: 0x001F0A52
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.MedItemID);
		writer.WriteFloat(this.Resource);
	}

	// Token: 0x0600B9E1 RID: 47585 RVA: 0x001F286C File Offset: 0x001F0A6C
	public void Deserialize(EFTReaderClass reader)
	{
		this.MedItemID = reader.ReadString();
		this.Resource = reader.ReadFloat();
	}

	// Token: 0x0600B9E2 RID: 47586 RVA: 0x001F2886 File Offset: 0x001F0A86
	public ICommandMessage CloneCommand()
	{
		GClass2821 command = GClass2902.GetCommand<GClass2821>(this.Type);
		command.MedItemID = this.MedItemID;
		command.Resource = this.Resource;
		return command;
	}

	// Token: 0x0600B9E3 RID: 47587 RVA: 0x001F28AB File Offset: 0x001F0AAB
	public void Dispose()
	{
		this.MedItemID = null;
		this.Resource = 0f;
	}

	// Token: 0x0400953C RID: 38204
	public string MedItemID;

	// Token: 0x0400953D RID: 38205
	public float Resource;
}
