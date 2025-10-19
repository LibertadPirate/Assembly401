using System;

// Token: 0x02000F72 RID: 3954
public abstract class GClass1713
{
	// Token: 0x0400686F RID: 26735
	public static GClass834<LootSyncStruct> LootSyncPacketsPool = new GClass834<LootSyncStruct>(16, 0);

	// Token: 0x04006870 RID: 26736
	public static GClass834<RagdollPacketStruct> CorpseSyncPacketsPool = new GClass834<RagdollPacketStruct>(16, 0);

	// Token: 0x04006871 RID: 26737
	public static GClass834<GrenadeDataPacketStruct> GrenadeSyncPacketsPool = new GClass834<GrenadeDataPacketStruct>(16, 0);

	// Token: 0x04006872 RID: 26738
	public static GClass834<ArtilleryPacketStruct> ArtilleryShellSyncPacketPool = new GClass834<ArtilleryPacketStruct>(16, 0);

	// Token: 0x04006873 RID: 26739
	public static GClass834<GStruct173> PlatformSyncPacketsPool = new GClass834<GStruct173>(8, 0);

	// Token: 0x04006874 RID: 26740
	public static GClass834<GStruct174> BorderZonePacketsPool = new GClass834<GStruct174>(8, 0);

	// Token: 0x04006875 RID: 26741
	public static GClass834<AirplaneDataPacketStruct> SynchronizableObjectPacketsPool = new GClass834<AirplaneDataPacketStruct>(16, 0);
}
