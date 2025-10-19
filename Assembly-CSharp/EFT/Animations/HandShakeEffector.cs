using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using CW2.Animations;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.Animations
{
	// Token: 0x020016D0 RID: 5840
	[Serializable]
	public class HandShakeEffector : IEffector
	{
		// Token: 0x17001D43 RID: 7491
		// (get) Token: 0x0600B794 RID: 46996 RVA: 0x001F0BE8 File Offset: 0x001EEDE8
		// (set) Token: 0x0600B795 RID: 46997 RVA: 0x001F0BF0 File Offset: 0x001EEDF0
		public Transform Transform { get; set; }

		// Token: 0x0600B796 RID: 46998 RVA: 0x00524778 File Offset: 0x00522978
		public void Initialize(PlayerSpring playerSpring)
		{
			this.DampingCoef = 1f;
			this.Transform = playerSpring.TrackingTransform;
			this.HandsRotationSpring = playerSpring.HandsRotation;
			this.RecoilRotationSpring = this.ShotEffector.CurrentRecoilEffect.HandRotationRecoilEffect;
			this.Processors = this._curves.Select(new Func<AnimVal, GClass2793>(HandShakeEffector.Class2152.class2152_0.method_0)).ToArray<GClass2793>();
			GClass2793[] processors = this.Processors;
			for (int i = 0; i < processors.Length; i++)
			{
				processors[i].Initialize(playerSpring.CameraRotation, playerSpring.HandsPosition, playerSpring.HandsRotation, this._curveIntensity, this._curveFrequency, true);
			}
			this.StaminaLevel = (Singleton<BackendConfigSettingsClass>.Instance.Stamina.StaminaExhaustionCausesJiggle ? new GClass848<float>(new Func<float>(this.method_0)) : new GClass848<float>(new Func<float>(this.method_1)));
		}

		// Token: 0x0600B797 RID: 46999 RVA: 0x001F0BF9 File Offset: 0x001EEDF9
		public void SetShotEffector(ShotEffector effector)
		{
			this.ShotEffector = effector;
		}

		// Token: 0x0600B798 RID: 47000 RVA: 0x0052486C File Offset: 0x00522A6C
		public void OnStop()
		{
			if (this.Processors == null)
			{
				return;
			}
			foreach (GClass2793 gclass in this.Processors)
			{
				gclass.SetupParentValues(this._curveIntensity, this._curveFrequency);
				gclass.method_0();
			}
			this._shakeIntensity = 3f;
			this._curveIntensity = 1f;
			this._curveFrequency = 1f;
		}

		// Token: 0x0600B799 RID: 47001 RVA: 0x005248D4 File Offset: 0x00522AD4
		public void Process(float deltaTime)
		{
			this.PassedTime += deltaTime;
			if (this._enableDamping)
			{
				if (this.PassedTime >= this.DampingStartTime)
				{
					this.DampingPassedTime += deltaTime;
					this.DampingCoef = 1f - Mathf.Clamp(this.DampingPassedTime / this.DampingDuration, 0f, 1f);
				}
			}
			else
			{
				this.DampingCoef = 1f;
			}
			float num = this.StaminaLevel * this._energyMultiplier;
			if (this._useHandShakeParams)
			{
				float num2 = this._handShakeParams.Delay.Evaluate(num);
				this._handsRotationSpringYRandom.Amplitude = this._handShakeParams.AmplitudeCurve.Evaluate(num);
				this._handsRotationSpringYRandom.MinMaxDelay = (this._handsRotationSpringXRandom.MinMaxDelay = new Vector2(num2 / 2f, num2));
				this._handsRotationSpringYRandom.Hardness = this._handShakeParams.Hardness.Evaluate(num);
			}
			float value = this._handsRotationSpringYRandom.GetValue(deltaTime);
			float value2 = this._handsRotationSpringXRandom.GetValue(deltaTime);
			this.HandsRotationSpringAcceleration = new Vector3(Mathf.Max(0f, -value) * (1f - num) * 2f, value, value2) * this._shakeIntensity * this.DampingCoef;
			this.HandsRotationSpring.AddAcceleration(this.HandsRotationSpringAcceleration);
			float num3 = this._recoilRotationSpringTremorXRandom.GetValue(deltaTime);
			float value3 = this._recoilRotationSpringTremorYRandom.GetValue(deltaTime);
			float value4 = this._recoilRotationSpringTremorZRandom.GetValue(deltaTime);
			if (!this.IsAiming)
			{
				num3 += Mathf.Max(0f, value) * Mathf.Lerp(1f, 100f / this._energyFractureLimit, num);
			}
			Vector3 vector = new Vector3(num3, value3, value4) * this._shakeIntensity * this.DampingCoef;
			this.RecoilRotationSpringZero = ((Vector3.SqrMagnitude(vector - this.RecoilRotationSpring.Offset) > 0.01f) ? Vector3.Lerp(this.RecoilRotationSpring.Offset, vector, 0.1f) : vector);
			this.RecoilRotationSpring.Offset = this.RecoilRotationSpringZero;
			GClass2793[] processors = this.Processors;
			for (int i = 0; i < processors.Length; i++)
			{
				processors[i].ProcessRaw(this._curveFrequency * this.DampingCoef, this._curveIntensity * this.DampingCoef);
			}
		}

		// Token: 0x0600B79A RID: 47002 RVA: 0x001F0C02 File Offset: 0x001EEE02
		public void CalculateDamping(float duration)
		{
			this.PassedTime = 0f;
			this.DampingPassedTime = 0f;
			this.DampingStartTime = duration / 100f * (100f - this._dampingStartTimePercent);
			this.DampingDuration = duration - this.DampingStartTime;
		}

		// Token: 0x0600B79B RID: 47003 RVA: 0x001F0C42 File Offset: 0x001EEE42
		public void Setup(float tremorIntensity, float curveFrequency, float curveIntensity)
		{
			this._shakeIntensity = tremorIntensity;
			this._curveFrequency = curveFrequency;
			this._curveIntensity = curveIntensity;
		}

		// Token: 0x0600B79C RID: 47004 RVA: 0x001F0C59 File Offset: 0x001EEE59
		public string DebugOutput()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600B79E RID: 47006 RVA: 0x001F0C60 File Offset: 0x001EEE60
		[CompilerGenerated]
		public float method_0()
		{
			return Mathf.Clamp(Mathf.Min(this.Physical.HandsStamina.NormalValue, this.Physical.Stamina.NormalValue), this._energyLowerLimit, this._energyFractureLimit);
		}

		// Token: 0x0600B79F RID: 47007 RVA: 0x001F0C98 File Offset: 0x001EEE98
		[CompilerGenerated]
		public float method_1()
		{
			return Mathf.Clamp(this.Physical.HandsStamina.NormalValue, this._energyLowerLimit, this._energyFractureLimit);
		}

		// Token: 0x0400931B RID: 37659
		[NonSerialized]
		public const float DEFAULT_SHAKE_INTENSITY = 3f;

		// Token: 0x0400931C RID: 37660
		[NonSerialized]
		public const float DEFAULT_CURVE_INTENSITY = 1f;

		// Token: 0x0400931D RID: 37661
		[NonSerialized]
		public const float DEFAULT_CURVE_FREQUENCY = 1f;

		// Token: 0x0400931F RID: 37663
		public BasePhysicalClass Physical;

		// Token: 0x04009320 RID: 37664
		public bool IsAiming;

		// Token: 0x04009321 RID: 37665
		[SerializeField]
		public float _shakeIntensity = 3f;

		// Token: 0x04009322 RID: 37666
		[Space(10f)]
		[Header("Smooth Random")]
		[SerializeField]
		public float _energyMultiplier = 1f;

		// Token: 0x04009323 RID: 37667
		[SerializeField]
		public float _energyLowerLimit = 0.05f;

		// Token: 0x04009324 RID: 37668
		[SerializeField]
		public float _energyFractureLimit = 0.3f;

		// Token: 0x04009325 RID: 37669
		[SerializeField]
		public bool _useHandShakeParams;

		// Token: 0x04009326 RID: 37670
		[SerializeField]
		public BreathParameters _handShakeParams;

		// Token: 0x04009327 RID: 37671
		[Tooltip("Affects on Hands Rotation Spring")]
		[SerializeField]
		public SmoothRandom _handsRotationSpringXRandom;

		// Token: 0x04009328 RID: 37672
		[Tooltip("Affects on Hands Rotation Spring")]
		[SerializeField]
		public SmoothRandom _handsRotationSpringYRandom;

		// Token: 0x04009329 RID: 37673
		[NonSerialized]
		public Vector3 HandsRotationSpringAcceleration;

		// Token: 0x0400932A RID: 37674
		[Space(10f)]
		[Header("Tremor")]
		[Tooltip("Affects on Recoil Rotation Spring Zero")]
		[SerializeField]
		public SmoothRandom _recoilRotationSpringTremorXRandom;

		// Token: 0x0400932B RID: 37675
		[Tooltip("Affects on Recoil Rotation Spring Zero")]
		[SerializeField]
		public SmoothRandom _recoilRotationSpringTremorYRandom;

		// Token: 0x0400932C RID: 37676
		[Tooltip("Affects on Recoil Rotation Spring Zero")]
		[SerializeField]
		public SmoothRandom _recoilRotationSpringTremorZRandom;

		// Token: 0x0400932D RID: 37677
		[NonSerialized]
		public Vector3 RecoilRotationSpringZero;

		// Token: 0x0400932E RID: 37678
		[Space(10f)]
		[Header("Curves")]
		[SerializeField]
		public float _curveFrequency = 1f;

		// Token: 0x0400932F RID: 37679
		[SerializeField]
		public float _curveIntensity = 1f;

		// Token: 0x04009330 RID: 37680
		[FormerlySerializedAs("Curves")]
		[Tooltip("Curves are initializing on weapon switch, so if you delete vals of curves or curves themselves, need to initialize them again to apply changes by switching the gun")]
		[SerializeField]
		public AnimVal[] _curves;

		// Token: 0x04009331 RID: 37681
		[Space(10f)]
		[Header("Damping")]
		[SerializeField]
		public bool _enableDamping = true;

		// Token: 0x04009332 RID: 37682
		[SerializeField]
		public float _dampingStartTimePercent = 50f;

		// Token: 0x04009333 RID: 37683
		[NonSerialized]
		public float PassedTime;

		// Token: 0x04009334 RID: 37684
		[NonSerialized]
		public float DampingCoef;

		// Token: 0x04009335 RID: 37685
		[NonSerialized]
		public float DampingPassedTime;

		// Token: 0x04009336 RID: 37686
		[NonSerialized]
		public float DampingDuration;

		// Token: 0x04009337 RID: 37687
		[NonSerialized]
		public float DampingStartTime;

		// Token: 0x04009338 RID: 37688
		[NonSerialized]
		public GClass2793[] Processors;

		// Token: 0x04009339 RID: 37689
		[NonSerialized]
		public GClass848<float> StaminaLevel;

		// Token: 0x0400933A RID: 37690
		[NonSerialized]
		public Spring HandsRotationSpring;

		// Token: 0x0400933B RID: 37691
		[NonSerialized]
		public RecoilProcessBase RecoilRotationSpring;

		// Token: 0x0400933C RID: 37692
		[NonSerialized]
		public ShotEffector ShotEffector;

		// Token: 0x02002F38 RID: 12088
		[CompilerGenerated]
		[Serializable]
		public class Class2152
		{
			// Token: 0x06013871 RID: 79985 RVA: 0x0024C045 File Offset: 0x0024A245
			public GClass2793 method_0(AnimVal curve)
			{
				return new GClass2793(curve);
			}

			// Token: 0x040104B3 RID: 66739
			public static readonly HandShakeEffector.Class2152 class2152_0 = new HandShakeEffector.Class2152();

			// Token: 0x040104B4 RID: 66740
			public static Func<AnimVal, GClass2793> func_0;
		}
	}
}
