using System;
using System.IO;
using UnityEngine;

namespace Audio.SpatialSystem.Data
{
	// Token: 0x02000AF1 RID: 2801
	[Serializable]
	public class LocationBakeSettings
	{
		// Token: 0x06005968 RID: 22888 RVA: 0x003ECE58 File Offset: 0x003EB058
		public void Write(BinaryWriter writer)
		{
			writer.Write(this.maxDepthIndoorToIndoor);
			writer.Write(this.maxDepthIndoorToOutdoor);
			writer.Write(this.maxDepthOutdoorToOutdoor);
			writer.Write(this.maxDistanceOutdoorToOutdoor);
			writer.Write(this.maxDistanceIndoorToOutdoor);
			writer.Write(this.maxDistanceIndoorToIndoor);
		}

		// Token: 0x06005969 RID: 22889 RVA: 0x003ECEB0 File Offset: 0x003EB0B0
		public void Read(BinaryReader reader)
		{
			this.maxDepthIndoorToIndoor = reader.ReadInt32();
			this.maxDepthIndoorToOutdoor = reader.ReadInt32();
			this.maxDepthOutdoorToOutdoor = reader.ReadInt32();
			this.maxDistanceOutdoorToOutdoor = reader.ReadInt32();
			this.maxDistanceIndoorToOutdoor = reader.ReadInt32();
			this.maxDistanceIndoorToIndoor = reader.ReadInt32();
		}

		// Token: 0x04004F2D RID: 20269
		[NonSerialized]
		public float MaxDistance = 1000f;

		// Token: 0x04004F2E RID: 20270
		[Space]
		[Tooltip("Maximum propagation depth for indoor→indoor room pairs")]
		[Min(1f)]
		public int maxDepthIndoorToIndoor = 7;

		// Token: 0x04004F2F RID: 20271
		[Tooltip("Maximum propagation depth for indoor→outdoor room pairs")]
		[Min(1f)]
		public int maxDepthIndoorToOutdoor = 3;

		// Token: 0x04004F30 RID: 20272
		[Tooltip("Maximum propagation depth for outdoor→outdoor room pairs")]
		[Min(1f)]
		public int maxDepthOutdoorToOutdoor = 3;

		// Token: 0x04004F31 RID: 20273
		[Tooltip("Maximum distance for outdoor→outdoor room pairs")]
		[Min(1f)]
		public int maxDistanceOutdoorToOutdoor = 350;

		// Token: 0x04004F32 RID: 20274
		[Tooltip("Maximum distance for indoor→outdoor room pairs")]
		[Min(1f)]
		public int maxDistanceIndoorToOutdoor = 300;

		// Token: 0x04004F33 RID: 20275
		[Tooltip("Maximum distance for indoor→indoor room pairs")]
		[Min(1f)]
		public int maxDistanceIndoorToIndoor = 200;
	}
}
