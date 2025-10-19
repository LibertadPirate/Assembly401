using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using CW2.Animations;
using UnityEngine;

namespace EFT.Animations
{
	// Token: 0x020016CF RID: 5839
	[Serializable]
	public class BreathEffector : IEffector
	{
		// Token: 0x17001D42 RID: 7490
		// (get) Token: 0x0600B786 RID: 46982 RVA: 0x001F0B43 File Offset: 0x001EED43
		// (set) Token: 0x0600B787 RID: 46983 RVA: 0x001F0B4B File Offset: 0x001EED4B
		public float Overweight { get; set; }

		// Token: 0x0600B788 RID: 46984 RVA: 0x00523EDC File Offset: 0x005220DC
		public void Initialize(PlayerSpring playerSpring)
		{
			this.Processors = this.Curves.Select(new Func<AnimVal, GClass2793>(BreathEffector.Class2151.class2151_0.method_0)).ToArray<GClass2793>();
			this.HandsRotationSpring = playerSpring.HandsRotation;
			this.Hardness.Target = 0.1f;
			GClass2793[] processors = this.Processors;
			for (int i = 0; i < processors.Length; i++)
			{
				processors[i].Initialize(playerSpring.CameraRotation, playerSpring.HandsPosition, playerSpring.HandsRotation, this.BreathIntensity, this.BreathFrequency, true);
			}
			this.OxygenLevel = (Singleton<BackendConfigSettingsClass>.Instance.Stamina.StaminaExhaustionRocksCamera ? new GClass848<float>(new Func<float>(this.method_0)) : new GClass848<float>(new Func<float>(this.method_1)));
			this.StaminaLevel = (Singleton<BackendConfigSettingsClass>.Instance.Stamina.StaminaExhaustionCausesJiggle ? new GClass848<float>(new Func<float>(this.method_2)) : new GClass848<float>(new Func<float>(this.method_3)));
		}

		// Token: 0x0600B789 RID: 46985 RVA: 0x001F0B54 File Offset: 0x001EED54
		public void SetShotEffector(ShotEffector effector)
		{
			this.ShotEffector = effector;
		}

		// Token: 0x0600B78A RID: 46986 RVA: 0x00523FEC File Offset: 0x005221EC
		public void OnShot()
		{
			if (!this.IsAiming && !this.IsInMounting)
			{
				float num = this.AmplitudeGain.Value;
				num += Mathf.Max(0f, this.AmplitudeGainPerShot - 0.2f * (Mathf.Sqrt(num) - 1f));
				this.AmplitudeGain.ChangeValue(num, this.Delay);
				this.Hardness.ChangeValue(this._shotHardness, 0f);
				this.HipXRandom.Amplitude = Mathf.Clamp(this._baseHipRandomAmplitudes.x + num, 0f, 3f);
				this.HipZRandom.Amplitude = Mathf.Clamp(this._baseHipRandomAmplitudes.y + num, 0f, 3f);
				this.HipXRandom.Hardness = (this.HipZRandom.Hardness = this._shotHardness);
				float value = this.HipXRandom.GetValue(UnityEngine.Random.Range(this._randomBetween.x, this._randomBetween.y));
				float value2 = this.HipZRandom.GetValue(UnityEngine.Random.Range(this._randomBetween.x, this._randomBetween.y));
				this.ShotEffector.CurrentRecoilEffect.HandRotationRecoilEffect.Offset = new Vector3(Mathf.Min(this.ShotEffector.CurrentRecoilEffect.HandRotationRecoilEffect.Offset.x, value), 0f, value2 / 2f) * (this.Intensity * this.HipPenalty);
				return;
			}
		}

		// Token: 0x0600B78B RID: 46987 RVA: 0x00524180 File Offset: 0x00522380
		public void Process(float deltaTime)
		{
			if (this.IsInMounting && this.StaminaLevel.Value > this.EnergyLowerLimit && !this.Fracture)
			{
				return;
			}
			float num = Mathf.Sqrt(this.AmplitudeGain.Value);
			this.HipXRandom.Amplitude = Mathf.Clamp(this._baseHipRandomAmplitudes.x + num, 0f, 3f);
			this.HipZRandom.Amplitude = Mathf.Clamp(this._baseHipRandomAmplitudes.y + num, 0f, 3f);
			this.HipXRandom.Hardness = (this.HipZRandom.Hardness = this.Hardness.Value);
			float num2 = this.IsInMounting ? (this.IsVerticalMounting ? this.MountingVerticalOutOfBreathMultiplier : (this.IsBipodUsed ? this.BipodOutOfBreathMultiplier : this.MountingHorizontalOutOfBreathMultiplier)) : 1f;
			float num3 = this.Intensity * num2;
			this.ShakeIntensity = 1f;
			bool flag = this.TremorOn || this.Fracture;
			float num4 = 1f;
			if (Time.time < this.StiffUntill)
			{
				float num5 = Mathf.Clamp(-this.StiffUntill + Time.time + 1f, flag ? 0.5f : 0.3f, 1f);
				this.BreathIntensity = num5 * num3;
				this.ShakeIntensity = num5;
				num4 = num5;
			}
			else if (this.Physical.HoldingBreath)
			{
				this.BreathIntensity = 0.15f;
				this.ShakeIntensity = 0.15f;
			}
			else
			{
				float t = this._lackOfOxygenStrength.Evaluate(this.OxygenLevel);
				float b = this.IsAiming ? 0.75f : 1f;
				this.BreathIntensity = Mathf.Clamp(Mathf.Lerp(4f, b, t), 1f, 1.5f) * num3;
				this.BreathFrequency = Mathf.Clamp(Mathf.Lerp(4f, 1f, t), 1f, 2.5f) * deltaTime;
				this.CameraSensetivity = Mathf.Lerp(2f, 0f, t) * num3;
			}
			GClass848<float> staminaLevel = this.StaminaLevel;
			this.YRandom.Amplitude = this.BreathParams.AmplitudeCurve.Evaluate(staminaLevel);
			float num6 = this.BreathParams.Delay.Evaluate(staminaLevel);
			this.XRandom.MinMaxDelay = (this.YRandom.MinMaxDelay = new Vector2(num6 / 2f, num6));
			this.YRandom.Hardness = this.BreathParams.Hardness.Evaluate(staminaLevel);
			float value = this.YRandom.GetValue(deltaTime);
			float value2 = this.XRandom.GetValue(deltaTime);
			this.HandsRotationSpring.AddAcceleration(new Vector3(Mathf.Max(0f, -value) * (1f - staminaLevel) * 2f, value, value2) * (this.ShakeIntensity * num3));
			Vector3 vector;
			if (flag)
			{
				float num7 = this.TremorOn ? deltaTime : (deltaTime / 2f);
				num7 *= num4;
				float num8 = this.TremorXRandom.GetValue(num7);
				float value3 = this.TremorYRandom.GetValue(num7);
				float value4 = this.TremorZRandom.GetValue(num7);
				if (this.Fracture && !this.IsAiming)
				{
					num8 += Mathf.Max(0f, value) * Mathf.Lerp(1f, 100f / this.EnergyFractureLimit, staminaLevel);
				}
				vector = new Vector3(num8, value3, value4) * num3;
			}
			else if (!this.IsAiming)
			{
				vector = new Vector3(this.HipXRandom.GetValue(deltaTime), 0f, this.HipZRandom.GetValue(deltaTime)) * (num3 * this.HipPenalty);
			}
			else
			{
				vector = Vector3.zero;
			}
			if (Vector3.SqrMagnitude(vector - this.ShotEffector.CurrentRecoilEffect.HandRotationRecoilEffect.Offset) > 0.01f)
			{
				this.ShotEffector.CurrentRecoilEffect.HandRotationRecoilEffect.Offset = Vector3.Lerp(this.ShotEffector.CurrentRecoilEffect.HandRotationRecoilEffect.Offset, vector, 0.1f);
			}
			else
			{
				this.ShotEffector.CurrentRecoilEffect.HandRotationRecoilEffect.Offset = vector;
			}
			this.Processors[0].ProcessRaw(this.BreathFrequency, this.BreathIntensity);
			this.Processors[1].ProcessRaw(this.BreathFrequency, this.BreathIntensity * this.CameraSensetivity);
		}

		// Token: 0x0600B78C RID: 46988 RVA: 0x001F0B5D File Offset: 0x001EED5D
		public void SetMounting(bool isMounted, bool isVertical)
		{
			this.IsInMounting = isMounted;
			this.IsVerticalMounting = isVertical;
		}

		// Token: 0x0600B78D RID: 46989 RVA: 0x001F0B6D File Offset: 0x001EED6D
		public void SetBipod(bool bipodUsed)
		{
			this.IsBipodUsed = bipodUsed;
		}

		// Token: 0x0600B78E RID: 46990 RVA: 0x001F0B76 File Offset: 0x001EED76
		public string DebugOutput()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600B790 RID: 46992 RVA: 0x001F0B7D File Offset: 0x001EED7D
		[CompilerGenerated]
		public float method_0()
		{
			return Mathf.Min(this.Physical.Oxygen.NormalValue, this.Physical.Stamina.NormalValue);
		}

		// Token: 0x0600B791 RID: 46993 RVA: 0x001F0BA4 File Offset: 0x001EEDA4
		[CompilerGenerated]
		public float method_1()
		{
			return this.Physical.Oxygen.NormalValue;
		}

		// Token: 0x0600B792 RID: 46994 RVA: 0x00524724 File Offset: 0x00522924
		[CompilerGenerated]
		public float method_2()
		{
			return Mathf.Clamp(Mathf.Min(this.Physical.HandsStamina.NormalValue, this.Physical.Stamina.NormalValue), this.EnergyLowerLimit, this.Fracture ? this.EnergyFractureLimit : 1f);
		}

		// Token: 0x0600B793 RID: 46995 RVA: 0x001F0BB6 File Offset: 0x001EEDB6
		[CompilerGenerated]
		public float method_3()
		{
			return Mathf.Clamp(this.Physical.HandsStamina.NormalValue, this.EnergyLowerLimit, this.Fracture ? this.EnergyFractureLimit : 1f);
		}

		// Token: 0x040092F0 RID: 37616
		public BasePhysicalClass Physical;

		// Token: 0x040092F1 RID: 37617
		public bool IsAiming;

		// Token: 0x040092F2 RID: 37618
		[NonSerialized]
		public Spring HandsRotationSpring;

		// Token: 0x040092F3 RID: 37619
		[NonSerialized]
		public ShotEffector ShotEffector;

		// Token: 0x040092F4 RID: 37620
		public float Intensity = 1f;

		// Token: 0x040092F5 RID: 37621
		[Header("Smooth Random")]
		[NonSerialized]
		public float ShakeIntensity = 1f;

		// Token: 0x040092F6 RID: 37622
		public SmoothRandom XRandom;

		// Token: 0x040092F7 RID: 37623
		public SmoothRandom YRandom;

		// Token: 0x040092F8 RID: 37624
		[NonSerialized]
		public float BreathIntensity = 1f;

		// Token: 0x040092F9 RID: 37625
		[NonSerialized]
		public float BreathFrequency = 1f;

		// Token: 0x040092FA RID: 37626
		[Header("Tremor")]
		public SmoothRandom TremorXRandom;

		// Token: 0x040092FB RID: 37627
		public SmoothRandom TremorYRandom;

		// Token: 0x040092FC RID: 37628
		public SmoothRandom TremorZRandom;

		// Token: 0x040092FD RID: 37629
		[Header("Hip Wiggle")]
		public SmoothRandom HipXRandom;

		// Token: 0x040092FE RID: 37630
		public SmoothRandom HipZRandom;

		// Token: 0x040092FF RID: 37631
		public float HipPenalty = 1f;

		// Token: 0x04009300 RID: 37632
		public AnimVal[] Curves;

		// Token: 0x04009301 RID: 37633
		[NonSerialized]
		public GClass2793[] Processors;

		// Token: 0x04009302 RID: 37634
		public BreathParameters BreathParams;

		// Token: 0x04009303 RID: 37635
		public bool TremorOn = true;

		// Token: 0x04009304 RID: 37636
		public bool Fracture;

		// Token: 0x04009305 RID: 37637
		[NonSerialized]
		public float CameraSensetivity = 1f;

		// Token: 0x04009306 RID: 37638
		public float StiffUntill;

		// Token: 0x04009307 RID: 37639
		public float EnergyLowerLimit = 0.05f;

		// Token: 0x04009308 RID: 37640
		public float EnergyFractureLimit = 0.3f;

		// Token: 0x04009309 RID: 37641
		public float AmplitudeGainPerShot = 0.2f;

		// Token: 0x0400930A RID: 37642
		public float Delay = 1f;

		// Token: 0x0400930B RID: 37643
		[Header("Mounting")]
		public float MountingVerticalOutOfBreathMultiplier = 0.8f;

		// Token: 0x0400930C RID: 37644
		public float MountingHorizontalOutOfBreathMultiplier = 0.4f;

		// Token: 0x0400930D RID: 37645
		public float BipodOutOfBreathMultiplier = 0.1f;

		// Token: 0x0400930E RID: 37646
		public bool IsInMounting;

		// Token: 0x0400930F RID: 37647
		public bool IsVerticalMounting;

		// Token: 0x04009310 RID: 37648
		public bool IsBipodUsed;

		// Token: 0x04009311 RID: 37649
		public Player.BetterValueBlender AmplitudeGain = new Player.BetterValueBlender
		{
			Target = 0f,
			Speed = 0.1f
		};

		// Token: 0x04009312 RID: 37650
		public Player.BetterValueBlender Hardness = new Player.BetterValueBlender();

		// Token: 0x04009313 RID: 37651
		[SerializeField]
		public Vector2 _baseHipRandomAmplitudes = new Vector2(1.1f, 1.2f);

		// Token: 0x04009314 RID: 37652
		[SerializeField]
		public Vector2 _randomBetween;

		// Token: 0x04009315 RID: 37653
		[SerializeField]
		public float _shotHardness = 0.15f;

		// Token: 0x04009316 RID: 37654
		[SerializeField]
		public AnimationCurve _lackOfOxygenStrength;

		// Token: 0x04009318 RID: 37656
		public GClass848<float> OxygenLevel;

		// Token: 0x04009319 RID: 37657
		public GClass848<float> StaminaLevel;

		// Token: 0x0400931A RID: 37658
		public bool TestBreath;

		// Token: 0x02002F37 RID: 12087
		[CompilerGenerated]
		[Serializable]
		public class Class2151
		{
			// Token: 0x0601386E RID: 79982 RVA: 0x0024C029 File Offset: 0x0024A229
			public GClass2793 method_0(AnimVal val)
			{
				return new GClass2793(val);
			}

			// Token: 0x040104B1 RID: 66737
			public static readonly BreathEffector.Class2151 class2151_0 = new BreathEffector.Class2151();

			// Token: 0x040104B2 RID: 66738
			public static Func<AnimVal, GClass2793> func_0;
		}
	}
}
