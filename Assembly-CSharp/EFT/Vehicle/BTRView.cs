using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Audio.Vehicles.BTR;
using Comfort.Common;
using EFT.Ballistics;
using EFT.GlobalEvents;
using EFT.InputSystem;
using EFT.NextObservedPlayer;
using EFT.UI;
using EFT.UI.Screens;
using EFT.Vehicle.Vehicles;
using UnityEngine;

namespace EFT.Vehicle
{
	// Token: 0x02001B5B RID: 7003
	public class BTRView : MonoBehaviour
	{
		// Token: 0x1700245C RID: 9308
		// (get) Token: 0x0600D4D8 RID: 54488 RVA: 0x00204E6E File Offset: 0x0020306E
		// (set) Token: 0x0600D4D9 RID: 54489 RVA: 0x00204E76 File Offset: 0x00203076
		public float CurrentSpeed { get; set; }

		// Token: 0x1700245D RID: 9309
		// (get) Token: 0x0600D4DA RID: 54490 RVA: 0x00204E7F File Offset: 0x0020307F
		// (set) Token: 0x0600D4DB RID: 54491 RVA: 0x00204E87 File Offset: 0x00203087
		public float MoveSpeed { get; set; }

		// Token: 0x1700245E RID: 9310
		// (get) Token: 0x0600D4DC RID: 54492 RVA: 0x00204E90 File Offset: 0x00203090
		// (set) Token: 0x0600D4DD RID: 54493 RVA: 0x00204E98 File Offset: 0x00203098
		public int TimeToEndPause
		{
			get
			{
				return this._timeToEndPause;
			}
			set
			{
				this._timeToEndPause = value;
				if (this._needToNotify)
				{
					if (this._timeToEndPause == 10)
					{
						this._needToNotify = false;
						Action onCautionState = BTRControllerClass.Instance.TransferItemsController.OnCautionState;
						if (onCautionState == null)
						{
							return;
						}
						onCautionState();
						return;
					}
				}
			}
		}

		// Token: 0x1700245F RID: 9311
		// (get) Token: 0x0600D4DE RID: 54494 RVA: 0x00204ED6 File Offset: 0x002030D6
		public bool IsMyPlayerInRange
		{
			get
			{
				return this._isPlayerInRange;
			}
		}

		// Token: 0x17002460 RID: 9312
		// (get) Token: 0x0600D4DF RID: 54495 RVA: 0x00204EDE File Offset: 0x002030DE
		// (set) Token: 0x0600D4E0 RID: 54496 RVA: 0x00204EE6 File Offset: 0x002030E6
		public bool PlaceUpdated { get; set; }

		// Token: 0x14000388 RID: 904
		// (add) Token: 0x0600D4E1 RID: 54497 RVA: 0x00572C94 File Offset: 0x00570E94
		// (remove) Token: 0x0600D4E2 RID: 54498 RVA: 0x00572CCC File Offset: 0x00570ECC
		public event Action<EBtrState> OnStateChanged;

		// Token: 0x17002461 RID: 9313
		// (get) Token: 0x0600D4E3 RID: 54499 RVA: 0x00204EEF File Offset: 0x002030EF
		// (set) Token: 0x0600D4E4 RID: 54500 RVA: 0x00204EF7 File Offset: 0x002030F7
		public EBtrState BtrState
		{
			get
			{
				return this._btrState;
			}
			set
			{
				if (this._btrState == value)
				{
					return;
				}
				this._btrState = value;
				this._needToNotify = (this._btrState == EBtrState.Stop);
				Action<EBtrState> onStateChanged = this.OnStateChanged;
				if (onStateChanged == null)
				{
					return;
				}
				onStateChanged(this._btrState);
			}
		}

		// Token: 0x17002462 RID: 9314
		// (get) Token: 0x0600D4E5 RID: 54501 RVA: 0x00204F2F File Offset: 0x0020312F
		// (set) Token: 0x0600D4E6 RID: 54502 RVA: 0x00204F37 File Offset: 0x00203137
		public Quaternion TargetRotation { get; set; }

		// Token: 0x0600D4E7 RID: 54503 RVA: 0x00572D04 File Offset: 0x00570F04
		public void Start()
		{
			this.method_1();
			this.method_2();
			this._hitReactor = new GClass3732(this._ballisticCollider, new Action<DamageInfoStruct>(this.method_3));
			this._cachedTransform = base.transform;
			this._targetPosition = this._cachedTransform.position;
			this.TargetRotation = this._cachedTransform.rotation;
			BTRSide[] btrSides = this._btrSides;
			for (int i = 0; i < btrSides.Length; i++)
			{
				btrSides[i].Init(this);
			}
			Application.onBeforeRender += this.method_4;
			this._unsubscribeOnDispose = (Action)Delegate.Combine(this._unsubscribeOnDispose, GlobalEventHandlerClass.Instance.SubscribeOnEvent<BtrSpawnOnThePathEvent>(new Action<BtrSpawnOnThePathEvent>(this.method_0)));
			this.method_19();
			BtrViewReadyEvent btrViewReadyEvent = GlobalEventHandlerClass.Instance.CreateCommonEvent<BtrViewReadyEvent>();
			if (GamePlayerOwner.MyPlayer != null)
			{
				btrViewReadyEvent.Invoke(GamePlayerOwner.MyPlayer.ProfileId);
			}
		}

		// Token: 0x0600D4E8 RID: 54504 RVA: 0x00572DF4 File Offset: 0x00570FF4
		public void method_0(BtrSpawnOnThePathEvent spawnEvent)
		{
			if (spawnEvent.PlayerProfileId == string.Empty || spawnEvent.PlayerProfileId == GamePlayerOwner.MyPlayer.ProfileId)
			{
				base.transform.position = spawnEvent.Position;
				base.transform.rotation = spawnEvent.Rotation;
				this._cachedTransform.position = spawnEvent.Position;
				this._cachedTransform.rotation = spawnEvent.Rotation;
				this._targetPosition = spawnEvent.Position;
				this.TargetRotation = spawnEvent.Rotation;
				this.enableSyncPosition = true;
			}
		}

		// Token: 0x0600D4E9 RID: 54505 RVA: 0x00572E90 File Offset: 0x00571090
		public void method_1()
		{
			base.transform.tag = "Vehicle";
			Transform[] componentsInChildren = base.gameObject.GetComponentsInChildren<Transform>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].tag = "Vehicle";
			}
		}

		// Token: 0x0600D4EA RID: 54506 RVA: 0x00204F40 File Offset: 0x00203140
		public void method_2()
		{
			this._soundController.Initialize(this, (float)this._goInDurationMs, (float)this._goOutDurationMs);
		}

		// Token: 0x0600D4EB RID: 54507 RVA: 0x00204F5C File Offset: 0x0020315C
		public void method_3(DamageInfoStruct damageInfo)
		{
		}

		// Token: 0x0600D4EC RID: 54508 RVA: 0x00204F5E File Offset: 0x0020315E
		public void OnDestroy()
		{
			Application.onBeforeRender -= this.method_4;
			GClass3732 hitReactor = this._hitReactor;
			if (hitReactor != null)
			{
				hitReactor.Dispose();
			}
			Action unsubscribeOnDispose = this._unsubscribeOnDispose;
			if (unsubscribeOnDispose != null)
			{
				unsubscribeOnDispose();
			}
			this._unsubscribeOnDispose = null;
		}

		// Token: 0x0600D4ED RID: 54509 RVA: 0x00572ED4 File Offset: 0x005710D4
		public void Update()
		{
			this.method_5();
			this.method_6();
			bool flag = (this.PhysicsRoot.transform.localEulerAngles.x > this._angleReset.x && this.PhysicsRoot.transform.localEulerAngles.x < 360f - this._angleReset.x) || (this.PhysicsRoot.transform.localEulerAngles.z > this._angleReset.z && this.PhysicsRoot.transform.localEulerAngles.z < 360f - this._angleReset.z) || (this.PhysicsRoot.transform.localEulerAngles.z > this._angleReset.x * -1f && this.PhysicsRoot.transform.localEulerAngles.x < -360f + this._angleReset.x) || (this.PhysicsRoot.transform.localEulerAngles.z > this._angleReset.z * -1f && this.PhysicsRoot.transform.localEulerAngles.z < -360f + this._angleReset.z);
			if (Vector3.Distance(this.PhysicsRoot.position, base.transform.position) > this._fallFactor || flag)
			{
				this.PhysicsRoot.localPosition = Vector3.zero;
				this.PhysicsRoot.localEulerAngles = Vector3.zero;
				this.PhysicsRoot.GetComponent<Rigidbody>().ResetInertiaTensor();
			}
			this._previousPosition = this._cachedTransform.position;
			if (this.CurrentSpeed > 0f && !this.suspension.suspensionEnabled && this.BtrState == EBtrState.Running)
			{
				this.suspension.EnableSuspensionCoroutineStart(this.ActivateSuspensionTime);
				return;
			}
			if (this.CurrentSpeed == 0f && this.suspension.suspensionEnabled)
			{
				this.suspension.DisableSuspensionCoroutineStart(this.ActivateSuspensionTime);
			}
		}

		// Token: 0x0600D4EE RID: 54510 RVA: 0x005730F4 File Offset: 0x005712F4
		public void FixedUpdate()
		{
			Player myPlayer = GamePlayerOwner.MyPlayer;
			if (myPlayer == null)
			{
				return;
			}
			this.method_8(myPlayer);
			this.method_7(myPlayer);
		}

		// Token: 0x0600D4EF RID: 54511 RVA: 0x00204F9A File Offset: 0x0020319A
		public void LateUpdate()
		{
		}

		// Token: 0x0600D4F0 RID: 54512 RVA: 0x00204F9C File Offset: 0x0020319C
		public void method_4()
		{
			if (this._btrBotId != null)
			{
				this.turret.AttachBot(this._btrBotId.Value);
			}
		}

		// Token: 0x0600D4F1 RID: 54513 RVA: 0x00573120 File Offset: 0x00571320
		public void InitWheelsData(BackendConfigSettingsClass.BTRGlobalSettings btrGlobalSettings)
		{
			List<VehicleWheelsBase> list = new List<VehicleWheelsBase>();
			list.Add(this.leftWheel1);
			list.Add(this.leftWheel2);
			list.Add(this.leftWheel3);
			list.Add(this.leftWheel4);
			list.Add(this.rightWheel1);
			list.Add(this.rightWheel2);
			list.Add(this.rightWheel3);
			list.Add(this.rightWheel4);
			string locationId = Singleton<GameWorld>.Instance.LocationId;
			BTRMapPath btrmapPath = btrGlobalSettings.MapsConfigs[locationId];
			foreach (VehicleWheelsBase vehicleWheelsBase in list)
			{
				vehicleWheelsBase.SetWheelSettings(btrmapPath.DiameterWheel, btrmapPath.HeightWheel, btrmapPath.HeightWheelOffset, btrmapPath.HeightWheelMaxPosLimit, btrmapPath.HeightWheelMinPosLimit, btrmapPath.SnapToSurfaceWheelsSpeed, btrmapPath.CheckSurfaceForWheelsTimer);
			}
			this.suspension.SetSuspensionParams(btrmapPath.SuspensionRestLength, btrmapPath.SuspensionTravel, btrmapPath.SuspensionSpringStiffness, btrmapPath.SuspensionDamperStiffness, btrmapPath.SuspensionWheelRadius);
		}

		// Token: 0x0600D4F2 RID: 54514 RVA: 0x0057323C File Offset: 0x0057143C
		public void method_5()
		{
			if (!this.enableSyncPosition)
			{
				return;
			}
			Vector3 position = this._cachedTransform.position;
			Quaternion rotation = this._cachedTransform.rotation;
			Vector3 position2 = Vector3.Lerp(position, this._targetPosition, this.moveLerpValue);
			Quaternion rotation2 = Quaternion.Lerp(rotation, this.TargetRotation, this.moveLerpValue);
			this._cachedTransform.position = position2;
			this._cachedTransform.rotation = rotation2;
			float num = this._cachedTransform.localEulerAngles.x;
			if (num > 180f)
			{
				num -= 360f;
			}
			this.suspension.SetSuspensionInertiaOffset(num * this.inertiaSuspension);
		}

		// Token: 0x0600D4F3 RID: 54515 RVA: 0x005732DC File Offset: 0x005714DC
		public void method_6()
		{
			bool flag = (double)(this._previousPosition - this._cachedTransform.position).sqrMagnitude > 5E-05;
			bool rotateOn = this.BtrState == EBtrState.Running && flag;
			bool rotateForward = this.VehicleMoveDirection == EVehicleMoveDirection.Forward;
			this.leftWheel1.RotateWheel(rotateOn, rotateForward, this.CurrentSpeed, true, null);
			this.leftWheel2.RotateWheel(rotateOn, rotateForward, this.CurrentSpeed, true, this.leftWheel1);
			this.leftWheel3.RotateWheel(rotateOn, rotateForward, this.CurrentSpeed, false, null);
			this.leftWheel4.RotateWheel(rotateOn, rotateForward, this.CurrentSpeed, false, null);
			this.rightWheel1.RotateWheel(rotateOn, rotateForward, this.CurrentSpeed, true, null);
			this.rightWheel2.RotateWheel(rotateOn, rotateForward, this.CurrentSpeed, true, this.rightWheel1);
			this.rightWheel3.RotateWheel(rotateOn, rotateForward, this.CurrentSpeed, false, null);
			this.rightWheel4.RotateWheel(rotateOn, rotateForward, this.CurrentSpeed, false, null);
		}

		// Token: 0x0600D4F4 RID: 54516 RVA: 0x005733DC File Offset: 0x005715DC
		public void method_7(Player player)
		{
			BTRSide btrside = null;
			foreach (BTRSide btrside2 in this._btrSides)
			{
				if (btrside2.IsPlayerInRange(player))
				{
					btrside = btrside2;
				}
			}
			if (!(btrside == null) && player.BtrState <= EPlayerBtrState.Approach)
			{
				if (this.BtrState != EBtrState.Running)
				{
					if (this._lastRangedSide == btrside && !this.PlaceUpdated)
					{
						return;
					}
					bool[][] sidesInfo = this.method_10();
					MonoBehaviourSingleton<GameUI>.Instance.BattleUiBtrSeatsCount.Show(sidesInfo);
					this._lastRangedSide = btrside;
					this.PlaceUpdated = false;
					return;
				}
			}
			if (MonoBehaviourSingleton<GameUI>.Instance.BattleUiBtrSeatsCount.gameObject.activeSelf)
			{
				MonoBehaviourSingleton<GameUI>.Instance.BattleUiBtrSeatsCount.Close();
			}
			this._lastRangedSide = null;
		}

		// Token: 0x0600D4F5 RID: 54517 RVA: 0x00573498 File Offset: 0x00571698
		public void method_8(IPlayer player)
		{
			bool flag = (player.Position - this._cachedTransform.position).sqrMagnitude < 64f;
			if ((player.BtrState != this._lastPlayerStateInRange || this.BtrState != this._lastBtrStateInRange || flag != this._isPlayerInRange) && (player.BtrState != EPlayerBtrState.Outside || this.BtrState != EBtrState.Running || !flag))
			{
				this.method_9(flag);
			}
			this._lastPlayerStateInRange = player.BtrState;
			this._lastBtrStateInRange = this.BtrState;
			this._isPlayerInRange = flag;
		}

		// Token: 0x0600D4F6 RID: 54518 RVA: 0x00204FC1 File Offset: 0x002031C1
		public void method_9(bool inRange)
		{
			GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3556>().Invoke(inRange);
		}

		// Token: 0x0600D4F7 RID: 54519 RVA: 0x0057352C File Offset: 0x0057172C
		public void SyncViewFromServer(ref BTRDataPacketStruct packet)
		{
			this._targetPosition = packet.position;
			this.TargetRotation = packet.rotation;
			this.CurrentSpeed = packet.currentSpeed;
			this.TimeToEndPause = (int)packet.timeToEndPause;
			this.BtrState = (EBtrState)packet.State;
			this.RouteState = (EVehicleRouteState)packet.RouteState;
			if (this._viewVisible && this.RouteState == EVehicleRouteState.OnDepot)
			{
				this.method_19();
			}
			if (!this._viewVisible && this.RouteState == EVehicleRouteState.OnRoute)
			{
				this.method_20();
			}
			this.VehicleMoveDirection = (EVehicleMoveDirection)packet.moveDirection;
			this._btrSides[0].SyncStateFromServer(packet.LeftSideState, packet.LeftSlot0State, packet.LeftSlot1State);
			this._btrSides[1].SyncStateFromServer(packet.RightSideState, packet.RightSlot0State, packet.RightSlot1State);
			this.turret.SetTurretRotation(packet.turretRotation);
			this.turret.SetGunsBlockRotation(packet.gunsBlockRotation);
			this.MoveSpeed = packet.MoveSpeed;
			if (packet.BtrBotId != 0)
			{
				this._btrBotId = new int?(packet.BtrBotId);
			}
		}

		// Token: 0x0600D4F8 RID: 54520 RVA: 0x00573640 File Offset: 0x00571840
		public void OpenTransferItemsScreen()
		{
			Player myPlayer = GamePlayerOwner.MyPlayer;
			ClientPlayer clientPlayer = myPlayer as ClientPlayer;
			if (clientPlayer != null)
			{
				if (myPlayer.BtrState == EPlayerBtrState.Inside)
				{
					clientPlayer.GetTraderServicesDataFromServer("656f0f98d80a697f855d34b1");
					new TransferItemsInRaidScreen.GClass3893(clientPlayer.Profile, clientPlayer.InventoryController, clientPlayer.AbstractQuestControllerClass, new InsuranceCompanyClass(null, clientPlayer.Profile), BTRControllerClass.Instance.TransferItemsController).ShowScreen(EScreenState.Queued);
					return;
				}
			}
		}

		// Token: 0x0600D4F9 RID: 54521 RVA: 0x005736A8 File Offset: 0x005718A8
		public bool[][] method_10()
		{
			bool[][] array = new bool[2][];
			for (int i = 0; i < 2; i++)
			{
				array[i] = this._btrSides[i].SideInfo();
			}
			return array;
		}

		// Token: 0x0600D4FA RID: 54522 RVA: 0x00204FD3 File Offset: 0x002031D3
		public bool[][] method_11(BTRSide relativeSide)
		{
			return new bool[][]
			{
				relativeSide.SideInfo(),
				this.GetBtrSide((this.GetSideId(relativeSide) == 0) ? 1 : 0).SideInfo()
			};
		}

		// Token: 0x0600D4FB RID: 54523 RVA: 0x00205000 File Offset: 0x00203200
		public BTRSide GetBtrSide(byte sideId)
		{
			return this._btrSides[(int)sideId];
		}

		// Token: 0x0600D4FC RID: 54524 RVA: 0x005736DC File Offset: 0x005718DC
		public byte GetSideId(BTRSide side)
		{
			for (int i = 0; i < this._btrSides.Length; i++)
			{
				if (this._btrSides[i] == side)
				{
					return (byte)i;
				}
			}
			throw new NullReferenceException("Btr side not found");
		}

		// Token: 0x0600D4FD RID: 54525 RVA: 0x0057371C File Offset: 0x0057191C
		public void Interaction(Player player, PlayerInteractPacket packet)
		{
			BTRSide btrSide = this.GetBtrSide(packet.SideId);
			player.BtrInteractionSide = btrSide;
			EInteractionType interactionType = packet.InteractionType;
			if (interactionType == EInteractionType.GoIn)
			{
				this.GoIn(player, btrSide, packet.SlotId, packet.Fast).HandleExceptions();
				return;
			}
			if (interactionType != EInteractionType.GoOut)
			{
				return;
			}
			this.GoOut(player, btrSide, packet.SlotId, packet.Fast).HandleExceptions();
		}

		// Token: 0x0600D4FE RID: 54526 RVA: 0x00573780 File Offset: 0x00571980
		public void Interaction(ObservedPlayerView player, GClass2801 interaction)
		{
			BTRSide btrSide = this.GetBtrSide(interaction.BtrSideId);
			this.method_13(player, btrSide, interaction.BtrSlotId, interaction.Fast).HandleExceptions();
		}

		// Token: 0x0600D4FF RID: 54527 RVA: 0x005737B4 File Offset: 0x005719B4
		public void Interaction(ObservedPlayerView player, GClass2802 interaction)
		{
			BTRSide btrSide = this.GetBtrSide(interaction.BtrSideId);
			this.method_14(player, btrSide, interaction.BtrSlotId, interaction.Fast).HandleExceptions();
		}

		// Token: 0x0600D500 RID: 54528 RVA: 0x005737E8 File Offset: 0x005719E8
		public CancellationToken method_12(IPlayer player)
		{
			CancellationTokenSource cancellationTokenSource;
			if (this._playerTokenSources.TryGetValue(player, out cancellationTokenSource) && !cancellationTokenSource.IsCancellationRequested)
			{
				cancellationTokenSource.Cancel();
			}
			cancellationTokenSource = new CancellationTokenSource();
			this._playerTokenSources[player] = cancellationTokenSource;
			return cancellationTokenSource.Token;
		}

		// Token: 0x0600D501 RID: 54529 RVA: 0x0057382C File Offset: 0x00571A2C
		public Task GoIn(Player player, BTRSide side, byte placeId, bool fast)
		{
			BTRView.Struct940 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.btrview_0 = this;
			@struct.player = player;
			@struct.side = side;
			@struct.placeId = placeId;
			@struct.fast = fast;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BTRView.Struct940>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600D502 RID: 54530 RVA: 0x00573890 File Offset: 0x00571A90
		public Task method_13(ObservedPlayerView player, BTRSide side, byte placeId, bool fast)
		{
			BTRView.Struct941 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.btrview_0 = this;
			@struct.player = player;
			@struct.side = side;
			@struct.placeId = placeId;
			@struct.fast = fast;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BTRView.Struct941>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600D503 RID: 54531 RVA: 0x005738F4 File Offset: 0x00571AF4
		public Task GoOut(Player player, BTRSide side, byte placeId, bool fast)
		{
			BTRView.Struct943 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.btrview_0 = this;
			@struct.player = player;
			@struct.side = side;
			@struct.fast = fast;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BTRView.Struct943>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600D504 RID: 54532 RVA: 0x00573950 File Offset: 0x00571B50
		public Task method_14(ObservedPlayerView player, BTRSide side, byte placeId, bool fast)
		{
			BTRView.Struct944 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.btrview_0 = this;
			@struct.player = player;
			@struct.side = side;
			@struct.fast = fast;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BTRView.Struct944>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600D505 RID: 54533 RVA: 0x005739AC File Offset: 0x00571BAC
		public Task method_15(PlayerAnimator animator, bool fast, bool observed, CancellationToken token)
		{
			BTRView.Struct942 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.btrview_0 = this;
			@struct.animator = animator;
			@struct.fast = fast;
			@struct.token = token;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BTRView.Struct942>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600D506 RID: 54534 RVA: 0x00573A08 File Offset: 0x00571C08
		public Task method_16(PlayerAnimator animator, bool fast, bool observed, CancellationToken token)
		{
			BTRView.Struct945 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.btrview_0 = this;
			@struct.animator = animator;
			@struct.fast = fast;
			@struct.observed = observed;
			@struct.token = token;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BTRView.Struct945>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600D507 RID: 54535 RVA: 0x00573A6C File Offset: 0x00571C6C
		public Task method_17(Player player)
		{
			BTRView.Struct939 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.player = player;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BTRView.Struct939>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600D508 RID: 54536 RVA: 0x00573AB0 File Offset: 0x00571CB0
		public int method_18()
		{
			bool[][] array = this.method_10();
			int num = 0;
			foreach (bool[] array3 in array)
			{
				for (int j = 0; j < array3.Length; j++)
				{
					if (!array3[j])
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x0600D509 RID: 54537 RVA: 0x0020500A File Offset: 0x0020320A
		public void method_19()
		{
			this._viewVisible = false;
			base.gameObject.SetActive(false);
		}

		// Token: 0x0600D50A RID: 54538 RVA: 0x00573AF8 File Offset: 0x00571CF8
		public void method_20()
		{
			this._viewVisible = true;
			base.gameObject.SetActive(true);
			if (GamePlayerOwner.MyPlayer != null)
			{
				this._soundController.TransitToEnvironment(EnvironmentType.Outdoor, true, null);
				this._soundController.UpdateBtrAudioRoom(EnvironmentType.Outdoor, GamePlayerOwner.MyPlayer);
			}
		}

		// Token: 0x0400A417 RID: 42007
		private const int MAX_SIDES = 2;

		// Token: 0x0400A418 RID: 42008
		private const int APPROACH_DURATION_MS = 300;

		// Token: 0x0400A419 RID: 42009
		private const float PLAYER_IN_RANGE_DISTANCE_SQR = 64f;

		// Token: 0x0400A41A RID: 42010
		private const int TIME_TO_SHOW_TIMER_ON_STOP = 10;

		// Token: 0x0400A41B RID: 42011
		private const int OBSERVED_SYNC_PERIOD_MS = 300;

		// Token: 0x0400A41C RID: 42012
		[SerializeField]
		private BTRSide[] _btrSides;

		// Token: 0x0400A41D RID: 42013
		[SerializeField]
		[Range(1f, 2f)]
		private float _goInLookElevation = 1.4f;

		// Token: 0x0400A41E RID: 42014
		[SerializeField]
		[Range(1f, 2f)]
		private float _goOutLookElevation = 1.9f;

		// Token: 0x0400A41F RID: 42015
		[SerializeField]
		private int _goInDurationMs = 1800;

		// Token: 0x0400A420 RID: 42016
		[SerializeField]
		private int _goOutDurationMs = 1500;

		// Token: 0x0400A421 RID: 42017
		[SerializeField]
		private BtrSoundController _soundController;

		// Token: 0x0400A422 RID: 42018
		[SerializeField]
		private List<ECommand> _disabledInput = new List<ECommand>();

		// Token: 0x0400A423 RID: 42019
		[SerializeField]
		private BallisticColliderComposer _ballisticCollider;

		// Token: 0x0400A424 RID: 42020
		private GClass3732 _hitReactor;

		// Token: 0x0400A425 RID: 42021
		private readonly Dictionary<IPlayer, CancellationTokenSource> _playerTokenSources = new Dictionary<IPlayer, CancellationTokenSource>();

		// Token: 0x0400A426 RID: 42022
		public BTRTurretView turret;

		// Token: 0x0400A427 RID: 42023
		public VehicleSuspension suspension;

		// Token: 0x0400A428 RID: 42024
		public Transform PhysicsRoot;

		// Token: 0x0400A42D RID: 42029
		public float moveLerpValue = 0.4f;

		// Token: 0x0400A42E RID: 42030
		public float inertiaSuspension = 0.1f;

		// Token: 0x0400A42F RID: 42031
		private EBtrState _btrState;

		// Token: 0x0400A430 RID: 42032
		private bool _isPlayerInRange;

		// Token: 0x0400A431 RID: 42033
		private EBtrState _lastBtrStateInRange;

		// Token: 0x0400A432 RID: 42034
		private EPlayerBtrState _lastPlayerStateInRange;

		// Token: 0x0400A433 RID: 42035
		private BTRSide _lastRangedSide;

		// Token: 0x0400A434 RID: 42036
		public EVehicleRouteState RouteState = EVehicleRouteState.OnDepot;

		// Token: 0x0400A435 RID: 42037
		public bool enableSyncPosition;

		// Token: 0x0400A436 RID: 42038
		public EVehicleMoveDirection VehicleMoveDirection;

		// Token: 0x0400A437 RID: 42039
		private Vector3 _targetPosition;

		// Token: 0x0400A438 RID: 42040
		private Vector3 _previousPosition;

		// Token: 0x0400A439 RID: 42041
		public float moveFactorTrashold = 0.1f;

		// Token: 0x0400A43A RID: 42042
		public float ActivateSuspensionTime;

		// Token: 0x0400A43B RID: 42043
		private float _fallFactor = 10f;

		// Token: 0x0400A43C RID: 42044
		private Vector3 _angleReset = new Vector3(45f, 0f, 45f);

		// Token: 0x0400A43D RID: 42045
		private Transform _cachedTransform;

		// Token: 0x0400A43E RID: 42046
		private int _timeToEndPause;

		// Token: 0x0400A43F RID: 42047
		private bool _needToNotify;

		// Token: 0x0400A440 RID: 42048
		private int? _btrBotId;

		// Token: 0x0400A441 RID: 42049
		private bool _viewVisible = true;

		// Token: 0x0400A442 RID: 42050
		public VehicleWheelsBase leftWheel1;

		// Token: 0x0400A443 RID: 42051
		public VehicleWheelsBase leftWheel2;

		// Token: 0x0400A444 RID: 42052
		public VehicleWheelsBase leftWheel3;

		// Token: 0x0400A445 RID: 42053
		public VehicleWheelsBase leftWheel4;

		// Token: 0x0400A446 RID: 42054
		public VehicleWheelsBase rightWheel1;

		// Token: 0x0400A447 RID: 42055
		public VehicleWheelsBase rightWheel2;

		// Token: 0x0400A448 RID: 42056
		public VehicleWheelsBase rightWheel3;

		// Token: 0x0400A449 RID: 42057
		public VehicleWheelsBase rightWheel4;

		// Token: 0x0400A44B RID: 42059
		private Action _unsubscribeOnDispose;
	}
}
