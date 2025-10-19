using System;
using System.Collections.Generic;
using System.Linq;
using EFT.Vehicle;
using UnityEngine;

namespace BezierSplineTools
{
	// Token: 0x02000C93 RID: 3219
	public class BezierSpline : MonoBehaviour
	{
		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x060063A7 RID: 25511 RVA: 0x001BA67F File Offset: 0x001B887F
		public Vector3[] Points
		{
			get
			{
				return this.points;
			}
		}

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x060063A8 RID: 25512 RVA: 0x001BA687 File Offset: 0x001B8887
		// (set) Token: 0x060063A9 RID: 25513 RVA: 0x001BA68F File Offset: 0x001B888F
		public bool Loop
		{
			get
			{
				return this.loop;
			}
			set
			{
				this.loop = value;
				if (value)
				{
					this.modes[this.modes.Length - 1] = this.modes[0];
					this.SetControlPoint(0, this.points[0]);
				}
			}
		}

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x060063AA RID: 25514 RVA: 0x001BA6C7 File Offset: 0x001B88C7
		public int ControlPointCount
		{
			get
			{
				return this.points.Length;
			}
		}

		// Token: 0x060063AB RID: 25515 RVA: 0x001BA6D1 File Offset: 0x001B88D1
		public Vector3 GetControlPoint(int index)
		{
			return this.points[index];
		}

		// Token: 0x060063AC RID: 25516 RVA: 0x0041D514 File Offset: 0x0041B714
		public float ClosestTimeOnBezier(Vector3 aP, float min, float step, float max)
		{
			float num = Vector3.Distance(this.GetPoint(min), aP);
			float result = min;
			for (float num2 = min + step; num2 <= max; num2 += step)
			{
				Vector3 point = this.GetPoint(num2);
				float num3 = Vector3.Distance(aP, point);
				if (num3 < num)
				{
					num = num3;
					result = num2;
				}
			}
			return result;
		}

		// Token: 0x060063AD RID: 25517 RVA: 0x0041D55C File Offset: 0x0041B75C
		public void SetControlPoint(int index, Vector3 point)
		{
			if (index % 3 == 0)
			{
				Vector3 b = point - this.points[index];
				if (this.loop)
				{
					if (index == 0)
					{
						this.points[1] += b;
						this.points[this.points.Length - 2] += b;
						this.points[this.points.Length - 1] = point;
					}
					else if (index == this.points.Length - 1)
					{
						this.points[0] = point;
						this.points[1] += b;
						this.points[index - 1] += b;
					}
					else
					{
						this.points[index - 1] += b;
						this.points[index + 1] += b;
					}
				}
				else
				{
					if (index > 0)
					{
						this.points[index - 1] += b;
					}
					if (index + 1 < this.points.Length)
					{
						this.points[index + 1] += b;
					}
				}
			}
			this.points[index] = point;
			this.method_0(index);
		}

		// Token: 0x060063AE RID: 25518 RVA: 0x001BA6DF File Offset: 0x001B88DF
		public BezierControlPointMode GetControlPointMode(int index)
		{
			return this.modes[(index + 1) / 3];
		}

		// Token: 0x060063AF RID: 25519 RVA: 0x0041D6F0 File Offset: 0x0041B8F0
		public void SetControlPointMode(int index, BezierControlPointMode mode)
		{
			int num = (index + 1) / 3;
			this.modes[num] = mode;
			if (this.loop)
			{
				if (num == 0)
				{
					this.modes[this.modes.Length - 1] = mode;
				}
				else if (num == this.modes.Length - 1)
				{
					this.modes[0] = mode;
				}
			}
			this.method_0(index);
		}

		// Token: 0x060063B0 RID: 25520 RVA: 0x0041D748 File Offset: 0x0041B948
		public void method_0(int index)
		{
			int num = (index + 1) / 3;
			BezierControlPointMode bezierControlPointMode = this.modes[num];
			if (bezierControlPointMode != BezierControlPointMode.Free)
			{
				if (!this.loop)
				{
					if (num == 0)
					{
						return;
					}
					if (num == this.modes.Length - 1)
					{
						return;
					}
				}
				int num2 = num * 3;
				int num3;
				int num4;
				if (index <= num2)
				{
					num3 = num2 - 1;
					if (num3 < 0)
					{
						num3 = this.points.Length - 2;
					}
					num4 = num2 + 1;
					if (num4 >= this.points.Length)
					{
						num4 = 1;
					}
				}
				else
				{
					num3 = num2 + 1;
					if (num3 >= this.points.Length)
					{
						num3 = 1;
					}
					num4 = num2 - 1;
					if (num4 < 0)
					{
						num4 = this.points.Length - 2;
					}
				}
				Vector3 a = this.points[num2];
				Vector3 b = a - this.points[num3];
				if (bezierControlPointMode == BezierControlPointMode.Aligned)
				{
					b = b.normalized * Vector3.Distance(a, this.points[num4]);
				}
				this.points[num4] = a + b;
				return;
			}
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x060063B1 RID: 25521 RVA: 0x001BA6ED File Offset: 0x001B88ED
		public int CurveCount
		{
			get
			{
				return (this.points.Length - 1) / 3;
			}
		}

		// Token: 0x060063B2 RID: 25522 RVA: 0x0041D844 File Offset: 0x0041BA44
		public Vector3 GetPoint(float t)
		{
			int num;
			if (t >= 1f)
			{
				t = 1f;
				num = this.points.Length - 4;
			}
			else
			{
				t = Mathf.Clamp01(t) * (float)this.CurveCount;
				num = (int)t;
				t -= (float)num;
				num *= 3;
			}
			return base.transform.TransformPoint(GClass1280.GetPoint(this.points[num], this.points[num + 1], this.points[num + 2], this.points[num + 3], t));
		}

		// Token: 0x060063B3 RID: 25523 RVA: 0x0041D8D8 File Offset: 0x0041BAD8
		public Vector3 GetPointByOneSpeed(float t)
		{
			int num;
			if (t >= 1f)
			{
				t = 1f;
				num = this.points.Length - 4;
			}
			else
			{
				t = Mathf.Clamp01(t) * (float)this.CurveCount;
				num = (int)t;
				t -= (float)num;
				num *= 3;
			}
			return base.transform.TransformPoint(GClass1280.GetPoint(this.points[num], this.points[num + 1], this.points[num + 2], this.points[num + 3], t));
		}

		// Token: 0x060063B4 RID: 25524 RVA: 0x0041D96C File Offset: 0x0041BB6C
		public Vector3 GetVelocity(float t)
		{
			int num;
			if (t >= 1f)
			{
				t = 1f;
				num = this.points.Length - 4;
			}
			else
			{
				t = Mathf.Clamp01(t) * (float)this.CurveCount;
				num = (int)t;
				t -= (float)num;
				num *= 3;
			}
			return base.transform.TransformPoint(GClass1280.GetFirstDerivative(this.points[num], this.points[num + 1], this.points[num + 2], this.points[num + 3], t)) - base.transform.position;
		}

		// Token: 0x060063B5 RID: 25525 RVA: 0x0041DA10 File Offset: 0x0041BC10
		public Tuple<Vector3, Vector3> GetPointAndDirection(float t)
		{
			int num;
			if (t >= 1f)
			{
				t = 1f;
				num = this.points.Length - 4;
			}
			else
			{
				t = Mathf.Clamp01(t) * (float)this.CurveCount;
				num = (int)t;
				t -= (float)num;
				num *= 3;
			}
			return new Tuple<Vector3, Vector3>(base.transform.TransformPoint(GClass1280.GetPoint(this.points[num], this.points[num + 1], this.points[num + 2], this.points[num + 3], t)), base.transform.TransformPoint(GClass1280.GetFirstDerivative(this.points[num], this.points[num + 1], this.points[num + 2], this.points[num + 3], t)) - base.transform.position);
		}

		// Token: 0x060063B6 RID: 25526 RVA: 0x0041DB00 File Offset: 0x0041BD00
		public Vector3 GetDirection(float t)
		{
			return this.GetVelocity(t).normalized;
		}

		// Token: 0x060063B7 RID: 25527 RVA: 0x0041DB1C File Offset: 0x0041BD1C
		public void AddCurve()
		{
			Vector3 vector = this.points[this.points.Length - 1];
			Array.Resize<Vector3>(ref this.points, this.points.Length + 3);
			vector.x += 1f;
			this.points[this.points.Length - 3] = vector;
			vector.x += 1f;
			this.points[this.points.Length - 2] = vector;
			vector.x += 1f;
			this.points[this.points.Length - 1] = vector;
			Array.Resize<BezierControlPointMode>(ref this.modes, this.modes.Length + 1);
			this.modes[this.modes.Length - 1] = this.modes[this.modes.Length - 2];
			this.method_0(this.points.Length - 4);
			if (this.loop)
			{
				this.points[this.points.Length - 1] = this.points[0];
				this.modes[this.modes.Length - 1] = this.modes[0];
				this.method_0(0);
			}
		}

		// Token: 0x060063B8 RID: 25528 RVA: 0x0041DC58 File Offset: 0x0041BE58
		public void AddCurveNearPoint(int pointIndex)
		{
			List<Vector3> list = this.points.ToList<Vector3>();
			List<Vector3> list2 = new List<Vector3>();
			list2.AddRange(list.GetRange(0, pointIndex + 1));
			Vector3 item = this.points[pointIndex];
			item.x -= 1f;
			list2.Add(item);
			item.x -= 1f;
			list2.Add(item);
			item.x -= 1f;
			list2.Add(item);
			list2.AddRange(list.GetRange(pointIndex + 1, list.Count - (pointIndex + 1)));
			this.points = list2.ToArray();
			Array.Resize<BezierControlPointMode>(ref this.modes, this.modes.Length + 1);
			this.modes[this.modes.Length - 1] = this.modes[this.modes.Length - 2];
			this.method_0(this.points.Length - 4);
			if (this.loop)
			{
				this.points[this.points.Length - 1] = this.points[0];
				this.modes[this.modes.Length - 1] = this.modes[0];
				this.method_0(0);
			}
		}

		// Token: 0x060063B9 RID: 25529 RVA: 0x0041DD90 File Offset: 0x0041BF90
		public void AddCurveToStartLine()
		{
			Vector3 item = this.points[0];
			List<Vector3> list = new List<Vector3>();
			item.x -= 1f;
			list.Add(item);
			item.x -= 1f;
			list.Add(item);
			item.x -= 1f;
			list.Add(item);
			list.AddRange(this.points.ToList<Vector3>());
			this.points = list.ToArray();
			Array.Resize<BezierControlPointMode>(ref this.modes, this.modes.Length + 1);
			this.modes[this.modes.Length - 1] = this.modes[this.modes.Length - 2];
			this.method_0(this.points.Length - 4);
			if (this.loop)
			{
				this.points[this.points.Length - 1] = this.points[0];
				this.modes[this.modes.Length - 1] = this.modes[0];
				this.method_0(0);
			}
		}

		// Token: 0x060063BA RID: 25530 RVA: 0x0041DEA4 File Offset: 0x0041C0A4
		public void AddCurve(Vector3 position, bool toEnd)
		{
			Vector3 vector = this.points[this.points.Length - 1];
			Array.Resize<Vector3>(ref this.points, this.points.Length + 3);
			vector.x += 1f;
			this.points[this.points.Length - 3] = vector;
			vector.x += 1f;
			this.points[this.points.Length - 2] = vector;
			vector.x += 1f;
			this.points[this.points.Length - 1] = vector;
			Array.Resize<BezierControlPointMode>(ref this.modes, this.modes.Length + 1);
			this.modes[this.modes.Length - 1] = this.modes[this.modes.Length - 2];
			this.method_0(this.points.Length - 4);
			if (this.loop)
			{
				this.points[this.points.Length - 1] = this.points[0];
				this.modes[this.modes.Length - 1] = this.modes[0];
				this.method_0(0);
			}
		}

		// Token: 0x060063BB RID: 25531 RVA: 0x0041DFE0 File Offset: 0x0041C1E0
		public void Reset()
		{
			this.points = new Vector3[]
			{
				new Vector3(1f, 0f, 0f),
				new Vector3(2f, 0f, 0f),
				new Vector3(3f, 0f, 0f),
				new Vector3(4f, 0f, 0f)
			};
			this.modes = new BezierControlPointMode[2];
		}

		// Token: 0x060063BC RID: 25532 RVA: 0x0041E074 File Offset: 0x0041C274
		public void CreateCurvesLengthCache(float sensitivity)
		{
			this._totalCurvesLength = 0f;
			this._curvesLengthCache.Clear();
			float num = 0.1f;
			for (int i = 0; i < this.CurveCount; i++)
			{
				float num2 = this.method_1(i, sensitivity, ref num);
				this._curvesLengthCache.Add(num2);
				this._totalCurvesLength += num2;
			}
		}

		// Token: 0x060063BD RID: 25533 RVA: 0x0041E0D4 File Offset: 0x0041C2D4
		public float method_1(int index, float sensitivity, ref float deltaTime)
		{
			float num = 0f;
			float num2 = 0f;
			Vector3 a = this.method_2(index, num2);
			do
			{
				num2 += deltaTime;
				if (num2 > 1f)
				{
					num2 = 1f;
				}
				Vector3 vector = this.method_2(index, num2);
				float num3 = Vector3.Distance(a, vector);
				if (num3 > sensitivity)
				{
					num2 -= deltaTime;
					deltaTime *= sensitivity / num3;
				}
				else
				{
					num += num3;
					a = vector;
				}
			}
			while (num2 < 1f);
			return num;
		}

		// Token: 0x060063BE RID: 25534 RVA: 0x0041E148 File Offset: 0x0041C348
		public float GetLengthApproximately(float sensitivity)
		{
			float num = 0f;
			float num2 = 0.1f;
			for (int i = 0; i < this.CurveCount; i++)
			{
				num += this.method_1(i, sensitivity, ref num2);
			}
			return num;
		}

		// Token: 0x060063BF RID: 25535 RVA: 0x0041E180 File Offset: 0x0041C380
		public Vector3 method_2(int index, float t)
		{
			index *= 3;
			return base.transform.TransformPoint(GClass1280.GetPoint(this.points[index], this.points[index + 1], this.points[index + 2], this.points[index + 3], t));
		}

		// Token: 0x060063C0 RID: 25536 RVA: 0x001BA6FB File Offset: 0x001B88FB
		public float GetLengthFromChache()
		{
			return this._totalCurvesLength;
		}

		// Token: 0x060063C1 RID: 25537 RVA: 0x0041E1DC File Offset: 0x0041C3DC
		public void method_3(float t, out int index, out float curveTime)
		{
			t = Mathf.Clamp01(t);
			float num = this._totalCurvesLength * t;
			float num2 = 0f;
			curveTime = 0f;
			index = this.CurveCount - 1;
			for (int i = 0; i < this.CurveCount; i++)
			{
				float num3 = this._curvesLengthCache[i];
				num2 += num3;
				if (num2 >= num)
				{
					index = i;
					curveTime = ((num3 > 0f) ? (1f - (num2 - num) / num3) : 0f);
					return;
				}
			}
		}

		// Token: 0x060063C2 RID: 25538 RVA: 0x0041E25C File Offset: 0x0041C45C
		public Vector3 GetPointForBackwardsHomogeneousMovement(float currentDistance, float targetDistance, float precision, ref float currentTime)
		{
			float num = 0.02f;
			Vector3 b = this.GetPoint(currentTime);
			int num2 = 0;
			while (++num2 <= 100)
			{
				currentTime -= num;
				Vector3 point = this.GetPoint(currentTime);
				float num3 = Vector3.Distance(point, b);
				currentDistance -= num3;
				float num4 = targetDistance - currentDistance;
				if (num4 < -precision)
				{
					b = point;
				}
				else
				{
					if (num4 <= precision)
					{
						return this.GetPoint(currentTime);
					}
					currentTime += num;
					num *= 1f - num4 / num3;
					currentDistance += num3;
				}
				if (currentDistance <= targetDistance || currentTime <= 0f)
				{
					IL_BB:
					return this.GetPoint(currentTime);
				}
			}
			Debug.Log(string.Format("Infinitive loop {0} => {1}, precision: {2}, time: {3}", new object[]
			{
				currentDistance,
				targetDistance,
				precision,
				currentTime
			}));
			goto IL_BB;
		}

		// Token: 0x060063C3 RID: 25539 RVA: 0x0041E338 File Offset: 0x0041C538
		public Vector3 GetPointForHomogeneousMovement(float currentDistance, float targetDistance, float precision, ref float currentTime)
		{
			float num = targetDistance - currentDistance;
			precision = Mathf.Clamp(Mathf.Abs(num) / 5f, precision, 0.5f);
			currentTime = Mathf.Clamp01(currentTime);
			if (num < 0f)
			{
				return this.GetPointForBackwardsHomogeneousMovement(currentDistance, targetDistance, precision, ref currentTime);
			}
			float num2 = 0.02f;
			Vector3 b = this.GetPoint(currentTime);
			float num3 = currentDistance;
			int num4 = 0;
			while (++num4 <= 100)
			{
				currentTime += num2;
				Vector3 point = this.GetPoint(currentTime);
				float num5 = Vector3.Distance(point, b);
				num3 += num5;
				float num6 = num3 - targetDistance;
				if (num6 < -precision)
				{
					b = point;
				}
				else
				{
					if (num6 <= precision)
					{
						return this.GetPoint(currentTime);
					}
					currentTime -= num2;
					num2 *= 1f - num6 / num5;
					num3 -= num5;
				}
				if (num3 >= targetDistance || currentTime >= 1f)
				{
					IL_F6:
					return this.GetPoint(currentTime);
				}
			}
			Debug.Log(string.Format("Infinitive loop {0} => {1}, precision: {2}, time: {3}", new object[]
			{
				currentDistance,
				targetDistance,
				precision,
				currentTime
			}));
			goto IL_F6;
		}

		// Token: 0x060063C4 RID: 25540 RVA: 0x0041E450 File Offset: 0x0041C650
		public Vector3 GetPointWithCurvesLengthCache(float t)
		{
			int num;
			float t2;
			this.method_3(t, out num, out t2);
			num *= 3;
			return base.transform.TransformPoint(GClass1280.GetPoint(this.points[num], this.points[num + 1], this.points[num + 2], this.points[num + 3], t2));
		}

		// Token: 0x060063C5 RID: 25541 RVA: 0x0041E4B4 File Offset: 0x0041C6B4
		public Vector3 GetVelocityWithCurvesLengthCache(float t)
		{
			int num;
			float t2;
			this.method_3(t, out num, out t2);
			num *= 3;
			return base.transform.TransformPoint(GClass1280.GetFirstDerivative(this.points[num], this.points[num + 1], this.points[num + 2], this.points[num + 3], t2)) - base.transform.position;
		}

		// Token: 0x060063C6 RID: 25542 RVA: 0x0041E528 File Offset: 0x0041C728
		public Vector3 GetDirectionWithCurvesLengthCache(float t)
		{
			return this.GetVelocityWithCurvesLengthCache(t).normalized;
		}

		// Token: 0x060063C7 RID: 25543 RVA: 0x0041E544 File Offset: 0x0041C744
		public void DeletePoint(int index)
		{
			List<Vector3> list = this.points.ToList<Vector3>();
			list.RemoveAt(index);
			this.points = list.ToArray();
		}

		// Token: 0x040058E6 RID: 22758
		public BezierSpline.GDelegate41 SplineSelectedEvent;

		// Token: 0x040058E7 RID: 22759
		public BezierSpline.GDelegate42 SplineDeselectedEvent;

		// Token: 0x040058E8 RID: 22760
		[SerializeField]
		private Vector3[] points;

		// Token: 0x040058E9 RID: 22761
		[SerializeField]
		private BezierControlPointMode[] modes;

		// Token: 0x040058EA RID: 22762
		[SerializeField]
		private bool loop;

		// Token: 0x040058EB RID: 22763
		private List<float> _curvesLengthCache = new List<float>();

		// Token: 0x040058EC RID: 22764
		private float _totalCurvesLength;

		// Token: 0x02002757 RID: 10071
		// (Invoke) Token: 0x06011C1F RID: 72735
		public delegate void GDelegate41(PathSpline spline);

		// Token: 0x02002758 RID: 10072
		// (Invoke) Token: 0x06011C23 RID: 72739
		public delegate void GDelegate42(PathSpline spline);
	}
}
