using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.AssetsManager;
using EFT.Ballistics;
using EFT.CameraControl;
using EFT.Game.Spawning;
using EFT.GameTriggers;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using EFT.NextObservedPlayer;
using EFT.Quests;
using EFT.SynchronizableObjects;
using JetBrains.Annotations;
using Systems.Effects;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000F60 RID: 3936
	[GAttribute8(-2000)]
	public abstract class GameWorld : MonoBehaviour, GInterface169, IPlayersCollection, IEnumerable<IPlayer>, IEnumerable, IDisposable, GInterface278
	{
		// Token: 0x06007B0B RID: 31499 RVA: 0x00466854 File Offset: 0x00464A54
		public static TGameWorld Create<TGameWorld>(GameObject gameObject, PoolManagerClass objectsFactory, EUpdateQueue updateQueue, MongoID? currentProfileId) where TGameWorld : GameWorld
		{
			TGameWorld tgameWorld = gameObject.AddComponent<TGameWorld>();
			tgameWorld.ObjectsFactory = objectsFactory;
			tgameWorld.eupdateQueue_0 = updateQueue;
			tgameWorld.SpeakerManager = gameObject.AddComponent<SpeakerManager>();
			tgameWorld.ExfiltrationController = new ExfiltrationControllerClass();
			tgameWorld.BufferZoneController = new BufferZoneControllerClass();
			tgameWorld.CurrentProfileId = currentProfileId;
			tgameWorld.UnityTickListener = GameWorldUnityTickListener.Create(gameObject, tgameWorld);
			tgameWorld.AudioSourceCulling = gameObject.GetOrAddComponent<AudioSourceCulling>();
			return tgameWorld;
		}

		// Token: 0x140001A2 RID: 418
		// (add) Token: 0x06007B0C RID: 31500 RVA: 0x004668E8 File Offset: 0x00464AE8
		// (remove) Token: 0x06007B0D RID: 31501 RVA: 0x0046691C File Offset: 0x00464B1C
		public static event Action OnDispose
		{
			[CompilerGenerated]
			add
			{
				Action action = GameWorld.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref GameWorld.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = GameWorld.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref GameWorld.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x06007B0E RID: 31502 RVA: 0x001CA645 File Offset: 0x001C8845
		// (set) Token: 0x06007B0F RID: 31503 RVA: 0x001CA64D File Offset: 0x001C884D
		[CanBeNull]
		public TransitControllerAbstractClass TransitController { get; set; }

		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x06007B10 RID: 31504 RVA: 0x001CA656 File Offset: 0x001C8856
		// (set) Token: 0x06007B11 RID: 31505 RVA: 0x001CA65E File Offset: 0x001C885E
		[CanBeNull]
		public RunddansControllerAbstractClass RunddansController { get; set; }

		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x06007B12 RID: 31506 RVA: 0x001CA667 File Offset: 0x001C8867
		// (set) Token: 0x06007B13 RID: 31507 RVA: 0x001CA66F File Offset: 0x001C886F
		public ExfiltrationControllerClass ExfiltrationController { get; set; }

		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x06007B14 RID: 31508 RVA: 0x001CA678 File Offset: 0x001C8878
		// (set) Token: 0x06007B15 RID: 31509 RVA: 0x001CA680 File Offset: 0x001C8880
		public BufferZoneControllerClass BufferZoneController { get; set; }

		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x06007B16 RID: 31510 RVA: 0x001CA689 File Offset: 0x001C8889
		// (set) Token: 0x06007B17 RID: 31511 RVA: 0x001CA691 File Offset: 0x001C8891
		public HalloweenEventControllerClass HalloweenEventController { get; set; }

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x06007B18 RID: 31512 RVA: 0x001CA69A File Offset: 0x001C889A
		// (set) Token: 0x06007B19 RID: 31513 RVA: 0x001CA6A2 File Offset: 0x001C88A2
		public GInterface29 GInterface29_0 { get; set; }

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x06007B1A RID: 31514 RVA: 0x001CA6AB File Offset: 0x001C88AB
		// (set) Token: 0x06007B1B RID: 31515 RVA: 0x001CA6B3 File Offset: 0x001C88B3
		public BTRControllerClass BtrController { get; set; }

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x06007B1C RID: 31516 RVA: 0x001CA6BC File Offset: 0x001C88BC
		// (set) Token: 0x06007B1D RID: 31517 RVA: 0x001CA6C4 File Offset: 0x001C88C4
		public TriggersModule TriggersModule { get; set; }

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x06007B1E RID: 31518 RVA: 0x001CA6CD File Offset: 0x001C88CD
		// (set) Token: 0x06007B1F RID: 31519 RVA: 0x001CA6D5 File Offset: 0x001C88D5
		public GClass3592 TriggersEmitter { get; set; }

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x06007B20 RID: 31520 RVA: 0x001CA6DE File Offset: 0x001C88DE
		// (set) Token: 0x06007B21 RID: 31521 RVA: 0x001CA6E6 File Offset: 0x001C88E6
		public GClass702 SyncModule { get; set; }

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x06007B22 RID: 31522 RVA: 0x001CA6EF File Offset: 0x001C88EF
		// (set) Token: 0x06007B23 RID: 31523 RVA: 0x001CA6F7 File Offset: 0x001C88F7
		public ServerShellingControllerClass ServerShellingController { get; set; }

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x06007B24 RID: 31524 RVA: 0x001CA700 File Offset: 0x001C8900
		// (set) Token: 0x06007B25 RID: 31525 RVA: 0x001CA708 File Offset: 0x001C8908
		public ClientShellingControllerClass ClientShellingController { get; set; }

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x06007B26 RID: 31526 RVA: 0x001CA711 File Offset: 0x001C8911
		// (set) Token: 0x06007B27 RID: 31527 RVA: 0x001CA719 File Offset: 0x001C8919
		public ClientBroadcastSyncControllerClass ClientBroadcastSyncController { get; set; }

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x06007B28 RID: 31528 RVA: 0x001CA722 File Offset: 0x001C8922
		// (set) Token: 0x06007B29 RID: 31529 RVA: 0x001CA72A File Offset: 0x001C892A
		public string LocationId { get; set; }

		// Token: 0x140001A3 RID: 419
		// (add) Token: 0x06007B2A RID: 31530 RVA: 0x00466950 File Offset: 0x00464B50
		// (remove) Token: 0x06007B2B RID: 31531 RVA: 0x00466988 File Offset: 0x00464B88
		public event Action AfterGameStarted
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140001A4 RID: 420
		// (add) Token: 0x06007B2C RID: 31532 RVA: 0x004669C0 File Offset: 0x00464BC0
		// (remove) Token: 0x06007B2D RID: 31533 RVA: 0x004669F8 File Offset: 0x00464BF8
		public event Action<IPlayer> OnPersonAdd
		{
			[CompilerGenerated]
			add
			{
				Action<IPlayer> action = this.action_2;
				Action<IPlayer> action2;
				do
				{
					action2 = action;
					Action<IPlayer> value2 = (Action<IPlayer>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<IPlayer>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<IPlayer> action = this.action_2;
				Action<IPlayer> action2;
				do
				{
					action2 = action;
					Action<IPlayer> value2 = (Action<IPlayer>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<IPlayer>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140001A5 RID: 421
		// (add) Token: 0x06007B2E RID: 31534 RVA: 0x00466A30 File Offset: 0x00464C30
		// (remove) Token: 0x06007B2F RID: 31535 RVA: 0x00466A68 File Offset: 0x00464C68
		public event Action<float> OnBeforeWorldTick
		{
			[CompilerGenerated]
			add
			{
				Action<float> action = this.action_3;
				Action<float> action2;
				do
				{
					action2 = action;
					Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<float>>(ref this.action_3, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<float> action = this.action_3;
				Action<float> action2;
				do
				{
					action2 = action;
					Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<float>>(ref this.action_3, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140001A6 RID: 422
		// (add) Token: 0x06007B30 RID: 31536 RVA: 0x00466AA0 File Offset: 0x00464CA0
		// (remove) Token: 0x06007B31 RID: 31537 RVA: 0x00466AD8 File Offset: 0x00464CD8
		public event Action<float> OnLateUpdate
		{
			[CompilerGenerated]
			add
			{
				Action<float> action = this.action_4;
				Action<float> action2;
				do
				{
					action2 = action;
					Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<float>>(ref this.action_4, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<float> action = this.action_4;
				Action<float> action2;
				do
				{
					action2 = action;
					Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<float>>(ref this.action_4, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x06007B32 RID: 31538 RVA: 0x00466B10 File Offset: 0x00464D10
		public float DeltaTime
		{
			get
			{
				float num = this.gclass824_0.DeltaTime;
				if (num > 1f)
				{
					num = 1f;
				}
				return num;
			}
		}

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x06007B33 RID: 31539 RVA: 0x001CA733 File Offset: 0x001C8933
		// (set) Token: 0x06007B34 RID: 31540 RVA: 0x001CA73B File Offset: 0x001C893B
		public ISharedBallisticsCalculator ClientBallisticCalculator { get; set; }

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x06007B35 RID: 31541 RVA: 0x001CA744 File Offset: 0x001C8944
		// (set) Token: 0x06007B36 RID: 31542 RVA: 0x001CA74C File Offset: 0x001C894C
		public ISharedBallisticsCalculator SharedBallisticsCalculator
		{
			get
			{
				return this.ballisticsCalculator_0;
			}
			set
			{
				this.ballisticsCalculator_0 = (value as BallisticsCalculator);
			}
		}

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x06007B37 RID: 31543 RVA: 0x001CA75A File Offset: 0x001C895A
		public IEnumerable<Player> AllPlayersEverExisted
		{
			get
			{
				return this.dictionary_0.Values;
			}
		}

		// Token: 0x06007B38 RID: 31544 RVA: 0x00466B38 File Offset: 0x00464D38
		public Player GetEverExistedPlayerByID(string profileID)
		{
			Player result;
			if (this.dictionary_0.TryGetValue(profileID, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06007B39 RID: 31545 RVA: 0x00466B58 File Offset: 0x00464D58
		public ObservedPlayerView GetObservedPlayerByProfileID(string profileID)
		{
			ObservedPlayerView result;
			if (this.allObservedPlayersByID.TryGetValue(profileID, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06007B3A RID: 31546 RVA: 0x00466B78 File Offset: 0x00464D78
		public bool TryGetObservedPlayer(int id, out ObservedPlayerView observedPlayer)
		{
			foreach (KeyValuePair<string, ObservedPlayerView> keyValuePair in this.allObservedPlayersByID)
			{
				string text;
				ObservedPlayerView observedPlayerView;
				keyValuePair.Deconstruct(out text, out observedPlayerView);
				ObservedPlayerView observedPlayerView2 = observedPlayerView;
				if (observedPlayerView2.Id == id)
				{
					observedPlayer = observedPlayerView2;
					return true;
				}
			}
			observedPlayer = null;
			return false;
		}

		// Token: 0x06007B3B RID: 31547 RVA: 0x00466BF0 File Offset: 0x00464DF0
		public bool TryGetAlivePlayer(int id, out Player alivePlayer)
		{
			foreach (KeyValuePair<string, Player> keyValuePair in this.allAlivePlayersByID)
			{
				string text;
				Player player;
				keyValuePair.Deconstruct(out text, out player);
				Player player2 = player;
				if (player2.Id == id)
				{
					alivePlayer = player2;
					return true;
				}
			}
			alivePlayer = null;
			return false;
		}

		// Token: 0x06007B3C RID: 31548 RVA: 0x00466C68 File Offset: 0x00464E68
		public void FillLampControllers()
		{
			this.dictionary_1.Clear();
			foreach (LampController lampController in LocationScene.GetAllObjects<LampController>(false))
			{
				this.dictionary_1[lampController.Id] = lampController;
			}
			foreach (ControlledLampGroup controlledLampGroup in LocationScene.GetAllObjects<ControlledLampGroup>(false))
			{
				this.dictionary_2[controlledLampGroup.ID] = controlledLampGroup;
			}
		}

		// Token: 0x06007B3D RID: 31549 RVA: 0x00466D14 File Offset: 0x00464F14
		public bool TryGetAlivePlayerByID(int id, out IPlayer player)
		{
			foreach (KeyValuePair<string, IPlayerOwner> keyValuePair in this.AllAlivePlayerBridges)
			{
				string text;
				IPlayerOwner playerOwner;
				keyValuePair.Deconstruct(out text, out playerOwner);
				IPlayerOwner playerOwner2 = playerOwner;
				if (playerOwner2.iPlayer.Id == id)
				{
					player = playerOwner2.iPlayer;
					return true;
				}
			}
			player = null;
			return false;
		}

		// Token: 0x06007B3E RID: 31550 RVA: 0x001CA767 File Offset: 0x001C8967
		public virtual SyncObjectProcessorClass SyncObjectProcessorFactory()
		{
			return new SyncObjectProcessorClass();
		}

		// Token: 0x06007B3F RID: 31551 RVA: 0x00466D94 File Offset: 0x00464F94
		public IPlayerOwner GetEverExistedBridgeByProfileID(string profileID)
		{
			if (profileID == null)
			{
				return null;
			}
			IPlayerOwner result;
			if (this.AllPlayerBridgesEverExisted.TryGetValue(profileID, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06007B40 RID: 31552 RVA: 0x00466DBC File Offset: 0x00464FBC
		public IPlayerOwner GetAlivePlayerBridgeByProfileID(string profileID)
		{
			if (profileID == null)
			{
				return null;
			}
			IPlayerOwner result;
			if (this.AllAlivePlayerBridges.TryGetValue(profileID, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06007B41 RID: 31553 RVA: 0x00466DE4 File Offset: 0x00464FE4
		public IPlayerOwner GetAlivePlayerBridgeByCollider(Collider col)
		{
			IPlayerOwner result;
			if (this.AllAlivePlayerBridgesByCollider.TryGetValue(col, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06007B42 RID: 31554 RVA: 0x00466E04 File Offset: 0x00465004
		public Player GetAlivePlayerByProfileID(string profileID)
		{
			Player result;
			if (this.allAlivePlayersByID.TryGetValue(profileID, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x06007B43 RID: 31555 RVA: 0x00466E24 File Offset: 0x00465024
		// (set) Token: 0x06007B44 RID: 31556 RVA: 0x001CA76E File Offset: 0x001C896E
		public MovingPlatform[] Platforms
		{
			get
			{
				MovingPlatform[] result;
				if ((result = this.movingPlatform_0) == null)
				{
					result = (this.movingPlatform_0 = LocationScene.GetAllObjectsAndWhenISayAllIActuallyMeanIt<MovingPlatform>().ToArray<MovingPlatform>());
				}
				return result;
			}
			set
			{
				this.movingPlatform_0 = value;
			}
		}

		// Token: 0x06007B45 RID: 31557 RVA: 0x001CA777 File Offset: 0x001C8977
		public IEnumerator<IPlayer> GetEnumerator()
		{
			return this.RegisteredPlayers.Where(new Func<IPlayer, bool>(GameWorld.Class1111.class1111_0.method_0)).GetEnumerator();
		}

		// Token: 0x06007B46 RID: 31558 RVA: 0x001CA7A8 File Offset: 0x001C89A8
		public IEnumerator GetEnumerator_1()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x06007B47 RID: 31559 RVA: 0x001CA7B0 File Offset: 0x001C89B0
		public Dictionary<Collider, IPlayer> PlayersColliders { get; } = new Dictionary<Collider, IPlayer>(40);

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x06007B48 RID: 31560 RVA: 0x001CA7B8 File Offset: 0x001C89B8
		public static int InteractiveLootMaskWPlayer
		{
			get
			{
				return GameWorld.int_0;
			}
		}

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x06007B49 RID: 31561 RVA: 0x001CA7BF File Offset: 0x001C89BF
		public static int LootMaskObstruction
		{
			get
			{
				return GameWorld.int_2;
			}
		}

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x06007B4A RID: 31562 RVA: 0x001CA7C6 File Offset: 0x001C89C6
		// (set) Token: 0x06007B4B RID: 31563 RVA: 0x001CA7CE File Offset: 0x001C89CE
		public SyncObjectProcessorClass SynchronizableObjectLogicProcessor { get; set; }

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x06007B4C RID: 31564 RVA: 0x001CA7D7 File Offset: 0x001C89D7
		public EUpdateQueue UpdateQueue
		{
			get
			{
				return this.eupdateQueue_0;
			}
		}

		// Token: 0x140001A7 RID: 423
		// (add) Token: 0x06007B4D RID: 31565 RVA: 0x00466E50 File Offset: 0x00465050
		// (remove) Token: 0x06007B4E RID: 31566 RVA: 0x00466E88 File Offset: 0x00465088
		public event Action<IKillableLootItem> OnLootItemDestroyed
		{
			[CompilerGenerated]
			add
			{
				Action<IKillableLootItem> action = this.action_5;
				Action<IKillableLootItem> action2;
				do
				{
					action2 = action;
					Action<IKillableLootItem> value2 = (Action<IKillableLootItem>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<IKillableLootItem>>(ref this.action_5, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<IKillableLootItem> action = this.action_5;
				Action<IKillableLootItem> action2;
				do
				{
					action2 = action;
					Action<IKillableLootItem> value2 = (Action<IKillableLootItem>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<IKillableLootItem>>(ref this.action_5, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x06007B4F RID: 31567 RVA: 0x001CA7DF File Offset: 0x001C89DF
		public GrenadeFactoryClass GrenadeFactory
		{
			get
			{
				return this.grenadeFactoryClass;
			}
		}

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x06007B50 RID: 31568 RVA: 0x001CA7E7 File Offset: 0x001C89E7
		public BaseRestrictableZone[] RestrictableZones
		{
			get
			{
				return this.baseRestrictableZone_0;
			}
		}

		// Token: 0x06007B51 RID: 31569 RVA: 0x00466EC0 File Offset: 0x004650C0
		[CanBeNull]
		public MovingPlatform GetPlatformAtPosition(Vector3 position)
		{
			foreach (MovingPlatform movingPlatform in this.Platforms)
			{
				if (movingPlatform.Area != null && movingPlatform.Area.ContainsPointConsiderCenter(position))
				{
					return movingPlatform;
				}
			}
			return null;
		}

		// Token: 0x06007B52 RID: 31570 RVA: 0x00466F08 File Offset: 0x00465108
		public void BoardIfOnPlatform(MovingPlatform.GInterface459 transportee, Vector3 position)
		{
			MovingPlatform platformAtPosition = this.GetPlatformAtPosition(position);
			if (platformAtPosition)
			{
				transportee.Board(platformAtPosition);
			}
		}

		// Token: 0x06007B53 RID: 31571 RVA: 0x00466F2C File Offset: 0x0046512C
		public AmmoPoolObject SpawnShellInTheWorld(ref AmmoPoolObject shell)
		{
			AmmoPoolObject ammoPoolObject = shell;
			shell = null;
			this.list_0.Add(ammoPoolObject);
			return ammoPoolObject;
		}

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x06007B54 RID: 31572 RVA: 0x00466F4C File Offset: 0x0046514C
		public World World_0
		{
			get
			{
				World result;
				if ((result = this.world_1) == null)
				{
					result = (this.world_1 = base.GetComponent<World>());
				}
				return result;
			}
		}

		// Token: 0x06007B55 RID: 31573 RVA: 0x001CA7EF File Offset: 0x001C89EF
		public ISharedBallisticsCalculator CreateBallisticCalculator(int seed)
		{
			return this.SharedBallisticsCalculator;
		}

		// Token: 0x06007B56 RID: 31574 RVA: 0x001CA7F7 File Offset: 0x001C89F7
		public void RemoveBallisticCalculator(Item weapon)
		{
		}

		// Token: 0x06007B57 RID: 31575 RVA: 0x001CA7F9 File Offset: 0x001C89F9
		public ISharedBallisticsCalculator CreateClientBallisticsCalculator()
		{
			if (this.ClientBallisticCalculator == null)
			{
				this.ClientBallisticCalculator = BallisticsCalculator.Create(base.gameObject, 0, new GDelegate64(this.ShotDelegate), true);
			}
			return this.ClientBallisticCalculator;
		}

		// Token: 0x06007B58 RID: 31576 RVA: 0x001CA829 File Offset: 0x001C8A29
		public void RemoveClientBallisticsCalculator()
		{
		}

		// Token: 0x06007B59 RID: 31577 RVA: 0x00466F74 File Offset: 0x00465174
		public void RegisterGrenade(Throwable grenade)
		{
			this.method_0(grenade);
			try
			{
				this.Grenades.Add(grenade.Id, grenade);
				grenade.DestroyEvent += this.method_1;
			}
			catch (Exception)
			{
				Debug.LogError(string.Format("There is a problem to add the grenade: grenade.Id:{0}", grenade.Id));
				Throwable throwable;
				if (this.Grenades.TryGetByKey(grenade.Id, out throwable))
				{
					Debug.LogError(string.Format("Registered: throwable.Id:{0} ", throwable.Id));
				}
			}
		}

		// Token: 0x06007B5A RID: 31578 RVA: 0x001CA82B File Offset: 0x001C8A2B
		public void method_0(Throwable grenade)
		{
			grenade.DestroyEvent -= this.method_1;
			this.method_2(grenade);
			this.Grenades.Remove(grenade.Id);
		}

		// Token: 0x06007B5B RID: 31579 RVA: 0x0046700C File Offset: 0x0046520C
		public void UnregisterGrenade(string id)
		{
			int stableHashCode = id.GetStableHashCode();
			if (!this.Grenades.ContainsKey(stableHashCode))
			{
				return;
			}
			this.Grenades.Remove(stableHashCode);
		}

		// Token: 0x06007B5C RID: 31580 RVA: 0x001CA858 File Offset: 0x001C8A58
		public void method_1(Throwable grenade)
		{
			this.method_0(grenade);
		}

		// Token: 0x06007B5D RID: 31581 RVA: 0x0046703C File Offset: 0x0046523C
		public void method_2(Throwable grenade)
		{
			if (grenade.HasNetData)
			{
				GrenadeDataPacketStruct netPacket = grenade.GetNetPacket();
				this.GrenadesCriticalStates.Add(netPacket);
			}
		}

		// Token: 0x06007B5E RID: 31582 RVA: 0x00467064 File Offset: 0x00465264
		public virtual void Awake()
		{
			Grenade.GrenadeRandoms = new GClass3725(128, 1337);
			this.grenadeFactoryClass = this.CreateGrenadeFactory();
			foreach (WorldInteractiveObject worldInteractiveObject in LocationScene.GetAllObjects<WorldInteractiveObject>(false))
			{
				worldInteractiveObject.OnDoorStateChanged += this.method_13;
			}
		}

		// Token: 0x06007B5F RID: 31583 RVA: 0x001CA861 File Offset: 0x001C8A61
		public virtual GrenadeFactoryClass CreateGrenadeFactory()
		{
			return new GrenadeFactoryClass();
		}

		// Token: 0x06007B60 RID: 31584 RVA: 0x001CA868 File Offset: 0x001C8A68
		public virtual void vmethod_0(World world)
		{
			this.world_0 = world;
			this.ExfiltrationController.StatusChanged += this.world_0.OnExfiltrationPointUpdate;
		}

		// Token: 0x06007B61 RID: 31585 RVA: 0x004670DC File Offset: 0x004652DC
		public void RegisterInteractiveObject(Turnable t)
		{
			if (!this.Turnables.ContainsKey(t.NetId))
			{
				this.Turnables.Add(t.NetId, t);
				return;
			}
			Debug.LogError(string.Format("Already registered object - Turnable.NetId:{0} {1}", t.NetId, t.gameObject.name));
		}

		// Token: 0x06007B62 RID: 31586 RVA: 0x001CA88E File Offset: 0x001C8A8E
		public virtual void ChangeLampState(Turnable turnable, Turnable.EState state)
		{
			turnable.Switch(state);
		}

		// Token: 0x06007B63 RID: 31587 RVA: 0x00467134 File Offset: 0x00465334
		public void RegisterWindow(WindowBreaker window)
		{
			WindowBreaker windowBreaker;
			if (!this.Windows.TryGetByKey(window.NetId, out windowBreaker))
			{
				this.Windows.Add(window.NetId, window);
				return;
			}
			Debug.LogError(string.Concat(new string[]
			{
				"Already registered WindowBreaker's Id:",
				window.Id,
				" Scene:",
				windowBreaker.gameObject.scene.name,
				" Path:",
				windowBreaker.transform.GetFullPath(false)
			}), window);
		}

		// Token: 0x06007B64 RID: 31588 RVA: 0x001CA897 File Offset: 0x001C8A97
		public virtual bool IsLocalGame()
		{
			return false;
		}

		// Token: 0x06007B65 RID: 31589 RVA: 0x001CA89A File Offset: 0x001C8A9A
		public virtual void InitAirdrop(string lootTemplateId = null, bool takeNearbyPoint = false, Vector3 position = default(Vector3))
		{
		}

		// Token: 0x06007B66 RID: 31590 RVA: 0x001CA89C File Offset: 0x001C8A9C
		public void RegisterWorldInteractionObject(WorldInteractiveObject worldInteractiveObject)
		{
			this.World_0.RegisterWorldInteractionObject(worldInteractiveObject);
		}

		// Token: 0x06007B67 RID: 31591 RVA: 0x004671C0 File Offset: 0x004653C0
		public virtual Task InitLevel(ItemFactoryClass itemFactory, ObjectsFactoryDataClass config, bool loadBundlesAndCreatePools = true, List<ResourceKey> resources = null, IProgress<LoadingProgressStruct> progress = null, CancellationToken ct = default(CancellationToken))
		{
			GameWorld.Struct275 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.gameWorld_0 = this;
			@struct.config = config;
			@struct.loadBundlesAndCreatePools = loadBundlesAndCreatePools;
			@struct.resources = resources;
			@struct.progress = progress;
			@struct.ct = ct;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GameWorld.Struct275>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007B68 RID: 31592 RVA: 0x00467230 File Offset: 0x00465430
		public Task method_3()
		{
			GameWorld.Struct276 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.gameWorld_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GameWorld.Struct276>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007B69 RID: 31593 RVA: 0x00467274 File Offset: 0x00465474
		public void RegisterLoot<T>(T loot) where T : InteractableObject
		{
			this.LootList.Add(loot);
			LootItem lootItem = loot as LootItem;
			if (lootItem != null)
			{
				this.ItemOwners.Add(lootItem.ItemOwner, new GameWorld.GStruct162
				{
					Transform = loot.TrackableTransform,
					DoNotPerformPickUpValidation = !lootItem.PerformPickUpValidation,
					ItemOwner = lootItem.ItemOwner
				});
				int netId = lootItem.GetNetId();
				try
				{
					this.LootItems.Add(netId, lootItem);
				}
				catch (Exception)
				{
					Debug.LogError(string.Format("there is a problem to add the loot item: lootItem.ItemId:{0} lootItem.Item.Id:{1} netId:{2} owner:{3} lootItem:{4}", new object[]
					{
						lootItem.ItemId,
						lootItem.Item.Id,
						netId,
						lootItem.ItemOwner,
						lootItem
					}));
					LootItem lootItem2;
					if (this.LootItems.TryGetByKey(netId, out lootItem2))
					{
						Debug.LogError(string.Format("registered: exists.ItemId:{0} exists.Item.Id{1} netId:{2} owner:{3} exists:{4}", new object[]
						{
							lootItem2.ItemId,
							lootItem2.Item.Id,
							lootItem2.GetNetId(),
							lootItem2.ItemOwner,
							lootItem2
						}));
					}
				}
			}
			LootableContainer lootableContainer = loot as LootableContainer;
			if (lootableContainer != null)
			{
				this.ItemOwners.Add(lootableContainer.ItemOwner, new GameWorld.GStruct162
				{
					Transform = lootableContainer.TrackableTransform
				});
			}
		}

		// Token: 0x06007B6A RID: 31594 RVA: 0x004673F0 File Offset: 0x004655F0
		public void DestroyAllLoot()
		{
			foreach (LootItem loot in this.LootList.OfType<LootItem>().ToArray<LootItem>())
			{
				this.DestroyLoot(loot);
			}
		}

		// Token: 0x06007B6B RID: 31595 RVA: 0x00467428 File Offset: 0x00465628
		public void DestroyLoot(string id)
		{
			GameWorld.Class1112 @class = new GameWorld.Class1112();
			@class.id = id;
			LootItem lootItem = this.LootList.OfType<LootItem>().FirstOrDefault(new Func<LootItem, bool>(@class.method_0));
			if (lootItem != null)
			{
				this.DestroyLoot(lootItem);
				return;
			}
			Debug.LogError("Loot item with id (" + @class.id + ") has not been found in a loot list.");
		}

		// Token: 0x06007B6C RID: 31596 RVA: 0x0046748C File Offset: 0x0046568C
		public void DestroyLoot(IKillableLootItem loot)
		{
			if (this.action_5 != null)
			{
				this.action_5(loot);
			}
			this.LootList.Remove(loot);
			LootItem lootItem = loot as LootItem;
			if (lootItem != null)
			{
				this.ItemOwners.Remove(lootItem.ItemOwner);
				this.LootItems.Remove(lootItem.GetNetId());
				BotEventHandler.GDelegate16 onTakeItem = this.OnTakeItem;
				if (onTakeItem != null)
				{
					onTakeItem(lootItem);
				}
			}
			if (loot is LootableContainer && ((LootableContainer)loot).ItemOwner != null)
			{
				this.ItemOwners.Remove(((LootableContainer)loot).ItemOwner);
			}
			foreach (IPlayer player in this.RegisteredPlayers)
			{
				Player alivePlayerByProfileID = this.GetAlivePlayerByProfileID(player.ProfileId);
				if (!(alivePlayerByProfileID == null))
				{
					alivePlayerByProfileID.ResetInteractionRaycast(loot);
				}
			}
			loot.Kill();
		}

		// Token: 0x06007B6D RID: 31597 RVA: 0x00467590 File Offset: 0x00465790
		public GClass1404 method_4(GClass1404 lootItems)
		{
			GClass1404 gclass = new GClass1404();
			foreach (LootItemPositionClass lootItemPositionClass in lootItems)
			{
				if (lootItemPositionClass.Item.QuestItem)
				{
					this.list_1.Add(lootItemPositionClass);
				}
				else
				{
					gclass.Add(lootItemPositionClass);
				}
			}
			return gclass;
		}

		// Token: 0x06007B6E RID: 31598 RVA: 0x00467604 File Offset: 0x00465804
		public virtual LootItem CreateStaticLoot(GameObject lootObject, Item item, string lootName, bool randomRotation, [CanBeNull] MongoID[] validProfiles, string staticId = null, Vector3 shift = default(Vector3))
		{
			return LootItem.CreateStaticLoot<LootItem>(lootObject, item, lootName, this, randomRotation, validProfiles, staticId, true, shift);
		}

		// Token: 0x06007B6F RID: 31599 RVA: 0x00467624 File Offset: 0x00465824
		public void method_5(GClass1404 lootItems, bool initial)
		{
			this.Platforms = LocationScene.GetAllObjectsAndWhenISayAllIActuallyMeanIt<MovingPlatform>().ToArray<MovingPlatform>();
			Locomotive[] array = this.Platforms.OfType<Locomotive>().ToArray<Locomotive>();
			this.PlatformAdapters = new MovingPlatform.GClass3596[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				this.PlatformAdapters[i] = new MovingPlatform.GClass3596
				{
					Platform = array[i],
					Id = (byte)i
				};
			}
			GInterface30[] array2 = LocationScene.GetAllObjects<StaticLoot>(false).Cast<GInterface30>().Concat(LocationScene.GetAllObjects<LootableContainer>(false)).Concat(LocationScene.GetAllObjects<StationaryWeapon>(false)).ToArray<GInterface30>();
			if (initial)
			{
				array2 = this.method_6(lootItems, array2);
			}
			List<Vector3> list = new List<Vector3>();
			foreach (LootItemPositionClass lootItemPositionClass in lootItems)
			{
				GameWorld.Class1113 @class = new GameWorld.Class1113();
				@class.lootId = lootItemPositionClass.Id;
				Item item = lootItemPositionClass.Item;
				string shortName = item.ShortName;
				this.AllLoot.Add(lootItemPositionClass);
				if (initial)
				{
					item.SpawnedInSession = true;
					GClass3248 gclass = item as GClass3248;
					if (gclass != null)
					{
						foreach (Item item2 in gclass.GetAllItemsFromCollection())
						{
							item2.SpawnedInSession = true;
						}
					}
				}
				if (lootItemPositionClass.IsContainer)
				{
					GInterface30 ginterface = array2.FirstOrDefault(new Func<GInterface30, bool>(@class.method_0));
					if (ginterface != null)
					{
						StaticLoot staticLoot = ginterface as StaticLoot;
						if (staticLoot == null)
						{
							LootableContainer lootableContainer = ginterface as LootableContainer;
							if (lootableContainer == null)
							{
								StationaryWeapon stationaryWeapon = ginterface as StationaryWeapon;
								if (stationaryWeapon != null)
								{
									LootItem.CreateStationaryWeapon(stationaryWeapon, item, shortName, this, @class.lootId);
									list.Add(stationaryWeapon.transform.position);
								}
							}
							else
							{
								LootItem.CreateLootContainer(lootableContainer, item, shortName, this, @class.lootId);
								list.Add(lootableContainer.transform.position);
							}
						}
						else
						{
							new TraderControllerClass(item, item.Id, shortName, true, EOwnerType.Profile);
							this.CreateStaticLoot(staticLoot.gameObject, item, shortName, lootItemPositionClass.randomRotation, lootItemPositionClass.ValidProfiles, @class.lootId, lootItemPositionClass.Shift);
							list.Add(staticLoot.gameObject.transform.position);
						}
					}
					else
					{
						Debug.LogError(@class.lootId + " is missing");
					}
				}
				else
				{
					GClass1402 gclass2 = lootItemPositionClass as GClass1402;
					if (gclass2 != null)
					{
						this.SpawnLootCorpse(gclass2);
					}
					else
					{
						if (lootItemPositionClass.PlatformId > -1)
						{
							Debug.Log("SERIALIZE LOOT IS ON PLATFORM".Yellow());
						}
						this.method_9(lootItemPositionClass, initial, null, (lootItemPositionClass.PlatformId > -1) ? this.Platforms[(int)lootItemPositionClass.PlatformId] : null);
					}
					list.Add(lootItemPositionClass.Position);
				}
			}
			if (Singleton<BotEventHandler>.Instantiated)
			{
				Singleton<BotEventHandler>.Instance.SpawnLoot(list);
			}
		}

		// Token: 0x06007B70 RID: 31600 RVA: 0x001CA8AA File Offset: 0x001C8AAA
		public virtual void SpawnLootCorpse(GClass1402 lootItem)
		{
			this.SpawnLootCorpse<Corpse>(lootItem);
		}

		// Token: 0x06007B71 RID: 31601 RVA: 0x001CA8B3 File Offset: 0x001C8AB3
		public void SpawnLootCorpse<T>(GClass1402 corpseJson) where T : Corpse
		{
			Corpse.CreateStillCorpse<T>(this, corpseJson, (corpseJson.PlatformId > -1) ? this.Platforms[(int)corpseJson.PlatformId] : null);
		}

		// Token: 0x06007B72 RID: 31602 RVA: 0x001CA8D6 File Offset: 0x001C8AD6
		public GInterface30[] method_6(GClass1404 lootItems, GInterface30[] staticLootSpawns)
		{
			this.method_7(lootItems, ref staticLootSpawns);
			return staticLootSpawns.Where(new Func<GInterface30, bool>(GameWorld.Class1111.class1111_0.method_2)).ToArray<GInterface30>();
		}

		// Token: 0x06007B73 RID: 31603 RVA: 0x0046793C File Offset: 0x00465B3C
		public void DevelopSetContainerVisibility(int command, string id)
		{
			GameWorld.Class1114 @class = new GameWorld.Class1114();
			@class.gameWorld_0 = this;
			@class.id = id;
			switch (command)
			{
			case 0:
				foreach (GameObject gameObject in this.list_2)
				{
					gameObject.SetActive(true);
				}
				this.list_2.Clear();
				return;
			case 1:
			{
				if (@class.id.IsNullOrEmpty())
				{
					Debug.LogError("Can't hide container, empty id");
					return;
				}
				LootableContainer lootableContainer = this.LootList.OfType<LootableContainer>().FirstOrDefault(new Func<LootableContainer, bool>(@class.method_1));
				if (lootableContainer == null)
				{
					Debug.LogError("Can't find lootable container with id:" + @class.id + " to delete");
					return;
				}
				@class.method_0(lootableContainer);
				return;
			}
			case 2:
				foreach (LootableContainer container in this.LootList.OfType<LootableContainer>())
				{
					@class.method_0(container);
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x06007B74 RID: 31604 RVA: 0x00467A68 File Offset: 0x00465C68
		public void method_7(GClass1404 lootItems, ref GInterface30[] staticLootSpawns)
		{
			this.list_2.Clear();
			GInterface30[] array = staticLootSpawns;
			for (int i = 0; i < array.Length; i++)
			{
				GameWorld.Class1115 @class = new GameWorld.Class1115();
				@class.staticLootSpawn = array[i];
				if (lootItems.All(new Func<LootItemPositionClass, bool>(@class.method_0)))
				{
					GameObject gameObject = ((MonoBehaviour)@class.staticLootSpawn).gameObject;
					string text = string.Join("/", Enumerable.Repeat<string>(gameObject.scene.name, 1).Concat(GameWorld.smethod_0(gameObject.transform).Reverse<Transform>().Select(new Func<Transform, string>(GameWorld.Class1111.class1111_0.method_3))).ToArray<string>());
					Debug.LogWarning(string.Concat(new string[]
					{
						"Static loot ",
						@class.staticLootSpawn.Id,
						" not found in json. (",
						text,
						") Destroying the loot component..."
					}), gameObject);
					LootableContainer lootableContainer = @class.staticLootSpawn as LootableContainer;
					if (lootableContainer != null && !lootableContainer.GameObjectsToDestroy.IsNullOrEmpty<GameObject>())
					{
						this.list_2.AddRange(lootableContainer.GameObjectsToDestroy);
					}
				}
			}
			foreach (GameObject gameObject2 in this.list_2)
			{
				gameObject2.SetActive(false);
			}
			this.list_2.Clear();
		}

		// Token: 0x06007B75 RID: 31605 RVA: 0x001CA90B File Offset: 0x001C8B0B
		public static IEnumerable<Transform> smethod_0(Transform transform)
		{
			GameWorld.Class1119 @class = new GameWorld.Class1119(-2);
			@class.transform_2 = transform;
			return @class;
		}

		// Token: 0x06007B76 RID: 31606 RVA: 0x00467BEC File Offset: 0x00465DEC
		public void method_8(GClass1404 lootItems)
		{
			GInterface30[] array = LocationScene.GetAllObjects<StaticLoot>(false).Concat(LocationScene.GetAllObjects<LootableContainer>(false).Cast<GInterface30>()).ToArray<GInterface30>();
			this.method_7(lootItems, ref array);
		}

		// Token: 0x06007B77 RID: 31607 RVA: 0x00467C20 File Offset: 0x00465E20
		public virtual LootItem CreateLootWithRigidbody(GameObject lootObject, Item item, string objectName, bool randomRotation, [CanBeNull] MongoID[] validProfiles, out BoxCollider objectCollider, bool syncable, bool performPickUpValidation = true, float makeVisibleAfterDelay = 0f)
		{
			return LootItem.CreateLootWithRigidbody<LootItem>(lootObject, item, objectName, this, randomRotation, validProfiles, out objectCollider, performPickUpValidation, makeVisibleAfterDelay);
		}

		// Token: 0x06007B78 RID: 31608 RVA: 0x00467C40 File Offset: 0x00465E40
		public void method_9(LootItemPositionClass lootItem, bool initial, Player questPlayer = null, MovingPlatform platform = null)
		{
			Item item = (questPlayer == null) ? lootItem.Item : lootItem.Item.CloneItem(null);
			new TraderControllerClass(item, item.Id, item.ShortName, true, EOwnerType.Profile);
			GameObject gameObject = Singleton<PoolManagerClass>.Instance.CreateLootPrefab(item, ECameraType.Default, null);
			gameObject.SetActive(true);
			if (platform != null)
			{
				gameObject.transform.position = platform.transform.TransformPoint(lootItem.Position);
			}
			else
			{
				gameObject.transform.position = lootItem.Position;
				gameObject.transform.rotation = Quaternion.Euler(lootItem.Rotation);
			}
			BoxCollider boxCollider;
			LootItem lootItem2 = lootItem.useGravity ? this.CreateLootWithRigidbody(gameObject, item, item.ShortName, lootItem.randomRotation, lootItem.ValidProfiles, out boxCollider, false, true, 0f) : this.CreateStaticLoot(gameObject, item, item.ShortName, lootItem.randomRotation, lootItem.ValidProfiles, null, lootItem.Shift);
			if (platform != null)
			{
				lootItem2.Board(platform);
				gameObject.transform.localRotation = Quaternion.Euler(lootItem.Rotation);
				return;
			}
			PreviewPivot component = gameObject.GetComponent<PreviewPivot>();
			if (!(component == null) && !(component.SpawnPosition == Vector3.zero))
			{
				GameObject gameObject2 = new GameObject("Weapon spawn root");
				gameObject2.transform.position = lootItem.Position;
				gameObject2.transform.rotation = Quaternion.Euler(lootItem.Rotation);
				Transform transform = lootItem2.transform;
				transform.SetParent(gameObject2.transform);
				transform.localPosition = (initial ? (-component.SpawnPosition) : Vector3.zero);
				if (lootItem.randomRotation)
				{
					transform.rotation = Quaternion.Euler(new Vector3(0f, (float)UnityEngine.Random.Range(0, 360), 0f));
				}
				transform.localScale = Vector3.one;
				return;
			}
		}

		// Token: 0x06007B79 RID: 31609 RVA: 0x001CA91B File Offset: 0x001C8B1B
		public virtual Task PreloadAdditionalData()
		{
			return Task.CompletedTask;
		}

		// Token: 0x06007B7A RID: 31610 RVA: 0x00467E28 File Offset: 0x00466028
		public LootItem ThrowItem(Item item, IPlayer player, Vector3? direction)
		{
			Vector3 a = direction ?? (Quaternion.Euler(Mathf.Clamp(player.Rotation.y, -90f, 45f), player.Rotation.x, 0f) * new Vector3(0f, 1f, 1f));
			a *= 2f;
			Vector3 position = player.PlayerColliderPointOnCenterAxis(0.65f) + player.Velocity * Time.deltaTime;
			Quaternion rotation = player.PlayerBones.WeaponRoot.rotation * Quaternion.Euler(90f, 0f, 0f);
			Vector3 angularVelocity = new Vector3(UnityEngine.Random.Range(-3f, 3f), UnityEngine.Random.Range(-3f, 3f), 2f * Mathf.Sign((float)UnityEngine.Random.Range(-1, 2)));
			return this.ThrowItem(item, player, position, rotation, a + player.Velocity / 2f, angularVelocity, true, true, EFTHardSettings.Instance.ThrowLootMakeVisibleDelay);
		}

		// Token: 0x06007B7B RID: 31611 RVA: 0x00467F50 File Offset: 0x00466150
		public LootItem ThrowItem(Item item, IPlayer player, Vector3 position, Quaternion rotation, Vector3 velocity, Vector3 angularVelocity, bool syncable, bool performPickUpValidation = true, float makeVisibleAfterDelay = 0f)
		{
			try
			{
				if (item == null)
				{
					Debug.LogError("item is null");
				}
				new TraderControllerClass(item, (item != null) ? item.Id : null, (item != null) ? item.ShortName : null, true, EOwnerType.Profile);
				if (Singleton<PoolManagerClass>.Instance == null)
				{
					throw new Exception("Singleton<ObjectsFactory>.Instance is null");
				}
				GameObject gameObject = Singleton<PoolManagerClass>.Instance.CreateLootPrefab(item, Player.GetVisibleToCamera(player), null);
				if (gameObject == null)
				{
					throw new Exception("Prefab is null");
				}
				gameObject.SetActive(true);
				BoxCollider boxCollider;
				LootItem lootItem = this.CreateLootWithRigidbody(gameObject, item, (item != null) ? item.ShortName : null, false, null, out boxCollider, syncable, performPickUpValidation, makeVisibleAfterDelay);
				try
				{
					lootItem.transform.SetPositionAndRotation(position, rotation);
					lootItem.RigidBody.velocity = velocity;
					lootItem.RigidBody.angularVelocity = angularVelocity;
					lootItem.LastOwner = player;
					lootItem.CacheParameters();
					BotEventHandler.GDelegate15 onThrowItem = this.OnThrowItem;
					if (onThrowItem != null)
					{
						onThrowItem(lootItem);
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(string.Format("{0} {1} loot: {2}: {3} \n {4}", new object[]
					{
						(item != null) ? item.Name : null,
						(item != null) ? item.Id : null,
						lootItem,
						ex.Message,
						ex.StackTrace
					}));
				}
				return lootItem;
			}
			catch (Exception ex2)
			{
				Debug.LogError(string.Concat(new string[]
				{
					(item != null) ? item.Name : null,
					" ",
					(item != null) ? item.Id : null,
					" : ",
					ex2.Message,
					" \n ",
					ex2.StackTrace
				}));
			}
			return null;
		}

		// Token: 0x06007B7C RID: 31612 RVA: 0x0046811C File Offset: 0x0046631C
		public LootItem SetupItem(Item item, IPlayer player, Vector3 position, Quaternion rotation)
		{
			new TraderControllerClass(item, item.Id, item.ShortName, true, EOwnerType.Profile);
			GameObject gameObject = Singleton<PoolManagerClass>.Instance.CreateLootPrefab(item, Player.GetVisibleToCamera(player), null);
			gameObject.SetActive(true);
			BoxCollider boxCollider;
			LootItem lootItem = this.CreateLootWithRigidbody(gameObject, item, item.ShortName, false, null, out boxCollider, true, true, 0f);
			lootItem.GetComponent<Rigidbody>().isKinematic = true;
			lootItem.transform.SetPositionAndRotation(position + rotation * lootItem.Shift, rotation);
			lootItem.LastOwner = player;
			return lootItem;
		}

		// Token: 0x06007B7D RID: 31613 RVA: 0x004681A8 File Offset: 0x004663A8
		public virtual void PlantTripwire(Item item, string profileId, Vector3 fromPosition, Vector3 toPosition)
		{
			ThrowWeapItemClass throwWeapItemClass = item as ThrowWeapItemClass;
			if (throwWeapItemClass == null)
			{
				return;
			}
			TripwireSynchronizableObject tripwireSynchronizableObject = (TripwireSynchronizableObject)this.SynchronizableObjectLogicProcessor.TakeFromPool(SynchronizableObjectType.Tripwire);
			tripwireSynchronizableObject.transform.SetPositionAndRotation(fromPosition, Quaternion.identity);
			this.SynchronizableObjectLogicProcessor.InitSyncObject(tripwireSynchronizableObject, fromPosition, Vector3.forward, -1);
			tripwireSynchronizableObject.SetupGrenade(throwWeapItemClass, profileId, fromPosition, toPosition);
			this.SynchronizableObjectLogicProcessor.TripwireManager.AddTripwire(tripwireSynchronizableObject);
			Vector3 position = (fromPosition + toPosition) * 0.5f;
			Singleton<BotEventHandler>.Instance.PlantTripwire(tripwireSynchronizableObject, position);
		}

		// Token: 0x06007B7E RID: 31614 RVA: 0x001CA922 File Offset: 0x001C8B22
		public void SpawnTripwire(ISynchronizableObject tripwire)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06007B7F RID: 31615 RVA: 0x001CA929 File Offset: 0x001C8B29
		public virtual void TriggerTripwire(TripwireSynchronizableObject tripwire)
		{
			this.SynchronizableObjectLogicProcessor.TripwireManager.RemoveTripwire(tripwire);
			tripwire.TriggerTripwire();
		}

		// Token: 0x06007B80 RID: 31616 RVA: 0x001CA942 File Offset: 0x001C8B42
		public virtual void DeActivateTripwire(TripwireSynchronizableObject tripwire)
		{
			this.SynchronizableObjectLogicProcessor.TripwireManager.RemoveTripwire(tripwire);
			tripwire.DisableTripwire();
		}

		// Token: 0x06007B81 RID: 31617 RVA: 0x00468234 File Offset: 0x00466434
		public virtual void Start()
		{
			GameWorld._interactiveLootMask = LayerMask.GetMask(new string[]
			{
				"Interactive",
				"Deadbody",
				"Loot"
			});
			GameWorld.int_0 = LayerMask.GetMask(new string[]
			{
				"Interactive",
				"Deadbody",
				"Player",
				"Loot"
			});
			GameWorld.int_1 = LayerMask.GetMask(new string[]
			{
				"Player"
			});
			GameWorld.int_2 = LayerMask.GetMask(new string[]
			{
				"HighPolyCollider",
				"TransparentCollider"
			});
		}

		// Token: 0x06007B82 RID: 31618 RVA: 0x004682D4 File Offset: 0x004664D4
		public virtual void ShotDelegate(EftBulletClass shotResult)
		{
			if (!shotResult.IsFlyingOutOfTime && !shotResult.AvoidAdditionalDamage)
			{
				DamageInfoStruct damageInfo = new DamageInfoStruct(EDamageType.Bullet, shotResult);
				ShotIdStruct shotID = new ShotIdStruct(shotResult.Ammo.Id, shotResult.FragmentIndex);
				ShotInfoClass playerHitInfo = shotResult.HittedBallisticCollider.ApplyHit(damageInfo, shotID);
				shotResult.AddClientHitPosition(playerHitInfo);
				ExplosiveItemComponentClass itemComponent = shotResult.Ammo.GetItemComponent<ExplosiveItemComponentClass>();
				if (itemComponent != null && shotResult.TimeSinceShot >= itemComponent.Template.FuzeArmTimeSec)
				{
					string explosionType = itemComponent.Template.ExplosionType;
					if (!string.IsNullOrEmpty(explosionType) && shotResult.IsFirstHit)
					{
						Singleton<Effects>.Instance.EmitGrenade(explosionType, shotResult.HitPoint, shotResult.HitNormal, (float)(shotResult.IsForwardHit ? 1 : 0));
					}
					Grenade.Explosion(null, itemComponent, shotResult.HitPoint, shotResult.Player.iPlayer.ProfileId, this.SharedBallisticsCalculator, shotResult.Weapon, shotResult.HitNormal * 0.08f, false);
				}
			}
		}

		// Token: 0x06007B83 RID: 31619 RVA: 0x001CA95B File Offset: 0x001C8B5B
		public virtual void NetworkWorldOnGrenadeHit(Vector3 pos)
		{
		}

		// Token: 0x06007B84 RID: 31620 RVA: 0x001CA95D File Offset: 0x001C8B5D
		public virtual ShotInfoClass HackShot(DamageInfoStruct damageInfo)
		{
			if (null == damageInfo.HittedBallisticCollider)
			{
				damageInfo.HittedBallisticCollider = this.ballisticCollider_0;
			}
			return damageInfo.HittedBallisticCollider.ApplyHit(damageInfo, ShotIdStruct.EMPTY_SHOT_ID);
		}

		// Token: 0x06007B85 RID: 31621 RVA: 0x004683D4 File Offset: 0x004665D4
		public void Update()
		{
			this.gclass824_0.RecordDeltaTime();
			if (CameraClass.Instance.Camera == null)
			{
				return;
			}
			for (int i = this.list_0.Count - 1; i >= 0; i--)
			{
				AmmoPoolObject ammoPoolObject = this.list_0[i];
				if (ammoPoolObject.ShouldBeDestroyed)
				{
					this.list_0.RemoveAt(i);
					AssetPoolObject.ReturnToPool(ammoPoolObject.gameObject, true);
				}
			}
		}

		// Token: 0x06007B86 RID: 31622 RVA: 0x001CA98B File Offset: 0x001C8B8B
		public void DoWorldTick(float dt)
		{
			this.BeforeWorldTick(dt);
			this.BeforePlayerTick(dt);
			this.PlayerTick(dt);
			this.BallisticsTick(dt);
			this.AfterPlayerTick(dt);
			this.OtherElseWorldTick(dt);
			this.AfterWorldTick(dt);
		}

		// Token: 0x06007B87 RID: 31623 RVA: 0x001CA9BE File Offset: 0x001C8BBE
		public void DoOtherWorldTick(float dt)
		{
			this.method_10(new Action<Player>(GameWorld.smethod_1));
		}

		// Token: 0x06007B88 RID: 31624 RVA: 0x001CA9D2 File Offset: 0x001C8BD2
		public virtual void BeforeWorldTick(float dt)
		{
			Action<float> action = this.action_3;
			if (action == null)
			{
				return;
			}
			action(dt);
		}

		// Token: 0x06007B89 RID: 31625 RVA: 0x001CA9E5 File Offset: 0x001C8BE5
		public virtual void BallisticsTick(float dt)
		{
			ISharedBallisticsCalculator sharedBallisticsCalculator = this.SharedBallisticsCalculator;
			if (sharedBallisticsCalculator == null)
			{
				return;
			}
			sharedBallisticsCalculator.ManualUpdate(dt);
		}

		// Token: 0x06007B8A RID: 31626 RVA: 0x001CA9F8 File Offset: 0x001C8BF8
		public virtual void BeforePlayerTick(float dt)
		{
		}

		// Token: 0x06007B8B RID: 31627 RVA: 0x001CA9FA File Offset: 0x001C8BFA
		public virtual void PlayerTick(float dt)
		{
			this.method_10(new Action<Player>(GameWorld.smethod_2));
		}

		// Token: 0x06007B8C RID: 31628 RVA: 0x001CAA0E File Offset: 0x001C8C0E
		public virtual void AfterPlayerTick(float dt)
		{
			this.method_10(new Action<Player>(GameWorld.smethod_3));
		}

		// Token: 0x06007B8D RID: 31629 RVA: 0x001CAA22 File Offset: 0x001C8C22
		public virtual void OtherElseWorldTick(float dt)
		{
			this.SpeakerManager.ManualUpdate(dt);
		}

		// Token: 0x06007B8E RID: 31630 RVA: 0x001CAA30 File Offset: 0x001C8C30
		public virtual void AfterWorldTick(float dt)
		{
		}

		// Token: 0x06007B8F RID: 31631 RVA: 0x001CAA32 File Offset: 0x001C8C32
		public virtual void LateUpdateWorld(float dt)
		{
			Action<float> action = this.action_4;
			if (action == null)
			{
				return;
			}
			action(dt);
		}

		// Token: 0x06007B90 RID: 31632 RVA: 0x00468444 File Offset: 0x00466644
		public void method_10(Action<Player> operation)
		{
			for (int i = this.AllAlivePlayersList.Count - 1; i >= 0; i--)
			{
				try
				{
					operation(this.AllAlivePlayersList[i]);
				}
				catch (Exception ex)
				{
					Debug.LogErrorFormat("[{0}] tick operation exception: {1}", new object[]
					{
						this.AllAlivePlayersList[i].FullIdInfo,
						ex
					});
				}
			}
		}

		// Token: 0x06007B91 RID: 31633 RVA: 0x001CAA45 File Offset: 0x001C8C45
		public virtual void OnDestroy()
		{
		}

		// Token: 0x06007B92 RID: 31634 RVA: 0x004684BC File Offset: 0x004666BC
		public virtual void Dispose()
		{
			using (CounterCreatorAbstractClass.StartWithToken("loot.Kill"))
			{
				for (int i = this.LootList.Count - 1; i >= 0; i--)
				{
					try
					{
						IKillableLootItem killableLootItem = this.LootList[i];
						if ((UnityEngine.Object)killableLootItem != null)
						{
							killableLootItem.Kill();
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
					}
				}
			}
			foreach (AmmoPoolObject ammoPoolObject in this.list_0)
			{
				AssetPoolObject.ReturnToPool(ammoPoolObject.gameObject, true);
			}
			this.list_0.Clear();
			this.LootList.Clear();
			this.LootItems.Clear();
			if (this.bool_0)
			{
				using (CounterCreatorAbstractClass.StartWithToken("ClearPools"))
				{
					if (this.ObjectsFactory != null)
					{
						this.ObjectsFactory.UnloadTemporaryPools(true);
						this.ObjectsFactory.UnloadBundles();
					}
				}
			}
			if (this.gclass1661_0 != null)
			{
				this.gclass1661_0.Release();
				this.gclass1661_0 = null;
			}
			ISharedBallisticsCalculator clientBallisticCalculator = this.ClientBallisticCalculator;
			if (clientBallisticCalculator != null)
			{
				clientBallisticCalculator.ClearShots();
			}
			ISharedBallisticsCalculator sharedBallisticsCalculator = this.SharedBallisticsCalculator;
			if (sharedBallisticsCalculator != null)
			{
				sharedBallisticsCalculator.ClearShots();
			}
			ClientShellingControllerClass clientShellingController = this.ClientShellingController;
			if (clientShellingController != null)
			{
				clientShellingController.Dispose();
			}
			ServerShellingControllerClass serverShellingController = this.ServerShellingController;
			if (serverShellingController != null)
			{
				serverShellingController.Dispose();
			}
			ClientBroadcastSyncControllerClass clientBroadcastSyncController = this.ClientBroadcastSyncController;
			if (clientBroadcastSyncController != null)
			{
				clientBroadcastSyncController.Dispose();
			}
			this.CompositeDisposable.Dispose();
			this.ExfiltrationController.Dispose();
			TransitControllerAbstractClass transitController = this.TransitController;
			if (transitController != null)
			{
				transitController.Dispose();
			}
			RunddansControllerAbstractClass runddansController = this.RunddansController;
			if (runddansController != null)
			{
				runddansController.Dispose();
			}
			this.BufferZoneController.Dispose();
			HalloweenEventControllerClass halloweenEventController = this.HalloweenEventController;
			if (halloweenEventController != null)
			{
				halloweenEventController.Dispose();
			}
			GInterface29 ginterface = this.GInterface29_0;
			if (ginterface != null)
			{
				ginterface.Dispose();
			}
			this.GInterface29_0 = null;
			BTRControllerClass btrController = this.BtrController;
			if (btrController != null)
			{
				btrController.Dispose();
			}
			GClass3592 triggersEmitter = this.TriggersEmitter;
			if (triggersEmitter != null)
			{
				triggersEmitter.Dispose();
			}
			GClass3670.Instance.Dispose();
			this.world_0 = null;
			Action action = GameWorld.action_0;
			if (action != null)
			{
				action();
			}
			GameWorld.action_0 = null;
			this.method_11();
		}

		// Token: 0x06007B93 RID: 31635 RVA: 0x00468724 File Offset: 0x00466924
		public void method_11()
		{
			foreach (KeyValuePair<string, IPlayerOwner> keyValuePair in this.AllPlayerBridgesEverExisted)
			{
				IPlayerOwner value = keyValuePair.Value;
				if (value != null)
				{
					value.Dispose();
				}
			}
			this.allAlivePlayersByID.Clear();
			this.AllAlivePlayersList.Clear();
			this.AllAlivePlayerBridges.Clear();
			this.AllAlivePlayerBridgesByCollider.Clear();
			this.AllPlayerBridgesEverExisted.Clear();
			this.allObservedPlayersByID.Clear();
		}

		// Token: 0x06007B94 RID: 31636 RVA: 0x004687C8 File Offset: 0x004669C8
		public static bool InteractionSense(Vector3 origin, Vector3 direction, float radius, float distance)
		{
			RaycastHit raycastHit;
			bool flag = Physics.SphereCast(origin, radius, direction, out raycastHit, distance, GameWorld._interactiveLootMask);
			LootItem lootItem = null;
			Switch x = null;
			if (flag)
			{
				lootItem = raycastHit.collider.gameObject.GetComponentInParent<LootItem>();
				if (lootItem == null)
				{
					Switch component = raycastHit.collider.gameObject.GetComponent<Switch>();
					if (component != null && component.Operatable && component.DoorState == EDoorState.Shut)
					{
						x = component;
					}
				}
			}
			if (lootItem != null && !(lootItem is Corpse))
			{
				Weapon weapon = lootItem.Item as Weapon;
				if ((weapon == null || !weapon.IsOneOff || weapon.Repairable.Durability != 0f) && lootItem.enabled)
				{
					return true;
				}
			}
			return x != null;
		}

		// Token: 0x06007B95 RID: 31637 RVA: 0x00468884 File Offset: 0x00466A84
		[CanBeNull]
		public static GameObject FindInteractable(Ray ray, out RaycastHit hit)
		{
			GameObject gameObject = EFTPhysicsClass.Raycast(ray, out hit, Mathf.Max(EFTHardSettings.Instance.LOOT_RAYCAST_DISTANCE, EFTHardSettings.Instance.PLAYER_RAYCAST_DISTANCE + EFTHardSettings.Instance.BEHIND_CAST), GameWorld.int_0) ? hit.collider.gameObject : null;
			if (gameObject && !Physics.Linecast(ray.origin, hit.point, GameWorld.int_2))
			{
				return gameObject;
			}
			return null;
		}

		// Token: 0x06007B96 RID: 31638 RVA: 0x001CAA47 File Offset: 0x001C8C47
		public WorldInteractiveObject FindDoor(string doorId)
		{
			return this.World_0.FindDoor(doorId);
		}

		// Token: 0x06007B97 RID: 31639 RVA: 0x001CAA55 File Offset: 0x001C8C55
		public IEnumerable<WorldInteractiveObject> WorldInteractiveObjects()
		{
			return this.World_0.WorldInteractiveObjects();
		}

		// Token: 0x06007B98 RID: 31640 RVA: 0x001CAA62 File Offset: 0x001C8C62
		public bool TryGetLampController(string id, out LampController lampController)
		{
			return this.dictionary_1.TryGetValue(id, out lampController);
		}

		// Token: 0x06007B99 RID: 31641 RVA: 0x001CAA71 File Offset: 0x001C8C71
		public bool TryGetControlledLampGroup(ulong id, out ControlledLampGroup controlledLampGroup)
		{
			return this.dictionary_2.TryGetValue(id, out controlledLampGroup);
		}

		// Token: 0x06007B9A RID: 31642 RVA: 0x004688F8 File Offset: 0x00466AF8
		public StationaryWeapon FindStationaryWeapon(string id)
		{
			GameWorld.Class1116 @class = new GameWorld.Class1116();
			@class.id = id;
			return LocationScene.GetAllObjects<StationaryWeapon>(false).FirstOrDefault(new Func<StationaryWeapon, bool>(@class.method_0));
		}

		// Token: 0x06007B9B RID: 31643 RVA: 0x0046892C File Offset: 0x00466B2C
		public StationaryWeapon FindStationaryWeaponByItemId(string itemId)
		{
			GameWorld.Class1117 @class = new GameWorld.Class1117();
			@class.itemId = itemId;
			return LocationScene.GetAllObjects<StationaryWeapon>(false).FirstOrDefault(new Func<StationaryWeapon, bool>(@class.method_0));
		}

		// Token: 0x06007B9C RID: 31644 RVA: 0x00468960 File Offset: 0x00466B60
		public virtual void RegisterPlayer(IPlayer iPlayer)
		{
			this.RegisteredPlayers.Add(iPlayer);
			Collider collider = iPlayer.CharacterController.GetCollider();
			Player player = iPlayer as Player;
			string profileId = iPlayer.ProfileId;
			Transform transform;
			if (player != null)
			{
				if (!this.AllAlivePlayersList.Contains(player))
				{
					this.AllAlivePlayersList.Add(player);
				}
				this.allAlivePlayersByID[player.ProfileId] = player;
				this.dictionary_0[player.ProfileId] = player;
				if (iPlayer.IsYourPlayer)
				{
					this.MainPlayer = player;
				}
				if (BackendConfigAbstractClass.Config.UseSpiritPlayer)
				{
					transform = player.Spirit.GetActiveTransform();
					Collider collider2 = player.Spirit.CharacterController.GetCollider();
					this.PlayersColliders[collider2] = player;
					Collider collider3 = player.Spirit.PlayerSpiritAura.GetCollider();
					this.PlayersColliders[collider3] = player;
				}
				else
				{
					transform = player.gameObject.transform;
				}
				player.SetDeltaTimeDelegate(new Player.GDelegate66(this.method_14));
				this.AllAlivePlayerBridges[profileId] = new GClass1710(player);
			}
			else
			{
				transform = iPlayer.Transform.Original;
			}
			this.ItemOwners.Add(iPlayer.InventoryController, new GameWorld.GStruct162
			{
				Transform = transform
			});
			this.AllAlivePlayerBridgesByCollider[collider] = this.AllAlivePlayerBridges[profileId];
			this.AllPlayerBridgesEverExisted[profileId] = this.AllAlivePlayerBridges[profileId];
			this.PlayersColliders[collider] = iPlayer;
			Action<IPlayer> action = this.action_2;
			if (action == null)
			{
				return;
			}
			action(iPlayer);
		}

		// Token: 0x06007B9D RID: 31645 RVA: 0x00468AF8 File Offset: 0x00466CF8
		public virtual void UnregisterPlayer(IPlayer iPlayer)
		{
			if (!this.RegisteredPlayers.Contains(iPlayer))
			{
				return;
			}
			this.RegisteredPlayers.Remove(iPlayer);
			Collider collider = iPlayer.CharacterController.GetCollider();
			this.PlayersColliders.Remove(collider);
			this.allAlivePlayersByID.Remove(iPlayer.ProfileId);
			this.AllAlivePlayerBridges.Remove(iPlayer.ProfileId);
			this.AllAlivePlayerBridgesByCollider.Remove(collider);
			this.allObservedPlayersByID.Remove(iPlayer.ProfileId);
			Player player = iPlayer as Player;
			if (player != null)
			{
				this.AllAlivePlayersList.Remove(player);
				this.ItemOwners.Remove(player.InventoryController);
				if (BackendConfigAbstractClass.Config.UseSpiritPlayer)
				{
					Collider collider2 = player.Spirit.CharacterController.GetCollider();
					this.PlayersColliders.Remove(collider2);
					Collider collider3 = player.Spirit.PlayerSpiritAura.GetCollider();
					this.PlayersColliders.Remove(collider3);
				}
				player.SetDeltaTimeDelegate(null);
			}
		}

		// Token: 0x06007B9E RID: 31646 RVA: 0x001CAA80 File Offset: 0x001C8C80
		public virtual void RegisterPlayerCollider(Player player, Collider playerCollider)
		{
			this.PlayersColliders[playerCollider] = player;
		}

		// Token: 0x06007B9F RID: 31647 RVA: 0x001CAA8F File Offset: 0x001C8C8F
		public virtual void UnregisterPlayerCollider(Collider playerCollider)
		{
			this.PlayersColliders.Remove(playerCollider);
		}

		// Token: 0x06007BA0 RID: 31648 RVA: 0x00468BFC File Offset: 0x00466DFC
		public Task method_12(Player player)
		{
			GameWorld.Struct277 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.gameWorld_0 = this;
			@struct.player = player;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GameWorld.Struct277>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007BA1 RID: 31649 RVA: 0x00468C48 File Offset: 0x00466E48
		[CanBeNull]
		public Player GetPlayerByCollider(Collider col)
		{
			if (col == null)
			{
				return null;
			}
			IPlayer player;
			this.PlayersColliders.TryGetValue(col, out player);
			Player player2 = player as Player;
			if (player2 != null)
			{
				return player2;
			}
			return null;
		}

		// Token: 0x06007BA2 RID: 31650 RVA: 0x00468C7C File Offset: 0x00466E7C
		public GStruct156<ItemAddress> ToItemAddress(GClass1950 descriptor)
		{
			IItemOwner itemOwner;
			if (descriptor is GClass1951)
			{
				MongoID? parentId = descriptor.Container.ParentId;
				itemOwner = this.FindOwnerById((parentId != null) ? parentId.GetValueOrDefault() : null);
				if (itemOwner == null)
				{
					parentId = descriptor.Container.ParentId;
					return new GameWorld.GClass1524((parentId != null) ? parentId.GetValueOrDefault() : null);
				}
			}
			else
			{
				MongoID? parentId = descriptor.Container.ParentId;
				GStruct156<Item> gstruct = this.FindItemById((parentId != null) ? parentId.GetValueOrDefault() : null);
				if (gstruct.Failed)
				{
					return gstruct.Error;
				}
				itemOwner = gstruct.Value.Parent.GetOwnerOrNull();
				if (itemOwner == null)
				{
					return new GameWorld.GClass1534(gstruct.Value);
				}
			}
			ItemAddress value;
			GStruct156<ItemAddress> result;
			try
			{
				value = itemOwner.ToItemAddress(descriptor);
				goto IL_11A;
			}
			catch (GException16)
			{
				MongoID? parentId = descriptor.Container.ParentId;
				result = new GameWorld.GClass1525((parentId != null) ? parentId.GetValueOrDefault() : null, descriptor.Container.ContainerId);
			}
			return result;
			IL_11A:
			return value;
		}

		// Token: 0x06007BA3 RID: 31651 RVA: 0x00468DBC File Offset: 0x00466FBC
		[CanBeNull]
		public IItemOwner FindOwnerById(string ownerId)
		{
			return this.FindOwnerWithWorldData(ownerId).Key;
		}

		// Token: 0x06007BA4 RID: 31652 RVA: 0x00468DD8 File Offset: 0x00466FD8
		public KeyValuePair<IItemOwner, GameWorld.GStruct162> FindOwnerWithWorldData(string ownerId)
		{
			GameWorld.Class1118 @class = new GameWorld.Class1118();
			@class.ownerId = ownerId;
			return this.ItemOwners.FirstOrDefault(new Func<KeyValuePair<IItemOwner, GameWorld.GStruct162>, bool>(@class.method_0));
		}

		// Token: 0x06007BA5 RID: 31653 RVA: 0x00468E0C File Offset: 0x0046700C
		public GStruct156<Item> FindItemById(string itemId)
		{
			return this.FindItemWithWorldData(itemId).Cast<Item>(new Func<ValueTuple<Item, GameWorld.GStruct162>, Item>(GameWorld.Class1111.class1111_0.method_6));
		}

		// Token: 0x06007BA6 RID: 31654 RVA: 0x00468E48 File Offset: 0x00467048
		[return: TupleElementNames(new string[]
		{
			"item",
			"data"
		})]
		public GStruct156<ValueTuple<Item, GameWorld.GStruct162>> FindItemWithWorldData(string itemId)
		{
			using (GClass4062.BeginSampleWithToken("GameWorld.FindItemById", "FindItemWithWorldData"))
			{
				foreach (KeyValuePair<IItemOwner, GameWorld.GStruct162> keyValuePair in this.ItemOwners)
				{
					IItemOwner itemOwner;
					GameWorld.GStruct162 gstruct2;
					keyValuePair.Deconstruct(out itemOwner, out gstruct2);
					IItemOwner itemOwner2 = itemOwner;
					GameWorld.GStruct162 gstruct3 = gstruct2;
					Item item = null;
					try
					{
						if (itemOwner2.TryFindItem(itemId, out item))
						{
							goto IL_5D;
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						goto IL_5D;
					}
					continue;
					IL_5D:
					GameWorld.GStruct162 item2 = gstruct3;
					item2.ItemOwner = itemOwner2;
					return new ValueTuple<Item, GameWorld.GStruct162>(item, item2);
				}
			}
			return new GameWorld.GClass1526(itemId);
		}

		// Token: 0x06007BA7 RID: 31655 RVA: 0x00468F24 File Offset: 0x00467124
		public int CulledPlayersCount()
		{
			int num = 0;
			foreach (IPlayer player in this.RegisteredPlayers)
			{
				ObservedPlayerView observedPlayerView = player as ObservedPlayerView;
				if (observedPlayerView == null)
				{
					Player player2 = player as Player;
					if (player2 != null)
					{
						num += (player2.IsVisible ? 1 : 0);
					}
				}
				else
				{
					num += (observedPlayerView.IsVisible ? 1 : 0);
				}
			}
			return num;
		}

		// Token: 0x06007BA8 RID: 31656 RVA: 0x00468FAC File Offset: 0x004671AC
		public int TotalPlayersCountToCull()
		{
			int num = 0;
			using (List<IPlayer>.Enumerator enumerator = this.RegisteredPlayers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.IsYourPlayer)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x06007BA9 RID: 31657 RVA: 0x001CAA9E File Offset: 0x001C8C9E
		public virtual ulong TotalOutgoingBytes
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x06007BAA RID: 31658 RVA: 0x001CAAA9 File Offset: 0x001C8CA9
		public virtual ulong TotalIngoingBytes
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x06007BAB RID: 31659 RVA: 0x00469008 File Offset: 0x00467208
		public void OnSmokeGrenadesDeserialized(List<SmokeGrenadeDataPacketStruct> netGrenadeData)
		{
			foreach (SmokeGrenadeDataPacketStruct smokeGrenadeDataPacketStruct in netGrenadeData)
			{
				SmokeGrenade grenade = this.grenadeFactoryClass.CreateStillSmokeGrenade(smokeGrenadeDataPacketStruct.Id, smokeGrenadeDataPacketStruct.Template, smokeGrenadeDataPacketStruct.Position, smokeGrenadeDataPacketStruct.Orientation, (float)smokeGrenadeDataPacketStruct.Time, (smokeGrenadeDataPacketStruct.PlatformId > -1) ? this.Platforms[(int)smokeGrenadeDataPacketStruct.PlatformId] : null);
				this.RegisterGrenade(grenade);
			}
		}

		// Token: 0x06007BAC RID: 31660 RVA: 0x001CAAB4 File Offset: 0x001C8CB4
		public void method_13(WorldInteractiveObject door, EDoorState stateBefore, EDoorState stateAfter)
		{
			if (stateAfter != EDoorState.Interacting)
			{
				if (stateAfter != EDoorState.Breaching)
				{
					this.list_3.Remove(door);
					return;
				}
			}
			this.list_3.Add(door);
		}

		// Token: 0x06007BAD RID: 31661 RVA: 0x0046909C File Offset: 0x0046729C
		public int CanPlayerSeepThrough(Collider collider)
		{
			if (collider.gameObject.layer == LayerMaskClass.PlayerLayer)
			{
				using (List<IPlayer>.Enumerator enumerator = this.RegisteredPlayers.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.CharacterController.GetCollider() == collider)
						{
							return 0;
						}
					}
					return -1;
				}
				int result;
				return result;
			}
			if (collider.gameObject.layer == LayerMaskClass.DoorLayer)
			{
				for (int i = 0; i < this.list_3.Count; i++)
				{
					if (this.list_3[i].Collider == collider)
					{
						return 1;
					}
				}
			}
			return -1;
		}

		// Token: 0x06007BAE RID: 31662 RVA: 0x00469158 File Offset: 0x00467358
		public void RegisterBorderZones()
		{
			this.BorderZones = LocationScene.GetAllObjects<BorderZone>(false).ToArray<BorderZone>();
			for (int i = 0; i < this.BorderZones.Length; i++)
			{
				this.BorderZones[i].Id = i;
			}
			this.World_0.SubscribeToBorderZones(this.BorderZones);
		}

		// Token: 0x06007BAF RID: 31663 RVA: 0x001CAADB File Offset: 0x001C8CDB
		public void RegisterRestrictableZones()
		{
			this.baseRestrictableZone_0 = LocationScene.GetAllObjects<BaseRestrictableZone>(false).ToArray<BaseRestrictableZone>();
		}

		// Token: 0x06007BB0 RID: 31664 RVA: 0x001CAAEE File Offset: 0x001C8CEE
		public virtual void OnGameStarted()
		{
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x06007BB1 RID: 31665 RVA: 0x004691A8 File Offset: 0x004673A8
		public GameWorld()
		{
		}

		// Token: 0x06007BB2 RID: 31666 RVA: 0x001CAB00 File Offset: 0x001C8D00
		[CompilerGenerated]
		public static void smethod_1(Player player)
		{
			if (player.UpdateQueue == EUpdateQueue.Update)
			{
				player.FixedUpdateTick();
				return;
			}
			if (player.UpdateQueue == EUpdateQueue.FixedUpdate)
			{
				player.UpdateTick();
			}
		}

		// Token: 0x06007BB3 RID: 31667 RVA: 0x001CAB20 File Offset: 0x001C8D20
		[CompilerGenerated]
		public static void smethod_2(Player player)
		{
			if (player.UpdateQueue == EUpdateQueue.Update)
			{
				player.UpdateTick();
				return;
			}
			if (player.UpdateQueue == EUpdateQueue.FixedUpdate)
			{
				player.FixedUpdateTick();
			}
		}

		// Token: 0x06007BB4 RID: 31668 RVA: 0x001CAB40 File Offset: 0x001C8D40
		[CompilerGenerated]
		public static void smethod_3(Player player)
		{
			player.AfterMainTick();
		}

		// Token: 0x06007BB5 RID: 31669 RVA: 0x001CAB48 File Offset: 0x001C8D48
		[CompilerGenerated]
		public float method_14()
		{
			return this.DeltaTime;
		}

		// Token: 0x040067D4 RID: 26580
		[CompilerGenerated]
		private static Action action_0;

		// Token: 0x040067D5 RID: 26581
		[CompilerGenerated]
		private TransitControllerAbstractClass transitControllerAbstractClass;

		// Token: 0x040067D6 RID: 26582
		[CompilerGenerated]
		private RunddansControllerAbstractClass runddansControllerAbstractClass;

		// Token: 0x040067D7 RID: 26583
		[CompilerGenerated]
		private ExfiltrationControllerClass exfiltrationControllerClass;

		// Token: 0x040067D8 RID: 26584
		[CompilerGenerated]
		private BufferZoneControllerClass bufferZoneControllerClass;

		// Token: 0x040067D9 RID: 26585
		[CompilerGenerated]
		private HalloweenEventControllerClass halloweenEventControllerClass;

		// Token: 0x040067DA RID: 26586
		[CompilerGenerated]
		private GInterface29 ginterface29_0;

		// Token: 0x040067DB RID: 26587
		[CompilerGenerated]
		private BTRControllerClass bTRControllerClass;

		// Token: 0x040067DC RID: 26588
		[CompilerGenerated]
		private TriggersModule triggersModule_0;

		// Token: 0x040067DD RID: 26589
		[CompilerGenerated]
		private GClass3592 gclass3592_0;

		// Token: 0x040067DE RID: 26590
		[CompilerGenerated]
		private GClass702 gclass702_0;

		// Token: 0x040067DF RID: 26591
		public readonly GClass2272 TraderServicesHandler = new GClass2272();

		// Token: 0x040067E0 RID: 26592
		[CompilerGenerated]
		private ServerShellingControllerClass serverShellingControllerClass;

		// Token: 0x040067E1 RID: 26593
		[CompilerGenerated]
		private ClientShellingControllerClass clientShellingControllerClass;

		// Token: 0x040067E2 RID: 26594
		[CompilerGenerated]
		private ClientBroadcastSyncControllerClass clientBroadcastSyncControllerClass;

		// Token: 0x040067E3 RID: 26595
		[CompilerGenerated]
		private string string_0;

		// Token: 0x040067E4 RID: 26596
		public GameDateTime GameDateTime;

		// Token: 0x040067E5 RID: 26597
		public GameWorldUnityTickListener UnityTickListener;

		// Token: 0x040067E6 RID: 26598
		public bool SpeedLimitsEnabled;

		// Token: 0x040067E7 RID: 26599
		public GClass2175.Config SpeedLimits = GClass2175.DefaultSpeedLimits;

		// Token: 0x040067E8 RID: 26600
		public MongoID? CurrentProfileId;

		// Token: 0x040067E9 RID: 26601
		[CompilerGenerated]
		private Action action_1;

		// Token: 0x040067EA RID: 26602
		[CompilerGenerated]
		private Action<IPlayer> action_2;

		// Token: 0x040067EB RID: 26603
		[CompilerGenerated]
		private Action<float> action_3;

		// Token: 0x040067EC RID: 26604
		[CompilerGenerated]
		private Action<float> action_4;

		// Token: 0x040067ED RID: 26605
		private readonly GClass824 gclass824_0 = new GClass824();

		// Token: 0x040067EE RID: 26606
		public AudioSourceCulling AudioSourceCulling;

		// Token: 0x040067EF RID: 26607
		public GClass835<GClass3735> TrajectoryCalculatorPool = new GClass835<GClass3735>(40, new Func<GClass3735>(GameWorld.Class1111.class1111_0.method_7), new Action<GClass3735>(GameWorld.Class1111.class1111_0.method_8), null);

		// Token: 0x040067F0 RID: 26608
		[CompilerGenerated]
		private ISharedBallisticsCalculator iSharedBallisticsCalculator;

		// Token: 0x040067F1 RID: 26609
		private BallisticsCalculator ballisticsCalculator_0;

		// Token: 0x040067F2 RID: 26610
		public readonly List<IKillableLootItem> LootList = new List<IKillableLootItem>(1000);

		// Token: 0x040067F3 RID: 26611
		public readonly Dictionary<IItemOwner, GameWorld.GStruct162> ItemOwners = new Dictionary<IItemOwner, GameWorld.GStruct162>(100);

		// Token: 0x040067F4 RID: 26612
		public readonly GClass818<int, LootItem> LootItems = new GClass818<int, LootItem>(1000);

		// Token: 0x040067F5 RID: 26613
		public readonly Dictionary<int, ObservedCorpse> ObservedPlayersCorpses = new Dictionary<int, ObservedCorpse>(60);

		// Token: 0x040067F6 RID: 26614
		public readonly List<LootItemPositionClass> AllLoot = new List<LootItemPositionClass>();

		// Token: 0x040067F7 RID: 26615
		public readonly List<IPlayer> RegisteredPlayers = new List<IPlayer>(40);

		// Token: 0x040067F8 RID: 26616
		private readonly Dictionary<string, Player> dictionary_0 = new Dictionary<string, Player>();

		// Token: 0x040067F9 RID: 26617
		private readonly Dictionary<string, LampController> dictionary_1 = new Dictionary<string, LampController>();

		// Token: 0x040067FA RID: 26618
		private readonly Dictionary<ulong, ControlledLampGroup> dictionary_2 = new Dictionary<ulong, ControlledLampGroup>();

		// Token: 0x040067FB RID: 26619
		public readonly Dictionary<string, Player> allAlivePlayersByID = new Dictionary<string, Player>();

		// Token: 0x040067FC RID: 26620
		public readonly List<Player> AllAlivePlayersList = new List<Player>();

		// Token: 0x040067FD RID: 26621
		protected readonly Dictionary<string, IPlayerOwner> AllAlivePlayerBridges = new Dictionary<string, IPlayerOwner>();

		// Token: 0x040067FE RID: 26622
		protected readonly Dictionary<Collider, IPlayerOwner> AllAlivePlayerBridgesByCollider = new Dictionary<Collider, IPlayerOwner>();

		// Token: 0x040067FF RID: 26623
		protected readonly Dictionary<string, IPlayerOwner> AllPlayerBridgesEverExisted = new Dictionary<string, IPlayerOwner>();

		// Token: 0x04006800 RID: 26624
		public Dictionary<string, ObservedPlayerView> allObservedPlayersByID = new Dictionary<string, ObservedPlayerView>();

		// Token: 0x04006801 RID: 26625
		public MovingPlatform.GClass3596[] PlatformAdapters = Array.Empty<MovingPlatform.GClass3596>();

		// Token: 0x04006802 RID: 26626
		public BorderZone[] BorderZones;

		// Token: 0x04006803 RID: 26627
		private MovingPlatform[] movingPlatform_0;

		// Token: 0x04006804 RID: 26628
		public Player MainPlayer;

		// Token: 0x04006805 RID: 26629
		protected readonly CompositeDisposableClass CompositeDisposable = new CompositeDisposableClass();

		// Token: 0x04006806 RID: 26630
		[CompilerGenerated]
		private readonly Dictionary<Collider, IPlayer> dictionary_3;

		// Token: 0x04006807 RID: 26631
		private readonly List<AmmoPoolObject> list_0 = new List<AmmoPoolObject>(100);

		// Token: 0x04006808 RID: 26632
		private readonly List<LootItemPositionClass> list_1 = new List<LootItemPositionClass>();

		// Token: 0x04006809 RID: 26633
		protected static int _interactiveLootMask;

		// Token: 0x0400680A RID: 26634
		private static int int_0;

		// Token: 0x0400680B RID: 26635
		private static int int_1;

		// Token: 0x0400680C RID: 26636
		private static int int_2;

		// Token: 0x0400680D RID: 26637
		public SpeakerManager SpeakerManager;

		// Token: 0x0400680E RID: 26638
		private static int int_3;

		// Token: 0x0400680F RID: 26639
		private EUpdateQueue eupdateQueue_0;

		// Token: 0x04006810 RID: 26640
		[CompilerGenerated]
		private SyncObjectProcessorClass syncObjectProcessorClass;

		// Token: 0x04006811 RID: 26641
		public GClass705 MineManager;

		// Token: 0x04006812 RID: 26642
		[CompilerGenerated]
		private Action<IKillableLootItem> action_5;

		// Token: 0x04006813 RID: 26643
		protected readonly Dictionary<int, Turnable> Turnables = new Dictionary<int, Turnable>(512);

		// Token: 0x04006814 RID: 26644
		public readonly GClass818<int, WindowBreaker> Windows = new GClass818<int, WindowBreaker>(512);

		// Token: 0x04006815 RID: 26645
		public readonly GClass818<int, Throwable> Grenades = new GClass818<int, Throwable>(0);

		// Token: 0x04006816 RID: 26646
		public List<GrenadeDataPacketStruct> GrenadesCriticalStates = new List<GrenadeDataPacketStruct>();

		// Token: 0x04006817 RID: 26647
		public List<ArtilleryPacketStruct> ArtilleryProjectilesStates = new List<ArtilleryPacketStruct>();

		// Token: 0x04006818 RID: 26648
		private GrenadeFactoryClass grenadeFactoryClass;

		// Token: 0x04006819 RID: 26649
		private bool bool_0;

		// Token: 0x0400681A RID: 26650
		private DependencyGraphClass<IEasyBundle>.GClass1661 gclass1661_0;

		// Token: 0x0400681B RID: 26651
		public BotEventHandler.GDelegate15 OnThrowItem;

		// Token: 0x0400681C RID: 26652
		public BotEventHandler.GDelegate16 OnTakeItem;

		// Token: 0x0400681D RID: 26653
		private readonly List<GameObject> list_2 = new List<GameObject>(100);

		// Token: 0x0400681E RID: 26654
		private BaseRestrictableZone[] baseRestrictableZone_0;

		// Token: 0x0400681F RID: 26655
		protected EffectsCommutator _effectsCommutator;

		// Token: 0x04006820 RID: 26656
		private BallisticCollider ballisticCollider_0;

		// Token: 0x04006821 RID: 26657
		internal World world_0;

		// Token: 0x04006822 RID: 26658
		private World world_1;

		// Token: 0x04006823 RID: 26659
		protected PoolManagerClass ObjectsFactory;

		// Token: 0x04006824 RID: 26660
		private List<WorldInteractiveObject> list_3 = new List<WorldInteractiveObject>();

		// Token: 0x020028A0 RID: 10400
		public struct GStruct162
		{
			// Token: 0x0400E92F RID: 59695
			public Transform Transform;

			// Token: 0x0400E930 RID: 59696
			public bool DoNotPerformPickUpValidation;

			// Token: 0x0400E931 RID: 59697
			public IItemOwner ItemOwner;
		}

		// Token: 0x020028A1 RID: 10401
		public class GClass1524 : Error
		{
			// Token: 0x060120C0 RID: 73920 RVA: 0x0023C2D2 File Offset: 0x0023A4D2
			public GClass1524(string itemOwnerId)
			{
				this.ItemOwnerId = itemOwnerId;
			}

			// Token: 0x060120C1 RID: 73921 RVA: 0x0023C2E1 File Offset: 0x0023A4E1
			public override string ToString()
			{
				return "Could not find item owner with id: " + this.ItemOwnerId;
			}

			// Token: 0x0400E932 RID: 59698
			public readonly string ItemOwnerId;
		}

		// Token: 0x020028A2 RID: 10402
		public class GClass1525 : Error
		{
			// Token: 0x060120C2 RID: 73922 RVA: 0x0023C2F3 File Offset: 0x0023A4F3
			public GClass1525(string parentId, string containerId)
			{
				this.String_0 = parentId;
				this.String_1 = containerId;
			}

			// Token: 0x060120C3 RID: 73923 RVA: 0x0023C309 File Offset: 0x0023A509
			public override string ToString()
			{
				return "Could not find item address with id. ParentId: " + this.String_0 + ", ContainerId: " + this.String_1;
			}

			// Token: 0x0400E933 RID: 59699
			[NonSerialized]
			public string String_0;

			// Token: 0x0400E934 RID: 59700
			[NonSerialized]
			public string String_1;
		}

		// Token: 0x020028A3 RID: 10403
		public class GClass1526 : Error
		{
			// Token: 0x060120C4 RID: 73924 RVA: 0x0023C326 File Offset: 0x0023A526
			public GClass1526(string itemId)
			{
				this.ItemId = itemId;
			}

			// Token: 0x060120C5 RID: 73925 RVA: 0x0023C335 File Offset: 0x0023A535
			public override string ToString()
			{
				return "Could not find item with id: " + this.ItemId;
			}

			// Token: 0x0400E935 RID: 59701
			public readonly string ItemId;
		}

		// Token: 0x020028A4 RID: 10404
		public class GClass1527 : Error
		{
			// Token: 0x060120C6 RID: 73926 RVA: 0x0023C347 File Offset: 0x0023A547
			public GClass1527(Item item, Vector3 playerPosition, Vector3 itemPosition)
			{
				this.Item = item;
				this.PlayerPosition = playerPosition;
				this.ItemPosition = itemPosition;
			}

			// Token: 0x060120C7 RID: 73927 RVA: 0x0023C364 File Offset: 0x0023A564
			public override string ToString()
			{
				return string.Format("{0} at {1} is too far away from {2}", this.Item, this.ItemPosition, this.PlayerPosition);
			}

			// Token: 0x0400E936 RID: 59702
			public readonly Item Item;

			// Token: 0x0400E937 RID: 59703
			public readonly Vector3 PlayerPosition;

			// Token: 0x0400E938 RID: 59704
			public readonly Vector3 ItemPosition;
		}

		// Token: 0x020028A5 RID: 10405
		public class GClass1528 : Error
		{
			// Token: 0x060120C8 RID: 73928 RVA: 0x0023C38C File Offset: 0x0023A58C
			public GClass1528(Player currentPlayer, Item item, [CanBeNull] Player fromPlayer, [CanBeNull] Player toPlayer)
			{
				this.Item = item;
				this.CurrentPlayer = currentPlayer;
				this.FromPlayer = fromPlayer;
				this.ToPlayer = toPlayer;
				this.KnownDirection = true;
			}

			// Token: 0x060120C9 RID: 73929 RVA: 0x0023C3B8 File Offset: 0x0023A5B8
			public GClass1528(Player currentPlayer, Player anotherPlayer, Item item)
			{
				this.Item = item;
				this.CurrentPlayer = currentPlayer;
				this.ToPlayer = anotherPlayer;
				this.KnownDirection = false;
			}

			// Token: 0x060120CA RID: 73930 RVA: 0x0067AC6C File Offset: 0x00678E6C
			public override string ToString()
			{
				if (!this.KnownDirection)
				{
					return string.Format("Player {0} attempts to manipulate with {1} in {2} inventory.", this.CurrentPlayer.FullIdInfo, this.Item, this.method_0(this.ToPlayer));
				}
				return string.Format("Player {0} transfers {1} from {2} to {3}.", new object[]
				{
					this.CurrentPlayer.FullIdInfo,
					this.Item,
					this.method_0(this.FromPlayer),
					this.method_0(this.ToPlayer)
				});
			}

			// Token: 0x060120CB RID: 73931 RVA: 0x0023C3DC File Offset: 0x0023A5DC
			[CompilerGenerated]
			public string method_0(Player player)
			{
				if (player == this.CurrentPlayer)
				{
					return "{SELF}";
				}
				if (!(player == null))
				{
					return "alive player " + player.FullIdInfo;
				}
				return "external container";
			}

			// Token: 0x0400E939 RID: 59705
			public readonly Item Item;

			// Token: 0x0400E93A RID: 59706
			public readonly Player CurrentPlayer;

			// Token: 0x0400E93B RID: 59707
			[CanBeNull]
			public readonly Player FromPlayer;

			// Token: 0x0400E93C RID: 59708
			[CanBeNull]
			public readonly Player ToPlayer;

			// Token: 0x0400E93D RID: 59709
			public readonly bool KnownDirection;
		}

		// Token: 0x020028A6 RID: 10406
		public class GClass1529 : Error
		{
			// Token: 0x060120CC RID: 73932 RVA: 0x0023C411 File Offset: 0x0023A611
			public GClass1529(Player player)
			{
				this.Player = player;
			}

			// Token: 0x060120CD RID: 73933 RVA: 0x0023C420 File Offset: 0x0023A620
			public override string ToString()
			{
				return "Player " + this.Player.FullIdInfo + " transfers his Equipment to another player.";
			}

			// Token: 0x0400E93E RID: 59710
			public readonly Player Player;
		}

		// Token: 0x020028A7 RID: 10407
		public class GClass1530 : Error
		{
			// Token: 0x060120CE RID: 73934 RVA: 0x0023C43C File Offset: 0x0023A63C
			public GClass1530(Player player)
			{
				this.Player = player;
			}

			// Token: 0x060120CF RID: 73935 RVA: 0x0023C44B File Offset: 0x0023A64B
			public override string ToString()
			{
				return "Player " + this.Player.FullIdInfo + " try to pick up OneOff break weapon.";
			}

			// Token: 0x0400E93F RID: 59711
			public readonly Player Player;
		}

		// Token: 0x020028A8 RID: 10408
		public class GClass1531 : Error
		{
			// Token: 0x060120D0 RID: 73936 RVA: 0x0023C467 File Offset: 0x0023A667
			public GClass1531(IItemOwner itemOwner, Item item, Vector3 ownerPosition, Vector3 itemPosition)
			{
				this.ItemOwner = itemOwner;
				this.Item = item;
				this.OwnerPosition = ownerPosition;
				this.ItemPosition = itemPosition;
			}

			// Token: 0x060120D1 RID: 73937 RVA: 0x0023C48C File Offset: 0x0023A68C
			public override string ToString()
			{
				return string.Format(" {0}  at {1} is too far away from {2} at {3}", new object[]
				{
					this.Item,
					this.ItemPosition,
					this.ItemOwner,
					this.OwnerPosition
				});
			}

			// Token: 0x0400E940 RID: 59712
			public readonly IItemOwner ItemOwner;

			// Token: 0x0400E941 RID: 59713
			public readonly Item Item;

			// Token: 0x0400E942 RID: 59714
			public readonly Vector3 OwnerPosition;

			// Token: 0x0400E943 RID: 59715
			public readonly Vector3 ItemPosition;
		}

		// Token: 0x020028A9 RID: 10409
		public class GClass1532 : Error
		{
			// Token: 0x060120D2 RID: 73938 RVA: 0x0023C4CC File Offset: 0x0023A6CC
			public GClass1532(IItemOwner itemOwner, Item item, Vector3 ownerPosition, Vector3 itemPosition, string colliderName)
			{
				this.ItemOwner = itemOwner;
				this.Item = item;
				this.OwnerPosition = ownerPosition;
				this.ItemPosition = itemPosition;
				this.ColliderName = colliderName;
			}

			// Token: 0x060120D3 RID: 73939 RVA: 0x0067ACF0 File Offset: 0x00678EF0
			public override string ToString()
			{
				return string.Format(" {0}  at {1} is blocked from {2} at {3} with {4}", new object[]
				{
					this.Item,
					this.ItemPosition,
					this.ItemOwner,
					this.OwnerPosition,
					this.ColliderName
				});
			}

			// Token: 0x0400E944 RID: 59716
			public readonly IItemOwner ItemOwner;

			// Token: 0x0400E945 RID: 59717
			public readonly Item Item;

			// Token: 0x0400E946 RID: 59718
			public readonly Vector3 OwnerPosition;

			// Token: 0x0400E947 RID: 59719
			public readonly Vector3 ItemPosition;

			// Token: 0x0400E948 RID: 59720
			public string ColliderName;
		}

		// Token: 0x020028AA RID: 10410
		public class GClass1533 : Error
		{
			// Token: 0x060120D4 RID: 73940 RVA: 0x0023C4F9 File Offset: 0x0023A6F9
			public GClass1533(IItemOwner itemOwner, Item item, Vector3 ownerPosition, Vector3 itemPosition)
			{
				this.ItemOwner = itemOwner;
				this.Item = item;
				this.OwnerPosition = ownerPosition;
				this.ItemPosition = itemPosition;
			}

			// Token: 0x060120D5 RID: 73941 RVA: 0x0023C51E File Offset: 0x0023A71E
			public override string ToString()
			{
				return string.Format(" {0}  at {1} cant find by {2} at {3}", new object[]
				{
					this.Item,
					this.ItemPosition,
					this.ItemOwner,
					this.OwnerPosition
				});
			}

			// Token: 0x0400E949 RID: 59721
			public readonly IItemOwner ItemOwner;

			// Token: 0x0400E94A RID: 59722
			public readonly Item Item;

			// Token: 0x0400E94B RID: 59723
			public readonly Vector3 OwnerPosition;

			// Token: 0x0400E94C RID: 59724
			public readonly Vector3 ItemPosition;
		}

		// Token: 0x020028AB RID: 10411
		public class GClass1534 : Error
		{
			// Token: 0x060120D6 RID: 73942 RVA: 0x0023C55E File Offset: 0x0023A75E
			public GClass1534(Item item)
			{
				this.Item = item;
			}

			// Token: 0x060120D7 RID: 73943 RVA: 0x0023C56D File Offset: 0x0023A76D
			public override string ToString()
			{
				string str = "Owner of ";
				Item item = this.Item;
				return str + ((item != null) ? item.ToString() : null) + " is null";
			}

			// Token: 0x0400E94D RID: 59725
			public readonly Item Item;
		}

		// Token: 0x020028AC RID: 10412
		[CompilerGenerated]
		[Serializable]
		public class Class1111
		{
			// Token: 0x060120DA RID: 73946 RVA: 0x0023C5A4 File Offset: 0x0023A7A4
			public bool method_0(IPlayer x)
			{
				return x.HealthController.IsAlive;
			}

			// Token: 0x060120DB RID: 73947 RVA: 0x0023C5B1 File Offset: 0x0023A7B1
			public ResourceKey method_1(string x)
			{
				return new ResourceKey
				{
					path = x
				};
			}

			// Token: 0x060120DC RID: 73948 RVA: 0x0023C5BF File Offset: 0x0023A7BF
			public bool method_2(GInterface30 x)
			{
				return x != null;
			}

			// Token: 0x060120DD RID: 73949 RVA: 0x0023C5C5 File Offset: 0x0023A7C5
			public string method_3(Transform x)
			{
				return x.name;
			}

			// Token: 0x060120DE RID: 73950 RVA: 0x0023C5CD File Offset: 0x0023A7CD
			public MongoID method_4(Item x)
			{
				return x.TemplateId;
			}

			// Token: 0x060120DF RID: 73951 RVA: 0x0023C5D5 File Offset: 0x0023A7D5
			public bool method_5(QuestClass quest)
			{
				return quest.QuestStatus == EQuestStatus.Started;
			}

			// Token: 0x060120E0 RID: 73952 RVA: 0x0023C5E0 File Offset: 0x0023A7E0
			public Item method_6([TupleElementNames(new string[]
			{
				"item",
				"data"
			})] ValueTuple<Item, GameWorld.GStruct162> e)
			{
				return e.Item1;
			}

			// Token: 0x060120E1 RID: 73953 RVA: 0x0023C5E8 File Offset: 0x0023A7E8
			public GClass3735 method_7()
			{
				return new GClass3735();
			}

			// Token: 0x060120E2 RID: 73954 RVA: 0x0023C5EF File Offset: 0x0023A7EF
			public void method_8(GClass3735 calculator)
			{
				calculator.ClearClass();
			}

			// Token: 0x0400E94E RID: 59726
			public static readonly GameWorld.Class1111 class1111_0 = new GameWorld.Class1111();

			// Token: 0x0400E94F RID: 59727
			public static Func<IPlayer, bool> func_0;

			// Token: 0x0400E950 RID: 59728
			public static Func<string, ResourceKey> func_1;

			// Token: 0x0400E951 RID: 59729
			public static Func<GInterface30, bool> func_2;

			// Token: 0x0400E952 RID: 59730
			public static Func<Transform, string> func_3;

			// Token: 0x0400E953 RID: 59731
			public static Func<Item, MongoID> func_4;

			// Token: 0x0400E954 RID: 59732
			public static Func<QuestClass, bool> func_5;

			// Token: 0x0400E955 RID: 59733
			[TupleElementNames(new string[]
			{
				"item",
				"data"
			})]
			public static Func<ValueTuple<Item, GameWorld.GStruct162>, Item> func_6;

			// Token: 0x0400E956 RID: 59734
			public static Func<GClass3735> func_7;

			// Token: 0x0400E957 RID: 59735
			public static Action<GClass3735> action_0;
		}

		// Token: 0x020028AD RID: 10413
		[CompilerGenerated]
		public class Class1112
		{
			// Token: 0x060120E4 RID: 73956 RVA: 0x0023C5FF File Offset: 0x0023A7FF
			public bool method_0(LootItem x)
			{
				return x.ItemId.Equals(this.id);
			}

			// Token: 0x0400E958 RID: 59736
			public string id;
		}

		// Token: 0x020028AE RID: 10414
		[CompilerGenerated]
		public class Class1113
		{
			// Token: 0x060120E6 RID: 73958 RVA: 0x0023C61A File Offset: 0x0023A81A
			public bool method_0(GInterface30 x)
			{
				return x.Id == this.lootId;
			}

			// Token: 0x0400E959 RID: 59737
			public string lootId;
		}

		// Token: 0x020028AF RID: 10415
		[CompilerGenerated]
		public class Class1114
		{
			// Token: 0x060120E8 RID: 73960 RVA: 0x0067AD44 File Offset: 0x00678F44
			public void method_0(LootableContainer container)
			{
				if (!container.GameObjectsToDestroy.IsNullOrEmpty<GameObject>())
				{
					using (List<GameObject>.Enumerator enumerator = container.GameObjectsToDestroy.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							GameObject gameObject = enumerator.Current;
							this.gameWorld_0.list_2.Add(gameObject);
							gameObject.SetActive(false);
						}
						return;
					}
				}
				Transform parent = container.transform.parent;
				this.gameWorld_0.list_2.Add(parent.gameObject);
				parent.gameObject.SetActive(false);
			}

			// Token: 0x060120E9 RID: 73961 RVA: 0x0023C635 File Offset: 0x0023A835
			public bool method_1(LootableContainer x)
			{
				return x.Id.Equals(this.id);
			}

			// Token: 0x0400E95A RID: 59738
			public GameWorld gameWorld_0;

			// Token: 0x0400E95B RID: 59739
			public string id;
		}

		// Token: 0x020028B0 RID: 10416
		[CompilerGenerated]
		public class Class1115
		{
			// Token: 0x060120EB RID: 73963 RVA: 0x0023C650 File Offset: 0x0023A850
			public bool method_0(LootItemPositionClass lootItem)
			{
				return lootItem.Id != this.staticLootSpawn.Id;
			}

			// Token: 0x0400E95C RID: 59740
			public GInterface30 staticLootSpawn;
		}

		// Token: 0x020028B1 RID: 10417
		[CompilerGenerated]
		public class Class1116
		{
			// Token: 0x060120ED RID: 73965 RVA: 0x0023C670 File Offset: 0x0023A870
			public bool method_0(StationaryWeapon x)
			{
				return x.Id == this.id;
			}

			// Token: 0x0400E95D RID: 59741
			public string id;
		}

		// Token: 0x020028B2 RID: 10418
		[CompilerGenerated]
		public class Class1117
		{
			// Token: 0x060120EF RID: 73967 RVA: 0x0023C68B File Offset: 0x0023A88B
			public bool method_0(StationaryWeapon x)
			{
				return x.Item.Id == this.itemId;
			}

			// Token: 0x0400E95E RID: 59742
			public string itemId;
		}

		// Token: 0x020028B3 RID: 10419
		[CompilerGenerated]
		public class Class1118
		{
			// Token: 0x060120F1 RID: 73969 RVA: 0x0023C6AB File Offset: 0x0023A8AB
			public bool method_0(KeyValuePair<IItemOwner, GameWorld.GStruct162> x)
			{
				return x.Key.ID == this.ownerId;
			}

			// Token: 0x0400E95F RID: 59743
			public string ownerId;
		}
	}
}
