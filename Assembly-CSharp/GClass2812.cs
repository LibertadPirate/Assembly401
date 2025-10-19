using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x02001701 RID: 5889
public class GClass2812 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DA4 RID: 7588
	// (get) Token: 0x0600B99D RID: 47517 RVA: 0x001F23B8 File Offset: 0x001F05B8
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.Fold;
		}
	}

	// Token: 0x0600B99E RID: 47518 RVA: 0x001F23BC File Offset: 0x001F05BC
	public static GClass2812 CreateInstance()
	{
		return new GClass2812();
	}

	// Token: 0x0600B99F RID: 47519 RVA: 0x001F23C3 File Offset: 0x001F05C3
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteMongoId(this.ItemId);
		writer.WriteBool(this.Folded);
		writer.WriteBool(this.IsInInventory);
	}

	// Token: 0x0600B9A0 RID: 47520 RVA: 0x001F23E9 File Offset: 0x001F05E9
	public void Deserialize(EFTReaderClass reader)
	{
		this.ItemId = reader.ReadMongoId();
		this.Folded = reader.ReadBool();
		this.IsInInventory = reader.ReadBool();
	}

	// Token: 0x0600B9A1 RID: 47521 RVA: 0x001F240F File Offset: 0x001F060F
	public void Dispose()
	{
		this.ItemId = default(MongoID);
		this.Folded = false;
		this.IsInInventory = false;
	}

	// Token: 0x0600B9A2 RID: 47522 RVA: 0x001F242B File Offset: 0x001F062B
	public ICommandMessage CloneCommand()
	{
		GClass2812 command = GClass2902.GetCommand<GClass2812>(this.Type);
		command.ItemId = this.ItemId;
		command.Folded = this.Folded;
		command.IsInInventory = this.IsInInventory;
		return command;
	}

	// Token: 0x0400952A RID: 38186
	public MongoID ItemId;

	// Token: 0x0400952B RID: 38187
	public bool Folded;

	// Token: 0x0400952C RID: 38188
	public bool IsInInventory;
}
