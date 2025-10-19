using System;

namespace Audio.SpatialSystem.Data
{
	// Token: 0x02000AF3 RID: 2803
	[Serializable]
	public struct IndoorRoomsData
	{
		// Token: 0x0600596D RID: 22893 RVA: 0x001B3B41 File Offset: 0x001B1D41
		public IndoorRoomsData(int startIndex, int[] ids)
		{
			this.startIndex = startIndex;
			this.ids = ids;
		}

		// Token: 0x04004F3C RID: 20284
		public int startIndex;

		// Token: 0x04004F3D RID: 20285
		public int[] ids;
	}
}
