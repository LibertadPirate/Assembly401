using System;
using BitPacking;
using UnityEngine;

// Token: 0x02000F6E RID: 3950
public struct GrenadeDataPacketStruct
{
	// Token: 0x06007C10 RID: 31760 RVA: 0x00469ACC File Offset: 0x00467CCC
	public void Serialize(GInterface131 writer)
	{
		MovementInfoPacketStruct.USUAL_POSITION_QUANTIZER.Write(writer, this.Position);
		GrenadeDataPacketStruct.Gclass1373_0.Write(writer, this.Rotation);
		writer.Write(this.Done);
		if (!this.Done)
		{
			GrenadeDataPacketStruct.Gclass1378_0.Write(writer, this.Velocity);
			GrenadeDataPacketStruct.Gclass1378_1.Write(writer, this.AngularVelocity);
			writer.Write(this.CollisionNumber);
		}
	}

	// Token: 0x06007C11 RID: 31761 RVA: 0x00469B40 File Offset: 0x00467D40
	public void Deserialize(IDataReader reader)
	{
		MovementInfoPacketStruct.USUAL_POSITION_QUANTIZER.Read(reader, out this.Position);
		GrenadeDataPacketStruct.Gclass1373_0.Read(reader, out this.Rotation);
		this.Done = reader.ReadBool();
		if (!this.Done)
		{
			GrenadeDataPacketStruct.Gclass1378_0.Read(reader, out this.Velocity);
			GrenadeDataPacketStruct.Gclass1378_1.Read(reader, out this.AngularVelocity);
			this.CollisionNumber = reader.ReadByte();
		}
	}

	// Token: 0x0400685B RID: 26715
	public int Id;

	// Token: 0x0400685C RID: 26716
	public Vector3 Position;

	// Token: 0x0400685D RID: 26717
	public Quaternion Rotation;

	// Token: 0x0400685E RID: 26718
	public Vector3 Velocity;

	// Token: 0x0400685F RID: 26719
	public Vector3 AngularVelocity;

	// Token: 0x04006860 RID: 26720
	public byte CollisionNumber;

	// Token: 0x04006861 RID: 26721
	public bool Done;

	// Token: 0x04006862 RID: 26722
	[NonSerialized]
	public static GClass1373 Gclass1373_0 = new GClass1373(0.015625f, BitPackingTag.GrenadeSyncPacketRotationQuantizer);

	// Token: 0x04006863 RID: 26723
	[NonSerialized]
	public static GClass1378 Gclass1378_0 = new GClass1378(-80f, 80f, 0.125f, -80f, 80f, 0.125f, -80f, 80f, 0.125f, true);

	// Token: 0x04006864 RID: 26724
	[NonSerialized]
	public static GClass1378 Gclass1378_1 = new GClass1378(-500f, 500f, 0.125f, -500f, 500f, 0.125f, -500f, 500f, 0.125f, true);
}
