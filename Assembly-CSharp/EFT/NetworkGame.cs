using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Audio.AmbientSubsystem;
using Comfort.Common;
using Dissonance.Networking.Client;
using EFT.AssetsManager;
using EFT.BufferZone;
using EFT.CameraControl;
using EFT.Communications;
using EFT.Interactive;
using EFT.Interactive.SecretExfiltrations;
using EFT.Network;
using EFT.NextObservedPlayer;
using EFT.UI;
using EFT.Utilities;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.LowLevel;

namespace EFT
{
	// Token: 0x02001293 RID: 4755
	public abstract class NetworkGame<TPlayerOwner> : AbstractGame, Interface13, IFrameIndexer, IClientHearingTable where TPlayerOwner : GamePlayerOwner
	{
		// Token: 0x06009779 RID: 38777 RVA: 0x004C2374 File Offset: 0x004C0574
		public bool IsHeard()
		{
			if (base.Status != GameStatus.Started)
			{
				return false;
			}
			if (this.clientPlayer_0 == null)
			{
				return true;
			}
			bool flag = TalkClass.IsTalkDetected();
			this.clientPlayer_0.TalkDateTime = (flag ? EFTDateTimeClass.UtcNow : default(DateTime));
			bool flag2;
			bool flag3;
			if (this.dictionary_0.Count == 1)
			{
				flag2 = true;
				flag3 = true;
			}
			else
			{
				flag2 = false;
				flag3 = false;
				Vector3 position = this.clientPlayer_0.Position;
				foreach (KeyValuePair<string, ObservedPlayerView> keyValuePair in this.clientGameWorld_0.allObservedPlayersByID)
				{
					ValueTuple<bool, bool> valueTuple = keyValuePair.Value.ObservedPlayerController.VoIPController.IsHeard(position, this.float_3);
					bool item = valueTuple.Item1;
					bool item2 = valueTuple.Item2;
					flag2 = (flag2 || item);
					flag3 = (flag3 || item2);
					if (flag2 && flag3)
					{
						break;
					}
				}
			}
			TalkClass.Blocked = !flag3;
			return flag2;
		}

		// Token: 0x0600977A RID: 38778 RVA: 0x001DC707 File Offset: 0x001DA907
		public void ReportAbuse()
		{
			this.ginterface228_0.ReportVoipAbuse();
		}

		// Token: 0x170016C5 RID: 5829
		// (get) Token: 0x0600977B RID: 38779 RVA: 0x001DC714 File Offset: 0x001DA914
		public Profile Profile_0
		{
			get
			{
				if (this.esideType_0 != ESideType.Savage)
				{
					return this.profile_0;
				}
				return this.profile_1;
			}
		}

		// Token: 0x170016C6 RID: 5830
		// (get) Token: 0x0600977C RID: 38780 RVA: 0x001DC72C File Offset: 0x001DA92C
		public IBackEndSession BackEndSession
		{
			get
			{
				return this.iBackEndSession;
			}
		}

		// Token: 0x170016C7 RID: 5831
		// (get) Token: 0x0600977D RID: 38781 RVA: 0x001DC734 File Offset: 0x001DA934
		public override float LastServerTimeStamp
		{
			get
			{
				return this.gclass2977_0.lastWorldTime;
			}
		}

		// Token: 0x170016C8 RID: 5832
		// (get) Token: 0x0600977E RID: 38782 RVA: 0x001DC741 File Offset: 0x001DA941
		public override int LastServerFrameId
		{
			get
			{
				return this.gclass2977_0.lastRemoteFrame;
			}
		}

		// Token: 0x170016C9 RID: 5833
		// (get) Token: 0x0600977F RID: 38783 RVA: 0x001DC74E File Offset: 0x001DA94E
		// (set) Token: 0x06009780 RID: 38784 RVA: 0x001DC756 File Offset: 0x001DA956
		public GameDateTime GameDateTime { get; set; }

		// Token: 0x170016CA RID: 5834
		// (get) Token: 0x06009781 RID: 38785 RVA: 0x001DC75F File Offset: 0x001DA95F
		// (set) Token: 0x06009782 RID: 38786 RVA: 0x001DC767 File Offset: 0x001DA967
		public ulong LocalIndex { get; set; }

		// Token: 0x170016CB RID: 5835
		// (get) Token: 0x06009783 RID: 38787 RVA: 0x001DC770 File Offset: 0x001DA970
		// (set) Token: 0x06009784 RID: 38788 RVA: 0x001DC778 File Offset: 0x001DA978
		public float LocalTime { get; set; }

		// Token: 0x14000238 RID: 568
		// (add) Token: 0x06009785 RID: 38789 RVA: 0x004C2478 File Offset: 0x004C0678
		// (remove) Token: 0x06009786 RID: 38790 RVA: 0x004C24B0 File Offset: 0x004C06B0
		public event Action UpdateByUnity
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_4;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_4;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06009787 RID: 38791 RVA: 0x001DC781 File Offset: 0x001DA981
		public void BotDespawn(BotOwner bot)
		{
		}

		// Token: 0x170016CC RID: 5836
		// (get) Token: 0x06009788 RID: 38792 RVA: 0x001DC783 File Offset: 0x001DA983
		public string LocationId
		{
			get
			{
				return this.location_0.Id;
			}
		}

		// Token: 0x170016CD RID: 5837
		// (get) Token: 0x06009789 RID: 38793 RVA: 0x001DC790 File Offset: 0x001DA990
		public Transform Transform
		{
			get
			{
				return base.transform;
			}
		}

		// Token: 0x170016CE RID: 5838
		// (get) Token: 0x0600978A RID: 38794 RVA: 0x001DC798 File Offset: 0x001DA998
		public override string LocationObjectId
		{
			get
			{
				return this.location_0._Id;
			}
		}

		// Token: 0x170016CF RID: 5839
		// (get) Token: 0x0600978B RID: 38795 RVA: 0x001DC7A5 File Offset: 0x001DA9A5
		public override string ProfileId
		{
			get
			{
				return this.clientPlayer_0.ProfileId;
			}
		}

		// Token: 0x170016D0 RID: 5840
		// (get) Token: 0x0600978C RID: 38796 RVA: 0x001DC7B2 File Offset: 0x001DA9B2
		public string ClientProfileId
		{
			get
			{
				if (this.clientPlayer_0 != null && this.clientPlayer_0.Profile != null)
				{
					return this.clientPlayer_0.Profile.Id;
				}
				return string.Empty;
			}
		}

		// Token: 0x170016D1 RID: 5841
		// (get) Token: 0x0600978D RID: 38797 RVA: 0x001DC7E5 File Offset: 0x001DA9E5
		public override GameUI GameUi
		{
			get
			{
				return this.gameUI_0;
			}
		}

		// Token: 0x0600978E RID: 38798 RVA: 0x001DC7ED File Offset: 0x001DA9ED
		public override void Dispose()
		{
			ClientHearingTable.Instance = null;
			base.Dispose();
		}

		// Token: 0x0600978F RID: 38799 RVA: 0x001DC7FB File Offset: 0x001DA9FB
		public static void smethod_0()
		{
		}

		// Token: 0x06009790 RID: 38800 RVA: 0x004C24E8 File Offset: 0x004C06E8
		public Task Run(GInterface228 session, bool canRespawn, GameDateTime gameDateTime, IDictionary<string, int> interactables, ResourceKey[] prefabs, string[] customizations, WeatherClass[] weathers, ESeason season, SeasonsSettingsClass seasonsSettings, float fixedDeltaTime, bool speedLimitsEnabled, GClass2175.Config speedLimits, VoipSettingsClass voipSettings)
		{
			NetworkGame<TPlayerOwner>.Struct547 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.networkGame_0 = this;
			@struct.session = session;
			@struct.canRespawn = canRespawn;
			@struct.gameDateTime = gameDateTime;
			@struct.interactables = interactables;
			@struct.prefabs = prefabs;
			@struct.customizations = customizations;
			@struct.weathers = weathers;
			@struct.season = season;
			@struct.seasonsSettings = seasonsSettings;
			@struct.fixedDeltaTime = fixedDeltaTime;
			@struct.speedLimitsEnabled = speedLimitsEnabled;
			@struct.speedLimits = speedLimits;
			@struct.voipSettings = voipSettings;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<NetworkGame<TPlayerOwner>.Struct547>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009791 RID: 38801 RVA: 0x001DC7FD File Offset: 0x001DA9FD
		public virtual GClass2959 vmethod_0()
		{
			return new GClass2959();
		}

		// Token: 0x06009792 RID: 38802 RVA: 0x001DC804 File Offset: 0x001DAA04
		public void method_3()
		{
			Action action = this.action_3;
			if (action != null)
			{
				action();
			}
			this.action_3 = null;
		}

		// Token: 0x06009793 RID: 38803 RVA: 0x001DC81E File Offset: 0x001DAA1E
		public virtual Task vmethod_1()
		{
			return Task.CompletedTask;
		}

		// Token: 0x06009794 RID: 38804 RVA: 0x004C25A0 File Offset: 0x004C07A0
		public virtual void Stop()
		{
			Debug.Log("INetworkGame.Stop()");
			string error = (this.gstruct161_0.DisconnectionCode == EDisconnectionCode.Unknown) ? "Connection to server lost".Localized(null) : (this.gstruct161_0.DisconnectionCode.ToString().Localized(null) + " " + this.gstruct161_0.AdditionalInfo);
			Result<ExitStatus, TimeSpan> value = new Result<ExitStatus, TimeSpan>
			{
				Error = error
			};
			this.Stop(new Result<ExitStatus, TimeSpan>?(value));
		}

		// Token: 0x06009795 RID: 38805 RVA: 0x004C2624 File Offset: 0x004C0824
		public virtual void Abort(string error)
		{
			Result<ExitStatus, TimeSpan> value = new Result<ExitStatus, TimeSpan>
			{
				Error = error
			};
			this.Stop(new Result<ExitStatus, TimeSpan>?(value));
		}

		// Token: 0x06009796 RID: 38806 RVA: 0x001DC825 File Offset: 0x001DAA25
		public override void FixedUpdate()
		{
			base.FixedUpdate();
			this.method_4();
			this.LocalTime += Time.deltaTime;
		}

		// Token: 0x06009797 RID: 38807 RVA: 0x001DC845 File Offset: 0x001DAA45
		public void Update()
		{
			this.method_5();
			GClass2977 gclass = this.gclass2977_0;
			if (gclass == null)
			{
				return;
			}
			gclass.ManualUpdate();
		}

		// Token: 0x06009798 RID: 38808 RVA: 0x001DC85D File Offset: 0x001DAA5D
		public override void LateUpdate()
		{
			base.LateUpdate();
			this.method_6();
			GClass2977 gclass = this.gclass2977_0;
			if (gclass != null)
			{
				gclass.ManualLateUpdate();
			}
			this.metricsCollectorClass.LateUpdate();
		}

		// Token: 0x06009799 RID: 38809 RVA: 0x001DC887 File Offset: 0x001DAA87
		public void method_4()
		{
		}

		// Token: 0x0600979A RID: 38810 RVA: 0x001DC889 File Offset: 0x001DAA89
		public void method_5()
		{
		}

		// Token: 0x0600979B RID: 38811 RVA: 0x001DC88B File Offset: 0x001DAA8B
		public void method_6()
		{
		}

		// Token: 0x0600979C RID: 38812 RVA: 0x001DC88D File Offset: 0x001DAA8D
		public Task WorldSpawn(GStruct416 message)
		{
			return this.clientWorld_0.Deserialize(new EFTReaderClass(message.buffer));
		}

		// Token: 0x0600979D RID: 38813 RVA: 0x001DC8A6 File Offset: 0x001DAAA6
		public void WorldSpawnLoot(GStruct416 message)
		{
			this.clientWorld_0.method_23(new EFTReaderClass(message.buffer)).HandleExceptions();
		}

		// Token: 0x0600979E RID: 38814 RVA: 0x004C2650 File Offset: 0x004C0850
		public void PlayerSpawn(EFTReaderClass reader, Callback<int> callback)
		{
			NetworkGame<TPlayerOwner>.Class1661 @class = new NetworkGame<TPlayerOwner>.Class1661();
			@class.networkGame_0 = this;
			@class.callback = callback;
			this.metricsEventsClass.SetPlayerSpawnEvent();
			@class.id = reader.ReadInt();
			Vector3 position = reader.ReadVector3();
			int sendRate = Singleton<GClass1706>.Instantiated ? Singleton<GClass1706>.Instance.ClientSendRateLimit : 100;
			this.clientPlayer_0 = this.method_8(@class.id, position, sendRate);
			this.dictionary_0.Add(this.clientPlayer_0.Id, this.clientPlayer_0);
			this.clientPlayer_0.OnEpInteraction += base.OnEpInteraction;
			this.clientPlayer_0.OnDeserializeInitialState(reader, new Callback(@class.method_0));
			GClass3671.Initialize(this.clientPlayer_0);
		}

		// Token: 0x0600979F RID: 38815 RVA: 0x001DC8C4 File Offset: 0x001DAAC4
		public void method_7(NetworkChannel channel, NetworkMessageType messageType, in ArraySegment<byte> segment)
		{
			this.ginterface228_0.Send(channel, messageType, segment);
		}

		// Token: 0x060097A0 RID: 38816 RVA: 0x004C2710 File Offset: 0x004C0910
		public ClientPlayer method_8(int id, Vector3 position, int sendRate)
		{
			return ClientPlayer.smethod_3<ClientPlayer>(this.clientGameWorld_0, this, id, position, this, new ClientPlayer.GDelegate74(this.method_7), sendRate, base.UpdateQueue, Player.EUpdateMode.Auto, BackendConfigAbstractClass.Config.UseBodyFastAnimator ? Player.EUpdateMode.Manual : Player.EUpdateMode.Auto, BackendConfigAbstractClass.Config.CharacterController.ClientPlayerMode, this.iBackEndSession, this.voipSettingsClass, this.eraidMode_0);
		}

		// Token: 0x060097A1 RID: 38817 RVA: 0x001DC8D9 File Offset: 0x001DAAD9
		public virtual void vmethod_2(Player player)
		{
		}

		// Token: 0x060097A2 RID: 38818 RVA: 0x001DC8DB File Offset: 0x001DAADB
		public virtual void vmethod_3(Player player)
		{
		}

		// Token: 0x060097A3 RID: 38819 RVA: 0x004C2774 File Offset: 0x004C0974
		public virtual void ObserverDespawn(EFTReaderClass reader, Callback<int> callback)
		{
			int num = reader.ReadInt();
			float remoteTime = reader.ReadFloat();
			string error = null;
			IPlayer player = null;
			foreach (KeyValuePair<string, ObservedPlayerView> keyValuePair in this.clientGameWorld_0.allObservedPlayersByID)
			{
				if (keyValuePair.Value.Id == num)
				{
					player = keyValuePair.Value;
					break;
				}
			}
			if (player != null)
			{
				this.dictionary_0.Remove(num);
				ObservedPlayerView observedPlayerByProfileID = this.clientGameWorld_0.GetObservedPlayerByProfileID(player.ProfileId);
				this.gclass2977_0.RemoveObservedController(observedPlayerByProfileID.ObservedPlayerController, remoteTime);
				observedPlayerByProfileID.ObservedPlayerController.Dispose();
			}
			else
			{
				error = "Can't despawn observer";
			}
			callback(new Result<int>(num, error));
		}

		// Token: 0x060097A4 RID: 38820 RVA: 0x001DC8DD File Offset: 0x001DAADD
		public void method_9(ExfiltrationPoint point, EExfiltrationStatus prevStatus)
		{
			base.UpdateExfiltrationUi(point, point.Entered.Any(new Func<Player, bool>(this.method_20)), false);
		}

		// Token: 0x060097A5 RID: 38821 RVA: 0x004C284C File Offset: 0x004C0A4C
		public void method_10(GStruct416 networkMessage)
		{
			if (this.clientPlayer_0.DeferredNetworkMessage.Enabled)
			{
				this.clientPlayer_0.DeferredNetworkMessage.Add(networkMessage.buffer);
			}
			else
			{
				this.clientPlayer_0.OnDeserializeFromServer(networkMessage.buffer);
			}
			GClass2978.OnPlayer();
		}

		// Token: 0x060097A6 RID: 38822 RVA: 0x001DC8FE File Offset: 0x001DAAFE
		public void method_11(GStruct416 networkMessage)
		{
			if (this.clientWorld_0 != null)
			{
				this.clientWorld_0.method_1(networkMessage.buffer);
			}
			GClass2978.OnWorld();
		}

		// Token: 0x060097A7 RID: 38823 RVA: 0x004C289C File Offset: 0x004C0A9C
		public void method_12(GStruct416 networkMessage)
		{
			this.iDataReader.Reset();
			Array.Copy(networkMessage.buffer.Array, networkMessage.buffer.Offset, this.iDataReader.Buffer, 0, networkMessage.buffer.Count);
			GClass3670.Instance.Deserialize(this.iDataReader, null);
		}

		// Token: 0x060097A8 RID: 38824 RVA: 0x001DC925 File Offset: 0x001DAB25
		public virtual void Spawn()
		{
			Debug.Log("Spawn()");
			this.metricsEventsClass.SetGameSpawn();
			this.ginterface228_0.Spawn();
		}

		// Token: 0x060097A9 RID: 38825 RVA: 0x004C2904 File Offset: 0x004C0B04
		public Task GameSpawned()
		{
			NetworkGame<TPlayerOwner>.Struct546 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.networkGame_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<NetworkGame<TPlayerOwner>.Struct546>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060097AA RID: 38826 RVA: 0x004C2948 File Offset: 0x004C0B48
		public virtual void GameMatching(ushort activitiesCounter, ushort minCounter, int seconds)
		{
			this.SetMatchmakerStatus("Awaiting players...", null);
		}

		// Token: 0x060097AB RID: 38827 RVA: 0x004C296C File Offset: 0x004C0B6C
		public virtual void GameStarting(int seconds)
		{
			this.metricsEventsClass.SetGameStarting();
			base.Status = GameStatus.Starting;
			this.vmethod_4(seconds);
			if (MonoBehaviourSingleton<AmbientAudioSystem>.Instantiated)
			{
				MonoBehaviourSingleton<AmbientAudioSystem>.Instance.Initialize();
			}
			MonoBehaviourSingleton<BetterAudio>.Instance.FadeInVolumeBeforeRaid((float)seconds);
			Singleton<GUISounds>.Instance.StopMenuBackgroundMusicWithDelay((float)seconds, null);
			this.vmethod_5();
		}

		// Token: 0x060097AC RID: 38828
		public abstract void vmethod_4(int seconds);

		// Token: 0x060097AD RID: 38829 RVA: 0x001DC947 File Offset: 0x001DAB47
		public virtual void vmethod_5()
		{
			if (this.clientPlayer_0 != null)
			{
				PlayerCameraController.Create(this.clientPlayer_0);
				CameraClass.Instance.SetOcclusionCullingEnabled(new bool?(this.location_0.OcculsionCullingEnabled));
			}
		}

		// Token: 0x060097AE RID: 38830 RVA: 0x004C29C4 File Offset: 0x004C0BC4
		public virtual void GameStartingWithTeleport(Vector3 position, int exfiltrationId, string entryPoint)
		{
			this.metricsEventsClass.SetGameStarting();
			this.clientPlayer_0.Teleport(position, false);
			this.clientPlayer_0.ScavExfilMask = exfiltrationId;
			this.clientPlayer_0.Profile.Info.EntryPoint = entryPoint;
			this.ginterface228_0.StartGameAfterTeleport();
		}

		// Token: 0x060097AF RID: 38831 RVA: 0x004C2A18 File Offset: 0x004C0C18
		public virtual void GameStarted(float pastTime, int sessionSeconds)
		{
			this.metricsEventsClass.SetGameStarted();
			if (Math.Abs(this.metricsEventsClass.GameStarting) < 0.001f)
			{
				this.metricsEventsClass.GameStarting = this.metricsEventsClass.GameStarted;
			}
			base.Status = GameStatus.Started;
			base.GameTimer.Start(pastTime, sessionSeconds);
			MonoBehaviourSingleton<BetterAudio>.Instance.FadeInVolumeBeforeRaid(0f);
			Singleton<GUISounds>.Instance.StopMenuBackgroundMusicWithDelay(0f, null);
			ExfiltrationPoint[] array = (this.clientPlayer_0.Profile.Info.Side == EPlayerSide.Savage) ? ExfiltrationControllerClass.Instance.ScavExfiltrationClaim(this.clientPlayer_0.ScavExfilMask, this.clientPlayer_0.Profile.Id) : ExfiltrationControllerClass.Instance.EligiblePoints(this.clientPlayer_0.Profile);
			SecretExfiltrationPoint[] array2 = (this.clientPlayer_0.Profile.Info.Side == EPlayerSide.Savage) ? ExfiltrationControllerClass.Instance.GetScavSecretExits() : ExfiltrationControllerClass.Instance.SecretEligiblePoints();
			this.gameUI_0.gameObject.SetActive(true);
			this.gameUI_0.TimerPanel.ProfileId = this.ProfileId;
			float seconds = base.GameTimer.EscapeTimeSeconds();
			this.gameUI_0.TimerPanel.SetTime(EFTDateTimeClass.UtcNow, this.clientPlayer_0.Side, seconds, array, array2);
			ExfiltrationPoint[] array3 = array;
			for (int i = 0; i < array3.Length; i++)
			{
				NetworkGame<TPlayerOwner>.Class1654 @class = new NetworkGame<TPlayerOwner>.Class1654();
				@class.networkGame_0 = this;
				@class.point = array3[i];
				@class.point.OnStatusChanged += this.method_9;
				this.CompositeDisposable.AddDisposable(new Action(@class.method_0));
				base.UpdateExfiltrationUi(@class.point, false, true);
			}
			SecretExfiltrationPoint[] array4 = array2;
			for (int i = 0; i < array4.Length; i++)
			{
				NetworkGame<TPlayerOwner>.Class1655 class2 = new NetworkGame<TPlayerOwner>.Class1655();
				class2.networkGame_0 = this;
				class2.point = array4[i];
				class2.point.OnStatusChanged += this.method_9;
				this.CompositeDisposable.AddDisposable(new Action(class2.method_0));
				class2.point.OnStatusChanged += base.ShowNewSecretExit;
				base.UpdateExfiltrationUi(class2.point, false, true);
			}
			if (this.action_2 != null)
			{
				this.action_2();
				this.action_2 = null;
			}
			this.vmethod_6();
			ConsoleScreen.ApplyStartCommands();
		}

		// Token: 0x060097B0 RID: 38832 RVA: 0x004C2C84 File Offset: 0x004C0E84
		public virtual void vmethod_6()
		{
			NetworkGame<TPlayerOwner>.Struct548 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.networkGame_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<NetworkGame<TPlayerOwner>.Struct548>(ref @struct);
		}

		// Token: 0x060097B1 RID: 38833 RVA: 0x001DC97D File Offset: 0x001DAB7D
		public virtual void GameRestarted()
		{
			this.gameUI_0.BattleUiPanelDeath.Close();
			this.vmethod_7();
		}

		// Token: 0x060097B2 RID: 38834 RVA: 0x004C2CBC File Offset: 0x004C0EBC
		public virtual void vmethod_7()
		{
			this.vmethod_5();
			if (MonoBehaviourSingleton<AmbientAudioSystem>.Instantiated && !MonoBehaviourSingleton<AmbientAudioSystem>.Instance.Initialized)
			{
				MonoBehaviourSingleton<AmbientAudioSystem>.Instance.Initialize();
			}
			if (this.clientPlayer_0.HealthController.IsAlive)
			{
				this.gparam_0 = this.vmethod_8();
				this.gparam_0.OnLeave += this.vmethod_9;
				this.CompositeDisposable.AddDisposable(new Action(this.method_21));
				this.clientPlayer_0.HealthController.DiedEvent += this.method_23;
				this.CompositeDisposable.AddDisposable(new Action(this.method_22));
				this.clientPlayer_0.TranslateNetCommands = true;
				this.gparam_0.vmethod_0();
			}
			else if (this.bool_2)
			{
				base.StartCoroutine(this.method_13());
			}
			this.clientWorld_0.method_3();
			this.ginterface228_0.GameStarted();
			this.metricsCollectorClass.Start();
		}

		// Token: 0x060097B3 RID: 38835
		public abstract TPlayerOwner vmethod_8();

		// Token: 0x060097B4 RID: 38836
		public abstract void vmethod_9();

		// Token: 0x060097B5 RID: 38837 RVA: 0x001DC995 File Offset: 0x001DAB95
		public IEnumerator method_13()
		{
			NetworkGame<TPlayerOwner>.Class1666 @class = new NetworkGame<TPlayerOwner>.Class1666(0);
			@class.networkGame_0 = this;
			return @class;
		}

		// Token: 0x060097B6 RID: 38838 RVA: 0x004C2DC8 File Offset: 0x004C0FC8
		public virtual void GameRestarting()
		{
			Debug.Log("NetworkGame.RestartGameCoroutine() A");
			if (base.Status == GameStatus.Started)
			{
				Debug.Log("NetworkGame.Respawn() B");
				if (this.gparam_0 != null)
				{
					UnityEngine.Object.DestroyImmediate(this.gparam_0);
					this.gparam_0 = default(TPlayerOwner);
				}
				this.clientPlayer_0 = null;
				GClass870.FindAllObjectsOfTypeOnLoadedScenes<SmallPhysicsObject>().ForEach(new Action<SmallPhysicsObject>(NetworkGame<TPlayerOwner>.Class1653.class1653_0.method_3));
				this.ginterface228_0.Respawn();
			}
			Debug.Log("NetworkGame.RestartGameCoroutine() end");
		}

		// Token: 0x060097B7 RID: 38839 RVA: 0x001DC9A4 File Offset: 0x001DABA4
		public virtual void GetRadioTransmitterData(string profileID)
		{
			this.ginterface228_0.CmdGetRadiotransmitterData(profileID);
		}

		// Token: 0x060097B8 RID: 38840 RVA: 0x001DC9B2 File Offset: 0x001DABB2
		public virtual void GetTraderServicesData(string profileID, string traderId)
		{
			this.ginterface228_0.CmdGetTraderServicesData(profileID, traderId);
		}

		// Token: 0x060097B9 RID: 38841 RVA: 0x004C2E68 File Offset: 0x004C1068
		public virtual void GameStopping()
		{
			this.Stop(null);
		}

		// Token: 0x060097BA RID: 38842 RVA: 0x004C2E84 File Offset: 0x004C1084
		public virtual void GameStopped(ExitStatus exitStatus, TimeSpan playTime, int errorCode)
		{
			TarkovApplication tarkovApplication;
			if (errorCode != 0 && TarkovApplication.Exist(out tarkovApplication))
			{
				tarkovApplication.transitionStatus = default(TransitionStatusStruct);
			}
			this.nullable_0 = new Result<ExitStatus, TimeSpan>?(new Result<ExitStatus, TimeSpan>(exitStatus, playTime));
		}

		// Token: 0x060097BB RID: 38843 RVA: 0x004C2EBC File Offset: 0x004C10BC
		public virtual void SoftStopNotification(TimeSpan sessionTime)
		{
			base.GameTimer.ChangeSessionTime(sessionTime);
			float seconds = base.GameTimer.EscapeTimeSeconds();
			this.gameUI_0.TimerPanel.SetTime(EFTDateTimeClass.UtcNow, this.clientPlayer_0.Side, seconds, ExfiltrationControllerClass.Instance.EligiblePoints(this.profile_0), ExfiltrationControllerClass.Instance.SecretEligiblePoints());
			TimeSpan timeSpan = base.GameTimer.EscapeTimeTimeSpan();
			NotificationManagerClass.DisplayWarningNotification(string.Format("Server shutdown in {0}:{1} min!".Localized(null), timeSpan.Minutes, timeSpan.Seconds), ENotificationDurationType.Long);
			NotificationManagerClass.DisplayMessageNotification("Softstop/You will be counted as a survivor".Localized(null), ENotificationDurationType.Long, ENotificationIconType.Default, null);
		}

		// Token: 0x060097BC RID: 38844 RVA: 0x001DC9C1 File Offset: 0x001DABC1
		public virtual void Stop(Result<ExitStatus, TimeSpan>? result)
		{
			this.nullable_0 = result;
			if (this.coroutine_0 == null)
			{
				this.coroutine_0 = base.StartCoroutine(this.method_14());
			}
		}

		// Token: 0x060097BD RID: 38845 RVA: 0x001DC9E4 File Offset: 0x001DABE4
		public IEnumerator method_14()
		{
			using (CounterCreatorAbstractClass.StartWithToken("NetworkGame.StopCoroutine"))
			{
				base.Status = GameStatus.Stopping;
				float time = Time.time;
				MetricsClass value = this.vmethod_10();
				if (Singleton<MetricsCollectorClass>.Instantiated)
				{
					Singleton<MetricsCollectorClass>.Release(Singleton<MetricsCollectorClass>.Instance);
				}
				this.cancellationTokenSource_0.Cancel();
				this.method_3();
				if (this.clientPlayer_0 != null)
				{
					this.clientPlayer_0.TranslateNetCommands = false;
					this.method_15();
					this.clientPlayer_0.OnEpInteraction -= base.OnEpInteraction;
				}
				yield return this.vmethod_11();
				using (CounterCreatorAbstractClass.StartWithToken("ScreenManager.CloseAllScreens"))
				{
					this.vmethod_12();
				}
				if (this.clientPlayer_0 != null)
				{
					this.iBackEndSession.LastPlayerState = this.clientPlayer_0.Profile.GetVisualEquipmentState(true);
				}
				MonoBehaviourSingleton<PreloaderUI>.Instance.SetLoaderStatus(true);
				CounterCreatorAbstractClass.GStruct3 gstruct3 = CounterCreatorAbstractClass.StartWithToken("while (!_result.HasValue)");
				for (;;)
				{
					try
					{
						IL_163:
						if (this.nullable_0 != null)
						{
							break;
						}
						goto IL_211;
						IL_15B:
						goto IL_163;
					}
					finally
					{
						((IDisposable)gstruct3).Dispose();
					}
					break;
					IL_211:
					yield return null;
					goto IL_15B;
				}
				gstruct3 = default(CounterCreatorAbstractClass.GStruct3);
				if (this.ginterface228_0 != null)
				{
					GClass3071 connection = this.ginterface228_0.Connection;
					if (connection != null)
					{
						connection.Close("Stop game", false);
					}
				}
				Result<ExitStatus, TimeSpan> result = this.nullable_0.Value;
				if (result.Succeed)
				{
					yield return this.method_17(time, 5f);
					ExitStatus value2 = result.Value0;
					if (this.gparam_0 != null && this.gparam_0.Player != null)
					{
						this.gparam_0.Player.OnGameSessionEnd(value2, base.PastTime, this.location_0.Id, string.Empty);
					}
					this.method_16();
					if (value2 == ExitStatus.Killed)
					{
						this.gameUI_0.BattleUiPanelDeath.Show(this.Profile_0, value2, result.Value1);
					}
				}
				else
				{
					yield return this.method_17(time, 1f);
					this.method_16();
					yield return this.method_19(result.Error);
				}
				base.Status = GameStatus.Stopped;
				using (CounterCreatorAbstractClass.StartWithToken("_callback call"))
				{
					Callback<ExitStatus, TimeSpan, MetricsClass> callback = Interlocked.Exchange<Callback<ExitStatus, TimeSpan, MetricsClass>>(ref this.callback_0, null);
					if (callback != null)
					{
						callback(new Result<ExitStatus, TimeSpan, MetricsClass>
						{
							Error = result.Error,
							Value0 = result.Value0,
							Value1 = result.Value1,
							Value2 = value
						});
					}
				}
				if (this.gclass24_0 != null)
				{
					this.gclass24_0.Dispose();
					this.gclass24_0 = null;
				}
				value = null;
				result = default(Result<ExitStatus, TimeSpan>);
			}
			CounterCreatorAbstractClass.GStruct3 gstruct = default(CounterCreatorAbstractClass.GStruct3);
			yield break;
			yield break;
		}

		// Token: 0x060097BE RID: 38846 RVA: 0x001DC9F3 File Offset: 0x001DABF3
		public void method_15()
		{
			this.GameUi.BattleUiPmcCount.Close();
			this.GameUi.BattleUiPanelExitTrigger.Close();
		}

		// Token: 0x060097BF RID: 38847 RVA: 0x004C2F74 File Offset: 0x004C1174
		public virtual MetricsClass vmethod_10()
		{
			MetricsClass result;
			using (CounterCreatorAbstractClass.StartWithToken("CollectMetrics"))
			{
				this.metricsCollectorClass.Stop();
				MetricsClass metricsClass = new MetricsClass();
				GClass2611 metrics = this.metricsCollectorClass.Metrics;
				if (metrics != null)
				{
					metricsClass.sid = this.profileStatusClass.sid;
					metricsClass.HardwareDescription = Class1467.smethod_1();
					metricsClass.Location = this.location_0.Name;
					metricsClass.Metrics = metrics;
					metricsClass.ClientEvents = this.metricsEventsClass;
					metricsClass.mode = EClientMetrics.Online;
					if (Singleton<SharedGameSettingsClass>.Instantiated)
					{
						SharedGameSettingsClass instance = Singleton<SharedGameSettingsClass>.Instance;
						metricsClass.Settings = instance.Graphics.Settings.Clone();
						metricsClass.SharedSettings = new GClass2639(instance.Game);
					}
				}
				if (this.gclass24_0 != null)
				{
					metricsClass.SpikeSamples = this.gclass24_0.SpikeSamples;
				}
				result = metricsClass;
			}
			return result;
		}

		// Token: 0x060097C0 RID: 38848 RVA: 0x004C3070 File Offset: 0x004C1270
		public void method_16()
		{
			using (CounterCreatorAbstractClass.StartWithToken("DestroyResources"))
			{
				Player mainPlayer = this.clientGameWorld_0.MainPlayer;
				if (mainPlayer != null)
				{
					mainPlayer.Dispose();
					AssetPoolObject.ReturnToPool(mainPlayer.gameObject, true);
				}
				GClass2977 gclass = this.gclass2977_0;
				if (gclass != null)
				{
					gclass.Dispose();
				}
				this.gclass2977_0 = null;
				GClass2902.ClearPool();
			}
			MonoBehaviourSingleton<BetterAudio>.Instance.FadeOutVolumeAfterRaid();
		}

		// Token: 0x060097C1 RID: 38849 RVA: 0x001DCA15 File Offset: 0x001DAC15
		public IEnumerator method_17(float stopTime, float seconds)
		{
			using (CounterCreatorAbstractClass.StartWithToken("AwaitDisconnect"))
			{
				yield return this.method_18(stopTime, seconds);
				if (this.ginterface228_0 != null && this.ginterface228_0.Connection != null && this.ginterface228_0.Connection.IsConnected)
				{
					this.ginterface228_0.Connection.Close("just logging", false);
					yield return this.method_18(Time.time, 1f);
				}
			}
			CounterCreatorAbstractClass.GStruct3 gstruct = default(CounterCreatorAbstractClass.GStruct3);
			yield break;
			yield break;
		}

		// Token: 0x060097C2 RID: 38850 RVA: 0x001DCA32 File Offset: 0x001DAC32
		public void OnDisconnectStatusAccepted(GStruct161 disconnectionReason)
		{
			this.gstruct161_0 = disconnectionReason;
		}

		// Token: 0x060097C3 RID: 38851 RVA: 0x001DCA3B File Offset: 0x001DAC3B
		public void VoipAbuseNotification(string reporterId)
		{
			this.clientPlayer_0.VoipAbuseNotification(reporterId);
		}

		// Token: 0x060097C4 RID: 38852 RVA: 0x004C30F8 File Offset: 0x004C12F8
		public void ParseMineExplosionData(byte[] data)
		{
			NetworkGame<TPlayerOwner>.Class1656 @class = new NetworkGame<TPlayerOwner>.Class1656();
			@class.minePosition = MineDirectional.GClass704.Deserialize(data);
			MineDirectional mineDirectional = this.clientGameWorld_0.MineManager.Mines.FirstOrDefault(new Func<MineDirectional, bool>(@class.method_0));
			if (mineDirectional == null)
			{
				return;
			}
			mineDirectional.Explosion();
		}

		// Token: 0x060097C5 RID: 38853 RVA: 0x001DCA49 File Offset: 0x001DAC49
		public void ParseAirdropContainerData(byte[] data)
		{
			this.gclass2656_0.ParseAirdropContainerData(data).HandleExceptions();
		}

		// Token: 0x060097C6 RID: 38854 RVA: 0x001DCA5C File Offset: 0x001DAC5C
		public void AirdropFlareSuccessEvent(bool canSpawnAirdrop)
		{
			this.clientGameWorld_0.SynchronizableObjectLogicProcessor.AirdropManager.OnFlareSuccessEvent(canSpawnAirdrop);
		}

		// Token: 0x060097C7 RID: 38855 RVA: 0x004C314C File Offset: 0x004C134C
		public void ParseCreateCorpseData(byte[] data)
		{
			GClass2806 gclass = GClass2806.Deserialize(data);
			this.clientGameWorld_0.GetObservedPlayerByProfileID(gclass.ProfileId).ObservedPlayerController.ApplyDeath(gclass);
		}

		// Token: 0x060097C8 RID: 38856 RVA: 0x001DCA74 File Offset: 0x001DAC74
		public void ParseBufferZoneData(byte[] data)
		{
			this.bufferZoneDataReciever_0.ParseBufferZoneData(data);
		}

		// Token: 0x060097C9 RID: 38857 RVA: 0x004C3184 File Offset: 0x004C1384
		public void ReceiveClientRadioTransmitterData(GStruct180 data)
		{
			foreach (IPlayer player in this.clientGameWorld_0.RegisteredPlayers)
			{
				if (player.Id == data.PlayerID)
				{
					((ClientPlayer)player).OnChangeRadioTransmitterState(data.IsEncoded, data.Status, data.IsAgressor);
					break;
				}
			}
		}

		// Token: 0x060097CA RID: 38858 RVA: 0x001DCA82 File Offset: 0x001DAC82
		public void ReceiveObserverRadioTransmitterData(GStruct180 data)
		{
			Debug.LogError("ReceiveObserverRadioTransmitterData not implemented.");
		}

		// Token: 0x060097CB RID: 38859 RVA: 0x004C3208 File Offset: 0x004C1408
		public void ReceiveTraderServicesData(byte[] packet)
		{
			List<IPlayer> registeredPlayers = this.clientGameWorld_0.RegisteredPlayers;
			GClass1283 gclass = PacketToEFTReaderAbstractClass.Get(packet);
			string b = gclass.ReadString();
			foreach (IPlayer player in registeredPlayers)
			{
				if (player.ProfileId == b)
				{
					((ClientPlayer)player).ReceiveTraderServicesDataFromServer(packet);
					gclass.Dispose();
					return;
				}
			}
			gclass.Dispose();
		}

		// Token: 0x060097CC RID: 38860 RVA: 0x004C3290 File Offset: 0x004C1490
		public void ReceiveLighthouseTraderZoneData(GStruct179 data)
		{
			foreach (IPlayer player in this.clientGameWorld_0.RegisteredPlayers)
			{
				if (player.IsYourPlayer)
				{
					((ClientPlayer)player).SyncLighthouseTraderZoneData(data);
					break;
				}
			}
		}

		// Token: 0x060097CD RID: 38861 RVA: 0x004C32F8 File Offset: 0x004C14F8
		public void ReceiveCompletedAchievementsData(GStruct271 data)
		{
			foreach (IPlayer player in this.clientGameWorld_0.RegisteredPlayers)
			{
				if (player.IsYourPlayer)
				{
					((ClientPlayer)player).ProcessCompletedAchievementsData(data);
					break;
				}
			}
		}

		// Token: 0x060097CE RID: 38862 RVA: 0x001DCA8E File Offset: 0x001DAC8E
		public void SendCommonEventData(ArraySegment<byte> segment)
		{
			this.ginterface228_0.Send(NetworkChannel.Reliable, NetworkMessageType.CommonEvent, segment);
		}

		// Token: 0x060097CF RID: 38863 RVA: 0x001DCA9F File Offset: 0x001DAC9F
		public IEnumerator method_18(float stopTime, float seconds)
		{
			while (Time.time - stopTime < seconds)
			{
				if (this.ginterface228_0 == null || this.ginterface228_0.Connection == null || !this.ginterface228_0.Connection.IsConnected)
				{
					yield break;
				}
				yield return null;
			}
			yield break;
		}

		// Token: 0x060097D0 RID: 38864 RVA: 0x001DCABC File Offset: 0x001DACBC
		public virtual IEnumerator vmethod_11()
		{
			goto IL_22;
			CounterCreatorAbstractClass.GStruct3 gstruct;
			for (;;)
			{
				try
				{
					IL_A4:
					NetworkGame<T>.Class1657 @class;
					float fixedTime;
					if (!@class.complete && Time.fixedTime - 5f < fixedTime)
					{
						yield return null;
						continue;
					}
					break;
					IL_22:
					@class = new NetworkGame<T>.Class1657();
					@class.networkGame_0 = this;
					gstruct = CounterCreatorAbstractClass.StartWithToken("FadeOutCoroutine");
					@class.complete = false;
					MonoBehaviourSingleton<PreloaderUI>.Instance.SetMenuTaskBarVisibility(false);
					MonoBehaviourSingleton<PreloaderUI>.Instance.StartBlackScreenShow(1f, 1f, new Action(@class.method_0));
					fixedTime = Time.fixedTime;
					goto IL_A4;
				}
				finally
				{
					((IDisposable)gstruct).Dispose();
				}
				break;
			}
			gstruct = default(CounterCreatorAbstractClass.GStruct3);
			yield break;
			yield break;
		}

		// Token: 0x060097D1 RID: 38865
		public abstract void vmethod_12();

		// Token: 0x060097D2 RID: 38866 RVA: 0x001DCACB File Offset: 0x001DACCB
		public IEnumerator method_19(string error)
		{
			NetworkGame<TPlayerOwner>.Class1664 @class = new NetworkGame<TPlayerOwner>.Class1664(0);
			@class.error = error;
			return @class;
		}

		// Token: 0x060097D3 RID: 38867 RVA: 0x004C3360 File Offset: 0x004C1560
		public void ReceiveLeftHandData(GClass1698.GStruct160 data)
		{
			foreach (IPlayer player in this.clientGameWorld_0.RegisteredPlayers)
			{
				if (player.IsYourPlayer)
				{
					((ClientPlayer)player).SetLeftHand(data);
					break;
				}
			}
		}

		// Token: 0x060097D4 RID: 38868 RVA: 0x004C33C8 File Offset: 0x004C15C8
		public NetworkGame()
		{
		}

		// Token: 0x060097D5 RID: 38869 RVA: 0x001DCADA File Offset: 0x001DACDA
		[CompilerGenerated]
		public bool method_20(Player x)
		{
			return x.ProfileId == this.ProfileId;
		}

		// Token: 0x060097D6 RID: 38870 RVA: 0x001DCAED File Offset: 0x001DACED
		[CompilerGenerated]
		public void method_21()
		{
			if (this.gparam_0 != null)
			{
				this.gparam_0.OnLeave -= this.vmethod_9;
			}
		}

		// Token: 0x060097D7 RID: 38871 RVA: 0x001DCB1F File Offset: 0x001DAD1F
		[CompilerGenerated]
		public void method_22()
		{
			this.clientPlayer_0.HealthController.DiedEvent -= this.method_23;
		}

		// Token: 0x060097D8 RID: 38872 RVA: 0x001DCB3D File Offset: 0x001DAD3D
		[CompilerGenerated]
		public void method_23(EDamageType damageType)
		{
			this.clientPlayer_0.TranslateNetCommands = false;
			this.gparam_0.vmethod_1();
			if (this.bool_2)
			{
				base.StartCoroutine(this.method_13());
			}
		}

		// Token: 0x04007C77 RID: 31863
		protected ClientWorld clientWorld_0;

		// Token: 0x04007C78 RID: 31864
		protected ClientGameWorld clientGameWorld_0;

		// Token: 0x04007C79 RID: 31865
		protected ProfileStatusClass profileStatusClass;

		// Token: 0x04007C7A RID: 31866
		protected Profile profile_0;

		// Token: 0x04007C7B RID: 31867
		protected Profile profile_1;

		// Token: 0x04007C7C RID: 31868
		protected IInputTree iInputTree;

		// Token: 0x04007C7D RID: 31869
		protected GameUI gameUI_0;

		// Token: 0x04007C7E RID: 31870
		protected Action action_2;

		// Token: 0x04007C7F RID: 31871
		protected Callback<ExitStatus, TimeSpan, MetricsClass> callback_0;

		// Token: 0x04007C80 RID: 31872
		protected Action action_3;

		// Token: 0x04007C81 RID: 31873
		private Coroutine coroutine_0;

		// Token: 0x04007C82 RID: 31874
		protected LocationSettingsClass.Location location_0;

		// Token: 0x04007C83 RID: 31875
		protected GInterface228 ginterface228_0;

		// Token: 0x04007C84 RID: 31876
		protected bool bool_2;

		// Token: 0x04007C85 RID: 31877
		protected ClientPlayer clientPlayer_0;

		// Token: 0x04007C86 RID: 31878
		protected TPlayerOwner gparam_0;

		// Token: 0x04007C87 RID: 31879
		protected readonly Dictionary<int, IPlayer> dictionary_0 = new Dictionary<int, IPlayer>();

		// Token: 0x04007C88 RID: 31880
		protected GClass2958 gclass2958_0;

		// Token: 0x04007C89 RID: 31881
		protected ESideType esideType_0;

		// Token: 0x04007C8A RID: 31882
		protected ERaidMode eraidMode_0;

		// Token: 0x04007C8B RID: 31883
		protected InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x04007C8C RID: 31884
		protected IBackEndSession iBackEndSession;

		// Token: 0x04007C8D RID: 31885
		protected MetricsCollectorClass metricsCollectorClass;

		// Token: 0x04007C8E RID: 31886
		protected MetricsEventsClass metricsEventsClass;

		// Token: 0x04007C8F RID: 31887
		protected GClass2656 gclass2656_0;

		// Token: 0x04007C90 RID: 31888
		protected BufferZoneDataReciever bufferZoneDataReciever_0;

		// Token: 0x04007C91 RID: 31889
		[CanBeNull]
		protected GClass24 gclass24_0;

		// Token: 0x04007C92 RID: 31890
		[CanBeNull]
		protected GClass2977 gclass2977_0;

		// Token: 0x04007C93 RID: 31891
		private readonly IDataReader iDataReader = new GClass1364(new byte[16384]);

		// Token: 0x04007C94 RID: 31892
		private GClass3541 gclass3541_0;

		// Token: 0x04007C95 RID: 31893
		[CompilerGenerated]
		private GameDateTime gameDateTime_0;

		// Token: 0x04007C96 RID: 31894
		[CompilerGenerated]
		private ulong ulong_0;

		// Token: 0x04007C97 RID: 31895
		[CompilerGenerated]
		private float float_1;

		// Token: 0x04007C98 RID: 31896
		[CompilerGenerated]
		private Action action_4;

		// Token: 0x04007C99 RID: 31897
		private GStruct161 gstruct161_0;

		// Token: 0x04007C9A RID: 31898
		protected readonly CancellationTokenSource cancellationTokenSource_0 = new CancellationTokenSource();

		// Token: 0x04007C9B RID: 31899
		private Result<ExitStatus, TimeSpan>? nullable_0;

		// Token: 0x04007C9C RID: 31900
		private float float_2;

		// Token: 0x04007C9D RID: 31901
		protected VoipSettingsClass voipSettingsClass;

		// Token: 0x04007C9E RID: 31902
		private float float_3;

		// Token: 0x04007C9F RID: 31903
		private uint uint_0 = 500U;

		// Token: 0x04007CA0 RID: 31904
		private DateTime dateTime_0 = DateTime.Now;

		// Token: 0x04007CA1 RID: 31905
		private DateTime dateTime_1 = DateTime.Now;

		// Token: 0x04007CA2 RID: 31906
		private DateTime dateTime_2 = DateTime.Now;

		// Token: 0x04007CA3 RID: 31907
		private string string_0 = "Method: '{0}' DeltaTime: {1}ms";

		// Token: 0x02002BF8 RID: 11256
		public class Class1652
		{
		}

		// Token: 0x02002BF9 RID: 11257
		[CompilerGenerated]
		[Serializable]
		public class Class1653
		{
			// Token: 0x06012F18 RID: 77592 RVA: 0x00245DF7 File Offset: 0x00243FF7
			public bool method_0(GClass3677 x)
			{
				return x != null && x.Prefab != null;
			}

			// Token: 0x06012F19 RID: 77593 RVA: 0x00245E0A File Offset: 0x0024400A
			public ResourceKey method_1(GClass3677 x)
			{
				return x.Prefab;
			}

			// Token: 0x06012F1A RID: 77594 RVA: 0x00245E12 File Offset: 0x00244012
			public bool method_2(ResourceKey x)
			{
				return !x.IsNullOrEmpty();
			}

			// Token: 0x06012F1B RID: 77595 RVA: 0x00245E1D File Offset: 0x0024401D
			public void method_3(SmallPhysicsObject x)
			{
				x.ResetToDefaultPositions();
			}

			// Token: 0x0400F828 RID: 63528
			public static readonly NetworkGame<TPlayerOwner>.Class1653 class1653_0 = new NetworkGame<TPlayerOwner>.Class1653();

			// Token: 0x0400F829 RID: 63529
			public static Func<GClass3677, bool> func_0;

			// Token: 0x0400F82A RID: 63530
			public static Func<GClass3677, ResourceKey> func_1;

			// Token: 0x0400F82B RID: 63531
			public static Func<ResourceKey, bool> func_2;

			// Token: 0x0400F82C RID: 63532
			public static Action<SmallPhysicsObject> action_0;
		}

		// Token: 0x02002BFA RID: 11258
		[CompilerGenerated]
		public class Class1654
		{
			// Token: 0x06012F1D RID: 77597 RVA: 0x00245E2D File Offset: 0x0024402D
			public void method_0()
			{
				this.point.OnStatusChanged -= this.networkGame_0.method_9;
			}

			// Token: 0x0400F82D RID: 63533
			public ExfiltrationPoint point;

			// Token: 0x0400F82E RID: 63534
			public NetworkGame<T> networkGame_0;
		}

		// Token: 0x02002BFB RID: 11259
		[CompilerGenerated]
		public class Class1655
		{
			// Token: 0x06012F1F RID: 77599 RVA: 0x00245E53 File Offset: 0x00244053
			public void method_0()
			{
				this.point.OnStatusChanged -= this.networkGame_0.method_9;
			}

			// Token: 0x0400F82F RID: 63535
			public SecretExfiltrationPoint point;

			// Token: 0x0400F830 RID: 63536
			public NetworkGame<T> networkGame_0;
		}

		// Token: 0x02002BFC RID: 11260
		[CompilerGenerated]
		public class Class1656
		{
			// Token: 0x06012F21 RID: 77601 RVA: 0x00245E79 File Offset: 0x00244079
			public bool method_0(MineDirectional mine)
			{
				return Vector3.Distance(mine.transform.position, this.minePosition) < Mathf.Epsilon;
			}

			// Token: 0x0400F831 RID: 63537
			public Vector3 minePosition;
		}

		// Token: 0x02002BFD RID: 11261
		[CompilerGenerated]
		public class Class1657
		{
			// Token: 0x06012F23 RID: 77603 RVA: 0x006A9574 File Offset: 0x006A7774
			public void method_0()
			{
				this.networkGame_0.gameUI_0.TimerPanel.Close();
				if (this.networkGame_0.gparam_0 != null)
				{
					this.networkGame_0.gparam_0.vmethod_1();
				}
				this.networkGame_0.vmethod_12();
				this.complete = true;
			}

			// Token: 0x0400F832 RID: 63538
			public NetworkGame<T> networkGame_0;

			// Token: 0x0400F833 RID: 63539
			public bool complete;
		}

		// Token: 0x02002BFE RID: 11262
		[CompilerGenerated]
		public class Class1658
		{
			// Token: 0x06012F25 RID: 77605 RVA: 0x00245EA8 File Offset: 0x002440A8
			public void method_0()
			{
				this.complete = true;
			}

			// Token: 0x06012F26 RID: 77606 RVA: 0x00245EB1 File Offset: 0x002440B1
			public void method_1()
			{
				this.method_0();
				this.context.OnClose -= this.method_1;
			}

			// Token: 0x0400F834 RID: 63540
			public bool complete;

			// Token: 0x0400F835 RID: 63541
			public GClass3835 context;
		}

		// Token: 0x02002BFF RID: 11263
		[CompilerGenerated]
		public class Class1659
		{
			// Token: 0x06012F28 RID: 77608 RVA: 0x00245ED8 File Offset: 0x002440D8
			public GClass3677 method_0(string x)
			{
				return this.customizationSolver.GetItem(x);
			}

			// Token: 0x06012F29 RID: 77609 RVA: 0x00245EEB File Offset: 0x002440EB
			public ResourceKey method_1(GClass3677 x)
			{
				return this.customizationSolver.GetWatchBundle(x.Id).WatchPrefab;
			}

			// Token: 0x06012F2A RID: 77610 RVA: 0x00245F03 File Offset: 0x00244103
			public void method_2(LoadingProgressStruct p)
			{
				this.networkGame_0.SetMatchmakerStatus("Loading loot... " + p.Stage.ToString(), new float?(p.Progress));
			}

			// Token: 0x0400F836 RID: 63542
			public CustomizationSolverClass customizationSolver;

			// Token: 0x0400F837 RID: 63543
			public NetworkGame<T> networkGame_0;
		}

		// Token: 0x02002C00 RID: 11264
		[CompilerGenerated]
		public class Class1660
		{
			// Token: 0x06012F2C RID: 77612 RVA: 0x00245F3F File Offset: 0x0024413F
			public void method_0()
			{
				Array.Copy(this.originalSubsystems, this.parent.subSystemList, this.parent.subSystemList.Length);
				PlayerLoop.SetPlayerLoop(this.currentLoop);
			}

			// Token: 0x0400F838 RID: 63544
			public PlayerLoopSystem[] originalSubsystems;

			// Token: 0x0400F839 RID: 63545
			public PlayerLoopSystem parent;

			// Token: 0x0400F83A RID: 63546
			public PlayerLoopSystem currentLoop;
		}

		// Token: 0x02002C01 RID: 11265
		[CompilerGenerated]
		public class Class1661
		{
			// Token: 0x06012F2E RID: 77614 RVA: 0x006A95D8 File Offset: 0x006A77D8
			public void method_0(IResult result)
			{
				this.networkGame_0.clientPlayer_0.Profile.EftStats.TotalInGameTime = this.networkGame_0.iBackEndSession.TotalInGameTime;
				this.callback(new Result<int>(this.id, result.Error));
				this.networkGame_0.vmethod_2(this.networkGame_0.clientPlayer_0);
				this.networkGame_0.vmethod_3(this.networkGame_0.clientPlayer_0);
			}

			// Token: 0x0400F83B RID: 63547
			public NetworkGame<T> networkGame_0;

			// Token: 0x0400F83C RID: 63548
			public Callback<int> callback;

			// Token: 0x0400F83D RID: 63549
			public int id;
		}
	}
}
