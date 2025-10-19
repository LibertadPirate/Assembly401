using System;
using EFT.Weather;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data
{
	// Token: 0x02000B79 RID: 2937
	[Serializable]
	public class WindSoundStorage : ISeasonSoundStorage<EWindSpeed>
	{
		// Token: 0x06005C46 RID: 23622 RVA: 0x003F2BF4 File Offset: 0x003F0DF4
		public bool TryGetClip(ESeasonStatus seasonStatus, EWindSpeed windSpeed, EnvironmentType environment, out AudioClip clip)
		{
			WindBySpeed windBySpeed;
			EnvironmentSoundContainer environmentSoundContainer;
			if (this._seasonPrecipitations.TryGetValue(seasonStatus, out windBySpeed) && windBySpeed.TryGetValue(windSpeed, out environmentSoundContainer))
			{
				clip = environmentSoundContainer.GetClip(environment);
				return true;
			}
			clip = null;
			return false;
		}

		// Token: 0x04005192 RID: 20882
		[SerializeField]
		public SeasonWind _seasonPrecipitations = new SeasonWind();
	}
}
