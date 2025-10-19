using System;
using UnityEngine;

namespace EFT.CameraControl
{
	// Token: 0x02001C8F RID: 7311
	public class ScopeCameraData : MonoBehaviour, GInterface466
	{
		// Token: 0x17002683 RID: 9859
		// (get) Token: 0x0600DD85 RID: 56709 RVA: 0x0020A82D File Offset: 0x00208A2D
		public bool IsAdjustableOptic
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002684 RID: 9860
		// (get) Token: 0x0600DD86 RID: 56710 RVA: 0x0020A830 File Offset: 0x00208A30
		public float NearClipPlane
		{
			get
			{
				return this.NearClipPlane;
			}
		}

		// Token: 0x17002685 RID: 9861
		// (get) Token: 0x0600DD87 RID: 56711 RVA: 0x0020A838 File Offset: 0x00208A38
		public float FarClipPlane
		{
			get
			{
				return this.FarClipPlane;
			}
		}

		// Token: 0x17002686 RID: 9862
		// (get) Token: 0x0600DD88 RID: 56712 RVA: 0x0020A840 File Offset: 0x00208A40
		public bool OpticCullingMask
		{
			get
			{
				return this.OpticCullingMask;
			}
		}

		// Token: 0x17002687 RID: 9863
		// (get) Token: 0x0600DD89 RID: 56713 RVA: 0x0020A848 File Offset: 0x00208A48
		public float OpticCullingMaskScale
		{
			get
			{
				return this.OpticCullingMaskScale;
			}
		}

		// Token: 0x17002688 RID: 9864
		// (get) Token: 0x0600DD8A RID: 56714 RVA: 0x0020A850 File Offset: 0x00208A50
		public bool CameraLodBiasController
		{
			get
			{
				return this.CameraLodBiasController;
			}
		}

		// Token: 0x17002689 RID: 9865
		// (get) Token: 0x0600DD8B RID: 56715 RVA: 0x0020A858 File Offset: 0x00208A58
		public float LodBiasFactor
		{
			get
			{
				return this.LodBiasFactor;
			}
		}

		// Token: 0x0400A8B8 RID: 43192
		[Space]
		public float FieldOfView;

		// Token: 0x0400A8B9 RID: 43193
		[Space]
		public float NearClipPlane;

		// Token: 0x0400A8BA RID: 43194
		public float FarClipPlane;

		// Token: 0x0400A8BB RID: 43195
		[Space]
		public bool OpticCullingMask;

		// Token: 0x0400A8BC RID: 43196
		public float OpticCullingMaskScale;

		// Token: 0x0400A8BD RID: 43197
		public bool CameraLodBiasController;

		// Token: 0x0400A8BE RID: 43198
		public float LodBiasFactor;
	}
}
