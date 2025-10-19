using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x02001704 RID: 5892
public class GClass2815 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DA7 RID: 7591
	// (get) Token: 0x0600B9B2 RID: 47538 RVA: 0x001F2532 File Offset: 0x001F0732
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.HeadGearToggle;
		}
	}

	// Token: 0x0600B9B3 RID: 47539 RVA: 0x001F2536 File Offset: 0x001F0736
	public static GClass2815 CreateInstance()
	{
		return new GClass2815();
	}

	// Token: 0x0600B9B4 RID: 47540 RVA: 0x001F253D File Offset: 0x001F073D
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteMongoId(this.ItemId);
		writer.WriteBool(this.State);
	}

	// Token: 0x0600B9B5 RID: 47541 RVA: 0x001F2557 File Offset: 0x001F0757
	public void Deserialize(EFTReaderClass reader)
	{
		this.ItemId = reader.ReadMongoId();
		this.State = reader.ReadBool();
	}

	// Token: 0x0600B9B6 RID: 47542 RVA: 0x001F2571 File Offset: 0x001F0771
	public void Dispose()
	{
		this.ItemId = default(MongoID);
		this.State = false;
	}

	// Token: 0x0600B9B7 RID: 47543 RVA: 0x001F2586 File Offset: 0x001F0786
	public ICommandMessage CloneCommand()
	{
		GClass2815 command = GClass2902.GetCommand<GClass2815>(this.Type);
		command.ItemId = this.ItemId;
		command.State = this.State;
		return command;
	}

	// Token: 0x04009530 RID: 38192
	public MongoID ItemId;

	// Token: 0x04009531 RID: 38193
	public bool State;
}
