using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.AssetsManager;
using EFT.CameraControl;
using EFT.UI;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001289 RID: 4745
	public class NarrateGame : AbstractGame
	{
		// Token: 0x170016B9 RID: 5817
		// (get) Token: 0x06009709 RID: 38665 RVA: 0x001DC526 File Offset: 0x001DA726
		// (set) Token: 0x0600970A RID: 38666 RVA: 0x001DC52E File Offset: 0x001DA72E
		public EftGamePlayerOwner PlayerOwner { get; set; }

		// Token: 0x170016BA RID: 5818
		// (get) Token: 0x0600970B RID: 38667 RVA: 0x001DC537 File Offset: 0x001DA737
		public override string LocationObjectId
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170016BB RID: 5819
		// (get) Token: 0x0600970C RID: 38668 RVA: 0x001DC53E File Offset: 0x001DA73E
		public override GameUI GameUi
		{
			get
			{
				return this.gameUI_0;
			}
		}

		// Token: 0x170016BC RID: 5820
		// (get) Token: 0x0600970D RID: 38669 RVA: 0x001DC546 File Offset: 0x001DA746
		public override string ProfileId
		{
			get
			{
				return this.profile_0.Id;
			}
		}

		// Token: 0x0600970E RID: 38670 RVA: 0x004C1700 File Offset: 0x004BF900
		public static NarrateGame Create(IInputTree inputTree, GameWorld gameWorld, GameUI gameUI, Action callback, float fixedDeltaTime, EUpdateQueue updateQueue, ISession backEndSession, MainMenuControllerClass mainMenuShowOperation)
		{
			NarrateGame.Class1649 @class = new NarrateGame.Class1649();
			@class.inputTree = inputTree;
			@class.backEndSession = backEndSession;
			@class.gameUI = gameUI;
			@class.game = AbstractGame.Create<NarrateGame>(updateQueue, null, "GAME");
			HealthControllerClass healthController = mainMenuShowOperation.HealthController;
			GClass3388 inventoryController = mainMenuShowOperation.InventoryController;
			GClass3619 dialogController = mainMenuShowOperation.DialogController;
			@class.game.gameWorld_0 = gameWorld;
			@class.game.iSession = @class.backEndSession;
			@class.game.gameUI_0 = @class.gameUI;
			@class.game.action_2 = callback;
			@class.game.profile_0 = @class.backEndSession.Profile;
			@class.game.FixedDeltaTime = fixedDeltaTime;
			if (!Singleton<BotEventHandler>.Instantiated)
			{
				Singleton<BotEventHandler>.Create(new BotEventHandler());
			}
			@class.game.func_0 = new Func<LocalPlayer, NarratePlayerOwner>(@class.method_0);
			@class.game.healthControllerClass = healthController;
			LocalQuestControllerClass localQuestControllerClass = new LocalQuestControllerClass(@class.backEndSession.Profile, inventoryController, @class.backEndSession);
			@class.game.localQuestControllerClass = localQuestControllerClass;
			@class.game.localQuestControllerClass.Init();
			@class.game.localQuestControllerClass.Run();
			LocalPlayerAchievementControllerClass localPlayerAchievementControllerClass = new LocalPlayerAchievementControllerClass(@class.backEndSession.Profile, inventoryController, localQuestControllerClass.Quests, @class.backEndSession, true);
			@class.game.localPlayerAchievementControllerClass = localPlayerAchievementControllerClass;
			@class.game.localPlayerAchievementControllerClass.Init();
			@class.game.localPlayerAchievementControllerClass.Run();
			@class.game.gclass3617_0 = dialogController;
			return @class.game;
		}

		// Token: 0x0600970F RID: 38671 RVA: 0x004C1894 File Offset: 0x004BFA94
		public Task<LocalPlayer> method_3()
		{
			NarrateGame.Struct539 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<LocalPlayer>.Create();
			@struct.narrateGame_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<NarrateGame.Struct539>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009710 RID: 38672 RVA: 0x004C18D8 File Offset: 0x004BFAD8
		public Task Run(GClass2344 sceneInfo)
		{
			NarrateGame.Struct540 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.narrateGame_0 = this;
			@struct.sceneInfo = sceneInfo;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<NarrateGame.Struct540>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009711 RID: 38673 RVA: 0x004C1924 File Offset: 0x004BFB24
		public void Move(GClass2344 sceneInfo)
		{
			if (this.PlayerOwner == null)
			{
				return;
			}
			Player player = this.PlayerOwner.Player;
			player.Teleport(sceneInfo.playerPosition, false);
			Vector2 vector = player.MovementContext.CalculateLookAtDirection(sceneInfo.targetPosition, sceneInfo.playerPosition, 0f);
			player.MovementContext.SetDirectlyLookRotations(vector, vector);
			PlayerCameraController.Create(player);
			CameraClass.Instance.IsActive = true;
			VolumetricLight.RefreshAll();
			StaticDeferredDecalRenderer instance = StaticDeferredDecalRenderer.Instance;
			if (instance != null)
			{
				instance.ReInitialize();
			}
			if (this.PlayerOwner.State != EFT.PlayerOwner.EState.Started)
			{
				this.PlayerOwner.vmethod_0();
			}
			player.MovementContext.SetInteractInHands(EInteraction.GetOffGesture);
		}

		// Token: 0x06009712 RID: 38674 RVA: 0x001DC553 File Offset: 0x001DA753
		public void Hide()
		{
			Player player = this.PlayerOwner.Player;
			player.ResetLookDirection();
			player.Look(0f, 0f, true);
			player.ProceduralWeaponAnimation.ResetCameraRotation();
			this.PlayerOwner.vmethod_1();
			PlayerCameraController.Destroy(player);
		}

		// Token: 0x06009713 RID: 38675 RVA: 0x004C19D0 File Offset: 0x004BFBD0
		public void Stop()
		{
			GameStatus status = base.Status;
			if (status != GameStatus.Stopped)
			{
				if (status != GameStatus.Stopping)
				{
					base.Status = GameStatus.Stopping;
					if (this.PlayerOwner != null)
					{
						this.PlayerOwner.vmethod_1();
						this.PlayerOwner.Player.OnGameSessionEnd(ExitStatus.Left, 0f, string.Empty, string.Empty);
						this.PlayerOwner.Player.Dispose();
						AssetPoolObject.ReturnToPool(this.PlayerOwner.Player.gameObject, true);
						this.PlayerOwner = null;
					}
					base.Status = GameStatus.Stopped;
					Debug.LogError("[Narrate] Game Stopped");
					Action action = this.action_2;
					if (action == null)
					{
						return;
					}
					action();
					return;
				}
			}
		}

		// Token: 0x06009714 RID: 38676 RVA: 0x001DC592 File Offset: 0x001DA792
		public override void Dispose()
		{
			this.Stop();
			base.Dispose();
		}

		// Token: 0x04007C5E RID: 31838
		private GameWorld gameWorld_0;

		// Token: 0x04007C5F RID: 31839
		private ISession iSession;

		// Token: 0x04007C60 RID: 31840
		private Action action_2;

		// Token: 0x04007C61 RID: 31841
		private Func<LocalPlayer, NarratePlayerOwner> func_0;

		// Token: 0x04007C62 RID: 31842
		private GameUI gameUI_0;

		// Token: 0x04007C63 RID: 31843
		private Profile profile_0;

		// Token: 0x04007C64 RID: 31844
		[CompilerGenerated]
		private EftGamePlayerOwner eftGamePlayerOwner_0;

		// Token: 0x04007C65 RID: 31845
		private HealthControllerClass healthControllerClass;

		// Token: 0x04007C66 RID: 31846
		private LocalQuestControllerClass localQuestControllerClass;

		// Token: 0x04007C67 RID: 31847
		private LocalPlayerAchievementControllerClass localPlayerAchievementControllerClass;

		// Token: 0x04007C68 RID: 31848
		private GClass3617 gclass3617_0;

		// Token: 0x02002BEC RID: 11244
		[CompilerGenerated]
		[Serializable]
		public class Class1648
		{
			// Token: 0x06012EFC RID: 77564 RVA: 0x00245C8C File Offset: 0x00243E8C
			public float method_0()
			{
				return Singleton<SharedGameSettingsClass>.Instance.Control.Settings.MouseSensitivity;
			}

			// Token: 0x06012EFD RID: 77565 RVA: 0x00245CA7 File Offset: 0x00243EA7
			public float method_1()
			{
				return Singleton<SharedGameSettingsClass>.Instance.Control.Settings.MouseAimingSensitivity;
			}

			// Token: 0x0400F800 RID: 63488
			public static readonly NarrateGame.Class1648 class1648_0 = new NarrateGame.Class1648();

			// Token: 0x0400F801 RID: 63489
			public static Func<float> func_0;

			// Token: 0x0400F802 RID: 63490
			public static Func<float> func_1;
		}

		// Token: 0x02002BED RID: 11245
		[CompilerGenerated]
		public class Class1649
		{
			// Token: 0x06012EFF RID: 77567 RVA: 0x00245CCA File Offset: 0x00243ECA
			public NarratePlayerOwner method_0(LocalPlayer player)
			{
				NarratePlayerOwner narratePlayerOwner = EftGamePlayerOwner.Create<NarratePlayerOwner>(player, this.inputTree, this.backEndSession.InsuranceCompany, this.backEndSession, this.gameUI, null, null);
				narratePlayerOwner.OnLeave += this.game.Stop;
				return narratePlayerOwner;
			}

			// Token: 0x0400F803 RID: 63491
			public IInputTree inputTree;

			// Token: 0x0400F804 RID: 63492
			public ISession backEndSession;

			// Token: 0x0400F805 RID: 63493
			public GameUI gameUI;

			// Token: 0x0400F806 RID: 63494
			public NarrateGame game;
		}
	}
}
