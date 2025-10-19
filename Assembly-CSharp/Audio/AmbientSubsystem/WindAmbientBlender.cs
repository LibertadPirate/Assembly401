using System;
using Audio.AmbientSubsystem.Data;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT.Weather;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B4D RID: 2893
	public class WindAmbientBlender : MonoBehaviour, GInterface101, IDisposable, GInterface98
	{
		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06005B95 RID: 23445 RVA: 0x001B5635 File Offset: 0x001B3835
		public static Vector2 Vector2_0
		{
			get
			{
				WeatherController instance = WeatherController.Instance;
				if (instance == null)
				{
					return Vector2.zero;
				}
				return instance.WeatherCurve.Wind;
			}
		}

		// Token: 0x06005B96 RID: 23446 RVA: 0x003F13A0 File Offset: 0x003EF5A0
		public void Init()
		{
			this.seasonAmbientSoundDataSO_0 = MonoBehaviourSingleton<AmbientAudioSystem>.Instance.AmbientSoundData;
			this.action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3573>(new Action<GClass3573>(this.method_2));
			this._windSource.outputAudioMixerGroup = this._outputMixerGroup;
			this._windMixSource.outputAudioMixerGroup = this._outputMixerGroup;
			this.ginterface100_0 = new GClass1186(this._windSource, this._windMixSource);
			this.method_0(true);
		}

		// Token: 0x06005B97 RID: 23447 RVA: 0x001B5650 File Offset: 0x001B3850
		public void ManualUpdate(float dt)
		{
			this.method_0(false);
		}

		// Token: 0x06005B98 RID: 23448 RVA: 0x003F141C File Offset: 0x003EF61C
		public void method_0(bool force = false)
		{
			this.float_6 = this.method_10();
			if (!force && !this.method_1())
			{
				return;
			}
			Debug.Log(string.Format("[SOUND: start wind coroutine, current magnitude: {0}]", this.float_6));
			if (this.method_3(force))
			{
				this.float_7 = this.float_6;
			}
		}

		// Token: 0x06005B99 RID: 23449 RVA: 0x001B5659 File Offset: 0x001B3859
		public bool method_1()
		{
			return Mathf.Abs(this.float_6 - this.float_7) > 0.05f;
		}

		// Token: 0x06005B9A RID: 23450 RVA: 0x003F1470 File Offset: 0x003EF670
		public void method_2(GClass3573 roomChangedEvent)
		{
			EAudioRoomTypeMask currentRoomType = roomChangedEvent.CurrentRoomType;
			this.environmentType_0 = (currentRoomType.IsIndoor() ? EnvironmentType.Indoor : EnvironmentType.Outdoor);
			if (this.environmentType_0 == this.environmentType_1)
			{
				return;
			}
			this.environmentType_1 = this.environmentType_0;
		}

		// Token: 0x06005B9B RID: 23451 RVA: 0x003F14B4 File Offset: 0x003EF6B4
		public bool method_3(bool force = false)
		{
			if (this.ginterface100_0.IsCrossfadeStarted && !force)
			{
				return false;
			}
			this.method_5();
			this.ginterface100_0.Stop();
			this.method_4();
			this.ginterface100_0.StartCrossfade(this._crossfadeDuration, this._defaultBlendSpeed, this.ginterface100_0.CurrentSource.volume, this.method_7(), true, null);
			return true;
		}

		// Token: 0x06005B9C RID: 23452 RVA: 0x003F151C File Offset: 0x003EF71C
		public void method_4()
		{
			AudioSource mixSource = this.ginterface100_0.MixSource;
			AudioClip clip;
			if (this.method_6(out clip))
			{
				mixSource.clip = clip;
			}
		}

		// Token: 0x06005B9D RID: 23453 RVA: 0x003F1548 File Offset: 0x003EF748
		public void method_5()
		{
			EWindSpeed windSpeed = this.method_8();
			this.float_5 = this.gclass1103_0.GetWindMult(windSpeed);
			GlobalEventHandlerClass.CreateEvent<GClass3569>().Invoke(windSpeed);
		}

		// Token: 0x06005B9E RID: 23454 RVA: 0x001B5674 File Offset: 0x001B3874
		public bool method_6(out AudioClip clip)
		{
			return this.seasonAmbientSoundDataSO_0.TryGetWindClip(MonoBehaviourSingleton<AmbientAudioSystem>.Instance.CurrentSeasonStatus, this.method_8(), EnvironmentType.Outdoor, out clip);
		}

		// Token: 0x06005B9F RID: 23455 RVA: 0x001B5693 File Offset: 0x001B3893
		public float method_7()
		{
			return Mathf.Clamp(this.method_9(), 0.2f, 1f) * this.float_5;
		}

		// Token: 0x06005BA0 RID: 23456 RVA: 0x003F157C File Offset: 0x003EF77C
		public EWindSpeed method_8()
		{
			EWindSpeed result = EWindSpeed.Light;
			float num = this.method_9();
			if (num <= 0.2f)
			{
				result = EWindSpeed.Light;
			}
			else if (num <= 0.4f)
			{
				result = EWindSpeed.Moderate;
			}
			else if (num > 0.4f)
			{
				result = EWindSpeed.Strong;
			}
			return result;
		}

		// Token: 0x06005BA1 RID: 23457 RVA: 0x003F15B8 File Offset: 0x003EF7B8
		public float method_9()
		{
			return Mathf.Clamp(WindAmbientBlender.Vector2_0.magnitude, 0.1f, 1f);
		}

		// Token: 0x06005BA2 RID: 23458 RVA: 0x003F15E4 File Offset: 0x003EF7E4
		public float method_10()
		{
			return WindAmbientBlender.Vector2_0.sqrMagnitude;
		}

		// Token: 0x06005BA3 RID: 23459 RVA: 0x001B56B1 File Offset: 0x001B38B1
		public void OnDestroy()
		{
			this.Dispose();
		}

		// Token: 0x06005BA4 RID: 23460 RVA: 0x001B56B9 File Offset: 0x001B38B9
		public void Dispose()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
			GInterface100 ginterface = this.ginterface100_0;
			if (ginterface != null)
			{
				ginterface.Stop();
			}
			this.ginterface100_0 = null;
		}

		// Token: 0x06005BA5 RID: 23461 RVA: 0x003F1600 File Offset: 0x003EF800
		public void SetSeasonStatus(ESeasonStatus targetSeasonStatus)
		{
			try
			{
				this.gclass1103_0 = Singleton<GClass1706>.Instance.AudioSettings.EnvironmentSettings.GetSeasonSettings(targetSeasonStatus);
			}
			catch (Exception arg)
			{
				GClass722.Instance.LogError(string.Format("Can't get ClientSettingsConfig SeasonAmbientSettings, using default values: {0}", arg), Array.Empty<object>());
			}
			this.method_0(true);
		}

		// Token: 0x040050F2 RID: 20722
		private const float float_0 = 0.05f;

		// Token: 0x040050F3 RID: 20723
		private const float float_1 = 0.1f;

		// Token: 0x040050F4 RID: 20724
		private const float float_2 = 1f;

		// Token: 0x040050F5 RID: 20725
		private const float float_3 = 0.2f;

		// Token: 0x040050F6 RID: 20726
		private const float float_4 = 1f;

		// Token: 0x040050F7 RID: 20727
		[SerializeField]
		private AudioSource _windSource;

		// Token: 0x040050F8 RID: 20728
		[SerializeField]
		private AudioSource _windMixSource;

		// Token: 0x040050F9 RID: 20729
		[SerializeField]
		private AudioMixerGroup _outputMixerGroup;

		// Token: 0x040050FA RID: 20730
		[SerializeField]
		private float _defaultBlendSpeed = 0.33f;

		// Token: 0x040050FB RID: 20731
		[SerializeField]
		private float _crossfadeDuration = 1f;

		// Token: 0x040050FC RID: 20732
		private float float_5 = 1f;

		// Token: 0x040050FD RID: 20733
		private SeasonAmbientSoundDataSO seasonAmbientSoundDataSO_0;

		// Token: 0x040050FE RID: 20734
		private GInterface100 ginterface100_0;

		// Token: 0x040050FF RID: 20735
		private EnvironmentType environmentType_0;

		// Token: 0x04005100 RID: 20736
		private EnvironmentType environmentType_1;

		// Token: 0x04005101 RID: 20737
		private float float_6;

		// Token: 0x04005102 RID: 20738
		private float float_7 = -1f;

		// Token: 0x04005103 RID: 20739
		private GClass1096.GClass1103 gclass1103_0 = new GClass1096.GClass1103();

		// Token: 0x04005104 RID: 20740
		private Action action_0;
	}
}
