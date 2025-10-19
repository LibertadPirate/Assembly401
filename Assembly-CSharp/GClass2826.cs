using System;
using EFT.NextObservedPlayer;

// Token: 0x0200170F RID: 5903
public class GClass2826 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DB3 RID: 7603
	// (get) Token: 0x0600BA01 RID: 47617 RVA: 0x001F2A1C File Offset: 0x001F0C1C
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.Pickup;
		}
	}

	// Token: 0x0600BA02 RID: 47618 RVA: 0x001F2A20 File Offset: 0x001F0C20
	public static GClass2826 CreateInstance()
	{
		return new GClass2826();
	}

	// Token: 0x0600BA03 RID: 47619 RVA: 0x001F2A27 File Offset: 0x001F0C27
	public ICommandMessage CloneCommand()
	{
		GClass2826 command = GClass2902.GetCommand<GClass2826>(this.Type);
		command.Pickup = this.Pickup;
		return command;
	}

	// Token: 0x0600BA04 RID: 47620 RVA: 0x001F2A40 File Offset: 0x001F0C40
	public void Deserialize(EFTReaderClass reader)
	{
		this.Pickup = reader.ReadBool();
	}

	// Token: 0x0600BA05 RID: 47621 RVA: 0x001F2A4E File Offset: 0x001F0C4E
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.Pickup);
	}

	// Token: 0x0600BA06 RID: 47622 RVA: 0x001F2A5C File Offset: 0x001F0C5C
	public void Dispose()
	{
		this.Pickup = false;
	}

	// Token: 0x0400954F RID: 38223
	public bool Pickup;
}
