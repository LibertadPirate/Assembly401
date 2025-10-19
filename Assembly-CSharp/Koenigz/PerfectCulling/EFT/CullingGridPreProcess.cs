using System;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BFA RID: 3066
	public class CullingGridPreProcess : PerfectCullingCrossSceneGroupPreProcess
	{
		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06005F00 RID: 24320 RVA: 0x001B7764 File Offset: 0x001B5964
		public Bounds[] VisibilityCells
		{
			get
			{
				return this._visibilityCells;
			}
		}

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06005F01 RID: 24321 RVA: 0x001B776C File Offset: 0x001B596C
		public GuidReference[] CullingGridContent
		{
			get
			{
				return this._cullingGridContent;
			}
		}

		// Token: 0x06005F02 RID: 24322 RVA: 0x001B7774 File Offset: 0x001B5974
		public override int GetBakeHash()
		{
			if (this._grid == null)
			{
				return -1;
			}
			return GClass1228.HashStringInt32(this._grid.GridHash) ^ this._visibilityCells.Length;
		}

		// Token: 0x040053FB RID: 21499
		[SerializeField]
		private PerfectCullingAdaptiveGrid _grid;

		// Token: 0x040053FC RID: 21500
		[SerializeField]
		[HideInInspector]
		private Bounds[] _visibilityCells = Array.Empty<Bounds>();

		// Token: 0x040053FD RID: 21501
		[SerializeField]
		private GuidReference[] _cullingGridContent;
	}
}
