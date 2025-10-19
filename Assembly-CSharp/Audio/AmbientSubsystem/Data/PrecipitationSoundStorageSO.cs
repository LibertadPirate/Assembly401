using System;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data
{
	// Token: 0x02000B75 RID: 2933
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/PrecipitationSoundStorageSO", fileName = "PrecipitationSoundStorageSO")]
	[Serializable]
	public class PrecipitationSoundStorageSO : ScriptableObject, ISeasonSoundStorage<RainController.ERainIntensity>
	{
		// Token: 0x06005C38 RID: 23608 RVA: 0x001B5D49 File Offset: 0x001B3F49
		public bool TryGetClip(ESeasonStatus seasonStatus, RainController.ERainIntensity type, EnvironmentType environment, out AudioClip clip)
		{
			return this._storage.TryGetClip(seasonStatus, type, environment, out clip);
		}

		// Token: 0x0400517F RID: 20863
		[SerializeField]
		private PrecipitationSoundStorage _storage = new PrecipitationSoundStorage();
	}
}
