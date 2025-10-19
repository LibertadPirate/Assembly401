using System;
using EFT.NextObservedPlayer;

// Token: 0x02001737 RID: 5943
public class GClass2865 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DDC RID: 7644
	// (get) Token: 0x0600BB17 RID: 47895 RVA: 0x001F397B File Offset: 0x001F1B7B
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.InventoryOpenStatus;
		}
	}

	// Token: 0x0600BB18 RID: 47896 RVA: 0x001F397F File Offset: 0x001F1B7F
	public static ICommandMessage CreateInstance()
	{
		return new GClass2865();
	}

	// Token: 0x0600BB19 RID: 47897 RVA: 0x001F3986 File Offset: 0x001F1B86
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.InventoryOpen);
	}

	// Token: 0x0600BB1A RID: 47898 RVA: 0x001F3994 File Offset: 0x001F1B94
	public void Deserialize(EFTReaderClass reader)
	{
		this.InventoryOpen = reader.ReadBool();
	}

	// Token: 0x0600BB1B RID: 47899 RVA: 0x001F39A2 File Offset: 0x001F1BA2
	public ICommandMessage CloneCommand()
	{
		GClass2865 command = GClass2902.GetCommand<GClass2865>(this.Type);
		command.InventoryOpen = this.InventoryOpen;
		return command;
	}

	// Token: 0x0600BB1C RID: 47900 RVA: 0x001F39BB File Offset: 0x001F1BBB
	public void Dispose()
	{
		this.InventoryOpen = false;
	}

	// Token: 0x040095C6 RID: 38342
	public bool InventoryOpen;
}
