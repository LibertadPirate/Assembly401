using System;
using Audio.SpatialSystem;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem.Data
{
	// Token: 0x02000B70 RID: 2928
	[Serializable]
	public class MixerEnvironmentParameter : IEnvironmentMixerParamsHandler
	{
		// Token: 0x06005C31 RID: 23601 RVA: 0x003F2918 File Offset: 0x003F0B18
		public void Apply(AudioMixer mixer, EAudioRoomTypeMask roomType)
		{
			float value;
			if (this.parametersByRoom.TryGetValue(roomType, out value))
			{
				mixer.SetFloat(this.paramName, value);
			}
		}

		// Token: 0x0400517C RID: 20860
		public string paramName;

		// Token: 0x0400517D RID: 20861
		public MixerEnvironmentParametersByRoom parametersByRoom = new MixerEnvironmentParametersByRoom
		{
			{
				EAudioRoomTypeMask.IndoorGeneric,
				0f
			},
			{
				EAudioRoomTypeMask.IndoorIsolated,
				0f
			},
			{
				EAudioRoomTypeMask.Outdoor,
				0f
			}
		};
	}
}
