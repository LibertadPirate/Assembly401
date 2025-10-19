using System;
using UnityEngine;

namespace Prism.Utils
{
	// Token: 0x02000B9B RID: 2971
	public class PrismAnimCurveCreator : MonoBehaviour
	{
		// Token: 0x06005D1B RID: 23835 RVA: 0x003F52D8 File Offset: 0x003F34D8
		[ContextMenu("Generate curve")]
		public void method_0()
		{
			this.thisCurve = new AnimationCurve();
			for (int i = 0; i < this.curvePointsX.Length; i++)
			{
				this.thisCurve.AddKey(this.curvePointsX[i], this.curvePointsY[i]);
			}
		}

		// Token: 0x04005253 RID: 21075
		public float[] curvePointsX;

		// Token: 0x04005254 RID: 21076
		public float[] curvePointsY;

		// Token: 0x04005255 RID: 21077
		public AnimationCurve thisCurve;
	}
}
