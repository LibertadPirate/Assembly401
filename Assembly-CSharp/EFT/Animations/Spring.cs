using System;
using UnityEngine;

namespace EFT.Animations
{
	// Token: 0x020016E2 RID: 5858
	[Serializable]
	public class Spring
	{
		// Token: 0x0600B87C RID: 47228 RVA: 0x0052A6A0 File Offset: 0x005288A0
		public virtual void FixedUpdate(float dt, int nFixedFrames = 1)
		{
			if (this._update)
			{
				this.Velocity += (GClass1043.Limit(this.ForceAccumulator, this.AccelerationMax) + this.ForceAccumulatorLimitless) * this.InputIntensity;
				this.ForceAccumulator = Vector3.zero;
				this.ForceAccumulatorLimitless = Vector3.zero;
				this._update = false;
				this.CurveTime = 0f;
			}
			this.Velocity -= (this.Current - this.Zero) * this.ReturnSpeed;
			this.Velocity *= this.Damping;
			this.Current += this.Velocity;
		}

		// Token: 0x0600B87D RID: 47229 RVA: 0x001F1690 File Offset: 0x001EF890
		public void Reset()
		{
			this.Current = Vector3.zero;
		}

		// Token: 0x0600B87E RID: 47230 RVA: 0x001F169D File Offset: 0x001EF89D
		public Vector3 Get()
		{
			return this.Zero + this.Current;
		}

		// Token: 0x0600B87F RID: 47231 RVA: 0x001F16B0 File Offset: 0x001EF8B0
		public Vector3 GetRelative()
		{
			return this.Current;
		}

		// Token: 0x0600B880 RID: 47232 RVA: 0x0052A770 File Offset: 0x00528970
		public Vector3 GetWithRedirection()
		{
			Vector3 vector = this.Get();
			return new Vector3(vector[(int)this.X], vector[(int)this.Y], vector[(int)this.Z]);
		}

		// Token: 0x0600B881 RID: 47233 RVA: 0x0052A7B0 File Offset: 0x005289B0
		public Vector3 method_0(Vector3 vec)
		{
			if (this.CurveLimitX == null || this.Refrash)
			{
				this.Refrash = false;
				this.CurveLimitX = Spring.smethod_0(this.Min.x, this.Max.x, this.Softness);
				this.CurveLimitY = Spring.smethod_0(this.Min.y, this.Max.y, this.Softness);
				this.CurveLimitZ = Spring.smethod_0(this.Min.z, this.Max.z, this.Softness);
			}
			vec.x = this.CurveLimitX.Evaluate(vec.x);
			vec.y = this.CurveLimitY.Evaluate(vec.y);
			vec.z = this.CurveLimitZ.Evaluate(vec.z);
			return vec;
		}

		// Token: 0x0600B882 RID: 47234 RVA: 0x0052A894 File Offset: 0x00528A94
		public static AnimationCurve smethod_0(float min, float max, float softness = 1f)
		{
			float num = 2f / softness;
			return new AnimationCurve(new Keyframe[]
			{
				new Keyframe(min * softness, min, 0f, 0f),
				new Keyframe(0f, 0f, num, num),
				new Keyframe(max * softness, max, 0f, 0f)
			})
			{
				postWrapMode = WrapMode.Once,
				preWrapMode = WrapMode.Once
			};
		}

		// Token: 0x0600B883 RID: 47235 RVA: 0x0052A910 File Offset: 0x00528B10
		public void AddAcceleration(int comp, float val)
		{
			ref Vector3 ptr = ref this.ForceAccumulator;
			ptr[comp] += val;
			this._update = true;
		}

		// Token: 0x0600B884 RID: 47236 RVA: 0x001F16B8 File Offset: 0x001EF8B8
		public void AddZero()
		{
			this._update = true;
		}

		// Token: 0x0600B885 RID: 47237 RVA: 0x001F16C1 File Offset: 0x001EF8C1
		public void AddAcceleration(Vector3 acceleration)
		{
			this.ForceAccumulator += acceleration;
			this._update = true;
		}

		// Token: 0x0600B886 RID: 47238 RVA: 0x0052A940 File Offset: 0x00528B40
		public void AddAccelerationLimitless(int comp, float val)
		{
			ref Vector3 ptr = ref this.ForceAccumulatorLimitless;
			ptr[comp] += val;
			this._update = true;
		}

		// Token: 0x0600B887 RID: 47239 RVA: 0x001F16DC File Offset: 0x001EF8DC
		public void AddAccelerationLimitless(Vector3 acceleration)
		{
			this.ForceAccumulatorLimitless += acceleration;
			this._update = true;
		}

		// Token: 0x04009454 RID: 37972
		public Vector3 Zero;

		// Token: 0x04009455 RID: 37973
		public float InputIntensity = 1f;

		// Token: 0x04009456 RID: 37974
		public float ReturnSpeed = 0.1f;

		// Token: 0x04009457 RID: 37975
		public float Damping = 0.5f;

		// Token: 0x04009458 RID: 37976
		public Vector3 Min = -Vector3.one * 180f;

		// Token: 0x04009459 RID: 37977
		public Vector3 Max = Vector3.one * 180f;

		// Token: 0x0400945A RID: 37978
		public float AccelerationMax = 10f;

		// Token: 0x0400945B RID: 37979
		[NonSerialized]
		public AnimationCurve CurveLimitX;

		// Token: 0x0400945C RID: 37980
		[NonSerialized]
		public AnimationCurve CurveLimitY;

		// Token: 0x0400945D RID: 37981
		[NonSerialized]
		public AnimationCurve CurveLimitZ;

		// Token: 0x0400945E RID: 37982
		[NonSerialized]
		public float CurveTime;

		// Token: 0x0400945F RID: 37983
		public bool Refrash;

		// Token: 0x04009460 RID: 37984
		public float Softness = 4f;

		// Token: 0x04009461 RID: 37985
		public Spring.VecComponent X;

		// Token: 0x04009462 RID: 37986
		public Spring.VecComponent Y = Spring.VecComponent.Y;

		// Token: 0x04009463 RID: 37987
		public Spring.VecComponent Z = Spring.VecComponent.Z;

		// Token: 0x04009464 RID: 37988
		public Vector3 Velocity;

		// Token: 0x04009465 RID: 37989
		public Vector3 Current;

		// Token: 0x04009466 RID: 37990
		[NonSerialized]
		public Vector3 ForceAccumulator;

		// Token: 0x04009467 RID: 37991
		[NonSerialized]
		public Vector3 ForceAccumulatorLimitless;

		// Token: 0x04009468 RID: 37992
		public bool _update;

		// Token: 0x02002F43 RID: 12099
		public enum VecComponent
		{
			// Token: 0x040104E4 RID: 66788
			X,
			// Token: 0x040104E5 RID: 66789
			Y,
			// Token: 0x040104E6 RID: 66790
			Z
		}
	}
}
