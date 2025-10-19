using System;
using EFT.NextObservedPlayer;

// Token: 0x02001735 RID: 5941
public class GClass2863 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DDA RID: 7642
	// (get) Token: 0x0600BB09 RID: 47881 RVA: 0x001F38EC File Offset: 0x001F1AEC
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.IdleStateSync;
		}
	}

	// Token: 0x0600BB0A RID: 47882 RVA: 0x001F38F0 File Offset: 0x001F1AF0
	public static ICommandMessage CreateInstance()
	{
		return new GClass2863();
	}

	// Token: 0x0600BB0B RID: 47883 RVA: 0x001F38F7 File Offset: 0x001F1AF7
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.InInventory);
		writer.WriteBool(this.InLeftStance);
	}

	// Token: 0x0600BB0C RID: 47884 RVA: 0x001F3911 File Offset: 0x001F1B11
	public void Deserialize(EFTReaderClass reader)
	{
		this.InInventory = reader.ReadBool();
		this.InLeftStance = reader.ReadBool();
	}

	// Token: 0x0600BB0D RID: 47885 RVA: 0x001F392B File Offset: 0x001F1B2B
	public ICommandMessage CloneCommand()
	{
		GClass2863 command = GClass2902.GetCommand<GClass2863>(this.Type);
		command.InInventory = this.InInventory;
		command.InLeftStance = this.InLeftStance;
		return command;
	}

	// Token: 0x0600BB0E RID: 47886 RVA: 0x001F3950 File Offset: 0x001F1B50
	public void Dispose()
	{
		this.InInventory = false;
		this.InLeftStance = false;
	}

	// Token: 0x040095B6 RID: 38326
	public bool InInventory;

	// Token: 0x040095B7 RID: 38327
	public bool InLeftStance;
}
