using System;
using UnityEngine;

// Token: 0x02000916 RID: 2326
public class SpotLightFakeGI : MonoBehaviour
{
	// Token: 0x04004240 RID: 16960
	public float GILightOffsetA = 0.5f;

	// Token: 0x04004241 RID: 16961
	public float GILightOffsetB = 0.5f;

	// Token: 0x04004242 RID: 16962
	public float GILightScale = 2f;

	// Token: 0x04004243 RID: 16963
	public float GILightIntensity = 0.2f;

	// Token: 0x04004244 RID: 16964
	public LayerMask CheckLayerMask;

	// Token: 0x04004245 RID: 16965
	public SpotLightFakeGI.Circle[] CheckCircles;

	// Token: 0x04004246 RID: 16966
	public AnimationCurve GIIntensityByDistanceMultyplier;

	// Token: 0x020025B7 RID: 9655
	[Serializable]
	public class Circle
	{
		// Token: 0x0400DDD9 RID: 56793
		[Range(0f, 1f)]
		public float Radius;

		// Token: 0x0400DDDA RID: 56794
		public int Count;
	}
}
