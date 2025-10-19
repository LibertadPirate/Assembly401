using System;
using System.Collections.Generic;
using System.Linq;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;

// Token: 0x020016F5 RID: 5877
public class GClass2800 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600B940 RID: 47424 RVA: 0x001F1D3C File Offset: 0x001EFF3C
	public static GClass2800 CreateInstance()
	{
		return new GClass2800();
	}

	// Token: 0x17001D93 RID: 7571
	// (get) Token: 0x0600B941 RID: 47425 RVA: 0x001F1D43 File Offset: 0x001EFF43
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ArmorChangedInfo;
		}
	}

	// Token: 0x0600B942 RID: 47426 RVA: 0x0052B680 File Offset: 0x00529880
	public void Serialize(EFTWriterClass writer)
	{
		IEnumerable<MongoID> removeItemIDs = this.RemoveItemIDs;
		int value = (removeItemIDs != null) ? removeItemIDs.Count<MongoID>() : 0;
		writer.WriteInt(value);
		if (this.RemoveItemIDs != null)
		{
			foreach (MongoID mongoId in this.RemoveItemIDs)
			{
				writer.WriteMongoId(mongoId);
			}
		}
		writer.WriteBool(this.Added);
		writer.WriteShort((short)this.ArmorPlateColliderMask);
		if (!this.Added)
		{
			return;
		}
		IEnumerable<GClass2903> armorInfos = this.ArmorInfos;
		int num = (armorInfos != null) ? armorInfos.Count<GClass2903>() : 0;
		writer.WriteInt(num);
		if (num != 0 && this.ArmorInfos != null)
		{
			foreach (GClass2903 gclass in this.ArmorInfos)
			{
				writer.WriteMongoId(gclass.itemID);
				writer.WriteByte((byte)gclass.armorType);
				writer.WriteFloat(gclass.maxDurability);
				writer.WriteFloat(gclass.durability);
				writer.WriteInt(gclass.templateDurability);
				writer.WriteVector3(gclass.ricochetValues);
				writer.WriteInt(gclass.armorClass);
				writer.WriteByte((byte)gclass.material);
				writer.WriteInt(gclass.armorColliders.Count);
				foreach (EBodyPartColliderType ebodyPartColliderType in gclass.armorColliders)
				{
					writer.WriteByte((byte)ebodyPartColliderType);
				}
				writer.WriteShort((short)gclass.armorPlateColliderMask);
				writer.WriteBool(gclass.isComposite);
				if (gclass.isComposite)
				{
					writer.WriteBool(gclass.isToggledAndOff);
				}
			}
			return;
		}
	}

	// Token: 0x0600B943 RID: 47427 RVA: 0x0052B898 File Offset: 0x00529A98
	public void Deserialize(EFTReaderClass reader)
	{
		int num = reader.ReadInt();
		if (num > 0)
		{
			MongoID[] array = new MongoID[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = reader.ReadMongoId();
			}
			this.RemoveItemIDs = array;
		}
		else
		{
			this.RemoveItemIDs = Array.Empty<MongoID>();
		}
		this.Added = reader.ReadBool();
		this.ArmorPlateColliderMask = (EArmorPlateCollider)reader.ReadShort();
		if (!this.Added)
		{
			return;
		}
		int num2 = reader.ReadInt();
		if (num2 == 0)
		{
			return;
		}
		GClass2903[] array2 = new GClass2903[num2];
		for (int j = 0; j < array2.Length; j++)
		{
			GClass2903 gclass = new GClass2903();
			gclass.itemID = reader.ReadMongoId();
			gclass.armorType = (EArmorType)reader.ReadByte();
			gclass.maxDurability = reader.ReadFloat();
			gclass.durability = reader.ReadFloat();
			gclass.templateDurability = reader.ReadInt();
			gclass.ricochetValues = reader.ReadVector3();
			gclass.armorClass = reader.ReadInt();
			gclass.material = (MaterialType)reader.ReadByte();
			int num3 = reader.ReadInt();
			if (num3 > 0)
			{
				gclass.armorColliders = new List<EBodyPartColliderType>(num3);
				for (int k = 0; k < num3; k++)
				{
					gclass.armorColliders.Add((EBodyPartColliderType)reader.ReadByte());
				}
			}
			gclass.armorPlateColliderMask = (EArmorPlateCollider)reader.ReadShort();
			gclass.isComposite = reader.ReadBool();
			if (!gclass.isComposite)
			{
				return;
			}
			gclass.isToggledAndOff = reader.ReadBool();
			array2[j] = gclass;
		}
		this.ArmorInfos = array2;
	}

	// Token: 0x0600B944 RID: 47428 RVA: 0x001F1D47 File Offset: 0x001EFF47
	public ICommandMessage CloneCommand()
	{
		GClass2800 command = GClass2902.GetCommand<GClass2800>(this.Type);
		command.ArmorPlateColliderMask = this.ArmorPlateColliderMask;
		command.RemoveItemIDs = this.RemoveItemIDs;
		command.Added = this.Added;
		command.ArmorInfos = this.ArmorInfos;
		return command;
	}

	// Token: 0x0600B945 RID: 47429 RVA: 0x001F1D84 File Offset: 0x001EFF84
	public void Dispose()
	{
		this.RemoveItemIDs = null;
		this.Added = false;
		this.ArmorInfos = null;
		this.ArmorPlateColliderMask = (EArmorPlateCollider)0;
	}

	// Token: 0x04009509 RID: 38153
	public bool Added;

	// Token: 0x0400950A RID: 38154
	public EArmorPlateCollider ArmorPlateColliderMask;

	// Token: 0x0400950B RID: 38155
	public IEnumerable<GClass2903> ArmorInfos;

	// Token: 0x0400950C RID: 38156
	public IEnumerable<MongoID> RemoveItemIDs;
}
