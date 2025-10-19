using System;
using Audio;
using Audio.SpatialSystem;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001235 RID: 4661
	[CreateAssetMenu(menuName = "Scriptable objects/AudioGroupPreset", fileName = "AudioGroupPreset")]
	[Serializable]
	public class AudioGroupPreset : ScriptableObject
	{
		// Token: 0x04007A83 RID: 31363
		public BetterAudio.AudioSourceGroupType Type;

		// Token: 0x04007A84 RID: 31364
		[Range(0f, 1f)]
		public float OverallVolume = 1f;

		// Token: 0x04007A85 RID: 31365
		[Range(0f, 1f)]
		public float SpatialBlend = 1f;

		// Token: 0x04007A86 RID: 31366
		public bool SteamSpatialize = true;

		// Token: 0x04007A87 RID: 31367
		public bool DirectBinaural = true;

		// Token: 0x04007A88 RID: 31368
		public bool DisableBinauralByDist;

		// Token: 0x04007A89 RID: 31369
		public float EnableBinauralDist;

		// Token: 0x04007A8A RID: 31370
		public float HeightDiffToAllowBinaural;

		// Token: 0x04007A8B RID: 31371
		public float AngleToAllowBinaural;

		// Token: 0x04007A8C RID: 31372
		[Range(0f, 1f)]
		public float HrtfIntensity = 1f;

		// Token: 0x04007A8D RID: 31373
		public MetaXRAudioSourceExperimentalFeatures.DirectivityPatternType DirectivityPatternType;

		// Token: 0x04007A8E RID: 31374
		[Range(0f, 1f)]
		public float DirectivityIntensity = 0.5f;

		// Token: 0x04007A8F RID: 31375
		[Range(0.1f, 10f)]
		public float OcclusionSourceRadius = 1f;

		// Token: 0x04007A90 RID: 31376
		public AnimationCurve SoundRolloff;

		// Token: 0x04007A91 RID: 31377
		public AnimationCurve SpreadCurve;

		// Token: 0x04007A92 RID: 31378
		public int AudioSourcePriority = 128;

		// Token: 0x04007A93 RID: 31379
		public int PreCachedSourcesCount = 2;

		// Token: 0x04007A94 RID: 31380
		public int SourcesCountLimit = 100;

		// Token: 0x04007A95 RID: 31381
		public float DefaultMaxDistance = 500f;

		// Token: 0x04007A96 RID: 31382
		public AudioGroupPreset.AudioGroupAcousticSettings acousticSettings = new AudioGroupPreset.AudioGroupAcousticSettings();

		// Token: 0x04007A97 RID: 31383
		public AudioGroupOcclusionSettings occlusionSettings = new AudioGroupOcclusionSettings();

		// Token: 0x02002B2E RID: 11054
		[Serializable]
		public class AcousticSettings
		{
			// Token: 0x06012BFC RID: 76796 RVA: 0x00243E94 File Offset: 0x00242094
			public void Apply(AudioGroupPreset.AcousticSettings settings)
			{
				this.enabledReverb = settings.enabledReverb;
				this.reverbSendDb = settings.reverbSendDb;
				this.earlyReflectionsSendDb = settings.earlyReflectionsSendDb;
				this.reverbReach = settings.reverbReach;
			}

			// Token: 0x0400F523 RID: 62755
			public bool enabledReverb = true;

			// Token: 0x0400F524 RID: 62756
			[Range(-60f, 20f)]
			public float reverbSendDb = -3f;

			// Token: 0x0400F525 RID: 62757
			[Range(-60f, 20f)]
			public float earlyReflectionsSendDb = -3f;

			// Token: 0x0400F526 RID: 62758
			[Range(0f, 1f)]
			public float reverbReach = 0.5f;
		}

		// Token: 0x02002B2F RID: 11055
		[Serializable]
		public class AudioGroupAcousticSettings : ISettingsFromJson
		{
			// Token: 0x06012BFE RID: 76798 RVA: 0x00243EF6 File Offset: 0x002420F6
			public void ApplyFromJson(string json)
			{
				JsonUtility.FromJsonOverwrite(json, this);
			}

			// Token: 0x0400F527 RID: 62759
			public AudioGroupPreset.AcousticSettings mono = new AudioGroupPreset.AcousticSettings();

			// Token: 0x0400F528 RID: 62760
			public AudioGroupPreset.AcousticSettings stereo = new AudioGroupPreset.AcousticSettings();

			// Token: 0x0400F529 RID: 62761
			public bool enabledPrewarm;
		}
	}
}
