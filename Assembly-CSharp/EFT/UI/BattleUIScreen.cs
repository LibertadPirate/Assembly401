using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Communications;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Gestures;
using EFT.UI.Screens;
using EFT.UI.Settings;
using EFT.WeaponMounting;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D8B RID: 7563
	public abstract class BattleUIScreen<TController, TScreenType> : BaseScreen<TController, BattleUIScreen<TController, TScreenType>, TScreenType> where TController : UserInterfaceClass<TScreenType>.GClass3860<TController, BattleUIScreen<TController, TScreenType>>, GInterface472 where TScreenType : struct, Enum
	{
		// Token: 0x170027E2 RID: 10210
		// (get) Token: 0x0600E78D RID: 59277 RVA: 0x002123F2 File Offset: 0x002105F2
		public InventoryScreenQuickAccessPanel QuickAccessPanel
		{
			get
			{
				return this._quickAccessPanel;
			}
		}

		// Token: 0x170027E3 RID: 10211
		// (get) Token: 0x0600E78E RID: 59278 RVA: 0x002123FA File Offset: 0x002105FA
		public ActionPanel ActionPanel
		{
			get
			{
				return this._actionPanel;
			}
		}

		// Token: 0x170027E4 RID: 10212
		// (get) Token: 0x0600E78F RID: 59279 RVA: 0x00212402 File Offset: 0x00210602
		public GesturesQuickPanel GesturesQuickPanel
		{
			get
			{
				return this._gesturesPanel;
			}
		}

		// Token: 0x170027E5 RID: 10213
		// (get) Token: 0x0600E790 RID: 59280 RVA: 0x0021240A File Offset: 0x0021060A
		public LocationTimeUIPanel LocationTimePanel
		{
			get
			{
				return this._locationTimePanel;
			}
		}

		// Token: 0x170027E6 RID: 10214
		// (get) Token: 0x0600E791 RID: 59281 RVA: 0x00212412 File Offset: 0x00210612
		public EVisibilityMode EVisibilityMode_0
		{
			get
			{
				return Singleton<SharedGameSettingsClass>.Instance.Game.Settings.QuickSlotsVisibility;
			}
		}

		// Token: 0x170027E7 RID: 10215
		// (get) Token: 0x0600E792 RID: 59282 RVA: 0x0021242D File Offset: 0x0021062D
		public EVisibilityMode EVisibilityMode_1
		{
			get
			{
				return Singleton<SharedGameSettingsClass>.Instance.Game.Settings.StaminaVisibility;
			}
		}

		// Token: 0x170027E8 RID: 10216
		// (get) Token: 0x0600E793 RID: 59283 RVA: 0x00212448 File Offset: 0x00210648
		public EVisibilityMode EVisibilityMode_2
		{
			get
			{
				return Singleton<SharedGameSettingsClass>.Instance.Game.Settings.HealthVisibility;
			}
		}

		// Token: 0x0600E794 RID: 59284 RVA: 0x00212463 File Offset: 0x00210663
		public override void Show(TController controller)
		{
			this.gparam_0 = controller;
			this.Show(controller.Owner);
		}

		// Token: 0x0600E795 RID: 59285 RVA: 0x005B0D58 File Offset: 0x005AEF58
		public void Show(GamePlayerOwner owner)
		{
			this.UI.Dispose();
			this.player_0 = owner.Player;
			this.ShowGameObject(false);
			this.method_3();
			UIEventSystem.Instance.Disable();
			this._characterHealthPanel.Show(this.player_0.HealthController);
			this._battleStancePanel.Show(this.player_0);
			this._gesturesPanel.Show(owner);
			this.ActionPanel.Show(owner);
			this._locationTimePanel.Initialize();
			this.UpdatePanelsVisibility(false);
		}

		// Token: 0x0600E796 RID: 59286 RVA: 0x005B0DE4 File Offset: 0x005AEFE4
		public void method_3()
		{
			BattleUIScreen<TController, TScreenType>.Class2767 @class = new BattleUIScreen<TController, TScreenType>.Class2767();
			@class.battleUIScreen_0 = this;
			this.gparam_0.SubscribeOnMalfunctions(new Action<Weapon>(this.method_11));
			this.player_0.HandsChangingEvent += this.method_14;
			this.player_0.HandsChangedEvent += this.method_13;
			this.player_0.Physical.OverweightIncreased += this.method_15;
			this.player_0.Physical.Stamina.OnChanged += this.method_17;
			this.player_0.Physical.HandsStamina.OnChanged += this.method_17;
			this.player_0.Physical.OnSprintStateChangedEvent += this.method_18;
			this.player_0.MovementContext.OnSmoothedPoseLevelChange += @class.method_2;
			this.player_0.MovementContext.OnMaxSpeedChangedEvent += @class.method_4;
			this.player_0.OnSpeedChangedEvent += @class.method_3;
			this.player_0.HealthController.ApplyDamageEvent += @class.method_5;
			this.player_0.HealthController.EffectRemovedEvent += this.method_4;
			this.player_0.OnSightChangedEvent += this.method_6;
			this.player_0.OnSmoothSightChange += this.method_7;
			this.player_0.OnTacticalInteractionChanged += this.method_8;
			this.player_0.OnStartQuickdrawPistol += this.method_9;
			this.player_0.HealthController.EffectStartedEvent += this.method_10;
			this.player_0.MovementContext.PlayerMountingPointData.OnMountedStateChanged += this.method_17;
			if (this.player_0.WeaponMountingComponent != null)
			{
				IWeaponMountingComponent weaponMountingComponent = this.player_0.WeaponMountingComponent;
				weaponMountingComponent.OnNothingFound = (Action)Delegate.Combine(weaponMountingComponent.OnNothingFound, new Action(this.method_17));
			}
			@class.voipController = this.player_0.VoipController;
			if (@class.voipController != null)
			{
				this.UI.BindState<bool>(@class.voipController.HasInteraction, new Action<bool>(this.method_19));
				this.UI.BindState<EVoipControllerStatus>(@class.voipController.Status, new Action<EVoipControllerStatus>(BattleUIScreen<TController, TScreenType>.Class2766.class2766_0.method_0));
				@class.voipController.AbuseNotification += BattleUIScreen<TController, TScreenType>.smethod_0;
				this.UI.AddDisposable(new Action(@class.method_0));
			}
			this.UI.AddDisposable(new Action(@class.method_1));
		}

		// Token: 0x0600E797 RID: 59287 RVA: 0x0021247D File Offset: 0x0021067D
		public void method_4(IEffect effect)
		{
			if (!this._characterHealthPanel.AutoHide)
			{
				this.method_16(true);
			}
		}

		// Token: 0x0600E798 RID: 59288 RVA: 0x00212493 File Offset: 0x00210693
		public void ShowAmmoCountZeroingPanel(string message, string details = null)
		{
			TController tcontroller = this.ScreenController;
			if (tcontroller != null && !tcontroller.AzimuthActive)
			{
				this._ammoCountPanel.Show(message, details);
			}
		}

		// Token: 0x0600E799 RID: 59289 RVA: 0x002124BE File Offset: 0x002106BE
		public void ShowFireMode(Weapon.EFireMode fireMode)
		{
			TController tcontroller = this.ScreenController;
			if (tcontroller != null && !tcontroller.AzimuthActive)
			{
				this._ammoCountPanel.ShowFireMode(fireMode);
			}
		}

		// Token: 0x0600E79A RID: 59290 RVA: 0x005B10D4 File Offset: 0x005AF2D4
		public void ShowAmmoDetails(int ammoCount, int maxAmmoCount, int mastering, string details, bool foldingMechanimWeapon)
		{
			string message = foldingMechanimWeapon ? AmmoCountPanel.GetAmmoCountByLevelForFoldingMechanismWeapon(ammoCount, maxAmmoCount) : AmmoCountPanel.GetAmmoCountByLevel(ammoCount, maxAmmoCount, mastering);
			TController tcontroller = this.ScreenController;
			if (tcontroller != null && tcontroller.AzimuthActive)
			{
				this.HideAzimuth();
			}
			this._ammoCountPanel.Show(message, details);
		}

		// Token: 0x0600E79B RID: 59291 RVA: 0x002124E8 File Offset: 0x002106E8
		public void ShowAzimuth(Func<int> valueGetter)
		{
			this._azimuthPanel.Show(valueGetter);
			this._ammoCountPanel.Hide();
		}

		// Token: 0x0600E79C RID: 59292 RVA: 0x00212501 File Offset: 0x00210701
		public void HideAzimuth()
		{
			this._azimuthPanel.Hide();
		}

		// Token: 0x0600E79D RID: 59293 RVA: 0x0021250E File Offset: 0x0021070E
		public void ShowRaidTime()
		{
			this._locationTimePanel.Show();
		}

		// Token: 0x0600E79E RID: 59294 RVA: 0x0021251B File Offset: 0x0021071B
		public void method_5()
		{
			this._locationTimePanel.Hide();
		}

		// Token: 0x0600E79F RID: 59295 RVA: 0x005B1124 File Offset: 0x005AF324
		public void method_6(SightComponent sightComponent)
		{
			if (sightComponent == null || sightComponent.AdjustableOpticData.IsAdjustableOptic)
			{
				return;
			}
			float currentOpticZoom = sightComponent.GetCurrentOpticZoom();
			if (currentOpticZoom <= 1f && !sightComponent.HasCurrentZoomGreaterThenOne())
			{
				return;
			}
			string message = string.Format("x{0}", currentOpticZoom);
			this._opticCratePanel.Show(message);
			this.method_5();
		}

		// Token: 0x0600E7A0 RID: 59296 RVA: 0x005B1180 File Offset: 0x005AF380
		public void method_7(SightComponent sightComponent, ESmoothScopeState state)
		{
			float num = 0f;
			if (sightComponent == null)
			{
				this._opticCratePanel.Hide();
				return;
			}
			switch (state)
			{
			case ESmoothScopeState.Min:
				num = sightComponent.GetMinOpticZoom();
				break;
			case ESmoothScopeState.SmoothValue:
				this._opticCratePanel.Hide();
				return;
			case ESmoothScopeState.Max:
				num = sightComponent.GetMaxOpticZoom();
				break;
			}
			string message = string.Format("x{0}", num);
			this._opticCratePanel.Show(message);
			this.method_5();
		}

		// Token: 0x0600E7A1 RID: 59297 RVA: 0x005B11F8 File Offset: 0x005AF3F8
		public void method_8(bool isPressed)
		{
			string id = isPressed ? "TacticalInteractionMode/Press" : "TacticalInteractionMode/Hold";
			this._tacticalInteractionPanel.Show(id.Localized(null));
		}

		// Token: 0x0600E7A2 RID: 59298 RVA: 0x00212528 File Offset: 0x00210728
		public void method_9()
		{
			this._quickAccessPanel.ShowQuickdrawGlowForPistols(false, 0f);
		}

		// Token: 0x0600E7A3 RID: 59299 RVA: 0x0021253B File Offset: 0x0021073B
		public void method_10(IEffect effect)
		{
			if (effect is GInterface329)
			{
				this.method_15();
			}
		}

		// Token: 0x0600E7A4 RID: 59300 RVA: 0x0021254B File Offset: 0x0021074B
		public void method_11(Weapon weapon)
		{
			this.method_12(150).HandleExceptions();
		}

		// Token: 0x0600E7A5 RID: 59301 RVA: 0x005B1228 File Offset: 0x005AF428
		public Task method_12(int delayInMilliseconds)
		{
			BattleUIScreen<TController, TScreenType>.Struct1003 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.battleUIScreen_0 = this;
			@struct.delayInMilliseconds = delayInMilliseconds;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BattleUIScreen<TController, TScreenType>.Struct1003>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E7A6 RID: 59302 RVA: 0x0021255D File Offset: 0x0021075D
		public void method_13(IHandsController handsController)
		{
			this._quickAccessPanel.RefreshBoundSlotSelectView(this.player_0.HandsController.Item);
		}

		// Token: 0x0600E7A7 RID: 59303 RVA: 0x005B1274 File Offset: 0x005AF474
		public void method_14()
		{
			if (base.gameObject.activeSelf && this.EVisibilityMode_0 != EVisibilityMode.Never && this.ScreenController.AllowQuickPanel && !(this.player_0.HandsController == null))
			{
				this._quickAccessPanel.AnimatedShow(this.EVisibilityMode_0 == EVisibilityMode.Autohide);
				this.method_13(this.player_0.HandsController);
				return;
			}
		}

		// Token: 0x0600E7A8 RID: 59304 RVA: 0x0021257A File Offset: 0x0021077A
		public void method_15()
		{
			this.method_16(true);
		}

		// Token: 0x0600E7A9 RID: 59305 RVA: 0x005B12E4 File Offset: 0x005AF4E4
		public void method_16(bool initialVisibility)
		{
			if (!base.gameObject.activeSelf)
			{
				return;
			}
			if (this.EVisibilityMode_2 == EVisibilityMode.Never || !this.ScreenController.AllowHealthPanel)
			{
				this._characterHealthPanel.AnimatedHide(0f);
				return;
			}
			if (this.EVisibilityMode_2 == EVisibilityMode.Always || this._characterHealthPanel.AnyCriticalEffects)
			{
				this._characterHealthPanel.AnimatedShow(false);
				return;
			}
			if (initialVisibility)
			{
				this._characterHealthPanel.AnimatedShow(true);
				return;
			}
			this._characterHealthPanel.AnimatedHide(0f);
		}

		// Token: 0x0600E7AA RID: 59306 RVA: 0x005B1370 File Offset: 0x005AF570
		public void method_17()
		{
			if (this.bool_1)
			{
				return;
			}
			if (base.gameObject.activeSelf && this.EVisibilityMode_1 != EVisibilityMode.Never && this.ScreenController.AllowStancePanel)
			{
				this._battleStancePanel.AnimatedShow(this.EVisibilityMode_1 == EVisibilityMode.Autohide);
				return;
			}
		}

		// Token: 0x0600E7AB RID: 59307 RVA: 0x00212583 File Offset: 0x00210783
		public void method_18(bool sprinting)
		{
			this.bool_1 = sprinting;
			this.method_19(sprinting);
		}

		// Token: 0x0600E7AC RID: 59308 RVA: 0x005B13C4 File Offset: 0x005AF5C4
		public void method_19(bool noAutoHide)
		{
			if (!base.gameObject.activeSelf || this.EVisibilityMode_1 == EVisibilityMode.Never || !this.ScreenController.AllowStancePanel)
			{
				return;
			}
			if (noAutoHide)
			{
				this._battleStancePanel.AnimatedShow(false);
				return;
			}
			if (this.EVisibilityMode_1 == EVisibilityMode.Autohide)
			{
				this._battleStancePanel.AnimatedHide(3f);
			}
		}

		// Token: 0x0600E7AD RID: 59309 RVA: 0x005B1424 File Offset: 0x005AF624
		public void UpdatePanelsVisibility(bool visible)
		{
			if (!visible)
			{
				this._opticCratePanel.Hide();
				this._tacticalInteractionPanel.Hide();
				this._ammoCountPanel.Hide();
			}
			bool flag = (visible || this.EVisibilityMode_0 == EVisibilityMode.Always) && this.EVisibilityMode_0 != EVisibilityMode.Never && this.ScreenController.AllowQuickPanel;
			bool flag2 = (visible || this.EVisibilityMode_1 == EVisibilityMode.Always) && this.EVisibilityMode_1 != EVisibilityMode.Never && this.ScreenController.AllowStancePanel;
			if (this.ScreenController.AllowQuickPanel)
			{
				this._quickAccessPanel.Show(this.player_0.InventoryController, ItemUiContext.Instance, this.gparam_0.Owner, this.gparam_0.Insurance);
				this._quickAccessPanel.RefreshSelection(this.player_0.HandsController.Item);
			}
			else
			{
				this._quickAccessPanel.Hide();
			}
			if (flag2)
			{
				this.method_17();
			}
			else
			{
				this._battleStancePanel.AnimatedHide(0f);
			}
			this.method_16(visible);
			if (flag)
			{
				this.method_14();
				return;
			}
			this._quickAccessPanel.AnimatedHide(0f);
		}

		// Token: 0x0600E7AE RID: 59310 RVA: 0x00212593 File Offset: 0x00210793
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600E7AF RID: 59311 RVA: 0x00212596 File Offset: 0x00210796
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.LockCursor;
		}

		// Token: 0x0600E7B0 RID: 59312 RVA: 0x00212599 File Offset: 0x00210799
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600E7B1 RID: 59313 RVA: 0x005B1554 File Offset: 0x005AF754
		public override void Close()
		{
			this.bool_1 = false;
			this.ActionPanel.ShowPointer(false);
			this._battleStancePanel.Close();
			this._characterHealthPanel.Close();
			this._quickAccessPanel.Hide();
			this.ActionPanel.Hide();
			this._gesturesPanel.Close();
			this._opticCratePanel.Close();
			this._tacticalInteractionPanel.Close();
			this._azimuthPanel.Close();
			this._ammoCountPanel.Close();
			this._locationTimePanel.Close();
			UIEventSystem.Instance.Enable();
			base.Close();
		}

		// Token: 0x0600E7B2 RID: 59314 RVA: 0x0021259B File Offset: 0x0021079B
		public BattleUIScreen()
		{
		}

		// Token: 0x0600E7B3 RID: 59315 RVA: 0x002125A3 File Offset: 0x002107A3
		[CompilerGenerated]
		public static void smethod_0(string reporterId)
		{
			NotificationManagerClass.DisplayWarningNotification("Voip/YouAreReported".Localized(null), ENotificationDurationType.Default);
		}

		// Token: 0x0400AF6B RID: 44907
		[SerializeField]
		public AmmoSelector AmmoSelector;

		// Token: 0x0400AF6C RID: 44908
		[SerializeField]
		private CharacterHealthPanel _characterHealthPanel;

		// Token: 0x0400AF6D RID: 44909
		[SerializeField]
		private BattleStancePanel _battleStancePanel;

		// Token: 0x0400AF6E RID: 44910
		[SerializeField]
		private GesturesQuickPanel _gesturesPanel;

		// Token: 0x0400AF6F RID: 44911
		[SerializeField]
		private InventoryScreenQuickAccessPanel _quickAccessPanel;

		// Token: 0x0400AF70 RID: 44912
		[SerializeField]
		private ActionPanel _actionPanel;

		// Token: 0x0400AF71 RID: 44913
		[SerializeField]
		private AmmoCountPanel _ammoCountPanel;

		// Token: 0x0400AF72 RID: 44914
		[SerializeField]
		private AzimuthPanel _azimuthPanel;

		// Token: 0x0400AF73 RID: 44915
		[SerializeField]
		private AnimatedTextPanel _opticCratePanel;

		// Token: 0x0400AF74 RID: 44916
		[SerializeField]
		private AnimatedTextPanel _tacticalInteractionPanel;

		// Token: 0x0400AF75 RID: 44917
		[SerializeField]
		private LocationTimeUIPanel _locationTimePanel;

		// Token: 0x0400AF76 RID: 44918
		private bool bool_1;

		// Token: 0x0400AF77 RID: 44919
		private Player player_0;

		// Token: 0x0400AF78 RID: 44920
		private TController gparam_0;

		// Token: 0x020033D7 RID: 13271
		[CompilerGenerated]
		[Serializable]
		public class Class2766
		{
			// Token: 0x06014990 RID: 84368 RVA: 0x002579D3 File Offset: 0x00255BD3
			public void method_0(EVoipControllerStatus status)
			{
				if (status == EVoipControllerStatus.Blocked)
				{
					NotificationManagerClass.DisplayWarningNotification("Voip/AutoBlockNotification".Localized(null), ENotificationDurationType.Default);
				}
			}

			// Token: 0x0401144E RID: 70734
			public static readonly BattleUIScreen<TController, TScreenType>.Class2766 class2766_0 = new BattleUIScreen<TController, TScreenType>.Class2766();

			// Token: 0x0401144F RID: 70735
			public static Action<EVoipControllerStatus> action_0;
		}

		// Token: 0x020033D8 RID: 13272
		[CompilerGenerated]
		public class Class2767
		{
			// Token: 0x06014992 RID: 84370 RVA: 0x006F4040 File Offset: 0x006F2240
			public void method_0()
			{
				try
				{
					this.voipController.AbuseNotification -= BattleUIScreen<T, U>.smethod_0;
				}
				catch (Exception)
				{
					Debug.LogError(string.Format("BattleUI >>> VoipController Dispose {0}", this.battleUIScreen_0.player_0));
				}
			}

			// Token: 0x06014993 RID: 84371 RVA: 0x006F4094 File Offset: 0x006F2294
			public void method_1()
			{
				try
				{
					this.battleUIScreen_0.gparam_0.UnsubscribeFromMalfunctions(new Action<Weapon>(this.battleUIScreen_0.method_11));
					this.battleUIScreen_0.player_0.HandsChangingEvent -= this.battleUIScreen_0.method_14;
					this.battleUIScreen_0.player_0.HandsChangedEvent -= this.battleUIScreen_0.method_13;
					this.battleUIScreen_0.player_0.Physical.OverweightIncreased -= this.battleUIScreen_0.method_15;
					this.battleUIScreen_0.player_0.Physical.Stamina.OnChanged -= this.battleUIScreen_0.method_17;
					this.battleUIScreen_0.player_0.Physical.HandsStamina.OnChanged -= this.battleUIScreen_0.method_17;
					this.battleUIScreen_0.player_0.Physical.OnSprintStateChangedEvent -= this.battleUIScreen_0.method_18;
					this.battleUIScreen_0.player_0.MovementContext.OnSmoothedPoseLevelChange -= this.method_2;
					this.battleUIScreen_0.player_0.MovementContext.OnMaxSpeedChangedEvent -= this.method_4;
					this.battleUIScreen_0.player_0.OnSpeedChangedEvent -= this.method_3;
					this.battleUIScreen_0.player_0.HealthController.ApplyDamageEvent -= this.method_5;
					this.battleUIScreen_0.player_0.HealthController.EffectRemovedEvent -= this.battleUIScreen_0.method_4;
					this.battleUIScreen_0.player_0.HealthController.EffectStartedEvent -= this.battleUIScreen_0.method_10;
					this.battleUIScreen_0.player_0.OnSightChangedEvent -= this.battleUIScreen_0.method_6;
					this.battleUIScreen_0.player_0.OnSmoothSightChange -= this.battleUIScreen_0.method_7;
					this.battleUIScreen_0.player_0.OnStartQuickdrawPistol -= this.battleUIScreen_0.method_9;
					this.battleUIScreen_0.player_0.MovementContext.PlayerMountingPointData.OnMountedStateChanged -= this.battleUIScreen_0.method_17;
					if (this.battleUIScreen_0.player_0.WeaponMountingComponent != null)
					{
						IWeaponMountingComponent weaponMountingComponent = this.battleUIScreen_0.player_0.WeaponMountingComponent;
						weaponMountingComponent.OnNothingFound = (Action)Delegate.Remove(weaponMountingComponent.OnNothingFound, new Action(this.battleUIScreen_0.method_17));
					}
				}
				catch (Exception)
				{
					Debug.LogError(string.Format("BattleUI >>> Main dispose {0}", this.battleUIScreen_0.player_0));
				}
			}

			// Token: 0x06014994 RID: 84372 RVA: 0x002579F2 File Offset: 0x00255BF2
			public void method_2(float _, int __)
			{
				this.battleUIScreen_0.method_17();
			}

			// Token: 0x06014995 RID: 84373 RVA: 0x002579FF File Offset: 0x00255BFF
			public void method_3(float _, float __, int ___)
			{
				this.battleUIScreen_0.method_17();
			}

			// Token: 0x06014996 RID: 84374 RVA: 0x00257A0C File Offset: 0x00255C0C
			public void method_4(float _, float __, float ___, int ____)
			{
				this.battleUIScreen_0.method_17();
			}

			// Token: 0x06014997 RID: 84375 RVA: 0x00257A19 File Offset: 0x00255C19
			public void method_5(EBodyPart _, float __, DamageInfoStruct ___)
			{
				this.battleUIScreen_0.method_15();
			}

			// Token: 0x04011450 RID: 70736
			public IPlayerVoipController voipController;

			// Token: 0x04011451 RID: 70737
			public BattleUIScreen<T, U> battleUIScreen_0;
		}
	}
}
