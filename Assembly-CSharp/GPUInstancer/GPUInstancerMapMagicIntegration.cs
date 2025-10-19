using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C78 RID: 3192
	[ExecuteInEditMode]
	public class GPUInstancerMapMagicIntegration : MonoBehaviour
	{
		// Token: 0x060062E3 RID: 25315 RVA: 0x001B9D13 File Offset: 0x001B7F13
		public void SetCamera(Camera camera)
		{
			this.cameraData.mainCamera = camera;
			GClass1257.SetCamera(camera);
		}

		// Token: 0x04005819 RID: 22553
		public List<GPUInstancerPrototype> detailPrototypes;

		// Token: 0x0400581A RID: 22554
		public List<GPUInstancerPrototype> treePrototypes;

		// Token: 0x0400581B RID: 22555
		public List<GPUInstancerPrototype> prefabPrototypes;

		// Token: 0x0400581C RID: 22556
		public GPUInstancerTerrainSettings terrainSettings;

		// Token: 0x0400581D RID: 22557
		public bool importDetails;

		// Token: 0x0400581E RID: 22558
		public bool importTrees;

		// Token: 0x0400581F RID: 22559
		public bool importObjects;

		// Token: 0x04005820 RID: 22560
		private bool bool_0;

		// Token: 0x04005821 RID: 22561
		public bool isOpticCamera = true;

		// Token: 0x04005822 RID: 22562
		public GPUInstancerCameraData cameraData = new GPUInstancerCameraData(null, false);

		// Token: 0x04005823 RID: 22563
		public bool isFrustumCulling = true;

		// Token: 0x04005824 RID: 22564
		public bool isOcclusionCulling = true;

		// Token: 0x04005825 RID: 22565
		public float minCullingDistance;

		// Token: 0x04005826 RID: 22566
		public int detailLayer;

		// Token: 0x04005827 RID: 22567
		public bool detailRunInThreads = true;

		// Token: 0x04005828 RID: 22568
		public bool useSinglePrefabManager;

		// Token: 0x04005829 RID: 22569
		public bool disableMeshRenderers;

		// Token: 0x0400582A RID: 22570
		public bool prefabRunInThreads;

		// Token: 0x0400582B RID: 22571
		public List<DetailPrototype> terrainDetailPrototypes;

		// Token: 0x0400582C RID: 22572
		public List<TreePrototype> terrainTreePrototypes;

		// Token: 0x0400582D RID: 22573
		public List<GameObject> prefabs;

		// Token: 0x0400582E RID: 22574
		public List<GameObject> selectedPrefabs;

		// Token: 0x0400582F RID: 22575
		public GPUInstancerPrefabManager prefabManagerInstance;
	}
}
