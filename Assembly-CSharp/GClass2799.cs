using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x020016F4 RID: 5876
public class GClass2799 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600B939 RID: 47417 RVA: 0x001F1C93 File Offset: 0x001EFE93
	public static GClass2799 CreateInstance()
	{
		return new GClass2799();
	}

	// Token: 0x17001D92 RID: 7570
	// (get) Token: 0x0600B93A RID: 47418 RVA: 0x001F1C9A File Offset: 0x001EFE9A
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ArmorDurabilityChanged;
		}
	}

	// Token: 0x0600B93B RID: 47419 RVA: 0x001F1C9E File Offset: 0x001EFE9E
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteMongoId(this.ArmorItemID);
		writer.WriteFloat(this.Durability);
		writer.WriteShort((short)this.ArmorPlateColliderMask);
	}

	// Token: 0x0600B93C RID: 47420 RVA: 0x001F1CC4 File Offset: 0x001EFEC4
	public void Deserialize(EFTReaderClass reader)
	{
		this.ArmorItemID = reader.ReadMongoId();
		this.Durability = reader.ReadFloat();
		this.ArmorPlateColliderMask = (EArmorPlateCollider)reader.ReadShort();
	}

	// Token: 0x0600B93D RID: 47421 RVA: 0x001F1CEA File Offset: 0x001EFEEA
	public ICommandMessage CloneCommand()
	{
		GClass2799 command = GClass2902.GetCommand<GClass2799>(this.Type);
		command.ArmorItemID = this.ArmorItemID;
		command.Durability = this.Durability;
		command.ArmorPlateColliderMask = this.ArmorPlateColliderMask;
		return command;
	}

	// Token: 0x0600B93E RID: 47422 RVA: 0x001F1D1B File Offset: 0x001EFF1B
	public void Dispose()
	{
		this.ArmorItemID = default(MongoID);
		this.Durability = 0f;
	}

	// Token: 0x04009506 RID: 38150
	public MongoID ArmorItemID;

	// Token: 0x04009507 RID: 38151
	public float Durability;

	// Token: 0x04009508 RID: 38152
	public EArmorPlateCollider ArmorPlateColliderMask;
}
