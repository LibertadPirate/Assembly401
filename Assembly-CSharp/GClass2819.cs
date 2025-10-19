using System;
using EFT.NextObservedPlayer;

// Token: 0x02001708 RID: 5896
public class GClass2819 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DAC RID: 7596
	// (get) Token: 0x0600B9D0 RID: 47568 RVA: 0x001F270C File Offset: 0x001F090C
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.InventoryInteraction;
		}
	}

	// Token: 0x0600B9D1 RID: 47569 RVA: 0x001F2710 File Offset: 0x001F0910
	public static ICommandMessage CreateInstance()
	{
		return new GClass2819();
	}

	// Token: 0x0600B9D2 RID: 47570 RVA: 0x001F2717 File Offset: 0x001F0917
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.Inventory);
		writer.WriteBool(this.IsOperation);
	}

	// Token: 0x0600B9D3 RID: 47571 RVA: 0x001F2731 File Offset: 0x001F0931
	public void Deserialize(EFTReaderClass reader)
	{
		this.Inventory = reader.ReadBool();
		this.IsOperation = reader.ReadBool();
	}

	// Token: 0x0600B9D4 RID: 47572 RVA: 0x001F274B File Offset: 0x001F094B
	public ICommandMessage CloneCommand()
	{
		GClass2819 command = GClass2902.GetCommand<GClass2819>(this.Type);
		command.Inventory = this.Inventory;
		command.IsOperation = this.IsOperation;
		return command;
	}

	// Token: 0x0600B9D5 RID: 47573 RVA: 0x001F2770 File Offset: 0x001F0970
	public void Dispose()
	{
		this.Inventory = false;
		this.IsOperation = false;
	}

	// Token: 0x04009537 RID: 38199
	public bool Inventory;

	// Token: 0x04009538 RID: 38200
	public bool IsOperation;
}
