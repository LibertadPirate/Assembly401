using System;
using Audio.AmbientSubsystem.Data;
using Audio.Data;
using Audio.SpatialSystem.Data;
using CommonAssets.Scripts.Audio;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B43 RID: 2883
	[Serializable]
	public class AmbientSoundBlender : MonoBehaviour, IDisposable
	{
		// Token: 0x06005B4F RID: 23375 RVA: 0x001B532B File Offset: 0x001B352B
		public void Init(AudioMixer masterMixer)
		{
			this._masterMixer = masterMixer;
			this._outdoorMixerFader = new GClass1179(this, masterMixer);
			this._indoorMixerFader = new GClass1179(this, masterMixer);
		}

		// Token: 0x06005B50 RID: 23376 RVA: 0x003F0240 File Offset: 0x003EE440
		public void CalculateAndApplyMixerParameters(in GStruct108 portalData, Vector3 listenerPos, float maxOutdoorVolume, float dt)
		{
			float t = dt * this._blendSpeed;
			PortalData portalData2 = portalData.portalData;
			float num = portalData.distanceToListener;
			float f = 1f - GClass1162.GetVerticalMult(portalData2.position, listenerPos);
			num += num * Mathf.Abs(f);
			float num2 = this.method_2(portalData2.depth, num, maxOutdoorVolume);
			float num3 = Mathf.Abs(num2 - this._currentOutdoorFilterValue) * this._blendDurationMult;
			num3 = Mathf.Clamp(num3, 0f, this._blendDurationMult);
			float value = Mathf.Lerp(this._currentOutdoorFilterValue, num2, t);
			this.SetOutdoorMixerParams(value, num3, true);
		}

		// Token: 0x06005B51 RID: 23377 RVA: 0x003F02DC File Offset: 0x003EE4DC
		public void SetOutdoorMixerParams(float value, float targetBlendDuration = 0.5f, bool force = true)
		{
			float num = this._occlusionCurve.Evaluate(value);
			float num2 = GClass2313.ConvertNormalizedVolumeToDB(this._volumeCurve.Evaluate(value));
			float num3 = GClass2313.ConvertNormalizedValueToCutoffFrequency(num);
			num3 = Mathf.Clamp(num3, this._minLowpassFreq, this._maxLowpassFreq);
			float highPassFreq = Mathf.Lerp(this._minHighPassFreq, this._maxHighPassFreq, num);
			float reverbSendDb = Mathf.Clamp(num2, -80f, this._maxOutdoorReverbSendDb);
			float delaySendDb = Mathf.Clamp(num2, -80f, this._maxOutdoorDelaySendDb);
			if (!force && targetBlendDuration >= this._blendDurationMult)
			{
				this.method_0(num2, num3, highPassFreq, reverbSendDb, delaySendDb, targetBlendDuration);
			}
			else
			{
				if (this._outdoorMixerFader.IsFading)
				{
					this._outdoorMixerFader.StopFade();
				}
				this.method_0(num2, num3, highPassFreq, reverbSendDb, delaySendDb, 0f);
			}
			this._currentOutdoorFilterValue = value;
		}

		// Token: 0x06005B52 RID: 23378 RVA: 0x003F03A8 File Offset: 0x003EE5A8
		public void method_0(float volumeDb, float lowPassFreq, float highPassFreq, float reverbSendDb, float delaySendDb, float duration)
		{
			this.method_1(EMixerParameterType.LowPassFreq, this._outdoorMixerParams, this._outdoorMixerFader, lowPassFreq, duration);
			this.method_1(EMixerParameterType.HighPassFreq, this._outdoorMixerParams, this._outdoorMixerFader, highPassFreq, duration);
			this.method_1(EMixerParameterType.Volume, this._outdoorMixerParams, this._outdoorMixerFader, volumeDb, duration);
			this.method_1(EMixerParameterType.ReverbSend, this._outdoorMixerParams, this._outdoorMixerFader, reverbSendDb, duration);
			this.method_1(EMixerParameterType.DelaySend, this._outdoorMixerParams, this._outdoorMixerFader, delaySendDb, duration);
		}

		// Token: 0x06005B53 RID: 23379 RVA: 0x003F0428 File Offset: 0x003EE628
		public void method_1(EMixerParameterType parameterType, AudioMixerParametersData mixerParamsData, GInterface91 fader, float value, float duration = 0f)
		{
			AudioMixerParamsContainer audioMixerParamsContainer;
			if (!mixerParamsData.TryGetParameters(parameterType, out audioMixerParamsContainer))
			{
				return;
			}
			for (int i = 0; i < audioMixerParamsContainer.Count; i++)
			{
				if (duration > 0f)
				{
					fader.StartFade(audioMixerParamsContainer[i], value, this.fadeType, duration);
				}
				else
				{
					this._masterMixer.SetFloat(audioMixerParamsContainer[i], value);
				}
			}
		}

		// Token: 0x06005B54 RID: 23380 RVA: 0x001B534E File Offset: 0x001B354E
		public void BlendToIndoor()
		{
			this.SetIndoorMixerParams(1f, this._fromOutToInTransitionTime, false);
		}

		// Token: 0x06005B55 RID: 23381 RVA: 0x001B5362 File Offset: 0x001B3562
		public void BlendToOutdoor()
		{
			this.SetOutdoorMixerParams(1f, this._fadeOutDuration, false);
			this.SetIndoorMixerParams(0f, this._fromInToOutTransitionTime, false);
		}

		// Token: 0x06005B56 RID: 23382 RVA: 0x001B5388 File Offset: 0x001B3588
		public void BlendToTargetValue(float value)
		{
			this.SetOutdoorMixerParams(value, this._fadeInDuration, false);
		}

		// Token: 0x06005B57 RID: 23383 RVA: 0x003F048C File Offset: 0x003EE68C
		public void SetIndoorMixerParams(float value, float targetBlendDuration = 0.5f, bool force = true)
		{
			float value2 = GClass2313.ConvertNormalizedVolumeToDB(value);
			if (!force)
			{
				this.method_1(EMixerParameterType.Volume, this._indoorMixerParams, this._indoorMixerFader, value2, targetBlendDuration);
				return;
			}
			if (this._indoorMixerFader.IsFading)
			{
				this._indoorMixerFader.StopFade();
			}
			this.method_1(EMixerParameterType.Volume, this._indoorMixerParams, this._indoorMixerFader, value2, 0f);
		}

		// Token: 0x06005B58 RID: 23384 RVA: 0x003F04EC File Offset: 0x003EE6EC
		public float method_2(float portalDepth, float currentDistance, float maxVolume)
		{
			float num = Mathf.InverseLerp(portalDepth * this._depthCalculationMult, 0f, currentDistance);
			return Mathf.Clamp(num, maxVolume, num);
		}

		// Token: 0x06005B59 RID: 23385 RVA: 0x001B5398 File Offset: 0x001B3598
		public void OnDestroy()
		{
			this.Dispose();
		}

		// Token: 0x06005B5A RID: 23386 RVA: 0x001B53A0 File Offset: 0x001B35A0
		public void Dispose()
		{
			GInterface91 outdoorMixerFader = this._outdoorMixerFader;
			if (outdoorMixerFader != null)
			{
				outdoorMixerFader.Dispose();
			}
			this._outdoorMixerFader = null;
			GInterface91 indoorMixerFader = this._indoorMixerFader;
			if (indoorMixerFader != null)
			{
				indoorMixerFader.Dispose();
			}
			this._indoorMixerFader = null;
		}

		// Token: 0x04005091 RID: 20625
		private const float MIN_MIXER_VOLUME_DB = -80f;

		// Token: 0x04005092 RID: 20626
		private const float MAX_MIXER_PARAM_VALUE = 1f;

		// Token: 0x04005093 RID: 20627
		private const float MIN_MIXER_PARAM_VALUE = 0f;

		// Token: 0x04005094 RID: 20628
		[Header("Default Transitions")]
		[SerializeField]
		private EAudioFadeType fadeType;

		// Token: 0x04005095 RID: 20629
		[SerializeField]
		private float _fadeInDuration = 3f;

		// Token: 0x04005096 RID: 20630
		[SerializeField]
		private float _fadeOutDuration = 0.3f;

		// Token: 0x04005097 RID: 20631
		[SerializeField]
		private float _fromOutToInTransitionTime = 0.1f;

		// Token: 0x04005098 RID: 20632
		[SerializeField]
		private float _fromInToOutTransitionTime = 0.5f;

		// Token: 0x04005099 RID: 20633
		[SerializeField]
		private AudioMixerParametersData _outdoorMixerParams;

		// Token: 0x0400509A RID: 20634
		[SerializeField]
		private AudioMixerParametersData _indoorMixerParams;

		// Token: 0x0400509B RID: 20635
		[SerializeField]
		private AnimationCurve _volumeCurve = new AnimationCurve();

		// Token: 0x0400509C RID: 20636
		[SerializeField]
		private AnimationCurve _occlusionCurve = new AnimationCurve();

		// Token: 0x0400509D RID: 20637
		[SerializeField]
		private float _blendSpeed = 2f;

		// Token: 0x0400509E RID: 20638
		[SerializeField]
		private float _blendDurationMult = 0.3f;

		// Token: 0x0400509F RID: 20639
		[SerializeField]
		private float _depthCalculationMult = 1f;

		// Token: 0x040050A0 RID: 20640
		[Header("Filters Settings")]
		[SerializeField]
		private float _maxHighPassFreq = 700f;

		// Token: 0x040050A1 RID: 20641
		[SerializeField]
		private float _minHighPassFreq = 30f;

		// Token: 0x040050A2 RID: 20642
		[SerializeField]
		private float _minLowpassFreq = 500f;

		// Token: 0x040050A3 RID: 20643
		[SerializeField]
		private float _maxLowpassFreq = 22000f;

		// Token: 0x040050A4 RID: 20644
		[Header("Effects Send")]
		[SerializeField]
		private float _maxOutdoorReverbSendDb = -2f;

		// Token: 0x040050A5 RID: 20645
		[SerializeField]
		private float _maxOutdoorDelaySendDb = -5.4f;

		// Token: 0x040050A6 RID: 20646
		private AudioMixer _masterMixer;

		// Token: 0x040050A7 RID: 20647
		private GInterface91 _outdoorMixerFader;

		// Token: 0x040050A8 RID: 20648
		private GInterface91 _indoorMixerFader;

		// Token: 0x040050A9 RID: 20649
		private float _currentOutdoorFilterValue;
	}
}
