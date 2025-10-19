using System;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BF0 RID: 3056
	public class MultisceneSharedOccluder : MonoBehaviour
	{
		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06005ECE RID: 24270 RVA: 0x001B7615 File Offset: 0x001B5815
		public EOccludeMode OccludeMode
		{
			get
			{
				return this._occludeMode;
			}
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06005ECF RID: 24271 RVA: 0x001B761D File Offset: 0x001B581D
		public ESharedOccluderLODMode SharedOccluderLODMode
		{
			get
			{
				return this._LODMode;
			}
		}

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06005ED0 RID: 24272 RVA: 0x001B7625 File Offset: 0x001B5825
		public EShadowMode ShadowMode
		{
			get
			{
				return this._shadowMode;
			}
		}

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x06005ED1 RID: 24273 RVA: 0x001B762D File Offset: 0x001B582D
		public ETransparencyMode TransparencyMode
		{
			get
			{
				return this._transparencyMode;
			}
		}

		// Token: 0x040053E6 RID: 21478
		[Tooltip("Culling type.\n\nSharedOccluder\n-> not culled\n-> occludes in other scenes\n\nSharedOccludeeOccluder\n-> culled in volume\n-> occludes in other scenes\n\nOccludee\n-> culled in volume\n-> doesnt occlude in other scenes")]
		[SerializeField]
		private EOccludeMode _occludeMode;

		// Token: 0x040053E7 RID: 21479
		[Tooltip("Which LOD to select when generating multiscene shared occluder")]
		[SerializeField]
		private ESharedOccluderLODMode _LODMode;

		// Token: 0x040053E8 RID: 21480
		[Tooltip("Shadow culling mode on runtime")]
		[SerializeField]
		private EShadowMode _shadowMode;

		// Token: 0x040053E9 RID: 21481
		[Tooltip("How to treat transprent materials when generating shared occluder")]
		[SerializeField]
		private ETransparencyMode _transparencyMode;
	}
}
