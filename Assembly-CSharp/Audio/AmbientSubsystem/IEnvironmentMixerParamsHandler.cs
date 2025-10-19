using System;
using Audio.SpatialSystem;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B39 RID: 2873
	public interface IEnvironmentMixerParamsHandler
	{
		// Token: 0x06005B21 RID: 23329
		void Apply(AudioMixer mixer, EAudioRoomTypeMask roomType);
	}
}
