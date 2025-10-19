using System;
using EFT.NextObservedPlayer;

// Token: 0x02001706 RID: 5894
public class GClass2817 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DA9 RID: 7593
	// (get) Token: 0x0600B9C0 RID: 47552 RVA: 0x001F262E File Offset: 0x001F082E
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.Interact;
		}
	}

	// Token: 0x0600B9C1 RID: 47553 RVA: 0x001F2632 File Offset: 0x001F0832
	public static ICommandMessage CreateInstance()
	{
		return new GClass2817();
	}

	// Token: 0x0600B9C2 RID: 47554 RVA: 0x001F2639 File Offset: 0x001F0839
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.IsInteract);
		writer.WriteInt(this.AnimationIndex);
	}

	// Token: 0x0600B9C3 RID: 47555 RVA: 0x001F2653 File Offset: 0x001F0853
	public void Deserialize(EFTReaderClass reader)
	{
		this.IsInteract = reader.ReadBool();
		this.AnimationIndex = reader.ReadInt();
	}

	// Token: 0x0600B9C4 RID: 47556 RVA: 0x001F266D File Offset: 0x001F086D
	public ICommandMessage CloneCommand()
	{
		GClass2817 command = GClass2902.GetCommand<GClass2817>(this.Type);
		command.IsInteract = this.IsInteract;
		command.AnimationIndex = this.AnimationIndex;
		return command;
	}

	// Token: 0x0600B9C5 RID: 47557 RVA: 0x001F2692 File Offset: 0x001F0892
	public void Dispose()
	{
		this.IsInteract = false;
		this.AnimationIndex = 0;
	}

	// Token: 0x04009534 RID: 38196
	public bool IsInteract;

	// Token: 0x04009535 RID: 38197
	public int AnimationIndex;
}
