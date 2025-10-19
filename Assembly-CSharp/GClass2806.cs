using System;
using EFT;

// Token: 0x020016FB RID: 5883
public class GClass2806
{
	// Token: 0x0600B976 RID: 47478 RVA: 0x0052BA74 File Offset: 0x00529C74
	public byte[] Serialize()
	{
		EFTWriterClass eftwriterClass = new EFTWriterClass();
		eftwriterClass.WriteMongoId(this.ProfileId);
		eftwriterClass.WriteShort((short)this.CorpseImpulse.BodyPartColliderType);
		eftwriterClass.WriteVector3(this.CorpseImpulse.Direction);
		eftwriterClass.WriteVector3(this.CorpseImpulse.Point);
		eftwriterClass.WriteFloat(this.CorpseImpulse.Force);
		eftwriterClass.WriteVector3(this.CorpseImpulse.OverallVelocity);
		eftwriterClass.WriteByte((byte)this.LastDamagedBodyPart);
		eftwriterClass.WriteByte((byte)this.LastDamageType);
		eftwriterClass.WriteEFTItemDescriptor(this.Equipment);
		return eftwriterClass.ToArray();
	}

	// Token: 0x0600B977 RID: 47479 RVA: 0x0052BB14 File Offset: 0x00529D14
	public static GClass2806 Deserialize(byte[] data)
	{
		EFTReaderClass eftreaderClass = new EFTReaderClass(data);
		return new GClass2806
		{
			ProfileId = eftreaderClass.ReadMongoId(),
			CorpseImpulse = new GStruct369
			{
				BodyPartColliderType = (EBodyPartColliderType)eftreaderClass.ReadShort(),
				Direction = eftreaderClass.ReadVector3(),
				Point = eftreaderClass.ReadVector3(),
				Force = eftreaderClass.ReadFloat(),
				OverallVelocity = eftreaderClass.ReadVector3()
			},
			LastDamagedBodyPart = (EBodyPart)eftreaderClass.ReadByte(),
			LastDamageType = (EDamageType)eftreaderClass.ReadByte(),
			Equipment = eftreaderClass.ReadEFTItemDescriptor()
		};
	}

	// Token: 0x0400951B RID: 38171
	public MongoID ProfileId;

	// Token: 0x0400951C RID: 38172
	public GStruct369 CorpseImpulse;

	// Token: 0x0400951D RID: 38173
	public EBodyPart LastDamagedBodyPart;

	// Token: 0x0400951E RID: 38174
	public EDamageType LastDamageType;

	// Token: 0x0400951F RID: 38175
	public InventoryDescriptorClass Equipment;
}
