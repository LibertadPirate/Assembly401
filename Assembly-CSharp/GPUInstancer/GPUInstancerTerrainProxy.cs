using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C72 RID: 3186
	[ExecuteInEditMode]
	public class GPUInstancerTerrainProxy : MonoBehaviour
	{
		// Token: 0x060062D1 RID: 25297 RVA: 0x001B9BF6 File Offset: 0x001B7DF6
		public void OnDestroy()
		{
			this.beingDestroyed = true;
		}

		// Token: 0x040057FF RID: 22527
		public GPUInstancerDetailManager detailManager;

		// Token: 0x04005800 RID: 22528
		public GPUInstancerDetailManager detailManagerOptic;

		// Token: 0x04005801 RID: 22529
		public GPUInstancerTreeManager treeManager;

		// Token: 0x04005802 RID: 22530
		public bool beingDestroyed;

		// Token: 0x04005803 RID: 22531
		public int terrainSelectedToolIndex = -1;
	}
}
