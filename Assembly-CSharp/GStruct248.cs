using System;

// Token: 0x02001104 RID: 4356
public struct GStruct248
{
	// Token: 0x0600874A RID: 34634 RVA: 0x001D22ED File Offset: 0x001D04ED
	public static void Serialize(ISerializer serializer, ref GStruct248 rollCylinderPacket)
	{
		serializer.Serialize(ref rollCylinderPacket.RollCylinder);
		if (rollCylinderPacket.RollCylinder)
		{
			serializer.Serialize(ref rollCylinderPacket.RollToZeroCamora);
		}
	}

	// Token: 0x0400710D RID: 28941
	public bool RollCylinder;

	// Token: 0x0400710E RID: 28942
	public bool RollToZeroCamora;
}
