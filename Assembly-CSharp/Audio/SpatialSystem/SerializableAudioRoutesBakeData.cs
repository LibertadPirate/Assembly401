using System;
using Audio.SpatialSystem.Data;

namespace Audio.SpatialSystem
{
	// Token: 0x02000A82 RID: 2690
	[Serializable]
	public class SerializableAudioRoutesBakeData
	{
		// Token: 0x04004BFD RID: 19453
		public RoomPairItem[] RoomPairsItems;

		// Token: 0x04004BFE RID: 19454
		public RoutesAwareRoomItem[] RoutesAwareRoomItems;

		// Token: 0x04004BFF RID: 19455
		public RoutesByRoomPairIDItem[] RoutesByRoomPairIDItems;

		// Token: 0x04004C00 RID: 19456
		public LocationBakeSettings BakeSettings = new LocationBakeSettings();

		// Token: 0x04004C01 RID: 19457
		public uint RoomPairMaxRoutesCapacity;

		// Token: 0x04004C02 RID: 19458
		public uint RoomPairMaxPortalsCapacity;
	}
}
