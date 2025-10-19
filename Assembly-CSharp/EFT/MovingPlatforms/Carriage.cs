using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BezierSplineTools;
using UnityEngine;

namespace EFT.MovingPlatforms
{
	// Token: 0x02001C11 RID: 7185
	public class Carriage : MovingPlatform
	{
		// Token: 0x17002570 RID: 9584
		// (get) Token: 0x0600D9EE RID: 55790 RVA: 0x00208519 File Offset: 0x00206719
		public override Vector3[] CachedDirections
		{
			get
			{
				return this.Locomotive.CachedDirections;
			}
		}

		// Token: 0x17002571 RID: 9585
		// (get) Token: 0x0600D9EF RID: 55791 RVA: 0x00208526 File Offset: 0x00206726
		public override float CurveApproxLength
		{
			get
			{
				return this.Locomotive.CurveApproxLength;
			}
		}

		// Token: 0x17002572 RID: 9586
		// (get) Token: 0x0600D9F0 RID: 55792 RVA: 0x00208533 File Offset: 0x00206733
		public override BezierSpline Spline
		{
			get
			{
				return this.Locomotive.Spline;
			}
		}

		// Token: 0x17002573 RID: 9587
		// (get) Token: 0x0600D9F1 RID: 55793 RVA: 0x0057EB80 File Offset: 0x0057CD80
		public Transform ParentPlatform
		{
			get
			{
				if (this.transform_0 != null)
				{
					return this.transform_0;
				}
				for (int i = 0; i < this.Locomotive.Carriage.Length; i++)
				{
					if (!(this.Locomotive.Carriage[i] != this))
					{
						int num = i - 1;
						this.transform_0 = ((num < 0) ? this.Locomotive.transform : this.Locomotive.Carriage[num].transform);
					}
				}
				return this.transform_0;
			}
		}

		// Token: 0x0600D9F2 RID: 55794 RVA: 0x0057EC04 File Offset: 0x0057CE04
		public override void Init(DateTime depart)
		{
			base.Init(depart);
			this.float_1 = UnityEngine.Random.Range(0f, 1f);
			this.bool_0 = (UnityEngine.Random.Range(0, 2) == 0);
			this.float_2 = UnityEngine.Random.Range(0f, 100f);
			this.vector2_0 = new Vector2(this.Shift - this._shiftDelta, this.Shift + this._shiftDelta);
			this.float_0 = this.Shift;
		}

		// Token: 0x0600D9F3 RID: 55795 RVA: 0x0057EC84 File Offset: 0x0057CE84
		public override void Move(bool force = false)
		{
			if (!this.Locomotive.OnRoute && !force)
			{
				return;
			}
			base.Move(force);
			try
			{
				Carriage.CarriageMoveType carriageMoveType = this.carriageMoveType;
				if (carriageMoveType != Carriage.CarriageMoveType.LegacyBySelfRoute)
				{
					if (carriageMoveType == Carriage.CarriageMoveType.BasedOnLocomotivePos)
					{
						this.method_1(this.Locomotive.Position - this.Shift, this.Locomotive.Position);
					}
				}
				else
				{
					this.method_0();
				}
			}
			catch (Exception arg)
			{
				Debug.LogError(string.Format("Carrige error: {0}  is locomotive null {1}, is rotationPoint null {2}", arg, this.Locomotive == null, this.RotationTarget == null));
			}
		}

		// Token: 0x0600D9F4 RID: 55796 RVA: 0x0057ED2C File Offset: 0x0057CF2C
		public void method_0()
		{
			float num = this.Locomotive.Position + Mathf.Lerp(this.float_0, this.Shift, this.Locomotive.SuspensionBlendFactor);
			if (num < 0f)
			{
				return;
			}
			Vector3 vector = this.Spline.GetPointForHomogeneousMovement(this._currentDistance, num, this.Locomotive.Precision, ref this._currentTime);
			this._currentDistance = Mathf.Clamp(0f, num, this.CurveApproxLength);
			vector = this.LinearInterpolator.GetPosition(vector, this._currentDistance);
			Quaternion rotationAtCurrentDistance = base.RotationAtCurrentDistance;
			Vector3 position = vector - rotationAtCurrentDistance * this._contactPoint;
			base.Jitter(ref position, ref rotationAtCurrentDistance);
			this.SetPositionAndRotation(position, rotationAtCurrentDistance);
			Vector3 vector2 = base.transform.TransformPoint(this.LocalPivot);
			Vector3 a = this.ParentPlatform.TransformPoint(this.LocomotivePivot);
			float num2 = Vector3.Distance(vector2, this.ParentPlatform.TransformPoint(this.LocomotivePivot));
			Vector3 normalized = (a - vector2).normalized;
			Vector3 normalized2 = (this.ParentPlatform.position - vector2).normalized;
			if (Vector3.Dot(normalized, normalized2) < 0f)
			{
				num2 = -num2;
			}
			if (num2 > this._suspension.x && num2 < this._suspension.y)
			{
				return;
			}
			float b = Mathf.Clamp(this.float_0 + num2, this.vector2_0.x, this.vector2_0.y);
			this.float_0 = Mathf.Lerp(this.float_0, b, Time.deltaTime * this._suspensionStiffness);
		}

		// Token: 0x0600D9F5 RID: 55797 RVA: 0x0057EEC8 File Offset: 0x0057D0C8
		public void method_1(float currentDistance, float locomotiveDistance)
		{
			float ctime = this.Locomotive.CTime;
			Vector3 vector = this.Locomotive.Spline.GetPointForHomogeneousMovement(currentDistance, locomotiveDistance, this.Locomotive.Precision, ref ctime);
			Vector3 position = this.Locomotive.transform.position;
			float num = Vector3.Distance(position, vector);
			Vector3 normalized = (position - vector).normalized;
			normalized.y = 0f;
			this.float_1 += Time.deltaTime;
			this._currentDistance = currentDistance;
			if (this.float_1 > 1f)
			{
				this.float_1 -= 1f;
				this.bool_0 = !this.bool_0;
			}
			float num2 = this.bool_0 ? Mathf.Lerp(this.ShiftRange.y, this.ShiftRange.x, this.float_1) : Mathf.Lerp(this.ShiftRange.x, this.ShiftRange.y, this.float_1);
			if (num > Mathf.Abs(this.Shift))
			{
				vector += normalized * (num - Mathf.Abs(this.Shift));
			}
			vector += this.CarriagePosOffset;
			Vector3 normalized2 = (this.RotationTarget.transform.position - vector).normalized;
			normalized2.y = 0f;
			vector += new Vector3(0f, 0f, num2 * (1f - this.Locomotive.SuspensionBlendFactor));
			Quaternion quaternion = Quaternion.LookRotation(normalized2, Vector3.up) * Quaternion.Euler(this._forwardRotation);
			if (currentDistance <= 60f)
			{
				quaternion = Quaternion.LookRotation((this.Locomotive.transform.TransformPoint(0f, 100f, 0f) - vector).normalized, Vector3.up) * Quaternion.Euler(this._forwardRotation);
			}
			quaternion *= Quaternion.Euler(this.JitterAngle * Mathf.Sin(this._currentDistance * this.JitterPeriod + this.float_2));
			this.SetPositionAndRotation(vector, quaternion);
		}

		// Token: 0x0600D9F6 RID: 55798 RVA: 0x00208540 File Offset: 0x00206740
		[ContextMenu("Start_Position")]
		public override void PlaceAtStartPosition()
		{
			if (this.carriageMoveType == Carriage.CarriageMoveType.LegacyBySelfRoute)
			{
				this.method_2();
				return;
			}
			this.Transform = base.transform;
			this.method_1(0f, 0f);
		}

		// Token: 0x0600D9F7 RID: 55799 RVA: 0x0057F104 File Offset: 0x0057D304
		[ContextMenu("End_Position")]
		public override void PlaceAtEndPosition()
		{
			if (this.carriageMoveType == Carriage.CarriageMoveType.LegacyBySelfRoute)
			{
				this.method_3();
				return;
			}
			this.Transform = base.transform;
			float num = this.Locomotive.MovementCurve.Evaluate(this.Locomotive.GetArrivedTiming());
			this.method_1(0f, num + this.Shift);
		}

		// Token: 0x0600D9F8 RID: 55800 RVA: 0x0057F15C File Offset: 0x0057D35C
		public void method_2()
		{
			float num = 0f;
			Vector3 vector = this.Spline.GetPointForHomogeneousMovement(0f, 0f, this.Precision, ref num);
			Debug.Log(string.Format("{0} x:{1}, y:{2}, z:{3} ::: {4}", new object[]
			{
				base.gameObject.name,
				vector.x,
				vector.y,
				vector.z,
				0
			}));
			vector = this.LinearInterpolator.GetPosition(vector, 0f);
			Quaternion rotation = base.RotationAtDistance(0f);
			Vector3 position = vector - rotation * this._contactPoint;
			base.transform.SetPositionAndRotation(position, rotation);
		}

		// Token: 0x0600D9F9 RID: 55801 RVA: 0x0057F224 File Offset: 0x0057D424
		public void method_3()
		{
			float num = this.Locomotive.MovementCurve.keys.Max(new Func<Keyframe, float>(Carriage.Class2605.class2605_0.method_0)) + this.Shift;
			float num2 = 0f;
			Vector3 vector = this.Spline.GetPointForHomogeneousMovement(0f, num, this.Precision, ref num2);
			Debug.Log(string.Format("{0} x:{1}, y:{2}, z:{3} ::: {4}", new object[]
			{
				base.gameObject.name,
				vector.x,
				vector.y,
				vector.z,
				num
			}));
			vector = this.LinearInterpolator.GetPosition(vector, num);
			Quaternion rotation = base.RotationAtDistance(num);
			Vector3 position = vector - rotation * this._contactPoint;
			base.transform.SetPositionAndRotation(position, rotation);
		}

		// Token: 0x0400A6BA RID: 42682
		[SerializeField]
		private float _suspensionStiffness = 3f;

		// Token: 0x0400A6BB RID: 42683
		[SerializeField]
		private Vector2 _suspension = new Vector2(-0.1f, 0.2f);

		// Token: 0x0400A6BC RID: 42684
		[SerializeField]
		private float _shiftDelta;

		// Token: 0x0400A6BD RID: 42685
		public Carriage.CarriageMoveType carriageMoveType;

		// Token: 0x0400A6BE RID: 42686
		public Locomotive Locomotive;

		// Token: 0x0400A6BF RID: 42687
		public Vector3 LocomotivePivot;

		// Token: 0x0400A6C0 RID: 42688
		public Vector3 LocalPivot;

		// Token: 0x0400A6C1 RID: 42689
		[Header("Trailer shift and jitter")]
		[Tooltip("Смещение вагона относительно локомотива")]
		public float Shift;

		// Token: 0x0400A6C2 RID: 42690
		[Tooltip("Диапозон тряски вагона назад/вперед")]
		public Vector3 ShiftRange = new Vector3(-0.15f, 0.15f, 0f);

		// Token: 0x0400A6C3 RID: 42691
		[Tooltip("Объект в направлении которого вагон смотрит (локомотив или след. вагон)")]
		public Transform RotationTarget;

		// Token: 0x0400A6C4 RID: 42692
		[Tooltip("Смещение вагона, использовать чтобы выровнять его (менять крайне аккуратно)")]
		public Vector3 CarriagePosOffset;

		// Token: 0x0400A6C5 RID: 42693
		private Transform transform_0;

		// Token: 0x0400A6C6 RID: 42694
		private float float_0;

		// Token: 0x0400A6C7 RID: 42695
		private Vector2 vector2_0;

		// Token: 0x0400A6C8 RID: 42696
		private float float_1;

		// Token: 0x0400A6C9 RID: 42697
		private bool bool_0;

		// Token: 0x0400A6CA RID: 42698
		private float float_2;

		// Token: 0x020032E0 RID: 13024
		public enum CarriageMoveType
		{
			// Token: 0x04011077 RID: 69751
			LegacyBySelfRoute,
			// Token: 0x04011078 RID: 69752
			BasedOnLocomotivePos
		}

		// Token: 0x020032E1 RID: 13025
		[CompilerGenerated]
		[Serializable]
		public class Class2605
		{
			// Token: 0x0601463A RID: 83514 RVA: 0x002558A0 File Offset: 0x00253AA0
			public float method_0(Keyframe x)
			{
				return x.value;
			}

			// Token: 0x04011079 RID: 69753
			public static readonly Carriage.Class2605 class2605_0 = new Carriage.Class2605();

			// Token: 0x0401107A RID: 69754
			public static Func<Keyframe, float> func_0;
		}
	}
}
