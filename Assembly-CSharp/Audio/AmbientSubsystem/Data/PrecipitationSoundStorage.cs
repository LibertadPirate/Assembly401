using System;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data
{
	// Token: 0x02000B72 RID: 2930
	[Serializable]
	public class PrecipitationSoundStorage : ISeasonSoundStorage<RainController.ERainIntensity>
	{
		// Token: 0x06005C34 RID: 23604 RVA: 0x003F2944 File Offset: 0x003F0B44
		public bool TryGetClip(ESeasonStatus seasonStatus, RainController.ERainIntensity intensity, EnvironmentType environment, out AudioClip clip)
		{
			PrecipitationsByIntensity precipitationsByIntensity;
			EnvironmentSoundContainer environmentSoundContainer;
			if (this._seasonPrecipitations.TryGetValue(seasonStatus, out precipitationsByIntensity) && precipitationsByIntensity.TryGetValue(intensity, out environmentSoundContainer))
			{
				clip = environmentSoundContainer.GetClip(environment);
				return true;
			}
			clip = null;
			return false;
		}

		// Token: 0x0400517E RID: 20862
		[SerializeField]
		public SeasonPrecipitations _seasonPrecipitations = new SeasonPrecipitations();
	}
}
