using System;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using EFT;
using EFT.Weather;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B34 RID: 2868
	public class WeatherRandomAmbientSoundPlayer : BaseRandomAmbientSoundPlayer, GInterface98, GInterface99, GInterface97
	{
		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06005AFB RID: 23291 RVA: 0x001B4E43 File Offset: 0x001B3043
		// (set) Token: 0x06005AFC RID: 23292 RVA: 0x001B4E4B File Offset: 0x001B304B
		public override SoundBank CurrentBank { get; set; }

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06005AFD RID: 23293 RVA: 0x001B4E54 File Offset: 0x001B3054
		public EnvironmentType EnvironmentType_0
		{
			get
			{
				if (!this.eaudioRoomTypeMask_0.IsIndoor())
				{
					return EnvironmentType.Outdoor;
				}
				return EnvironmentType.Indoor;
			}
		}

		// Token: 0x06005AFE RID: 23294 RVA: 0x003EF944 File Offset: 0x003EDB44
		public override void Awake()
		{
			base.Awake();
			GlobalEventHandlerClass instance = GlobalEventHandlerClass.Instance;
			this.action_3 = instance.SubscribeOnEvent<GClass3573>(new Action<GClass3573>(this.method_7));
		}

		// Token: 0x06005AFF RID: 23295 RVA: 0x003EF978 File Offset: 0x003EDB78
		public void ApplyPrecipitationsIntensity(RainController.ERainIntensity targetIntensity)
		{
			if (this.erainIntensity_0 == targetIntensity)
			{
				return;
			}
			this.erainIntensity_0 = targetIntensity;
			bool flag = this.method_5();
			if (this.erainIntensity_0 == RainController.ERainIntensity.None)
			{
				base.UpdateFadeOutTime(this._fadeOutSecRangeOnPrecipitationStop.Random(false));
				this.Stop(false);
				return;
			}
			if (!base.IsPlaying && flag)
			{
				base.Play();
			}
		}

		// Token: 0x06005B00 RID: 23296 RVA: 0x001B4E66 File Offset: 0x001B3066
		public void ApplyWindSpeed(EWindSpeed targetWindSpeed)
		{
			if (this.ewindSpeed_0 == targetWindSpeed)
			{
				return;
			}
			this.ewindSpeed_0 = targetWindSpeed;
			this.method_5();
		}

		// Token: 0x06005B01 RID: 23297 RVA: 0x001B4E80 File Offset: 0x001B3080
		public void SetSeasonStatus(ESeasonStatus targetSeasonStatus)
		{
			if (this.eseasonStatus_0 == targetSeasonStatus)
			{
				return;
			}
			this.eseasonStatus_0 = targetSeasonStatus;
			this.method_5();
		}

		// Token: 0x06005B02 RID: 23298 RVA: 0x003EF9D4 File Offset: 0x003EDBD4
		public bool method_5()
		{
			WeatherSoundData<SoundBank> weatherSoundData;
			if (this.method_6(out weatherSoundData))
			{
				this.ChangeSoundBank(weatherSoundData.soundContent);
				return true;
			}
			return false;
		}

		// Token: 0x06005B03 RID: 23299 RVA: 0x001B4E9A File Offset: 0x001B309A
		public override void ChangeSoundBank(SoundBank newSoundBank)
		{
			this.Stop(true);
			this.CurrentBank = newSoundBank;
			base.Play();
		}

		// Token: 0x06005B04 RID: 23300 RVA: 0x001B4EB0 File Offset: 0x001B30B0
		public override AudioClip GetClip()
		{
			if (this.CurrentBank == null)
			{
				return base.EmptyClip;
			}
			return this.CurrentBank.PickSingleClip((int)((this.CurrentBank.Environments.Length > 1) ? this.EnvironmentType_0 : EnvironmentType.Outdoor));
		}

		// Token: 0x06005B05 RID: 23301 RVA: 0x003EF9FC File Offset: 0x003EDBFC
		public override float GetRandomDelay()
		{
			WeatherSoundData<SoundBank> weatherSoundData;
			if (this.method_6(out weatherSoundData))
			{
				return weatherSoundData.randomDelayRange.Random(false);
			}
			return base.GetRandomDelay();
		}

		// Token: 0x06005B06 RID: 23302 RVA: 0x003EFA28 File Offset: 0x003EDC28
		public bool method_6(out WeatherSoundData<SoundBank> weatherData)
		{
			weatherData = null;
			WeatherSoundDataContainer<SoundBank> weatherSoundDataContainer = null;
			if (this.enabledSeasons)
			{
				this._seasonWeatherSoundData.TryGetValue(this.eseasonStatus_0, out weatherSoundDataContainer);
			}
			else
			{
				weatherSoundDataContainer = this._commonWeatherSoundData;
			}
			return weatherSoundDataContainer != null && weatherSoundDataContainer.TryGetCurrentWeatherData(this.ewindSpeed_0, this.erainIntensity_0, out weatherData);
		}

		// Token: 0x06005B07 RID: 23303 RVA: 0x001B4EEB File Offset: 0x001B30EB
		public void method_7(GClass3573 roomChangedEvent)
		{
			if (!this.eaudioRoomTypeMask_0.Is(roomChangedEvent.CurrentRoomType))
			{
				this.eaudioRoomTypeMask_0 = roomChangedEvent.CurrentRoomType;
			}
		}

		// Token: 0x06005B08 RID: 23304 RVA: 0x001B4F0C File Offset: 0x001B310C
		public override void OnDestroy()
		{
			Action action = this.action_3;
			if (action != null)
			{
				action();
			}
			this.action_3 = null;
			base.OnDestroy();
		}

		// Token: 0x04005055 RID: 20565
		[HideInInspector]
		[Space]
		public bool enabledSeasons;

		// Token: 0x04005056 RID: 20566
		[SerializeField]
		private Vector2 _fadeOutSecRangeOnPrecipitationStop = new Vector2(1f, 5f);

		// Token: 0x04005057 RID: 20567
		[SerializeField]
		[HideInInspector]
		private WeatherRandomAmbientSoundPlayer.SeasonWeatherSoundData _seasonWeatherSoundData = new WeatherRandomAmbientSoundPlayer.SeasonWeatherSoundData();

		// Token: 0x04005058 RID: 20568
		[SerializeField]
		[HideInInspector]
		private WeatherSoundDataContainer<SoundBank> _commonWeatherSoundData = new WeatherSoundDataContainer<SoundBank>();

		// Token: 0x04005059 RID: 20569
		private RainController.ERainIntensity erainIntensity_0;

		// Token: 0x0400505A RID: 20570
		private EWindSpeed ewindSpeed_0 = EWindSpeed.Hurricane;

		// Token: 0x0400505B RID: 20571
		private EAudioRoomTypeMask eaudioRoomTypeMask_0 = EAudioRoomTypeMask.Outdoor;

		// Token: 0x0400505C RID: 20572
		private ESeasonStatus eseasonStatus_0;

		// Token: 0x0400505D RID: 20573
		private Action action_3;

		// Token: 0x0400505E RID: 20574
		[CompilerGenerated]
		private SoundBank soundBank_0;

		// Token: 0x020026C8 RID: 9928
		[Serializable]
		public class SeasonWeatherSoundData : SerializableEnumDictionary<ESeasonStatus, WeatherSoundDataContainer<SoundBank>>
		{
		}
	}
}
