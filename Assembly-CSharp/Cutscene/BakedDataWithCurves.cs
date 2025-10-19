using System;
using System.Collections.Generic;
using uLipSync;
using UnityEngine;

namespace Cutscene
{
	// Token: 0x020009F9 RID: 2553
	[CreateAssetMenu(menuName = "uLipSync/Backed data with curves")]
	public class BakedDataWithCurves : BakedData
	{
		// Token: 0x040049A9 RID: 18857
		[SerializeField]
		public List<BakedDataWithCurves.CurveData> curves;

		// Token: 0x0200264D RID: 9805
		[Serializable]
		public class CurveData
		{
			// Token: 0x0400E022 RID: 57378
			public bool isBlendShape;

			// Token: 0x0400E023 RID: 57379
			public int blendShapeIndex;

			// Token: 0x0400E024 RID: 57380
			public string paramName;

			// Token: 0x0400E025 RID: 57381
			public AnimationCurve curve;

			// Token: 0x0400E026 RID: 57382
			public float resetValue;
		}
	}
}
