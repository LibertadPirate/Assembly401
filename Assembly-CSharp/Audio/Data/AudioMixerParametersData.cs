using System;
using Audio.AmbientSubsystem.Data;
using UnityEngine;

namespace Audio.Data
{
	// Token: 0x02000AFC RID: 2812
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/AudioMixerParametersData", fileName = "AudioMixerParametersData")]
	[Serializable]
	public class AudioMixerParametersData : ScriptableObject
	{
		// Token: 0x060059B0 RID: 22960 RVA: 0x001B3E9C File Offset: 0x001B209C
		public bool TryGetParameters(EMixerParameterType parameterType, out AudioMixerParamsContainer mixerParams)
		{
			return this.MixerParametersByType.TryGetValue(parameterType, out mixerParams);
		}

		// Token: 0x04004F81 RID: 20353
		[SerializeField]
		private AudioMixerParametersByType MixerParametersByType;
	}
}
