using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using CommonAssets.Scripts.Game;
using EFT.Interactive;
using UnityEngine;

namespace EFT.BufferZone
{
	// Token: 0x02001C97 RID: 7319
	public class BufferInnerZone : MonoBehaviour
	{
		// Token: 0x17002697 RID: 9879
		// (get) Token: 0x0600DDA9 RID: 56745 RVA: 0x0020A967 File Offset: 0x00208B67
		public BackendConfigSettingsClass.GClass1743 Settings
		{
			get
			{
				return BufferZoneControllerClass.Instance.Settings;
			}
		}

		// Token: 0x17002698 RID: 9880
		// (get) Token: 0x0600DDAA RID: 56746 RVA: 0x0020A973 File Offset: 0x00208B73
		public bool HasCustomer
		{
			get
			{
				return this.gclass1628_0.Count > 0;
			}
		}

		// Token: 0x17002699 RID: 9881
		// (get) Token: 0x0600DDAB RID: 56747 RVA: 0x0020A983 File Offset: 0x00208B83
		public float CurrentPlayerRemainingUsageTime
		{
			get
			{
				return this.Settings.CustomerAccessTime - (GClass1891.PastTime - this.float_0);
			}
		}

		// Token: 0x1700269A RID: 9882
		// (get) Token: 0x0600DDAC RID: 56748 RVA: 0x0020A99D File Offset: 0x00208B9D
		// (set) Token: 0x0600DDAD RID: 56749 RVA: 0x0020A9A5 File Offset: 0x00208BA5
		public bool IsZoneAvailableForInteractions { get; set; } = true;

		// Token: 0x140003AB RID: 939
		// (add) Token: 0x0600DDAE RID: 56750 RVA: 0x0058839C File Offset: 0x0058659C
		// (remove) Token: 0x0600DDAF RID: 56751 RVA: 0x005883D4 File Offset: 0x005865D4
		public event Action<string, bool> OnPlayerInZoneStatusChanged
		{
			[CompilerGenerated]
			add
			{
				Action<string, bool> action = this.action_0;
				Action<string, bool> action2;
				do
				{
					action2 = action;
					Action<string, bool> value2 = (Action<string, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<string, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string, bool> action = this.action_0;
				Action<string, bool> action2;
				do
				{
					action2 = action;
					Action<string, bool> value2 = (Action<string, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<string, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600DDB0 RID: 56752 RVA: 0x0058840C File Offset: 0x0058660C
		public void Awake()
		{
			this.availabilityShowingLamp.Switch(Turnable.EState.SmoothOff);
			this.enterZoneTriggerHandler.OnTriggerEnter += this.method_7;
			this.exitZoneTriggerHandler.OnTriggerEnter += this.method_8;
			this.exitZoneTriggerHandler.OnTriggerExit += this.method_8;
			foreach (PhysicsTriggerHandler physicsTriggerHandler in this.nearBufferZoneEntranceTriggerHandlers)
			{
				physicsTriggerHandler.OnTriggerEnter += this.method_4;
			}
		}

		// Token: 0x0600DDB1 RID: 56753 RVA: 0x005884BC File Offset: 0x005866BC
		public void Update()
		{
			if (!this.HasCustomer)
			{
				return;
			}
			IPlayer player = this.gclass1628_0[0];
			if (!player.IsYourPlayer)
			{
				return;
			}
			float currentPlayerRemainingUsageTime = this.CurrentPlayerRemainingUsageTime;
			this.method_5(player.ProfileId, currentPlayerRemainingUsageTime);
			if (currentPlayerRemainingUsageTime <= 0f)
			{
				EndByExitTrigerScenario.GInterface146 ginterface = Singleton<AbstractGame>.Instance as EndByExitTrigerScenario.GInterface146;
				this.method_11(player);
				if (Singleton<AbstractGame>.Instance is LocalGame)
				{
					ginterface.StopSession(player.ProfileId, ExitStatus.MissingInAction, string.Empty);
				}
				this.gclass1628_0.Clear();
				return;
			}
			if (!this.bool_0)
			{
				this.bool_0 = true;
				if (currentPlayerRemainingUsageTime < this.Settings.CustomerKickNotifTime)
				{
					this.method_0();
				}
				else
				{
					BufferZoneControllerClass.Instance.ShowTimerRemindNotification();
				}
			}
			if (!this.bool_1 && currentPlayerRemainingUsageTime < this.Settings.CustomerKickNotifTime)
			{
				this.method_0();
			}
			if (!this.bool_2 && !this.bool_1 && currentPlayerRemainingUsageTime <= 180f)
			{
				if (currentPlayerRemainingUsageTime > 105f)
				{
					GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3545>().Invoke(GClass3545.EZoneState.TimeEndingWarning);
				}
				else
				{
					this.bool_3 = true;
				}
				this.bool_2 = true;
			}
			if (!this.bool_3 && currentPlayerRemainingUsageTime <= 105f)
			{
				GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3545>().Invoke(GClass3545.EZoneState.CantShowTimeEndingWarning);
				this.bool_3 = true;
			}
		}

		// Token: 0x0600DDB2 RID: 56754 RVA: 0x005885F4 File Offset: 0x005867F4
		public void OnDestroy()
		{
			this.enterZoneTriggerHandler.OnTriggerEnter -= this.method_7;
			this.exitZoneTriggerHandler.OnTriggerEnter -= this.method_8;
			this.exitZoneTriggerHandler.OnTriggerExit -= this.method_8;
			this.action_0 = null;
			foreach (PhysicsTriggerHandler physicsTriggerHandler in this.nearBufferZoneEntranceTriggerHandlers)
			{
				physicsTriggerHandler.OnTriggerEnter -= this.method_4;
			}
			this.cancellationTokenSource_0.Cancel();
		}

		// Token: 0x0600DDB3 RID: 56755 RVA: 0x005886A8 File Offset: 0x005868A8
		public void SetUpReferences(BufferZoneContainer bufferZoneContainer)
		{
			this.bufferOuterBattleZone_0 = bufferZoneContainer.BattleOuterZone;
			this.bufferGateSwitcher_0 = bufferZoneContainer.OuterSwitcher;
			this.bufferGateSwitcher_1 = bufferZoneContainer.InnerSwitcher;
			this.bufferGates_0 = bufferZoneContainer.Gates;
			this.bufferGateSwitcher_1.OnIntercatWithSwitch += this.method_3;
			this.bufferGateSwitcher_0.OnIntercatWithSwitch += this.method_3;
			this.bufferGates_0.OnDoorStateChanged += this.method_2;
		}

		// Token: 0x0600DDB4 RID: 56756 RVA: 0x0020A9AE File Offset: 0x00208BAE
		public void method_0()
		{
			this.bool_1 = true;
			BufferZoneControllerClass.Instance.ShowGateKickAlarmNotification();
			GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3545>().Invoke(GClass3545.EZoneState.KickSoon);
		}

		// Token: 0x0600DDB5 RID: 56757 RVA: 0x0058872C File Offset: 0x0058692C
		public bool IsPlayerHaveAccess(string profileID)
		{
			bool flag;
			return this.dictionary_1.TryGetValue(profileID, out flag) && flag;
		}

		// Token: 0x0600DDB6 RID: 56758 RVA: 0x0058874C File Offset: 0x0058694C
		public void ChangePlayerAccessStatus(string profileID, bool status)
		{
			this.dictionary_1[profileID] = status;
			if (!status)
			{
				float num = this.GetUserRemainingUsageTime(profileID);
				num = Mathf.Clamp(num, 0f, 60f);
				this.method_5(profileID, num);
				if (this.HasCustomer && string.Equals(this.gclass1628_0[0].ProfileId, profileID))
				{
					this.method_6();
				}
			}
		}

		// Token: 0x0600DDB7 RID: 56759 RVA: 0x0020A9D1 File Offset: 0x00208BD1
		public bool method_1(Player player)
		{
			return player.HandsIsEmpty || player.HandsController is Player.MedsController;
		}

		// Token: 0x0600DDB8 RID: 56760 RVA: 0x005887B4 File Offset: 0x005869B4
		public void method_2(WorldInteractiveObject gates, EDoorState stateBefore, EDoorState stateAfter)
		{
			if (stateAfter == EDoorState.Shut)
			{
				this.UnallowAllCustomersToPassFilter();
				if (this.HasCustomer)
				{
					foreach (IPlayer player in this.gclass1628_0)
					{
						this.AllowCustomerPassFilter(player, true);
						Player player2 = player as Player;
						if (player2 != null)
						{
							player2.CanManipulateWithHandsInBufferZone = false;
							if (player2.IsYourPlayer)
							{
								this.method_10(player2);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600DDB9 RID: 56761 RVA: 0x0020A9EB File Offset: 0x00208BEB
		public void method_3(EInteractionType interactionType, bool isOuterGateSwitcher, IPlayer interactingPlayer)
		{
			if (interactingPlayer == null)
			{
				return;
			}
			if (interactionType == EInteractionType.Open && !isOuterGateSwitcher)
			{
				if (interactingPlayer.IsYourPlayer)
				{
					GamePlayerOwner.MyPlayer.CanManipulateWithHandsInBufferZone = true;
				}
				this.method_9(interactingPlayer).HandleExceptions();
			}
		}

		// Token: 0x0600DDBA RID: 56762 RVA: 0x00588838 File Offset: 0x00586A38
		public void method_4(Collider col)
		{
			IPlayerOwner alivePlayerBridgeByCollider = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByCollider(col);
			if (alivePlayerBridgeByCollider != null && alivePlayerBridgeByCollider.iPlayer.IsInBufferZone)
			{
				if (alivePlayerBridgeByCollider.iPlayer.IsYourPlayer)
				{
					GamePlayerOwner.MyPlayer.CanManipulateWithHandsInBufferZone = false;
					this.method_10(GamePlayerOwner.MyPlayer);
				}
				return;
			}
		}

		// Token: 0x0600DDBB RID: 56763 RVA: 0x0020AA16 File Offset: 0x00208C16
		public bool IsPlayerInZone(IPlayer player)
		{
			return this.gclass1628_0.Contains(player);
		}

		// Token: 0x0600DDBC RID: 56764 RVA: 0x0020AA24 File Offset: 0x00208C24
		public bool IsPlayerDyingInZone(IPlayer player)
		{
			return this.gclass1628_1.Contains(player) || this.gclass1628_0.Contains(player);
		}

		// Token: 0x0600DDBD RID: 56765 RVA: 0x00588888 File Offset: 0x00586A88
		public void AllowCustomerPassFilter(IPlayer iPlayer, bool allow = true)
		{
			if (iPlayer == null)
			{
				return;
			}
			EFTPhysicsClass.IgnoreCollision(iPlayer.CharacterController.GetCollider(), this._customerFilterCollider, allow);
			Player player = iPlayer as Player;
			if (player != null)
			{
				Physics.IgnoreCollision(player.POM.Collider, this._customerFilterCollider, allow);
				player.POM.IgnoreCollider(this._customerFilterCollider, allow);
			}
		}

		// Token: 0x0600DDBE RID: 56766 RVA: 0x005888E4 File Offset: 0x00586AE4
		public void UnallowAllCustomersToPassFilter()
		{
			GameWorld instance = Singleton<GameWorld>.Instance;
			if (instance == null)
			{
				return;
			}
			foreach (IPlayer player in instance.RegisteredPlayers)
			{
				if (player != null && player.HealthController != null && player.HealthController.IsAlive)
				{
					this.AllowCustomerPassFilter(player, false);
				}
			}
		}

		// Token: 0x0600DDBF RID: 56767 RVA: 0x00588964 File Offset: 0x00586B64
		public void ChangeZoneInteractionAvailability(bool isAvailable, EBufferZoneData changesDataType)
		{
			bool isZoneAvailableForInteractions = this.IsZoneAvailableForInteractions;
			this.IsZoneAvailableForInteractions = isAvailable;
			if (isZoneAvailableForInteractions && !isAvailable && this.HasCustomer)
			{
				this.method_6();
				if (this.gclass1628_0[0].IsYourPlayer)
				{
					if (changesDataType != EBufferZoneData.DisableByZryachiyDead)
					{
						if (changesDataType == EBufferZoneData.DisableByPlayerDead)
						{
							GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3545>().Invoke(GClass3545.EZoneState.DisabledAfterPlayerKilled);
						}
					}
					else
					{
						GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3545>().Invoke(GClass3545.EZoneState.DisabledAfterZryachiyKilled);
					}
				}
			}
			if (!isAvailable)
			{
				this.availabilityShowingLamp.Switch(Turnable.EState.On);
			}
		}

		// Token: 0x0600DDC0 RID: 56768 RVA: 0x0020AA42 File Offset: 0x00208C42
		public float GetUserRemainingUsageTime(string playerProfileID)
		{
			if (!this.dictionary_0.ContainsKey(playerProfileID))
			{
				this.method_5(playerProfileID, this.Settings.CustomerAccessTime);
			}
			return this.dictionary_0[playerProfileID];
		}

		// Token: 0x0600DDC1 RID: 56769 RVA: 0x0020AA70 File Offset: 0x00208C70
		public void method_5(string playerProfileID, float time)
		{
			this.dictionary_0[playerProfileID] = time;
		}

		// Token: 0x0600DDC2 RID: 56770 RVA: 0x005889E0 File Offset: 0x00586BE0
		public void method_6()
		{
			if (this.CurrentPlayerRemainingUsageTime <= 60f)
			{
				return;
			}
			this.float_0 = 60f - this.Settings.CustomerAccessTime + GClass1891.PastTime;
			float currentPlayerRemainingUsageTime = this.CurrentPlayerRemainingUsageTime;
			this.method_5(this.gclass1628_0[0].ProfileId, currentPlayerRemainingUsageTime);
		}

		// Token: 0x0600DDC3 RID: 56771 RVA: 0x0020AA7F File Offset: 0x00208C7F
		public void Serialize(EFTWriterClass writer)
		{
			writer.WriteBool(this.IsZoneAvailableForInteractions);
		}

		// Token: 0x0600DDC4 RID: 56772 RVA: 0x00588A38 File Offset: 0x00586C38
		public Task HandlePlayerReconnected(bool isInBufferZone, IPlayer player, int bufferZoneUsageTimeLeft, Task onCurrentHandsControllerSpawned)
		{
			BufferInnerZone.Struct965 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.bufferInnerZone_0 = this;
			@struct.isInBufferZone = isInBufferZone;
			@struct.player = player;
			@struct.bufferZoneUsageTimeLeft = bufferZoneUsageTimeLeft;
			@struct.onCurrentHandsControllerSpawned = onCurrentHandsControllerSpawned;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BufferInnerZone.Struct965>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600DDC5 RID: 56773 RVA: 0x00588A9C File Offset: 0x00586C9C
		public void method_7(Collider col)
		{
			IPlayerOwner alivePlayerBridgeByCollider = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByCollider(col);
			if (alivePlayerBridgeByCollider == null)
			{
				return;
			}
			if (this.gclass1628_0.Contains(alivePlayerBridgeByCollider.iPlayer))
			{
				return;
			}
			this.gclass1628_0.Add(alivePlayerBridgeByCollider.iPlayer);
			Action<string, bool> action = this.action_0;
			if (action != null)
			{
				action(alivePlayerBridgeByCollider.iPlayer.ProfileId, true);
			}
			alivePlayerBridgeByCollider.iPlayer.IsInBufferZone = true;
			GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3562>().Invoke(alivePlayerBridgeByCollider.iPlayer, true);
			if (alivePlayerBridgeByCollider.iPlayer.IsYourPlayer)
			{
				GamePlayerOwner.MyPlayer.CanManipulateWithHandsInBufferZone = false;
				this.method_12(this.cancellationTokenSource_0.Token).HandleExceptions();
				GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3557>().Invoke(true, false);
				this.method_10(GamePlayerOwner.MyPlayer);
			}
			this.float_0 = GClass1891.PastTime - (this.Settings.CustomerAccessTime - this.GetUserRemainingUsageTime(alivePlayerBridgeByCollider.iPlayer.ProfileId));
			if ((!BufferZoneControllerClass.Instance.IsPlayerHaveAccessToInnerZone(alivePlayerBridgeByCollider.iPlayer.ProfileId) || !this.IsZoneAvailableForInteractions) && this.CurrentPlayerRemainingUsageTime > 60f)
			{
				this.float_0 = 60f - this.Settings.CustomerAccessTime + GClass1891.PastTime;
				float currentPlayerRemainingUsageTime = this.CurrentPlayerRemainingUsageTime;
				this.method_5(alivePlayerBridgeByCollider.iPlayer.ProfileId, currentPlayerRemainingUsageTime);
			}
			alivePlayerBridgeByCollider.iPlayer.OnIPlayerDeadOrUnspawn += this.method_11;
			this.availabilityShowingLamp.Switch(Turnable.EState.On);
		}

		// Token: 0x0600DDC6 RID: 56774 RVA: 0x00588C18 File Offset: 0x00586E18
		public void method_8(Collider col)
		{
			if (!base.enabled)
			{
				return;
			}
			IPlayerOwner alivePlayerBridgeByCollider = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByCollider(col);
			if (alivePlayerBridgeByCollider != null && alivePlayerBridgeByCollider.iPlayer.IsInBufferZone)
			{
				this.method_11(alivePlayerBridgeByCollider.iPlayer);
				if (alivePlayerBridgeByCollider.iPlayer.IsYourPlayer)
				{
					this.bool_0 = false;
					this.method_12(this.cancellationTokenSource_0.Token).HandleExceptions();
					this.method_9(GamePlayerOwner.MyPlayer).HandleExceptions();
					GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3557>().Invoke(false, false);
				}
				return;
			}
		}

		// Token: 0x0600DDC7 RID: 56775 RVA: 0x00588CA4 File Offset: 0x00586EA4
		public Task method_9(IPlayer player)
		{
			BufferInnerZone.Struct966 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.bufferInnerZone_0 = this;
			@struct.player = player;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BufferInnerZone.Struct966>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600DDC8 RID: 56776 RVA: 0x00588CF0 File Offset: 0x00586EF0
		public void method_10(Player player)
		{
			if (!player.IsYourPlayer)
			{
				return;
			}
			this.dictionary_2[player.ProfileId] = true;
			if (!this.method_1(player))
			{
				player.SetEmptyHands(new Callback<GInterface198>(BufferInnerZone.Class2644.class2644_0.method_0));
			}
		}

		// Token: 0x0600DDC9 RID: 56777 RVA: 0x00588D48 File Offset: 0x00586F48
		public void HandlePlayerLeftZoneFromServer(string profileID)
		{
			if (!this.HasCustomer)
			{
				return;
			}
			IPlayer player = null;
			foreach (IPlayer player2 in this.gclass1628_0)
			{
				if (string.Equals(player2.ProfileId, profileID))
				{
					player = player2;
					break;
				}
			}
			if (player == null)
			{
				return;
			}
			this.method_11(player);
		}

		// Token: 0x0600DDCA RID: 56778 RVA: 0x00588DB8 File Offset: 0x00586FB8
		public void method_11(IPlayer player)
		{
			if (this.gclass1628_0.Remove(player))
			{
				this.method_5(player.ProfileId, this.CurrentPlayerRemainingUsageTime);
			}
			player.IsInBufferZone = false;
			GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3562>().Invoke(player, false);
			if (!player.HealthController.IsAlive)
			{
				this.gclass1628_1.Add(player);
			}
			if (this.IsZoneAvailableForInteractions)
			{
				this.availabilityShowingLamp.Switch(Turnable.EState.SmoothOff);
			}
			player.OnIPlayerDeadOrUnspawn -= this.method_11;
			Action<string, bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(player.ProfileId, false);
		}

		// Token: 0x0600DDCB RID: 56779 RVA: 0x00588E54 File Offset: 0x00587054
		public Task method_12(CancellationToken cancellationToken)
		{
			BufferInnerZone.Struct964 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.bufferInnerZone_0 = this;
			@struct.cancellationToken = cancellationToken;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BufferInnerZone.Struct964>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400A906 RID: 43270
		[SerializeField]
		private LampController availabilityShowingLamp;

		// Token: 0x0400A907 RID: 43271
		[SerializeField]
		private Collider _customerFilterCollider;

		// Token: 0x0400A908 RID: 43272
		[SerializeField]
		private PhysicsTriggerHandler enterZoneTriggerHandler;

		// Token: 0x0400A909 RID: 43273
		[SerializeField]
		private PhysicsTriggerHandler exitZoneTriggerHandler;

		// Token: 0x0400A90A RID: 43274
		[SerializeField]
		private List<PhysicsTriggerHandler> nearBufferZoneEntranceTriggerHandlers = new List<PhysicsTriggerHandler>();

		// Token: 0x0400A90B RID: 43275
		private const int int_0 = 60;

		// Token: 0x0400A90C RID: 43276
		private const int int_1 = 180;

		// Token: 0x0400A90D RID: 43277
		private const int int_2 = 105;

		// Token: 0x0400A90E RID: 43278
		private readonly GClass1628<IPlayer> gclass1628_0 = new GClass1628<IPlayer>();

		// Token: 0x0400A90F RID: 43279
		private readonly GClass1628<IPlayer> gclass1628_1 = new GClass1628<IPlayer>();

		// Token: 0x0400A910 RID: 43280
		private Dictionary<string, float> dictionary_0 = new Dictionary<string, float>();

		// Token: 0x0400A911 RID: 43281
		private float float_0;

		// Token: 0x0400A912 RID: 43282
		private bool bool_0;

		// Token: 0x0400A913 RID: 43283
		private bool bool_1;

		// Token: 0x0400A914 RID: 43284
		private bool bool_2;

		// Token: 0x0400A915 RID: 43285
		private bool bool_3;

		// Token: 0x0400A916 RID: 43286
		private BufferOuterBattleZone bufferOuterBattleZone_0;

		// Token: 0x0400A917 RID: 43287
		private BufferGateSwitcher bufferGateSwitcher_0;

		// Token: 0x0400A918 RID: 43288
		private BufferGateSwitcher bufferGateSwitcher_1;

		// Token: 0x0400A919 RID: 43289
		private BufferGates bufferGates_0;

		// Token: 0x0400A91A RID: 43290
		private CancellationTokenSource cancellationTokenSource_0 = new CancellationTokenSource();

		// Token: 0x0400A91B RID: 43291
		private Dictionary<string, bool> dictionary_1 = new Dictionary<string, bool>();

		// Token: 0x0400A91C RID: 43292
		private Dictionary<string, bool> dictionary_2 = new Dictionary<string, bool>();

		// Token: 0x0400A91D RID: 43293
		[CompilerGenerated]
		private bool bool_4;

		// Token: 0x0400A91E RID: 43294
		[CompilerGenerated]
		private Action<string, bool> action_0;

		// Token: 0x02003325 RID: 13093
		[CompilerGenerated]
		[Serializable]
		public class Class2644
		{
			// Token: 0x06014736 RID: 83766 RVA: 0x00256273 File Offset: 0x00254473
			public void method_0(Result<GInterface198> result)
			{
			}

			// Token: 0x040111A2 RID: 70050
			public static readonly BufferInnerZone.Class2644 class2644_0 = new BufferInnerZone.Class2644();

			// Token: 0x040111A3 RID: 70051
			public static Callback<GInterface198> callback_0;
		}
	}
}
