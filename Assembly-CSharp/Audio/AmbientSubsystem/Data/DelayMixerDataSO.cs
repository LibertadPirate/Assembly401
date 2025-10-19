using System;
using Audio.SpatialSystem;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem.Data
{
	// Token: 0x02000B69 RID: 2921
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/DelayMixerDataSO", fileName = "DelayMixerData")]
	[Serializable]
	public class DelayMixerDataSO : ScriptableObject, IEnvironmentMixerParamsHandler
	{
		// Token: 0x06005C28 RID: 23592 RVA: 0x003F286C File Offset: 0x003F0A6C
		public void Apply(AudioMixer mixer, EAudioRoomTypeMask roomType)
		{
			this.method_0(this.delayVolume, mixer, roomType);
			this.method_0(this.delay, mixer, roomType);
			this.method_0(this.decayTime, mixer, roomType);
			this.method_0(this.wetMix, mixer, roomType);
			this.method_0(this.lowpassFilterFreq, mixer, roomType);
		}

		// Token: 0x06005C29 RID: 23593 RVA: 0x003F28C0 File Offset: 0x003F0AC0
		public void method_0(MixerEnvironmentParameter parameter, AudioMixer mixer, EAudioRoomTypeMask roomType)
		{
			float value;
			if (parameter.parametersByRoom.TryGetValue(roomType, out value))
			{
				mixer.SetFloat(parameter.paramName, value);
			}
		}

		// Token: 0x04005163 RID: 20835
		public MixerEnvironmentParameter delayVolume;

		// Token: 0x04005164 RID: 20836
		public MixerEnvironmentParameter delay;

		// Token: 0x04005165 RID: 20837
		public MixerEnvironmentParameter decayTime;

		// Token: 0x04005166 RID: 20838
		public MixerEnvironmentParameter wetMix;

		// Token: 0x04005167 RID: 20839
		public MixerEnvironmentParameter lowpassFilterFreq;
	}
}
