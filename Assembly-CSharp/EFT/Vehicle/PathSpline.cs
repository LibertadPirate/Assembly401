using System;
using BezierSplineTools;
using UnityEngine;

namespace EFT.Vehicle
{
	// Token: 0x02001B64 RID: 7012
	[Serializable]
	public class PathSpline : PathPartBase
	{
		// Token: 0x0600D51F RID: 54559 RVA: 0x00574068 File Offset: 0x00572268
		public void Connect(Vector3 destinationPos)
		{
			Vector3 vector = this.spline.transform.InverseTransformPoint(destinationPos);
			Vector3 vector2 = this.spline.Points[0];
			Vector3 vector3 = this.spline.Points[this.spline.Points.Length - 1];
			float num = Vector3.Distance(vector, vector2);
			if (Vector3.Distance(vector, vector3) <= num)
			{
				this._disconnectFirstCachedPoint = Vector3.zero;
				this._disconnectLastCachedPoint = vector3;
				this.spline.Points[this.spline.Points.Length - 1] = vector;
				return;
			}
			this._disconnectFirstCachedPoint = vector2;
			this._disconnectLastCachedPoint = Vector3.zero;
			this.spline.Points[0] = vector;
		}

		// Token: 0x0600D520 RID: 54560 RVA: 0x00574124 File Offset: 0x00572324
		public void Connect2(Vector3 destinationPos)
		{
			Vector3 vector = this.spline.transform.InverseTransformPoint(destinationPos);
			Vector3 b = this.spline.Points[0];
			Vector3 b2 = this.spline.Points[this.spline.Points.Length - 1];
			float num = Vector3.Distance(vector, b);
			float num2 = Vector3.Distance(vector, b2);
			if (num < 1f)
			{
				this.spline.Points[0] = vector;
			}
			if (num2 < 1f)
			{
				this.spline.Points[this.spline.Points.Length - 1] = vector;
			}
		}

		// Token: 0x0600D521 RID: 54561 RVA: 0x005741C8 File Offset: 0x005723C8
		public void Disconnect()
		{
			if (this._disconnectFirstCachedPoint != Vector3.zero)
			{
				this.spline.Points[0] = this._disconnectFirstCachedPoint;
				return;
			}
			if (this._disconnectLastCachedPoint != Vector3.zero)
			{
				this.spline.Points[this.spline.Points.Length - 1] = this._disconnectLastCachedPoint;
			}
		}

		// Token: 0x0400A46C RID: 42092
		public PathSpline.GDelegate81 SplineSelectedEvent;

		// Token: 0x0400A46D RID: 42093
		public BezierSpline spline;

		// Token: 0x0400A46E RID: 42094
		private Vector3 _disconnectFirstCachedPoint;

		// Token: 0x0400A46F RID: 42095
		private Vector3 _disconnectLastCachedPoint;

		// Token: 0x02003265 RID: 12901
		// (Invoke) Token: 0x0601444F RID: 83023
		public delegate void GDelegate81(PathSpline pathSpline);
	}
}
