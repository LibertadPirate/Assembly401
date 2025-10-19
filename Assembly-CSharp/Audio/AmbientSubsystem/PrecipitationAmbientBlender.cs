using System;
using Audio.AmbientSubsystem.Data;
using Audio.SpatialSystem;
using Comfort.Common;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B4B RID: 2891
	public class PrecipitationAmbientBlender : MonoBehaviour, GInterface101, IDisposable, GInterface98
	{
		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06005B81 RID: 23425 RVA: 0x001B552B File Offset: 0x001B372B
		public float Single_0
		{
			get
			{
				if (!this.roomAmbientData_0.UseVolumeRange)
				{
					return this.float_1;
				}
				return this.float_2;
			}
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06005B82 RID: 23426 RVA: 0x001B5547 File Offset: 0x001B3747
		public RainController.ERainIntensity ERainIntensity_0
		{
			get
			{
				return RainController.IntensityType;
			}
		}

		// Token: 0x06005B83 RID: 23427 RVA: 0x003F0F40 File Offset: 0x003EF140
		public void Init()
		{
			this.seasonAmbientSoundDataSO_0 = MonoBehaviourSingleton<AmbientAudioSystem>.Instance.AmbientSoundData;
			this.action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3573>(new Action<GClass3573>(this.method_1));
			this._precipitationSource.outputAudioMixerGroup = this._outputMixerGroup;
			this._precipitationMixSource.outputAudioMixerGroup = this._outputMixerGroup;
			this.gclass1188_0 = new GClass1188();
			this.ginterface100_0 = new GClass1186(this._precipitationSource, this._precipitationMixSource);
			this.bool_0 = true;
		}

		// Token: 0x06005B84 RID: 23428 RVA: 0x003F0FC4 File Offset: 0x003EF1C4
		public void ManualUpdate(float dt = 0f)
		{
			if (this.roomAmbientData_0.UseVolumeRange && this._environment == EnvironmentType.Indoor)
			{
				this.method_0();
				if (!this.ginterface100_0.IsCrossfadeStarted && Mathf.Abs(this.float_3 - this.Single_0) > this._maxVolumeCheckDelta)
				{
					this.method_2(this._dynamicCrossfadeDuration, this._dynamicBlendSpeed);
					this.float_3 = this.Single_0;
				}
			}
			if (this.bool_0)
			{
				if (this.ERainIntensity_0 != this.erainIntensity_0)
				{
					this.method_2(this._crossfadeDuration, this._defaultBlendSpeed);
					this.erainIntensity_0 = this.ERainIntensity_0;
					return;
				}
			}
		}

		// Token: 0x06005B85 RID: 23429 RVA: 0x003F106C File Offset: 0x003EF26C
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
			this.method_6();
			this.eseasonStatus_0 = targetSeasonStatus;
		}

		// Token: 0x06005B86 RID: 23430 RVA: 0x001B554E File Offset: 0x001B374E
		public void method_0()
		{
			this.float_2 = this.gclass1188_0.CalculateNormalizedVolumeByRange();
		}

		// Token: 0x06005B87 RID: 23431 RVA: 0x003F10D0 File Offset: 0x003EF2D0
		public void method_1(GClass3573 roomChangedEvent)
		{
			ISpatialAudioRoom room = roomChangedEvent.Room;
			this.eaudioRoomTypeMask_0 = ((room != null) ? room.Type : EAudioRoomTypeMask.Outdoor);
			this.roomAmbientData_0 = ((room == null) ? this.roomAmbientData_0 : room.RoomAmbientData);
			EnvironmentType environmentType = this.method_3();
			this.float_1 = ((this._environment == EnvironmentType.Indoor) ? room.RoomAmbientData.PrecipitationVolume : 1f);
			this.gclass1188_0.UpdateRoom(room);
			if (this._environment == environmentType && !Mathf.Approximately(this.float_3, this.Single_0))
			{
				if (!this.roomAmbientData_0.UseVolumeRange)
				{
					this.method_2(this._crossfadeDuration, 1f);
				}
				this.float_3 = this.float_1;
				return;
			}
		}

		// Token: 0x06005B88 RID: 23432 RVA: 0x003F118C File Offset: 0x003EF38C
		public void method_2(float duration = 1f, float speed = 1f)
		{
			this.method_6();
			this.method_4();
			this.ginterface100_0.Stop();
			this.ginterface100_0.StartCrossfade(duration, speed, this.ginterface100_0.CurrentSource.volume, this.Single_0 * this.float_4, true, null);
		}

		// Token: 0x06005B89 RID: 23433 RVA: 0x001B5561 File Offset: 0x001B3761
		public EnvironmentType method_3()
		{
			if (!this.eaudioRoomTypeMask_0.Contains(EAudioRoomTypeMask.Outdoor))
			{
				return EnvironmentType.Indoor;
			}
			return EnvironmentType.Outdoor;
		}

		// Token: 0x06005B8A RID: 23434 RVA: 0x003F11DC File Offset: 0x003EF3DC
		public void method_4()
		{
			AudioSource mixSource = this.ginterface100_0.MixSource;
			if (this.ERainIntensity_0 == RainController.ERainIntensity.None)
			{
				mixSource.clip = null;
				this.int_0 = -1;
				return;
			}
			AudioClip audioClip;
			if (this.method_5(out audioClip))
			{
				mixSource.clip = audioClip;
				this.int_0 = audioClip.GetHashCode();
			}
		}

		// Token: 0x06005B8B RID: 23435 RVA: 0x003F122C File Offset: 0x003EF42C
		public bool method_5(out AudioClip clip)
		{
			int precipitationClip = this.roomAmbientData_0.GetPrecipitationClip(this.eseasonStatus_0, this.ERainIntensity_0, out clip);
			if (precipitationClip == -1)
			{
				return this.seasonAmbientSoundDataSO_0.TryGetPrecipitationClip(this.eseasonStatus_0, this.ERainIntensity_0, this._environment, out clip);
			}
			return precipitationClip != this.int_0;
		}

		// Token: 0x06005B8C RID: 23436 RVA: 0x001B5575 File Offset: 0x001B3775
		public void method_6()
		{
			this.float_4 = this.gclass1103_0.GetRainMult(this._environment, this.ERainIntensity_0);
		}

		// Token: 0x06005B8D RID: 23437 RVA: 0x001B5594 File Offset: 0x001B3794
		public void OnDestroy()
		{
			this.Dispose();
		}

		// Token: 0x06005B8E RID: 23438 RVA: 0x001B559C File Offset: 0x001B379C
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
			GClass1188 gclass = this.gclass1188_0;
			if (gclass == null)
			{
				return;
			}
			gclass.Dispose();
		}

		// Token: 0x040050D6 RID: 20694
		private const float float_0 = 1f;

		// Token: 0x040050D7 RID: 20695
		[Tooltip("For Calculation by Room PrecipitationVolumeRange")]
		[SerializeField]
		private float _dynamicCrossfadeDuration = 1f;

		// Token: 0x040050D8 RID: 20696
		[SerializeField]
		private float _dynamicBlendSpeed = 0.33f;

		// Token: 0x040050D9 RID: 20697
		[Space(10f)]
		[SerializeField]
		private AudioSource _precipitationSource;

		// Token: 0x040050DA RID: 20698
		[SerializeField]
		private AudioSource _precipitationMixSource;

		// Token: 0x040050DB RID: 20699
		[SerializeField]
		private float _defaultBlendSpeed = 0.33f;

		// Token: 0x040050DC RID: 20700
		[SerializeField]
		private float _crossfadeDuration = 1f;

		// Token: 0x040050DD RID: 20701
		[SerializeField]
		private EnvironmentType _environment;

		// Token: 0x040050DE RID: 20702
		[SerializeField]
		private AudioMixerGroup _outputMixerGroup;

		// Token: 0x040050DF RID: 20703
		[SerializeField]
		private float _maxVolumeCheckDelta = 0.05f;

		// Token: 0x040050E0 RID: 20704
		private SeasonAmbientSoundDataSO seasonAmbientSoundDataSO_0;

		// Token: 0x040050E1 RID: 20705
		private GInterface100 ginterface100_0;

		// Token: 0x040050E2 RID: 20706
		private RainController.ERainIntensity erainIntensity_0;

		// Token: 0x040050E3 RID: 20707
		private EAudioRoomTypeMask eaudioRoomTypeMask_0 = EAudioRoomTypeMask.Outdoor;

		// Token: 0x040050E4 RID: 20708
		private float float_1 = 1f;

		// Token: 0x040050E5 RID: 20709
		private float float_2 = 1f;

		// Token: 0x040050E6 RID: 20710
		private float float_3 = 1f;

		// Token: 0x040050E7 RID: 20711
		private GClass1188 gclass1188_0;

		// Token: 0x040050E8 RID: 20712
		private Action action_0;

		// Token: 0x040050E9 RID: 20713
		private bool bool_0;

		// Token: 0x040050EA RID: 20714
		private RoomAmbientData roomAmbientData_0 = new RoomAmbientData();

		// Token: 0x040050EB RID: 20715
		private GClass1096.GClass1103 gclass1103_0 = new GClass1096.GClass1103();

		// Token: 0x040050EC RID: 20716
		private float float_4 = 1f;

		// Token: 0x040050ED RID: 20717
		private ESeasonStatus eseasonStatus_0;

		// Token: 0x040050EE RID: 20718
		private int int_0 = -1;
	}
}
