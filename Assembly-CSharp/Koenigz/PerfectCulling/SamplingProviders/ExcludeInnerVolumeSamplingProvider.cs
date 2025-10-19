using System;
using System.Collections.Generic;
using Koenigz.PerfectCulling.EFT;
using UnityEngine;

namespace Koenigz.PerfectCulling.SamplingProviders
{
	// Token: 0x02000BD4 RID: 3028
	[RequireComponent(typeof(PerfectCullingBakingBehaviour))]
	[DisallowMultipleComponent]
	[ExecuteAlways]
	public class ExcludeInnerVolumeSamplingProvider : SamplingProviderBase
	{
		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06005E65 RID: 24165 RVA: 0x001B718B File Offset: 0x001B538B
		public override string Name
		{
			get
			{
				return "Inner Volume";
			}
		}

		// Token: 0x06005E66 RID: 24166 RVA: 0x001B7192 File Offset: 0x001B5392
		public override void InitializeSamplingProvider()
		{
		}

		// Token: 0x06005E67 RID: 24167 RVA: 0x003F948C File Offset: 0x003F768C
		public void RefreshInnerVolumes()
		{
			List<PerfectCullingCrossSceneVolume> list = new List<PerfectCullingCrossSceneVolume>();
			PerfectCullingCrossSceneVolume component = base.GetComponent<PerfectCullingCrossSceneVolume>();
			foreach (PerfectCullingCrossSceneVolume perfectCullingCrossSceneVolume in base.transform.GetComponentsInChildren<PerfectCullingCrossSceneVolume>())
			{
				if (!(perfectCullingCrossSceneVolume == component))
				{
					list.Add(perfectCullingCrossSceneVolume);
				}
			}
			this._innerCrossVolumes = list.ToArray();
		}

		// Token: 0x06005E68 RID: 24168 RVA: 0x001B7194 File Offset: 0x001B5394
		public override bool IsSamplingPositionActive(PerfectCullingBakingBehaviour bakingBehaviour, Vector3 pos)
		{
			return true;
		}

		// Token: 0x06005E69 RID: 24169 RVA: 0x003F94E4 File Offset: 0x003F76E4
		public bool IsSamplingPositionActiveMT(PerfectCullingBakingBehaviour bakingBehaviour, Vector3 pos)
		{
			PerfectCullingCrossSceneVolume[] innerCrossVolumes = this._innerCrossVolumes;
			for (int i = 0; i < innerCrossVolumes.Length; i++)
			{
				if (innerCrossVolumes[i].runtimeVolumeBounds.Contains(pos))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0400537A RID: 21370
		[SerializeField]
		private PerfectCullingCrossSceneVolume[] _innerCrossVolumes;
	}
}
