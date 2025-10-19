using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.CameraControl
{
	// Token: 0x02001C94 RID: 7316
	[RequireComponent(typeof(ScopeZoomHandler))]
	public class ScopeSmoothCameraData : MonoBehaviour, GInterface466, IAdjustableOpticData
	{
		// Token: 0x1700268A RID: 9866
		// (get) Token: 0x0600DD91 RID: 56721 RVA: 0x0020A888 File Offset: 0x00208A88
		// (set) Token: 0x0600DD92 RID: 56722 RVA: 0x0020A890 File Offset: 0x00208A90
		public ScopeZoomHandler ScopeZoomHandler { get; set; }

		// Token: 0x1700268B RID: 9867
		// (get) Token: 0x0600DD93 RID: 56723 RVA: 0x0020A899 File Offset: 0x00208A99
		public Vector3 MinMaxFov
		{
			get
			{
				return this.vector3_0;
			}
		}

		// Token: 0x1700268C RID: 9868
		// (get) Token: 0x0600DD94 RID: 56724 RVA: 0x0020A8A1 File Offset: 0x00208AA1
		public float ZoomSensitivity
		{
			get
			{
				return this.float_0;
			}
		}

		// Token: 0x1700268D RID: 9869
		// (get) Token: 0x0600DD95 RID: 56725 RVA: 0x0020A8A9 File Offset: 0x00208AA9
		public float AdjustableOpticSensitivity
		{
			get
			{
				return this.float_1;
			}
		}

		// Token: 0x1700268E RID: 9870
		// (get) Token: 0x0600DD96 RID: 56726 RVA: 0x0020A8B1 File Offset: 0x00208AB1
		public float AdjustableOpticSensitivityMax
		{
			get
			{
				return this.float_2;
			}
		}

		// Token: 0x1700268F RID: 9871
		// (get) Token: 0x0600DD97 RID: 56727 RVA: 0x0020A8B9 File Offset: 0x00208AB9
		public bool IsAdjustableOptic
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002690 RID: 9872
		// (get) Token: 0x0600DD98 RID: 56728 RVA: 0x0020A8BC File Offset: 0x00208ABC
		public bool IsAdjustableOptic
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002691 RID: 9873
		// (get) Token: 0x0600DD99 RID: 56729 RVA: 0x0020A8BF File Offset: 0x00208ABF
		public float NearClipPlane
		{
			get
			{
				return this.NearClipPlane;
			}
		}

		// Token: 0x17002692 RID: 9874
		// (get) Token: 0x0600DD9A RID: 56730 RVA: 0x0020A8C7 File Offset: 0x00208AC7
		public float FarClipPlane
		{
			get
			{
				return this.FarClipPlane;
			}
		}

		// Token: 0x17002693 RID: 9875
		// (get) Token: 0x0600DD9B RID: 56731 RVA: 0x0020A8CF File Offset: 0x00208ACF
		public bool OpticCullingMask
		{
			get
			{
				return this.OpticCullingMask;
			}
		}

		// Token: 0x17002694 RID: 9876
		// (get) Token: 0x0600DD9C RID: 56732 RVA: 0x0020A8D7 File Offset: 0x00208AD7
		public float OpticCullingMaskScale
		{
			get
			{
				return this.OpticCullingMaskScale;
			}
		}

		// Token: 0x17002695 RID: 9877
		// (get) Token: 0x0600DD9D RID: 56733 RVA: 0x0020A8DF File Offset: 0x00208ADF
		public bool CameraLodBiasController
		{
			get
			{
				return this.CameraLodBiasController;
			}
		}

		// Token: 0x17002696 RID: 9878
		// (get) Token: 0x0600DD9E RID: 56734 RVA: 0x0020A8E7 File Offset: 0x00208AE7
		public float LodBiasFactor
		{
			get
			{
				return this.LodBiasFactor;
			}
		}

		// Token: 0x0400A8DF RID: 43231
		[CompilerGenerated]
		private ScopeZoomHandler scopeZoomHandler_0;

		// Token: 0x0400A8E0 RID: 43232
		[Space]
		public Vector3 MinMaxFieldOfView;

		// Token: 0x0400A8E1 RID: 43233
		public AnimationCurve FieldOfViewCurve;

		// Token: 0x0400A8E2 RID: 43234
		public AnimationCurve ReticleBlendCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		// Token: 0x0400A8E3 RID: 43235
		public float ZoomSensitivity;

		// Token: 0x0400A8E4 RID: 43236
		public float AdjustableOpticSensitivity;

		// Token: 0x0400A8E5 RID: 43237
		[Space]
		public float NearClipPlane;

		// Token: 0x0400A8E6 RID: 43238
		public float FarClipPlane;

		// Token: 0x0400A8E7 RID: 43239
		[Space]
		public bool OpticCullingMask;

		// Token: 0x0400A8E8 RID: 43240
		public float OpticCullingMaskScale;

		// Token: 0x0400A8E9 RID: 43241
		public bool CameraLodBiasController;

		// Token: 0x0400A8EA RID: 43242
		public float LodBiasFactor;

		// Token: 0x0400A8EB RID: 43243
		private bool bool_0;

		// Token: 0x0400A8EC RID: 43244
		private Vector3 vector3_0;

		// Token: 0x0400A8ED RID: 43245
		private float float_0;

		// Token: 0x0400A8EE RID: 43246
		private float float_1;

		// Token: 0x0400A8EF RID: 43247
		private float float_2;
	}
}
