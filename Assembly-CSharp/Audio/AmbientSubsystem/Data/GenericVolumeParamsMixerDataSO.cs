using System;
using Audio.SpatialSystem;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem.Data
{
	// Token: 0x02000B6D RID: 2925
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/GenericVolumeParamsMixerDataSO", fileName = "GenericVolumeParamsMixerData")]
	[Serializable]
	public class GenericVolumeParamsMixerDataSO : ScriptableObject, IEnvironmentMixerParamsHandler
	{
		// Token: 0x06005C2D RID: 23597 RVA: 0x003F28EC File Offset: 0x003F0AEC
		public void Apply(AudioMixer mixer, EAudioRoomTypeMask roomType)
		{
			MixerEnvironmentParameter[] array = this.mixerEnvironmentParameters;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Apply(mixer, roomType);
			}
		}

		// Token: 0x04005177 RID: 20855
		public MixerEnvironmentParameter[] mixerEnvironmentParameters = Array.Empty<MixerEnvironmentParameter>();
	}
}
