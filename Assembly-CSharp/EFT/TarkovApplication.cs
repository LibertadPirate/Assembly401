using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Audio.AmbientSubsystem;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT.CameraControl;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Matchmaker;
using EFT.UI.Screens;
using JetBrains.Annotations;
using JsonType;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001225 RID: 4645
	public class TarkovApplication : CommonClientApplication<ISession>, ICurrentRaidNumber
	{
		// Token: 0x17001616 RID: 5654
		// (get) Token: 0x060091D2 RID: 37330 RVA: 0x001D9B75 File Offset: 0x001D7D75
		public RaidSettings CurrentRaidSettings
		{
			get
			{
				return this._raidSettings;
			}
		}

		// Token: 0x17001617 RID: 5655
		// (get) Token: 0x060091D3 RID: 37331 RVA: 0x001D9B7D File Offset: 0x001D7D7D
		// (set) Token: 0x060091D4 RID: 37332 RVA: 0x001D9B85 File Offset: 0x001D7D85
		public int CurrentRaidNum { get; set; }

		// Token: 0x17001618 RID: 5656
		// (get) Token: 0x060091D5 RID: 37333 RVA: 0x001D9B8E File Offset: 0x001D7D8E
		// (set) Token: 0x060091D6 RID: 37334 RVA: 0x001D9B96 File Offset: 0x001D7D96
		public int CurrentTotalRaidNum { get; set; }

		// Token: 0x17001619 RID: 5657
		// (get) Token: 0x060091D7 RID: 37335 RVA: 0x001D9B9F File Offset: 0x001D7D9F
		// (set) Token: 0x060091D8 RID: 37336 RVA: 0x001D9BA7 File Offset: 0x001D7DA7
		public TarkovApplication.GClass2301 HideoutControllerAccess { get; set; }

		// Token: 0x1700161A RID: 5658
		// (get) Token: 0x060091D9 RID: 37337 RVA: 0x001D9BB0 File Offset: 0x001D7DB0
		// (set) Token: 0x060091DA RID: 37338 RVA: 0x001D9BB8 File Offset: 0x001D7DB8
		public TarkovApplication.GClass2302 NarrateControllerAccess { get; set; }

		// Token: 0x14000229 RID: 553
		// (add) Token: 0x060091DB RID: 37339 RVA: 0x004B2814 File Offset: 0x004B0A14
		// (remove) Token: 0x060091DC RID: 37340 RVA: 0x004B284C File Offset: 0x004B0A4C
		public event Action AfterApplicationLoaded
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1700161B RID: 5659
		// (get) Token: 0x060091DD RID: 37341 RVA: 0x001D9BC1 File Offset: 0x001D7DC1
		public MatchmakerPlayerControllerClass MatchmakerPlayerControllerClass
		{
			get
			{
				return this.mainMenuControllerClass.MatchmakerPlayersController;
			}
		}

		// Token: 0x060091DE RID: 37342 RVA: 0x004B2884 File Offset: 0x004B0A84
		public override bool ConfigureApplication()
		{
			bool flag = base.ConfigureApplication();
			ApplicationConfigClass config = BackendConfigAbstractClass.Config;
			if (flag)
			{
				this._raidSettings.RaidMode = config.RaidMode;
			}
			if (!this._raidSettings.Local)
			{
				return flag;
			}
			if (!string.IsNullOrEmpty(this._localGameDate) || !string.IsNullOrEmpty(this._localGameTime) || Math.Abs(this._localGameTimeFactor - 1f) > 0.001f)
			{
				this._localGameDateTime = GameDateTime.smethod_0(EFTDateTimeClass.UtcNow, ref this._localGameDate, ref this._localGameTime, ref this._localGameTimeFactor, true);
			}
			return flag;
		}

		// Token: 0x060091DF RID: 37343 RVA: 0x004B2918 File Offset: 0x004B0B18
		public override Task StartTask()
		{
			TarkovApplication.Struct410 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct410>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091E0 RID: 37344 RVA: 0x001D9BCE File Offset: 0x001D7DCE
		public override void Update()
		{
			HideoutClass hideoutClass = this.hideoutClass;
			if (hideoutClass != null)
			{
				hideoutClass.Update(Time.deltaTime);
			}
			base.Update();
		}

		// Token: 0x060091E1 RID: 37345 RVA: 0x001D9BEC File Offset: 0x001D7DEC
		public override void LateUpdate()
		{
			ISession session = base.Session;
			if (session != null)
			{
				session.TrySendCommands();
			}
			base.LateUpdate();
		}

		// Token: 0x060091E2 RID: 37346 RVA: 0x001D9C05 File Offset: 0x001D7E05
		public override void DestroyApplication()
		{
			ISession session = base.Session;
			if (session != null)
			{
				session.FlushOperationQueue();
			}
			base.DestroyApplication();
		}

		// Token: 0x060091E3 RID: 37347 RVA: 0x004B295C File Offset: 0x004B0B5C
		public override Task LoadLoginScenes()
		{
			TarkovApplication.Struct386 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct386>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091E4 RID: 37348 RVA: 0x001D9C1F File Offset: 0x001D7E1F
		public override Task BundleCheck(string bundlePath)
		{
			return base.DefaultBundleCheck(bundlePath);
		}

		// Token: 0x060091E5 RID: 37349 RVA: 0x004B29A0 File Offset: 0x004B0BA0
		public Task InternalStartGame(string gameMap, bool isLocalGame, bool isBotEnabled)
		{
			TarkovApplication.Struct382 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.gameMap = gameMap;
			@struct.isLocalGame = isLocalGame;
			@struct.isBotEnabled = isBotEnabled;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct382>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091E6 RID: 37350 RVA: 0x001D9C28 File Offset: 0x001D7E28
		public void method_3(bool on)
		{
			this.mainMenuControllerClass.ShowScreen(EMenuType.Chat, on);
		}

		// Token: 0x060091E7 RID: 37351 RVA: 0x004B29FC File Offset: 0x004B0BFC
		public Task method_4()
		{
			TarkovApplication.Struct411 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct411>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091E8 RID: 37352 RVA: 0x004B2A40 File Offset: 0x004B0C40
		public override void Init(IAssetsManager assetsManager, InputTree inputTree)
		{
			base.Init(assetsManager, inputTree);
			this.uiinputRoot_0 = base.gameObject.AddComponent<UIInputRoot>();
			this.uiinputRoot_0.enabled = true;
			this.emptyInputNode_0 = base.gameObject.AddComponent<EmptyInputNode>();
			this.emptyInputNode_0.enabled = true;
			CurrentScreenSingletonClass.Instance.SetInputNode(this.emptyInputNode_0);
		}

		// Token: 0x060091E9 RID: 37353 RVA: 0x004B2AA0 File Offset: 0x004B0CA0
		public Task RecreateBackend(ESessionMode sessionMode, bool force = false)
		{
			TarkovApplication.Struct403 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.sessionMode = sessionMode;
			@struct.force = force;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct403>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091EA RID: 37354 RVA: 0x004B2AF4 File Offset: 0x004B0CF4
		public Task RecreateCurrentBackend()
		{
			TarkovApplication.Struct404 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct404>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091EB RID: 37355 RVA: 0x004B2B38 File Offset: 0x004B0D38
		public override Task CreateBackend(ESessionMode sessionMode)
		{
			TarkovApplication.Struct376 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.sessionMode = sessionMode;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct376>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091EC RID: 37356 RVA: 0x001D9C37 File Offset: 0x001D7E37
		public override Task LoadMainMenu()
		{
			return this.method_14();
		}

		// Token: 0x060091ED RID: 37357 RVA: 0x004B2B84 File Offset: 0x004B0D84
		public IBackendInterface<ISession> method_5(bool developMode, string sessionId, ESessionMode sessionMode)
		{
			return Class306.smethod_0(VersionNumberClass.Create("0.16.9.0.40087", this._matchingVersion, "6", "341"), this._backendUrl, BackendConfigAbstractClass.BackendCacheDir, sessionMode, null, developMode, sessionId, new GDelegate8(GClass2323.HandleError));
		}

		// Token: 0x060091EE RID: 37358 RVA: 0x004B2BCC File Offset: 0x004B0DCC
		public Task method_6()
		{
			TarkovApplication.Struct383 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct383>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091EF RID: 37359 RVA: 0x001D9C3F File Offset: 0x001D7E3F
		public Task method_7()
		{
			throw new GException1(201, "Client not authorized");
		}

		// Token: 0x060091F0 RID: 37360 RVA: 0x004B2C10 File Offset: 0x004B0E10
		public Task method_8()
		{
			TarkovApplication.Struct407 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct407>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091F1 RID: 37361 RVA: 0x001D9C50 File Offset: 0x001D7E50
		public void method_9()
		{
			new ProfileLoadingScreen.GClass3884().ShowScreen(EScreenState.Root);
		}

		// Token: 0x060091F2 RID: 37362 RVA: 0x004B2C54 File Offset: 0x004B0E54
		public void method_10(GException1 exception, string customTitle = null)
		{
			TarkovApplication.Class1495 @class = new TarkovApplication.Class1495();
			string id = string.IsNullOrEmpty(customTitle) ? exception.Code.ToString() : customTitle;
			@class.context = MonoBehaviourSingleton<PreloaderUI>.Instance.ShowCriticalErrorScreen(id.Localized(null), exception.Message.Localized(null), ErrorScreen.EButtonType.QuitButton, 30f);
			@class.context.OnClose += @class.method_0;
		}

		// Token: 0x060091F3 RID: 37363 RVA: 0x004B2CC4 File Offset: 0x004B0EC4
		public Task method_11()
		{
			TarkovApplication.Struct390 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct390>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091F4 RID: 37364 RVA: 0x004B2D08 File Offset: 0x004B0F08
		public Task method_12(Task unloadNarrateTask, Task unloadHideoutTask)
		{
			TarkovApplication.Struct397 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.unloadNarrateTask = unloadNarrateTask;
			@struct.unloadHideoutTask = unloadHideoutTask;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct397>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091F5 RID: 37365 RVA: 0x004B2D5C File Offset: 0x004B0F5C
		public void method_13()
		{
			TarkovApplication.Struct408 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<TarkovApplication.Struct408>(ref @struct);
		}

		// Token: 0x060091F6 RID: 37366 RVA: 0x004B2D94 File Offset: 0x004B0F94
		public Task method_14()
		{
			TarkovApplication.Struct392 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct392>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091F7 RID: 37367 RVA: 0x004B2DD8 File Offset: 0x004B0FD8
		public Task method_15()
		{
			TarkovApplication.Struct381 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct381>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091F8 RID: 37368 RVA: 0x004B2E1C File Offset: 0x004B101C
		public void method_16()
		{
			this.method_17();
			NotificationManagerClass notificationManagerClass = new NotificationManagerClass();
			Singleton<NotificationManagerClass>.Create(notificationManagerClass);
			ENotificationTransportType value = Singleton<SharedGameSettingsClass>.Instance.Game.Settings.NotificationTransportType.Value;
			notificationManagerClass.Activate(base.Session, value);
			notificationManagerClass.OnNotificationReceived += this.method_18;
			MonoBehaviourSingleton<PreloaderUI>.Instance.NotifierView.Init();
			base.Session.RefreshProfileStatuses(false, null);
		}

		// Token: 0x060091F9 RID: 37369 RVA: 0x001D9C5D File Offset: 0x001D7E5D
		public void method_17()
		{
			if (!Singleton<NotificationManagerClass>.Instantiated)
			{
				return;
			}
			NotificationManagerClass instance = Singleton<NotificationManagerClass>.Instance;
			instance.OnNotificationReceived -= this.method_18;
			instance.Deactivate();
			Singleton<NotificationManagerClass>.Release(null);
		}

		// Token: 0x060091FA RID: 37370 RVA: 0x004B2E90 File Offset: 0x004B1090
		public void method_18(NotificationAbstractClass notification)
		{
			if (GClass2340.InRaid)
			{
				return;
			}
			if (notification is GClass2536)
			{
				this.ClientBackEnd.Destroy().HandleExceptions();
				GClass2323.ForceLogout();
				return;
			}
			GClass2482 gclass = notification as GClass2482;
			if (gclass != null)
			{
				gclass.Apply(base.Session);
				return;
			}
			GClass2503 gclass2 = notification as GClass2503;
			if (gclass2 != null)
			{
				base.Session.ChangeProfileStatus(gclass2.Status);
				return;
			}
			GClass2505 gclass3 = notification as GClass2505;
			if (gclass3 != null)
			{
				GClass2323.HandleMessage(gclass3.Description);
				return;
			}
			if (!(notification is GClass2502))
			{
				return;
			}
			GClass2323.HandleWrongMajorVersion();
		}

		// Token: 0x060091FB RID: 37371 RVA: 0x004B2F1C File Offset: 0x004B111C
		public Task method_19()
		{
			TarkovApplication.Struct401 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct401>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091FC RID: 37372 RVA: 0x004B2F60 File Offset: 0x004B1160
		public Task method_20()
		{
			TarkovApplication.Struct402 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct402>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091FD RID: 37373 RVA: 0x004B2FA4 File Offset: 0x004B11A4
		public Task method_21(ItemFactoryClass itemFactory)
		{
			TarkovApplication.Struct380 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.itemFactory = itemFactory;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct380>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091FE RID: 37374 RVA: 0x004B2FF0 File Offset: 0x004B11F0
		public Task method_22()
		{
			TarkovApplication.Struct412 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct412>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091FF RID: 37375 RVA: 0x004B3034 File Offset: 0x004B1234
		public Task method_23()
		{
			TarkovApplication.Struct377 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct377>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009200 RID: 37376 RVA: 0x004B3078 File Offset: 0x004B1278
		public Task method_24()
		{
			TarkovApplication.Struct399 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct399>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009201 RID: 37377 RVA: 0x004B30BC File Offset: 0x004B12BC
		public Task method_25()
		{
			TarkovApplication.Struct400 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct400>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009202 RID: 37378 RVA: 0x004B3100 File Offset: 0x004B1300
		public Task method_26()
		{
			TarkovApplication.Struct405 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct405>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009203 RID: 37379 RVA: 0x004B3144 File Offset: 0x004B1344
		public Task method_27(Profile profile)
		{
			TarkovApplication.Struct384 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.profile = profile;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct384>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009204 RID: 37380 RVA: 0x004B3190 File Offset: 0x004B1390
		public Task method_28()
		{
			TarkovApplication.Struct385 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct385>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009205 RID: 37381 RVA: 0x004B31D4 File Offset: 0x004B13D4
		public bool method_29(out bool isPet, bool isMatching = false)
		{
			bool profileOfPet = base.Session.ProfileOfPet != null;
			ProfileStatusClass profileStatusClass = base.Session.ActivePetStatus;
			if (profileOfPet && profileStatusClass != null && (profileStatusClass.status == EProfileStatus.Leaving || (isMatching && profileStatusClass.status == EProfileStatus.MatchWait)))
			{
				isPet = true;
				return true;
			}
			bool profile = base.Session.Profile != null;
			profileStatusClass = base.Session.ActiveProfileStatus;
			if (profile && profileStatusClass != null && (profileStatusClass.status == EProfileStatus.Leaving || (isMatching && profileStatusClass.status == EProfileStatus.MatchWait)))
			{
				isPet = false;
				return true;
			}
			isPet = false;
			return false;
		}

		// Token: 0x06009206 RID: 37382 RVA: 0x004B3254 File Offset: 0x004B1454
		public Task method_30(bool isMatching = false)
		{
			TarkovApplication.Struct414 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.isMatching = isMatching;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct414>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009207 RID: 37383 RVA: 0x004B32A0 File Offset: 0x004B14A0
		public Task method_31(EProfileStatus status, bool isPet, int interval = 5000, int maxAttempts = 360)
		{
			TarkovApplication.Struct413 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.status = status;
			@struct.isPet = isPet;
			@struct.interval = interval;
			@struct.maxAttempts = maxAttempts;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct413>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009208 RID: 37384 RVA: 0x004B3304 File Offset: 0x004B1504
		public void method_32()
		{
			Profile profileOfPet = base.Session.ProfileOfPet;
			ProfileStatusClass activePetStatus = base.Session.ActivePetStatus;
			if (profileOfPet != null && activePetStatus != null && activePetStatus.status != EProfileStatus.Free && activePetStatus.status != EProfileStatus.Transfer)
			{
				this.method_33(profileOfPet, activePetStatus, true, profileOfPet).HandleExceptions();
				return;
			}
			Profile profile = base.Session.Profile;
			ProfileStatusClass activeProfileStatus = base.Session.ActiveProfileStatus;
			if (profile == null || activeProfileStatus == null)
			{
				throw new NotImplementedException("Backend session active profile status is null");
			}
			this.method_33(profile, activeProfileStatus, false, profileOfPet).HandleExceptions();
		}

		// Token: 0x06009209 RID: 37385 RVA: 0x004B3388 File Offset: 0x004B1588
		public Task method_33(Profile profile, ProfileStatusClass profileStatus, bool isPet, Profile savageProfile)
		{
			TarkovApplication.Struct406 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.profile = profile;
			@struct.profileStatus = profileStatus;
			@struct.isPet = isPet;
			@struct.savageProfile = savageProfile;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct406>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600920A RID: 37386 RVA: 0x004B33EC File Offset: 0x004B15EC
		public Task method_34(string profileId, bool isPet, Profile savageProfile, bool canEscape = true, bool inTransition = false)
		{
			TarkovApplication.Struct379 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.profileId = profileId;
			@struct.isPet = isPet;
			@struct.savageProfile = savageProfile;
			@struct.canEscape = canEscape;
			@struct.inTransition = inTransition;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct379>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600920B RID: 37387 RVA: 0x004B345C File Offset: 0x004B165C
		public MatchmakerTimeHasCome.TimeHasComeScreenClass method_35(bool isPet, CancellationTokenSource cancellationToken, bool isReconnecting = false)
		{
			TarkovApplication.Class1501 @class = new TarkovApplication.Class1501();
			@class.tarkovApplication_0 = this;
			@class.isPet = isPet;
			@class.cancellationToken = cancellationToken;
			MatchmakerTimeHasCome.TimeHasComeScreenClass timeHasComeScreenClass;
			if (isReconnecting)
			{
				timeHasComeScreenClass = new MatchmakerTimeHasCome.GClass3925(base.Session, this._raidSettings, this.mainMenuControllerClass.MatchmakerPlayersController);
			}
			else
			{
				timeHasComeScreenClass = new MatchmakerTimeHasCome.TimeHasComeScreenClass(base.Session, this._raidSettings, this.mainMenuControllerClass.MatchmakerPlayersController);
			}
			timeHasComeScreenClass.ShowScreen(EScreenState.Root);
			this.MatchmakerPlayerControllerClass.OnMatchingAbortReceived -= @class.method_0;
			this.MatchmakerPlayerControllerClass.OnMatchingAbortReceived += @class.method_0;
			return timeHasComeScreenClass;
		}

		// Token: 0x0600920C RID: 37388 RVA: 0x004B34FC File Offset: 0x004B16FC
		public Task method_36(Action reconnectAction = null)
		{
			TarkovApplication.Struct391 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.reconnectAction = reconnectAction;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct391>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600920D RID: 37389 RVA: 0x004B3548 File Offset: 0x004B1748
		public Task method_37()
		{
			TarkovApplication.Struct398 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct398>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600920E RID: 37390 RVA: 0x001D9C89 File Offset: 0x001D7E89
		public void method_38()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.bool_3 = false;
		}

		// Token: 0x0600920F RID: 37391 RVA: 0x004B358C File Offset: 0x004B178C
		public void method_39(string matchingName, Exception e)
		{
			TarkovApplication.Class1502 @class = new TarkovApplication.Class1502();
			@class.tarkovApplication_0 = this;
			@class.matchingName = matchingName;
			@class.handled = false;
			AggregateException ex = e as AggregateException;
			if (ex != null)
			{
				ex.Handle(new Func<Exception, bool>(@class.method_1));
			}
			else if (!@class.method_1(e))
			{
				this.Logger.LogException(e);
				this.Logger.LogError(@class.matchingName + " failed. " + e.Message, Array.Empty<object>());
			}
			if (this.mainMenuControllerClass != null)
			{
				this.mainMenuControllerClass.IsInSession = false;
			}
			else
			{
				UnityEngine.Debug.LogError("_menuOperation == null");
			}
			if (@class.handled)
			{
				if (!Class1523.MatchingCanceledByPlayer)
				{
					MonoBehaviourSingleton<PreloaderUI>.Instance.ShowErrorScreen(this._buildVersion, "Error/MatchingAborted".Localized(null), null);
				}
				this.method_54().HandleExceptions();
				return;
			}
			this.Logger.LogError(@class.matchingName + " failed. " + e.Message, Array.Empty<object>());
			MonoBehaviourSingleton<PreloaderUI>.Instance.ShowErrorScreen(this._buildVersion, e, new Action(@class.method_0));
		}

		// Token: 0x06009210 RID: 37392 RVA: 0x004B36A8 File Offset: 0x004B18A8
		public void method_40(IResult result, Action callback)
		{
			if (result.Failed)
			{
				UnityEngine.Debug.LogError("Can't abort matching. " + result.Error);
				MonoBehaviourSingleton<PreloaderUI>.Instance.ShowErrorScreen("", "Matching abort error: " + result.Error, callback);
				return;
			}
			callback();
		}

		// Token: 0x06009211 RID: 37393 RVA: 0x004B36FC File Offset: 0x004B18FC
		public Task method_41(TimeAndWeatherSettings timeAndWeather, bool inTransition = false)
		{
			TarkovApplication.Struct389 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.timeAndWeather = timeAndWeather;
			@struct.inTransition = inTransition;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct389>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009212 RID: 37394 RVA: 0x004B3750 File Offset: 0x004B1950
		public Task method_42(string groupId, EMatchingType type)
		{
			TarkovApplication.Struct395 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.groupId = groupId;
			@struct.type = type;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct395>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009213 RID: 37395 RVA: 0x004B37A4 File Offset: 0x004B19A4
		public Task<ClientGameWorld> method_43(ServerScenesDataStruct scenePreset, CancellationToken cancellationToken, bool isLocalGame, bool canEscape = true)
		{
			TarkovApplication.Struct387 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<ClientGameWorld>.Create();
			@struct.tarkovApplication_0 = this;
			@struct.scenePreset = scenePreset;
			@struct.cancellationToken = cancellationToken;
			@struct.isLocalGame = isLocalGame;
			@struct.canEscape = canEscape;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct387>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009214 RID: 37396 RVA: 0x004B3808 File Offset: 0x004B1A08
		public Task<IResult> method_44(bool isRaid = true)
		{
			TarkovApplication.Struct378 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
			@struct.tarkovApplication_0 = this;
			@struct.isRaid = isRaid;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct378>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009215 RID: 37397 RVA: 0x004B3854 File Offset: 0x004B1A54
		public Task method_45(string profileId, Profile savageProfile, LocationSettingsClass.Location location, ClientGameWorld gameWorld, MetricsEventsClass metricsEvents)
		{
			TarkovApplication.Struct393 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.profileId = profileId;
			@struct.savageProfile = savageProfile;
			@struct.location = location;
			@struct.gameWorld = gameWorld;
			@struct.metricsEvents = metricsEvents;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct393>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009216 RID: 37398 RVA: 0x004B38C4 File Offset: 0x004B1AC4
		public Task method_46(string profileId, Profile savageProfile, ClientGameWorld gameWorld, MetricsEventsClass metricsEvents)
		{
			TarkovApplication.Struct394 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.profileId = profileId;
			@struct.savageProfile = savageProfile;
			@struct.gameWorld = gameWorld;
			@struct.metricsEvents = metricsEvents;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct394>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009217 RID: 37399 RVA: 0x004B3928 File Offset: 0x004B1B28
		public void method_47(ProfileStatusClass profileStatus, Profile savageProfile, ClientGameWorld gameWorld, MetricsEventsClass metricsEvents, MetricsConfigClass metricsConfig)
		{
			TarkovApplication.Class1491 @class = new TarkovApplication.Class1491();
			@class.tarkovApplication_0 = this;
			@class.gameWorld = gameWorld;
			@class.profileStatus = profileStatus;
			@class.savageProfile = savageProfile;
			this.Logger.LogDebug("TRACE-NetworkGameCreate 3", Array.Empty<object>());
			this.Logger.LogDebug("TRACE-NetworkGameCreate profileStatus: '{0}'", new object[]
			{
				@class.profileStatus.ToString()
			});
			@class.location = this._raidSettings.SelectedLocation;
			TimeSpan sessionTime = TimeSpan.FromMinutes((double)@class.location.EscapeTimeLimit);
			@class.game = EftNetworkGame.Create(base.Session, @class.gameWorld, @class.profileStatus, this._raidSettings, @class.savageProfile, base.Session.InsuranceCompany, this._inputTree, MonoBehaviourSingleton<GameUI>.Instance, metricsEvents, new MetricsCollectorClass(metricsConfig, this), this.PlayerUpdateQueue, sessionTime, new Action(@class.method_0), new Callback<ExitStatus, TimeSpan, MetricsClass>(@class.method_1));
			Singleton<AbstractGame>.Create(@class.game);
			@class.game.OnMatchingStatusChanged += @class.method_6;
			this.compositeDisposableClass.AddDisposable(new Action(@class.method_2));
			this.compositeDisposableClass.AddDisposable<EftNetworkGame>(@class.game);
			this.compositeDisposableClass.AddDisposable(new Action(@class.method_3));
			this.Logger.LogDebug("TRACE-NetworkGameCreate 4", Array.Empty<object>());
			@class.session = NetworkGameSession.smethod_0(@class.game, @class.profileStatus.profileid, @class.profileStatus.profileToken, this.Logger, new Action(@class.method_4));
			@class.session.OnStatusChanged += @class.method_6;
			this.compositeDisposableClass.AddDisposable(new Action(@class.method_5));
			metricsEvents.SetGameCreated();
			GClass3070 configuration = new GClass3070
			{
				ConnectionLimit = 1,
				WaitTimeout = 3000U,
				DisconnectTimeout = 12000U,
				PingInterval = 500U
			};
			this.Logger.LogDebug("TRACE-NetworkGameCreate 5", Array.Empty<object>());
			@class.session.method_1(configuration, @class.profileStatus.ip, @class.profileStatus.port);
			this.MatchmakerPlayerControllerClass.UpdateMatchingStatus("Connecting to server", null);
			this.method_48(@class.profileStatus);
		}

		// Token: 0x06009218 RID: 37400 RVA: 0x004B3B8C File Offset: 0x004B1D8C
		public void method_48(ProfileStatusClass profileStatus)
		{
			string text = profileStatus.shortId;
			if (string.IsNullOrEmpty(text))
			{
				UnityEngine.Debug.LogError("empty server short id");
			}
			if (profileStatus.raidMode == ERaidMode.Coop)
			{
				text += "/C";
			}
			MonoBehaviourSingleton<PreloaderUI>.Instance.SetSessionId(text);
		}

		// Token: 0x06009219 RID: 37401 RVA: 0x004B3BD4 File Offset: 0x004B1DD4
		public Task method_49(GameWorld gameWorld, TimeAndWeatherSettings timeAndWeather, MatchmakerTimeHasCome.TimeHasComeScreenClass timeHasComeScreenController, MetricsEventsClass metricsEvents, MetricsConfigClass metricsConfig)
		{
			TarkovApplication.Struct388 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.gameWorld = gameWorld;
			@struct.timeAndWeather = timeAndWeather;
			@struct.metricsEvents = metricsEvents;
			@struct.metricsConfig = metricsConfig;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct388>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600921A RID: 37402 RVA: 0x001D9CA3 File Offset: 0x001D7EA3
		public TimeSpan method_50(int defaultMinutes)
		{
			return TimeSpan.FromSeconds((double)(60 * defaultMinutes));
		}

		// Token: 0x0600921B RID: 37403 RVA: 0x004B3C3C File Offset: 0x004B1E3C
		public void method_51()
		{
			this.compositeDisposableClass.Dispose();
			if (Singleton<BetterAudio>.Instantiated)
			{
				Singleton<BetterAudio>.Release(Singleton<BetterAudio>.Instance);
			}
			if (Singleton<SpatialAudioSystem>.Instantiated)
			{
				Singleton<SpatialAudioSystem>.Instance.Dispose();
				Singleton<SpatialAudioSystem>.Release(Singleton<SpatialAudioSystem>.Instance);
			}
			if (Singleton<AmbientAudioSystem>.Instantiated)
			{
				Singleton<AmbientAudioSystem>.Instance.Dispose();
				Singleton<AmbientAudioSystem>.Release(Singleton<AmbientAudioSystem>.Instance);
			}
			Singleton<PoolManagerClass>.Instance.UnloadTemporaryPools(false);
			this.localRaidSettings_0 = null;
		}

		// Token: 0x0600921C RID: 37404 RVA: 0x004B3CB0 File Offset: 0x004B1EB0
		public void method_52(string profileId, Profile savageProfile, LocationSettingsClass.Location location, Result<ExitStatus, TimeSpan, MetricsClass> result)
		{
			TarkovApplication.Struct396 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.profileId = profileId;
			@struct.savageProfile = savageProfile;
			@struct.location = location;
			@struct.result = result;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<TarkovApplication.Struct396>(ref @struct);
		}

		// Token: 0x0600921D RID: 37405 RVA: 0x004B3D08 File Offset: 0x004B1F08
		public Task method_53(string profileId, Profile savageProfile, LocationSettingsClass.Location location, ExitStatus exitStatus, TimeSpan exitTime, MetricsClass clientMetrics)
		{
			TarkovApplication.Struct409 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.profileId = profileId;
			@struct.savageProfile = savageProfile;
			@struct.location = location;
			@struct.exitStatus = exitStatus;
			@struct.exitTime = exitTime;
			@struct.clientMetrics = clientMetrics;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct409>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600921E RID: 37406 RVA: 0x004B3D80 File Offset: 0x004B1F80
		public Task method_54()
		{
			TarkovApplication.Struct375 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tarkovApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.Struct375>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600921F RID: 37407 RVA: 0x001D9CAF File Offset: 0x001D7EAF
		public void OnApplicationQuit()
		{
			this.method_17();
			GClass2644.SetAffinityToLogicalCoresEnabled(false);
		}

		// Token: 0x06009220 RID: 37408 RVA: 0x004B3DC4 File Offset: 0x004B1FC4
		public bool TryGetLocationById(string locationId, out LocationSettingsClass.Location location)
		{
			TarkovApplication.Class1493 @class = new TarkovApplication.Class1493();
			@class.locationId = locationId;
			location = base.Session.LocationSettings.locations.Values.SingleOrDefault(new Func<LocationSettingsClass.Location, bool>(@class.method_0));
			return location != null;
		}

		// Token: 0x06009221 RID: 37409 RVA: 0x004B3E0C File Offset: 0x004B200C
		public static bool Exist(out TarkovApplication tarkovApplication)
		{
			tarkovApplication = null;
			TarkovApplication tarkovApplication2 = Singleton<ClientApplication<ISession>>.Instance as TarkovApplication;
			if (tarkovApplication2 == null)
			{
				return false;
			}
			tarkovApplication = tarkovApplication2;
			return true;
		}

		// Token: 0x06009224 RID: 37412 RVA: 0x001D9D01 File Offset: 0x001D7F01
		[CompilerGenerated]
		public void method_55()
		{
			this.method_3(true);
		}

		// Token: 0x06009225 RID: 37413 RVA: 0x001D9D0A File Offset: 0x001D7F0A
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_56()
		{
			return base.StartTask();
		}

		// Token: 0x06009226 RID: 37414 RVA: 0x001D9D12 File Offset: 0x001D7F12
		[CompilerGenerated]
		public static void smethod_1()
		{
			Application.Quit();
		}

		// Token: 0x06009227 RID: 37415 RVA: 0x001D9D19 File Offset: 0x001D7F19
		[CompilerGenerated]
		public void method_57(EMenuType menuType, bool isOn)
		{
			this.mainMenuControllerClass.ShowScreen(menuType, isOn);
		}

		// Token: 0x06009228 RID: 37416 RVA: 0x001D9D28 File Offset: 0x001D7F28
		[CompilerGenerated]
		public void method_58(string operationName, string error)
		{
			this.Logger.LogError("Load " + operationName + " failed: " + error, Array.Empty<object>());
			MonoBehaviourSingleton<PreloaderUI>.Instance.ShowErrorScreen(this._buildVersion, error, new Action(this.method_59));
		}

		// Token: 0x06009229 RID: 37417 RVA: 0x001D9D68 File Offset: 0x001D7F68
		[CompilerGenerated]
		public void method_59()
		{
			this.method_14().HandleExceptions();
		}

		// Token: 0x0600922A RID: 37418 RVA: 0x001D9D75 File Offset: 0x001D7F75
		[CompilerGenerated]
		public void method_60()
		{
			this.method_19().HandleExceptions();
		}

		// Token: 0x0600922B RID: 37419 RVA: 0x001D9D82 File Offset: 0x001D7F82
		[CompilerGenerated]
		public void method_61()
		{
			this.method_11().HandleExceptions();
		}

		// Token: 0x0600922C RID: 37420 RVA: 0x001D9D8F File Offset: 0x001D7F8F
		[CompilerGenerated]
		public void method_62(ESessionMode sessionMode)
		{
			this.RecreateBackend(sessionMode, false).HandleExceptions();
		}

		// Token: 0x0600922D RID: 37421 RVA: 0x001D9D9E File Offset: 0x001D7F9E
		[CompilerGenerated]
		public void method_63()
		{
			this.method_37().HandleExceptions();
		}

		// Token: 0x0600922E RID: 37422 RVA: 0x001D9DAB File Offset: 0x001D7FAB
		[CompilerGenerated]
		public void method_64()
		{
			this.method_36(null).HandleExceptions();
		}

		// Token: 0x0600922F RID: 37423 RVA: 0x001D9DB9 File Offset: 0x001D7FB9
		[CompilerGenerated]
		public void method_65()
		{
			this.Logger.LogTrace("TRACE-GamePrepare 6", Array.Empty<object>());
			this.method_54().HandleExceptions();
		}

		// Token: 0x06009230 RID: 37424 RVA: 0x001D9DDB File Offset: 0x001D7FDB
		[CompilerGenerated]
		public void method_66()
		{
			this.method_54().HandleExceptions();
		}

		// Token: 0x06009231 RID: 37425 RVA: 0x001D9DE8 File Offset: 0x001D7FE8
		[CompilerGenerated]
		public void method_67()
		{
			this.method_54().HandleExceptions();
		}

		// Token: 0x040079FD RID: 31229
		[SerializeField]
		private SplashScreenPanel _splashScreenPanel;

		// Token: 0x040079FE RID: 31230
		[SerializeField]
		private Camera _temporaryCamera;

		// Token: 0x040079FF RID: 31231
		[SerializeField]
		[HideInInspector]
		private GameDateTime _localGameDateTime;

		// Token: 0x04007A00 RID: 31232
		[Header("Locations debug settings")]
		public bool UnlockAndShowAllLocations;

		// Token: 0x04007A01 RID: 31233
		[SerializeField]
		private bool _customRaidSettings;

		// Token: 0x04007A02 RID: 31234
		[SerializeField]
		private RaidSettings _raidSettings = new RaidSettings(ESideType.Pmc, EDateTime.CURR, ERaidMode.Online);

		// Token: 0x04007A03 RID: 31235
		public FastGameInfo FastGameInfo_EXPERIMENTAL = new FastGameInfo();

		// Token: 0x04007A04 RID: 31236
		private LocalRaidSettings localRaidSettings_0;

		// Token: 0x04007A05 RID: 31237
		private HideoutClass hideoutClass;

		// Token: 0x04007A06 RID: 31238
		private UIInputRoot uiinputRoot_0;

		// Token: 0x04007A07 RID: 31239
		private EmptyInputNode emptyInputNode_0;

		// Token: 0x04007A08 RID: 31240
		private MainMenuControllerClass mainMenuControllerClass;

		// Token: 0x04007A09 RID: 31241
		private string string_0;

		// Token: 0x04007A0A RID: 31242
		private bool bool_3 = true;

		// Token: 0x04007A0B RID: 31243
		private Task task_0;

		// Token: 0x04007A0C RID: 31244
		private static readonly WaitForSeconds waitForSeconds_0 = new WaitForSeconds(1f);

		// Token: 0x04007A0D RID: 31245
		private Coroutine coroutine_0;

		// Token: 0x04007A0E RID: 31246
		private string string_1;

		// Token: 0x04007A0F RID: 31247
		[CompilerGenerated]
		private int int_0;

		// Token: 0x04007A10 RID: 31248
		[CompilerGenerated]
		private int int_1;

		// Token: 0x04007A11 RID: 31249
		[CompilerGenerated]
		private TarkovApplication.GClass2301 gclass2301_0;

		// Token: 0x04007A12 RID: 31250
		[CompilerGenerated]
		private TarkovApplication.GClass2302 gclass2302_0;

		// Token: 0x04007A13 RID: 31251
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x04007A14 RID: 31252
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x04007A15 RID: 31253
		public TransitionStatusStruct transitionStatus;

		// Token: 0x02002AAA RID: 10922
		public class GClass2301
		{
			// Token: 0x06012AAD RID: 76461 RVA: 0x002431CB File Offset: 0x002413CB
			public GClass2301(TarkovApplication application)
			{
				this.TarkovApplication_0 = application;
			}

			// Token: 0x06012AAE RID: 76462 RVA: 0x00691184 File Offset: 0x0068F384
			public Task HideoutSelectedHandler(GClass2212 hideoutData, EAreaType? areaType = null)
			{
				TarkovApplication.GClass2301.Struct363 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.gclass2301_0 = this;
				@struct.hideoutData = hideoutData;
				@struct.areaType = areaType;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.GClass2301.Struct363>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06012AAF RID: 76463 RVA: 0x006911D8 File Offset: 0x0068F3D8
			public Task<GStruct156<HideoutGame>> method_0()
			{
				TarkovApplication.GClass2301.Struct364 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct156<HideoutGame>>.Create();
				@struct.gclass2301_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.GClass2301.Struct364>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06012AB0 RID: 76464 RVA: 0x002431E5 File Offset: 0x002413E5
			public void StartLoadHideoutMap()
			{
				UnityEngine.Debug.Log("StartLoadHideoutMap");
				this.Task_1 = this.method_1();
				this.Task_1.HandleExceptions();
			}

			// Token: 0x06012AB1 RID: 76465 RVA: 0x0069121C File Offset: 0x0068F41C
			public Task method_1()
			{
				TarkovApplication.GClass2301.Struct366 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.gclass2301_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.GClass2301.Struct366>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06012AB2 RID: 76466 RVA: 0x00691260 File Offset: 0x0068F460
			public Task method_2()
			{
				TarkovApplication.GClass2301.Struct367 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.gclass2301_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.GClass2301.Struct367>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06012AB3 RID: 76467 RVA: 0x006912A4 File Offset: 0x0068F4A4
			public Task<GameWorld> method_3()
			{
				TarkovApplication.GClass2301.Struct368 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GameWorld>.Create();
				@struct.gclass2301_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.GClass2301.Struct368>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06012AB4 RID: 76468 RVA: 0x006912E8 File Offset: 0x0068F4E8
			public Task method_4()
			{
				TarkovApplication.GClass2301.Class1484 @class = new TarkovApplication.GClass2301.Class1484();
				IEnumerable<MongoID> source = Singleton<HideoutClass>.Instance.ProductionSchemesCollection.ProductionSchemes.Select(new Func<GClass2440, MongoID>(TarkovApplication.GClass2301.Class1482.class1482_0.method_1));
				@class.source = new TaskCompletionSource<bool>();
				@class.itemFactory = Singleton<ItemFactoryClass>.Instance;
				IEnumerable<string> keys = source.Where(new Func<MongoID, bool>(TarkovApplication.GClass2301.Class1482.class1482_0.method_2)).Select(new Func<MongoID, string>(@class.method_0));
				this.Gclass1661_0 = Singleton<IEasyAssets>.Instance.Retain(keys, null, default(CancellationToken));
				GClass1857.WaitForAllBundles(this.Gclass1661_0, new Action(@class.method_1), default(CancellationToken), null);
				return @class.source.Task;
			}

			// Token: 0x06012AB5 RID: 76469 RVA: 0x00243208 File Offset: 0x00241408
			public void StartLoadHideoutBundles()
			{
				UnityEngine.Debug.Log("StartLoadHideoutBundles");
				this.Task_2 = this.method_5(JobPriorityClass.Low);
				this.Task_2.HandleExceptions();
			}

			// Token: 0x06012AB6 RID: 76470 RVA: 0x006913C4 File Offset: 0x0068F5C4
			public Task method_5(GDelegate62 yield)
			{
				TarkovApplication.GClass2301.Struct365 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.gclass2301_0 = this;
				@struct.yield = yield;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.GClass2301.Struct365>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06012AB7 RID: 76471 RVA: 0x00243230 File Offset: 0x00241430
			public void method_6()
			{
				this.Profile_0 = this.TarkovApplication_0.Session.Profile;
			}

			// Token: 0x06012AB8 RID: 76472 RVA: 0x00691410 File Offset: 0x0068F610
			public Task<HideoutGame> method_7(GameWorld gameWorld, LocationSettingsClass.Location location, TimeAndWeatherSettings timeAndWeather)
			{
				TarkovApplication.GClass2301.Struct369 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<HideoutGame>.Create();
				@struct.gclass2301_0 = this;
				@struct.gameWorld = gameWorld;
				@struct.location = location;
				@struct.timeAndWeather = timeAndWeather;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.GClass2301.Struct369>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06012AB9 RID: 76473 RVA: 0x0069146C File Offset: 0x0068F66C
			public void method_8()
			{
				using (CounterCreatorAbstractClass.StartWithToken("gameObjectsActivate"))
				{
					GClass2422.SendAwakeEvents();
				}
				using (CounterCreatorAbstractClass.StartWithToken("LoadingScreen.LoadComplete"))
				{
					MonoBehaviourSingleton<PreloaderUI>.Instance.HideoutLoadingScreen.LoadComplete();
					MonoBehaviourSingleton<CommonUI>.Instance.HideoutScreenOverlay.OnReturnToHomeScreen -= this.HideHideout;
					MonoBehaviourSingleton<CommonUI>.Instance.HideoutScreenOverlay.OnReturnToHomeScreen += this.HideHideout;
				}
				if (StaticDeferredDecalRenderer.Instance != null)
				{
					StaticDeferredDecalRenderer.Instance.UpdateInstancesBuffers();
				}
			}

			// Token: 0x06012ABA RID: 76474 RVA: 0x0069152C File Offset: 0x0068F72C
			public Task UnloadHideout()
			{
				TarkovApplication.GClass2301.Struct370 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.gclass2301_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.GClass2301.Struct370>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06012ABB RID: 76475 RVA: 0x00691570 File Offset: 0x0068F770
			public void method_9(HideoutPlayerOwner playerOwner, bool resetCameraPosition, string ownerName = "")
			{
				AreaData[] areaDatas = Singleton<HideoutClass>.Instance.AreaDatas.Where(new Func<AreaData, bool>(TarkovApplication.GClass2301.Class1482.class1482_0.method_4)).ToArray<AreaData>();
				ISession session = this.TarkovApplication_0.Session;
				this.Gclass3921_0 = new HideoutScreenRear.GClass3921(areaDatas, playerOwner, session, resetCameraPosition, ownerName);
				this.Gclass3921_0.ShowScreenAsync(EScreenState.Root, false).HandleExceptions();
				Singleton<GUISounds>.Instance.method_11(true);
			}

			// Token: 0x06012ABC RID: 76476 RVA: 0x00243248 File Offset: 0x00241448
			public void HideHideout()
			{
				Singleton<HideoutClass>.Instance.ApplyChanges();
				this.method_11();
			}

			// Token: 0x06012ABD RID: 76477 RVA: 0x006915EC File Offset: 0x0068F7EC
			public void method_10()
			{
				Singleton<GameWorld>.Create(this.GameWorld_0);
				Singleton<GInterface169>.Create(this.GameWorld_0);
				if (this.LevelSettings_0 != null)
				{
					Singleton<LevelSettings>.Create(this.LevelSettings_0);
					this.LevelSettings_0.ApplySettings();
				}
				this._playerOwner.Mute(false);
				PlayerCameraController.Create(this._playerOwner.Player);
				CameraClass.Instance.IsActive = true;
			}

			// Token: 0x06012ABE RID: 76478 RVA: 0x0024325A File Offset: 0x0024145A
			public void method_11()
			{
				if (this._playerOwner == null)
				{
					return;
				}
				PlayerCameraController.Destroy(this._playerOwner.Player);
				this._playerOwner.Mute(true);
			}

			// Token: 0x0400F226 RID: 61990
			[NonSerialized]
			public TarkovApplication TarkovApplication_0;

			// Token: 0x0400F227 RID: 61991
			[NonSerialized]
			public LocationSettingsClass.Location Location_0;

			// Token: 0x0400F228 RID: 61992
			[NonSerialized]
			public Task<GStruct156<HideoutGame>> Task_0;

			// Token: 0x0400F229 RID: 61993
			[NonSerialized]
			public Task Task_1;

			// Token: 0x0400F22A RID: 61994
			[NonSerialized]
			public Task Task_2;

			// Token: 0x0400F22B RID: 61995
			[NonSerialized]
			public GClass2288.GClass2289 Gclass2289_0;

			// Token: 0x0400F22C RID: 61996
			[CanBeNull]
			public HideoutPlayerOwner _playerOwner;

			// Token: 0x0400F22D RID: 61997
			[NonSerialized]
			public DependencyGraphClass<IEasyBundle>.GClass1661 Gclass1661_0;

			// Token: 0x0400F22E RID: 61998
			[NonSerialized]
			public HideoutScreenRear.GClass3921 Gclass3921_0;

			// Token: 0x0400F22F RID: 61999
			[NonSerialized]
			public GameWorld GameWorld_0;

			// Token: 0x0400F230 RID: 62000
			[NonSerialized]
			public Profile Profile_0;

			// Token: 0x0400F231 RID: 62001
			[NonSerialized]
			public LevelSettings LevelSettings_0;

			// Token: 0x0400F232 RID: 62002
			[NonSerialized]
			public CompositeDisposableClass CompositeDisposableClass = new CompositeDisposableClass();

			// Token: 0x02003A48 RID: 14920
			[CompilerGenerated]
			[Serializable]
			public class Class1482
			{
				// Token: 0x06016029 RID: 90153 RVA: 0x0026894A File Offset: 0x00266B4A
				public bool method_0(KeyValuePair<string, LocationSettingsClass.Location> x)
				{
					return x.Value.IsHideout;
				}

				// Token: 0x0601602A RID: 90154 RVA: 0x00268958 File Offset: 0x00266B58
				public MongoID method_1(GClass2440 scheme)
				{
					return scheme.endProduct;
				}

				// Token: 0x0601602B RID: 90155 RVA: 0x00268960 File Offset: 0x00266B60
				public bool method_2(MongoID id)
				{
					return !string.IsNullOrEmpty(id);
				}

				// Token: 0x0601602C RID: 90156 RVA: 0x00268970 File Offset: 0x00266B70
				public ResourceKey method_3(string x)
				{
					return new ResourceKey
					{
						path = x
					};
				}

				// Token: 0x0601602D RID: 90157 RVA: 0x0026897E File Offset: 0x00266B7E
				public bool method_4(AreaData x)
				{
					return x.Enabled;
				}

				// Token: 0x04012A96 RID: 76438
				public static readonly TarkovApplication.GClass2301.Class1482 class1482_0 = new TarkovApplication.GClass2301.Class1482();

				// Token: 0x04012A97 RID: 76439
				public static Func<KeyValuePair<string, LocationSettingsClass.Location>, bool> func_0;

				// Token: 0x04012A98 RID: 76440
				public static Func<GClass2440, MongoID> func_1;

				// Token: 0x04012A99 RID: 76441
				public static Func<MongoID, bool> func_2;

				// Token: 0x04012A9A RID: 76442
				public static Func<string, ResourceKey> func_3;

				// Token: 0x04012A9B RID: 76443
				public static Func<AreaData, bool> func_4;
			}

			// Token: 0x02003A49 RID: 14921
			[CompilerGenerated]
			public class Class1483
			{
				// Token: 0x0601602F RID: 90159 RVA: 0x0026898E File Offset: 0x00266B8E
				public void method_0()
				{
					Singleton<GameWorld>.Release(this.gameWorldCache);
					Singleton<GInterface169>.Release(this.gameWorldCache);
				}

				// Token: 0x04012A9C RID: 76444
				public GameWorld gameWorldCache;
			}

			// Token: 0x02003A4A RID: 14922
			[CompilerGenerated]
			public class Class1484
			{
				// Token: 0x06016031 RID: 90161 RVA: 0x002689AE File Offset: 0x00266BAE
				public string method_0(MongoID id)
				{
					return this.itemFactory.GetPresetItem(id).Prefab.path;
				}

				// Token: 0x06016032 RID: 90162 RVA: 0x002689CB File Offset: 0x00266BCB
				public void method_1()
				{
					this.source.SetResult(true);
				}

				// Token: 0x04012A9D RID: 76445
				public ItemFactoryClass itemFactory;

				// Token: 0x04012A9E RID: 76446
				public TaskCompletionSource<bool> source;
			}

			// Token: 0x02003A4B RID: 14923
			[CompilerGenerated]
			public class Class1485
			{
				// Token: 0x06016034 RID: 90164 RVA: 0x002689E1 File Offset: 0x00266BE1
				public void method_0()
				{
					Singleton<AbstractGame>.Release(this.localGame);
				}

				// Token: 0x04012A9F RID: 76447
				public TarkovApplication.GClass2301 gclass2301_0;

				// Token: 0x04012AA0 RID: 76448
				public LocationSettingsClass.Location location;

				// Token: 0x04012AA1 RID: 76449
				public HideoutGame localGame;
			}

			// Token: 0x02003A4C RID: 14924
			[CompilerGenerated]
			public class Class1486
			{
				// Token: 0x06016036 RID: 90166 RVA: 0x002689F6 File Offset: 0x00266BF6
				public void method_0(Result<ExitStatus, TimeSpan, MetricsClass> result)
				{
					this.class1485_0.gclass2301_0.TarkovApplication_0.method_52(this.class1485_0.gclass2301_0.Profile_0.Id, this.savageProfile, this.class1485_0.location, result);
				}

				// Token: 0x04012AA2 RID: 76450
				public Profile savageProfile;

				// Token: 0x04012AA3 RID: 76451
				public TarkovApplication.GClass2301.Class1485 class1485_0;
			}
		}

		// Token: 0x02002AAB RID: 10923
		public class GClass2302
		{
			// Token: 0x1700300C RID: 12300
			// (get) Token: 0x06012ABF RID: 76479 RVA: 0x00243287 File Offset: 0x00241487
			public bool GameExist
			{
				get
				{
					return this.NarrateGame_0 != null;
				}
			}

			// Token: 0x06012AC0 RID: 76480 RVA: 0x00243295 File Offset: 0x00241495
			public GClass2302(TarkovApplication application)
			{
				this.TarkovApplication_0 = application;
			}

			// Token: 0x06012AC1 RID: 76481 RVA: 0x0069165C File Offset: 0x0068F85C
			public Task Show(Profile.ETraderType vendor)
			{
				TarkovApplication.GClass2302.Struct371 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.gclass2302_0 = this;
				@struct.vendor = vendor;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.GClass2302.Struct371>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06012AC2 RID: 76482 RVA: 0x006916A8 File Offset: 0x0068F8A8
			public void method_0(Profile.ETraderType source)
			{
				this.Npcobject_0 = NPCObject.Get(source);
				this.Npcobject_0.GoIn(this.NarrateGame_0.PlayerOwner, this.NarrateGame_0.PlayerOwner.Player.CameraContainer.transform);
				this.method_2(source, this.Npcobject_0);
			}

			// Token: 0x06012AC3 RID: 76483 RVA: 0x002432AF File Offset: 0x002414AF
			public void method_1()
			{
				this.NarrateGameWorld_0 = null;
				this.LevelSettings_0 = null;
				this.NarrateGame_0 = null;
				UnityEngine.Debug.LogError("[Narrate] End");
			}

			// Token: 0x06012AC4 RID: 76484 RVA: 0x00691700 File Offset: 0x0068F900
			public Task Hide(bool withError = false)
			{
				UnityEngine.Debug.LogError("[Narrate] Hide");
				if (this.Npcobject_0 != null)
				{
					this.Npcobject_0.GoOut();
				}
				if (this.NarrateGame_0 != null)
				{
					BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
					if (instance != null)
					{
						instance.ToggleNarrate(false, 1f);
					}
					if (!withError)
					{
						this.TarkovApplication_0.mainMenuControllerClass.ShowMenuScreenSync();
					}
					this.NarrateGame_0.Hide();
				}
				return Task.CompletedTask;
			}

			// Token: 0x06012AC5 RID: 76485 RVA: 0x00691778 File Offset: 0x0068F978
			public Task Unload()
			{
				TarkovApplication.GClass2302.Struct372 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.gclass2302_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<TarkovApplication.GClass2302.Struct372>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06012AC6 RID: 76486 RVA: 0x006917BC File Offset: 0x0068F9BC
			public void method_2(Profile.ETraderType source, NPCObject npc)
			{
				MongoID mongoID = Profile.TraderInfo.TraderTypeToId[source];
				Profile profile = ItemUiContext.Instance.Session.Profile;
				MainMenuControllerClass mainMenuControllerClass = this.TarkovApplication_0.mainMenuControllerClass;
				int num;
				AbstractQuestControllerClass questController;
				InventoryController inventoryController;
				GClass3619 gclass;
				if (Singleton<AbstractGame>.Instantiated)
				{
					if ((num = (Singleton<AbstractGame>.Instance.InRaid ? 1 : 0)) != 0)
					{
						Player myPlayer = GamePlayerOwner.MyPlayer;
						questController = myPlayer.AbstractQuestControllerClass;
						inventoryController = myPlayer.InventoryController;
						gclass = (GClass3619)myPlayer.GClass3617_0;
						goto IL_76;
					}
				}
				else
				{
					num = 0;
				}
				questController = mainMenuControllerClass.QuestController;
				inventoryController = mainMenuControllerClass.InventoryController;
				gclass = mainMenuControllerClass.DialogController;
				IL_76:
				GInterface462 animationController = new GClass3668(npc, gclass);
				if (num != 0)
				{
					new TraderDialogScreen.BTRDialogClass(profile, mongoID, questController, inventoryController, animationController, gclass, null).ShowScreen(EScreenState.Queued);
				}
				else
				{
					mainMenuControllerClass.ShowTraderDialogScreen(mongoID, null, animationController);
				}
				gclass.OnActionFinished -= this.method_3;
				gclass.OnActionFinished += this.method_3;
			}

			// Token: 0x06012AC7 RID: 76487 RVA: 0x002432D0 File Offset: 0x002414D0
			public void method_3(GClass3629 dialogAction)
			{
				if (dialogAction is GClass3643)
				{
					this.Hide(false);
				}
			}

			// Token: 0x06012AC9 RID: 76489 RVA: 0x002432EE File Offset: 0x002414EE
			[CompilerGenerated]
			public void method_4()
			{
				Singleton<GameWorld>.Release(this.NarrateGameWorld_0);
				Singleton<GInterface169>.Release(this.NarrateGameWorld_0);
				UnityEngine.Object.Destroy(this.NarrateGameWorld_0.gameObject);
			}

			// Token: 0x0400F233 RID: 62003
			public static GClass2342 Scenes = new GClass2342();

			// Token: 0x0400F234 RID: 62004
			[NonSerialized]
			public TarkovApplication TarkovApplication_0;

			// Token: 0x0400F235 RID: 62005
			[NonSerialized]
			public CompositeDisposableClass CompositeDisposableClass = new CompositeDisposableClass();

			// Token: 0x0400F236 RID: 62006
			[NonSerialized]
			public NarrateGame NarrateGame_0;

			// Token: 0x0400F237 RID: 62007
			[NonSerialized]
			public NarrateGameWorld NarrateGameWorld_0;

			// Token: 0x0400F238 RID: 62008
			[NonSerialized]
			public LevelSettings LevelSettings_0;

			// Token: 0x0400F239 RID: 62009
			[NonSerialized]
			public NPCObject Npcobject_0;
		}

		// Token: 0x02002AAC RID: 10924
		[CompilerGenerated]
		[Serializable]
		public class Class1487
		{
			// Token: 0x06012ACC RID: 76492 RVA: 0x0024332A File Offset: 0x0024152A
			public void method_0()
			{
				MonoBehaviourSingleton<PreloaderUI>.Instance.CloseErrorScreen();
				Application.Quit();
			}

			// Token: 0x06012ACD RID: 76493 RVA: 0x006918AC File Offset: 0x0068FAAC
			public void method_1()
			{
				if (CurrentScreenSingletonClass.Instance.CheckCurrentScreen(EEftScreenType.Reconnect))
				{
					if (MonoBehaviourSingleton<LoginUI>.Instantiated)
					{
						MonoBehaviourSingleton<LoginUI>.Instance.gameObject.SetActive(true);
					}
					ProfileLoadingScreen.GClass3884 gclass = new ProfileLoadingScreen.GClass3884();
					gclass.ShowScreen(EScreenState.Root);
					gclass.SetLivingStatus(true);
					MonoBehaviourSingleton<PreloaderUI>.Instance.SetLoaderStatus(true);
				}
				MonoBehaviourSingleton<PreloaderUI>.Instance.FadeBlackScreen(1f, -1f);
			}

			// Token: 0x06012ACE RID: 76494 RVA: 0x0024333B File Offset: 0x0024153B
			public void method_2()
			{
			}

			// Token: 0x06012ACF RID: 76495 RVA: 0x0024333D File Offset: 0x0024153D
			public Task method_3(string x)
			{
				return GClass2288.UnloadScene(x, null);
			}

			// Token: 0x0400F23A RID: 62010
			public static readonly TarkovApplication.Class1487 class1487_0 = new TarkovApplication.Class1487();

			// Token: 0x0400F23B RID: 62011
			public static Action action_0;

			// Token: 0x0400F23C RID: 62012
			public static Action action_1;

			// Token: 0x0400F23D RID: 62013
			public static Action action_2;

			// Token: 0x0400F23E RID: 62014
			public static Func<string, Task> func_0;
		}

		// Token: 0x02002AAD RID: 10925
		[CompilerGenerated]
		public class Class1488
		{
			// Token: 0x06012AD1 RID: 76497 RVA: 0x00691910 File Offset: 0x0068FB10
			public void method_0()
			{
				this.tarkovApplication_0.method_52(this.profileId, this.savageProfile, this.location, new Result<ExitStatus, TimeSpan, MetricsClass>
				{
					Error = "matching failed"
				});
			}

			// Token: 0x0400F23F RID: 62015
			public TarkovApplication tarkovApplication_0;

			// Token: 0x0400F240 RID: 62016
			public string profileId;

			// Token: 0x0400F241 RID: 62017
			public Profile savageProfile;

			// Token: 0x0400F242 RID: 62018
			public LocationSettingsClass.Location location;
		}

		// Token: 0x02002AAE RID: 10926
		[CompilerGenerated]
		public class Class1489
		{
			// Token: 0x06012AD3 RID: 76499 RVA: 0x00691950 File Offset: 0x0068FB50
			public void method_0()
			{
				this.class1488_0.tarkovApplication_0.method_52(this.class1488_0.profileId, this.class1488_0.savageProfile, this.class1488_0.location, new Result<ExitStatus, TimeSpan, MetricsClass>
				{
					Error = this.e.Message
				});
			}

			// Token: 0x0400F243 RID: 62019
			public TaskCanceledException e;

			// Token: 0x0400F244 RID: 62020
			public TarkovApplication.Class1488 class1488_0;
		}

		// Token: 0x02002AAF RID: 10927
		[CompilerGenerated]
		public class Class1490
		{
			// Token: 0x06012AD5 RID: 76501 RVA: 0x0024335E File Offset: 0x0024155E
			public bool method_0(ProfileStatusClass status)
			{
				return status.profileid == this.profileId;
			}

			// Token: 0x0400F245 RID: 62021
			public string profileId;
		}

		// Token: 0x02002AB0 RID: 10928
		[CompilerGenerated]
		public class Class1491
		{
			// Token: 0x06012AD7 RID: 76503 RVA: 0x006919AC File Offset: 0x0068FBAC
			public void method_0()
			{
				this.tarkovApplication_0.Logger.LogDebug("TRACE-NetworkGameCreate 6", Array.Empty<object>());
				CurrentScreenSingletonClass.Instance.CloseAllScreensForced();
				UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
				MainMenuControllerClass mainMenuControllerClass = this.tarkovApplication_0.mainMenuControllerClass;
				if (mainMenuControllerClass != null)
				{
					mainMenuControllerClass.Unsubscribe();
				}
				this.tarkovApplication_0.BundleLock.MaxConcurrentOperations = 1;
				this.gameWorld.OnGameStarted();
			}

			// Token: 0x06012AD8 RID: 76504 RVA: 0x00243379 File Offset: 0x00241579
			public void method_1(Result<ExitStatus, TimeSpan, MetricsClass> result)
			{
				this.tarkovApplication_0.method_52(this.profileStatus.profileid, this.savageProfile, this.location, result);
			}

			// Token: 0x06012AD9 RID: 76505 RVA: 0x0024339E File Offset: 0x0024159E
			public void method_2()
			{
				this.game.OnMatchingStatusChanged -= this.method_6;
			}

			// Token: 0x06012ADA RID: 76506 RVA: 0x002433B7 File Offset: 0x002415B7
			public void method_3()
			{
				Singleton<AbstractGame>.Release(this.game);
			}

			// Token: 0x06012ADB RID: 76507 RVA: 0x00691A20 File Offset: 0x0068FC20
			public void method_4()
			{
				this.tarkovApplication_0.MatchmakerPlayerControllerClass.UpdateMatchingStatus("Awaiting server response...", null);
			}

			// Token: 0x06012ADC RID: 76508 RVA: 0x002433C4 File Offset: 0x002415C4
			public void method_5()
			{
				this.session.OnStatusChanged -= this.method_6;
			}

			// Token: 0x06012ADD RID: 76509 RVA: 0x002433DD File Offset: 0x002415DD
			public void method_6(string status, float? progress)
			{
				this.tarkovApplication_0.MatchmakerPlayerControllerClass.UpdateMatchingStatus(status, progress);
			}

			// Token: 0x0400F246 RID: 62022
			public TarkovApplication tarkovApplication_0;

			// Token: 0x0400F247 RID: 62023
			public ClientGameWorld gameWorld;

			// Token: 0x0400F248 RID: 62024
			public ProfileStatusClass profileStatus;

			// Token: 0x0400F249 RID: 62025
			public Profile savageProfile;

			// Token: 0x0400F24A RID: 62026
			public LocationSettingsClass.Location location;

			// Token: 0x0400F24B RID: 62027
			public EftNetworkGame game;

			// Token: 0x0400F24C RID: 62028
			public NetworkGameSession session;
		}

		// Token: 0x02002AB1 RID: 10929
		[CompilerGenerated]
		public class Class1492
		{
			// Token: 0x06012ADF RID: 76511 RVA: 0x002433F9 File Offset: 0x002415F9
			public void method_0(Result<ExitStatus, TimeSpan, MetricsClass> result)
			{
				this.tarkovApplication_0.method_52(this.profile.Id, this.savageProfile, this.location, result);
			}

			// Token: 0x06012AE0 RID: 76512 RVA: 0x0024341E File Offset: 0x0024161E
			public void method_1()
			{
				Singleton<AbstractGame>.Release(this.localGame);
			}

			// Token: 0x0400F24D RID: 62029
			public TarkovApplication tarkovApplication_0;

			// Token: 0x0400F24E RID: 62030
			public Profile profile;

			// Token: 0x0400F24F RID: 62031
			public Profile savageProfile;

			// Token: 0x0400F250 RID: 62032
			public LocationSettingsClass.Location location;

			// Token: 0x0400F251 RID: 62033
			public LocalGame localGame;
		}

		// Token: 0x02002AB2 RID: 10930
		[CompilerGenerated]
		public class Class1493
		{
			// Token: 0x06012AE2 RID: 76514 RVA: 0x00243433 File Offset: 0x00241633
			public bool method_0(LocationSettingsClass.Location loc)
			{
				return loc.Id == this.locationId;
			}

			// Token: 0x0400F252 RID: 62034
			public string locationId;
		}

		// Token: 0x02002AB3 RID: 10931
		[CompilerGenerated]
		public class Class1494
		{
			// Token: 0x06012AE4 RID: 76516 RVA: 0x0024344E File Offset: 0x0024164E
			public bool method_0(LocationSettingsClass.Location v)
			{
				return v.Id.ToLower().Contains(this.gameMap.ToLower());
			}

			// Token: 0x0400F253 RID: 62035
			public string gameMap;
		}

		// Token: 0x02002AB4 RID: 10932
		[CompilerGenerated]
		public class Class1495
		{
			// Token: 0x06012AE6 RID: 76518 RVA: 0x00243473 File Offset: 0x00241673
			public void method_0()
			{
				TarkovApplication.smethod_1();
				this.context.OnClose -= this.method_0;
			}

			// Token: 0x0400F254 RID: 62036
			public GClass3835 context;
		}

		// Token: 0x02002AB5 RID: 10933
		[CompilerGenerated]
		public class Class1496
		{
			// Token: 0x0400F255 RID: 62037
			public bool isLeaving;

			// Token: 0x0400F256 RID: 62038
			public TarkovApplication tarkovApplication_0;

			// Token: 0x0400F257 RID: 62039
			public bool isPet;

			// Token: 0x0400F258 RID: 62040
			public bool isMatching;
		}

		// Token: 0x02002AB6 RID: 10934
		[CompilerGenerated]
		public class Class1497
		{
			// Token: 0x06012AE9 RID: 76521 RVA: 0x002434A1 File Offset: 0x002416A1
			public void method_0(Result<ProfileStatusClass[]> _)
			{
				this.refreshed = true;
				this.class1496_0.isLeaving = this.class1496_0.tarkovApplication_0.method_29(out this.class1496_0.isPet, this.class1496_0.isMatching);
			}

			// Token: 0x0400F259 RID: 62041
			public bool refreshed;

			// Token: 0x0400F25A RID: 62042
			public TarkovApplication.Class1496 class1496_0;
		}

		// Token: 0x02002AB7 RID: 10935
		[CompilerGenerated]
		public class Class1498
		{
			// Token: 0x06012AEB RID: 76523 RVA: 0x002434E3 File Offset: 0x002416E3
			public bool method_0(LocationSettingsClass.Location loc)
			{
				return loc.Id == this.profileStatus.location;
			}

			// Token: 0x06012AEC RID: 76524 RVA: 0x00691A4C File Offset: 0x0068FC4C
			public void method_1()
			{
				TarkovApplication.Class1498.Struct373 @struct;
				@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
				@struct.class1498_0 = this;
				@struct.int_0 = -1;
				@struct.asyncVoidMethodBuilder_0.Start<TarkovApplication.Class1498.Struct373>(ref @struct);
			}

			// Token: 0x06012AED RID: 76525 RVA: 0x00691A84 File Offset: 0x0068FC84
			public void method_2()
			{
				TarkovApplication.Class1500 @class = new TarkovApplication.Class1500();
				@class.class1498_0 = this;
				MonoBehaviourSingleton<PreloaderUI>.Instance.StartBlackScreenShow(1f, 1f, new Action(TarkovApplication.Class1487.class1487_0.method_1));
				@class.unloadNarrate = this.tarkovApplication_0.NarrateControllerAccess.Unload();
				@class.unloadHideout = this.tarkovApplication_0.HideoutControllerAccess.UnloadHideout();
				this.tarkovApplication_0.Session.AbortMatching(this.isPet, new Callback(@class.method_0));
				this.tarkovApplication_0.mainMenuControllerClass.StopAfkMonitor();
			}

			// Token: 0x06012AEE RID: 76526 RVA: 0x002434FB File Offset: 0x002416FB
			public void method_3()
			{
				this.tarkovApplication_0.method_54().HandleExceptions();
			}

			// Token: 0x06012AEF RID: 76527 RVA: 0x0024350D File Offset: 0x0024170D
			public void method_4()
			{
				this.tarkovApplication_0.LoadLoginScenes().HandleExceptions();
			}

			// Token: 0x0400F25B RID: 62043
			public ProfileStatusClass profileStatus;

			// Token: 0x0400F25C RID: 62044
			public TarkovApplication tarkovApplication_0;

			// Token: 0x0400F25D RID: 62045
			public bool isPet;

			// Token: 0x0400F25E RID: 62046
			public Profile savageProfile;

			// Token: 0x0400F25F RID: 62047
			public Action action_0;

			// Token: 0x02003A57 RID: 14935
			[StructLayout(LayoutKind.Auto)]
			public struct Struct373 : IAsyncStateMachine
			{
				// Token: 0x0601604B RID: 90187 RVA: 0x00736018 File Offset: 0x00734218
				public void MoveNext()
				{
					int num = this.int_0;
					TarkovApplication.Class1498 @class = this.class1498_0;
					try
					{
						if (num != 0)
						{
							@class.tarkovApplication_0.mainMenuControllerClass.StopAfkMonitor();
							@class.tarkovApplication_0.MatchmakerPlayerControllerClass.UpdateMatchmakerSettings();
							@class.tarkovApplication_0.MatchmakerPlayerControllerClass.StartSearchingForGame();
						}
						try
						{
							TaskAwaiter taskAwaiter_;
							if (num != 0)
							{
								taskAwaiter_ = @class.tarkovApplication_0.method_34(@class.profileStatus.profileid, @class.isPet, @class.savageProfile, true, false).GetAwaiter();
								if (!taskAwaiter_.IsCompleted)
								{
									this.int_0 = 0;
									this.TaskAwaiter_0 = taskAwaiter_;
									this.asyncVoidMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter, TarkovApplication.Class1498.Struct373>(ref taskAwaiter_, ref this);
									return;
								}
							}
							else
							{
								taskAwaiter_ = this.TaskAwaiter_0;
								this.TaskAwaiter_0 = default(TaskAwaiter);
								this.int_0 = -1;
							}
							taskAwaiter_.GetResult();
						}
						catch (Exception e)
						{
							@class.tarkovApplication_0.method_39("Reconnecting to the game", e);
						}
					}
					catch (Exception exception)
					{
						this.int_0 = -2;
						this.asyncVoidMethodBuilder_0.SetException(exception);
						return;
					}
					this.int_0 = -2;
					this.asyncVoidMethodBuilder_0.SetResult();
				}

				// Token: 0x0601604C RID: 90188 RVA: 0x00268AC0 File Offset: 0x00266CC0
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncVoidMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012AE4 RID: 76516
				public int int_0;

				// Token: 0x04012AE5 RID: 76517
				public AsyncVoidMethodBuilder asyncVoidMethodBuilder_0;

				// Token: 0x04012AE6 RID: 76518
				public TarkovApplication.Class1498 class1498_0;

				// Token: 0x04012AE7 RID: 76519
				[NonSerialized]
				public TaskAwaiter TaskAwaiter_0;
			}
		}

		// Token: 0x02002AB8 RID: 10936
		[CompilerGenerated]
		public class Class1499
		{
			// Token: 0x06012AF1 RID: 76529 RVA: 0x00243527 File Offset: 0x00241727
			public void method_0()
			{
				this.reconnectionScreenController.ShowScreen(EScreenState.Queued);
			}

			// Token: 0x0400F260 RID: 62048
			public ReconnectionScreen.GClass3885 reconnectionScreenController;

			// Token: 0x0400F261 RID: 62049
			public TarkovApplication.Class1498 class1498_0;
		}

		// Token: 0x02002AB9 RID: 10937
		[CompilerGenerated]
		public class Class1500
		{
			// Token: 0x06012AF3 RID: 76531 RVA: 0x00691B30 File Offset: 0x0068FD30
			public void method_0(IResult result)
			{
				TarkovApplication.Class1500.Struct374 @struct;
				@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
				@struct.class1500_0 = this;
				@struct.result = result;
				@struct.int_0 = -1;
				@struct.asyncVoidMethodBuilder_0.Start<TarkovApplication.Class1500.Struct374>(ref @struct);
			}

			// Token: 0x0400F262 RID: 62050
			public Task unloadNarrate;

			// Token: 0x0400F263 RID: 62051
			public Task unloadHideout;

			// Token: 0x0400F264 RID: 62052
			public TarkovApplication.Class1498 class1498_0;

			// Token: 0x02003A58 RID: 14936
			[StructLayout(LayoutKind.Auto)]
			public struct Struct374 : IAsyncStateMachine
			{
				// Token: 0x0601604D RID: 90189 RVA: 0x00736140 File Offset: 0x00734340
				public void MoveNext()
				{
					int num = this.int_0;
					TarkovApplication.Class1500 @class = this.class1500_0;
					try
					{
						TaskAwaiter taskAwaiter_;
						if (num > 1)
						{
							if (num == 2)
							{
								taskAwaiter_ = this.TaskAwaiter_0;
								this.TaskAwaiter_0 = default(TaskAwaiter);
								this.int_0 = -1;
								goto IL_145;
							}
						}
						try
						{
							if (num != 0)
							{
								if (num == 1)
								{
									taskAwaiter_ = this.TaskAwaiter_0;
									this.TaskAwaiter_0 = default(TaskAwaiter);
									this.int_0 = -1;
									goto IL_F2;
								}
								taskAwaiter_ = @class.unloadNarrate.GetAwaiter();
								if (!taskAwaiter_.IsCompleted)
								{
									this.int_0 = 0;
									this.TaskAwaiter_0 = taskAwaiter_;
									this.asyncVoidMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter, TarkovApplication.Class1500.Struct374>(ref taskAwaiter_, ref this);
									return;
								}
							}
							else
							{
								taskAwaiter_ = this.TaskAwaiter_0;
								this.TaskAwaiter_0 = default(TaskAwaiter);
								this.int_0 = -1;
							}
							taskAwaiter_.GetResult();
							taskAwaiter_ = @class.unloadHideout.GetAwaiter();
							if (!taskAwaiter_.IsCompleted)
							{
								this.int_0 = 1;
								this.TaskAwaiter_0 = taskAwaiter_;
								this.asyncVoidMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter, TarkovApplication.Class1500.Struct374>(ref taskAwaiter_, ref this);
								return;
							}
							IL_F2:
							taskAwaiter_.GetResult();
						}
						catch (Exception exception)
						{
							UnityEngine.Debug.LogException(exception);
						}
						taskAwaiter_ = @class.class1498_0.tarkovApplication_0.method_30(false).GetAwaiter();
						if (!taskAwaiter_.IsCompleted)
						{
							this.int_0 = 2;
							this.TaskAwaiter_0 = taskAwaiter_;
							this.asyncVoidMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter, TarkovApplication.Class1500.Struct374>(ref taskAwaiter_, ref this);
							return;
						}
						IL_145:
						taskAwaiter_.GetResult();
						if (MonoBehaviourSingleton<LoginUI>.Instantiated)
						{
							MonoBehaviourSingleton<LoginUI>.Instance.gameObject.SetActive(false);
						}
						TarkovApplication tarkovApplication_ = @class.class1498_0.tarkovApplication_0;
						IResult result = this.result;
						Action callback;
						if ((callback = @class.class1498_0.action_0) == null)
						{
							callback = (@class.class1498_0.action_0 = new Action(@class.class1498_0.method_3));
						}
						tarkovApplication_.method_40(result, callback);
					}
					catch (Exception exception2)
					{
						this.int_0 = -2;
						this.asyncVoidMethodBuilder_0.SetException(exception2);
						return;
					}
					this.int_0 = -2;
					this.asyncVoidMethodBuilder_0.SetResult();
				}

				// Token: 0x0601604E RID: 90190 RVA: 0x00268ACE File Offset: 0x00266CCE
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncVoidMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012AE8 RID: 76520
				public int int_0;

				// Token: 0x04012AE9 RID: 76521
				public AsyncVoidMethodBuilder asyncVoidMethodBuilder_0;

				// Token: 0x04012AEA RID: 76522
				public TarkovApplication.Class1500 class1500_0;

				// Token: 0x04012AEB RID: 76523
				public IResult result;

				// Token: 0x04012AEC RID: 76524
				[NonSerialized]
				public TaskAwaiter TaskAwaiter_0;
			}
		}

		// Token: 0x02002ABA RID: 10938
		[CompilerGenerated]
		public class Class1501
		{
			// Token: 0x06012AF5 RID: 76533 RVA: 0x00691B70 File Offset: 0x0068FD70
			public void method_0()
			{
				if (!this.tarkovApplication_0.MatchmakerPlayerControllerClass.MatchingAbortAvailability)
				{
					return;
				}
				if (!this.tarkovApplication_0._raidSettings.Local)
				{
					this.tarkovApplication_0.Session.AbortMatching(this.isPet, new Callback(this.method_1));
				}
				this.tarkovApplication_0.MatchmakerPlayerControllerClass.UpdateMatchingStatus("Leaving the game...", null);
				this.tarkovApplication_0.MatchmakerPlayerControllerClass.MatchingAbortAvailability = false;
				this.cancellationToken.Cancel();
			}

			// Token: 0x06012AF6 RID: 76534 RVA: 0x00243545 File Offset: 0x00241745
			public void method_1(IResult result)
			{
				this.tarkovApplication_0.method_40(result, new Action(TarkovApplication.Class1487.class1487_0.method_2));
			}

			// Token: 0x0400F265 RID: 62053
			public TarkovApplication tarkovApplication_0;

			// Token: 0x0400F266 RID: 62054
			public bool isPet;

			// Token: 0x0400F267 RID: 62055
			public CancellationTokenSource cancellationToken;
		}

		// Token: 0x02002ABB RID: 10939
		[CompilerGenerated]
		public class Class1502
		{
			// Token: 0x06012AF8 RID: 76536 RVA: 0x0024357A File Offset: 0x0024177A
			public void method_0()
			{
				this.tarkovApplication_0.method_54().HandleExceptions();
			}

			// Token: 0x06012AF9 RID: 76537 RVA: 0x00691C00 File Offset: 0x0068FE00
			public bool method_1(Exception x)
			{
				if (!(x is OperationCanceledException))
				{
					GException1 gexception = x as GException1;
					if (gexception != null)
					{
						this.tarkovApplication_0.Logger.LogInfo(string.Format("{0} aborted. ErrorCode: {1}", this.matchingName, gexception.Code), Array.Empty<object>());
						this.handled = true;
					}
				}
				else
				{
					this.tarkovApplication_0.Logger.LogInfo(this.matchingName + " cancelled.", Array.Empty<object>());
					this.handled = true;
				}
				return this.handled;
			}

			// Token: 0x0400F268 RID: 62056
			public TarkovApplication tarkovApplication_0;

			// Token: 0x0400F269 RID: 62057
			public string matchingName;

			// Token: 0x0400F26A RID: 62058
			public bool handled;
		}

		// Token: 0x02002ABC RID: 10940
		[CompilerGenerated]
		public class Class1503
		{
			// Token: 0x06012AFB RID: 76539 RVA: 0x00243594 File Offset: 0x00241794
			public void method_0(LoadingProgressStruct p)
			{
				this.tarkovApplication_0.MatchmakerPlayerControllerClass.UpdateMatchingStatus("Loading objects...", new float?(p.Progress));
			}

			// Token: 0x06012AFC RID: 76540 RVA: 0x002435B6 File Offset: 0x002417B6
			public bool method_1(Exception x)
			{
				bool flag = x is OperationCanceledException;
				if (flag)
				{
					this.cancellationTokenSource.Cancel();
				}
				return flag;
			}

			// Token: 0x0400F26B RID: 62059
			public TarkovApplication tarkovApplication_0;

			// Token: 0x0400F26C RID: 62060
			public CancellationTokenSource cancellationTokenSource;
		}

		// Token: 0x02002ABD RID: 10941
		[CompilerGenerated]
		public class Class1504
		{
			// Token: 0x06012AFE RID: 76542 RVA: 0x002435D7 File Offset: 0x002417D7
			public bool method_0(Exception x)
			{
				bool flag = x is OperationCanceledException;
				if (flag)
				{
					this.cancellationTokenSource.Cancel();
				}
				return flag;
			}

			// Token: 0x0400F26D RID: 62061
			public CancellationTokenSource cancellationTokenSource;
		}

		// Token: 0x02002ABE RID: 10942
		[CompilerGenerated]
		public class Class1505
		{
			// Token: 0x06012B00 RID: 76544 RVA: 0x002435F8 File Offset: 0x002417F8
			public void method_0(LoadingProgressStruct pr)
			{
				this.tarkovApplication_0.MatchmakerPlayerControllerClass.UpdateMatchingStatus(pr.Stage.ToString(), new float?(pr.Progress));
			}

			// Token: 0x06012B01 RID: 76545 RVA: 0x00243627 File Offset: 0x00241827
			public void method_1(float pr)
			{
				this.tarkovApplication_0.MatchmakerPlayerControllerClass.UpdateMatchingStatus("Map loading...", new float?(pr));
				if (pr > 0.85f)
				{
					Class1523.ReadyToMatching = true;
				}
			}

			// Token: 0x06012B02 RID: 76546 RVA: 0x00243652 File Offset: 0x00241852
			public void method_2(float totalProgress)
			{
				this.totalCacheProgress = totalProgress;
				this.tarkovApplication_0.MatchmakerPlayerControllerClass.UpdateMatchingStatus("Caching data...", new float?(this.totalCacheProgress));
			}

			// Token: 0x06012B03 RID: 76547 RVA: 0x0024367B File Offset: 0x0024187B
			public void method_3(float pr)
			{
				this.cacheProgressAggregator.UpdateProgress(0, pr);
			}

			// Token: 0x06012B04 RID: 76548 RVA: 0x0024368A File Offset: 0x0024188A
			public void method_4(float pr)
			{
				this.cacheProgressAggregator.UpdateProgress(1, pr);
			}

			// Token: 0x0400F26E RID: 62062
			public TarkovApplication tarkovApplication_0;

			// Token: 0x0400F26F RID: 62063
			public float totalCacheProgress;

			// Token: 0x0400F270 RID: 62064
			public GClass948<float> cacheProgressAggregator;
		}

		// Token: 0x02002ABF RID: 10943
		[CompilerGenerated]
		public class Class1506
		{
			// Token: 0x06012B06 RID: 76550 RVA: 0x002436A1 File Offset: 0x002418A1
			public void method_0()
			{
				Singleton<GameWorld>.Release(this.gameWorldCached);
				Singleton<GInterface169>.Release(this.gameWorldCached);
				UnityEngine.Object.Destroy(this.gameWorldCached.gameObject);
			}

			// Token: 0x0400F271 RID: 62065
			public ClientGameWorld gameWorldCached;
		}
	}
}
