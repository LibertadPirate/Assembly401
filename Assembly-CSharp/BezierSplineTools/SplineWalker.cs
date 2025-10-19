using System;
using UnityEngine;

namespace BezierSplineTools
{
	// Token: 0x02000C96 RID: 3222
	public class SplineWalker : MonoBehaviour
	{
		// Token: 0x060063CC RID: 25548 RVA: 0x0041E67C File Offset: 0x0041C87C
		public void Update()
		{
			if (this.bool_0)
			{
				this.float_0 += Time.deltaTime / this.duration;
				if (this.float_0 > 1f)
				{
					if (this.mode == SplineWalkerMode.Once)
					{
						this.float_0 = 1f;
					}
					else if (this.mode == SplineWalkerMode.Loop)
					{
						this.float_0 -= 1f;
					}
					else
					{
						this.float_0 = 2f - this.float_0;
						this.bool_0 = false;
					}
				}
			}
			else
			{
				this.float_0 -= Time.deltaTime / this.duration;
				if (this.float_0 < 0f)
				{
					this.float_0 = -this.float_0;
					this.bool_0 = true;
				}
			}
			Vector3 point = this.spline.GetPoint(this.float_0);
			base.transform.localPosition = point;
			if (this.lookForward)
			{
				base.transform.LookAt(point + this.spline.GetDirection(this.float_0));
			}
		}

		// Token: 0x040058F3 RID: 22771
		public BezierSpline spline;

		// Token: 0x040058F4 RID: 22772
		public float duration;

		// Token: 0x040058F5 RID: 22773
		public bool lookForward;

		// Token: 0x040058F6 RID: 22774
		public SplineWalkerMode mode;

		// Token: 0x040058F7 RID: 22775
		private float float_0;

		// Token: 0x040058F8 RID: 22776
		private bool bool_0 = true;
	}
}
