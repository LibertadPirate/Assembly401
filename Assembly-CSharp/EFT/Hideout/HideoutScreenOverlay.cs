using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Screens;
using UI.Hideout;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.Hideout
{
	// Token: 0x02001470 RID: 5232
	public class HideoutScreenOverlay : UIScreen
	{
		// Token: 0x14000282 RID: 642
		// (add) Token: 0x0600A7A2 RID: 42914 RVA: 0x004F6D7C File Offset: 0x004F4F7C
		// (remove) Token: 0x0600A7A3 RID: 42915 RVA: 0x004F6DB4 File Offset: 0x004F4FB4
		public event Action OnReturnToHomeScreen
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

		// Token: 0x14000283 RID: 643
		// (add) Token: 0x0600A7A4 RID: 42916 RVA: 0x004F6DEC File Offset: 0x004F4FEC
		// (remove) Token: 0x0600A7A5 RID: 42917 RVA: 0x004F6E24 File Offset: 0x004F5024
		public event Action<ELightingLevel> OnLightingLevelChanged
		{
			[CompilerGenerated]
			add
			{
				Action<ELightingLevel> action = this.action_1;
				Action<ELightingLevel> action2;
				do
				{
					action2 = action;
					Action<ELightingLevel> value2 = (Action<ELightingLevel>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<ELightingLevel>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<ELightingLevel> action = this.action_1;
				Action<ELightingLevel> action2;
				do
				{
					action2 = action;
					Action<ELightingLevel> value2 = (Action<ELightingLevel>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<ELightingLevel>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000284 RID: 644
		// (add) Token: 0x0600A7A6 RID: 42918 RVA: 0x004F6E5C File Offset: 0x004F505C
		// (remove) Token: 0x0600A7A7 RID: 42919 RVA: 0x004F6E94 File Offset: 0x004F5094
		public event Action<bool> OnCustomizationPanelVisibilityChanged
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this.action_2;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this.action_2;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600A7A8 RID: 42920 RVA: 0x004F6ECC File Offset: 0x004F50CC
		public void Awake()
		{
			this.areaScreenSubstrate_0 = UnityEngine.Object.Instantiate<AreaScreenSubstrate>(this._areaSubstrateTemplate, this._areaScreenContainer);
			this.hideoutCustomizationScreen_0 = UnityEngine.Object.Instantiate<HideoutCustomizationScreen>(this._hideoutCustomizationPanelPrefab, this._areaScreenContainer);
			base.RecacheChildren();
			this._enterHideoutButtonSpawner.OnClick.AddListener(new UnityAction(this.method_9));
			this._returnToMenuButtonSpawner.OnClick.AddListener(new UnityAction(this.method_11));
			this.method_3();
			this.method_4();
			this.method_2();
			this._changeLightPanel.OnLightningSelected += this.method_12;
		}

		// Token: 0x0600A7A9 RID: 42921 RVA: 0x004F6F70 File Offset: 0x004F5170
		public void Show(HideoutPlayerOwner player, bool returnToFirstPerson, ISession session, AreaData[] areaDatas, HideoutScreenRear hideoutRear)
		{
			UIEventSystem.Instance.Enable();
			ItemUiContext instance = ItemUiContext.Instance;
			this.hideoutScreenRear_0 = hideoutRear;
			this.hideoutCameraController_0 = hideoutRear.HideoutCameraController;
			this.hideoutPlayer_0 = player.HideoutPlayer;
			this.iSession = session;
			this.bool_1 = returnToFirstPerson;
			this.areaData_1 = areaDatas.FirstOrDefault(new Func<AreaData, bool>(HideoutScreenOverlay.Class2012.class2012_0.method_0));
			HideoutClass instance2 = Singleton<HideoutClass>.Instance;
			this.energyControllerClass = instance2.EnergyController;
			this.gclass2421_0 = instance2.CustomizationController;
			instance.Configure(this.hideoutPlayer_0.OriginalInventory, session.Profile, session, session.InsuranceCompany, null, null, new CompoundItem[]
			{
				session.Profile.Inventory.Stash
			}, EItemUiContextType.Hideout, ECursorResult.Ignore, null, null, null);
			this.ShowGameObject(false);
			if (!PlayerPrefHelperClass.GetBool(PlayerPrefHelperClass.HideoutWelcomeShown, false))
			{
				PlayerPrefHelperClass.SetBool(PlayerPrefHelperClass.HideoutWelcomeShown, true);
				instance.ShowDelayTypeWindow("hideout/Welcome title".Localized(null), "hideout/Welcome".Localized(null), null, 0f);
			}
			this._areasPanel.Show(areaDatas, new Action<AreaPanel>(this.method_13));
			if (this.areaData_1.CurrentLevel == 0)
			{
				this._generatorButton.SetTooltipMessages(new Func<string>(HideoutScreenOverlay.Class2012.class2012_0.method_1), new Func<string>(HideoutScreenOverlay.Class2012.class2012_0.method_2));
			}
			this.areaData_1.LevelUpdated.Bind(new Action<bool>(this.method_14), false);
			this._generatorButton.SetSelectedStatus(this.areaData_1.IsActive);
			this._nightVisionButton.SetUnlockStatus(true);
			this.areaScreenSubstrate_0.Init(this.hideoutPlayer_0.OriginalInventory, this.iSession, new Action<AreaData>(HideoutScreenOverlay.smethod_0), new Action(this.ReturnToPreviousState));
			this.hideoutCustomizationScreen_0.Init(this.gclass2421_0);
			this.bool_0 = !player.IsGuest;
			this.UI.AddDisposable(this.hideoutPlayer_0.NightVisionObserver.Changed.Subscribe(new Action(this.method_6)));
			this.UI.AddDisposable(this.hideoutPlayer_0.ThermalVisionObserver.Changed.Subscribe(new Action(this.method_6)));
			this.method_6();
			this._changeLightButton.Show();
			if (player.IsGuest)
			{
				this._areasPanel.Close();
				this._generatorButton.Close();
				this._nightVisionButton.Close();
				this._customizationButton.Close();
				return;
			}
			if (!this._generatorButton.isActiveAndEnabled)
			{
				this.method_4();
			}
			if (!this._nightVisionButton.isActiveAndEnabled)
			{
				this.method_3();
			}
			if (!this._customizationButton.isActiveAndEnabled)
			{
				this.method_2();
			}
		}

		// Token: 0x0600A7AA RID: 42922 RVA: 0x004F7260 File Offset: 0x004F5460
		public void method_2()
		{
			this._customizationButton.Show(new Action<bool>(this.method_15), null, null, true, 0);
			this._customizationButton.SetTooltipMessages(new Func<string>(HideoutScreenOverlay.Class2012.class2012_0.method_5), null);
		}

		// Token: 0x0600A7AB RID: 42923 RVA: 0x004F72B4 File Offset: 0x004F54B4
		public void method_3()
		{
			this._nightVisionButton.Show(new Action<bool>(this.method_16), null, null, true, 0);
			this._nightVisionButton.SetTooltipMessages(new Func<string>(HideoutScreenOverlay.Class2012.class2012_0.method_6), new Func<string>(HideoutScreenOverlay.Class2012.class2012_0.method_7));
		}

		// Token: 0x0600A7AC RID: 42924 RVA: 0x004F7328 File Offset: 0x004F5528
		public void method_4()
		{
			this._generatorButton.Show(new Action<bool>(this.method_17), null, null, true, 10);
			this._generatorButton.SetTooltipMessages(new Func<string>(HideoutScreenOverlay.Class2012.class2012_0.method_8), new Func<string>(HideoutScreenOverlay.Class2012.class2012_0.method_9));
		}

		// Token: 0x0600A7AD RID: 42925 RVA: 0x001E7691 File Offset: 0x001E5891
		public void method_5(bool isOn)
		{
			this.iSession.ToggleArea(EAreaType.Generator, isOn);
			this.areaData_1.IsActive = isOn;
			this.energyControllerClass.SetSwitchedStatus(isOn);
		}

		// Token: 0x0600A7AE RID: 42926 RVA: 0x001E76B8 File Offset: 0x001E58B8
		public void ClearLightLevels()
		{
			this._changeLightPanel.ClearLightLevels();
		}

		// Token: 0x0600A7AF RID: 42927 RVA: 0x001E76C5 File Offset: 0x001E58C5
		public void AddLightingLevel(ELightingLevel level, bool switchToNewLevel)
		{
			this._changeLightPanel.AddLightingLevel(level, switchToNewLevel);
		}

		// Token: 0x0600A7B0 RID: 42928 RVA: 0x001E76D4 File Offset: 0x001E58D4
		public void SetCurrentLightingLevel(ELightingLevel level)
		{
			this._changeLightPanel.SetCurrentLightingLevel(level);
		}

		// Token: 0x0600A7B1 RID: 42929 RVA: 0x004F739C File Offset: 0x004F559C
		public Task AreaSelected(AreaData data, bool wait)
		{
			HideoutScreenOverlay.Struct694 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutScreenOverlay_0 = this;
			@struct.data = data;
			@struct.wait = wait;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutScreenOverlay.Struct694>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A7B2 RID: 42930 RVA: 0x001E76E2 File Offset: 0x001E58E2
		public void method_6()
		{
			this._nightVisionButton.SetSelectedStatus(this.hideoutPlayer_0.NightVisionActive);
		}

		// Token: 0x0600A7B3 RID: 42931 RVA: 0x001E76FA File Offset: 0x001E58FA
		public void method_7()
		{
			this.hideoutPlayer_0.ToggleNightVision();
		}

		// Token: 0x0600A7B4 RID: 42932 RVA: 0x004F73F0 File Offset: 0x004F55F0
		public static void smethod_0(AreaData areaData)
		{
			switch (areaData.Status)
			{
			case EAreaStatus.NotSet:
			case EAreaStatus.LockedToConstruct:
			case EAreaStatus.Constructing:
			case EAreaStatus.LockedToUpgrade:
			case EAreaStatus.Upgrading:
			case EAreaStatus.NoFutureUpgrades:
			case EAreaStatus.AutoUpgrading:
				throw new Exception("This status should not be acceptable for button click! " + areaData.Status.ToString());
			case EAreaStatus.ReadyToConstruct:
			case EAreaStatus.ReadyToInstallConstruct:
			case EAreaStatus.ReadyToUpgrade:
			case EAreaStatus.ReadyToInstallUpgrade:
				areaData.UpgradeAction().HandleExceptions();
				return;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600A7B5 RID: 42933 RVA: 0x004F746C File Offset: 0x004F566C
		public void method_8()
		{
			if (this.areaScreenSubstrate_0.gameObject.activeSelf)
			{
				this.areaScreenSubstrate_0.Close();
				this.method_10(null);
			}
			if (this.hideoutCustomizationScreen_0.isActiveAndEnabled)
			{
				this.hideoutCustomizationScreen_0.Close();
				return;
			}
			Action<bool> action = this.action_2;
			if (action != null)
			{
				action(true);
			}
			this.bool_0 = false;
			this.hideoutCameraController_0.EnableFlashLightForce = true;
			this.hideoutCustomizationScreen_0.Show(new Action(this.method_18));
		}

		// Token: 0x0600A7B6 RID: 42934 RVA: 0x001E7707 File Offset: 0x001E5907
		public void ReturnToPreviousState()
		{
			if (this.hideoutScreenRear_0.Closed)
			{
				return;
			}
			if (this.bool_1)
			{
				this.method_9();
				return;
			}
			this.areaScreenSubstrate_0.Close();
			this.method_10(null);
		}

		// Token: 0x0600A7B7 RID: 42935 RVA: 0x001E7738 File Offset: 0x001E5938
		public void method_9()
		{
			this.method_10(null);
			this.Close();
			this.hideoutCameraController_0.SetActiveState(false);
			MonoBehaviourSingleton<PreloaderUI>.Instance.SetMenuTaskBarVisibility(false);
			this.hideoutScreenRear_0.FirstPerson = true;
			this.method_19().HandleExceptions();
		}

		// Token: 0x0600A7B8 RID: 42936 RVA: 0x004F74F4 File Offset: 0x004F56F4
		public void method_10(AreaData area)
		{
			bool flag = area != null;
			if (this.areaData_0 != null)
			{
				if (!flag)
				{
					this.hideoutCameraController_0.SetCameraPosition(this.areaData_0.Template.CameraTimePosition);
				}
				this.areaData_0.SetSelectedStatus(false);
				this.areaData_0 = null;
			}
			this.areaData_0 = area;
			if (flag)
			{
				this.areaData_0.SetSelectedStatus(true);
				this._areasPanel.SelectArea(this.areaData_0);
			}
			else
			{
				this.hideoutCameraController_0.AreaSelected = false;
			}
			this._areasPanel.SetSelectedStatus(flag);
			this._returnToMenuButtonSpawner.gameObject.SetActive(!flag);
		}

		// Token: 0x0600A7B9 RID: 42937 RVA: 0x001E7775 File Offset: 0x001E5975
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0600A7BA RID: 42938 RVA: 0x004F759C File Offset: 0x004F579C
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			float value = 0f;
			if (command <= ECommand.Enter)
			{
				if (command != ECommand.Escape)
				{
					if (command == ECommand.Enter)
					{
						this.method_9();
						return InputNode.ETranslateResult.Block;
					}
				}
				else
				{
					if (this._changeLightPanel.gameObject.activeSelf)
					{
						this._changeLightButton.PointerExit();
						this._changeLightPanel.Hide();
						return InputNode.ETranslateResult.Block;
					}
					if (this.areaScreenSubstrate_0.gameObject.activeSelf)
					{
						this.ReturnToPreviousState();
						return InputNode.ETranslateResult.Block;
					}
					this.method_11();
					return InputNode.ETranslateResult.Block;
				}
			}
			else if (command != ECommand.ToggleGoggles)
			{
				if (command != ECommand.ScrollNext)
				{
					if (command == ECommand.ScrollPrevious)
					{
						value = 4f;
					}
				}
				else
				{
					value = -4f;
				}
			}
			else
			{
				this.method_7();
			}
			if (!value.IsZero() && !this.areaScreenSubstrate_0.gameObject.activeSelf)
			{
				this.hideoutCameraController_0.Zoom(new float?(value));
			}
			if (!this.bool_0)
			{
				return InputNode.ETranslateResult.Block;
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600A7BB RID: 42939 RVA: 0x004F7674 File Offset: 0x004F5874
		public override void TranslateAxes(ref float[] axes)
		{
			if (this.areaScreenSubstrate_0.gameObject.activeSelf)
			{
				return;
			}
			float x = axes[0];
			float z = axes[1];
			Vector3 vector = new Vector3(x, 0f, z);
			if (!vector.IsZero())
			{
				this.hideoutCameraController_0.MoveCamera(vector);
			}
			float[] array = this.float_1;
			float num = (array != null) ? array[1] : 0f;
			float num2 = axes[1];
			if (!num2.IsZero() && !Math.Abs(num - num2).IsZero())
			{
				this.hideoutCameraController_0.SwitchCamera();
			}
			this.float_1 = axes.ToArray<float>();
			axes = null;
		}

		// Token: 0x0600A7BC RID: 42940 RVA: 0x001E7778 File Offset: 0x001E5978
		public void method_11()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600A7BD RID: 42941 RVA: 0x004F7710 File Offset: 0x004F5910
		public new void Close()
		{
			this.bool_0 = true;
			this.areaData_0 = null;
			this._areasPanel.Close();
			if (this.hideoutCameraController_0 != null)
			{
				this.hideoutCameraController_0.Zoom(null);
				this._nightVisionButton.SetSelectedStatus(this.hideoutCameraController_0.NightVisionState);
			}
			if (this.areaScreenSubstrate_0.gameObject.activeSelf)
			{
				this.areaScreenSubstrate_0.Close();
			}
			if (this.hideoutCustomizationScreen_0.gameObject.activeSelf)
			{
				this.hideoutCustomizationScreen_0.Close();
			}
			this._changeLightPanel.Close();
			base.Close();
		}

		// Token: 0x0600A7BF RID: 42943 RVA: 0x001E7799 File Offset: 0x001E5999
		[CompilerGenerated]
		public void method_12(ELightingLevel lightingLevel)
		{
			Action<ELightingLevel> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(lightingLevel);
		}

		// Token: 0x0600A7C0 RID: 42944 RVA: 0x001E77AC File Offset: 0x001E59AC
		[CompilerGenerated]
		public void method_13(AreaPanel arg)
		{
			this.AreaSelected(arg.Data, true).HandleExceptions();
		}

		// Token: 0x0600A7C1 RID: 42945 RVA: 0x004F77BC File Offset: 0x004F59BC
		[CompilerGenerated]
		public void method_14(bool silent)
		{
			if (this.areaData_1.CurrentLevel > 0)
			{
				this._generatorButton.SetTooltipMessages(new Func<string>(HideoutScreenOverlay.Class2012.class2012_0.method_3), new Func<string>(HideoutScreenOverlay.Class2012.class2012_0.method_4));
			}
			ComplementaryButton generatorButton = this._generatorButton;
			bool selectedStatus;
			if (this.areaData_1.CurrentLevel > 0)
			{
				GeneratorBehaviour generatorBehaviour = this.areaData_1.Template.AreaBehaviour as GeneratorBehaviour;
				selectedStatus = (generatorBehaviour != null && generatorBehaviour.SwitchedOn);
			}
			else
			{
				selectedStatus = false;
			}
			generatorButton.SetSelectedStatus(selectedStatus);
			this._generatorButton.SetUnlockStatus(this.areaData_1.CurrentLevel > 0);
		}

		// Token: 0x0600A7C2 RID: 42946 RVA: 0x001E77C0 File Offset: 0x001E59C0
		[CompilerGenerated]
		public void method_15(bool arg)
		{
			this.method_8();
		}

		// Token: 0x0600A7C3 RID: 42947 RVA: 0x001E77C8 File Offset: 0x001E59C8
		[CompilerGenerated]
		public void method_16(bool arg)
		{
			this.method_7();
		}

		// Token: 0x0600A7C4 RID: 42948 RVA: 0x001E77D0 File Offset: 0x001E59D0
		[CompilerGenerated]
		public void method_17(bool arg)
		{
			Singleton<GUISounds>.Instance.PlayUISound(arg ? EUISoundType.GeneratorTurnOn : EUISoundType.GeneratorTurnOff);
			this.method_5(arg);
		}

		// Token: 0x0600A7C5 RID: 42949 RVA: 0x001E77EC File Offset: 0x001E59EC
		[CompilerGenerated]
		public void method_18()
		{
			this._customizationButton.SetSelectedStatus(false);
			this.bool_0 = true;
			this.hideoutCameraController_0.EnableFlashLightForce = false;
			Action<bool> action = this.action_2;
			if (action == null)
			{
				return;
			}
			action(false);
		}

		// Token: 0x0600A7C6 RID: 42950 RVA: 0x004F7878 File Offset: 0x004F5A78
		[CompilerGenerated]
		public Task method_19()
		{
			HideoutScreenOverlay.Struct693 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutScreenOverlay_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutScreenOverlay.Struct693>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400877E RID: 34686
		private const string string_0 = "hideout/Turn night vision on";

		// Token: 0x0400877F RID: 34687
		private const string string_1 = "hideout/Turn night vision off";

		// Token: 0x04008780 RID: 34688
		private const string string_2 = "hideout/Turn generator on";

		// Token: 0x04008781 RID: 34689
		private const string string_3 = "hideout/Turn generator off";

		// Token: 0x04008782 RID: 34690
		private const string string_4 = "hideout/Generator not constructed";

		// Token: 0x04008783 RID: 34691
		private const string string_5 = "hideout/Welcome title";

		// Token: 0x04008784 RID: 34692
		private const string string_6 = "hideout/Welcome";

		// Token: 0x04008785 RID: 34693
		private const string string_7 = "Hideout/Customization/ScreenOverlayButtonTitle";

		// Token: 0x04008786 RID: 34694
		private const float float_0 = 4f;

		// Token: 0x04008787 RID: 34695
		private const int int_0 = 10;

		// Token: 0x04008788 RID: 34696
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x04008789 RID: 34697
		[CompilerGenerated]
		private Action<ELightingLevel> action_1;

		// Token: 0x0400878A RID: 34698
		[CompilerGenerated]
		private Action<bool> action_2;

		// Token: 0x0400878B RID: 34699
		[SerializeField]
		private DefaultUIButton _enterHideoutButtonSpawner;

		// Token: 0x0400878C RID: 34700
		[SerializeField]
		private DefaultUIButton _returnToMenuButtonSpawner;

		// Token: 0x0400878D RID: 34701
		[SerializeField]
		private ComplementaryButton _nightVisionButton;

		// Token: 0x0400878E RID: 34702
		[SerializeField]
		private ComplementaryButton _generatorButton;

		// Token: 0x0400878F RID: 34703
		[SerializeField]
		private ComplementaryButton _customizationButton;

		// Token: 0x04008790 RID: 34704
		[SerializeField]
		private AreasPanel _areasPanel;

		// Token: 0x04008791 RID: 34705
		[SerializeField]
		private AreaScreenSubstrate _areaSubstrateTemplate;

		// Token: 0x04008792 RID: 34706
		[SerializeField]
		private RectTransform _areaScreenContainer;

		// Token: 0x04008793 RID: 34707
		[SerializeField]
		private ChangeLightButton _changeLightButton;

		// Token: 0x04008794 RID: 34708
		[SerializeField]
		private ChangeLightPanel _changeLightPanel;

		// Token: 0x04008795 RID: 34709
		[SerializeField]
		private HideoutCustomizationScreen _hideoutCustomizationPanelPrefab;

		// Token: 0x04008796 RID: 34710
		private HideoutCameraController hideoutCameraController_0;

		// Token: 0x04008797 RID: 34711
		private AreaScreenSubstrate areaScreenSubstrate_0;

		// Token: 0x04008798 RID: 34712
		private HideoutPlayer hideoutPlayer_0;

		// Token: 0x04008799 RID: 34713
		private ISession iSession;

		// Token: 0x0400879A RID: 34714
		private AreaData areaData_0;

		// Token: 0x0400879B RID: 34715
		private HideoutScreenRear hideoutScreenRear_0;

		// Token: 0x0400879C RID: 34716
		private float[] float_1;

		// Token: 0x0400879D RID: 34717
		private bool bool_0 = true;

		// Token: 0x0400879E RID: 34718
		private bool bool_1;

		// Token: 0x0400879F RID: 34719
		private EnergyControllerClass energyControllerClass;

		// Token: 0x040087A0 RID: 34720
		private AreaData areaData_1;

		// Token: 0x040087A1 RID: 34721
		private GClass2421 gclass2421_0;

		// Token: 0x040087A2 RID: 34722
		private HideoutCustomizationScreen hideoutCustomizationScreen_0;

		// Token: 0x02002E1A RID: 11802
		[CompilerGenerated]
		[Serializable]
		public class Class2012
		{
			// Token: 0x0601358B RID: 79243 RVA: 0x0024A292 File Offset: 0x00248492
			public bool method_0(AreaData data)
			{
				return data.Template.Type == EAreaType.Generator;
			}

			// Token: 0x0601358C RID: 79244 RVA: 0x0024A2A2 File Offset: 0x002484A2
			public string method_1()
			{
				return "hideout/Generator not constructed";
			}

			// Token: 0x0601358D RID: 79245 RVA: 0x0024A2A9 File Offset: 0x002484A9
			public string method_2()
			{
				return "hideout/Generator not constructed";
			}

			// Token: 0x0601358E RID: 79246 RVA: 0x0024A2B0 File Offset: 0x002484B0
			public string method_3()
			{
				return "hideout/Turn generator off";
			}

			// Token: 0x0601358F RID: 79247 RVA: 0x0024A2B7 File Offset: 0x002484B7
			public string method_4()
			{
				return "hideout/Turn generator on";
			}

			// Token: 0x06013590 RID: 79248 RVA: 0x0024A2BE File Offset: 0x002484BE
			public string method_5()
			{
				return "Hideout/Customization/ScreenOverlayButtonTitle";
			}

			// Token: 0x06013591 RID: 79249 RVA: 0x0024A2C5 File Offset: 0x002484C5
			public string method_6()
			{
				return "hideout/Turn night vision off";
			}

			// Token: 0x06013592 RID: 79250 RVA: 0x0024A2CC File Offset: 0x002484CC
			public string method_7()
			{
				return "hideout/Turn night vision on";
			}

			// Token: 0x06013593 RID: 79251 RVA: 0x0024A2D3 File Offset: 0x002484D3
			public string method_8()
			{
				return "hideout/Turn generator off";
			}

			// Token: 0x06013594 RID: 79252 RVA: 0x0024A2DA File Offset: 0x002484DA
			public string method_9()
			{
				return "hideout/Turn generator on";
			}

			// Token: 0x04010047 RID: 65607
			public static readonly HideoutScreenOverlay.Class2012 class2012_0 = new HideoutScreenOverlay.Class2012();

			// Token: 0x04010048 RID: 65608
			public static Func<AreaData, bool> func_0;

			// Token: 0x04010049 RID: 65609
			public static Func<string> func_1;

			// Token: 0x0401004A RID: 65610
			public static Func<string> func_2;

			// Token: 0x0401004B RID: 65611
			public static Func<string> func_3;

			// Token: 0x0401004C RID: 65612
			public static Func<string> func_4;

			// Token: 0x0401004D RID: 65613
			public static Func<string> func_5;

			// Token: 0x0401004E RID: 65614
			public static Func<string> func_6;

			// Token: 0x0401004F RID: 65615
			public static Func<string> func_7;

			// Token: 0x04010050 RID: 65616
			public static Func<string> func_8;

			// Token: 0x04010051 RID: 65617
			public static Func<string> func_9;
		}
	}
}
