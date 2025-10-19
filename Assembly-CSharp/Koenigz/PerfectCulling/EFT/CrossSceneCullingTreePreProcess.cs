using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BF9 RID: 3065
	public class CrossSceneCullingTreePreProcess : PerfectCullingCrossSceneGroupPreProcess
	{
		// Token: 0x06005EFC RID: 24316 RVA: 0x001B774C File Offset: 0x001B594C
		public override int GetBakeHash()
		{
			return this._bakeHash;
		}

		// Token: 0x06005EFD RID: 24317 RVA: 0x001B7754 File Offset: 0x001B5954
		public override PerfectCullingBakeGroup[] PrepareRuntimeContent()
		{
			return this.GetBakeGroups();
		}

		// Token: 0x06005EFE RID: 24318 RVA: 0x003FBBE8 File Offset: 0x003F9DE8
		public PerfectCullingBakeGroup[] GetBakeGroups()
		{
			List<PerfectCullingCrossSceneContentTrees> list = new List<PerfectCullingCrossSceneContentTrees>();
			foreach (GuidReference guidReference in this._cullingGroups)
			{
				list.Add(guidReference.gameObject.GetComponent<PerfectCullingCrossSceneContentTrees>());
			}
			list.Sort(new Comparison<PerfectCullingCrossSceneContentTrees>(CrossSceneCullingTreePreProcess.Class846.class846_0.method_0));
			List<PerfectCullingBakeGroup> list2 = new List<PerfectCullingBakeGroup>();
			this._numBakeGroups = 0;
			foreach (PerfectCullingCrossSceneContentTrees perfectCullingCrossSceneContentTrees in list)
			{
				list2.AddRange(perfectCullingCrossSceneContentTrees.BakeGroups);
				this._numBakeGroups += perfectCullingCrossSceneContentTrees.BakeGroups.Length;
			}
			return list2.ToArray();
		}

		// Token: 0x040053F8 RID: 21496
		[Header("Content setup")]
		[SerializeField]
		private int _bakeHash;

		// Token: 0x040053F9 RID: 21497
		[SerializeField]
		private int _numBakeGroups;

		// Token: 0x040053FA RID: 21498
		[SerializeField]
		private GuidReference[] _cullingGroups;

		// Token: 0x020026FF RID: 9983
		[CompilerGenerated]
		[Serializable]
		public class Class846
		{
			// Token: 0x06011B18 RID: 72472 RVA: 0x0023829C File Offset: 0x0023649C
			public int method_0(PerfectCullingCrossSceneContentTrees x, PerfectCullingCrossSceneContentTrees y)
			{
				if (x.ContentGroupId >= y.ContentGroupId)
				{
					return 1;
				}
				return -1;
			}

			// Token: 0x0400E2C2 RID: 58050
			public static readonly CrossSceneCullingTreePreProcess.Class846 class846_0 = new CrossSceneCullingTreePreProcess.Class846();

			// Token: 0x0400E2C3 RID: 58051
			public static Comparison<PerfectCullingCrossSceneContentTrees> comparison_0;
		}
	}
}
