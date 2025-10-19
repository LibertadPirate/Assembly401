using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x020016F9 RID: 5881
public class GClass2804 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600B968 RID: 47464 RVA: 0x001F2017 File Offset: 0x001F0217
	public static GClass2804 CreateInstance()
	{
		return new GClass2804();
	}

	// Token: 0x17001D9D RID: 7581
	// (get) Token: 0x0600B969 RID: 47465 RVA: 0x001F201E File Offset: 0x001F021E
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ModChanged;
		}
	}

	// Token: 0x0600B96A RID: 47466 RVA: 0x001F2022 File Offset: 0x001F0222
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.ModAdded);
		writer.WriteMongoId(this.RootItemId);
		writer.WritePolymorph(this.Address);
		if (this.ModAdded)
		{
			writer.WriteEFTItemDescriptor(this.ModItem);
		}
	}

	// Token: 0x0600B96B RID: 47467 RVA: 0x001F205C File Offset: 0x001F025C
	public void Deserialize(EFTReaderClass reader)
	{
		this.ModAdded = reader.ReadBool();
		this.RootItemId = reader.ReadMongoId();
		this.Address = reader.ReadPolymorph<GClass1950>();
		if (this.ModAdded)
		{
			this.ModItem = reader.ReadEFTItemDescriptor();
		}
	}

	// Token: 0x0600B96C RID: 47468 RVA: 0x0052BA20 File Offset: 0x00529C20
	public ICommandMessage CloneCommand()
	{
		GClass2804 command = GClass2902.GetCommand<GClass2804>(this.Type);
		command.ModAdded = this.ModAdded;
		command.RootItemId = this.RootItemId;
		command.Address = this.Address.Clone();
		command.ModItem = this.ModItem.Clone();
		return command;
	}

	// Token: 0x0600B96D RID: 47469 RVA: 0x001F2096 File Offset: 0x001F0296
	public void Dispose()
	{
		this.ModAdded = false;
		this.RootItemId = default(MongoID);
		this.Address = null;
		this.ModItem = null;
	}

	// Token: 0x04009516 RID: 38166
	public bool ModAdded;

	// Token: 0x04009517 RID: 38167
	public MongoID RootItemId;

	// Token: 0x04009518 RID: 38168
	public GClass1950 Address;

	// Token: 0x04009519 RID: 38169
	[GAttribute30]
	public InventoryDescriptorClass ModItem;
}
