using System;
using UnityEngine;

namespace BezierSplineTools
{
	// Token: 0x02000C95 RID: 3221
	public class SplineDecorator : MonoBehaviour
	{
		// Token: 0x060063CA RID: 25546 RVA: 0x0041E570 File Offset: 0x0041C770
		public void Awake()
		{
			if (this.frequency > 0 && this.items != null && this.items.Length != 0)
			{
				float num = (float)(this.frequency * this.items.Length);
				if (!this.spline.Loop)
				{
					if (num != 1f)
					{
						num = 1f / (num - 1f);
						goto IL_63;
					}
				}
				num = 1f / num;
				IL_63:
				int num2 = 0;
				for (int i = 0; i < this.frequency; i++)
				{
					int j = 0;
					while (j < this.items.Length)
					{
						Transform transform = UnityEngine.Object.Instantiate<Transform>(this.items[j]);
						Vector3 point = this.spline.GetPoint((float)num2 * num);
						transform.transform.localPosition = point;
						if (this.lookForward)
						{
							transform.transform.LookAt(point + this.spline.GetDirection((float)num2 * num));
						}
						transform.transform.parent = base.transform;
						j++;
						num2++;
					}
				}
				return;
			}
		}

		// Token: 0x040058EF RID: 22767
		public BezierSpline spline;

		// Token: 0x040058F0 RID: 22768
		public int frequency;

		// Token: 0x040058F1 RID: 22769
		public bool lookForward;

		// Token: 0x040058F2 RID: 22770
		public Transform[] items;
	}
}
