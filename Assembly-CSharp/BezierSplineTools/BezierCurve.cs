using System;
using UnityEngine;

namespace BezierSplineTools
{
	// Token: 0x02000C92 RID: 3218
	public class BezierCurve : MonoBehaviour
	{
		// Token: 0x060063A2 RID: 25506 RVA: 0x0041D3C0 File Offset: 0x0041B5C0
		public Vector3 GetPoint(float t)
		{
			return base.transform.TransformPoint(GClass1280.GetPoint(this.points[0], this.points[1], this.points[2], this.points[3], t));
		}

		// Token: 0x060063A3 RID: 25507 RVA: 0x0041D410 File Offset: 0x0041B610
		public Vector3 GetVelocity(float t)
		{
			return base.transform.TransformPoint(GClass1280.GetFirstDerivative(this.points[0], this.points[1], this.points[2], this.points[3], t)) - base.transform.position;
		}

		// Token: 0x060063A4 RID: 25508 RVA: 0x0041D470 File Offset: 0x0041B670
		public Vector3 GetDirection(float t)
		{
			return this.GetVelocity(t).normalized;
		}

		// Token: 0x060063A5 RID: 25509 RVA: 0x0041D48C File Offset: 0x0041B68C
		public void Reset()
		{
			this.points = new Vector3[]
			{
				new Vector3(1f, 0f, 0f),
				new Vector3(2f, 0f, 0f),
				new Vector3(3f, 0f, 0f),
				new Vector3(4f, 0f, 0f)
			};
		}

		// Token: 0x040058E5 RID: 22757
		public Vector3[] points;
	}
}
