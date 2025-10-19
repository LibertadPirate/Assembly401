using System;
using System.Collections;
using Audio.AmbientSubsystem.Data;
using Comfort.Common;
using EFT;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B3F RID: 2879
	public class DayTimeAmbientBlender : MonoBehaviour, GInterface101, IDisposable, GInterface98, GInterface103
	{
		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06005B39 RID: 23353 RVA: 0x001B51CE File Offset: 0x001B33CE
		public float Single_0
		{
			get
			{
				if (this.EDayTime_0 != EDayTime.Day)
				{
					return this._dayTimeRange.y;
				}
				return this._dayTimeRange.x;
			}
		}

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06005B3A RID: 23354 RVA: 0x001B51F0 File Offset: 0x001B33F0
		public float Single_1
		{
			get
			{
				return this.method_6();
			}
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06005B3B RID: 23355 RVA: 0x001B51F8 File Offset: 0x001B33F8
		public EDayTime EDayTime_0
		{
			get
			{
				if (!this.method_5(this.Single_1))
				{
					return EDayTime.Night;
				}
				return EDayTime.Day;
			}
		}

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06005B3C RID: 23356 RVA: 0x001B520B File Offset: 0x001B340B
		public float Single_2
		{
			get
			{
				if (this.EDayTime_0 != EDayTime.Day)
				{
					return this._dayToNightBlendDuration;
				}
				return this._nightToDayBlendDuration;
			}
		}

		// Token: 0x06005B3D RID: 23357 RVA: 0x003EFF74 File Offset: 0x003EE174
		public void Init()
		{
			this.seasonAmbientSoundDataSO_0 = MonoBehaviourSingleton<AmbientAudioSystem>.Instance.AmbientSoundData;
			this.edayTime_0 = this.EDayTime_0;
			this.audioMixer_0 = MonoBehaviourSingleton<BetterAudio>.Instance.Master;
			EDayTimeBlendState state = (this.EDayTime_0 == EDayTime.Day) ? EDayTimeBlendState.DayBlendEnd : EDayTimeBlendState.NightBlendEnd;
			this.method_0();
			GlobalEventHandlerClass.CreateEvent<GClass3571>().Invoke(state);
		}

		// Token: 0x06005B3E RID: 23358 RVA: 0x003EFFCC File Offset: 0x003EE1CC
		public void method_0()
		{
			float blendValue = (this.EDayTime_0 == EDayTime.Day) ? 0f : 1f;
			this.method_4(blendValue);
		}

		// Token: 0x06005B3F RID: 23359 RVA: 0x001B5223 File Offset: 0x001B3423
		public void ManualUpdate(float dt = 0f)
		{
			if (this.EDayTime_0 != this.edayTime_0)
			{
				this.method_1();
			}
		}

		// Token: 0x06005B40 RID: 23360 RVA: 0x003EFFF8 File Offset: 0x003EE1F8
		public void method_1()
		{
			Debug.Log(string.Format("[SOUND : START DAYTIME BLEND, CURRENT STATE: {0}, CURRENT HOUR: {1}]", this.EDayTime_0, this.Single_1));
			this.method_7(ref this.coroutine_0);
			this.edayTime_0 = this.EDayTime_0;
			if (Mathf.Abs(this.Single_1 - this.Single_0) > this.Single_2)
			{
				EDayTimeBlendState state = (this.EDayTime_0 == EDayTime.Day) ? EDayTimeBlendState.DayBlendEnd : EDayTimeBlendState.NightBlendEnd;
				this.method_0();
				GlobalEventHandlerClass.CreateEvent<GClass3571>().Invoke(state);
				return;
			}
			this.coroutine_0 = base.StartCoroutine(this.method_2());
		}

		// Token: 0x06005B41 RID: 23361 RVA: 0x001B5239 File Offset: 0x001B3439
		public IEnumerator method_2()
		{
			DayTimeAmbientBlender.Class818 @class = new DayTimeAmbientBlender.Class818(0);
			@class.dayTimeAmbientBlender_0 = this;
			return @class;
		}

		// Token: 0x06005B42 RID: 23362 RVA: 0x001B5248 File Offset: 0x001B3448
		public float method_3()
		{
			return Mathf.InverseLerp(this.Single_0, this.float_0, this.Single_1);
		}

		// Token: 0x06005B43 RID: 23363 RVA: 0x003F0090 File Offset: 0x003EE290
		public void method_4(float blendValue)
		{
			GClass1174 gclass;
			if (!GClass3670.TryGetData<GClass1174>(out gclass))
			{
				return;
			}
			float value = GClass2313.ConvertNormalizedVolumeToDB(1f - blendValue);
			float value2 = GClass2313.ConvertNormalizedVolumeToDB(blendValue);
			this.audioMixer_0.SetFloat(gclass.AmbientOutDayEffectsVolume, value);
			this.audioMixer_0.SetFloat(gclass.AmbientOutNightEffectsVolume, value2);
			this.audioMixer_0.SetFloat(gclass.AmbientOutDayMixerVolume, value);
			this.audioMixer_0.SetFloat(gclass.AmbientOutNightMixerVolume, value2);
			this.audioMixer_0.SetFloat(gclass.AmbientInDayMixerVolume, value);
			this.audioMixer_0.SetFloat(gclass.AmbientInNightMixerVolume, value2);
		}

		// Token: 0x06005B44 RID: 23364 RVA: 0x003F0130 File Offset: 0x003EE330
		public bool method_5(float value)
		{
			return value >= Mathf.Min(this._dayTimeRange.x, this._dayTimeRange.y) && value <= Mathf.Max(this._dayTimeRange.x, this._dayTimeRange.y);
		}

		// Token: 0x06005B45 RID: 23365 RVA: 0x003F0180 File Offset: 0x003EE380
		public float method_6()
		{
			GameWorld instance = Singleton<GameWorld>.Instance;
			if (!(instance == null) && instance.GameDateTime != null)
			{
				return (float)instance.GameDateTime.DateTime_1.TimeOfDay.TotalHours;
			}
			return 12f;
		}

		// Token: 0x06005B46 RID: 23366 RVA: 0x001B5261 File Offset: 0x001B3461
		public void OnDestroy()
		{
			this.Dispose();
		}

		// Token: 0x06005B47 RID: 23367 RVA: 0x001B5269 File Offset: 0x001B3469
		public void method_7(ref Coroutine coroutine)
		{
			if (coroutine == null)
			{
				return;
			}
			base.StopCoroutine(coroutine);
			coroutine = null;
		}

		// Token: 0x06005B48 RID: 23368 RVA: 0x001B527B File Offset: 0x001B347B
		public void Dispose()
		{
			this.method_7(ref this.coroutine_0);
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
		}

		// Token: 0x06005B49 RID: 23369 RVA: 0x003F01C8 File Offset: 0x003EE3C8
		public void SetSeasonStatus(ESeasonStatus targetSeasonStatus)
		{
			DayTimeAmbientSoundContainer dayTimeAmbientSoundContainer;
			if (this.seasonAmbientSoundDataSO_0.TryGetDayTimeSoundContainer(targetSeasonStatus, out dayTimeAmbientSoundContainer))
			{
				this._outdoorAmbientDaySource.clip = dayTimeAmbientSoundContainer.DayAmbientClip;
				this._outdoorAmbientNightSource.clip = dayTimeAmbientSoundContainer.NightAmbientClip;
				this._outdoorAmbientDaySource.Play();
				this._outdoorAmbientNightSource.Play();
				return;
			}
			Debug.Log("[SOUND : can't handle ambient sounds on GO: " + base.gameObject.name + "]");
		}

		// Token: 0x06005B4A RID: 23370 RVA: 0x001B52A1 File Offset: 0x001B34A1
		public void ChangeSoundContainer(DayTimeAmbientSoundContainer soundContainer)
		{
			this.method_8(this._outdoorAmbientDaySource, soundContainer.DayAmbientClip);
			this.method_8(this._outdoorAmbientNightSource, soundContainer.NightAmbientClip);
		}

		// Token: 0x06005B4B RID: 23371 RVA: 0x001B52C7 File Offset: 0x001B34C7
		public void method_8(AudioSource source, AudioClip clip)
		{
			if (clip == null)
			{
				return;
			}
			if (source.isPlaying)
			{
				source.Stop();
			}
			source.clip = clip;
		}

		// Token: 0x04005080 RID: 20608
		[SerializeField]
		private AudioSource _outdoorAmbientDaySource;

		// Token: 0x04005081 RID: 20609
		[SerializeField]
		private AudioSource _outdoorAmbientNightSource;

		// Token: 0x04005082 RID: 20610
		[SerializeField]
		private Vector2 _dayTimeRange = new Vector2(5.15f, 21.15f);

		// Token: 0x04005083 RID: 20611
		[SerializeField]
		private float _dayToNightBlendDuration = 1.3f;

		// Token: 0x04005084 RID: 20612
		[SerializeField]
		private float _nightToDayBlendDuration = 0.45f;

		// Token: 0x04005085 RID: 20613
		private SeasonAmbientSoundDataSO seasonAmbientSoundDataSO_0;

		// Token: 0x04005086 RID: 20614
		private AudioMixer audioMixer_0;

		// Token: 0x04005087 RID: 20615
		private EDayTime edayTime_0;

		// Token: 0x04005088 RID: 20616
		private Coroutine coroutine_0;

		// Token: 0x04005089 RID: 20617
		private float float_0;

		// Token: 0x0400508A RID: 20618
		private Action action_0;
	}
}
