using System;
using UnityEngine;

// Token: 0x02000F6D RID: 3949
public struct ArtilleryPacketStruct
{
	// Token: 0x06007C0A RID: 31754 RVA: 0x001CAEC8 File Offset: 0x001C90C8
	public void Serialize(GInterface131 writer, ArtilleryPacketStruct previousPacket)
	{
		this.Serialize(writer, true, previousPacket);
	}

	// Token: 0x06007C0B RID: 31755 RVA: 0x00469A8C File Offset: 0x00467C8C
	public void Serialize(GInterface131 writer)
	{
		this.Serialize(writer, false, default(ArtilleryPacketStruct));
	}

	// Token: 0x06007C0C RID: 31756 RVA: 0x001CAED3 File Offset: 0x001C90D3
	public void Serialize(GInterface131 writer, bool hasPreviousPacket, ArtilleryPacketStruct previousPacket)
	{
		writer.Write(this.id);
		writer.Write(this.position);
		writer.Write(this.explosion);
	}

	// Token: 0x06007C0D RID: 31757 RVA: 0x001CAEF9 File Offset: 0x001C90F9
	public void Deserialize(IDataReader reader, ArtilleryPacketStruct previousPacket)
	{
		this.method_0(reader, true, previousPacket);
	}

	// Token: 0x06007C0E RID: 31758 RVA: 0x00469AAC File Offset: 0x00467CAC
	public void Deserialize(IDataReader reader)
	{
		this.method_0(reader, false, default(ArtilleryPacketStruct));
	}

	// Token: 0x06007C0F RID: 31759 RVA: 0x001CAF04 File Offset: 0x001C9104
	public void method_0(IDataReader reader, bool hasPreviousPacket, ArtilleryPacketStruct previousPacket)
	{
		this.id = reader.ReadInt32();
		this.position = reader.ReadVector3();
		this.explosion = reader.ReadBool();
	}

	// Token: 0x04006858 RID: 26712
	public int id;

	// Token: 0x04006859 RID: 26713
	public Vector3 position;

	// Token: 0x0400685A RID: 26714
	public bool explosion;
}
