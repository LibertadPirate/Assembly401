using System;
using EFT.Weather;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data
{
	// Token: 0x02000B77 RID: 2935
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/SeasonAmbientSoundDataSO", fileName = "SeasonAmbientSoundData")]
	[Serializable]
	public class SeasonAmbientSoundDataSO : ScriptableObject
	{
		// Token: 0x06005C3D RID: 23613 RVA: 0x001B5D76 File Offset: 0x001B3F76
		public void OnEnable()
		{
			this.method_0();
		}

		// Token: 0x06005C3E RID: 23614 RVA: 0x001B5D7E File Offset: 0x001B3F7E
		public void method_0()
		{
			this._precipitationSoundStorageSo = ((this._precipitationSoundStorageSo == null) ? ScriptableObject.CreateInstance<PrecipitationSoundStorageSO>() : this._precipitationSoundStorageSo);
		}

		// Token: 0x06005C3F RID: 23615 RVA: 0x003F2A70 File Offset: 0x003F0C70
		public bool TryGetDayTimeSoundContainer(ESeasonStatus seasonStatus, out DayTimeAmbientSoundContainer dayTimeAmbientSoundContainer)
		{
			dayTimeAmbientSoundContainer = null;
			if (this._dayTimeAmbientSeasonClips.TryGetValue(seasonStatus, out dayTimeAmbientSoundContainer))
			{
				return true;
			}
			if (this._dayTimeAmbientSeasonClips.TryGetValue(ESeasonStatus.Summer, out dayTimeAmbientSoundContainer))
			{
				Debug.Log(string.Format("Can't find proposed container for: {0}, returned default {1}", seasonStatus, ESeasonStatus.Summer));
				return true;
			}
			Debug.Log(string.Format("Can't find any proposed container for: {0}, returned empty container!", seasonStatus));
			dayTimeAmbientSoundContainer = new DayTimeAmbientSoundContainer
			{
				DayAmbientClip = this.method_1(),
				NightAmbientClip = this.method_1()
			};
			return false;
		}

		// Token: 0x06005C40 RID: 23616 RVA: 0x003F2AF4 File Offset: 0x003F0CF4
		public bool TryGetWindClip(ESeasonStatus seasonStatus, EWindSpeed windSpeed, EnvironmentType environment, out AudioClip clip)
		{
			clip = null;
			if (this._windSoundStorage.TryGetClip(seasonStatus, windSpeed, environment, out clip))
			{
				return true;
			}
			if (this._windSoundStorage.TryGetClip(ESeasonStatus.Summer, windSpeed, environment, out clip))
			{
				Debug.Log(string.Format("Can't find proposed clip for: {0} with windSpeed: {1}, returned default {2}", seasonStatus, windSpeed, ESeasonStatus.Summer));
				return true;
			}
			Debug.Log(string.Format("Can't find any proposed clip for: {0} with windSpeed: {1}", seasonStatus, windSpeed));
			clip = this.method_1();
			return false;
		}

		// Token: 0x06005C41 RID: 23617 RVA: 0x003F2B74 File Offset: 0x003F0D74
		public bool TryGetPrecipitationClip(ESeasonStatus seasonStatus, RainController.ERainIntensity intensity, EnvironmentType environment, out AudioClip clip)
		{
			clip = null;
			if (this._precipitationSoundStorageSo.TryGetClip(seasonStatus, intensity, environment, out clip))
			{
				return true;
			}
			if (this._precipitationSoundStorageSo.TryGetClip(ESeasonStatus.Summer, intensity, environment, out clip))
			{
				Debug.Log(string.Format("Can't find proposed clip for: {0} with intensity: {1}, returned default {2}", seasonStatus, intensity, ESeasonStatus.Summer));
				return true;
			}
			Debug.Log(string.Format("Can't find any proposed clip for: {0} with intensity: {1}", seasonStatus, intensity));
			clip = this.method_1();
			return false;
		}

		// Token: 0x06005C42 RID: 23618 RVA: 0x001B5DA1 File Offset: 0x001B3FA1
		public AudioClip method_1()
		{
			return AudioClip.Create("empty_clip", 4096, 1, AudioSettings.outputSampleRate, false);
		}

		// Token: 0x0400518D RID: 20877
		private const ESeasonStatus DEFAULT_SEASON = ESeasonStatus.Summer;

		// Token: 0x0400518E RID: 20878
		[SerializeField]
		private WindSoundStorage _windSoundStorage = new WindSoundStorage();

		// Token: 0x0400518F RID: 20879
		[SerializeField]
		private DayTimeAmbientSeasonClips _dayTimeAmbientSeasonClips = new DayTimeAmbientSeasonClips();

		// Token: 0x04005190 RID: 20880
		[SerializeField]
		private PrecipitationSoundStorageSO _precipitationSoundStorageSo;
	}
}
