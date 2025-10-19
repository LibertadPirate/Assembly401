using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.GlobalEvents;
using EFT.Vehicle;
using JsonType;
using UnityEngine;

// Token: 0x02001B57 RID: 6999
public class BTRControllerClass : IDisposable
{
	// Token: 0x0600D469 RID: 54377 RVA: 0x0057135C File Offset: 0x0056F55C
	public BTRControllerClass(GameWorld gameWorld)
	{
		BTRControllerClass.Instance = this;
		this.GameWorld_0 = gameWorld;
		this.method_0(this.CancellationTokenSource_0.Token).HandleExceptions();
	}

	// Token: 0x17002452 RID: 9298
	// (get) Token: 0x0600D46A RID: 54378 RVA: 0x002049D4 File Offset: 0x00202BD4
	// (set) Token: 0x0600D46B RID: 54379 RVA: 0x002049DB File Offset: 0x00202BDB
	public static BTRControllerClass Instance { get; set; }

	// Token: 0x17002453 RID: 9299
	// (get) Token: 0x0600D46C RID: 54380 RVA: 0x002049E3 File Offset: 0x00202BE3
	// (set) Token: 0x0600D46D RID: 54381 RVA: 0x002049EB File Offset: 0x00202BEB
	public TransferItemsControllerAbstractClass TransferItemsController { get; set; }

	// Token: 0x17002454 RID: 9300
	// (get) Token: 0x0600D46E RID: 54382 RVA: 0x002049F4 File Offset: 0x00202BF4
	// (set) Token: 0x0600D46F RID: 54383 RVA: 0x002049FC File Offset: 0x00202BFC
	public BTRVehicle BtrVehicle { get; set; }

	// Token: 0x17002455 RID: 9301
	// (get) Token: 0x0600D470 RID: 54384 RVA: 0x00204A05 File Offset: 0x00202C05
	// (set) Token: 0x0600D471 RID: 54385 RVA: 0x00204A0D File Offset: 0x00202C0D
	public BTRView BtrView { get; set; }

	// Token: 0x17002456 RID: 9302
	// (get) Token: 0x0600D472 RID: 54386 RVA: 0x00204A16 File Offset: 0x00202C16
	// (set) Token: 0x0600D473 RID: 54387 RVA: 0x00204A1E File Offset: 0x00202C1E
	public bool IsBtrPaid { get; set; }

	// Token: 0x17002457 RID: 9303
	// (get) Token: 0x0600D474 RID: 54388 RVA: 0x00204A27 File Offset: 0x00202C27
	// (set) Token: 0x0600D475 RID: 54389 RVA: 0x00204A2F File Offset: 0x00202C2F
	public BotOwner BotShooterBtr { get; set; }

	// Token: 0x0600D476 RID: 54390 RVA: 0x00204A38 File Offset: 0x00202C38
	public bool Initiated()
	{
		if (this.BtrVehicle == null)
		{
			Debug.LogError("Btr vehicle not found");
			return false;
		}
		return true;
	}

	// Token: 0x0600D477 RID: 54391 RVA: 0x005713E0 File Offset: 0x0056F5E0
	public void ExplosionCheck(Collider affectedCollider, Vector3 explosionPosition, string playerId)
	{
		if (!this.Initiated())
		{
			return;
		}
		Transform transform = affectedCollider.transform;
		if (transform.root != this.BtrVehicle.transform)
		{
			return;
		}
		Vector3 b = Physics.ClosestPoint(explosionPosition, affectedCollider, transform.position, transform.rotation);
		if ((explosionPosition - b).sqrMagnitude > this.BtrVehicle.ExplosionDistanceSqr)
		{
			return;
		}
		Player alivePlayerByProfileID = this.GameWorld_0.GetAlivePlayerByProfileID(playerId);
		if (alivePlayerByProfileID == null)
		{
			return;
		}
		this.HitFromPlayer(alivePlayerByProfileID);
	}

	// Token: 0x0600D478 RID: 54392 RVA: 0x00204A55 File Offset: 0x00202C55
	public void HitFromPlayer(Player player)
	{
		if (!this.Initiated())
		{
			return;
		}
		this.BtrVehicle.HitFromPlayer(player);
	}

	// Token: 0x0600D479 RID: 54393 RVA: 0x00571468 File Offset: 0x0056F668
	public void RegisterBotShooterBTR(BotOwner owner)
	{
		BTRControllerClass.Struct936 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.BTRControllerClass = this;
		@struct.owner = owner;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<BTRControllerClass.Struct936>(ref @struct);
	}

	// Token: 0x0600D47A RID: 54394 RVA: 0x005714A8 File Offset: 0x0056F6A8
	public Task method_0(CancellationToken cancellationToken)
	{
		BTRControllerClass.Struct933 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BTRControllerClass = this;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BTRControllerClass.Struct933>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D47B RID: 54395 RVA: 0x005714F4 File Offset: 0x0056F6F4
	public Task method_1(CancellationToken cancellationToken)
	{
		BTRControllerClass.Struct934 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BTRControllerClass = this;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BTRControllerClass.Struct934>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D47C RID: 54396 RVA: 0x00204A6C File Offset: 0x00202C6C
	public void method_2(float deltaTime)
	{
		if (this.BtrVehicle != null && this.BtrView != null)
		{
			this.method_3();
		}
	}

	// Token: 0x0600D47D RID: 54397 RVA: 0x00571540 File Offset: 0x0056F740
	public void method_3()
	{
		if (this.BtrVehicle != null && this.BtrView != null)
		{
			this.BTRDataPacketStruct.position = this.BtrVehicle.transform.position;
			this.BTRDataPacketStruct.rotation = this.BtrVehicle.transform.rotation;
			if (this.BtrVehicle.BTRTurret == null)
			{
				return;
			}
			if (this.BtrVehicle.BTRTurret.gunsBlockRoot == null)
			{
				return;
			}
			this.BTRDataPacketStruct.turretRotation = this.BtrVehicle.BTRTurret.transform.localEulerAngles.y;
			this.BTRDataPacketStruct.gunsBlockRotation = this.BtrVehicle.BTRTurret.gunsBlockRoot.localEulerAngles.x;
			this.BTRDataPacketStruct.State = (byte)this.BtrVehicle.BtrState;
			this.BTRDataPacketStruct.RouteState = (byte)this.BtrVehicle.VehicleRouteState;
			this.BTRDataPacketStruct.LeftSideState = this.BtrVehicle.LeftSideState;
			this.BTRDataPacketStruct.LeftSlot0State = this.BtrVehicle.LeftSlot0State;
			this.BTRDataPacketStruct.LeftSlot1State = this.BtrVehicle.LeftSlot1State;
			this.BTRDataPacketStruct.RightSideState = this.BtrVehicle.RightSideState;
			this.BTRDataPacketStruct.RightSlot0State = this.BtrVehicle.RightSlot0State;
			this.BTRDataPacketStruct.RightSlot1State = this.BtrVehicle.RightSlot1State;
			this.BTRDataPacketStruct.currentSpeed = this.BtrVehicle.currentSpeed;
			this.BTRDataPacketStruct.timeToEndPause = this.BtrVehicle.timeToEndPause;
			this.BTRDataPacketStruct.moveDirection = (byte)this.BtrVehicle.VehicleMoveDirection;
			this.BTRDataPacketStruct.MoveSpeed = this.BtrVehicle.moveSpeed;
			if (BTRControllerClass.Instance.BotShooterBtr != null)
			{
				this.BTRDataPacketStruct.BtrBotId = BTRControllerClass.Instance.BotShooterBtr.Id;
			}
			this.BtrView.SyncViewFromServer(ref this.BTRDataPacketStruct);
		}
	}

	// Token: 0x0600D47E RID: 54398 RVA: 0x00571764 File Offset: 0x0056F964
	public void method_4()
	{
		this.BtrserverSettings_0.ServerMapBTRSettings = new Dictionary<string, GStruct140>();
		this.BtrserverSettings_0.ServerMapBTRSettings.Add("Woods", new GStruct140
		{
			MapID = "Woods",
			ChanceSpawn = 100f,
			SpawnPeriod = new Vector2(10f, 20f),
			MoveSpeed = 8f,
			ReadyToDepartureTime = 15f,
			CheckTurnDistanceTime = 60f,
			TurnCheckSensitivity = 0.98f,
			DecreaseSpeedOnTurnLimit = 0.5f,
			EndSplineDecelerationDistance = 3f,
			AccelerationSpeed = 0.3f,
			DecelerationSpeed = 1.5f,
			PauseDurationRange = new Vector2(90f, 150f),
			BodySwingReturnSpeed = 1f,
			BodySwingDamping = 0.6f,
			BodySwingIntensity = 0.3f
		});
	}

	// Token: 0x0600D47F RID: 54399 RVA: 0x00571868 File Offset: 0x0056FA68
	public Task method_5()
	{
		BTRControllerClass.Struct932 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BTRControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BTRControllerClass.Struct932>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D480 RID: 54400 RVA: 0x005718AC File Offset: 0x0056FAAC
	public void method_6(string btrVariantString)
	{
		GameObject gameObject = Resources.Load("BTRTemplates/Client/BTRView/Variants/" + btrVariantString + "/BTRView" + btrVariantString) as GameObject;
		if (gameObject == null)
		{
			return;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject);
		this.BtrView = gameObject2.GetComponent<BTRView>();
	}

	// Token: 0x0600D481 RID: 54401 RVA: 0x005718F4 File Offset: 0x0056FAF4
	public void method_7()
	{
		GameObject gameObject = Resources.Load("BTRTemplates/Server/BTRTemplate") as GameObject;
		if (gameObject == null)
		{
			return;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject);
		this.BtrVehicle = gameObject2.GetComponent<BTRVehicle>();
	}

	// Token: 0x0600D482 RID: 54402 RVA: 0x00571930 File Offset: 0x0056FB30
	public void method_8(string locationID)
	{
		if (this.MapPathsConfiguration != null)
		{
			return;
		}
		GameObject gameObject = Resources.Load(string.Concat(new string[]
		{
			"MapPathsConfigurations/",
			locationID,
			"/",
			locationID,
			"MapPathsConfiguration"
		})) as GameObject;
		if (gameObject == null)
		{
			return;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject);
		this.MapPathsConfiguration = gameObject2.GetComponent<MapPathConfig>();
	}

	// Token: 0x0600D483 RID: 54403 RVA: 0x005719A0 File Offset: 0x0056FBA0
	public void method_9()
	{
		Collider[] componentsInChildren = this.BtrVehicle.GetComponentsInChildren<Collider>();
		Collider[] componentsInChildren2 = this.BtrView.GetComponentsInChildren<Collider>();
		foreach (Collider collider in componentsInChildren)
		{
			foreach (Collider collider2 in componentsInChildren2)
			{
				Physics.IgnoreCollision(collider, collider2);
			}
		}
		MeshCollider[] componentsInChildren3 = this.BtrVehicle.GetComponentsInChildren<MeshCollider>();
		MeshCollider[] componentsInChildren4 = this.BtrView.GetComponentsInChildren<MeshCollider>();
		foreach (MeshCollider collider3 in componentsInChildren3)
		{
			foreach (MeshCollider collider4 in componentsInChildren4)
			{
				Physics.IgnoreCollision(collider3, collider4);
			}
		}
	}

	// Token: 0x0600D484 RID: 54404 RVA: 0x00571A54 File Offset: 0x0056FC54
	public void method_10()
	{
		PathConfig[] array = this.MapPathsConfiguration.PathsConfiguration.pathsConfigurations.Where(new Func<PathConfig, bool>(BTRControllerClass.Class2527.class2527_0.method_0)).ToArray<PathConfig>();
		int maxExclusive = array.Length;
		int num = UnityEngine.Random.Range(0, maxExclusive);
		PathConfig currentPathConfig = array[num];
		this.BtrVehicle.CurrentPathConfig = currentPathConfig;
		GStruct140 value = this.BtrserverSettings_0.ServerMapBTRSettings.First(new Func<KeyValuePair<string, GStruct140>, bool>(this.method_25)).Value;
		this.BtrVehicle.moveSpeed = value.MoveSpeed;
		this.BtrVehicle.checkTurnDistanceTime = value.CheckTurnDistanceTime;
		this.BtrVehicle.turnCheckSensitivity = value.TurnCheckSensitivity;
		this.BtrVehicle.decreaseSpeedOnTurnLimit = value.DecreaseSpeedOnTurnLimit;
		this.BtrVehicle.endSplineDecelerationDistance = value.EndSplineDecelerationDistance;
		this.BtrVehicle.accelerationSpeed = value.AccelerationSpeed;
		this.BtrVehicle.decelerationSpeed = value.DecelerationSpeed;
		this.BtrVehicle.readyToDeparture = value.ReadyToDepartureTime;
		this.BtrVehicle.pauseDurationRange = value.PauseDurationRange;
		this.BtrVehicle.bodySpring.ReturnSpeed = value.BodySwingReturnSpeed;
		this.BtrVehicle.bodySpring.Damping = value.BodySwingDamping;
		this.BtrVehicle.bodySpring.Intensity = value.BodySwingIntensity;
		this.BtrVehicle.Initialization(this.MapPathsConfiguration);
		this.TransferItemsController.InitItemControllerServer("656f0f98d80a697f855d34b1", "BTR");
		BTRVehicle btrVehicle = this.BtrVehicle;
		btrVehicle.IncomingToDestinationEvent = (GDelegate32)Delegate.Combine(btrVehicle.IncomingToDestinationEvent, new GDelegate32(this.method_13));
		this.BtrVehicle.OnPlayerAdded += this.method_21;
		this.BtrVehicle.OnPlayerRemoved += this.method_22;
		this.Bool_4 = true;
		this.Action_2 = (Action)Delegate.Combine(this.Action_2, GlobalEventHandlerClass.Instance.SubscribeOnEvent<BtrViewReadyEvent>(new Action<BtrViewReadyEvent>(this.method_11)));
	}

	// Token: 0x0600D485 RID: 54405 RVA: 0x00571C6C File Offset: 0x0056FE6C
	public void method_11(BtrViewReadyEvent readyEvent)
	{
		if (this.BtrVehicle != null && this.BtrVehicle.VehicleRouteState == EVehicleRouteState.OnRoute)
		{
			GlobalEventHandlerClass.CreateEvent<BtrSpawnOnThePathEvent>().Invoke(this.BtrVehicle.transform.position, this.BtrVehicle.transform.rotation, readyEvent.profileID);
		}
	}

	// Token: 0x0600D486 RID: 54406 RVA: 0x00571CC4 File Offset: 0x0056FEC4
	public void MoveToDestination(string idPathDestination, int playerId = -1)
	{
		if (!this.Bool_1)
		{
			return;
		}
		this.IsBtrPaid = true;
		this.BtrVehicle.IsPaid = this.IsBtrPaid;
		string[] array = idPathDestination.Split('/', StringSplitOptions.None);
		this.BtrVehicle.MoveToDestination(array[1]);
		List<int> list = new List<int>();
		foreach (BTRPassenger btrpassenger in this.BtrVehicle.Passengers)
		{
			LocalPlayer localPlayer = btrpassenger.Player as LocalPlayer;
			if (localPlayer != null)
			{
				localPlayer.SetTraderServiceAvailability(ETraderServiceType.PlayerTaxi, !this.IsBtrPaid);
				localPlayer.SetTraderServiceAvailability(ETraderServiceType.BtrBotCover, this.IsBtrPaid);
				this.method_23(localPlayer);
				list.Add(localPlayer.PlayerId);
			}
		}
		this.method_12(list, ETraderServiceType.PlayerTaxi);
	}

	// Token: 0x0600D487 RID: 54407 RVA: 0x00571D9C File Offset: 0x0056FF9C
	public void BotCoverPurchase()
	{
		if (!this.Bool_1)
		{
			return;
		}
		this.Bool_3 = true;
		List<Player> list = new List<Player>();
		foreach (BTRPassenger btrpassenger in this.BtrVehicle.Passengers)
		{
			list.Add(btrpassenger.Player);
		}
		Singleton<BotEventHandler>.Instance.ApplyTraderServiceBtrSupport(list);
		List<int> list2 = new List<int>();
		foreach (BTRPassenger btrpassenger2 in this.BtrVehicle.Passengers)
		{
			LocalPlayer localPlayer = btrpassenger2.Player as LocalPlayer;
			if (localPlayer != null)
			{
				localPlayer.SetTraderServiceAvailability(ETraderServiceType.BtrBotCover, false);
				this.method_23(localPlayer);
				list2.Add(localPlayer.PlayerId);
			}
		}
		this.method_12(list2, ETraderServiceType.BtrBotCover);
	}

	// Token: 0x0600D488 RID: 54408 RVA: 0x00204A90 File Offset: 0x00202C90
	public void method_12(List<int> playersToNotify, ETraderServiceType serviceType)
	{
		GlobalEventHandlerClass.CreateEvent<BtrServicePurchaseEvent>().Invoke(playersToNotify.ToArray(), serviceType);
	}

	// Token: 0x0600D489 RID: 54409 RVA: 0x00204AA3 File Offset: 0x00202CA3
	public void method_13(PathDestination destinationPoint, bool isFirst, bool isFinal, bool lastRoutePoint)
	{
		this.method_16(destinationPoint, lastRoutePoint);
		this.method_14();
	}

	// Token: 0x0600D48A RID: 54410 RVA: 0x00204AB4 File Offset: 0x00202CB4
	public void method_14()
	{
	}

	// Token: 0x0600D48B RID: 54411 RVA: 0x00571E8C File Offset: 0x0057008C
	public int method_15(string destinationID, int currentDestinationIndex)
	{
		PathConfig currentPathConfig = this.BtrVehicle.CurrentPathConfig;
		List<int> list = new List<int>();
		for (int i = 0; i < currentPathConfig.pathPoints.Count; i++)
		{
			if (currentPathConfig.pathPoints[i] == destinationID)
			{
				list.Add(i);
			}
		}
		int num = 1000;
		int result = list[list.Count - 1];
		foreach (int num2 in list)
		{
			int num3 = Math.Abs(currentDestinationIndex - num2);
			if (num3 < num)
			{
				num = num3;
				result = num2;
			}
		}
		return result;
	}

	// Token: 0x0600D48C RID: 54412 RVA: 0x00571F4C File Offset: 0x0057014C
	public void method_16(PathDestination currentDestinationPoint, bool lastRoutePoint)
	{
		this.Dictionary_0.Clear();
		string str = this.GameWorld_0.LocationId + "/";
		string text = str + currentDestinationPoint.id;
		string id = currentDestinationPoint.id;
		if (!lastRoutePoint)
		{
			PathConfig currentPathConfig = this.BtrVehicle.CurrentPathConfig;
			this.Dictionary_0.Add(text, 0);
			if (currentPathConfig.once)
			{
				int num = currentPathConfig.pathPoints.IndexOf(id);
				for (int i = 0; i < currentPathConfig.pathPoints.Count; i++)
				{
					string text2 = str + currentPathConfig.pathPoints[i];
					if (!(text2 == text))
					{
						int value = Math.Abs(this.method_15(text2, num) - num);
						if (!this.Dictionary_0.Keys.Contains(text2))
						{
							this.Dictionary_0.Add(text2, value);
						}
					}
				}
			}
			else if (currentPathConfig.circle)
			{
				int num2 = currentPathConfig.pathPoints.IndexOf(id) + 1;
				for (int j = 0; j < currentPathConfig.pathPoints.Count; j++)
				{
					string text3 = str + currentPathConfig.pathPoints[j];
					if (!(text3 == text))
					{
						int num3 = j + 1;
						int num4 = Math.Abs(num3 - num2);
						int num5 = Math.Abs(currentPathConfig.pathPoints.Count - Math.Abs(num2 - num3));
						int value2;
						if (num4 >= num5)
						{
							value2 = num5;
						}
						else
						{
							value2 = num4;
						}
						if (!this.Dictionary_0.Keys.Contains(text3))
						{
							this.Dictionary_0.Add(text3, value2);
						}
					}
				}
			}
		}
		SubService[] array = new SubService[this.Dictionary_0.Count];
		int num6 = 0;
		foreach (KeyValuePair<string, int> keyValuePair in this.Dictionary_0)
		{
			array[num6] = new SubService(keyValuePair.Key, keyValuePair.Value);
			num6++;
		}
		Singleton<BackendConfigSettingsClass>.Instance.ServicesData[ETraderServiceType.PlayerTaxi].SubServices = array;
		this.IsBtrPaid = false;
		if (this.Bool_3)
		{
			Singleton<BotEventHandler>.Instance.StopTraderServiceBtrSupport();
			this.Bool_3 = false;
		}
		foreach (BTRPassenger btrpassenger in this.BtrVehicle.Passengers)
		{
			LocalPlayer localPlayer = btrpassenger.Player as LocalPlayer;
			if (localPlayer != null)
			{
				localPlayer.SetTraderServiceAvailability(ETraderServiceType.PlayerTaxi, !this.IsBtrPaid);
				localPlayer.SetTraderServiceAvailability(ETraderServiceType.BtrBotCover, this.IsBtrPaid);
				this.method_23(localPlayer);
			}
		}
	}

	// Token: 0x0600D48D RID: 54413 RVA: 0x00572224 File Offset: 0x00570424
	public void method_17()
	{
		this.BtrView.InitWheelsData(this.BtrglobalSettings_0);
		this.Action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<BtrServicePurchaseEvent>(new Action<BtrServicePurchaseEvent>(this.method_18));
		this.Action_1 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<BtrNotificationInteractionMessageEvent>(new Action<BtrNotificationInteractionMessageEvent>(this.method_19));
	}

	// Token: 0x0600D48E RID: 54414 RVA: 0x0057227C File Offset: 0x0057047C
	public void method_18(BtrServicePurchaseEvent servicePurchaseEvent)
	{
		Player myPlayer = GamePlayerOwner.MyPlayer;
		if (servicePurchaseEvent.PlayerIds.Contains(myPlayer.PlayerId))
		{
			NotificationManagerClass.DisplayMessageNotification(string.Format("Btr/ServicePurchased".Localized(null), servicePurchaseEvent.ServiceType.LocalizedEnum(null)), ENotificationDurationType.Default, ENotificationIconType.Default, null);
		}
	}

	// Token: 0x0600D48F RID: 54415 RVA: 0x005722D0 File Offset: 0x005704D0
	public void method_19(BtrNotificationInteractionMessageEvent notificationInteractionMessage)
	{
		Player myPlayer = GamePlayerOwner.MyPlayer;
		if (notificationInteractionMessage.PlayerId == myPlayer.PlayerId)
		{
			NotificationManagerClass.DisplaySingletonWarningNotification(string.Format("Btr/InteractionMessage".Localized(null), notificationInteractionMessage.InteractionStatus.LocalizedEnum(null)), ENotificationDurationType.Default);
		}
	}

	// Token: 0x0600D490 RID: 54416 RVA: 0x00204AB6 File Offset: 0x00202CB6
	public void HandleReconnectOnClient(string profileId)
	{
		if (!this.TransferItemsController.HasNonEmptyTransferContainer(profileId))
		{
			return;
		}
		if (GamePlayerOwner.MyPlayer.BtrState == EPlayerBtrState.Inside)
		{
			this.BtrView.OpenTransferItemsScreen();
			return;
		}
		this.TransferItemsController.GetOrAddTransferContainer(profileId).Grid.RemoveAll();
	}

	// Token: 0x0600D491 RID: 54417 RVA: 0x00204AF6 File Offset: 0x00202CF6
	public void SyncBTRVehicleFromServer(BTRDataPacketStruct snapshotMessage)
	{
		if (this.BtrView == null)
		{
			return;
		}
		this.BtrView.SyncViewFromServer(ref snapshotMessage);
	}

	// Token: 0x0600D492 RID: 54418 RVA: 0x00572314 File Offset: 0x00570514
	public void method_20()
	{
		int num = new System.Random().Next(0, 100);
		this.Bool_0 = ((float)num < this.Float_0);
	}

	// Token: 0x0600D493 RID: 54419 RVA: 0x00204B14 File Offset: 0x00202D14
	public void method_21(Player player)
	{
		LocalPlayer localPlayer = player as LocalPlayer;
		localPlayer.SetTraderServiceAvailability(ETraderServiceType.PlayerTaxi, !this.IsBtrPaid);
		localPlayer.SetTraderServiceAvailability(ETraderServiceType.BtrBotCover, false);
		this.TransferItemsController.InitPlayerStash(player);
	}

	// Token: 0x0600D494 RID: 54420 RVA: 0x00204B3F File Offset: 0x00202D3F
	public void method_22(Player player)
	{
		(player as LocalPlayer).SetTraderServiceAvailability(ETraderServiceType.PlayerTaxi, !this.IsBtrPaid);
	}

	// Token: 0x0600D495 RID: 54421 RVA: 0x00204B56 File Offset: 0x00202D56
	public void method_23(Player player)
	{
		if (Singleton<AbstractGame>.Instance.GameType == EGameType.Offline)
		{
			(player as LocalPlayer).UpdateBtrTraderServiceData().HandleExceptions();
		}
	}

	// Token: 0x0600D496 RID: 54422 RVA: 0x00204B74 File Offset: 0x00202D74
	public void method_24(string profileId)
	{
	}

	// Token: 0x0600D497 RID: 54423 RVA: 0x00572340 File Offset: 0x00570540
	public int GetPlayerTaxiPriceForProfile(string subServiceId, string profileId)
	{
		BTRControllerClass.Class2530 @class = new BTRControllerClass.Class2530();
		@class.subServiceId = subServiceId;
		int price = Singleton<BackendConfigSettingsClass>.Instance.ServicesData[ETraderServiceType.PlayerTaxi].SubServices.First(new Func<SubService, bool>(@class.method_0)).Price;
		int basePriceTaxi = this.BtrglobalSettings_0.BasePriceTaxi;
		int addPriceTaxi = this.BtrglobalSettings_0.AddPriceTaxi;
		int basePrice = basePriceTaxi + price * addPriceTaxi;
		return this.TransferItemsController.CalculateServicePrice(profileId, ETraderServiceType.PlayerTaxi, basePrice);
	}

	// Token: 0x0600D498 RID: 54424 RVA: 0x005723B0 File Offset: 0x005705B0
	public int GetBotCoverPriceForProfile(string profileId)
	{
		int cleanUpPrice = this.BtrglobalSettings_0.CleanUpPrice;
		return this.TransferItemsController.CalculateServicePrice(profileId, ETraderServiceType.BtrBotCover, cleanUpPrice);
	}

	// Token: 0x0600D499 RID: 54425 RVA: 0x005723D8 File Offset: 0x005705D8
	public Task InteractWithBtrView(Player player, PlayerInteractPacket packet)
	{
		BTRControllerClass.Struct935 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BTRControllerClass = this;
		@struct.player = player;
		@struct.packet = packet;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BTRControllerClass.Struct935>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D49A RID: 54426 RVA: 0x00204B76 File Offset: 0x00202D76
	public void LocalBtrInteraction(Player player, PlayerInteractPacket packet)
	{
		this.BtrVehicle.Interact(player, packet);
	}

	// Token: 0x0600D49B RID: 54427 RVA: 0x0057242C File Offset: 0x0057062C
	public void LocalGoIn(Player player, byte side, byte placeId, bool fast)
	{
		BTRSide btrSide = this.BtrView.GetBtrSide(side);
		this.BtrView.GoIn(player, btrSide, placeId, fast).HandleExceptions();
	}

	// Token: 0x0600D49C RID: 54428 RVA: 0x0057245C File Offset: 0x0057065C
	public void LocalGoOut(Player player, byte side, byte placeId, bool fast)
	{
		BTRSide btrSide = this.BtrView.GetBtrSide(side);
		this.BtrView.GoOut(player, btrSide, placeId, fast).HandleExceptions();
	}

	// Token: 0x0600D49D RID: 54429 RVA: 0x0057248C File Offset: 0x0057068C
	public void Dispose()
	{
		this.CancellationTokenSource_0.Cancel();
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		Action action_2 = this.Action_1;
		if (action_2 != null)
		{
			action_2();
		}
		Action action_3 = this.Action_2;
		if (action_3 != null)
		{
			action_3();
		}
		if (this.BtrVehicle != null)
		{
			this.BtrVehicle.OnPlayerAdded -= this.method_21;
			this.BtrVehicle.OnPlayerRemoved -= this.method_22;
		}
	}

	// Token: 0x0600D49E RID: 54430 RVA: 0x00204B85 File Offset: 0x00202D85
	[CompilerGenerated]
	public bool method_25(KeyValuePair<string, GStruct140> x)
	{
		return x.Value.MapID == this.GameWorld_0.LocationId;
	}

	// Token: 0x0400A3E2 RID: 41954
	public const string BTR_INTERACTION_MESSAGE_KEY = "Btr/InteractionMessage";

	// Token: 0x0400A3E3 RID: 41955
	[NonSerialized]
	public const string String_0 = "Btr/ServicePurchased";

	// Token: 0x0400A3E4 RID: 41956
	[NonSerialized]
	public const string String_1 = "MapPathsConfigurations";

	// Token: 0x0400A3E5 RID: 41957
	[NonSerialized]
	public const string String_2 = "MapPathsConfiguration";

	// Token: 0x0400A3E6 RID: 41958
	[NonSerialized]
	public const string String_3 = "BTRTemplates/Server/BTRTemplate";

	// Token: 0x0400A3E7 RID: 41959
	[NonSerialized]
	public const string String_4 = "BTRTemplates/Client/BTRView/Variants";

	// Token: 0x0400A3E8 RID: 41960
	[NonSerialized]
	public const string String_5 = "BTRView";

	// Token: 0x0400A3E9 RID: 41961
	[CompilerGenerated]
	[NonSerialized]
	public static BTRControllerClass BTRControllerClass;

	// Token: 0x0400A3EA RID: 41962
	[NonSerialized]
	public GameWorld GameWorld_0;

	// Token: 0x0400A3EB RID: 41963
	[CompilerGenerated]
	[NonSerialized]
	public TransferItemsControllerAbstractClass TransferItemsControllerAbstractClass;

	// Token: 0x0400A3EC RID: 41964
	[NonSerialized]
	public Dictionary<string, int> Dictionary_0 = new Dictionary<string, int>();

	// Token: 0x0400A3ED RID: 41965
	public Vector2 WaitForPassengerRange = new Vector2(120f, 240f);

	// Token: 0x0400A3EE RID: 41966
	[NonSerialized]
	public float Float_0 = 100f;

	// Token: 0x0400A3EF RID: 41967
	[NonSerialized]
	public Vector2 Vector2_0 = new Vector2(10f, 20f);

	// Token: 0x0400A3F0 RID: 41968
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A3F1 RID: 41969
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A3F2 RID: 41970
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400A3F3 RID: 41971
	[CompilerGenerated]
	[NonSerialized]
	public BTRVehicle Btrvehicle_0;

	// Token: 0x0400A3F4 RID: 41972
	[CompilerGenerated]
	[NonSerialized]
	public BTRView Btrview_0;

	// Token: 0x0400A3F5 RID: 41973
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0400A3F6 RID: 41974
	public MapPathConfig MapPathsConfiguration;

	// Token: 0x0400A3F7 RID: 41975
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0 = new CancellationTokenSource();

	// Token: 0x0400A3F8 RID: 41976
	[NonSerialized]
	public Action Action_0;

	// Token: 0x0400A3F9 RID: 41977
	[NonSerialized]
	public Action Action_1;

	// Token: 0x0400A3FA RID: 41978
	[NonSerialized]
	public Action Action_2;

	// Token: 0x0400A3FB RID: 41979
	[NonSerialized]
	public BackendConfigSettingsClass.BTRGlobalSettings BtrglobalSettings_0;

	// Token: 0x0400A3FC RID: 41980
	[CompilerGenerated]
	[NonSerialized]
	public BotOwner BotOwner_0;

	// Token: 0x0400A3FD RID: 41981
	[NonSerialized]
	public BTRServerSettings BtrserverSettings_0;

	// Token: 0x0400A3FE RID: 41982
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x0400A3FF RID: 41983
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400A400 RID: 41984
	[NonSerialized]
	public BTRDataPacketStruct BTRDataPacketStruct;

	// Token: 0x0200324F RID: 12879
	[CompilerGenerated]
	[Serializable]
	public class Class2527
	{
		// Token: 0x06014424 RID: 82980 RVA: 0x00254662 File Offset: 0x00252862
		public bool method_0(PathConfig x)
		{
			return x.active;
		}

		// Token: 0x04010E8F RID: 69263
		public static readonly BTRControllerClass.Class2527 class2527_0 = new BTRControllerClass.Class2527();

		// Token: 0x04010E90 RID: 69264
		public static Func<PathConfig, bool> func_0;
	}

	// Token: 0x02003250 RID: 12880
	[CompilerGenerated]
	public class Class2528
	{
		// Token: 0x06014426 RID: 82982 RVA: 0x00254672 File Offset: 0x00252872
		public bool method_0(KeyValuePair<string, GStruct140> x)
		{
			return x.Value.MapID == this.locationId;
		}

		// Token: 0x06014427 RID: 82983 RVA: 0x0025468B File Offset: 0x0025288B
		public bool method_1(KeyValuePair<string, BTRMapPath> x)
		{
			return x.Value.mapID == this.locationId;
		}

		// Token: 0x04010E91 RID: 69265
		public string locationId;
	}

	// Token: 0x02003251 RID: 12881
	[CompilerGenerated]
	public class Class2529
	{
		// Token: 0x06014429 RID: 82985 RVA: 0x002546AC File Offset: 0x002528AC
		public bool method_0(KeyValuePair<string, BTRMapPath> x)
		{
			return x.Value.mapID == this.locationId;
		}

		// Token: 0x04010E92 RID: 69266
		public string locationId;
	}

	// Token: 0x02003252 RID: 12882
	[CompilerGenerated]
	public class Class2530
	{
		// Token: 0x0601442B RID: 82987 RVA: 0x002546CD File Offset: 0x002528CD
		public bool method_0(SubService x)
		{
			return x.Id == this.subServiceId;
		}

		// Token: 0x04010E93 RID: 69267
		public string subServiceId;
	}
}
