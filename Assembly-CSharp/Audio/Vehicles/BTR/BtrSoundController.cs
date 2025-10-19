using System;
using System.Collections;
using System.Collections.Generic;
using Audio.Data;
using Audio.RadioSystem;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT;
using EFT.GlobalEvents;
using EFT.Vehicle;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.Vehicles.BTR
{
	// Token: 0x02000A58 RID: 2648
	[Serializable]
	public class BtrSoundController : MonoBehaviour
	{
		// Token: 0x06005545 RID: 21829 RVA: 0x003DC218 File Offset: 0x003DA418
		public void Initialize(BTRView btrView, float goInDurationMs, float goOutDurationMs)
		{
			this._btrView = btrView;
			this._goInDurationSeconds = goInDurationMs / 1000f;
			this._goOutDurationSeconds = goOutDurationMs / 1000f;
			if (!(this._outdoorSoundContext == null) && !(this._indoorSoundContext == null))
			{
				this._contextByEnvironment.Clear();
				this._contextByEnvironment[EnvironmentType.Indoor] = this._indoorSoundContext;
				this._contextByEnvironment[EnvironmentType.Outdoor] = this._outdoorSoundContext;
				foreach (KeyValuePair<EnvironmentType, VehicleMovementSoundContext> keyValuePair in this._contextByEnvironment)
				{
					EnvironmentType environmentType;
					VehicleMovementSoundContext vehicleMovementSoundContext;
					keyValuePair.Deconstruct(out environmentType, out vehicleMovementSoundContext);
					VehicleMovementSoundContext vehicleMovementSoundContext2 = vehicleMovementSoundContext;
					vehicleMovementSoundContext2.Init();
					vehicleMovementSoundContext2.method_7(EVehicleMovementStatus.Started);
					vehicleMovementSoundContext2.SetSpatialBlend(1f);
				}
				this._phraseController = new GClass1117(this._btrDriverSoundContainer, this._driverTransform);
				this.method_5();
				this.TransitToEnvironment(EnvironmentType.Outdoor, false, null);
				this._airHornSource = MonoBehaviourSingleton<BetterAudio>.Instance.GetSource(BetterAudio.AudioSourceGroupType.Environment, true, true);
				this._airHornSource.SetActive(true);
				this._airHornSource.SetParent(this._driverTransform, false);
				this._btrIndoorRoom.Initialize();
				if (this._broadcastPlayer != null && Singleton<GameWorld>.Instantiated)
				{
					ClientBroadcastSyncControllerClass clientBroadcastSyncController = Singleton<GameWorld>.Instance.ClientBroadcastSyncController;
					if (clientBroadcastSyncController != null)
					{
						clientBroadcastSyncController.RegisterBroadcastPlayer(this._broadcastPlayer);
					}
				}
				this._initialized = true;
				return;
			}
			Debug.LogError("Btr sound engines not initialized correct!");
		}

		// Token: 0x06005546 RID: 21830 RVA: 0x003DC3A0 File Offset: 0x003DA5A0
		public void Update()
		{
			this._phraseController.ManualUpdate(0f);
			if (!(this._btrView == null))
			{
				if (this._btrView.BtrState == EBtrState.Running)
				{
					this._currentNormalizedSpeed = this.method_4();
					foreach (KeyValuePair<EnvironmentType, VehicleMovementSoundContext> keyValuePair in this._contextByEnvironment)
					{
						EnvironmentType environmentType;
						VehicleMovementSoundContext vehicleMovementSoundContext;
						keyValuePair.Deconstruct(out environmentType, out vehicleMovementSoundContext);
						VehicleMovementSoundContext vehicleMovementSoundContext2 = vehicleMovementSoundContext;
						vehicleMovementSoundContext2.UpdateRotation(this._btrView.TargetRotation.eulerAngles.x);
						vehicleMovementSoundContext2.UpdateSpeed(this._currentNormalizedSpeed, Time.deltaTime);
					}
					this._suspensionController.UpdateImpactPlayers();
					return;
				}
			}
		}

		// Token: 0x06005547 RID: 21831 RVA: 0x003DC474 File Offset: 0x003DA674
		public void method_0(BtrReadyToDepartureEvent readyToDepartureEvent)
		{
			if (this._airHornSource != null)
			{
				int index = UnityEngine.Random.Range(0, this._readyToDepartureClips.Count - 1);
				this._airHornSource.SetSpatialBlend(1f);
				this._airHornSource.source1.clip = this._readyToDepartureClips[index];
				this._airHornSource.source1.PlayDelayed(this._readyToDepartureBTRSignalDelay);
			}
		}

		// Token: 0x06005548 RID: 21832 RVA: 0x003DC4E8 File Offset: 0x003DA6E8
		public void method_1(EnvironmentType environment)
		{
			if (MonoBehaviourSingleton<BetterAudio>.Instantiated && !(this._airHornSource == null))
			{
				BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
				AudioMixerGroup mixerGroup = (environment == EnvironmentType.Outdoor) ? instance.VehicleOutMixer : instance.VehicleInMixer;
				this._airHornSource.SetMixerGroup(mixerGroup);
				return;
			}
		}

		// Token: 0x06005549 RID: 21833 RVA: 0x003DC530 File Offset: 0x003DA730
		public void method_2(EnvironmentType environment)
		{
			BtrDoorSoundHandler[] doorSoundHandlers = this._doorSoundHandlers;
			for (int i = 0; i < doorSoundHandlers.Length; i++)
			{
				doorSoundHandlers[i].SetEnvironment(environment);
			}
		}

		// Token: 0x0600554A RID: 21834 RVA: 0x001B1026 File Offset: 0x001AF226
		public void method_3(EnvironmentType environment)
		{
			this._broadcastPlayer.Mute(environment == EnvironmentType.Outdoor);
		}

		// Token: 0x0600554B RID: 21835 RVA: 0x001B1037 File Offset: 0x001AF237
		public float method_4()
		{
			return this._btrView.CurrentSpeed / this._btrView.MoveSpeed;
		}

		// Token: 0x0600554C RID: 21836 RVA: 0x003DC55C File Offset: 0x003DA75C
		public void method_5()
		{
			this._unsubscribeOnDestroy = (Action)Delegate.Combine(this._unsubscribeOnDestroy, GlobalEventHandlerClass.Instance.SubscribeOnEvent<BtrPauseMoveEvent>(new Action<BtrPauseMoveEvent>(this.method_7)));
			this._unsubscribeOnDestroy = (Action)Delegate.Combine(this._unsubscribeOnDestroy, GlobalEventHandlerClass.Instance.SubscribeOnEvent<BtrReadyToDepartureEvent>(new Action<BtrReadyToDepartureEvent>(this.method_0)));
		}

		// Token: 0x0600554D RID: 21837 RVA: 0x001B1050 File Offset: 0x001AF250
		public void method_6()
		{
			Action unsubscribeOnDestroy = this._unsubscribeOnDestroy;
			if (unsubscribeOnDestroy != null)
			{
				unsubscribeOnDestroy();
			}
			this._unsubscribeOnDestroy = null;
		}

		// Token: 0x0600554E RID: 21838 RVA: 0x003DC5C4 File Offset: 0x003DA7C4
		public void method_7(BtrPauseMoveEvent moveEvent)
		{
			EVehicleMovementStatus nextStatus = moveEvent.PauseOn ? EVehicleMovementStatus.Idle : EVehicleMovementStatus.Running;
			foreach (KeyValuePair<EnvironmentType, VehicleMovementSoundContext> keyValuePair in this._contextByEnvironment)
			{
				EnvironmentType environmentType;
				VehicleMovementSoundContext vehicleMovementSoundContext;
				keyValuePair.Deconstruct(out environmentType, out vehicleMovementSoundContext);
				vehicleMovementSoundContext.method_7(nextStatus);
			}
		}

		// Token: 0x0600554F RID: 21839 RVA: 0x003DC634 File Offset: 0x003DA834
		public void TransitToEnvironment(EnvironmentType environment, bool fast = false, Action callback = null)
		{
			if (!this._initialized)
			{
				return;
			}
			float transitionTime = this.method_8(environment, fast);
			this.method_11();
			this._transitionCoroutine = base.StartCoroutine(this.method_9(environment, transitionTime, callback));
			this._suspensionController.SetEnvironment(environment);
			this.method_1(environment);
			this.method_2(environment);
			this.method_3(environment);
		}

		// Token: 0x06005550 RID: 21840 RVA: 0x001B106A File Offset: 0x001AF26A
		public float method_8(EnvironmentType environment, bool fast)
		{
			if (fast)
			{
				return 0.1f;
			}
			if (environment != EnvironmentType.Outdoor)
			{
				return this._goInDurationSeconds;
			}
			return this._goOutDurationSeconds;
		}

		// Token: 0x06005551 RID: 21841 RVA: 0x001B1085 File Offset: 0x001AF285
		public IEnumerator method_9(EnvironmentType environment, float transitionTime, Action callback = null)
		{
			BtrSoundController.Class779 @class = new BtrSoundController.Class779(0);
			@class.btrSoundController_0 = this;
			@class.environment = environment;
			@class.transitionTime = transitionTime;
			@class.callback = callback;
			return @class;
		}

		// Token: 0x06005552 RID: 21842 RVA: 0x001B10A9 File Offset: 0x001AF2A9
		public void method_10(GInterface218 inControl, GInterface218 outControl, EnvironmentType environment, float t)
		{
			GInterface218 ginterface = (environment == EnvironmentType.Outdoor) ? outControl : inControl;
			((environment == EnvironmentType.Outdoor) ? inControl : outControl).SetBaseVolume(1f - t);
			ginterface.SetBaseVolume(t);
		}

		// Token: 0x06005553 RID: 21843 RVA: 0x001B10CD File Offset: 0x001AF2CD
		public void method_11()
		{
			if (this._transitionCoroutine == null)
			{
				return;
			}
			base.StopCoroutine(this._transitionCoroutine);
			this._transitionCoroutine = null;
		}

		// Token: 0x06005554 RID: 21844 RVA: 0x003DC690 File Offset: 0x003DA890
		public void UpdateBtrAudioRoom(EnvironmentType environment, IPlayer player)
		{
			if (player.IsAI)
			{
				return;
			}
			try
			{
				if (MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated && this._btrIndoorRoom != null)
				{
					if (environment == EnvironmentType.Indoor)
					{
						MonoBehaviourSingleton<SpatialAudioSystem>.Instance.AddPlayerCurrentRoom(this._btrIndoorRoom, player);
					}
					else if (environment == EnvironmentType.Outdoor)
					{
						MonoBehaviourSingleton<SpatialAudioSystem>.Instance.RemovePlayerCurrentRoom(this._btrIndoorRoom, player);
					}
				}
			}
			catch (Exception arg)
			{
				Debug.LogError(string.Format("Critical error with BTR sound: {0}", arg));
			}
		}

		// Token: 0x06005555 RID: 21845 RVA: 0x003DC70C File Offset: 0x003DA90C
		public void OnDestroy()
		{
			this.method_6();
			this._phraseController.Dispose();
			if (this._airHornSource != null)
			{
				this._airHornSource.Release();
			}
			VehicleRotationSoundPlayer indoorTurret = this._indoorTurret;
			if (indoorTurret != null)
			{
				indoorTurret.Dispose();
			}
			VehicleRotationSoundPlayer outdoorTurret = this._outdoorTurret;
			if (outdoorTurret == null)
			{
				return;
			}
			outdoorTurret.Dispose();
		}

		// Token: 0x04004B35 RID: 19253
		private const float MIN_TRANSITION_TIME = 0.1f;

		// Token: 0x04004B36 RID: 19254
		[SerializeField]
		private SoundSuspensionController _suspensionController;

		// Token: 0x04004B37 RID: 19255
		[SerializeField]
		private VehicleMovementSoundContext _indoorSoundContext;

		// Token: 0x04004B38 RID: 19256
		[SerializeField]
		private VehicleMovementSoundContext _outdoorSoundContext;

		// Token: 0x04004B39 RID: 19257
		[SerializeField]
		private SpatialAudioRoom _btrIndoorRoom;

		// Token: 0x04004B3A RID: 19258
		[SerializeField]
		private VehicleRotationSoundPlayer _indoorTurret;

		// Token: 0x04004B3B RID: 19259
		[SerializeField]
		private VehicleRotationSoundPlayer _outdoorTurret;

		// Token: 0x04004B3C RID: 19260
		[SerializeField]
		private BtrDriverSoundBankContainer _btrDriverSoundContainer;

		// Token: 0x04004B3D RID: 19261
		[SerializeField]
		private Transform _driverTransform;

		// Token: 0x04004B3E RID: 19262
		[SerializeField]
		private List<AudioClip> _readyToDepartureClips = new List<AudioClip>();

		// Token: 0x04004B3F RID: 19263
		[SerializeField]
		private float _readyToDepartureBTRSignalDelay = 5f;

		// Token: 0x04004B40 RID: 19264
		[SerializeField]
		private BtrDoorSoundHandler[] _doorSoundHandlers;

		// Token: 0x04004B41 RID: 19265
		[SerializeField]
		private ClientBroadcastPlayer _broadcastPlayer;

		// Token: 0x04004B42 RID: 19266
		private BetterSource _airHornSource;

		// Token: 0x04004B43 RID: 19267
		private readonly Dictionary<EnvironmentType, VehicleMovementSoundContext> _contextByEnvironment = new Dictionary<EnvironmentType, VehicleMovementSoundContext>(2);

		// Token: 0x04004B44 RID: 19268
		private GInterface83 _phraseController = new GClass1116();

		// Token: 0x04004B45 RID: 19269
		private Coroutine _transitionCoroutine;

		// Token: 0x04004B46 RID: 19270
		private BTRView _btrView;

		// Token: 0x04004B47 RID: 19271
		private bool _initialized;

		// Token: 0x04004B48 RID: 19272
		private float _currentNormalizedSpeed;

		// Token: 0x04004B49 RID: 19273
		private float _goInDurationSeconds;

		// Token: 0x04004B4A RID: 19274
		private float _goOutDurationSeconds;

		// Token: 0x04004B4B RID: 19275
		private Action _unsubscribeOnDestroy;
	}
}
