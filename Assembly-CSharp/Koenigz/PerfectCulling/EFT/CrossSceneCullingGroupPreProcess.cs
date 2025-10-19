using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BF8 RID: 3064
	[DisallowMultipleComponent]
	public class CrossSceneCullingGroupPreProcess : PerfectCullingCrossSceneGroupPreProcess
	{
		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06005EEE RID: 24302 RVA: 0x001B76FF File Offset: 0x001B58FF
		public GuidReference[] CullingGroups
		{
			get
			{
				return this._cullingGroups;
			}
		}

		// Token: 0x06005EEF RID: 24303 RVA: 0x003FBA20 File Offset: 0x003F9C20
		public bool Contains(GuidReference guid)
		{
			GuidReference[] cullingGroups = this.CullingGroups;
			for (int i = 0; i < cullingGroups.Length; i++)
			{
				if (cullingGroups[i] == guid)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06005EF0 RID: 24304 RVA: 0x001B7707 File Offset: 0x001B5907
		public void method_0(GuidReference[] newCullingGroups)
		{
			this._cullingGroups = newCullingGroups;
		}

		// Token: 0x06005EF1 RID: 24305 RVA: 0x001B7710 File Offset: 0x001B5910
		public override int GetBakeHash()
		{
			return this._bakeHash;
		}

		// Token: 0x06005EF2 RID: 24306 RVA: 0x001B7718 File Offset: 0x001B5918
		public override void OnEndContentCollect()
		{
			this.method_1();
		}

		// Token: 0x06005EF3 RID: 24307 RVA: 0x001B7720 File Offset: 0x001B5920
		public override PerfectCullingBakeGroup[] CollectBakeGroups()
		{
			return Array.Empty<PerfectCullingBakeGroup>();
		}

		// Token: 0x06005EF4 RID: 24308 RVA: 0x001B7727 File Offset: 0x001B5927
		public override BakeBatch[] CreateBakeBatches(PerfectCullingBakeGroup[] inputGroups)
		{
			return Array.Empty<BakeBatch>();
		}

		// Token: 0x06005EF5 RID: 24309 RVA: 0x003FBA50 File Offset: 0x003F9C50
		public override BakeBatch[] GetBakeBatches()
		{
			return new BakeBatch[]
			{
				new BakeBatch
				{
					Groups = this.GetBakeGroups()
				}
			};
		}

		// Token: 0x06005EF6 RID: 24310 RVA: 0x003FBA7C File Offset: 0x003F9C7C
		public override PerfectCullingBakeGroup[] PrepareRuntimeContent()
		{
			foreach (GuidReference guidReference in this._cullingGroups)
			{
				PerfectCullingCrossSceneGroup component = base.GetComponent<PerfectCullingCrossSceneGroup>();
				if (component == null)
				{
					GClass712.Throw("No culling group found");
				}
				guidReference.GetComponent<PerfectCullingCrossSceneContentMeshes>().RuntimeCullingGroup = component;
			}
			return this.GetBakeGroups();
		}

		// Token: 0x06005EF7 RID: 24311 RVA: 0x003FBACC File Offset: 0x003F9CCC
		public override LODGroup[] GetLODGroups()
		{
			List<LODGroup> list = new List<LODGroup>();
			foreach (GuidReference guidReference in this._cullingGroups)
			{
				list.AddRange(guidReference.gameObject.GetComponentsInChildren<LODGroup>());
			}
			return list.ToArray();
		}

		// Token: 0x06005EF8 RID: 24312 RVA: 0x001B772E File Offset: 0x001B592E
		public void method_1()
		{
		}

		// Token: 0x06005EF9 RID: 24313 RVA: 0x003FBB10 File Offset: 0x003F9D10
		public PerfectCullingBakeGroup[] GetBakeGroups()
		{
			List<PerfectCullingCrossSceneContentMeshes> list = new List<PerfectCullingCrossSceneContentMeshes>();
			foreach (GuidReference guidReference in this._cullingGroups)
			{
				list.Add(guidReference.gameObject.GetComponent<PerfectCullingCrossSceneContentMeshes>());
			}
			list.Sort(new Comparison<PerfectCullingCrossSceneContentMeshes>(CrossSceneCullingGroupPreProcess.Class845.class845_0.method_0));
			List<PerfectCullingBakeGroup> list2 = new List<PerfectCullingBakeGroup>();
			this._numBakeGroups = 0;
			foreach (PerfectCullingCrossSceneContentMeshes perfectCullingCrossSceneContentMeshes in list)
			{
				list2.AddRange(perfectCullingCrossSceneContentMeshes.BakeGroups);
				this._numBakeGroups += perfectCullingCrossSceneContentMeshes.BakeGroups.Length;
			}
			return list2.ToArray();
		}

		// Token: 0x06005EFA RID: 24314 RVA: 0x001B7730 File Offset: 0x001B5930
		public override SharedOccluder GenerateSharedOccluder()
		{
			return GClass1239.GenerateSharedOccluder(null, base.Group, this.GetBakeGroups());
		}

		// Token: 0x040053F5 RID: 21493
		[SerializeField]
		private int _numBakeGroups;

		// Token: 0x040053F6 RID: 21494
		[SerializeField]
		private GuidReference[] _cullingGroups;

		// Token: 0x040053F7 RID: 21495
		[SerializeField]
		private int _bakeHash;

		// Token: 0x020026FE RID: 9982
		[CompilerGenerated]
		[Serializable]
		public class Class845
		{
			// Token: 0x06011B15 RID: 72469 RVA: 0x00238275 File Offset: 0x00236475
			public int method_0(PerfectCullingCrossSceneContentMeshes x, PerfectCullingCrossSceneContentMeshes y)
			{
				if (x.ContentGroupId >= y.ContentGroupId)
				{
					return 1;
				}
				return -1;
			}

			// Token: 0x0400E2C0 RID: 58048
			public static readonly CrossSceneCullingGroupPreProcess.Class845 class845_0 = new CrossSceneCullingGroupPreProcess.Class845();

			// Token: 0x0400E2C1 RID: 58049
			public static Comparison<PerfectCullingCrossSceneContentMeshes> comparison_0;
		}
	}
}
