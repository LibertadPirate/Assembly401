using System;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data
{
	// Token: 0x02000B6F RID: 2927
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/MixerEffectsDataSO", fileName = "MixerEffectsData")]
	[Serializable]
	public class MixerEffectsDataSO : ScriptableObject
	{
		// Token: 0x04005178 RID: 20856
		public ReverbMixerDataSO reverbMixerData;

		// Token: 0x04005179 RID: 20857
		public DelayMixerDataSO delayMixerData;

		// Token: 0x0400517A RID: 20858
		public GenericVolumeParamsMixerDataSO effectsSendsMixerData;

		// Token: 0x0400517B RID: 20859
		public GenericVolumeParamsMixerDataSO effectsVolumesMixerData;
	}
}
