using System;
using EFT.NextObservedPlayer;

// Token: 0x0200174E RID: 5966
public class GClass2888 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DF3 RID: 7667
	// (get) Token: 0x0600BBB8 RID: 48056 RVA: 0x001F4437 File Offset: 0x001F2637
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SyncStationaryMagazine;
		}
	}

	// Token: 0x0600BBB9 RID: 48057 RVA: 0x001F443B File Offset: 0x001F263B
	public static ICommandMessage CreateInstance()
	{
		return new GClass2888();
	}

	// Token: 0x0600BBBA RID: 48058 RVA: 0x001F4442 File Offset: 0x001F2642
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.StationaryWeaponID);
		writer.WriteString(this.SlotModeID);
		writer.WriteEFTItemDescriptor(this.Items);
	}

	// Token: 0x0600BBBB RID: 48059 RVA: 0x001F4468 File Offset: 0x001F2668
	public void Deserialize(EFTReaderClass reader)
	{
		this.StationaryWeaponID = reader.ReadString();
		this.SlotModeID = reader.ReadString();
		this.Items = reader.ReadEFTItemDescriptor();
	}

	// Token: 0x0600BBBC RID: 48060 RVA: 0x001F448E File Offset: 0x001F268E
	public ICommandMessage CloneCommand()
	{
		GClass2888 command = GClass2902.GetCommand<GClass2888>(this.Type);
		command.StationaryWeaponID = this.StationaryWeaponID;
		command.SlotModeID = this.SlotModeID;
		command.Items = this.Items.Clone();
		return command;
	}

	// Token: 0x0600BBBD RID: 48061 RVA: 0x001F44C4 File Offset: 0x001F26C4
	public void Dispose()
	{
		this.StationaryWeaponID = null;
		this.SlotModeID = null;
		this.Items = null;
	}

	// Token: 0x04009630 RID: 38448
	public string StationaryWeaponID;

	// Token: 0x04009631 RID: 38449
	public string SlotModeID;

	// Token: 0x04009632 RID: 38450
	public InventoryDescriptorClass Items;
}
