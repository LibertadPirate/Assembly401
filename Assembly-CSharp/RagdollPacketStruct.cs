using System;
using BitPacking;
using UnityEngine;

// Token: 0x02000F6C RID: 3948
public struct RagdollPacketStruct
{
	// Token: 0x06007C07 RID: 31751 RVA: 0x00469994 File Offset: 0x00467B94
	public void Serialize(GInterface131 writer)
	{
		MovementInfoPacketStruct.USUAL_POSITION_QUANTIZER.Write(writer, this.Position);
		writer.Write(this.Done);
		if (this.Done)
		{
			for (int i = 0; i < 12; i++)
			{
				GStruct138 gstruct = this.TransformSyncs[i];
				MovementInfoPacketStruct.USUAL_POSITION_QUANTIZER.Write(writer, gstruct.Position);
				RagdollPacketStruct.Gclass1373_0.Write(writer, gstruct.Rotation);
			}
		}
	}

	// Token: 0x06007C08 RID: 31752 RVA: 0x00469A04 File Offset: 0x00467C04
	public void Deserialize(IDataReader reader)
	{
		MovementInfoPacketStruct.USUAL_POSITION_QUANTIZER.Read(reader, out this.Position);
		this.Done = reader.ReadBool();
		if (this.Done)
		{
			this.TransformSyncs = new GStruct138[12];
			for (int i = 0; i < 12; i++)
			{
				GStruct138 gstruct = default(GStruct138);
				MovementInfoPacketStruct.USUAL_POSITION_QUANTIZER.Read(reader, out gstruct.Position);
				RagdollPacketStruct.Gclass1373_0.Read(reader, out gstruct.Rotation);
				this.TransformSyncs[i] = gstruct;
			}
		}
	}

	// Token: 0x04006851 RID: 26705
	[NonSerialized]
	public static GClass1373 Gclass1373_0 = new GClass1373(0.015625f, BitPackingTag.CorpseSyncPacketRotationQuantizer);

	// Token: 0x04006852 RID: 26706
	[NonSerialized]
	public const int Int_0 = 12;

	// Token: 0x04006853 RID: 26707
	public int Id;

	// Token: 0x04006854 RID: 26708
	public Vector3 Position;

	// Token: 0x04006855 RID: 26709
	public bool Done;

	// Token: 0x04006856 RID: 26710
	public GStruct138[] TransformSyncs;

	// Token: 0x04006857 RID: 26711
	public bool IsNotValidPosition;
}
