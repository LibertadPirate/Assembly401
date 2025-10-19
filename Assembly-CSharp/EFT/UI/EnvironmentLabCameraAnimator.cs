using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DE5 RID: 7653
	public class EnvironmentLabCameraAnimator : MonoBehaviour
	{
		// Token: 0x0600EA6F RID: 60015 RVA: 0x005B9C90 File Offset: 0x005B7E90
		public void OnEnable()
		{
			this.vector3_0 = this._horizontalJoint.localRotation.eulerAngles;
			this.stopwatch_0 = Stopwatch.StartNew();
		}

		// Token: 0x0600EA70 RID: 60016 RVA: 0x00214993 File Offset: 0x00212B93
		public void Update()
		{
			this.method_3().HandleExceptions();
			this.method_2();
			this.method_1();
			this.method_0();
		}

		// Token: 0x0600EA71 RID: 60017 RVA: 0x002149B2 File Offset: 0x00212BB2
		public void method_0()
		{
			this._redLight.SetActive(Time.realtimeSinceStartup % (this._blinkInterval * 2f) < this._blinkInterval);
		}

		// Token: 0x0600EA72 RID: 60018 RVA: 0x005B9CC4 File Offset: 0x005B7EC4
		public void method_1()
		{
			float deltaTime = Time.deltaTime;
			float num = this.bool_0 ? this._autoDegreesPerSecond : this._followDegreesPerSecond;
			Vector3 vector = this._horizontalJoint.localRotation.eulerAngles.DeltaAngle(this.vector3_0 + this.vector3_1);
			float num2 = vector.magnitude / num;
			if (num2.Positive())
			{
				float num3 = (num2 < deltaTime) ? num2 : deltaTime;
				vector *= num3 / num2;
				this._horizontalJoint.localRotation *= Quaternion.Euler(vector);
			}
			else
			{
				this.bool_0 = false;
			}
			Vector3 vector2 = this._verticalJoint.localRotation.eulerAngles.DeltaAngle(this._steadyVerticalPosition + this.vector3_2);
			float num4 = vector2.magnitude / this._followDegreesPerSecond;
			if (num4.Positive())
			{
				float num5 = (num4 < deltaTime) ? num4 : deltaTime;
				vector2 *= num5 / num4;
				this._verticalJoint.localRotation *= Quaternion.Euler(vector2);
			}
			Vector3 vector3 = this.vector3_3 - this._lens.localPosition;
			float num6 = vector3.magnitude / this._lensSpeed;
			if (num6.Positive())
			{
				float num7 = (num6 < deltaTime) ? num6 : deltaTime;
				vector3 *= num7 / num6;
				this._lens.localPosition += vector3;
			}
		}

		// Token: 0x0600EA73 RID: 60019 RVA: 0x005B9E44 File Offset: 0x005B8044
		public void method_2()
		{
			if ((float)this.stopwatch_0.ElapsedMilliseconds < this.float_0)
			{
				return;
			}
			Vector3 vector = this.vector3_0;
			this.bool_0 = true;
			this.vector3_0 = ((vector.DeltaAngle(this._leftHorizontalPosition).magnitude > vector.DeltaAngle(this._rightHorizontalPosition).magnitude) ? this._leftHorizontalPosition : this._rightHorizontalPosition);
			float num = this.vector3_0.DeltaAngle(vector).magnitude / this._autoDegreesPerSecond;
			this.float_0 = (this._autoRotationRate.GetRandomValue() + num) * 1000f;
			this.stopwatch_0.Restart();
		}

		// Token: 0x0600EA74 RID: 60020 RVA: 0x005B9EF4 File Offset: 0x005B80F4
		public Task method_3()
		{
			EnvironmentLabCameraAnimator.Struct1035 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.environmentLabCameraAnimator_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EnvironmentLabCameraAnimator.Struct1035>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400B1FD RID: 45565
		[SerializeField]
		private Camera _camera;

		// Token: 0x0400B1FE RID: 45566
		[SerializeField]
		private Transform _horizontalJoint;

		// Token: 0x0400B1FF RID: 45567
		[SerializeField]
		private Transform _verticalJoint;

		// Token: 0x0400B200 RID: 45568
		[SerializeField]
		private Transform _lens;

		// Token: 0x0400B201 RID: 45569
		[SerializeField]
		private Vector3 _steadyVerticalPosition;

		// Token: 0x0400B202 RID: 45570
		[SerializeField]
		private float _autoDegreesPerSecond = 7f;

		// Token: 0x0400B203 RID: 45571
		[SerializeField]
		private EnvironmentLabCameraAnimator.RangeFloat _autoRotationRate = new EnvironmentLabCameraAnimator.RangeFloat(10f, 13f);

		// Token: 0x0400B204 RID: 45572
		[SerializeField]
		private Vector3 _leftHorizontalPosition;

		// Token: 0x0400B205 RID: 45573
		[SerializeField]
		private Vector3 _rightHorizontalPosition;

		// Token: 0x0400B206 RID: 45574
		[SerializeField]
		private float _followDegreesPerSecond = 14f;

		// Token: 0x0400B207 RID: 45575
		[SerializeField]
		private float _followDelay = 0.3f;

		// Token: 0x0400B208 RID: 45576
		[SerializeField]
		private Vector3 _horizontalFollowDelta;

		// Token: 0x0400B209 RID: 45577
		[SerializeField]
		private Vector3 _verticalFollowDelta;

		// Token: 0x0400B20A RID: 45578
		[SerializeField]
		private float _lensSpeed = 0.1f;

		// Token: 0x0400B20B RID: 45579
		[SerializeField]
		private Vector3 _lensClosePosition;

		// Token: 0x0400B20C RID: 45580
		[SerializeField]
		private Vector3 _lensFarPosition;

		// Token: 0x0400B20D RID: 45581
		[SerializeField]
		private float _blinkInterval = 1f;

		// Token: 0x0400B20E RID: 45582
		[SerializeField]
		private GameObject _redLight;

		// Token: 0x0400B20F RID: 45583
		private Stopwatch stopwatch_0;

		// Token: 0x0400B210 RID: 45584
		private float float_0;

		// Token: 0x0400B211 RID: 45585
		private Vector3 vector3_0;

		// Token: 0x0400B212 RID: 45586
		private Vector3 vector3_1;

		// Token: 0x0400B213 RID: 45587
		private Vector3 vector3_2;

		// Token: 0x0400B214 RID: 45588
		private Vector3 vector3_3;

		// Token: 0x0400B215 RID: 45589
		private bool bool_0;

		// Token: 0x02003450 RID: 13392
		[Serializable]
		public struct RangeFloat
		{
			// Token: 0x06014B44 RID: 84804 RVA: 0x00258AA6 File Offset: 0x00256CA6
			public RangeFloat(float minValue, float maxValue)
			{
				this.MinValue = minValue;
				this.MaxValue = maxValue;
			}

			// Token: 0x06014B45 RID: 84805 RVA: 0x00258AB6 File Offset: 0x00256CB6
			public float GetRandomValue()
			{
				return UnityEngine.Random.Range(this.MinValue, this.MaxValue);
			}

			// Token: 0x04011630 RID: 71216
			public float MinValue;

			// Token: 0x04011631 RID: 71217
			public float MaxValue;
		}
	}
}
