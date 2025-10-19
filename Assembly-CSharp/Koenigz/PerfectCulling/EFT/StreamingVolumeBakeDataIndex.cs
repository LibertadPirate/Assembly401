using System;
using System.IO;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C13 RID: 3091
	[PreferBinarySerialization]
	public class StreamingVolumeBakeDataIndex : ScriptableObject
	{
		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06005F83 RID: 24451 RVA: 0x001B7C5B File Offset: 0x001B5E5B
		public bool IsValid
		{
			get
			{
				return this.bakeCompleted && this.bakeHash != 0 && !string.IsNullOrEmpty(this.volumeGuid) && !string.IsNullOrEmpty(this.groupGuid);
			}
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06005F84 RID: 24452 RVA: 0x001B7C8A File Offset: 0x001B5E8A
		public int IndexSizeBytes
		{
			get
			{
				return sizeof(VisibilitySetIndex) * this.indices.Length;
			}
		}

		// Token: 0x06005F85 RID: 24453 RVA: 0x003FD674 File Offset: 0x003FB874
		public static string GetStreamingDataFilePath(PerfectCullingCrossSceneVolume vol, PerfectCullingCrossSceneVolume.BakeDescriptor desc, bool isIndexFile = false)
		{
			string path = Path.Combine(Application.streamingAssetsPath, "Culling_Data");
			if (isIndexFile)
			{
				return Path.Combine(path, vol.VolumeGuid + "_" + desc.crossSceneGroup.ObjectGuidString + "_index.asset");
			}
			return Path.Combine(path, vol.VolumeGuid + "_" + desc.crossSceneGroup.ObjectGuidString + "_cull.bytes");
		}

		// Token: 0x06005F86 RID: 24454 RVA: 0x001B7C9B File Offset: 0x001B5E9B
		public static StreamingVolumeBakeDataIndex Convert(PerfectCullingCrossSceneVolume vol, PerfectCullingCrossSceneVolume.BakeDescriptor desc, PerfectCullingVolumeBakeData data)
		{
			return null;
		}

		// Token: 0x0400542F RID: 21551
		public string volumeGuid;

		// Token: 0x04005430 RID: 21552
		public string groupGuid;

		// Token: 0x04005431 RID: 21553
		public Vector3 cellCount;

		// Token: 0x04005432 RID: 21554
		public Vector3 cellSize;

		// Token: 0x04005433 RID: 21555
		public Vector3 originalCellSize;

		// Token: 0x04005434 RID: 21556
		public Quaternion orientation;

		// Token: 0x04005435 RID: 21557
		public bool bakeCompleted;

		// Token: 0x04005436 RID: 21558
		public int bakeHash;

		// Token: 0x04005437 RID: 21559
		public int bakeDataVersion;

		// Token: 0x04005438 RID: 21560
		public VisibilitySetIndex[] indices;

		// Token: 0x04005439 RID: 21561
		public const string StreamingIndexFilePostfix = "_index";

		// Token: 0x0400543A RID: 21562
		public const string StreamingRawDataFilePostfix = "_cull";

		// Token: 0x0400543B RID: 21563
		public const string PlayerBuildCullingDataFolder = "Culling_Data";
	}
}
