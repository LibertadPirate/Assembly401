using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C42 RID: 3138
	[Serializable]
	public abstract class GPUInstancerPrototype : ScriptableObject
	{
		// Token: 0x06006161 RID: 24929 RVA: 0x001B8FD8 File Offset: 0x001B71D8
		public override string ToString()
		{
			if (this.prefabObject != null)
			{
				return this.prefabObject.name;
			}
			return base.ToString();
		}

		// Token: 0x06006162 RID: 24930 RVA: 0x0040672C File Offset: 0x0040492C
		public GPUInstancerPrototype()
		{
		}

		// Token: 0x040055EC RID: 21996
		public GameObject prefabObject;

		// Token: 0x040055ED RID: 21997
		public bool isShadowCasting;

		// Token: 0x040055EE RID: 21998
		public bool useCustomShadowDistance;

		// Token: 0x040055EF RID: 21999
		public float shadowDistance;

		// Token: 0x040055F0 RID: 22000
		public float[] shadowLODMap = new float[]
		{
			0f,
			4f,
			0f,
			0f,
			1f,
			5f,
			0f,
			0f,
			2f,
			6f,
			0f,
			0f,
			3f,
			7f,
			0f,
			0f
		};

		// Token: 0x040055F1 RID: 22001
		public bool useOriginalShaderForShadow;

		// Token: 0x040055F2 RID: 22002
		public bool cullShadows;

		// Token: 0x040055F3 RID: 22003
		public float minDistance;

		// Token: 0x040055F4 RID: 22004
		public float maxDistance = 500f;

		// Token: 0x040055F5 RID: 22005
		public float minDistanceOptic;

		// Token: 0x040055F6 RID: 22006
		public float maxDistanceOptic = 500f;

		// Token: 0x040055F7 RID: 22007
		public bool isFrustumCulling = true;

		// Token: 0x040055F8 RID: 22008
		public bool isOcclusionCulling = true;

		// Token: 0x040055F9 RID: 22009
		public float minCullingDistance;

		// Token: 0x040055FA RID: 22010
		public float occlusionOffset;

		// Token: 0x040055FB RID: 22011
		public int occlusionAccuracy = 1;

		// Token: 0x040055FC RID: 22012
		public Vector3 boundsOffset;

		// Token: 0x040055FD RID: 22013
		public bool isLODCrossFade;

		// Token: 0x040055FE RID: 22014
		public bool isLODCrossFadeAnimate;

		// Token: 0x040055FF RID: 22015
		[Range(0.01f, 1f)]
		public float lodFadeTransitionWidth = 0.1f;

		// Token: 0x04005600 RID: 22016
		public float lodBiasAdjustment = 1f;

		// Token: 0x04005601 RID: 22017
		public GPUInstancerBillboard billboard;

		// Token: 0x04005602 RID: 22018
		public bool isBillboardDisabled;

		// Token: 0x04005603 RID: 22019
		public bool useGeneratedBillboard;

		// Token: 0x04005604 RID: 22020
		public bool checkedForBillboardExtensions;

		// Token: 0x04005605 RID: 22021
		public bool autoUpdateTransformData;

		// Token: 0x04005606 RID: 22022
		public GPUInstancerTreeType treeType;

		// Token: 0x04005607 RID: 22023
		public string warningText;
	}
}
