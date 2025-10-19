using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.Communications;
using EFT.InputSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Gestures;
using EFT.UI.Screens;
using JetBrains.Annotations;
using RootMotion.FinalIK;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012B5 RID: 4789
	public abstract class GamePlayerOwner : PlayerOwner
	{
		// Token: 0x060099B0 RID: 39344 RVA: 0x004C9858 File Offset: 0x004C7A58
		public static T smethod_2<T>(Player player, IInputTree inputTree, InsuranceCompanyClass insurance, IBackEndSession session, GameUI gameUI, GameDateTime gameDateTime, [CanBeNull] LocationSettingsClass.Location location) where T : GamePlayerOwner
		{
			GamePlayerOwner.Class1713<T> @class = new GamePlayerOwner.Class1713<T>();
			@class.player = player;
			@class.owner = PlayerOwner.smethod_0<T>(@class.player, inputTree);
			@class.owner._gameDateTime = gameDateTime;
			GamePlayerOwner.player_1 = @class.player;
			@class.player.HasGamePlayerOwner = true;
			@class.player.POM.On();
			gameUI.UsingPanel.Init(@class.player.HealthController, @class.player.InventoryController);
			@class.owner.battleUIPanelExtraction_0 = gameUI.BattleUiPanelExtraction;
			@class.owner._timerPanel = gameUI.TimerPanel;
			@class.owner._insurance = insurance;
			@class.owner.Session = session;
			@class.owner._location = location;
			@class.owner._children.Add(gameUI.PostFXPreview);
			@class.owner.consoleScreen_0 = MonoBehaviourSingleton<PreloaderUI>.Instance.Console;
			@class.owner.CheckDuplicateChildren();
			@class.owner.InitBattleUIScreen();
			@class.player.OnPropVisibility += @class.owner.method_9;
			@class.player.OnShowAmmoCountZeroingPanel += @class.owner.method_7;
			@class.player.OnShowFireMode += @class.owner.method_6;
			@class.player.OnShowAmmoDetails += @class.owner.method_8;
			@class.player.PossibleInteractionsChanged += @class.owner.InteractionsChangedHandler;
			@class.player.Speaker.OnPhraseTold += @class.owner.method_10;
			@class.player.InventoryController.RemoveItemEvent += @class.method_0;
			@class.owner.OnDestroyCompositeDisposable.AddDisposable(new Action(@class.method_1));
			@class.player.Grounder.solver.quality = Grounding.Quality.Fastest;
			if (Singleton<BetterAudio>.Instantiated)
			{
				Singleton<BetterAudio>.Instance.SetProtagonist(@class.player);
			}
			@class.owner._headLightsValidator = new GClass2073();
			@class.owner.Init();
			@class.owner.Player.BindSlotViewChangedAction(EquipmentSlot.Headwear, new Action<GameObject>(@class.owner.method_14));
			@class.owner.method_16();
			return @class.owner;
		}

		// Token: 0x170016EC RID: 5868
		// (get) Token: 0x060099B1 RID: 39345 RVA: 0x001DE068 File Offset: 0x001DC268
		// (set) Token: 0x060099B2 RID: 39346 RVA: 0x001DE06F File Offset: 0x001DC26F
		public static bool IgnoreInputInNPCDialog { get; set; }

		// Token: 0x170016ED RID: 5869
		// (get) Token: 0x060099B3 RID: 39347 RVA: 0x001DE077 File Offset: 0x001DC277
		// (set) Token: 0x060099B4 RID: 39348 RVA: 0x001DE07E File Offset: 0x001DC27E
		public static bool IgnoreInputWithKeepResetLook { get; set; }

		// Token: 0x170016EE RID: 5870
		// (get) Token: 0x060099B5 RID: 39349 RVA: 0x001DE086 File Offset: 0x001DC286
		// (set) Token: 0x060099B6 RID: 39350 RVA: 0x001DE08E File Offset: 0x001DC28E
		public IBackEndSession Session { get; set; }

		// Token: 0x1400023D RID: 573
		// (add) Token: 0x060099B7 RID: 39351 RVA: 0x004C9B38 File Offset: 0x004C7D38
		// (remove) Token: 0x060099B8 RID: 39352 RVA: 0x004C9B70 File Offset: 0x004C7D70
		public event Action OnLeave
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170016EF RID: 5871
		// (get) Token: 0x060099B9 RID: 39353 RVA: 0x001DE097 File Offset: 0x001DC297
		public static Player MyPlayer
		{
			get
			{
				return GamePlayerOwner.player_1;
			}
		}

		// Token: 0x060099BA RID: 39354 RVA: 0x001DE09E File Offset: 0x001DC29E
		public virtual void Init()
		{
		}

		// Token: 0x060099BB RID: 39355 RVA: 0x001DE0A0 File Offset: 0x001DC2A0
		public void OnLeaveHandler()
		{
			Action action = this.action_2;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x060099BC RID: 39356 RVA: 0x001DE0B2 File Offset: 0x001DC2B2
		public override void vmethod_0()
		{
			this.ShowBattleUIScreen();
			base.vmethod_0();
			if (!(this is HideoutPlayerOwner) && CameraClass.Exist)
			{
				CameraClass.Instance.ReflexController.OnOffReflexIfCan();
			}
		}

		// Token: 0x060099BD RID: 39357 RVA: 0x001DE0DE File Offset: 0x001DC2DE
		public static void SetIgnoreInput(bool ignore)
		{
			GamePlayerOwner.bool_0 = ignore;
		}

		// Token: 0x060099BE RID: 39358 RVA: 0x001DE0E6 File Offset: 0x001DC2E6
		public static void SetIgnoreInputInNPCDialog(bool ignore)
		{
			GamePlayerOwner.IgnoreInputInNPCDialog = ignore;
		}

		// Token: 0x060099BF RID: 39359 RVA: 0x001DE0EE File Offset: 0x001DC2EE
		public static void SetIgnoreInputWithKeepResetLook(bool ignore)
		{
			GamePlayerOwner.IgnoreInputWithKeepResetLook = ignore;
		}

		// Token: 0x060099C0 RID: 39360 RVA: 0x004C9BA8 File Offset: 0x004C7DA8
		public static void AddIgnoreInputCommands(IEnumerable<ECommand> commands)
		{
			foreach (ECommand item in commands)
			{
				PlayerOwner.ignoredCommands.Add(item);
			}
		}

		// Token: 0x060099C1 RID: 39361 RVA: 0x004C9BF8 File Offset: 0x004C7DF8
		public static void RemoveIgnoreInputCommands(IEnumerable<ECommand> commands)
		{
			foreach (ECommand item in commands)
			{
				PlayerOwner.ignoredCommands.Remove(item);
			}
		}

		// Token: 0x060099C2 RID: 39362 RVA: 0x001DE0F6 File Offset: 0x001DC2F6
		public virtual void InitBattleUIScreen()
		{
		}

		// Token: 0x060099C3 RID: 39363 RVA: 0x001DE0F8 File Offset: 0x001DC2F8
		public virtual void ShowBattleUIScreen()
		{
		}

		// Token: 0x060099C4 RID: 39364 RVA: 0x001DE0FA File Offset: 0x001DC2FA
		public override void CleanupOnDestroy()
		{
			GamePlayerOwner.player_1 = null;
			this.vmethod_1();
			base.CleanupOnDestroy();
		}

		// Token: 0x060099C5 RID: 39365 RVA: 0x004C9C48 File Offset: 0x004C7E48
		public override void vmethod_1()
		{
			if (base.State != PlayerOwner.EState.Started)
			{
				return;
			}
			using (GClass4062.ReleaseBeginSampleWithToken("GamePlayerOwner:203.Stop", "Stop"))
			{
				foreach (UIInputNode uiinputNode in this._children.OfType<UIInputNode>().Where(new Func<UIInputNode, bool>(GamePlayerOwner.Class1712.class1712_0.method_0)))
				{
					uiinputNode.Close();
				}
				StaticManager.Instance.StartCoroutine(this.CloseBattleUi());
				GamePlayerOwner.SetIgnoreInput(false);
				GamePlayerOwner.SetIgnoreInputInNPCDialog(false);
				GamePlayerOwner.SetIgnoreInputWithKeepResetLook(false);
				base.vmethod_1();
			}
		}

		// Token: 0x060099C6 RID: 39366
		public abstract IEnumerator CloseBattleUi();

		// Token: 0x060099C7 RID: 39367 RVA: 0x001DE10E File Offset: 0x001DC30E
		public void CloseObjectivesPanel()
		{
			this.battleUIPanelExtraction_0.Close();
		}

		// Token: 0x060099C8 RID: 39368 RVA: 0x001DE11B File Offset: 0x001DC31B
		public void ShowObjectivesPanel(string text, float time)
		{
			this.battleUIPanelExtraction_0.Show(text, time);
		}

		// Token: 0x060099C9 RID: 39369 RVA: 0x001DE12A File Offset: 0x001DC32A
		public void LateUpdate()
		{
			base.Player.ExternalInteraction();
			base.Player.InteractionRaycast();
			this.method_12();
			this.method_5();
		}

		// Token: 0x060099CA RID: 39370 RVA: 0x004C9D1C File Offset: 0x004C7F1C
		public void method_5()
		{
			if (this._headLightsValidator == null)
			{
				return;
			}
			Camera camera = CameraClass.Instance.Camera;
			if (camera == null)
			{
				return;
			}
			Transform transform = camera.transform;
			this._headLightsValidator.Update(transform.position, transform.eulerAngles);
		}

		// Token: 0x060099CB RID: 39371 RVA: 0x001DE14E File Offset: 0x001DC34E
		public void method_6(Weapon.EFireMode fireMode)
		{
			this.BattleUIScreenController.ShowFireMode(fireMode);
		}

		// Token: 0x060099CC RID: 39372 RVA: 0x001DE15C File Offset: 0x001DC35C
		public void method_7(string message)
		{
			this.BattleUIScreenController.ShowAmmoCountZeroingPanel(message);
		}

		// Token: 0x060099CD RID: 39373 RVA: 0x001DE16A File Offset: 0x001DC36A
		public void method_8(int ammoCount, int maxAmmoCount, int mastering, string details, bool foldingMechanimWeapon)
		{
			this.BattleUIScreenController.ShowAmmoDetails(ammoCount, maxAmmoCount, mastering, details, foldingMechanimWeapon);
		}

		// Token: 0x060099CE RID: 39374 RVA: 0x004C9D68 File Offset: 0x004C7F68
		public void method_9(bool isVisible)
		{
			if (isVisible)
			{
				if (Singleton<BackendConfigSettingsClass>.Instance.AzimuthPanelShowsPlayerOrientation)
				{
					this.BattleUIScreenController.ShowAzimuthPanel(new Func<int>(this.method_17));
					return;
				}
				if (base.Player.CompassValue != null)
				{
					this.BattleUIScreenController.ShowAzimuthPanel(base.Player.CompassValue);
					return;
				}
			}
			else
			{
				GInterface472 battleUIScreenController = this.BattleUIScreenController;
				if (battleUIScreenController == null)
				{
					return;
				}
				battleUIScreenController.HideAzimuthPanel();
			}
		}

		// Token: 0x060099CF RID: 39375 RVA: 0x001DE17E File Offset: 0x001DC37E
		public void method_10(EPhraseTrigger trigger, TaggedClip match, TagBank bank, PhraseSpeakerClass baseSpeaker)
		{
			this.BattleUIScreenController.GesturesQuickPanel.TryNotifyPhrasePlayed(trigger, match.Clip.length).HandleExceptions();
		}

		// Token: 0x060099D0 RID: 39376 RVA: 0x001DE1A1 File Offset: 0x001DC3A1
		public override void MumbleStatusChangedHandler(bool active)
		{
			base.MumbleStatusChangedHandler(active);
			if (active)
			{
				this.BattleUIScreenController.GesturesQuickPanel.ToggleBindPanel(base.Player);
				return;
			}
			this.BattleUIScreenController.GesturesQuickPanel.CloseBindPanel();
		}

		// Token: 0x060099D1 RID: 39377 RVA: 0x001DE1D4 File Offset: 0x001DC3D4
		public override void MakeBindActionHandler(int command, bool aggressive)
		{
			base.MakeBindActionHandler(command, aggressive);
			this.MakeBindAction(command, aggressive);
		}

		// Token: 0x060099D2 RID: 39378 RVA: 0x001DE1E6 File Offset: 0x001DC3E6
		public override void QuickMumbleHandler()
		{
			base.QuickMumbleHandler();
			this.QuickMumbleStart();
		}

		// Token: 0x060099D3 RID: 39379 RVA: 0x001DE1F4 File Offset: 0x001DC3F4
		public override void MumbleDropdownChangedHandler(bool active)
		{
			base.MumbleDropdownChangedHandler(active);
			if (active)
			{
				this.ToggleMumbleDropdown();
				return;
			}
			this.CloseMumbleDropdown();
		}

		// Token: 0x060099D4 RID: 39380 RVA: 0x004C9DD0 File Offset: 0x004C7FD0
		public void MakeBindAction(int index, bool aggressive)
		{
			GesturesMenu gesturesMenu = this.BattleUIScreenController.GesturesQuickPanel.GesturesMenu;
			int actionId;
			if (gesturesMenu != null && gesturesMenu.Binds.TryGetValue((ECommand)index, out actionId))
			{
				this.PlayPhraseOrGesture(actionId, aggressive);
			}
		}

		// Token: 0x060099D5 RID: 39381 RVA: 0x004C9E10 File Offset: 0x004C8010
		public void PlayPhraseOrGesture(int actionId, bool aggressive)
		{
			if (GClass3937.IsPlayerGesture(actionId))
			{
				base.Player.vmethod_7((EInteraction)actionId);
				return;
			}
			EPhraseTrigger phrase = (EPhraseTrigger)actionId;
			if (this.BattleUIScreenController.GesturesQuickPanel.IsPhraseAvailable(phrase))
			{
				base.Player.Say(phrase, true, 0f, (ETagStatus)0, 100, aggressive);
				return;
			}
			Debug.Log("Unable to say phrase (" + phrase.ToString() + ")");
		}

		// Token: 0x060099D6 RID: 39382 RVA: 0x004C9E80 File Offset: 0x004C8080
		public void QuickMumbleStart()
		{
			if (!this.BattleUIScreenController.GesturesQuickPanel.DropdownPanelActive && this.bool_3)
			{
				EPhraseTrigger ephraseTrigger = this.BattleUIScreenController.GesturesQuickPanel.ActivateCommand();
				if (ephraseTrigger != EPhraseTrigger.PhraseNone)
				{
					base.Player.Say(ephraseTrigger, true, 0f, (ETagStatus)0, 100, false);
				}
				return;
			}
		}

		// Token: 0x060099D7 RID: 39383 RVA: 0x001DE20D File Offset: 0x001DC40D
		public void ToggleMumbleDropdown()
		{
			this.method_11(!this.BattleUIScreenController.GesturesQuickPanel.DropdownPanelActive);
		}

		// Token: 0x060099D8 RID: 39384 RVA: 0x001DE228 File Offset: 0x001DC428
		public void CloseMumbleDropdown()
		{
			this.method_11(false);
		}

		// Token: 0x060099D9 RID: 39385 RVA: 0x004C9ED4 File Offset: 0x004C80D4
		public void method_11(bool value)
		{
			if (this.coroutine_1 != null)
			{
				base.StopCoroutine(this.coroutine_1);
				this.coroutine_1 = null;
			}
			if (value)
			{
				this.coroutine_1 = this.WaitSeconds(0.2f, new Action(this.method_18));
				return;
			}
			if (this.BattleUIScreenController.GesturesQuickPanel.DropdownPanelActive)
			{
				this.BattleUIScreenController.GesturesQuickPanel.CloseDropdown(new Action<EPhraseTrigger>(this.method_19));
			}
			this.WaitSeconds(0.3f, new Action(this.method_20));
		}

		// Token: 0x060099DA RID: 39386 RVA: 0x004C9F64 File Offset: 0x004C8164
		public void method_12()
		{
			Door door = base.Player.InteractableObject as Door;
			if (door == null || !base.Player.HealthController.IsAlive)
			{
				return;
			}
			bool flag;
			if ((flag = door.IsBreachAngle(base.Player.Position)) && !this.bool_5)
			{
				this.bool_5 = true;
				this.InteractionsChangedHandler();
				return;
			}
			if (!flag && this.bool_5)
			{
				this.bool_5 = false;
				this.InteractionsChangedHandler();
			}
		}

		// Token: 0x060099DB RID: 39387 RVA: 0x004C9FDC File Offset: 0x004C81DC
		public override void TranslateAxes(ref float[] axes)
		{
			if (GamePlayerOwner.bool_0)
			{
				return;
			}
			if (GamePlayerOwner.IgnoreInputWithKeepResetLook)
			{
				if (base.Player.IsResettingLook)
				{
					base.TranslateAxes(ref axes);
				}
				return;
			}
			if (GamePlayerOwner.IgnoreInputInNPCDialog)
			{
				if (base.Player.IsLooking || base.Player.IsResettingLook || axes[4] != 0f || axes[5] != 0f)
				{
					axes[0] = 0f;
					axes[1] = 0f;
					base.TranslateAxes(ref axes);
				}
				return;
			}
			base.TranslateAxes(ref axes);
		}

		// Token: 0x060099DC RID: 39388 RVA: 0x004CA068 File Offset: 0x004C8268
		public bool method_13(ECommand command)
		{
			return ((!GamePlayerOwner.IgnoreInputInNPCDialog && !GamePlayerOwner.IgnoreInputWithKeepResetLook) || command == ECommand.ResetLookDirection || command == ECommand.DisplayTimer || command == ECommand.DisplayTimerAndExits) && (!GamePlayerOwner.bool_0 || command == ECommand.ChangePointOfView || command == ECommand.ToggleTalk || command == ECommand.StopTalk) && base.Player.HealthController.IsAlive;
		}

		// Token: 0x060099DD RID: 39389 RVA: 0x001DE231 File Offset: 0x001DC431
		public Weapon GetCurrentWeapon()
		{
			return this.ifirearmHandsController_0.Item;
		}

		// Token: 0x060099DE RID: 39390 RVA: 0x001DE23E File Offset: 0x001DC43E
		public bool CanSwitchMagazine()
		{
			return this.ifirearmHandsController_0 != null && !GamePlayerOwner.IgnoreInputInNPCDialog && !GamePlayerOwner.IgnoreInputWithKeepResetLook && !GamePlayerOwner.bool_0 && base.Player.HealthController.IsAlive && this.ifirearmHandsController_0.CanStartReload();
		}

		// Token: 0x060099DF RID: 39391 RVA: 0x004CA0BC File Offset: 0x004C82BC
		public void SwitchMagazine(Weapon weapon, Item item)
		{
			if (item != null && item.Owner == base.Player.InventoryController && this.CanSwitchMagazine())
			{
				if (weapon == this.GetCurrentWeapon())
				{
					InventoryController inventoryController = base.Player.InventoryController;
					MagazineItemClass magazineItemClass = item as MagazineItemClass;
					if (magazineItemClass != null && (weapon.ReloadMode == Weapon.EReloadMode.ExternalMagazine || weapon.ReloadMode == Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport || (weapon.ReloadMode == Weapon.EReloadMode.InternalMagazine && weapon.GetCurrentMagazine() == null)))
					{
						MagazineItemClass currentMagazine = weapon.GetCurrentMagazine();
						Slot magazineSlot = weapon.GetMagazineSlot();
						if (!InteractionsHandlerClass.CheckMoveIgnoringTargetItem(magazineItemClass, magazineSlot, inventoryController).Succeeded)
						{
							return;
						}
						GClass3393 itemAddress = (currentMagazine != null) ? this.method_21(currentMagazine) : null;
						this.ifirearmHandsController_0.ReloadMag(magazineItemClass, itemAddress, null);
						return;
					}
					else
					{
						AmmoItemClass ammoItemClass = item as AmmoItemClass;
						if (ammoItemClass == null)
						{
							return;
						}
						if (weapon.IsUnderBarrelDeviceActive)
						{
							this.ifirearmHandsController_0.ReloadGrenadeLauncher(new AmmoPackReloadingClass(new List<AmmoItemClass>
							{
								ammoItemClass
							}), null);
							return;
						}
						if (weapon.SupportsInternalReload)
						{
							if (weapon is RevolverItemClass)
							{
								this.ifirearmHandsController_0.ReloadCylinderMagazine(new AmmoPackReloadingClass(new List<AmmoItemClass>
								{
									ammoItemClass
								}), null, false);
								return;
							}
							this.ifirearmHandsController_0.ReloadWithAmmo(new AmmoPackReloadingClass(new List<AmmoItemClass>
							{
								ammoItemClass
							}), null);
							return;
						}
						else
						{
							if (weapon.ReloadMode != Weapon.EReloadMode.OnlyBarrel)
							{
								Debug.LogError("This is strange: " + weapon.ReloadMode.ToString() + "\n" + ((item != null) ? item.ToString() : null));
								return;
							}
							Slot slot = weapon.IsMultiBarrel ? weapon.FirstFreeChamberSlot : weapon.Chambers[0];
							if (slot == null)
							{
								return;
							}
							AmmoItemClass ammoItemClass2 = slot.ContainedItem as AmmoItemClass;
							GClass3393 placeToPutContainedAmmoMagazine = (ammoItemClass2 == null || ammoItemClass2.IsUsed) ? null : this.method_21(ammoItemClass2);
							this.ifirearmHandsController_0.ReloadBarrels(new AmmoPackReloadingClass(new List<AmmoItemClass>
							{
								ammoItemClass
							}), placeToPutContainedAmmoMagazine, null);
							return;
						}
					}
				}
			}
		}

		// Token: 0x060099E0 RID: 39392 RVA: 0x001DE27C File Offset: 0x001DC47C
		public bool CanUseMeds()
		{
			return !GamePlayerOwner.IgnoreInputInNPCDialog && !GamePlayerOwner.IgnoreInputWithKeepResetLook && !GamePlayerOwner.bool_0 && base.Player.HealthController.IsAlive;
		}

		// Token: 0x060099E1 RID: 39393 RVA: 0x004CA2A0 File Offset: 0x004C84A0
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (!this.method_13(command))
			{
				return InputNode.ETranslateResult.BlockAll;
			}
			base.Player.CurrentManagedState.Cancel();
			if (this.TranslateInventoryScreenInput(command))
			{
				return InputNode.ETranslateResult.BlockAll;
			}
			if (this.TranslateExitScreenInput(command))
			{
				return InputNode.ETranslateResult.BlockAll;
			}
			if (command != ECommand.DisplayTimer)
			{
				if (command == ECommand.DisplayTimerAndExits)
				{
					this._timerPanel.ShowTimer(true, true);
				}
			}
			else
			{
				this._timerPanel.ShowTimer(false, false);
				this.BattleUIScreenController.ShowRaidTime();
			}
			base.TranslateCommand(command);
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x060099E2 RID: 39394 RVA: 0x001DE2A5 File Offset: 0x001DC4A5
		public virtual bool TranslateInventoryScreenInput(ECommand command)
		{
			if (!command.IsCommand(ECommand.ToggleInventory))
			{
				return false;
			}
			base.Player.SetInventoryOpened(true);
			return true;
		}

		// Token: 0x060099E3 RID: 39395 RVA: 0x001DE2C0 File Offset: 0x001DC4C0
		public virtual bool TranslateExitScreenInput(ECommand command)
		{
			return command.IsCommand(ECommand.Escape);
		}

		// Token: 0x060099E4 RID: 39396
		public abstract void CloseInventoryIfOpen();

		// Token: 0x060099E5 RID: 39397 RVA: 0x001DE2CA File Offset: 0x001DC4CA
		public virtual void ShowInventoryScreenLoot(CompoundItem loot, Action callback, bool isFakeContainer = false)
		{
		}

		// Token: 0x060099E6 RID: 39398 RVA: 0x004CA31C File Offset: 0x004C851C
		public void method_14(GameObject model)
		{
			Transform[] tactical = base.Player.PlayerBones.Head.Original.GetComponentsInChildrenActiveIgnoreFirstLevel<TacticalComboVisualController>().Select(new Func<TacticalComboVisualController, Transform>(GamePlayerOwner.Class1712.class1712_0.method_3)).ToArray<Transform>();
			Camera camera = CameraClass.Instance.Camera;
			Transform camTr = (camera != null) ? camera.transform : null;
			this._headLightsValidator.ValidateAllLights(tactical, camTr);
		}

		// Token: 0x060099E7 RID: 39399 RVA: 0x004CA394 File Offset: 0x004C8594
		public virtual void InteractionsChangedHandler()
		{
			GInterface177 ginterface = base.Player.InteractableObject;
			GInterface177 interactive;
			if ((interactive = ginterface) == null)
			{
				ginterface = base.Player.PlaceItemZone;
				if ((interactive = ginterface) == null)
				{
					ginterface = base.Player.BtrInteractionSide;
					if ((interactive = ginterface) == null)
					{
						ginterface = base.Player.TripwireInteractionTrigger;
						if ((interactive = ginterface) == null)
						{
							ginterface = base.Player.EventObjectInteractive;
							interactive = (ginterface ?? base.Player.ExfiltrationPoint);
						}
					}
				}
			}
			ActionsReturnClass actionsReturnClass = GetActionsClass.GetAvailableActions(this, interactive);
			TransitInteractionControllerAbstractClass transitInteractionControllerAbstractClass;
			if (actionsReturnClass == null && TransitControllerAbstractClass.Exist<TransitInteractionControllerAbstractClass>(out transitInteractionControllerAbstractClass))
			{
				actionsReturnClass = transitInteractionControllerAbstractClass.AvailableInteractionState;
			}
			if (actionsReturnClass != null)
			{
				actionsReturnClass.InitSelected();
			}
			this.AvailableInteractionState.Value = actionsReturnClass;
		}

		// Token: 0x060099E8 RID: 39400 RVA: 0x001DE2CC File Offset: 0x001DC4CC
		public void ClearInteractionState()
		{
			this.AvailableInteractionState.Value = null;
		}

		// Token: 0x060099E9 RID: 39401 RVA: 0x004CA430 File Offset: 0x004C8630
		public void DisplayPreloaderUiNotification(string message)
		{
			NotificationManagerClass.DisplayMessageNotification(message, ENotificationDurationType.Default, ENotificationIconType.Default, null);
		}

		// Token: 0x060099EA RID: 39402 RVA: 0x004CA450 File Offset: 0x004C8650
		public override void SetHandsController(IFirearmHandsController controller)
		{
			base.SetHandsController(controller);
			this.compositeDisposableClass.Dispose();
			this.ifirearmHandsController_0 = controller;
			this.compositeDisposableClass.BindState<bool>(this.ifirearmHandsController_0.CompassState, new Action<bool>(this.method_15));
			base.Player.SetInventoryOpened(CurrentScreenSingletonClass.Instance.CheckCurrentScreen(EEftScreenType.Inventory));
		}

		// Token: 0x060099EB RID: 39403 RVA: 0x001DE2DA File Offset: 0x001DC4DA
		public void method_15(bool isActive)
		{
			if (!isActive && base.Player.PointOfView == EPointOfView.FirstPerson && this.BattleUIScreenController != null)
			{
				this.BattleUIScreenController.HideAzimuthPanel();
			}
		}

		// Token: 0x060099EC RID: 39404 RVA: 0x001DE2FF File Offset: 0x001DC4FF
		public override void SetHandsController(IHandsThrowController grenadeController)
		{
			base.SetHandsController(grenadeController);
			base.Player.SetInventoryOpened(CurrentScreenSingletonClass.Instance.CheckCurrentScreen(EEftScreenType.Inventory));
		}

		// Token: 0x060099ED RID: 39405 RVA: 0x001DE31F File Offset: 0x001DC51F
		public override void SetHandsController(GInterface198 controller)
		{
			base.SetHandsController(controller);
			this.ifirearmHandsController_0 = null;
			base.Player.SetInventoryOpened(CurrentScreenSingletonClass.Instance.CheckCurrentScreen(EEftScreenType.Inventory));
		}

		// Token: 0x060099EE RID: 39406 RVA: 0x001DE346 File Offset: 0x001DC546
		public override void ResetHands()
		{
			this.ifirearmHandsController_0 = null;
		}

		// Token: 0x060099EF RID: 39407 RVA: 0x004CA4B0 File Offset: 0x004C86B0
		public void method_16()
		{
			GamePlayerOwner.Class1715 @class = new GamePlayerOwner.Class1715();
			@class.gamePlayerOwner_0 = this;
			foreach (Item item in base.Player.InventoryController.Inventory.AllRealPlayerItems)
			{
				this.hashSet_1.Add(item.Id);
			}
			@class.wishlistManager = base.Player.Profile.WishlistManager;
			base.Player.InventoryController.AddItemEvent += @class.method_1;
			this.OnDestroyCompositeDisposable.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x060099F0 RID: 39408 RVA: 0x004CA574 File Offset: 0x004C8774
		public void ReleaseTactical()
		{
			if (Singleton<SharedGameSettingsClass>.Instance.Game.Settings.TacticalInputMode == GClass1085.ETacticalInputMode.Hold && this.ifirearmHandsController_0 != null)
			{
				FirearmLightStateStruct[] array = this.ifirearmHandsController_0.Item.AllSlots.Select(new Func<Slot, Item>(GamePlayerOwner.Class1712.class1712_0.method_4)).GetComponents<LightComponent>().Select(new Func<LightComponent, FirearmLightStateStruct>(GamePlayerOwner.Class1712.class1712_0.method_5)).ToArray<FirearmLightStateStruct>();
				if (!array.IsNullOrEmpty<FirearmLightStateStruct>())
				{
					if (array.Any(new Func<FirearmLightStateStruct, bool>(GamePlayerOwner.Class1712.class1712_0.method_6)))
					{
						for (int i = 0; i < array.Length; i++)
						{
							array[i].IsActive = false;
						}
						if (this.ifirearmHandsController_0.SetLightsState(array, true, false))
						{
							base.Player.PlayTacticalSound();
						}
						return;
					}
				}
				return;
			}
		}

		// Token: 0x060099F1 RID: 39409 RVA: 0x001DE34F File Offset: 0x001DC54F
		public void OnApplicationFocus(bool hasFocus)
		{
			if (!hasFocus)
			{
				this.ReleaseTactical();
			}
		}

		// Token: 0x060099F2 RID: 39410 RVA: 0x001DE35A File Offset: 0x001DC55A
		public void OnApplicationQuit()
		{
			this.ReleaseTactical();
		}

		// Token: 0x060099F3 RID: 39411 RVA: 0x001DE362 File Offset: 0x001DC562
		public GamePlayerOwner()
		{
		}

		// Token: 0x060099F4 RID: 39412 RVA: 0x001DE392 File Offset: 0x001DC592
		[CompilerGenerated]
		public int method_17()
		{
			return (int)Vector3.SignedAngle(Singleton<LevelSettings>.Instance.NorthVector, Quaternion.Euler(0f, base.Player.MovementContext.Yaw, 0f) * Vector3.forward, Vector3.up);
		}

		// Token: 0x060099F5 RID: 39413 RVA: 0x001DE3D2 File Offset: 0x001DC5D2
		[CompilerGenerated]
		public void method_18()
		{
			this.bool_3 = false;
			this.BattleUIScreenController.GesturesQuickPanel.ShowDropdown();
		}

		// Token: 0x060099F6 RID: 39414 RVA: 0x001DE3EB File Offset: 0x001DC5EB
		[CompilerGenerated]
		public void method_19(EPhraseTrigger x)
		{
			base.Player.Say(x, true, 0f, (ETagStatus)0, 100, false);
		}

		// Token: 0x060099F7 RID: 39415 RVA: 0x001DE403 File Offset: 0x001DC603
		[CompilerGenerated]
		public void method_20()
		{
			this.bool_3 = true;
		}

		// Token: 0x060099F8 RID: 39416 RVA: 0x004CA678 File Offset: 0x004C8878
		[CompilerGenerated]
		public GClass3393 method_21(Item searchItem)
		{
			GamePlayerOwner.Class1714 @class = new GamePlayerOwner.Class1714();
			@class.searchItem = searchItem;
			return base.Player.InventoryController.Inventory.Equipment.GetPrioritizedGridsForUnloadedObject(false).Select(new Func<StashGridClass, GClass3393>(@class.method_0)).Where(new Func<GClass3393, bool>(GamePlayerOwner.Class1712.class1712_0.method_1)).OrderBy(new Func<GClass3393, int>(GamePlayerOwner.Class1712.class1712_0.method_2)).FirstOrDefault<GClass3393>();
		}

		// Token: 0x04007D67 RID: 32103
		private static bool bool_0;

		// Token: 0x04007D68 RID: 32104
		[CompilerGenerated]
		private static bool bool_1;

		// Token: 0x04007D69 RID: 32105
		[CompilerGenerated]
		private static bool bool_2;

		// Token: 0x04007D6A RID: 32106
		private Coroutine coroutine_1;

		// Token: 0x04007D6B RID: 32107
		private bool bool_3 = true;

		// Token: 0x04007D6C RID: 32108
		protected LocationSettingsClass.Location _location;

		// Token: 0x04007D6D RID: 32109
		private BattleUIPanelExtraction battleUIPanelExtraction_0;

		// Token: 0x04007D6E RID: 32110
		protected ExtractionTimersPanel _timerPanel;

		// Token: 0x04007D6F RID: 32111
		private ConsoleScreen consoleScreen_0;

		// Token: 0x04007D70 RID: 32112
		private IFirearmHandsController ifirearmHandsController_0;

		// Token: 0x04007D71 RID: 32113
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x04007D72 RID: 32114
		private bool bool_4;

		// Token: 0x04007D73 RID: 32115
		protected InsuranceCompanyClass _insurance;

		// Token: 0x04007D74 RID: 32116
		private bool bool_5;

		// Token: 0x04007D75 RID: 32117
		[CompilerGenerated]
		private IBackEndSession iBackEndSession;

		// Token: 0x04007D76 RID: 32118
		protected GInterface472 BattleUIScreenController;

		// Token: 0x04007D77 RID: 32119
		protected GameDateTime _gameDateTime;

		// Token: 0x04007D78 RID: 32120
		private static Player player_1;

		// Token: 0x04007D79 RID: 32121
		private readonly HashSet<MongoID> hashSet_1 = new HashSet<MongoID>();

		// Token: 0x04007D7A RID: 32122
		protected GClass2073 _headLightsValidator;

		// Token: 0x04007D7B RID: 32123
		[CompilerGenerated]
		private Action action_2;

		// Token: 0x04007D7C RID: 32124
		public readonly BindableStateClass<ActionsReturnClass> AvailableInteractionState = new BindableStateClass<ActionsReturnClass>();

		// Token: 0x02002C3D RID: 11325
		[CompilerGenerated]
		[Serializable]
		public class Class1712
		{
			// Token: 0x0601301C RID: 77852 RVA: 0x002468B8 File Offset: 0x00244AB8
			public bool method_0(UIInputNode child)
			{
				return child != null && child.gameObject.activeSelf && !(child is ConsoleScreen);
			}

			// Token: 0x0601301D RID: 77853 RVA: 0x002468DE File Offset: 0x00244ADE
			public bool method_1(GClass3393 g)
			{
				return g != null;
			}

			// Token: 0x0601301E RID: 77854 RVA: 0x002468E4 File Offset: 0x00244AE4
			public int method_2(GClass3393 g)
			{
				return g.Grid.GridWidth * g.Grid.GridHeight;
			}

			// Token: 0x0601301F RID: 77855 RVA: 0x002468FD File Offset: 0x00244AFD
			public Transform method_3(TacticalComboVisualController x)
			{
				return x.transform;
			}

			// Token: 0x06013020 RID: 77856 RVA: 0x00246905 File Offset: 0x00244B05
			public Item method_4(Slot x)
			{
				return x.ContainedItem;
			}

			// Token: 0x06013021 RID: 77857 RVA: 0x006AD8C8 File Offset: 0x006ABAC8
			public FirearmLightStateStruct method_5(LightComponent x)
			{
				return new FirearmLightStateStruct
				{
					Id = x.Item.Id,
					IsActive = x.IsActive,
					LightMode = x.SelectedMode
				};
			}

			// Token: 0x06013022 RID: 77858 RVA: 0x0024690D File Offset: 0x00244B0D
			public bool method_6(FirearmLightStateStruct x)
			{
				return x.IsActive;
			}

			// Token: 0x0400F969 RID: 63849
			public static readonly GamePlayerOwner.Class1712 class1712_0 = new GamePlayerOwner.Class1712();

			// Token: 0x0400F96A RID: 63850
			public static Func<UIInputNode, bool> func_0;

			// Token: 0x0400F96B RID: 63851
			public static Func<GClass3393, bool> func_1;

			// Token: 0x0400F96C RID: 63852
			public static Func<GClass3393, int> func_2;

			// Token: 0x0400F96D RID: 63853
			public static Func<TacticalComboVisualController, Transform> func_3;

			// Token: 0x0400F96E RID: 63854
			public static Func<Slot, Item> func_4;

			// Token: 0x0400F96F RID: 63855
			public static Func<LightComponent, FirearmLightStateStruct> func_5;

			// Token: 0x0400F970 RID: 63856
			public static Func<FirearmLightStateStruct, bool> func_6;
		}

		// Token: 0x02002C3E RID: 11326
		[CompilerGenerated]
		public class Class1713<T> where T : GamePlayerOwner
		{
			// Token: 0x06013024 RID: 77860 RVA: 0x0024691D File Offset: 0x00244B1D
			public void method_0(GEventArgs3 removeItemEventArgs)
			{
				this.owner.ClearInteractionState();
			}

			// Token: 0x06013025 RID: 77861 RVA: 0x006AD90C File Offset: 0x006ABB0C
			public void method_1()
			{
				this.player.OnPropVisibility -= this.owner.method_9;
				this.player.OnShowAmmoCountZeroingPanel -= this.owner.method_7;
				this.player.OnShowFireMode -= this.owner.method_6;
				this.player.OnShowAmmoDetails -= this.owner.method_8;
				this.player.PossibleInteractionsChanged -= this.owner.InteractionsChangedHandler;
				this.player.Speaker.OnPhraseTold -= this.owner.method_10;
				this.player.InventoryController.RemoveItemEvent -= this.method_0;
			}

			// Token: 0x0400F971 RID: 63857
			public T owner;

			// Token: 0x0400F972 RID: 63858
			public Player player;
		}

		// Token: 0x02002C3F RID: 11327
		[CompilerGenerated]
		public class Class1714
		{
			// Token: 0x06013027 RID: 77863 RVA: 0x00246937 File Offset: 0x00244B37
			public GClass3393 method_0(StashGridClass grid)
			{
				return grid.FindLocationForItem(this.searchItem);
			}

			// Token: 0x0400F973 RID: 63859
			public Item searchItem;
		}

		// Token: 0x02002C40 RID: 11328
		[CompilerGenerated]
		public class Class1715
		{
			// Token: 0x06013029 RID: 77865 RVA: 0x0024694D File Offset: 0x00244B4D
			public void method_0()
			{
				this.gamePlayerOwner_0.Player.InventoryController.AddItemEvent -= this.method_1;
			}

			// Token: 0x0601302A RID: 77866 RVA: 0x006ADA04 File Offset: 0x006ABC04
			public void method_1(GEventArgs2 args)
			{
				if (args.Status == CommandStatus.Begin && args.Item.Owner == this.gamePlayerOwner_0.Player.InventoryController)
				{
					foreach (Item item in args.Item.GetAllItems())
					{
						this.gamePlayerOwner_0.hashSet_1.Add(item.Id);
					}
				}
				if (args.Status == CommandStatus.Failed && args.Item.Owner == this.gamePlayerOwner_0.Player.InventoryController)
				{
					foreach (Item item2 in args.Item.GetAllItems())
					{
						this.gamePlayerOwner_0.hashSet_1.Remove(item2.Id);
					}
				}
				if (args.Status != CommandStatus.Succeed)
				{
					return;
				}
				IEnumerable<Item> enumerable;
				if (!(args.Item is RandomLootContainerItemClass))
				{
					enumerable = args.Item.GetAllItems();
				}
				else
				{
					IEnumerable<Item> enumerable2 = new Item[]
					{
						args.Item
					};
					enumerable = enumerable2;
				}
				foreach (Item item3 in enumerable)
				{
					EWishlistGroup wishlistGroup;
					if (GClass2067.IsNotificationsEnableInRaid() && this.gamePlayerOwner_0.Player.InventoryController.Examined(item3) && !this.gamePlayerOwner_0.hashSet_1.Contains(item3.Id) && this.wishlistManager.IsInWishlist(item3.TemplateId, true, out wishlistGroup))
					{
						NotificationManagerClass.DisplayNotification(new GClass2561(item3.TemplateId, wishlistGroup));
					}
					this.gamePlayerOwner_0.hashSet_1.Add(item3.Id);
				}
			}

			// Token: 0x0400F974 RID: 63860
			public GamePlayerOwner gamePlayerOwner_0;

			// Token: 0x0400F975 RID: 63861
			public GClass2067 wishlistManager;
		}
	}
}
