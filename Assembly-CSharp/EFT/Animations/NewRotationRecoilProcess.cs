using System;
using UnityEngine;

namespace EFT.Animations
{
	// Token: 0x020016D2 RID: 5842
	[Serializable]
	public class NewRotationRecoilProcess : RotationRecoilProcessBase
	{
		// Token: 0x0600B7A3 RID: 47011 RVA: 0x00524BB0 File Offset: 0x00522DB0
		public override void CalculateRecoil(float deltaTime)
		{
			if (this.NeedUpdate)
			{
				this.Velocity += this.ForceAccumulatorLimitless * this.Intensity;
				this.ForceAccumulatorLimitless = Vector3.zero;
				this.CurveTime = Mathf.Min(this.Current.sqrMagnitude, this.CurveTime);
				if (this.StableOn)
				{
					float d = UnityEngine.Random.Range(this.NextStablePointDistanceRange.x, this.NextStablePointDistanceRange.y);
					this.NextCurrent = this.StableCurrent + this.Velocity * d;
					this.NextCurrentDirection = this.NextCurrent - this.Current;
					if (Vector3.Distance(this.Current, this.NextCurrent) > this.ToNextStablePointDistanceLimit)
					{
						this.NextCurrentDirection *= this.ToNextStablePointDistanceLimit;
						this.NextCurrent = this.Current + this.NextCurrentDirection;
					}
				}
			}
			if (!this.AutoFireOn)
			{
				this.AutoFireSpeed = this.ReturnSpeed * this.ReturnSpeedCurve.Evaluate(this.CurveTime);
				if (this.MountedMode)
				{
					this.AutoFireSpeed *= (this.BipodMode ? this.BipodReturnHandSpeedMultiplier : this.MountingReturnHandSpeedMultiplier);
				}
			}
			if (this.NeedUpdate && this.AutoFireOn && !this.StableOn)
			{
				this.AutoFireSpeed *= this.MultiplayerByShotIndex;
			}
			this.CurveTime += deltaTime;
			this.Velocity *= this.Damping;
			if (!this.StableOn)
			{
				this.Velocity -= this.Current * this.AutoFireSpeed;
				this.Current += this.Velocity;
			}
			else if (this.StableOn)
			{
				Vector3 current = this.Current;
				Vector3 a = this.NextCurrent - current;
				Vector3 current2 = current + a * this.ToNextCurrentSpeed;
				this.Current = current2;
			}
			this.method_0(deltaTime);
			if (!this.AutoFireOn)
			{
				float num = Math.Abs(Mathf.Clamp(this.Current.x, this.AfterOffsetCalculateCurrentX, -0.01f) / this.AfterOffsetCalculateCurrentX);
				if (this.AfterOffsetCalculateCurrentX != 0f)
				{
					this.ToOffsetPosSpeed = 1f - num;
					this.ToOffsetPosSpeed = Mathf.Clamp(this.ToOffsetPosSpeed, 0.01f, 1f) * 0.01f;
					this.Current = this.method_2();
				}
			}
			this.PreviousCurrent = this.Current;
			if (this.NeedUpdate)
			{
				this.NeedUpdate = false;
			}
		}

		// Token: 0x0600B7A4 RID: 47012 RVA: 0x00524E68 File Offset: 0x00523068
		public void method_0(float deltaTime)
		{
			float num = (this.ReturnTrajectorySide == NewRotationRecoilProcess.ReturnTrajectorySideType.Right) ? 1f : -1f;
			if (this.Current.x < this.PreviousCurrent.x && this.ReturnTrajectoryOn)
			{
				this.method_3();
				this.method_1();
				return;
			}
			if (!this.AutoFireOn && this.ReturnTrajectoryOn)
			{
				this.RecoilOffsetImpulse *= this.ReturnTrajectoryDumping;
				if (this.RecoilOffsetImpulse < 0.001f)
				{
					if (this.ResetAfterShot)
					{
						this.Reset();
						return;
					}
					this.ReturnTrajectoryOn = false;
					return;
				}
				else
				{
					this.Velocity.z = this.Velocity.z + this.RecoilOffsetImpulse * num;
				}
			}
		}

		// Token: 0x0600B7A5 RID: 47013 RVA: 0x00524F18 File Offset: 0x00523118
		public void method_1()
		{
			this.RecoilOffsetImpulse = Mathf.Abs(this.Current.x * this.ReturnSpeed) * this.RecoilReturnTrajectoryOffset;
			if (this.MountedMode)
			{
				this.RecoilOffsetImpulse *= this.MountingReturnHandSpeedMultiplier;
			}
			if (this.Current.z > 0f)
			{
				this.ReturnTrajectorySide = NewRotationRecoilProcess.ReturnTrajectorySideType.Right;
				return;
			}
			if (this.Current.z < 0f)
			{
				this.ReturnTrajectorySide = NewRotationRecoilProcess.ReturnTrajectorySideType.Left;
				return;
			}
			if (UnityEngine.Random.Range(-1f, 1f) >= 0f)
			{
				this.ReturnTrajectorySide = NewRotationRecoilProcess.ReturnTrajectorySideType.Right;
				return;
			}
			this.ReturnTrajectorySide = NewRotationRecoilProcess.ReturnTrajectorySideType.Left;
		}

		// Token: 0x0600B7A6 RID: 47014 RVA: 0x00524FC0 File Offset: 0x005231C0
		public override void AddAccelerationLimitless(int comp, float val)
		{
			val *= this.CategoryIntensityMultiplier;
			if (this.MountedMode)
			{
				val *= (this.VerticalMount ? this.MountVerticalRecoilMultiplier : (this.BipodMode ? this.BipodRecoilMultiplier : this.MountHorizontalRecoilMultiplier));
			}
			val *= this.MultiplayerByShotIndex;
			this.ReturnTrajectoryOn = true;
			if (this.StableOn)
			{
				this.Velocity = Vector3.zero;
			}
			ref Vector3 ptr = ref this.ForceAccumulatorLimitless;
			ptr[comp] += val;
			this.NeedUpdate = true;
		}

		// Token: 0x0600B7A7 RID: 47015 RVA: 0x001F0CBB File Offset: 0x001EEEBB
		public void SetStableMode(bool enable)
		{
			if (enable)
			{
				if (!this.StableOn)
				{
					this.StableOn = true;
					this.StableCurrent = this.Current;
					return;
				}
			}
			else if (this.StableOn)
			{
				this.CurrentAngleAdd = 0f;
				this.StableOn = false;
			}
		}

		// Token: 0x0600B7A8 RID: 47016 RVA: 0x001F0CF6 File Offset: 0x001EEEF6
		public void SetAutoFireMode(bool enable)
		{
			if (enable)
			{
				if (!this.AutoFireOn)
				{
					this.AutoFireOn = true;
					return;
				}
			}
			else if (this.AutoFireOn)
			{
				this.CurveTime = Mathf.Min(this.Current.sqrMagnitude, this.CurveTime);
				this.AutoFireOn = false;
			}
		}

		// Token: 0x0600B7A9 RID: 47017 RVA: 0x001F0D36 File Offset: 0x001EEF36
		public void SetMountedMode(bool enable, bool isVerticalMounting)
		{
			this.MountedMode = enable;
			this.VerticalMount = isVerticalMounting;
		}

		// Token: 0x0600B7AA RID: 47018 RVA: 0x001F0D46 File Offset: 0x001EEF46
		public void SetBipodMode(bool enable)
		{
			this.BipodMode = enable;
		}

		// Token: 0x0600B7AB RID: 47019 RVA: 0x00525054 File Offset: 0x00523254
		public Vector3 method_2()
		{
			Vector3 vector = new Vector3(this.AfterRecoilDefaultPosition.x, this.Current.y, this.AfterRecoilDefaultPosition.y);
			float z = Mathf.Lerp(this.Current.z, vector.z, this.ToOffsetPosSpeed);
			float x = Mathf.Lerp(this.Current.x, vector.x, this.ToOffsetPosSpeed);
			vector.z = z;
			vector.x = x;
			return vector;
		}

		// Token: 0x0600B7AC RID: 47020 RVA: 0x005250D4 File Offset: 0x005232D4
		public void method_3()
		{
			float y = 0f;
			if (this.ReturnTrajectorySide == NewRotationRecoilProcess.ReturnTrajectorySideType.Right)
			{
				y = UnityEngine.Random.Range(this.Current.z, this.AfterRecoilOffsetHorizontalRange.y);
			}
			else if (this.ReturnTrajectorySide == NewRotationRecoilProcess.ReturnTrajectorySideType.Left)
			{
				y = UnityEngine.Random.Range(this.AfterRecoilOffsetHorizontalRange.x, this.Current.z);
			}
			float x = UnityEngine.Random.Range(this.AfterRecoilOffsetVerticalRange.x, this.AfterRecoilOffsetVerticalRange.y);
			this.AfterRecoilDefaultPosition = new Vector2(x, y);
			this.AfterOffsetCalculateCurrentX = this.Current.x;
		}

		// Token: 0x0600B7AD RID: 47021 RVA: 0x0052516C File Offset: 0x0052336C
		public void Reset()
		{
			this.Current = Vector3.zero;
			this.Velocity = Vector3.zero;
			this.Offset = Vector3.zero;
			this.ForceAccumulatorLimitless = Vector3.zero;
			this.PreviousCurrent = Vector3.zero;
			this.AfterRecoilDefaultPosition = Vector2.zero;
			this.StableCurrent = Vector3.zero;
			this.NextCurrent = Vector3.zero;
			this.NextCurrentDirection = Vector3.zero;
			this.RecoilOffsetImpulse = 0.01f;
			this.AfterOffsetCalculateCurrentX = 0.01f;
			this.CurveTime = 0f;
			this.AutoFireSpeed = 0f;
			this.ToOffsetPosSpeed = 0f;
			this.ReturnTrajectoryOn = false;
		}

		// Token: 0x0400933D RID: 37693
		[Tooltip("Диапазон вертикального смещения ствола в состоянии покоя после отдачи, прилетает с бэка")]
		public Vector2 AfterRecoilOffsetVerticalRange = new Vector2(-10f, 10f);

		// Token: 0x0400933E RID: 37694
		[Tooltip("Диапазон горизонтального смещения ствола в состоянии покоя после отдачи, прилетает с бэка")]
		public Vector2 AfterRecoilOffsetHorizontalRange = new Vector2(-10f, 10f);

		// Token: 0x0400933F RID: 37695
		[Tooltip("Диапазон допустимых значений для добавляемого во время стабилизации к основному углу разброса, прилетает с бэка")]
		public Vector2 ProgressRecoilAngleOnStable = new Vector3(2f, 30f);

		// Token: 0x04009340 RID: 37696
		[Tooltip("Диапазон вертикального смещения ствола в состоянии покоя после отдачи")]
		public float ToNextStablePointDistanceLimit = 0.95f;

		// Token: 0x04009341 RID: 37697
		[Tooltip("Диапазон рандомной дистанции следующией точки отдачи по расчитанному направлению из точки стабилизации")]
		public Vector2 NextStablePointDistanceRange = new Vector2(0.1f, 8f);

		// Token: 0x04009342 RID: 37698
		[Tooltip("Сила с которой ствол будет отклоняться в сторону во время расчет траектории возврата оружия, прилетает с бэка")]
		public float RecoilReturnTrajectoryOffset = 0.01f;

		// Token: 0x04009343 RID: 37699
		[Tooltip("Величина, добавляемая к общему углу разброса отдачи за каждый выстрел во время стабилизации огня, прилетает с бэка")]
		public float StableAngleIncreaseStep = 2.5f;

		// Token: 0x04009344 RID: 37700
		[Tooltip("Величина затухания импульса силы смещения траектории возвращения ствола, прилетает с бэка")]
		public float ReturnTrajectoryDumping = 0.1f;

		// Token: 0x04009345 RID: 37701
		[Tooltip("Множитель силы вращения ствола для категории оружия, прилетает с бэка")]
		public float CategoryIntensityMultiplier = 0.5f;

		// Token: 0x04009346 RID: 37702
		[Tooltip("Скорость смещения ствола к следующей точке потенциального выстрела во время стабилизации огня")]
		public float ToNextCurrentSpeed = 0.2f;

		// Token: 0x04009347 RID: 37703
		[Tooltip("Дополнительный модификатор отдачи, работающий при вертикальном упоре оружия")]
		public float MountVerticalRecoilMultiplier = 0.75f;

		// Token: 0x04009348 RID: 37704
		[Tooltip("Дополнительный модификатор отдачи, работающий при горизонтальном упоре оружия")]
		public float MountHorizontalRecoilMultiplier = 0.6f;

		// Token: 0x04009349 RID: 37705
		[Tooltip("Дополнительный модификатор cкорости возврата к исходному положению, работающий при упоре оружия")]
		public float MountingReturnHandSpeedMultiplier = 1f;

		// Token: 0x0400934A RID: 37706
		[Tooltip("Дополнительный модификатор отдачи, работающий при упоре оружия на сошки")]
		public float BipodRecoilMultiplier = 0.2f;

		// Token: 0x0400934B RID: 37707
		[Tooltip("Дополнительный модификатор cкорости возврата к исходному положению, работающий при упоре оружия на сошки")]
		public float BipodReturnHandSpeedMultiplier = 1f;

		// Token: 0x0400934C RID: 37708
		[Tooltip("Параметр указывающий на сброс данных отдачи после выстрела в дефолтное состояние")]
		public bool ResetAfterShot;

		// Token: 0x0400934D RID: 37709
		[Tooltip("Множитель скорости возврата вращения ствола в зависимости от времени автоматического огня")]
		public AnimationCurve ReturnSpeedCurve;

		// Token: 0x0400934E RID: 37710
		[HideInInspector]
		public bool AutoFireOn;

		// Token: 0x0400934F RID: 37711
		[HideInInspector]
		public float MultiplayerByShotIndex = 1f;

		// Token: 0x04009350 RID: 37712
		[HideInInspector]
		public float CurrentAngleAdd;

		// Token: 0x04009351 RID: 37713
		[NonSerialized]
		public Vector3 PreviousCurrent;

		// Token: 0x04009352 RID: 37714
		[NonSerialized]
		public Vector2 AfterRecoilDefaultPosition;

		// Token: 0x04009353 RID: 37715
		[NonSerialized]
		public Vector3 StableCurrent = Vector3.zero;

		// Token: 0x04009354 RID: 37716
		[NonSerialized]
		public Vector3 NextCurrent = Vector3.zero;

		// Token: 0x04009355 RID: 37717
		[NonSerialized]
		public Vector3 NextCurrentDirection = Vector3.zero;

		// Token: 0x04009356 RID: 37718
		[NonSerialized]
		public float CurveTime;

		// Token: 0x04009357 RID: 37719
		[NonSerialized]
		public float AutoFireSpeed;

		// Token: 0x04009358 RID: 37720
		[NonSerialized]
		public float ToOffsetPosSpeed;

		// Token: 0x04009359 RID: 37721
		[NonSerialized]
		public float RecoilOffsetImpulse = 0.01f;

		// Token: 0x0400935A RID: 37722
		[NonSerialized]
		public float AfterOffsetCalculateCurrentX = 0.01f;

		// Token: 0x0400935B RID: 37723
		[NonSerialized]
		public bool ReturnTrajectoryOn;

		// Token: 0x0400935C RID: 37724
		[NonSerialized]
		public bool MountedMode;

		// Token: 0x0400935D RID: 37725
		[NonSerialized]
		public bool VerticalMount;

		// Token: 0x0400935E RID: 37726
		[NonSerialized]
		public bool BipodMode;

		// Token: 0x0400935F RID: 37727
		[NonSerialized]
		public NewRotationRecoilProcess.ReturnTrajectorySideType ReturnTrajectorySide = NewRotationRecoilProcess.ReturnTrajectorySideType.None;

		// Token: 0x02002F39 RID: 12089
		public enum ReturnTrajectorySideType
		{
			// Token: 0x040104B6 RID: 66742
			Left,
			// Token: 0x040104B7 RID: 66743
			Right,
			// Token: 0x040104B8 RID: 66744
			None
		}
	}
}
