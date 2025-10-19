using System;
using System.Collections;
using System.Threading;
using Audio.SpatialSystem;
using Audio.SpatialSystem.Data;
using Comfort.Common;
using EFT;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B49 RID: 2889
	public class EnvironmentSoundBlendSystem : MonoBehaviour, GInterface101, IDisposable
	{
		// Token: 0x06005B6B RID: 23403 RVA: 0x003F0958 File Offset: 0x003EEB58
		public void Init()
		{
			this.bool_1 = false;
			CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource_0;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
			}
			this.cancellationTokenSource_0 = new CancellationTokenSource();
			if (Singleton<AudioListenerConsistencyManager>.Instantiated)
			{
				this.transform_0 = Singleton<AudioListenerConsistencyManager>.Instance.transform;
				this.vector3_0 = this.transform_0.position;
				try
				{
					if (this._ambientSoundBlenders.Length == 0)
					{
						this._ambientSoundBlenders = base.GetComponentsInChildren<AmbientSoundBlender>();
					}
					AmbientSoundBlender[] ambientSoundBlenders = this._ambientSoundBlenders;
					for (int i = 0; i < ambientSoundBlenders.Length; i++)
					{
						ambientSoundBlenders[i].Init(MonoBehaviourSingleton<BetterAudio>.Instance.Master);
					}
				}
				catch (Exception arg)
				{
					Debug.LogError(string.Format("Failed to init Ambient Blenders: {0}", arg));
					return;
				}
				this.method_0();
				this.method_1();
				this.action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3573>(new Action<GClass3573>(this.method_2));
				this.action_0 = (Action)Delegate.Combine(this.action_0, GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3568>(new Action<GClass3568>(this.method_6)));
				return;
			}
			Debug.LogError("[ SOUND : AudioListener Transform is null!]");
		}

		// Token: 0x06005B6C RID: 23404 RVA: 0x003F0A74 File Offset: 0x003EEC74
		public void method_0()
		{
			if (!MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
			{
				this.method_12(1f, 0.5f, false);
				this.method_13(0f, 0.5f, true);
				return;
			}
			ISpatialAudioRoom listenerCurrentRoom = MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ListenerCurrentRoom;
			if (listenerCurrentRoom != null && !listenerCurrentRoom.Type.IsOutdoor())
			{
				this.method_12(0f, 0.5f, true);
				this.method_13(1f, 0.5f, true);
				return;
			}
			this.method_12(1f, 0.5f, false);
			this.method_13(0f, 0.5f, true);
		}

		// Token: 0x06005B6D RID: 23405 RVA: 0x003F0B0C File Offset: 0x003EED0C
		public void method_1()
		{
			SpatialAudioSystem instance = MonoBehaviourSingleton<SpatialAudioSystem>.Instance;
			if (instance != null && instance.ListenerCurrentRoom.IsValid)
			{
				ISpatialAudioRoom listenerCurrentRoom = instance.ListenerCurrentRoom;
				this.method_3(listenerCurrentRoom, listenerCurrentRoom.Type, instance.ListenerCurrentOutdoorRoomID);
			}
		}

		// Token: 0x06005B6E RID: 23406 RVA: 0x001B549C File Offset: 0x001B369C
		public void ManualUpdate(float dt = 0f)
		{
		}

		// Token: 0x06005B6F RID: 23407 RVA: 0x003F0B50 File Offset: 0x003EED50
		public void method_2(GClass3573 roomChangedEvent)
		{
			ISpatialAudioRoom room = roomChangedEvent.Room;
			EAudioRoomTypeMask currentRoomType = roomChangedEvent.CurrentRoomType;
			int currentOutdoorRoomID = roomChangedEvent.CurrentOutdoorRoomID;
			this.method_3(room, currentRoomType, currentOutdoorRoomID);
		}

		// Token: 0x06005B70 RID: 23408 RVA: 0x003F0B7C File Offset: 0x003EED7C
		public void method_3(ISpatialAudioRoom room, EAudioRoomTypeMask roomType, int outdoorRoomID)
		{
			if (this.eaudioRoomTypeMask_0.IsIndoor() && roomType.IsOutdoor())
			{
				this.eaudioRoomTypeMask_0 = roomType;
				this.int_1 = outdoorRoomID;
				this.method_4();
				return;
			}
			if (this.int_1 == outdoorRoomID && this.eaudioRoomTypeMask_0.IsIndoor() && roomType.IsIndoor())
			{
				this.float_3 = room.RoomAmbientData.OutdoorAmbientVolume;
				this.int_2 = (int)room.ID;
				return;
			}
			this.int_1 = outdoorRoomID;
			this.eaudioRoomTypeMask_0 = roomType;
			if (this.eaudioRoomTypeMask_0.IsOutdoor())
			{
				return;
			}
			this.gclass1187_0.Dispose();
			this.method_5();
			this.method_14(ref this.coroutine_0);
			this.method_8(room);
		}

		// Token: 0x06005B71 RID: 23409 RVA: 0x003F0C34 File Offset: 0x003EEE34
		public void method_4()
		{
			this.float_3 = 1f;
			this.method_14(ref this.coroutine_0);
			AmbientSoundBlender[] ambientSoundBlenders = this._ambientSoundBlenders;
			for (int i = 0; i < ambientSoundBlenders.Length; i++)
			{
				ambientSoundBlenders[i].BlendToOutdoor();
			}
			this.float_2 = 1f;
			this.gclass1187_0.Dispose();
		}

		// Token: 0x06005B72 RID: 23410 RVA: 0x003F0C8C File Offset: 0x003EEE8C
		public void method_5()
		{
			GClass1123 gclass;
			if (!GClass3670.TryGetData<GClass1123>(out gclass))
			{
				return;
			}
			PortalData[] array;
			if (gclass.TryGetOutdoorPortalData(this.int_1, out array))
			{
				this.portalData_0 = array;
				short[] array2;
				if (gclass.TryGetIndoorRoomsIdsByOutRoomID(this.int_1, out array2))
				{
					this.short_0 = array2;
				}
			}
		}

		// Token: 0x06005B73 RID: 23411 RVA: 0x001B549E File Offset: 0x001B369E
		public void method_6(GClass3568 stateEvent)
		{
			if (stateEvent.PortalState != BaseSpatialAudioPortal.PortalState.InProgressClose)
			{
				if (stateEvent.PortalState != BaseSpatialAudioPortal.PortalState.InProgressOpen)
				{
					this.method_7((int)stateEvent.PortalID);
					return;
				}
			}
		}

		// Token: 0x06005B74 RID: 23412 RVA: 0x003F0CD4 File Offset: 0x003EEED4
		public void method_7(int portalID)
		{
			GClass1123 gclass;
			if (!GClass3670.TryGetData<GClass1123>(out gclass))
			{
				return;
			}
			if (!gclass.TryUpdateConcretePortalData(portalID))
			{
				return;
			}
			PortalData[] array;
			if (gclass.TryGetOutdoorPortalData(this.int_1, out array))
			{
				this.portalData_0 = array;
			}
			this.bool_0 = true;
		}

		// Token: 0x06005B75 RID: 23413 RVA: 0x003F0D14 File Offset: 0x003EEF14
		public void method_8(ISpatialAudioRoom newRoom)
		{
			if (this.transform_0 == null)
			{
				return;
			}
			GClass1123 gclass;
			if (this.int_3 != this.int_1 && GClass3670.TryGetData<GClass1123>(out gclass))
			{
				gclass.FullUpdatePortalsData(this.int_1);
				this.int_3 = this.int_1;
			}
			AmbientSoundBlender[] ambientSoundBlenders = this._ambientSoundBlenders;
			for (int i = 0; i < ambientSoundBlenders.Length; i++)
			{
				ambientSoundBlenders[i].BlendToIndoor();
			}
			this.int_2 = (int)newRoom.ID;
			this.coroutine_0 = base.StartCoroutine(this.method_9(newRoom, this.cancellationTokenSource_0.Token));
		}

		// Token: 0x06005B76 RID: 23414 RVA: 0x001B54C1 File Offset: 0x001B36C1
		public IEnumerator method_9(ISpatialAudioRoom room, CancellationToken cancellationToken)
		{
			EnvironmentSoundBlendSystem.Class819 @class = new EnvironmentSoundBlendSystem.Class819(0);
			@class.environmentSoundBlendSystem_0 = this;
			@class.room = room;
			@class.cancellationToken = cancellationToken;
			return @class;
		}

		// Token: 0x06005B77 RID: 23415 RVA: 0x003F0DA8 File Offset: 0x003EEFA8
		public void method_10(in GStruct108 optimalPortalData, float maxOutdoorVolume, float dt)
		{
			AmbientSoundBlender[] ambientSoundBlenders = this._ambientSoundBlenders;
			for (int i = 0; i < ambientSoundBlenders.Length; i++)
			{
				ambientSoundBlenders[i].CalculateAndApplyMixerParameters(optimalPortalData, this.transform_0.position, maxOutdoorVolume, dt);
			}
		}

		// Token: 0x06005B78 RID: 23416 RVA: 0x001B54DE File Offset: 0x001B36DE
		public bool method_11()
		{
			if (GClass940.IsPositionIdentical(this.transform_0.position, this.vector3_0, 0.2f))
			{
				return true;
			}
			this.vector3_0 = this.transform_0.position;
			return false;
		}

		// Token: 0x06005B79 RID: 23417 RVA: 0x003F0DE0 File Offset: 0x003EEFE0
		public void method_12(float value, float targetBlendDuration = 0.5f, bool force = true)
		{
			AmbientSoundBlender[] ambientSoundBlenders = this._ambientSoundBlenders;
			for (int i = 0; i < ambientSoundBlenders.Length; i++)
			{
				ambientSoundBlenders[i].SetOutdoorMixerParams(value, targetBlendDuration, force);
			}
			this.float_2 = value;
		}

		// Token: 0x06005B7A RID: 23418 RVA: 0x003F0E14 File Offset: 0x003EF014
		public void method_13(float value, float targetBlendDuration = 0.5f, bool force = true)
		{
			AmbientSoundBlender[] ambientSoundBlenders = this._ambientSoundBlenders;
			for (int i = 0; i < ambientSoundBlenders.Length; i++)
			{
				ambientSoundBlenders[i].SetIndoorMixerParams(value, targetBlendDuration, force);
			}
		}

		// Token: 0x06005B7B RID: 23419 RVA: 0x001B5511 File Offset: 0x001B3711
		public void method_14(ref Coroutine coroutine)
		{
			if (coroutine == null)
			{
				return;
			}
			base.StopCoroutine(coroutine);
			coroutine = null;
		}

		// Token: 0x06005B7C RID: 23420 RVA: 0x001B5523 File Offset: 0x001B3723
		public void OnDestroy()
		{
			this.Dispose();
		}

		// Token: 0x06005B7D RID: 23421 RVA: 0x003F0E44 File Offset: 0x003EF044
		public void Dispose()
		{
			if (this.bool_1)
			{
				return;
			}
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
			CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource_0;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
			}
			this.cancellationTokenSource_0 = null;
			this.method_14(ref this.coroutine_0);
			AmbientSoundBlender[] ambientSoundBlenders = this._ambientSoundBlenders;
			for (int i = 0; i < ambientSoundBlenders.Length; i++)
			{
				ambientSoundBlenders[i].Dispose();
			}
			GClass1187 gclass = this.gclass1187_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			this.bool_1 = true;
		}

		// Token: 0x040050C1 RID: 20673
		private const int int_0 = 0;

		// Token: 0x040050C2 RID: 20674
		private const float float_0 = 1f;

		// Token: 0x040050C3 RID: 20675
		private const float float_1 = 0f;

		// Token: 0x040050C4 RID: 20676
		[SerializeField]
		private AmbientSoundBlender[] _ambientSoundBlenders = Array.Empty<AmbientSoundBlender>();

		// Token: 0x040050C5 RID: 20677
		[SerializeField]
		private float _listenerHeightWeight = 0.5f;

		// Token: 0x040050C6 RID: 20678
		private readonly GClass1187 gclass1187_0 = new GClass1187();

		// Token: 0x040050C7 RID: 20679
		private Coroutine coroutine_0;

		// Token: 0x040050C8 RID: 20680
		private Transform transform_0;

		// Token: 0x040050C9 RID: 20681
		private Vector3 vector3_0;

		// Token: 0x040050CA RID: 20682
		private Action action_0;

		// Token: 0x040050CB RID: 20683
		private EAudioRoomTypeMask eaudioRoomTypeMask_0 = EAudioRoomTypeMask.Outdoor;

		// Token: 0x040050CC RID: 20684
		private float float_2;

		// Token: 0x040050CD RID: 20685
		private int int_1 = -1;

		// Token: 0x040050CE RID: 20686
		private int int_2 = -1;

		// Token: 0x040050CF RID: 20687
		private int int_3 = -1;

		// Token: 0x040050D0 RID: 20688
		private PortalData[] portalData_0 = Array.Empty<PortalData>();

		// Token: 0x040050D1 RID: 20689
		private short[] short_0 = Array.Empty<short>();

		// Token: 0x040050D2 RID: 20690
		private bool bool_0;

		// Token: 0x040050D3 RID: 20691
		private CancellationTokenSource cancellationTokenSource_0;

		// Token: 0x040050D4 RID: 20692
		private float float_3 = 1f;

		// Token: 0x040050D5 RID: 20693
		private bool bool_1;
	}
}
