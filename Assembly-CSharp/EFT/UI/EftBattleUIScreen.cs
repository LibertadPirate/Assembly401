using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Counters;
using EFT.InventoryLogic;
using EFT.UI.Gestures;
using EFT.UI.Screens;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D8D RID: 7565
	public class EftBattleUIScreen : BattleUIScreen<EftBattleUIScreen.GClass3865, EEftScreenType>
	{
		// Token: 0x020033DC RID: 13276
		public abstract class GClass3865 : CurrentScreenSingletonClass.GClass3861<EftBattleUIScreen.GClass3865, BattleUIScreen<EftBattleUIScreen.GClass3865, EEftScreenType>>, GInterface472
		{
			// Token: 0x17003396 RID: 13206
			// (get) Token: 0x060149A8 RID: 84392 RVA: 0x00257B34 File Offset: 0x00255D34
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.BattleUI;
				}
			}

			// Token: 0x17003397 RID: 13207
			// (get) Token: 0x060149A9 RID: 84393 RVA: 0x00257B38 File Offset: 0x00255D38
			public GamePlayerOwner Owner { get; }

			// Token: 0x17003398 RID: 13208
			// (get) Token: 0x060149AA RID: 84394 RVA: 0x00257B40 File Offset: 0x00255D40
			// (set) Token: 0x060149AB RID: 84395 RVA: 0x00257B48 File Offset: 0x00255D48
			public InsuranceCompanyClass Insurance { get; set; }

			// Token: 0x17003399 RID: 13209
			// (get) Token: 0x060149AC RID: 84396 RVA: 0x00257B51 File Offset: 0x00255D51
			public override EStateSwitcher UnrestrictedFrameRate
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x1700339A RID: 13210
			// (get) Token: 0x060149AD RID: 84397 RVA: 0x00257B54 File Offset: 0x00255D54
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x1700339B RID: 13211
			// (get) Token: 0x060149AE RID: 84398 RVA: 0x00257B57 File Offset: 0x00255D57
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x1700339C RID: 13212
			// (get) Token: 0x060149AF RID: 84399 RVA: 0x00257B5A File Offset: 0x00255D5A
			public override EStateSwitcher IgnorePlayerInput
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x1700339D RID: 13213
			// (get) Token: 0x060149B0 RID: 84400 RVA: 0x00257B5D File Offset: 0x00255D5D
			public override EStateSwitcher ShowEnvironment
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x1700339E RID: 13214
			// (get) Token: 0x060149B1 RID: 84401 RVA: 0x00257B60 File Offset: 0x00255D60
			public override EStateSwitcher EnvironmentOverlay
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x1700339F RID: 13215
			// (get) Token: 0x060149B2 RID: 84402 RVA: 0x00257B63 File Offset: 0x00255D63
			public override EStateSwitcher ShowEnvironmentCamera
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170033A0 RID: 13216
			// (get) Token: 0x060149B3 RID: 84403 RVA: 0x00257B66 File Offset: 0x00255D66
			public override EStateSwitcher CameraBlur
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170033A1 RID: 13217
			// (get) Token: 0x060149B4 RID: 84404 RVA: 0x00257B69 File Offset: 0x00255D69
			public virtual bool AllowQuickPanel
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170033A2 RID: 13218
			// (get) Token: 0x060149B5 RID: 84405 RVA: 0x00257B6C File Offset: 0x00255D6C
			public virtual bool AllowHealthPanel
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170033A3 RID: 13219
			// (get) Token: 0x060149B6 RID: 84406 RVA: 0x00257B6F File Offset: 0x00255D6F
			public virtual bool AllowStancePanel
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170033A4 RID: 13220
			// (get) Token: 0x060149B7 RID: 84407 RVA: 0x00257B72 File Offset: 0x00255D72
			public bool AzimuthActive
			{
				get
				{
					return this.Func_0 != null;
				}
			}

			// Token: 0x060149B8 RID: 84408
			public abstract void SubscribeOnMalfunctions(Action<Weapon> func);

			// Token: 0x060149B9 RID: 84409
			public abstract void UnsubscribeFromMalfunctions(Action<Weapon> func);

			// Token: 0x170033A5 RID: 13221
			// (get) Token: 0x060149BA RID: 84410 RVA: 0x00257B7D File Offset: 0x00255D7D
			public bool AmmoSelectorAvailable
			{
				get
				{
					BattleUIScreen<EftBattleUIScreen.GClass3865, EEftScreenType> gparam_ = this.Gparam_0;
					return gparam_ != null && !gparam_.AmmoSelector.IsShown;
				}
			}

			// Token: 0x170033A6 RID: 13222
			// (get) Token: 0x060149BB RID: 84411 RVA: 0x00257B99 File Offset: 0x00255D99
			public GesturesQuickPanel GesturesQuickPanel
			{
				get
				{
					return this.Gparam_0.GesturesQuickPanel;
				}
			}

			// Token: 0x060149BC RID: 84412 RVA: 0x00257BA6 File Offset: 0x00255DA6
			public GClass3865(GamePlayerOwner owner)
			{
				this.Owner = owner;
				this.Func_0 = null;
				base.method_1();
			}

			// Token: 0x060149BD RID: 84413 RVA: 0x00257BC2 File Offset: 0x00255DC2
			public void ShowAmmoDetails(int ammoCount, int maxAmmoCount, int mastering, string details, bool foldingMechanimWeapon)
			{
				this.Gparam_0.ShowAmmoDetails(ammoCount, maxAmmoCount, mastering, details, foldingMechanimWeapon);
			}

			// Token: 0x060149BE RID: 84414 RVA: 0x00257BD6 File Offset: 0x00255DD6
			public void ShowFireMode(Weapon.EFireMode fireMode)
			{
				this.Gparam_0.ShowFireMode(fireMode);
			}

			// Token: 0x060149BF RID: 84415 RVA: 0x00257BE4 File Offset: 0x00255DE4
			public void ShowAmmoCountZeroingPanel(string message)
			{
				this.Gparam_0.ShowAmmoCountZeroingPanel(message, null);
			}

			// Token: 0x060149C0 RID: 84416 RVA: 0x00257BF3 File Offset: 0x00255DF3
			public void ShowAzimuthPanel(Func<int> valueGetter)
			{
				this.Func_0 = valueGetter;
				this.Gparam_0.ShowAzimuth(valueGetter);
			}

			// Token: 0x060149C1 RID: 84417 RVA: 0x00257C08 File Offset: 0x00255E08
			public void HideAzimuthPanel()
			{
				this.Func_0 = null;
				this.Gparam_0.HideAzimuth();
			}

			// Token: 0x060149C2 RID: 84418 RVA: 0x00257C1C File Offset: 0x00255E1C
			public void ShowRaidTime()
			{
				this.Gparam_0.ShowRaidTime();
			}

			// Token: 0x060149C3 RID: 84419 RVA: 0x00257C29 File Offset: 0x00255E29
			public override bool ShowScreenAsPrevious()
			{
				if (this.Func_0 != null)
				{
					this.Gparam_0.ShowAzimuth(this.Func_0);
				}
				return base.ShowScreenAsPrevious();
			}

			// Token: 0x04011464 RID: 70756
			[CompilerGenerated]
			[NonSerialized]
			public GamePlayerOwner GamePlayerOwner_0;

			// Token: 0x04011465 RID: 70757
			[CompilerGenerated]
			[NonSerialized]
			public InsuranceCompanyClass InsuranceCompanyClass;

			// Token: 0x04011466 RID: 70758
			[NonSerialized]
			public Func<int> Func_0;
		}

		// Token: 0x020033DD RID: 13277
		public class GClass3866 : EftBattleUIScreen.GClass3865
		{
			// Token: 0x170033A7 RID: 13223
			// (get) Token: 0x060149C4 RID: 84420 RVA: 0x00257C4A File Offset: 0x00255E4A
			public override EShadingStateSwitcher ShadingType
			{
				get
				{
					return EShadingStateSwitcher.Raid;
				}
			}

			// Token: 0x060149C5 RID: 84421 RVA: 0x00257C4E File Offset: 0x00255E4E
			public GClass3866(GamePlayerOwner owner, GameDateTime dateTime, LocationSettingsClass.Location location, InsuranceCompanyClass insurance) : base(owner)
			{
				this.GameDateTime_0 = dateTime;
				this.Location_0 = location;
				base.Insurance = insurance;
			}

			// Token: 0x060149C6 RID: 84422 RVA: 0x00257C74 File Offset: 0x00255E74
			public override void ShowAction(BattleUIScreen<EftBattleUIScreen.GClass3865, EEftScreenType> screen)
			{
				base.Owner.Player.OnSenseChanged += this.method_12;
				if (!this.Bool_4)
				{
					return;
				}
				this.method_11();
				this.Bool_4 = false;
			}

			// Token: 0x060149C7 RID: 84423 RVA: 0x006F4714 File Offset: 0x006F2914
			public void method_11()
			{
				Profile profile = base.Owner.Player.Profile;
				string text = profile.GetCorrectedNickname();
				string str = (this.Location_0 != null) ? this.Location_0.LocalizedName : "Some location".Localized(null);
				long raidNumber = profile.EftStats.OverallCounters.GetLong(new object[]
				{
					CounterTag.Sessions,
					CounterTag.Pmc
				}) + 1L;
				DateTime registrationDate = EFTDateTimeClass.Now - EFTDateTimeClass.LocalDateTimeFromUnixTime((double)profile.Info.RegistrationDate).TimeOfDay;
				if (base.Owner.Player.Side != EPlayerSide.Savage)
				{
					text = string.Concat(new string[]
					{
						"Lvl".Localized(null),
						" ",
						profile.Info.Level.ToString(),
						" ",
						profile.Info.Side.ToString().ToUpper(),
						" ",
						"Operator".Localized(null),
						" ",
						text
					});
				}
				MonoBehaviourSingleton<PreloaderUI>.Instance.ShowRaidStartInfo(raidNumber, registrationDate, this.GameDateTime_0, base.Owner.Player.Side, text, "Tarkov".Localized(null) + ", " + str);
			}

			// Token: 0x060149C8 RID: 84424 RVA: 0x00257CA8 File Offset: 0x00255EA8
			public void method_12(bool value)
			{
				if (!base.Closed)
				{
					this.Gparam_0.ActionPanel.ShowPointer(value);
				}
			}

			// Token: 0x060149C9 RID: 84425 RVA: 0x00257CC3 File Offset: 0x00255EC3
			public override void CloseAction(bool moveForward)
			{
				base.Owner.Player.OnSenseChanged -= this.method_12;
			}

			// Token: 0x060149CA RID: 84426 RVA: 0x00257CE1 File Offset: 0x00255EE1
			public override void SubscribeOnMalfunctions(Action<Weapon> func)
			{
				base.Owner.Player.InventoryController.ExamineMalfunctionEvent += func;
			}

			// Token: 0x060149CB RID: 84427 RVA: 0x006F488C File Offset: 0x006F2A8C
			public override void UnsubscribeFromMalfunctions(Action<Weapon> func)
			{
				try
				{
					base.Owner.Player.InventoryController.ExamineMalfunctionEvent -= func;
				}
				catch (Exception)
				{
					if (base.Owner == null)
					{
						Debug.LogError("Owner");
					}
					else if (base.Owner.Player == null)
					{
						Debug.LogError("Owner.Player");
					}
					else if (base.Owner.Player.InventoryController == null)
					{
						Debug.LogError("Owner.Player.InventoryController");
					}
				}
			}

			// Token: 0x04011467 RID: 70759
			[NonSerialized]
			public GameDateTime GameDateTime_0;

			// Token: 0x04011468 RID: 70760
			[NonSerialized]
			public LocationSettingsClass.Location Location_0;

			// Token: 0x04011469 RID: 70761
			[NonSerialized]
			public bool Bool_4 = true;
		}

		// Token: 0x020033DE RID: 13278
		public class GClass3867 : EftBattleUIScreen.GClass3865
		{
			// Token: 0x170033A8 RID: 13224
			// (get) Token: 0x060149CC RID: 84428 RVA: 0x00257CF9 File Offset: 0x00255EF9
			public override bool AllowQuickPanel
			{
				get
				{
					return this.Bool_4;
				}
			}

			// Token: 0x170033A9 RID: 13225
			// (get) Token: 0x060149CD RID: 84429 RVA: 0x00257D01 File Offset: 0x00255F01
			public override bool AllowHealthPanel
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170033AA RID: 13226
			// (get) Token: 0x060149CE RID: 84430 RVA: 0x00257D04 File Offset: 0x00255F04
			public override bool AllowStancePanel
			{
				get
				{
					return this.Bool_4;
				}
			}

			// Token: 0x170033AB RID: 13227
			// (get) Token: 0x060149CF RID: 84431 RVA: 0x00257D0C File Offset: 0x00255F0C
			public override EShadingStateSwitcher ShadingType
			{
				get
				{
					return EShadingStateSwitcher.Hideout;
				}
			}

			// Token: 0x060149D0 RID: 84432 RVA: 0x00257D10 File Offset: 0x00255F10
			public override void SubscribeOnMalfunctions(Action<Weapon> func)
			{
				this.HideoutPlayerOwner_0.HideoutPlayer.ShootingRangeInventory.ExamineMalfunctionEvent += func;
			}

			// Token: 0x060149D1 RID: 84433 RVA: 0x00257D28 File Offset: 0x00255F28
			public override void UnsubscribeFromMalfunctions(Action<Weapon> func)
			{
				this.HideoutPlayerOwner_0.HideoutPlayer.ShootingRangeInventory.ExamineMalfunctionEvent -= func;
			}

			// Token: 0x170033AC RID: 13228
			// (get) Token: 0x060149D2 RID: 84434 RVA: 0x00257D40 File Offset: 0x00255F40
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x060149D3 RID: 84435 RVA: 0x00257D43 File Offset: 0x00255F43
			public GClass3867(HideoutPlayerOwner owner) : base(owner)
			{
				this.HideoutPlayerOwner_0 = owner;
			}

			// Token: 0x060149D4 RID: 84436 RVA: 0x00257D53 File Offset: 0x00255F53
			public override void ShowScreen(EScreenState screenState)
			{
				this.method_13();
				base.ShowScreen(screenState);
			}

			// Token: 0x060149D5 RID: 84437 RVA: 0x00257D62 File Offset: 0x00255F62
			public override bool ShowScreenAsPrevious()
			{
				this.method_13();
				GInterface495<EEftScreenType> ginterface495_ = this.Ginterface495_1;
				if (ginterface495_ != null)
				{
					ginterface495_.ShowScreenAsPrevious();
				}
				return base.ShowScreenAsPrevious();
			}

			// Token: 0x060149D6 RID: 84438 RVA: 0x00257D81 File Offset: 0x00255F81
			public override void ShowAction(BattleUIScreen<EftBattleUIScreen.GClass3865, EEftScreenType> screen)
			{
				this.method_12();
			}

			// Token: 0x060149D7 RID: 84439 RVA: 0x00257D89 File Offset: 0x00255F89
			public override Task<bool> CloseCurrentScreen(bool forced)
			{
				if (CurrentScreenSingletonClass.Instance.CheckCurrentScreen(EEftScreenType.Hideout))
				{
					this.Ginterface495_1 = base.GInterface495_0;
					return Task.FromResult<bool>(true);
				}
				return base.CloseCurrentScreen(forced);
			}

			// Token: 0x060149D8 RID: 84440 RVA: 0x00257DB3 File Offset: 0x00255FB3
			public override void CloseAction(bool moveForward)
			{
				this.method_14();
				if (moveForward)
				{
					GInterface495<EEftScreenType> ginterface495_ = this.Ginterface495_1;
					if (ginterface495_ == null)
					{
						return;
					}
					ginterface495_.CloseSelf(true);
				}
			}

			// Token: 0x060149D9 RID: 84441 RVA: 0x00257DD0 File Offset: 0x00255FD0
			public void method_11(bool status)
			{
				this.Bool_4 = status;
				this.Gparam_0.QuickAccessPanel.IsDisabled = !status;
				this.Gparam_0.UpdatePanelsVisibility(this.Bool_4);
				this.method_12();
			}

			// Token: 0x060149DA RID: 84442 RVA: 0x00257E04 File Offset: 0x00256004
			public void method_12()
			{
				this.Gparam_0.ActionPanel.ShowPointer(!this.HideoutPlayerOwner_0.InShootingRange);
			}

			// Token: 0x060149DB RID: 84443 RVA: 0x006F491C File Offset: 0x006F2B1C
			public void method_13()
			{
				this.Bool_4 = this.HideoutPlayerOwner_0.InShootingRange;
				this.Gparam_0.QuickAccessPanel.IsDisabled = !this.Bool_4;
				this.HideoutPlayerOwner_0.OnShootingRangeStatusChange += this.method_11;
			}

			// Token: 0x060149DC RID: 84444 RVA: 0x00257E24 File Offset: 0x00256024
			public void method_14()
			{
				this.HideoutPlayerOwner_0.OnShootingRangeStatusChange -= this.method_11;
			}

			// Token: 0x0401146A RID: 70762
			[NonSerialized]
			public GInterface495<EEftScreenType> Ginterface495_1;

			// Token: 0x0401146B RID: 70763
			[NonSerialized]
			public HideoutPlayerOwner HideoutPlayerOwner_0;

			// Token: 0x0401146C RID: 70764
			[NonSerialized]
			public bool Bool_4;
		}
	}
}
