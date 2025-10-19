using System;
using Audio.SpatialSystem;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem.Data
{
	// Token: 0x02000B76 RID: 2934
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/ReverbMixerDataSO", fileName = "ReverbMixerData")]
	[Serializable]
	public class ReverbMixerDataSO : ScriptableObject, IEnvironmentMixerParamsHandler
	{
		// Token: 0x06005C3A RID: 23610 RVA: 0x003F2980 File Offset: 0x003F0B80
		public void Apply(AudioMixer mixer, EAudioRoomTypeMask roomType)
		{
			this.method_0(this.reverbVolume, mixer, roomType);
			this.method_0(this.reverbDryLevel, mixer, roomType);
			this.method_0(this.mix, mixer, roomType);
			this.method_0(this.reverbDelay, mixer, roomType);
			this.method_0(this.reflectDelay, mixer, roomType);
			this.method_0(this.reflectMix, mixer, roomType);
			this.method_0(this.roomSize, mixer, roomType);
			this.method_0(this.decayTime, mixer, roomType);
			this.method_0(this.decayHFRatio, mixer, roomType);
			this.method_0(this.roomLowFrequencyGain, mixer, roomType);
			this.method_0(this.lowFrequencyReference, mixer, roomType);
			this.method_0(this.roomHighFrequencyGain, mixer, roomType);
			this.method_0(this.highFrequencyReference, mixer, roomType);
		}

		// Token: 0x06005C3B RID: 23611 RVA: 0x003F2A44 File Offset: 0x003F0C44
		public void method_0(MixerEnvironmentParameter parameter, AudioMixer mixer, EAudioRoomTypeMask roomType)
		{
			float value;
			if (parameter.parametersByRoom.TryGetValue(roomType, out value))
			{
				mixer.SetFloat(parameter.paramName, value);
			}
		}

		// Token: 0x04005180 RID: 20864
		public MixerEnvironmentParameter reverbVolume;

		// Token: 0x04005181 RID: 20865
		public MixerEnvironmentParameter reverbDryLevel;

		// Token: 0x04005182 RID: 20866
		public MixerEnvironmentParameter mix;

		// Token: 0x04005183 RID: 20867
		public MixerEnvironmentParameter reverbDelay;

		// Token: 0x04005184 RID: 20868
		public MixerEnvironmentParameter reflectDelay;

		// Token: 0x04005185 RID: 20869
		public MixerEnvironmentParameter reflectMix;

		// Token: 0x04005186 RID: 20870
		public MixerEnvironmentParameter roomSize;

		// Token: 0x04005187 RID: 20871
		public MixerEnvironmentParameter decayTime;

		// Token: 0x04005188 RID: 20872
		public MixerEnvironmentParameter decayHFRatio;

		// Token: 0x04005189 RID: 20873
		public MixerEnvironmentParameter roomLowFrequencyGain;

		// Token: 0x0400518A RID: 20874
		public MixerEnvironmentParameter lowFrequencyReference;

		// Token: 0x0400518B RID: 20875
		public MixerEnvironmentParameter roomHighFrequencyGain;

		// Token: 0x0400518C RID: 20876
		public MixerEnvironmentParameter highFrequencyReference;
	}
}
