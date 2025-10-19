using System;
using BitPacking;
using UnityEngine;

// Token: 0x02000F6B RID: 3947
public struct LootSyncStruct
{
	// Token: 0x06007C04 RID: 31748 RVA: 0x00469830 File Offset: 0x00467A30
	public void Serialize(GInterface131 writer)
	{
		MovementInfoPacketStruct.USUAL_POSITION_QUANTIZER.Write(writer, this.Position);
		LootSyncStruct.Gclass1373_0.Write(writer, this.Rotation);
		writer.Write(this.Done);
		if (!this.Done)
		{
			LootSyncStruct.Gclass1378_0.Write(writer, this.Velocity);
			LootSyncStruct.Gclass1378_1.Write(writer, this.AngularVelocity);
		}
	}

	// Token: 0x06007C05 RID: 31749 RVA: 0x00469898 File Offset: 0x00467A98
	public void Deserialize(IDataReader reader)
	{
		MovementInfoPacketStruct.USUAL_POSITION_QUANTIZER.Read(reader, out this.Position);
		LootSyncStruct.Gclass1373_0.Read(reader, out this.Rotation);
		this.Done = reader.ReadBool();
		if (!this.Done)
		{
			LootSyncStruct.Gclass1378_0.Read(reader, out this.Velocity);
			LootSyncStruct.Gclass1378_1.Read(reader, out this.AngularVelocity);
		}
	}

	// Token: 0x04006848 RID: 26696
	public int Id;

	// Token: 0x04006849 RID: 26697
	public Vector3 Position;

	// Token: 0x0400684A RID: 26698
	public Quaternion Rotation;

	// Token: 0x0400684B RID: 26699
	public Vector3 Velocity;

	// Token: 0x0400684C RID: 26700
	public Vector3 AngularVelocity;

	// Token: 0x0400684D RID: 26701
	public bool Done;

	// Token: 0x0400684E RID: 26702
	[NonSerialized]
	public static GClass1373 Gclass1373_0 = new GClass1373(0.015625f, BitPackingTag.LootSyncPacketRotationQuantizer);

	// Token: 0x0400684F RID: 26703
	[NonSerialized]
	public static GClass1378 Gclass1378_0 = new GClass1378(-30f, 30f, 0.125f, -30f, 10f, 0.125f, -30f, 30f, 0.125f, true);

	// Token: 0x04006850 RID: 26704
	[NonSerialized]
	public static GClass1378 Gclass1378_1 = new GClass1378(-160f, 160f, 0.125f, -160f, 160f, 0.125f, -160f, 160f, 0.125f, true);
}
