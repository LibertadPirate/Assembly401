using System;

namespace Audio.SpatialSystem
{
	// Token: 0x02000A81 RID: 2689
	[Serializable]
	public struct RoutesByRoomPairIDItem
	{
		// Token: 0x04004BFB RID: 19451
		public uint roomPairID;

		// Token: 0x04004BFC RID: 19452
		public AudioRouteData[] routesData;
	}
}
