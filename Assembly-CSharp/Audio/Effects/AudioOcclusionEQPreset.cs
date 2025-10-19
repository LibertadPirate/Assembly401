using System;
using UnityEngine;

namespace Audio.Effects
{
	// Token: 0x02000A74 RID: 2676
	[Serializable]
	public class AudioOcclusionEQPreset
	{
		// Token: 0x04004BB5 RID: 19381
		public AnimationCurve volumeCurve = new AnimationCurve();

		// Token: 0x04004BB6 RID: 19382
		public AudioOcclusionEQPreset.EnvironmentAudioThresholds environmentVolumeThresholds = new AudioOcclusionEQPreset.EnvironmentAudioThresholds();

		// Token: 0x04004BB7 RID: 19383
		public AnimationCurve heightVolumeCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 1f),
			new Keyframe(1f, 1f),
			new Keyframe(2f, 0.75f),
			new Keyframe(3f, 0.5f),
			new Keyframe(4f, 0.25f),
			new Keyframe(5f, 0f)
		});

		// Token: 0x04004BB8 RID: 19384
		public AudioOcclusionEQPreset.AudioFilterSettings hpfSettings = new AudioOcclusionEQPreset.AudioFilterSettings();

		// Token: 0x04004BB9 RID: 19385
		public AudioOcclusionEQPreset.AudioFilterSettings lpfSettings = new AudioOcclusionEQPreset.AudioFilterSettings();

		// Token: 0x04004BBA RID: 19386
		[Range(0f, 0.5f)]
		public float distanceCoefficient = 0.5f;

		// Token: 0x04004BBB RID: 19387
		[Range(0f, 0.2f)]
		public float rotationCoefficient = 0.2f;

		// Token: 0x0200268F RID: 9871
		[Serializable]
		public class EnvironmentAudioThresholds
		{
			// Token: 0x0400E12A RID: 57642
			public float indoorIsolated = 0.015f;

			// Token: 0x0400E12B RID: 57643
			public float diffRoomsTypeIsolated = 0.015f;

			// Token: 0x0400E12C RID: 57644
			public float diffEnvironmentIsolated;

			// Token: 0x0400E12D RID: 57645
			public float indoorToOutdoor = 0.05f;

			// Token: 0x0400E12E RID: 57646
			public float outdoorToIndoor = 0.05f;

			// Token: 0x0400E12F RID: 57647
			public float baseValue = 0.1f;
		}

		// Token: 0x02002690 RID: 9872
		[Serializable]
		public class PositionEQThresholds
		{
			// Token: 0x0400E130 RID: 57648
			[Range(20f, 20000f)]
			public float levelFreq = 20f;

			// Token: 0x0400E131 RID: 57649
			[Range(20f, 20000f)]
			public float aboveFreq = 20f;

			// Token: 0x0400E132 RID: 57650
			[Range(20f, 20000f)]
			public float belowFreq = 20f;

			// Token: 0x0400E133 RID: 57651
			[Range(20f, 20000f)]
			public float behindFreq = 20f;
		}

		// Token: 0x02002691 RID: 9873
		[Serializable]
		public class AudioFilterSettings
		{
			// Token: 0x0400E134 RID: 57652
			public AnimationCurve frequencyCurve = AnimationCurve.Linear(0f, 80f, 1f, 200f);

			// Token: 0x0400E135 RID: 57653
			public AnimationCurve resonanceCurve = new AnimationCurve();

			// Token: 0x0400E136 RID: 57654
			public AnimationCurve distanceCurve = new AnimationCurve();

			// Token: 0x0400E137 RID: 57655
			public AnimationCurve heightCurve = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 1f),
				new Keyframe(1f, 1.5f),
				new Keyframe(2f, 2f),
				new Keyframe(3f, 2.5f)
			});

			// Token: 0x0400E138 RID: 57656
			public AudioOcclusionEQPreset.PositionEQThresholds positionEqThresholds = new AudioOcclusionEQPreset.PositionEQThresholds();

			// Token: 0x0400E139 RID: 57657
			public AudioOcclusionEQPreset.EnvironmentAudioThresholds environmentEqThresholds = new AudioOcclusionEQPreset.EnvironmentAudioThresholds();
		}
	}
}
