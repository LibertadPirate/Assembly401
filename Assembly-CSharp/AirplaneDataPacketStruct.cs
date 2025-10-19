using System;
using System.Runtime.InteropServices;
using BitPacking;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x02000673 RID: 1651
public struct AirplaneDataPacketStruct
{
	// Token: 0x04002BBE RID: 11198
	public bool Develop;

	// Token: 0x04002BBF RID: 11199
	public int ObjectId;

	// Token: 0x04002BC0 RID: 11200
	public Vector3 Position;

	// Token: 0x04002BC1 RID: 11201
	public Vector3 Rotation;

	// Token: 0x04002BC2 RID: 11202
	public SynchronizableObjectType ObjectType;

	// Token: 0x04002BC3 RID: 11203
	public bool Outdated;

	// Token: 0x04002BC4 RID: 11204
	public bool IsStatic;

	// Token: 0x04002BC5 RID: 11205
	public bool IsActive;

	// Token: 0x04002BC6 RID: 11206
	public AirplaneDataPacketStruct.GStruct47 PacketData;

	// Token: 0x04002BC7 RID: 11207
	[NonSerialized]
	public static GClass1373 Gclass1373_0 = new GClass1373(0.015625f, BitPackingTag.LootSyncPacketRotationQuantizer);

	// Token: 0x02002406 RID: 9222
	[StructLayout(LayoutKind.Explicit)]
	public struct GStruct47
	{
		// Token: 0x0400D63A RID: 54842
		[FieldOffset(0)]
		public GStruct43 AirplaneDataPacket;

		// Token: 0x0400D63B RID: 54843
		[FieldOffset(0)]
		public AirdropDataPacketStruct AirdropDataPacket;

		// Token: 0x0400D63C RID: 54844
		[FieldOffset(0)]
		public GStruct44 DevelopDataPacket;

		// Token: 0x0400D63D RID: 54845
		[FieldOffset(0)]
		public GStruct45 TripwireDataPacket;
	}
}
