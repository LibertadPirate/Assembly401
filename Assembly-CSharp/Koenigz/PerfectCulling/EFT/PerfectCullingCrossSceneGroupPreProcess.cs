using System;
using System.Collections.Generic;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C00 RID: 3072
	[RequireComponent(typeof(PerfectCullingCrossSceneGroup))]
	[DisallowMultipleComponent]
	public abstract class PerfectCullingCrossSceneGroupPreProcess : MonoBehaviour
	{
		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06005F13 RID: 24339 RVA: 0x001B7816 File Offset: 0x001B5A16
		public PerfectCullingCrossSceneGroup Group
		{
			get
			{
				return base.GetComponent<PerfectCullingCrossSceneGroup>();
			}
		}

		// Token: 0x06005F14 RID: 24340 RVA: 0x001B781E File Offset: 0x001B5A1E
		public virtual int GetBakeResolution()
		{
			return PerfectCullingSettings.Instance.bakeCameraResolutionWidth;
		}

		// Token: 0x06005F15 RID: 24341 RVA: 0x001B782A File Offset: 0x001B5A2A
		public virtual PerfectCullingCrossSceneGroupPreProcess.RenderMode GetGroupRenderMode()
		{
			return PerfectCullingCrossSceneGroupPreProcess.RenderMode.TriangleFill;
		}

		// Token: 0x06005F16 RID: 24342 RVA: 0x001B782D File Offset: 0x001B5A2D
		public virtual PerfectCullingBakeGroup[] CollectBakeGroups()
		{
			return Array.Empty<PerfectCullingBakeGroup>();
		}

		// Token: 0x06005F17 RID: 24343 RVA: 0x001B7834 File Offset: 0x001B5A34
		public virtual BakeBatch[] CreateBakeBatches(PerfectCullingBakeGroup[] inputGroups)
		{
			return new BakeBatch[]
			{
				new BakeBatch
				{
					Groups = inputGroups
				}
			};
		}

		// Token: 0x06005F18 RID: 24344 RVA: 0x001B784B File Offset: 0x001B5A4B
		public virtual PerfectCullingBakeGroup[] PrebakeTransform(BakeBatch batch, ICollection<GameObject> tempObjects, out GClass1221.Mode writeMode)
		{
			writeMode = GClass1221.Mode.Overwrite;
			return batch.Groups;
		}

		// Token: 0x06005F19 RID: 24345 RVA: 0x001B7856 File Offset: 0x001B5A56
		public virtual int GetBakeHash()
		{
			return this.Group.GetBakeHashDefault();
		}

		// Token: 0x06005F1A RID: 24346 RVA: 0x001B7863 File Offset: 0x001B5A63
		public virtual BakeBatch[] GetBakeBatches()
		{
			return this.Group.bakeBatches;
		}

		// Token: 0x06005F1B RID: 24347 RVA: 0x001B7870 File Offset: 0x001B5A70
		public virtual void OnBeginContentCollect()
		{
		}

		// Token: 0x06005F1C RID: 24348 RVA: 0x001B7872 File Offset: 0x001B5A72
		public virtual void OnEndContentCollect()
		{
		}

		// Token: 0x06005F1D RID: 24349 RVA: 0x001B7874 File Offset: 0x001B5A74
		public virtual PerfectCullingBakeGroup[] PrepareRuntimeContent()
		{
			return this.Group.bakeGroups;
		}

		// Token: 0x06005F1E RID: 24350 RVA: 0x001B7881 File Offset: 0x001B5A81
		public virtual void RemapBatchResult(BakeBatch sourceBatch, GClass1221 task)
		{
		}

		// Token: 0x06005F1F RID: 24351 RVA: 0x001B7883 File Offset: 0x001B5A83
		public virtual SharedOccluder GenerateSharedOccluder()
		{
			return GClass1239.GenerateSharedOccluder(null, this.Group, null);
		}

		// Token: 0x06005F20 RID: 24352 RVA: 0x001B7892 File Offset: 0x001B5A92
		public virtual LODGroup[] GetLODGroups()
		{
			return this.Group.GroupRoot.GetComponentsInChildren<LODGroup>();
		}

		// Token: 0x06005F21 RID: 24353 RVA: 0x001B78A4 File Offset: 0x001B5AA4
		public PerfectCullingCrossSceneGroupPreProcess()
		{
		}

		// Token: 0x02002700 RID: 9984
		public enum RenderMode
		{
			// Token: 0x0400E2C5 RID: 58053
			TriangleFill,
			// Token: 0x0400E2C6 RID: 58054
			Wireframe
		}
	}
}
