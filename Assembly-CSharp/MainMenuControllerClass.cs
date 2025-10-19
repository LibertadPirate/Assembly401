using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Bots;
using EFT.Communications;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Chat;
using EFT.UI.Map;
using EFT.UI.Matchmaker;
using EFT.UI.Ragfair;
using EFT.UI.Screens;
using EFT.UI.Settings;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

// Token: 0x0200122E RID: 4654
public class MainMenuControllerClass : Operation, NotifierView.GInterface484
{
	// Token: 0x0600926F RID: 37487 RVA: 0x004B4644 File Offset: 0x004B2844
	public static Task<MainMenuControllerClass> Execute(IBackendInterface<ISession> backEnd, string matchingVersion, EnvironmentUI environmentUI, MenuUI menuUI, CommonUI commonUI, PreloaderUI preloaderUI, RaidSettings raidSettings, TarkovApplication.GClass2301 hideoutController, TarkovApplication.GClass2302 narrateController, Action onLogoutPressed, Action reconnectAction)
	{
		MainMenuControllerClass.Struct434 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<MainMenuControllerClass>.Create();
		@struct.backEnd = backEnd;
		@struct.matchingVersion = matchingVersion;
		@struct.environmentUI = environmentUI;
		@struct.menuUI = menuUI;
		@struct.commonUI = commonUI;
		@struct.preloaderUI = preloaderUI;
		@struct.raidSettings = raidSettings;
		@struct.hideoutController = hideoutController;
		@struct.narrateController = narrateController;
		@struct.onLogoutPressed = onLogoutPressed;
		@struct.reconnectAction = reconnectAction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Struct434>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009270 RID: 37488 RVA: 0x004B46E0 File Offset: 0x004B28E0
	public MainMenuControllerClass(IBackendInterface<ISession> backEnd, string matchingVersion, EnvironmentUI environmentUI, MenuUI menuUI, CommonUI commonUI, PreloaderUI preloaderUI, RaidSettings raidSettings, TarkovApplication.GClass2301 hideoutController, TarkovApplication.GClass2302 narrateController, Action onLogoutPressed, Action reconnectAction)
	{
		this.Ginterface36_0 = backEnd;
		this.ISession = backEnd.Session;
		this.Profile_0 = this.ISession.Profile;
		this.MenuUI_0 = menuUI;
		this.CommonUI_0 = commonUI;
		this.PreloaderUI_0 = preloaderUI;
		this.RaidSettings_0 = raidSettings;
		this.RaidSettings_1 = raidSettings.Clone();
		this.Gclass2301_0 = hideoutController;
		this.Gclass2302_0 = narrateController;
		this.Action_1 = onLogoutPressed;
		this.Action_0 = reconnectAction;
		this.EnvironmentUI_0 = environmentUI;
		this.String_3 = matchingVersion;
		this.MatchmakerPlayerControllerClass = new MatchmakerPlayerControllerClass(this.ISession, this.RaidSettings_0, this.ISession.SocialNetwork, this.Action_0 == null);
	}

	// Token: 0x1400022A RID: 554
	// (add) Token: 0x06009271 RID: 37489 RVA: 0x004B47C0 File Offset: 0x004B29C0
	// (remove) Token: 0x06009272 RID: 37490 RVA: 0x004B47F8 File Offset: 0x004B29F8
	public event Action<ESessionMode> OnSessionModeToggle
	{
		[CompilerGenerated]
		add
		{
			Action<ESessionMode> action = this.action_2;
			Action<ESessionMode> action2;
			do
			{
				action2 = action;
				Action<ESessionMode> value2 = (Action<ESessionMode>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<ESessionMode>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ESessionMode> action = this.action_2;
			Action<ESessionMode> action2;
			do
			{
				action2 = action;
				Action<ESessionMode> value2 = (Action<ESessionMode>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<ESessionMode>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400022B RID: 555
	// (add) Token: 0x06009273 RID: 37491 RVA: 0x004B4830 File Offset: 0x004B2A30
	// (remove) Token: 0x06009274 RID: 37492 RVA: 0x004B4868 File Offset: 0x004B2A68
	public event Action OnReadyToStartMatching
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700161F RID: 5663
	// (get) Token: 0x06009275 RID: 37493 RVA: 0x001D9FC7 File Offset: 0x001D81C7
	public HealthControllerClass HealthController
	{
		get
		{
			return this.HealthControllerClass;
		}
	}

	// Token: 0x17001620 RID: 5664
	// (get) Token: 0x06009276 RID: 37494 RVA: 0x001D9FCF File Offset: 0x001D81CF
	// (set) Token: 0x06009277 RID: 37495 RVA: 0x001D9FD7 File Offset: 0x001D81D7
	public GClass3388 InventoryController { get; set; }

	// Token: 0x17001621 RID: 5665
	// (get) Token: 0x06009278 RID: 37496 RVA: 0x001D9FE0 File Offset: 0x001D81E0
	// (set) Token: 0x06009279 RID: 37497 RVA: 0x001D9FE8 File Offset: 0x001D81E8
	public string GroupId { get; set; }

	// Token: 0x17001622 RID: 5666
	// (get) Token: 0x0600927A RID: 37498 RVA: 0x001D9FF1 File Offset: 0x001D81F1
	// (set) Token: 0x0600927B RID: 37499 RVA: 0x001D9FF9 File Offset: 0x001D81F9
	public EMatchingType MatchingType { get; set; }

	// Token: 0x17001623 RID: 5667
	// (get) Token: 0x0600927C RID: 37500 RVA: 0x001DA002 File Offset: 0x001D8202
	public MatchmakerPlayerControllerClass MatchmakerPlayersController
	{
		get
		{
			return this.MatchmakerPlayerControllerClass;
		}
	}

	// Token: 0x17001624 RID: 5668
	// (get) Token: 0x0600927D RID: 37501 RVA: 0x001DA00A File Offset: 0x001D820A
	public AbstractQuestControllerClass QuestController
	{
		get
		{
			return this.LocalQuestControllerClass;
		}
	}

	// Token: 0x17001625 RID: 5669
	// (get) Token: 0x0600927E RID: 37502 RVA: 0x001DA012 File Offset: 0x001D8212
	public GClass3619 DialogController
	{
		get
		{
			return this.Gclass3619_0;
		}
	}

	// Token: 0x17001626 RID: 5670
	// (get) Token: 0x0600927F RID: 37503 RVA: 0x001DA01A File Offset: 0x001D821A
	// (set) Token: 0x06009280 RID: 37504 RVA: 0x001DA022 File Offset: 0x001D8222
	public bool IsInSession
	{
		get
		{
			return this.Bool_0;
		}
		set
		{
			this.Bool_0 = value;
			if (!this.Bool_0)
			{
				return;
			}
			this.HealthControllerClass = null;
			if (this.Gclass2270_0 == null)
			{
				return;
			}
			this.Gclass2270_0.EndStatisticsSession();
			this.Gclass2270_0 = null;
		}
	}

	// Token: 0x06009281 RID: 37505 RVA: 0x004B48A0 File Offset: 0x004B2AA0
	public void method_0(EEftScreenType eftScreenType)
	{
		if (eftScreenType <= EEftScreenType.Hideout)
		{
			if (eftScreenType != EEftScreenType.MainMenu && eftScreenType != EEftScreenType.Hideout)
			{
				return;
			}
		}
		else
		{
			switch (eftScreenType)
			{
			case EEftScreenType.Traders:
			case EEftScreenType.FleaMarket:
			case EEftScreenType.Trader:
			case EEftScreenType.WeaponModding:
			case EEftScreenType.Handbook:
				break;
			case EEftScreenType.TraderDialog:
			case EEftScreenType.TransferItems:
			case EEftScreenType.OtherPlayerProfile:
				return;
			default:
				if (eftScreenType - EEftScreenType.SelectRaidSide > 1 && eftScreenType != EEftScreenType.MatchMakerAccept)
				{
					return;
				}
				break;
			}
		}
		this.method_1();
	}

	// Token: 0x06009282 RID: 37506 RVA: 0x004B48F8 File Offset: 0x004B2AF8
	public void method_1()
	{
		MainMenuControllerClass.Struct433 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<MainMenuControllerClass.Struct433>(ref @struct);
	}

	// Token: 0x06009283 RID: 37507 RVA: 0x001DA056 File Offset: 0x001D8256
	public void method_2()
	{
		Application.Quit();
	}

	// Token: 0x06009284 RID: 37508 RVA: 0x001DA05D File Offset: 0x001D825D
	public void StopAfkMonitor()
	{
		this.Gclass2303_0.Stop();
	}

	// Token: 0x06009285 RID: 37509 RVA: 0x001DA06A File Offset: 0x001D826A
	public IEnumerator method_3()
	{
		MainMenuControllerClass.Class1522 @class = new MainMenuControllerClass.Class1522(0);
		@class.MainMenuControllerClass = this;
		return @class;
	}

	// Token: 0x06009286 RID: 37510 RVA: 0x001DA079 File Offset: 0x001D8279
	public void OnProfileChangeApplied(ENotificationRequirements requirement)
	{
		if (requirement == ENotificationRequirements.ReturnToMainMenu)
		{
			this.ShowScreen(EMenuType.MainMenu, true);
			return;
		}
		if (requirement - ENotificationRequirements.ReloadProfile > 1)
		{
			return;
		}
		this.method_21().HandleExceptions();
	}

	// Token: 0x06009287 RID: 37511 RVA: 0x001DA09B File Offset: 0x001D829B
	public void method_4()
	{
		if (this.RaidSettings_0.RaidMode == ERaidMode.Online && this.RaidSettings_0.IsPmc)
		{
			this.method_51();
			return;
		}
		this.method_52();
	}

	// Token: 0x06009288 RID: 37512 RVA: 0x004B4930 File Offset: 0x004B2B30
	public Task method_5()
	{
		MainMenuControllerClass.Struct438 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Struct438>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009289 RID: 37513 RVA: 0x004B4974 File Offset: 0x004B2B74
	public Task method_6()
	{
		MainMenuControllerClass.Struct442 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Struct442>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600928A RID: 37514 RVA: 0x004B49B8 File Offset: 0x004B2BB8
	public void method_7(NotificationAbstractClass notification)
	{
		if (notification is GClass2481)
		{
			this.method_9().HandleExceptions();
			return;
		}
		GClass2504 gclass = notification as GClass2504;
		if (gclass == null)
		{
			return;
		}
		this.method_8(gclass);
	}

	// Token: 0x0600928B RID: 37515 RVA: 0x001DA0C4 File Offset: 0x001D82C4
	public void method_8(GClass2504 backendMessagePopupNotification)
	{
		ItemUiContext.Instance.ShowDelayTypeWindow(backendMessagePopupNotification.HeaderLocalized, backendMessagePopupNotification.DescriptionLocalized, backendMessagePopupNotification.ImageUrl, 0f);
	}

	// Token: 0x0600928C RID: 37516 RVA: 0x004B49EC File Offset: 0x004B2BEC
	public Task method_9()
	{
		MainMenuControllerClass.Struct437 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Struct437>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600928D RID: 37517 RVA: 0x004B4A30 File Offset: 0x004B2C30
	public void method_10()
	{
		MainMenuControllerClass.Struct439 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<MainMenuControllerClass.Struct439>(ref @struct);
	}

	// Token: 0x0600928E RID: 37518 RVA: 0x001DA0E7 File Offset: 0x001D82E7
	public void method_11(AbstractSkillClass skill)
	{
		NotificationManagerClass.DisplayNotification(new GClass2549(skill));
	}

	// Token: 0x0600928F RID: 37519 RVA: 0x004B4A68 File Offset: 0x004B2C68
	public void method_12(ISession session, Profile mainProfile, Profile scavProfile, GClass3388 mainController)
	{
		GClass3388 gclass = new GClass3388(session, scavProfile, mainProfile.Id);
		GClass2331.Bind(mainProfile, session, mainController, null);
		GClass2331.Bind(scavProfile, session, gclass, null);
		HealthControllerClass healthController = new HealthControllerClass(scavProfile.Health, gclass, mainProfile.Skills, false);
		ScavengerInventoryScreen.GClass3887 gclass2 = new ScavengerInventoryScreen.GClass3887(this.InventoryController, gclass, healthController, mainController.Inventory.Stash, session);
		if (!gclass2.HasItems)
		{
			this.method_13().HandleExceptions();
			return;
		}
		this.PreloaderUI_0.SetLoaderStatus(false);
		gclass2.OnShowNextScreen += this.method_64;
		gclass2.ShowScreen(EScreenState.Root);
	}

	// Token: 0x06009290 RID: 37520 RVA: 0x004B4B00 File Offset: 0x004B2D00
	public Task method_13()
	{
		MainMenuControllerClass.Struct443 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Struct443>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009291 RID: 37521 RVA: 0x004B4B44 File Offset: 0x004B2D44
	public Task method_14()
	{
		MainMenuControllerClass.Struct436 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Struct436>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009292 RID: 37522 RVA: 0x001DA0F4 File Offset: 0x001D82F4
	public bool method_15(GClass1405 preset)
	{
		if (!preset.SaveAsPreset)
		{
			return false;
		}
		if (preset.Item == null)
		{
			UnityEngine.Debug.LogError(string.Format("Preset item is null: {0}", preset));
			return false;
		}
		return this.InventoryController.Examined(preset.Item);
	}

	// Token: 0x06009293 RID: 37523 RVA: 0x001DA130 File Offset: 0x001D8330
	public void method_16(bool isActive, EBonusType bonusType)
	{
		if (bonusType > EBonusType.HealthRegeneration)
		{
			if (bonusType != EBonusType.StashSize && bonusType != EBonusType.StashRows)
			{
				return;
			}
			this.InventoryController.Inventory.Stash.UpdateBonuses(this.BonusController_0);
			return;
		}
		else
		{
			HealthControllerClass healthControllerClass = this.HealthControllerClass;
			if (healthControllerClass == null)
			{
				return;
			}
			healthControllerClass.RecalculateRegeneration();
			return;
		}
	}

	// Token: 0x06009294 RID: 37524 RVA: 0x001DA16C File Offset: 0x001D836C
	public void StoreProfile()
	{
		this.ISession.Profile.Health = this.HealthControllerClass.Store(null);
	}

	// Token: 0x06009295 RID: 37525 RVA: 0x004B4B88 File Offset: 0x004B2D88
	public void method_17(int errorCode, string error)
	{
		if (errorCode != 232 && errorCode != 214 && errorCode != 215 && errorCode != 504001 && errorCode != 505001)
		{
			if (errorCode != 507006)
			{
				if (MainMenuControllerClass.HashSet_0.Contains(errorCode))
				{
					MainMenuControllerClass.smethod_0(error.Localized(null));
					return;
				}
				UnityEngine.Debug.LogError("Inventory error from backend: " + error);
				string id = "Critical error";
				string id2 = error;
				if (error.Contains("Can't add production in stash"))
				{
					id = "no_free_space_title";
					id2 = "no_free_space_message";
				}
				this.method_19(id.Localized(null), id2.Localized(null));
				return;
			}
		}
	}

	// Token: 0x06009296 RID: 37526 RVA: 0x001DA18A File Offset: 0x001D838A
	public void method_18()
	{
		this.method_19("Critical error".Localized(null), "Inventory/CriticalErrorMessage");
	}

	// Token: 0x06009297 RID: 37527 RVA: 0x001DA1A2 File Offset: 0x001D83A2
	public void method_19(string title, string message)
	{
		this.PreloaderUI_0.ShowErrorScreen(title, message, new Action(this.method_67));
	}

	// Token: 0x06009298 RID: 37528 RVA: 0x004B4C30 File Offset: 0x004B2E30
	public void method_20(IInventoryWarning inventoryWarning)
	{
		if (EBackendErrorCode.TraderDisabled.EqualsToInt(inventoryWarning.ErrorCode))
		{
			CurrentScreenSingletonClass.Instance.TryReturnToRootScreen();
		}
		string str;
		string message;
		if (!inventoryWarning.TryGetMessage(out str, out message))
		{
			return;
		}
		if (MainMenuControllerClass.HashSet_0.Contains(inventoryWarning.ErrorCode))
		{
			MainMenuControllerClass.smethod_0(message);
			return;
		}
		this.PreloaderUI_0.ShowErrorScreen("Error".Localized(null) + ": " + str, message, null);
	}

	// Token: 0x06009299 RID: 37529 RVA: 0x004B4CA4 File Offset: 0x004B2EA4
	public Task method_21()
	{
		MainMenuControllerClass.Struct432 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Struct432>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600929A RID: 37530 RVA: 0x004B4CE8 File Offset: 0x004B2EE8
	public void ShowScreen(EMenuType screen, bool turnOn)
	{
		switch (screen)
		{
		case EMenuType.Play:
			this.method_44();
			return;
		case EMenuType.Player:
			this.method_29(EEftScreenType.Inventory, new Action(this.method_32));
			return;
		case (EMenuType)2:
			break;
		case EMenuType.Trade:
			this.method_30(new EEftScreenType[]
			{
				EEftScreenType.Trader,
				EEftScreenType.Traders
			}, new Action(this.method_41));
			return;
		case EMenuType.Chat:
			if (turnOn)
			{
				this.method_33();
				return;
			}
			this.CommonUI_0.ChatScreen.Close();
			return;
		case EMenuType.Handbook:
			this.method_29(EEftScreenType.Handbook, new Action(this.method_36));
			return;
		case EMenuType.Settings:
			this.method_29(EEftScreenType.Settings, new Action(this.method_35));
			return;
		case EMenuType.Exit:
		{
			string text = "UI/leave_game_confirmation_text".Localized(null);
			HideoutClass instance = Singleton<HideoutClass>.Instance;
			bool? flag;
			if (instance == null)
			{
				flag = null;
			}
			else
			{
				EnergyControllerClass energyController = instance.EnergyController;
				flag = ((energyController != null) ? new bool?(energyController.IsEnergyGenerationOn) : null);
			}
			bool? flag2 = flag;
			bool valueOrDefault = flag2.GetValueOrDefault();
			if (Singleton<HideoutClass>.Instantiated && valueOrDefault)
			{
				text = text + "\n<color=\"red\">" + "UI/Generator is working".Localized(null) + "</color>";
			}
			ItemUiContext.Instance.ShowMessageWindow(text, new Action(this.method_69), new Action(MainMenuControllerClass.Class1516.class1516_0.method_2), "UI/leave_game_confirmation_caption".Localized(null), 0f, false, TextAlignmentOptions.Center);
			return;
		}
		case EMenuType.Logout:
			this.method_61().HandleExceptions();
			return;
		case EMenuType.HideScreen:
			return;
		case EMenuType.EditBuild:
			this.method_29(EEftScreenType.EditBuild, new Action(this.method_68));
			return;
		case EMenuType.Hideout:
			if (turnOn)
			{
				this.method_24(null).HandleExceptions();
				return;
			}
			return;
		case EMenuType.Reconnect:
			this.Action_0();
			return;
		case EMenuType.RagFair:
			this.method_29(EEftScreenType.FleaMarket, new Action(this.method_42));
			return;
		case EMenuType.GoInRaid:
			this.method_4();
			return;
		case EMenuType.ToggleGameMode:
			this.method_23();
			return;
		case EMenuType.NewsHub:
			this.method_29(EEftScreenType.NewsHub, new Action(this.method_22));
			return;
		default:
			if (screen == EMenuType.MainMenu)
			{
				if (turnOn)
				{
					this.method_25().HandleExceptions();
					return;
				}
				return;
			}
			break;
		}
		throw new KeyNotFoundException();
	}

	// Token: 0x0600929B RID: 37531 RVA: 0x001DA1BD File Offset: 0x001D83BD
	public void method_22()
	{
		NewsHubScreen.GClass3882 gclass = new NewsHubScreen.GClass3882(this.NewsHubClass, this.ISession);
		gclass.OnClose += this.method_70;
		gclass.ShowScreen(EScreenState.Queued);
	}

	// Token: 0x0600929C RID: 37532 RVA: 0x004B4F1C File Offset: 0x004B311C
	public void method_23()
	{
		ESessionMode obj = (this.ISession.SessionMode == ESessionMode.Regular) ? ESessionMode.Pve : ESessionMode.Regular;
		Action<ESessionMode> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(obj);
	}

	// Token: 0x0600929D RID: 37533 RVA: 0x004B4F4C File Offset: 0x004B314C
	public Task method_24(EAreaType? area = null)
	{
		MainMenuControllerClass.Struct447 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.area = area;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Struct447>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600929E RID: 37534 RVA: 0x004B4F98 File Offset: 0x004B3198
	public Task method_25()
	{
		MainMenuControllerClass.Struct448 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Struct448>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600929F RID: 37535 RVA: 0x004B4FDC File Offset: 0x004B31DC
	public Task method_26()
	{
		MainMenuControllerClass.Struct435 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Struct435>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060092A0 RID: 37536 RVA: 0x004B5020 File Offset: 0x004B3220
	public Task method_27()
	{
		MainMenuControllerClass.Struct444 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Struct444>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060092A1 RID: 37537 RVA: 0x001DA1E8 File Offset: 0x001D83E8
	public void method_28()
	{
		this.MatchmakerPlayerControllerClass.SetProcessingReadyButtonPress(false);
		this.Bool_1 = false;
		CancellationTokenSource cancellationTokenSource_ = this.CancellationTokenSource_0;
		if (cancellationTokenSource_ != null)
		{
			cancellationTokenSource_.Cancel();
		}
		CancellationTokenSource cancellationTokenSource_2 = this.CancellationTokenSource_0;
		if (cancellationTokenSource_2 != null)
		{
			cancellationTokenSource_2.Dispose();
		}
		this.CancellationTokenSource_0 = null;
	}

	// Token: 0x060092A2 RID: 37538 RVA: 0x004B5064 File Offset: 0x004B3264
	public void OnBeingMatchedHandler()
	{
		this.PreloaderUI_0.NotifierView.SetProfileChangeHandlerState(this, false);
		LocalQuestControllerClass localQuestControllerClass = this.LocalQuestControllerClass;
		if (localQuestControllerClass != null)
		{
			localQuestControllerClass.Dispose();
		}
		AbstractAchievementControllerClass abstractAchievementControllerClass = this.AbstractAchievementControllerClass;
		if (abstractAchievementControllerClass != null)
		{
			abstractAchievementControllerClass.Dispose();
		}
		AbstractPrestigeControllerClass abstractPrestigeControllerClass = this.AbstractPrestigeControllerClass;
		if (abstractPrestigeControllerClass == null)
		{
			return;
		}
		abstractPrestigeControllerClass.Dispose();
	}

	// Token: 0x060092A3 RID: 37539 RVA: 0x004B50B8 File Offset: 0x004B32B8
	public void method_29(EEftScreenType eftScreenType, Action showAction)
	{
		CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
		if (instance.CheckCurrentScreen(eftScreenType))
		{
			instance.TryReturnToKeyScreen().HandleExceptions();
			return;
		}
		showAction();
	}

	// Token: 0x060092A4 RID: 37540 RVA: 0x004B50E8 File Offset: 0x004B32E8
	public void method_30(IEnumerable<EEftScreenType> eftScreenTypes, Action showAction)
	{
		CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
		foreach (EEftScreenType screenType in eftScreenTypes)
		{
			if (instance.CheckCurrentScreen(screenType))
			{
				instance.TryReturnToKeyScreen().HandleExceptions();
				return;
			}
		}
		showAction();
	}

	// Token: 0x060092A5 RID: 37541 RVA: 0x004B514C File Offset: 0x004B334C
	public InventoryScreen.GClass3871 method_31()
	{
		InventoryScreen.GClass3871 gclass;
		if (!this.MatchmakerPlayerControllerClass.IsSearchingForGame)
		{
			gclass = new InventoryScreen.GClass3872(this.ISession, this.HealthControllerClass, this.InventoryController, this.LocalQuestControllerClass, this.AbstractAchievementControllerClass, this.AbstractPrestigeControllerClass, this.InventoryController.Inventory.Stash, EInventoryTab.Gear);
		}
		else
		{
			gclass = new InventoryScreen.GClass3874(this.ISession, this.HealthControllerClass, this.InventoryController, this.LocalQuestControllerClass, this.AbstractAchievementControllerClass, this.InventoryController.Inventory.Stash, EInventoryTab.Gear);
		}
		gclass.OnClose += this.method_71;
		return gclass;
	}

	// Token: 0x060092A6 RID: 37542 RVA: 0x001DA226 File Offset: 0x001D8426
	public void method_32()
	{
		this.method_31().ShowScreen(EScreenState.Queued);
	}

	// Token: 0x060092A7 RID: 37543 RVA: 0x004B51EC File Offset: 0x004B33EC
	public void method_33()
	{
		MainMenuControllerClass.Class1518 @class = new MainMenuControllerClass.Class1518();
		@class.MainMenuControllerClass = this;
		@class.chatPanel = this.CommonUI_0.ChatScreen;
		ChatScreen chatPanel = @class.chatPanel;
		SocialNetworkClass socialNetwork = this.ISession.SocialNetwork;
		Profile profile = this.ISession.Profile;
		chatPanel.Show(socialNetwork, (profile != null) ? profile.Info : null, this.InventoryController, new Action<IEnumerable<ChatMessageClass>, DateTime?>(@class.method_0), new Action<string>(@class.method_1));
	}

	// Token: 0x060092A8 RID: 37544 RVA: 0x004B5264 File Offset: 0x004B3464
	public void method_34(IEnumerable<ChatMessageClass> messages, DateTime? expirationTime)
	{
		this.ISession.FlushOperationQueue();
		StashItemClass stash = this.InventoryController.Inventory.Stash;
		TransferItemsScreen.GClass3894 gclass = new TransferItemsScreen.GClass3894(messages.Where(new Func<ChatMessageClass, bool>(MainMenuControllerClass.Class1516.class1516_0.method_3)).ToList<ChatMessageClass>(), this.HealthControllerClass, this.InventoryController, stash, this.ISession, expirationTime);
		gclass.OnClose += this.method_72;
		gclass.ShowScreen(EScreenState.Queued);
	}

	// Token: 0x060092A9 RID: 37545 RVA: 0x004B52EC File Offset: 0x004B34EC
	public void method_35()
	{
		SettingsScreen.GClass3895 gclass;
		if (GClass2340.InRaid)
		{
			gclass = new SettingsScreen.GClass3896(this.ISession);
		}
		else if (this.MatchmakerPlayerControllerClass.IsSearchingForGame)
		{
			gclass = new SettingsScreen.GClass3897(this.ISession);
		}
		else
		{
			gclass = new SettingsScreen.GClass3895(this.ISession);
		}
		gclass.ShowScreen(EScreenState.Temporary);
	}

	// Token: 0x060092AA RID: 37546 RVA: 0x004B533C File Offset: 0x004B353C
	public void method_36()
	{
		if (this.ISession.Profile == null)
		{
			throw new Exception("Opening handbook screen with null profile");
		}
		HandbookScreen.GClass3862 gclass = new HandbookScreen.GClass3862(this.InventoryController, this.ISession, Singleton<HandbookClass>.Instance, this.HealthControllerClass);
		gclass.OnClose += this.method_73;
		gclass.ShowScreen(EScreenState.Temporary);
	}

	// Token: 0x060092AB RID: 37547 RVA: 0x001DA234 File Offset: 0x001D8434
	public void method_37(Weapon weapon)
	{
		if (GClass2340.InRaid)
		{
			return;
		}
		EditBuildScreen.GClass3881 gclass = new EditBuildScreen.GClass3881(weapon, this.InventoryController, this.ISession);
		gclass.OnClose += this.method_74;
		gclass.ShowScreen(EScreenState.Queued);
	}

	// Token: 0x060092AC RID: 37548 RVA: 0x004B5398 File Offset: 0x004B3598
	public void method_38(GClass3943 search)
	{
		RagFairClass ragFair = this.ISession.RagFair;
		if (ragFair.Disabled)
		{
			this.PreloaderUI_0.ShowErrorScreen(" ", ragFair.GetRawStatusDescription(), null);
			return;
		}
		this.Gclass3943_0 = search;
		if (this.Gclass3943_0 == null)
		{
			return;
		}
		this.method_42();
	}

	// Token: 0x060092AD RID: 37549 RVA: 0x001DA268 File Offset: 0x001D8468
	public void method_39(GClass3940 filter)
	{
		this.Gclass3943_0 = null;
	}

	// Token: 0x060092AE RID: 37550 RVA: 0x001DA271 File Offset: 0x001D8471
	public void method_40(GClass3940 filter)
	{
		if (this.Gclass3943_0 == null)
		{
			return;
		}
		if (this.Gclass3943_0.Type == filter.Type)
		{
			this.Gclass3943_0 = null;
		}
	}

	// Token: 0x060092AF RID: 37551 RVA: 0x004B53E8 File Offset: 0x004B35E8
	public Task LoadNarrateScene(MongoID traderId)
	{
		MainMenuControllerClass.Struct440 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.traderId = traderId;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Struct440>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060092B0 RID: 37552 RVA: 0x004B5434 File Offset: 0x004B3634
	public void ShowTraderDialogScreen(MongoID traderId, MongoID? entryDialogId = null, GInterface462 animationController = null)
	{
		MainMenuControllerClass.Class1519 @class = new MainMenuControllerClass.Class1519();
		@class.MainMenuControllerClass = this;
		@class.traderId = traderId;
		UserInterfaceClass<EEftScreenType>.GClass3860<TraderDialogScreen.BTRDialogClass, TraderDialogScreen> gclass = new TraderDialogScreen.BTRDialogClass(this.Profile_0, @class.traderId, this.LocalQuestControllerClass, this.InventoryController, animationController, this.Gclass3619_0, entryDialogId);
		this.Gclass3619_0.OnActionFinished += @class.method_1;
		this.CompositeDisposableClass.AddDisposable(new Action(@class.method_0));
		gclass.ShowScreen(EScreenState.Queued);
	}

	// Token: 0x060092B1 RID: 37553 RVA: 0x004B54B4 File Offset: 0x004B36B4
	public void method_41()
	{
		if (Singleton<SharedGameSettingsClass>.Instance.Game.Settings.TradingIntermediateScreen)
		{
			new TradingScreen.GClass3891(this.ISession, this.HealthControllerClass, this.InventoryController, this.LocalQuestControllerClass, this.AbstractAchievementControllerClass).ShowScreen(EScreenState.Queued);
			return;
		}
		TraderClass[] tradersList = this.ISession.Traders.Where(new Func<TraderClass, bool>(MainMenuControllerClass.Class1516.class1516_0.method_4)).ToArray<TraderClass>();
		new TraderScreensGroup.GClass3888(null, tradersList, this.ISession.Profile, this.InventoryController, this.HealthControllerClass, this.LocalQuestControllerClass, this.AbstractAchievementControllerClass, this.ISession).ShowScreen(EScreenState.Queued);
	}

	// Token: 0x060092B2 RID: 37554 RVA: 0x001DA296 File Offset: 0x001D8496
	public void method_42()
	{
		new TradingScreen.GClass3892(this.ISession, this.HealthControllerClass, this.InventoryController, this.LocalQuestControllerClass, this.AbstractAchievementControllerClass, this.Gclass3943_0).ShowScreen(EScreenState.Queued);
	}

	// Token: 0x060092B3 RID: 37555 RVA: 0x001DA2C7 File Offset: 0x001D84C7
	public void method_43(string[] accessKeys)
	{
		new GClass3915(this.InventoryController, accessKeys, this.MatchmakerPlayerControllerClass, this.ISession.SessionMode).ShowScreen(EScreenState.Temporary);
	}

	// Token: 0x060092B4 RID: 37556 RVA: 0x001DA2EC File Offset: 0x001D84EC
	public void method_44()
	{
		MatchMakerSideSelectionScreen.GClass3919 gclass = new MatchMakerSideSelectionScreen.GClass3919(this.ISession, ref this.RaidSettings_0, this.HealthControllerClass, this.InventoryController, this.MatchmakerPlayerControllerClass);
		gclass.OnShowNextScreen += this.method_75;
		gclass.ShowScreen(EScreenState.Queued);
	}

	// Token: 0x060092B5 RID: 37557 RVA: 0x004B5574 File Offset: 0x004B3774
	public Task method_45()
	{
		MainMenuControllerClass.Struct445 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Struct445>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060092B6 RID: 37558 RVA: 0x001DA329 File Offset: 0x001D8529
	public void method_46()
	{
		if (!this.MatchmakerPlayerControllerClass.IsLeader && this.RaidSettings_0.RaidMode != ERaidMode.Coop && !this.method_47())
		{
			this.method_27().HandleExceptions();
			return;
		}
		this.method_52();
	}

	// Token: 0x060092B7 RID: 37559 RVA: 0x001DA360 File Offset: 0x001D8560
	public bool method_47()
	{
		return this.RaidSettings_0.IsPmc && this.RaidSettings_0.RaidMode != ERaidMode.Local && ItemUiContext.Instance.CanShowUnloadItemsWindow();
	}

	// Token: 0x060092B8 RID: 37560 RVA: 0x004B55B8 File Offset: 0x004B37B8
	public void method_48()
	{
		bool allowSelectEntryPoint = Singleton<BackendConfigSettingsClass>.Instance.AllowSelectEntryPoint;
		this.method_49();
		MatchmakerMapPointsScreen.GClass3916 gclass = new MatchmakerMapPointsScreen.GClass3916(allowSelectEntryPoint, this.MapPoints_0, this.RaidSettings_0.SelectedLocation, this.InventoryController, this.MatchmakerPlayerControllerClass, this.ISession.SessionMode);
		gclass.OnShowNextScreen += this.method_79;
		gclass.OnShowReadyScreen += this.method_46;
		gclass.ShowScreen(EScreenState.Queued);
	}

	// Token: 0x060092B9 RID: 37561 RVA: 0x001DA38B File Offset: 0x001D858B
	public void method_49()
	{
		this.MapPoints_0 = CacheResourcesPopAbstractClass.Pop<MapPoints>("MapPointConfigs/" + this.RaidSettings_0.SelectedLocation.Id + (this.RaidSettings_0.IsScav ? "_scav" : string.Empty));
	}

	// Token: 0x060092BA RID: 37562 RVA: 0x004B562C File Offset: 0x004B382C
	public void method_50()
	{
		Profile profile = this.ISession.Profile;
		MatchmakerOfflineRaidScreen.CreateRaidSettingsForProfileClass createRaidSettingsForProfileClass = new MatchmakerOfflineRaidScreen.CreateRaidSettingsForProfileClass((profile != null) ? profile.Info : null, ref this.RaidSettings_0, ref this.RaidSettings_1, this.MatchmakerPlayerControllerClass, this.ISession.SessionMode);
		createRaidSettingsForProfileClass.OnShowNextScreen += this.method_80;
		createRaidSettingsForProfileClass.OnShowReadyScreen += this.method_81;
		createRaidSettingsForProfileClass.ShowScreen(EScreenState.Queued);
	}

	// Token: 0x060092BB RID: 37563 RVA: 0x004B569C File Offset: 0x004B389C
	public void method_51()
	{
		MatchmakerInsuranceScreen.GClass3913 gclass = new MatchmakerInsuranceScreen.GClass3913(this.LocalQuestControllerClass, this.HealthControllerClass, this.InventoryController, this.ISession, this.MatchmakerPlayerControllerClass);
		gclass.OnShowNextScreen += this.method_52;
		gclass.OnShowReadyScreen += this.method_82;
		gclass.ShowScreen(EScreenState.Queued);
	}

	// Token: 0x060092BC RID: 37564 RVA: 0x004B56F8 File Offset: 0x004B38F8
	public void method_52()
	{
		if (!this.method_54() || !this.method_58() || !this.method_55())
		{
			return;
		}
		if (this.RaidSettings_0.Local && this.MatchmakerPlayerControllerClass.GroupPlayers.Count != 1)
		{
			this.RaidSettings_0.RaidMode = ERaidMode.Online;
		}
		this.MatchmakerPlayerControllerClass.UpdateMatchmakerSettings();
		if (this.MatchmakerPlayerControllerClass.IsLeader && (!this.method_56() || !this.method_57()))
		{
			return;
		}
		MatchMakerAcceptScreen.GClass3914 gclass = new MatchMakerAcceptScreen.GClass3914(this.ISession, ref this.RaidSettings_0, ref this.RaidSettings_1, this.MatchmakerPlayerControllerClass);
		gclass.OnReadyToStartRaid += this.method_83;
		gclass.ShowScreen(EScreenState.Queued);
	}

	// Token: 0x060092BD RID: 37565 RVA: 0x004B57B4 File Offset: 0x004B39B4
	public bool method_53([NotNull] IEnumerable<string> accessKeys, EquipmentSlot? specialSlot, out string keyId)
	{
		MainMenuControllerClass.Class1520 @class = new MainMenuControllerClass.Class1520();
		@class.MainMenuControllerClass = this;
		@class.accessKeys = accessKeys;
		keyId = string.Empty;
		LocationSettingsClass.Location selectedLocation = this.RaidSettings_0.SelectedLocation;
		int? num = (selectedLocation != null) ? new int?(selectedLocation.MinPlayerLvlAccessKeys) : null;
		if (!this.RaidSettings_0.IsScav)
		{
			int level = this.ISession.Profile.Info.Level;
			int? num2 = num;
			if (!(level < num2.GetValueOrDefault() & num2 != null))
			{
				IEnumerable<Item> playerItems = this.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment);
				Item item = (playerItems != null) ? playerItems.FirstOrDefault(new Func<Item, bool>(@class.method_0)) : null;
				if (item != null && specialSlot != null && item != this.InventoryController.Inventory.Equipment.GetSlot(specialSlot.Value).ContainedItem)
				{
					item = null;
				}
				if (item == null)
				{
					return false;
				}
				keyId = item.Id;
				return true;
			}
		}
		return true;
	}

	// Token: 0x060092BE RID: 37566 RVA: 0x004B58A8 File Offset: 0x004B3AA8
	public bool method_54()
	{
		this.RaidSettings_0.KeyId = string.Empty;
		List<string> list = new List<string>();
		LocationSettingsClass.Location selectedLocation = this.RaidSettings_0.SelectedLocation;
		string[] array = (selectedLocation != null) ? selectedLocation.AccessKeys : null;
		EquipmentSlot? specialSlot = null;
		if (array != null && array.Length != 0)
		{
			list.AddRange(array);
		}
		if (this.RaidSettings_0.transitionType.HasFlagNoBox(ELocationTransition.Event))
		{
			BackendConfigSettingsClass.GClass1748 runddansSettings = Singleton<BackendConfigSettingsClass>.Instance.runddansSettings;
			if (runddansSettings != null && runddansSettings.active)
			{
				string[] accessKeys = Singleton<BackendConfigSettingsClass>.Instance.runddansSettings.accessKeys;
				if (accessKeys != null && accessKeys.Length != 0)
				{
					list.AddRange(accessKeys);
					specialSlot = new EquipmentSlot?(EquipmentSlot.ArmBand);
				}
			}
		}
		if (list.Count == 0)
		{
			return true;
		}
		if (this.method_53(list, specialSlot, out this.RaidSettings_0.KeyId))
		{
			return true;
		}
		this.method_43(list.ToArray());
		return false;
	}

	// Token: 0x060092BF RID: 37567 RVA: 0x001DA3CB File Offset: 0x001D85CB
	public bool method_55()
	{
		if (this.RaidSettings_0.RaidMode != ERaidMode.Coop)
		{
			return true;
		}
		bool hasAccessToCoop = this.MatchmakerPlayerControllerClass.CurrentPlayer.HasAccessToCoop;
		if (!hasAccessToCoop)
		{
			NotificationManagerClass.DisplaySingletonWarningNotification(ECoopBlock.GameVersionUnavailable.LocalizedEnum(null), ENotificationDurationType.Default);
		}
		return hasAccessToCoop;
	}

	// Token: 0x060092C0 RID: 37568 RVA: 0x001DA3FD File Offset: 0x001D85FD
	public bool method_56()
	{
		if (this.RaidSettings_0.RaidMode != ERaidMode.Coop)
		{
			return true;
		}
		bool coopAvailableForGroup = this.MatchmakerPlayerControllerClass.CoopAvailableForGroup;
		if (!coopAvailableForGroup)
		{
			NotificationManagerClass.DisplaySingletonWarningNotification("GroupCoopUnavailable".Localized(null), ENotificationDurationType.Default);
		}
		return coopAvailableForGroup;
	}

	// Token: 0x060092C1 RID: 37569 RVA: 0x004B597C File Offset: 0x004B3B7C
	public bool method_57()
	{
		if (this.RaidSettings_0.Side != ESideType.Savage)
		{
			return true;
		}
		if (this.MatchmakerPlayerControllerClass.GroupPlayers.Count > 4)
		{
			NotificationManagerClass.DisplaySingletonWarningNotification("ScavGroupMaxCountReached".Localized(null), ENotificationDurationType.Default);
			return false;
		}
		string arg;
		double value;
		if (!this.MatchmakerPlayerControllerClass.HasLockedScav(out arg, out value))
		{
			return true;
		}
		string arg2 = TimeSpan.FromSeconds(value).ToString("hh\\:mm\\:ss");
		NotificationManagerClass.DisplaySingletonWarningNotification(string.Format("ScavTimerNotification".Localized(null), arg, arg2), ENotificationDurationType.Default);
		return false;
	}

	// Token: 0x060092C2 RID: 37570 RVA: 0x004B5A00 File Offset: 0x004B3C00
	public bool method_58()
	{
		if (this.RaidSettings_0.IsScav)
		{
			return true;
		}
		IResult result = this.InventoryController.CheckInRaidItemsRestrictions();
		if (result.Succeed)
		{
			return true;
		}
		NotificationManagerClass.DisplaySingletonWarningNotification(result.Error, ENotificationDurationType.Long);
		return false;
	}

	// Token: 0x060092C3 RID: 37571 RVA: 0x001DA42E File Offset: 0x001D862E
	public void ShowMenuScreenSync()
	{
		this.method_60().HandleExceptions();
	}

	// Token: 0x060092C4 RID: 37572 RVA: 0x001DA43B File Offset: 0x001D863B
	public void method_59(EAreaType area)
	{
		this.method_24(new EAreaType?(area)).HandleExceptions();
	}

	// Token: 0x060092C5 RID: 37573 RVA: 0x004B5A40 File Offset: 0x004B3C40
	public Task<bool> method_60()
	{
		MainMenuControllerClass.Struct446 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Struct446>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060092C6 RID: 37574 RVA: 0x004B5A84 File Offset: 0x004B3C84
	public void Unsubscribe()
	{
		this.CompositeDisposableClass.Dispose();
		this.PreloaderUI_0.NotifierView.SetProfileChangeHandlerState(this, false);
		RagFairClass ragFair = this.ISession.RagFair;
		ragFair.OnRagfairSearch -= this.method_38;
		ragFair.CancellableFilters.ItemAdded -= this.method_39;
		ragFair.CancellableFilters.ItemRemoved -= this.method_40;
		MonoBehaviourSingleton<PreloaderUI>.Instance.MenuTaskBar.OnHideoutCraftsButtonClick -= this.method_59;
		CurrentScreenSingletonClass.Instance.OnScreenChanged -= this.method_0;
		if (this.BonusController_0 != null)
		{
			this.BonusController_0.OnBonusChanged -= this.method_16;
			this.BonusController_0 = null;
		}
		this.CommonUI_0.HideoutScreenOverlay.OnReturnToHomeScreen -= this.ShowMenuScreenSync;
		ItemUiContext.Instance.OnShowWeaponBuilds -= this.method_37;
		this.ISession.InventoryErrorHappened -= this.method_17;
		this.ISession.InventoryWarningHappened -= this.method_20;
		if (this.ISession.Profile != null)
		{
			this.ISession.Profile.Skills.OnSkillLevelChanged -= this.method_11;
		}
		this.HealthControllerClass = null;
		if (this.InventoryController != null)
		{
			this.InventoryController.CriticalInventoryErrorHappened -= this.method_18;
		}
		if (this.MatchmakerPlayerControllerClass != null)
		{
			this.MatchmakerPlayerControllerClass.OnInviteInRaidShow -= this.method_10;
			this.MatchmakerPlayerControllerClass.Dispose();
		}
		LocalQuestControllerClass localQuestControllerClass = this.LocalQuestControllerClass;
		if (localQuestControllerClass != null)
		{
			localQuestControllerClass.Dispose();
		}
		AbstractPrestigeControllerClass abstractPrestigeControllerClass = this.AbstractPrestigeControllerClass;
		if (abstractPrestigeControllerClass != null)
		{
			abstractPrestigeControllerClass.Dispose();
		}
		GClass3619 gclass3619_ = this.Gclass3619_0;
		if (gclass3619_ == null)
		{
			return;
		}
		gclass3619_.Dispose();
	}

	// Token: 0x060092C7 RID: 37575 RVA: 0x004B5C60 File Offset: 0x004B3E60
	public Task method_61()
	{
		MainMenuControllerClass.Struct441 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Struct441>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060092C8 RID: 37576 RVA: 0x001DA44E File Offset: 0x001D864E
	public static void smethod_0(string message)
	{
		NotificationManagerClass.DisplayMessageNotification(message, ENotificationDurationType.Default, ENotificationIconType.Alert, new Color?(MainMenuControllerClass.Color_0));
	}

	// Token: 0x060092CA RID: 37578 RVA: 0x001DA4A1 File Offset: 0x001D86A1
	[CompilerGenerated]
	public void method_62()
	{
		this.method_27().HandleExceptions();
	}

	// Token: 0x060092CB RID: 37579 RVA: 0x001DA4AE File Offset: 0x001D86AE
	[CompilerGenerated]
	public void method_63(string achId)
	{
		this.AbstractAchievementControllerClass.UnlockAchievementForced(achId);
	}

	// Token: 0x060092CC RID: 37580 RVA: 0x001DA4BD File Offset: 0x001D86BD
	[CompilerGenerated]
	public void method_64()
	{
		this.method_13().HandleExceptions();
	}

	// Token: 0x060092CD RID: 37581 RVA: 0x004B5CA4 File Offset: 0x004B3EA4
	[CompilerGenerated]
	public void method_65()
	{
		MainMenuControllerClass.Struct429 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<MainMenuControllerClass.Struct429>(ref @struct);
	}

	// Token: 0x060092CE RID: 37582 RVA: 0x004B5CDC File Offset: 0x004B3EDC
	[CompilerGenerated]
	public void method_66(Result<ProfileStatusClass[]> _)
	{
		MainMenuControllerClass.Struct430 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.MainMenuControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<MainMenuControllerClass.Struct430>(ref @struct);
	}

	// Token: 0x060092CF RID: 37583 RVA: 0x001DA4CA File Offset: 0x001D86CA
	[CompilerGenerated]
	public void method_67()
	{
		if (this.IsInSession)
		{
			return;
		}
		if (this.MatchmakerPlayerControllerClass.IsSearchingForGame)
		{
			this.MatchmakerPlayerControllerClass.InvokeInventoryErrorDuringMatching();
			return;
		}
		this.method_21().HandleExceptions();
	}

	// Token: 0x060092D0 RID: 37584 RVA: 0x001DA4F9 File Offset: 0x001D86F9
	[CompilerGenerated]
	public void method_68()
	{
		this.method_37(null);
	}

	// Token: 0x060092D1 RID: 37585 RVA: 0x001DA502 File Offset: 0x001D8702
	[CompilerGenerated]
	public void method_69()
	{
		this.method_26().HandleExceptions();
	}

	// Token: 0x060092D2 RID: 37586 RVA: 0x001DA50F File Offset: 0x001D870F
	[CompilerGenerated]
	public void method_70()
	{
		this.ISession.FlushOperationQueue();
	}

	// Token: 0x060092D3 RID: 37587 RVA: 0x001DA51D File Offset: 0x001D871D
	[CompilerGenerated]
	public void method_71()
	{
		this.ISession.FlushOperationQueue();
	}

	// Token: 0x060092D4 RID: 37588 RVA: 0x001DA52B File Offset: 0x001D872B
	[CompilerGenerated]
	public void method_72()
	{
		this.ISession.FlushOperationQueue();
	}

	// Token: 0x060092D5 RID: 37589 RVA: 0x001DA539 File Offset: 0x001D8739
	[CompilerGenerated]
	public void method_73()
	{
		this.ISession.FlushOperationQueue();
	}

	// Token: 0x060092D6 RID: 37590 RVA: 0x001DA547 File Offset: 0x001D8747
	[CompilerGenerated]
	public void method_74()
	{
		this.ISession.FlushOperationQueue();
	}

	// Token: 0x060092D7 RID: 37591 RVA: 0x001DA555 File Offset: 0x001D8755
	[CompilerGenerated]
	public void method_75()
	{
		this.method_45().HandleExceptions();
	}

	// Token: 0x060092D8 RID: 37592 RVA: 0x004B5D14 File Offset: 0x004B3F14
	[CompilerGenerated]
	public void method_76()
	{
		if (this.RaidSettings_0.IsPmc)
		{
			return;
		}
		this.RaidSettings_0.RaidMode = ERaidMode.Online;
		this.RaidSettings_0.BotSettings = default(BotControllerSettings);
		this.RaidSettings_0.WavesSettings = default(WavesSettings);
		this.RaidSettings_0.TimeAndWeatherSettings = default(TimeAndWeatherSettings);
	}

	// Token: 0x060092D9 RID: 37593 RVA: 0x001DA562 File Offset: 0x001D8762
	[CompilerGenerated]
	public void method_77()
	{
		this.method_76();
		this.method_49();
		if (!this.method_54())
		{
			return;
		}
		if (this.RaidSettings_0.IsPmc)
		{
			this.method_50();
			return;
		}
		this.method_52();
	}

	// Token: 0x060092DA RID: 37594 RVA: 0x001DA593 File Offset: 0x001D8793
	[CompilerGenerated]
	public void method_78()
	{
		this.method_76();
		this.method_49();
		this.method_46();
	}

	// Token: 0x060092DB RID: 37595 RVA: 0x001DA5A7 File Offset: 0x001D87A7
	[CompilerGenerated]
	public void method_79()
	{
		if (!this.method_54())
		{
			return;
		}
		if (this.RaidSettings_0.IsPmc)
		{
			this.method_50();
			return;
		}
		this.method_52();
	}

	// Token: 0x060092DC RID: 37596 RVA: 0x004B5D70 File Offset: 0x004B3F70
	[CompilerGenerated]
	public void method_80()
	{
		if (this.RaidSettings_0.SelectedLocation.Id == "laboratory")
		{
			this.RaidSettings_0.WavesSettings.IsBosses = true;
			this.RaidSettings_1.WavesSettings.IsBosses = true;
		}
		if (this.RaidSettings_0.RaidMode == ERaidMode.Online)
		{
			this.method_51();
			return;
		}
		this.method_52();
	}

	// Token: 0x060092DD RID: 37597 RVA: 0x004B5DD8 File Offset: 0x004B3FD8
	[CompilerGenerated]
	public void method_81()
	{
		if (this.RaidSettings_0.SelectedLocation.Id == "laboratory")
		{
			this.RaidSettings_0.WavesSettings.IsBosses = true;
			this.RaidSettings_1.WavesSettings.IsBosses = true;
		}
		this.method_46();
	}

	// Token: 0x060092DE RID: 37598 RVA: 0x001DA5CC File Offset: 0x001D87CC
	[CompilerGenerated]
	public void method_82()
	{
		if (this.MatchmakerPlayerControllerClass.CurrentProfileMatchingStatus == EMatchingType.Single && !this.method_47())
		{
			this.method_27().HandleExceptions();
			return;
		}
		this.method_52();
	}

	// Token: 0x060092DF RID: 37599 RVA: 0x001DA5F5 File Offset: 0x001D87F5
	[CompilerGenerated]
	public void method_83()
	{
		this.method_27().HandleExceptions();
	}

	// Token: 0x04007A2B RID: 31275
	[NonSerialized]
	public const string String_0 = "Critical error";

	// Token: 0x04007A2C RID: 31276
	[NonSerialized]
	public const string String_1 = "Inventory/CriticalErrorMessage";

	// Token: 0x04007A2D RID: 31277
	[NonSerialized]
	public const string String_2 = "MapPointConfigs/";

	// Token: 0x04007A2E RID: 31278
	[NonSerialized]
	public const float Float_0 = 3f;

	// Token: 0x04007A2F RID: 31279
	[NonSerialized]
	public const float Float_1 = 30f;

	// Token: 0x04007A30 RID: 31280
	[NonSerialized]
	public static Color Color_0 = new Color32(229, 0, 0, byte.MaxValue);

	// Token: 0x04007A31 RID: 31281
	[NonSerialized]
	public static HashSet<int> HashSet_0 = new HashSet<int>
	{
		1503,
		257
	};

	// Token: 0x04007A32 RID: 31282
	[NonSerialized]
	public GClass2303 Gclass2303_0 = new GClass2303();

	// Token: 0x04007A33 RID: 31283
	[NonSerialized]
	public IBackendInterface<ISession> Ginterface36_0;

	// Token: 0x04007A34 RID: 31284
	[NonSerialized]
	public ISession ISession;

	// Token: 0x04007A35 RID: 31285
	[NonSerialized]
	public Profile Profile_0;

	// Token: 0x04007A36 RID: 31286
	[NonSerialized]
	public BonusController BonusController_0;

	// Token: 0x04007A37 RID: 31287
	[NonSerialized]
	public CommonUI CommonUI_0;

	// Token: 0x04007A38 RID: 31288
	[NonSerialized]
	public PreloaderUI PreloaderUI_0;

	// Token: 0x04007A39 RID: 31289
	[NonSerialized]
	public MenuUI MenuUI_0;

	// Token: 0x04007A3A RID: 31290
	[NonSerialized]
	public EnvironmentUI EnvironmentUI_0;

	// Token: 0x04007A3B RID: 31291
	[NonSerialized]
	public TarkovApplication.GClass2301 Gclass2301_0;

	// Token: 0x04007A3C RID: 31292
	[NonSerialized]
	public TarkovApplication.GClass2302 Gclass2302_0;

	// Token: 0x04007A3D RID: 31293
	[NonSerialized]
	public RaidSettings RaidSettings_0;

	// Token: 0x04007A3E RID: 31294
	[NonSerialized]
	public RaidSettings RaidSettings_1;

	// Token: 0x04007A3F RID: 31295
	[NonSerialized]
	public MatchmakerPlayerControllerClass MatchmakerPlayerControllerClass;

	// Token: 0x04007A40 RID: 31296
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04007A41 RID: 31297
	[NonSerialized]
	public Action Action_1;

	// Token: 0x04007A42 RID: 31298
	[NonSerialized]
	public MapPoints MapPoints_0;

	// Token: 0x04007A43 RID: 31299
	[NonSerialized]
	public GClass3943 Gclass3943_0;

	// Token: 0x04007A44 RID: 31300
	[NonSerialized]
	public DateTime DateTime_0 = DateTime.MinValue;

	// Token: 0x04007A45 RID: 31301
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04007A46 RID: 31302
	[NonSerialized]
	public double Double_0;

	// Token: 0x04007A47 RID: 31303
	[NonSerialized]
	public GClass2270 Gclass2270_0;

	// Token: 0x04007A48 RID: 31304
	[NonSerialized]
	public LocalQuestControllerClass LocalQuestControllerClass;

	// Token: 0x04007A49 RID: 31305
	[NonSerialized]
	public AbstractAchievementControllerClass AbstractAchievementControllerClass;

	// Token: 0x04007A4A RID: 31306
	[NonSerialized]
	public AbstractPrestigeControllerClass AbstractPrestigeControllerClass;

	// Token: 0x04007A4B RID: 31307
	[NonSerialized]
	public GClass3619 Gclass3619_0;

	// Token: 0x04007A4C RID: 31308
	[NonSerialized]
	public NewsHubClass NewsHubClass;

	// Token: 0x04007A4D RID: 31309
	[NonSerialized]
	public HealthControllerClass HealthControllerClass;

	// Token: 0x04007A4E RID: 31310
	[NonSerialized]
	public CompositeDisposableClass CompositeDisposableClass = new CompositeDisposableClass();

	// Token: 0x04007A4F RID: 31311
	[NonSerialized]
	public string String_3;

	// Token: 0x04007A50 RID: 31312
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04007A51 RID: 31313
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x04007A52 RID: 31314
	[CompilerGenerated]
	private Action<ESessionMode> action_2;

	// Token: 0x04007A53 RID: 31315
	[CompilerGenerated]
	private Action action_3;

	// Token: 0x04007A54 RID: 31316
	[CompilerGenerated]
	[NonSerialized]
	public GClass3388 Gclass3388_0;

	// Token: 0x04007A55 RID: 31317
	[CompilerGenerated]
	[NonSerialized]
	public string String_4;

	// Token: 0x04007A56 RID: 31318
	[CompilerGenerated]
	[NonSerialized]
	public EMatchingType EmatchingType_0;

	// Token: 0x02002B00 RID: 11008
	[CompilerGenerated]
	[Serializable]
	public class Class1516
	{
		// Token: 0x06012B8E RID: 76686 RVA: 0x00243AD9 File Offset: 0x00241CD9
		public IEnumerable<GClass4054> method_0(DailyQuestClass questRange)
		{
			return questRange.Quests;
		}

		// Token: 0x06012B8F RID: 76687 RVA: 0x0069B3E4 File Offset: 0x006995E4
		public bool method_1(GClass1852 customization)
		{
			ECustomizationSource source = customization.Source;
			return source == ECustomizationSource.Quest || source == ECustomizationSource.Drops || source == ECustomizationSource.Paid;
		}

		// Token: 0x06012B90 RID: 76688 RVA: 0x00243AE1 File Offset: 0x00241CE1
		public void method_2()
		{
		}

		// Token: 0x06012B91 RID: 76689 RVA: 0x00243AE3 File Offset: 0x00241CE3
		public bool method_3(ChatMessageClass message)
		{
			return message.Items != null;
		}

		// Token: 0x06012B92 RID: 76690 RVA: 0x00243AEE File Offset: 0x00241CEE
		public bool method_4(TraderClass trader)
		{
			return !trader.Settings.AvailableInRaid;
		}

		// Token: 0x06012B93 RID: 76691 RVA: 0x00243AFE File Offset: 0x00241CFE
		public void method_5()
		{
			PlayerPrefHelperClass.SetBoolForProfile("pve_first_time", true);
		}

		// Token: 0x06012B94 RID: 76692 RVA: 0x00243B0B File Offset: 0x00241D0B
		public void method_6()
		{
		}

		// Token: 0x0400F425 RID: 62501
		public static readonly MainMenuControllerClass.Class1516 class1516_0 = new MainMenuControllerClass.Class1516();

		// Token: 0x0400F426 RID: 62502
		public static Func<DailyQuestClass, IEnumerable<GClass4054>> func_0;

		// Token: 0x0400F427 RID: 62503
		public static Func<GClass1852, bool> func_1;

		// Token: 0x0400F428 RID: 62504
		public static Action action_0;

		// Token: 0x0400F429 RID: 62505
		public static Func<ChatMessageClass, bool> func_2;

		// Token: 0x0400F42A RID: 62506
		public static Func<TraderClass, bool> func_3;

		// Token: 0x0400F42B RID: 62507
		public static Action action_1;

		// Token: 0x0400F42C RID: 62508
		public static Action action_2;
	}

	// Token: 0x02002B01 RID: 11009
	[CompilerGenerated]
	public class Class1517
	{
		// Token: 0x06012B96 RID: 76694 RVA: 0x0069B410 File Offset: 0x00699610
		public Task method_0()
		{
			MainMenuControllerClass.Class1517.Struct431 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.class1517_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MainMenuControllerClass.Class1517.Struct431>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06012B97 RID: 76695 RVA: 0x00243B15 File Offset: 0x00241D15
		public void method_1()
		{
			if (this.finished)
			{
				return;
			}
			this.finished = true;
			Application.Quit();
		}

		// Token: 0x0400F42D RID: 62509
		public MainMenuControllerClass MainMenuControllerClass;

		// Token: 0x0400F42E RID: 62510
		public bool finished;

		// Token: 0x02003A59 RID: 14937
		[StructLayout(LayoutKind.Auto)]
		public struct Struct431 : IAsyncStateMachine
		{
			// Token: 0x0601604F RID: 90191 RVA: 0x00736358 File Offset: 0x00734558
			public void MoveNext()
			{
				int num = this.int_0;
				MainMenuControllerClass.Class1517 @class = this.class1517_0;
				try
				{
					TaskAwaiter taskAwaiter_;
					TaskAwaiter<IResult> taskAwaiter_2;
					switch (num)
					{
					case 0:
						taskAwaiter_ = this.TaskAwaiter_0;
						this.TaskAwaiter_0 = default(TaskAwaiter);
						this.int_0 = -1;
						break;
					case 1:
						taskAwaiter_2 = this.TaskAwaiter_1;
						this.TaskAwaiter_1 = default(TaskAwaiter<IResult>);
						this.int_0 = -1;
						goto IL_E3;
					case 2:
						taskAwaiter_ = this.TaskAwaiter_0;
						this.TaskAwaiter_0 = default(TaskAwaiter);
						this.int_0 = -1;
						goto IL_146;
					default:
						taskAwaiter_ = @class.MainMenuControllerClass.MatchmakerPlayerControllerClass.LeaveGroup().GetAwaiter();
						if (!taskAwaiter_.IsCompleted)
						{
							this.int_0 = 0;
							this.TaskAwaiter_0 = taskAwaiter_;
							this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter, MainMenuControllerClass.Class1517.Struct431>(ref taskAwaiter_, ref this);
							return;
						}
						break;
					}
					taskAwaiter_.GetResult();
					taskAwaiter_2 = @class.MainMenuControllerClass.ISession.FlushOperationQueue().GetAwaiter();
					if (!taskAwaiter_2.IsCompleted)
					{
						this.int_0 = 1;
						this.TaskAwaiter_1 = taskAwaiter_2;
						this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter<IResult>, MainMenuControllerClass.Class1517.Struct431>(ref taskAwaiter_2, ref this);
						return;
					}
					IL_E3:
					taskAwaiter_2.GetResult();
					taskAwaiter_ = @class.MainMenuControllerClass.Ginterface36_0.Logout().GetAwaiter();
					if (!taskAwaiter_.IsCompleted)
					{
						this.int_0 = 2;
						this.TaskAwaiter_0 = taskAwaiter_;
						this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter, MainMenuControllerClass.Class1517.Struct431>(ref taskAwaiter_, ref this);
						return;
					}
					IL_146:
					taskAwaiter_.GetResult();
					@class.method_1();
				}
				catch (Exception exception)
				{
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetException(exception);
					return;
				}
				this.int_0 = -2;
				this.asyncTaskMethodBuilder_0.SetResult();
			}

			// Token: 0x06016050 RID: 90192 RVA: 0x00268ADC File Offset: 0x00266CDC
			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
			}

			// Token: 0x04012AED RID: 76525
			public int int_0;

			// Token: 0x04012AEE RID: 76526
			public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

			// Token: 0x04012AEF RID: 76527
			public MainMenuControllerClass.Class1517 class1517_0;

			// Token: 0x04012AF0 RID: 76528
			[NonSerialized]
			public TaskAwaiter TaskAwaiter_0;

			// Token: 0x04012AF1 RID: 76529
			[NonSerialized]
			public TaskAwaiter<IResult> TaskAwaiter_1;
		}
	}

	// Token: 0x02002B02 RID: 11010
	[CompilerGenerated]
	public class Class1518
	{
		// Token: 0x06012B99 RID: 76697 RVA: 0x00243B34 File Offset: 0x00241D34
		public void method_0(IEnumerable<ChatMessageClass> messages, DateTime? expirationTime)
		{
			if (!CurrentScreenSingletonClass.Instance.CheckCurrentScreen(EEftScreenType.TransferItems) && messages != null)
			{
				this.chatPanel.Close();
				this.MainMenuControllerClass.method_34(messages, expirationTime);
				return;
			}
		}

		// Token: 0x06012B9A RID: 76698 RVA: 0x0069B454 File Offset: 0x00699654
		public void method_1(string offerId)
		{
			RagFairClass ragFair = this.MainMenuControllerClass.ISession.RagFair;
			if (ragFair.Disabled)
			{
				this.MainMenuControllerClass.PreloaderUI_0.ShowErrorScreen(" ", ragFair.GetRawStatusDescription(), null);
				return;
			}
			GClass3943 search = new GClass3943(EFilterType.OfferId, offerId, true);
			if (!CurrentScreenSingletonClass.Instance.CheckCurrentScreen(EEftScreenType.FleaMarket))
			{
				ragFair.ExternalRagfairSearch(search);
				return;
			}
			ragFair.SetSearch(search, true);
		}

		// Token: 0x0400F42F RID: 62511
		public ChatScreen chatPanel;

		// Token: 0x0400F430 RID: 62512
		public MainMenuControllerClass MainMenuControllerClass;
	}

	// Token: 0x02002B03 RID: 11011
	[CompilerGenerated]
	public class Class1519
	{
		// Token: 0x06012B9C RID: 76700 RVA: 0x00243B68 File Offset: 0x00241D68
		public void method_0()
		{
			this.MainMenuControllerClass.Gclass3619_0.OnActionFinished -= this.method_1;
		}

		// Token: 0x06012B9D RID: 76701 RVA: 0x0069B4C0 File Offset: 0x006996C0
		public void method_1(GClass3629 dialogAction)
		{
			if (dialogAction is GClass3646)
			{
				TraderClass traderClass = this.MainMenuControllerClass.ISession.Traders.FirstOrDefault(new Func<TraderClass, bool>(this.method_2));
				IEnumerable<TraderClass> tradersList = traderClass.ToEnumerable<TraderClass>();
				new TraderScreensGroup.GClass3888(traderClass, tradersList, this.MainMenuControllerClass.ISession.Profile, this.MainMenuControllerClass.InventoryController, this.MainMenuControllerClass.HealthControllerClass, this.MainMenuControllerClass.LocalQuestControllerClass, this.MainMenuControllerClass.AbstractAchievementControllerClass, this.MainMenuControllerClass.ISession).ShowScreen(EScreenState.Queued);
			}
		}

		// Token: 0x06012B9E RID: 76702 RVA: 0x00243B86 File Offset: 0x00241D86
		public bool method_2(TraderClass trader)
		{
			return trader.Id == this.traderId;
		}

		// Token: 0x0400F431 RID: 62513
		public MainMenuControllerClass MainMenuControllerClass;

		// Token: 0x0400F432 RID: 62514
		public MongoID traderId;
	}

	// Token: 0x02002B04 RID: 11012
	[CompilerGenerated]
	public class Class1520
	{
		// Token: 0x06012BA0 RID: 76704 RVA: 0x00243BA6 File Offset: 0x00241DA6
		public bool method_0(Item equippedItem)
		{
			return this.MainMenuControllerClass.InventoryController.Examined(equippedItem) && this.accessKeys.Contains(equippedItem.StringTemplateId);
		}

		// Token: 0x0400F433 RID: 62515
		public MainMenuControllerClass MainMenuControllerClass;

		// Token: 0x0400F434 RID: 62516
		public IEnumerable<string> accessKeys;
	}

	// Token: 0x02002B05 RID: 11013
	[CompilerGenerated]
	public class Class1521
	{
		// Token: 0x06012BA2 RID: 76706 RVA: 0x00243BD6 File Offset: 0x00241DD6
		public bool method_0()
		{
			return this.cancellationToken.IsCancellationRequested || (!this.itemUiContext.MessageWindowActive && this.MainMenuControllerClass.MatchmakerPlayerControllerClass.CanHandleRaidInvite);
		}

		// Token: 0x0400F435 RID: 62517
		public CancellationToken cancellationToken;

		// Token: 0x0400F436 RID: 62518
		public ItemUiContext itemUiContext;

		// Token: 0x0400F437 RID: 62519
		public MainMenuControllerClass MainMenuControllerClass;
	}
}
