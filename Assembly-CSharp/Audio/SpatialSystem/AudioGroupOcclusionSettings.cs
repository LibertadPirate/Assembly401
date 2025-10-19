using System;
using Audio.Effects;
using UnityEngine;

namespace Audio.SpatialSystem
{
	// Token: 0x02000A7B RID: 2683
	[Serializable]
	public class AudioGroupOcclusionSettings : ISettingsFromJson
	{
		// Token: 0x06005630 RID: 22064 RVA: 0x001B1AFF File Offset: 0x001AFCFF
		public void ApplyFromJson(string json)
		{
			JsonUtility.FromJsonOverwrite(json, this);
		}

		// Token: 0x04004BCA RID: 19402
		public bool occlusionEnabled = true;

		// Token: 0x04004BCB RID: 19403
		[Range(0f, 1f)]
		public float occlusionIntensity = 1f;

		// Token: 0x04004BCC RID: 19404
		[Range(0f, 1f)]
		public float maxQualityFactor = 1f;

		// Token: 0x04004BCD RID: 19405
		public bool useQualityCompression;

		// Token: 0x04004BCE RID: 19406
		[Range(0.1f, 2f)]
		public float indoorToOutdoorFactor = 1.5f;

		// Token: 0x04004BCF RID: 19407
		[Range(0.1f, 2f)]
		public float outdoorToIndoorFactor = 1.5f;

		// Token: 0x04004BD0 RID: 19408
		[Range(0.1f, 1f)]
		public float rolloffScale = 1f;

		// Token: 0x04004BD1 RID: 19409
		public AudioOcclusionEQPreset obstructionEQPreset = new AudioOcclusionEQPreset();

		// Token: 0x04004BD2 RID: 19410
		public AudioOcclusionEQPreset propagationEQPreset = new AudioOcclusionEQPreset();

		// Token: 0x04004BD3 RID: 19411
		public AnimationCurve stairsHeightCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 1f),
			new Keyframe(1f, 1f),
			new Keyframe(2f, 0.75f),
			new Keyframe(3f, 0.5f),
			new Keyframe(4f, 0.25f),
			new Keyframe(5f, 0f)
		});
	}
}
