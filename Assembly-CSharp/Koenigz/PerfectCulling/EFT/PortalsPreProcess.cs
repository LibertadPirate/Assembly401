using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C05 RID: 3077
	public class PortalsPreProcess : PerfectCullingCrossSceneGroupPreProcess
	{
		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06005F3D RID: 24381 RVA: 0x001B7928 File Offset: 0x001B5B28
		public GuidReference[] CullingGroups
		{
			get
			{
				return this._cullingGroups;
			}
		}

		// Token: 0x06005F3E RID: 24382 RVA: 0x001B7930 File Offset: 0x001B5B30
		public override LODGroup[] GetLODGroups()
		{
			return PortalsPreProcess.EMPTY_LOD_GROUPS;
		}

		// Token: 0x06005F3F RID: 24383 RVA: 0x001B7937 File Offset: 0x001B5B37
		public override int GetBakeHash()
		{
			return this._bakeHash;
		}

		// Token: 0x06005F40 RID: 24384 RVA: 0x001B793F File Offset: 0x001B5B3F
		public override PerfectCullingBakeGroup[] PrepareRuntimeContent()
		{
			return this.GetBakeGroups();
		}

		// Token: 0x06005F41 RID: 24385 RVA: 0x003FCBA4 File Offset: 0x003FADA4
		public PerfectCullingBakeGroup[] GetBakeGroups()
		{
			List<CrossSceneContentPortals> list = new List<CrossSceneContentPortals>();
			foreach (GuidReference guidReference in this._cullingGroups)
			{
				list.Add(guidReference.gameObject.GetComponent<CrossSceneContentPortals>());
			}
			list.Sort(new Comparison<CrossSceneContentPortals>(PortalsPreProcess.Class849.class849_0.method_0));
			List<PerfectCullingBakeGroup> list2 = new List<PerfectCullingBakeGroup>();
			this._numBakeGroups = 0;
			foreach (CrossSceneContentPortals crossSceneContentPortals in list)
			{
				list2.AddRange(crossSceneContentPortals.BakeGroups);
				this._numBakeGroups += crossSceneContentPortals.BakeGroups.Length;
			}
			return list2.ToArray();
		}

		// Token: 0x0400540C RID: 21516
		public static readonly LODGroup[] EMPTY_LOD_GROUPS = new LODGroup[0];

		// Token: 0x0400540D RID: 21517
		[SerializeField]
		private int _numBakeGroups;

		// Token: 0x0400540E RID: 21518
		[SerializeField]
		private GuidReference[] _cullingGroups;

		// Token: 0x0400540F RID: 21519
		[SerializeField]
		private int _bakeHash;

		// Token: 0x02002704 RID: 9988
		[CompilerGenerated]
		[Serializable]
		public class Class849
		{
			// Token: 0x06011B25 RID: 72485 RVA: 0x00238352 File Offset: 0x00236552
			public int method_0(CrossSceneContentPortals x, CrossSceneContentPortals y)
			{
				if (x.ContentGroupId >= y.ContentGroupId)
				{
					return 1;
				}
				return -1;
			}

			// Token: 0x0400E2CE RID: 58062
			public static readonly PortalsPreProcess.Class849 class849_0 = new PortalsPreProcess.Class849();

			// Token: 0x0400E2CF RID: 58063
			public static Comparison<CrossSceneContentPortals> comparison_0;
		}
	}
}
