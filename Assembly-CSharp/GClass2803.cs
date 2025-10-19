using System;
using EFT;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using JetBrains.Annotations;

// Token: 0x020016F8 RID: 5880
public class GClass2803 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600B961 RID: 47457 RVA: 0x001F1F5E File Offset: 0x001F015E
	public static GClass2803 CreateInstance()
	{
		return new GClass2803();
	}

	// Token: 0x17001D9C RID: 7580
	// (get) Token: 0x0600B962 RID: 47458 RVA: 0x001F1F65 File Offset: 0x001F0165
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.EquipChanged;
		}
	}

	// Token: 0x0600B963 RID: 47459 RVA: 0x001F1F69 File Offset: 0x001F0169
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.SlotType);
		writer.WriteMongoId(this.ItemId);
		writer.WritePolymorph(this.Item);
	}

	// Token: 0x0600B964 RID: 47460 RVA: 0x001F1F90 File Offset: 0x001F0190
	public void Deserialize(EFTReaderClass reader)
	{
		this.SlotType = (EquipmentSlot)reader.ReadByte();
		this.ItemId = reader.ReadMongoId();
		this.Item = reader.ReadPolymorph<InventoryDescriptorClass>();
	}

	// Token: 0x0600B965 RID: 47461 RVA: 0x001F1FB6 File Offset: 0x001F01B6
	public ICommandMessage CloneCommand()
	{
		GClass2803 command = GClass2902.GetCommand<GClass2803>(this.Type);
		command.SlotType = this.SlotType;
		command.ItemId = this.ItemId;
		InventoryDescriptorClass item = this.Item;
		command.Item = ((item != null) ? item.Clone() : null);
		return command;
	}

	// Token: 0x0600B966 RID: 47462 RVA: 0x001F1FF3 File Offset: 0x001F01F3
	public void Dispose()
	{
		this.SlotType = EquipmentSlot.FirstPrimaryWeapon;
		this.ItemId = default(MongoID);
		this.Item = null;
	}

	// Token: 0x04009513 RID: 38163
	public EquipmentSlot SlotType;

	// Token: 0x04009514 RID: 38164
	public MongoID ItemId;

	// Token: 0x04009515 RID: 38165
	[CanBeNull]
	public InventoryDescriptorClass Item;
}
