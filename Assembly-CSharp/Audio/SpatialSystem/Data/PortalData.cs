using System;
using UnityEngine;

namespace Audio.SpatialSystem.Data
{
	// Token: 0x02000AF2 RID: 2802
	[Serializable]
	public struct PortalData
	{
		// Token: 0x0600596B RID: 22891 RVA: 0x001B3AE3 File Offset: 0x001B1CE3
		public PortalData(int id, Vector3 position, Vector3 normal, float cost, byte state, float depth, short startIndex, short indoorRoomsCount)
		{
			this.id = id;
			this.position = position;
			this.cost = cost;
			this.state = state;
			this.depth = depth;
			this.normal = normal;
			this.startIndex = startIndex;
			this.indoorRoomsCount = indoorRoomsCount;
		}

		// Token: 0x0600596C RID: 22892 RVA: 0x001B3B22 File Offset: 0x001B1D22
		public static PortalData Default()
		{
			return new PortalData(0, Vector3.zero, Vector3.zero, 1f, 1, float.MaxValue, 0, 0);
		}

		// Token: 0x04004F34 RID: 20276
		public int id;

		// Token: 0x04004F35 RID: 20277
		public Vector3 position;

		// Token: 0x04004F36 RID: 20278
		public Vector3 normal;

		// Token: 0x04004F37 RID: 20279
		public float cost;

		// Token: 0x04004F38 RID: 20280
		public float depth;

		// Token: 0x04004F39 RID: 20281
		public byte state;

		// Token: 0x04004F3A RID: 20282
		public short startIndex;

		// Token: 0x04004F3B RID: 20283
		public short indoorRoomsCount;
	}
}
