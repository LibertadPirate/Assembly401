using System;
using UnityEngine;

namespace Audio.SpatialSystem.Data
{
	// Token: 0x02000AF4 RID: 2804
	public class SpatialAudioLocationInfo : ScriptableObject
	{
		// Token: 0x04004F3E RID: 20286
		public string relativeBakeDataPath;

		// Token: 0x04004F3F RID: 20287
		public LocationBakeSettings bakeSettings = new LocationBakeSettings();

		// Token: 0x04004F40 RID: 20288
		public uint roomsCount;

		// Token: 0x04004F41 RID: 20289
		public uint portalsCount;

		// Token: 0x04004F42 RID: 20290
		public uint routesCount;

		// Token: 0x04004F43 RID: 20291
		public uint roomPairsCount;

		// Token: 0x04004F44 RID: 20292
		public uint maxRoutesCount;

		// Token: 0x04004F45 RID: 20293
		public uint maxRoutePortalsCount;
	}
}
