using System;
using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x02001760 RID: 5984
public struct GStruct330
{
	// Token: 0x0600BC38 RID: 48184 RVA: 0x0052E8D4 File Offset: 0x0052CAD4
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBytesAndSize(this.ResourcesForLoad, 0, this.ResourcesForLoad.Length);
		writer.WriteBytesAndSize(this.CustomizationForLoad, 0, this.CustomizationForLoad.Length);
		writer.WriteFloat(this.RemoteTime);
		writer.WriteVector3(this.BodyPosition);
		this.SerializeCustomization(writer);
		writer.WriteByte((byte)this.Side);
		writer.WriteByte((byte)this.WildSpawnType);
		writer.WriteString(this.GroupID);
		writer.WriteString(this.TeamID);
		writer.WriteBool(this.IsAI);
		writer.WriteString(this.ProfileID);
		writer.WriteByte((byte)this.VoIPState);
		writer.WriteString(this.NickName);
		writer.WriteString(this.AccountId);
		writer.WriteShort((short)this.ArmorPlateColliderMask);
		writer.WriteBool(this.UseSimplifiedSkeleton);
		writer.WriteEFTInventoryDescriptor(new EFTInventoryClass(this.Inventory, GClass2241.Instance));
		this.HandsController.Serialize(writer);
		this.SerializeArmorsInfo(writer);
		this.ArenaObservedPlayerSpawnMessage.Serialize(writer);
		this.MountingMessage.Serialize(writer);
	}

	// Token: 0x0600BC39 RID: 48185 RVA: 0x0052E9F4 File Offset: 0x0052CBF4
	public void Deserialize(EFTReaderClass reader)
	{
		this.ResourcesForLoad = reader.ReadBytesAndSize();
		this.CustomizationForLoad = reader.ReadBytesAndSize();
		this.RemoteTime = reader.ReadFloat();
		this.BodyPosition = reader.ReadVector3();
		this.DeserializeCustomization(reader);
		this.Side = (EPlayerSide)reader.ReadByte();
		this.WildSpawnType = (WildSpawnType)reader.ReadByte();
		this.GroupID = reader.ReadString();
		this.TeamID = reader.ReadString();
		this.IsAI = reader.ReadBool();
		this.ProfileID = reader.ReadString();
		this.VoIPState = (Player.EVoipState)reader.ReadByte();
		this.NickName = reader.ReadString();
		this.AccountId = reader.ReadString();
		this.ArmorPlateColliderMask = (EArmorPlateCollider)reader.ReadShort();
		this.UseSimplifiedSkeleton = reader.ReadBool();
		this.Inventory = Inventory.Deserialize(reader);
		this.HandsController = GClass2902.GetCommand<GClass2830>(CommandMessageType.SetHands);
		this.HandsController.Deserialize(reader);
		this.DeserializeArmorsInfo(reader);
		this.ArenaObservedPlayerSpawnMessage.Deserialize(reader);
		this.MountingMessage = GClass2902.GetCommand<GClass2823>(CommandMessageType.Mounting);
		this.MountingMessage.Deserialize(reader);
	}

	// Token: 0x0600BC3A RID: 48186 RVA: 0x0052EB10 File Offset: 0x0052CD10
	public void SerializeCustomization(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.Customization.Count);
		foreach (KeyValuePair<EBodyModelPart, MongoID> keyValuePair in this.Customization)
		{
			EBodyModelPart ebodyModelPart;
			MongoID mongoID;
			keyValuePair.Deconstruct(out ebodyModelPart, out mongoID);
			EBodyModelPart ebodyModelPart2 = ebodyModelPart;
			MongoID mongoId = mongoID;
			writer.WriteByte((byte)ebodyModelPart2);
			writer.WriteMongoId(mongoId);
		}
	}

	// Token: 0x0600BC3B RID: 48187 RVA: 0x0052EB90 File Offset: 0x0052CD90
	public void DeserializeCustomization(EFTReaderClass reader)
	{
		byte b = reader.ReadByte();
		this.Customization = new Dictionary<EBodyModelPart, MongoID>((int)b);
		for (int i = 0; i < (int)b; i++)
		{
			this.Customization.Add((EBodyModelPart)reader.ReadByte(), reader.ReadMongoId());
		}
	}

	// Token: 0x0600BC3C RID: 48188 RVA: 0x0052EBD4 File Offset: 0x0052CDD4
	public void SerializeArmorsInfo(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.ArmorsInfo.Count);
		foreach (GClass2903 gclass in this.ArmorsInfo)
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
	}

	// Token: 0x0600BC3D RID: 48189 RVA: 0x0052ED1C File Offset: 0x0052CF1C
	public void DeserializeArmorsInfo(EFTReaderClass reader)
	{
		byte b = reader.ReadByte();
		this.ArmorsInfo = new List<GClass2903>((int)b);
		for (int i = 0; i < (int)b; i++)
		{
			GClass2903 gclass = new GClass2903
			{
				itemID = reader.ReadMongoId(),
				armorType = (EArmorType)reader.ReadByte(),
				maxDurability = reader.ReadFloat(),
				durability = reader.ReadFloat(),
				templateDurability = reader.ReadInt(),
				ricochetValues = reader.ReadVector3(),
				armorClass = reader.ReadInt(),
				material = (MaterialType)reader.ReadByte()
			};
			int num = reader.ReadInt();
			if (num > 0)
			{
				gclass.armorColliders = new List<EBodyPartColliderType>(num);
				for (int j = 0; j < num; j++)
				{
					gclass.armorColliders.Add((EBodyPartColliderType)reader.ReadByte());
				}
			}
			gclass.armorPlateColliderMask = (EArmorPlateCollider)reader.ReadShort();
			gclass.isComposite = reader.ReadBool();
			if (!gclass.isComposite)
			{
				this.ArmorsInfo.Add(gclass);
			}
			else
			{
				gclass.isToggledAndOff = reader.ReadBool();
				this.ArmorsInfo.Add(gclass);
			}
		}
	}

	// Token: 0x0400967F RID: 38527
	public byte[] ResourcesForLoad;

	// Token: 0x04009680 RID: 38528
	public byte[] CustomizationForLoad;

	// Token: 0x04009681 RID: 38529
	public float RemoteTime;

	// Token: 0x04009682 RID: 38530
	public Vector3 BodyPosition;

	// Token: 0x04009683 RID: 38531
	public Dictionary<EBodyModelPart, MongoID> Customization;

	// Token: 0x04009684 RID: 38532
	public EPlayerSide Side;

	// Token: 0x04009685 RID: 38533
	public WildSpawnType WildSpawnType;

	// Token: 0x04009686 RID: 38534
	public string GroupID;

	// Token: 0x04009687 RID: 38535
	public string TeamID;

	// Token: 0x04009688 RID: 38536
	public bool IsAI;

	// Token: 0x04009689 RID: 38537
	public string ProfileID;

	// Token: 0x0400968A RID: 38538
	public Player.EVoipState VoIPState;

	// Token: 0x0400968B RID: 38539
	public string NickName;

	// Token: 0x0400968C RID: 38540
	public string AccountId;

	// Token: 0x0400968D RID: 38541
	public EArmorPlateCollider ArmorPlateColliderMask;

	// Token: 0x0400968E RID: 38542
	public bool UseSimplifiedSkeleton;

	// Token: 0x0400968F RID: 38543
	public Inventory Inventory;

	// Token: 0x04009690 RID: 38544
	public GClass2830 HandsController;

	// Token: 0x04009691 RID: 38545
	public GClass2823 MountingMessage;

	// Token: 0x04009692 RID: 38546
	public List<GClass2903> ArmorsInfo;

	// Token: 0x04009693 RID: 38547
	public GStruct328 ArenaObservedPlayerSpawnMessage;
}
