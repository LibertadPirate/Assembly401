using System;
using System.Collections;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Screens;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012B4 RID: 4788
	public class EftGamePlayerOwner : CommonPlayerOwner<ISession>
	{
		// Token: 0x0600999A RID: 39322 RVA: 0x001DDEF0 File Offset: 0x001DC0F0
		public static TPlayerOwner Create<TPlayerOwner>(Player player, IInputTree inputTree, InsuranceCompanyClass insurance, ISession session, GameUI gameUI, GameDateTime gameDateTime, [CanBeNull] LocationSettingsClass.Location location) where TPlayerOwner : EftGamePlayerOwner
		{
			TPlayerOwner tplayerOwner = GamePlayerOwner.smethod_2<TPlayerOwner>(player, inputTree, insurance, session, gameUI, gameDateTime, location);
			tplayerOwner.Session = session;
			return tplayerOwner;
		}

		// Token: 0x0600999B RID: 39323 RVA: 0x001DDF0D File Offset: 0x001DC10D
		public static EftGamePlayerOwner Create(Player player, IInputTree inputTree, InsuranceCompanyClass insurance, ISession session, GameUI gameUI, GameDateTime gameDateTime, [CanBeNull] LocationSettingsClass.Location location)
		{
			EftGamePlayerOwner eftGamePlayerOwner = GamePlayerOwner.smethod_2<EftGamePlayerOwner>(player, inputTree, insurance, session, gameUI, gameDateTime, location);
			eftGamePlayerOwner.Session = session;
			return eftGamePlayerOwner;
		}

		// Token: 0x0600999C RID: 39324 RVA: 0x004C95A8 File Offset: 0x004C77A8
		public override void Init()
		{
			base.Player.HealthController.DiedEvent += this.method_26;
			base.Player.HandsChangingEvent += base.ReleaseTactical;
			CurrentScreenSingletonClass.Instance.OnScreenChanged += this.method_25;
			this.OnDestroyCompositeDisposable.AddDisposable(new Action(this.method_22));
			this.OnDestroyCompositeDisposable.AddDisposable(new Action(this.method_23));
			this.OnDestroyCompositeDisposable.AddDisposable(new Action(this.method_24));
		}

		// Token: 0x0600999D RID: 39325 RVA: 0x001DDF25 File Offset: 0x001DC125
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (base.TranslateCommand(command) == InputNode.ETranslateResult.BlockAll)
			{
				return InputNode.ETranslateResult.BlockAll;
			}
			if (this.TranslateInventoryScreenInput(command))
			{
				return InputNode.ETranslateResult.BlockAll;
			}
			if (this.TranslateExitScreenInput(command))
			{
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600999E RID: 39326 RVA: 0x004C9644 File Offset: 0x004C7844
		public override bool TranslateInventoryScreenInput(ECommand command)
		{
			if (!CurrentScreenSingletonClass.Instance.CheckCurrentScreen(EEftScreenType.BattleUI))
			{
				return false;
			}
			if (!base.TranslateInventoryScreenInput(command))
			{
				return false;
			}
			this.ShowInventoryScreen(new Action(this.method_27), base.Player.HealthController, base.Player.InventoryController, base.Player.AbstractQuestControllerClass, base.Player.AbstractAchievementControllerClass, base.Player.AbstractPrestigeControllerClass, null, EInventoryTab.Unchanged, false);
			return true;
		}

		// Token: 0x0600999F RID: 39327 RVA: 0x001DDF4A File Offset: 0x001DC14A
		public override bool TranslateExitScreenInput(ECommand command)
		{
			if (!base.TranslateExitScreenInput(command))
			{
				return false;
			}
			MenuScreen.GClass3880 gclass = new MenuScreen.GClass3880();
			gclass.ShowScreen(EScreenState.Queued);
			gclass.OnLeave += base.OnLeaveHandler;
			return true;
		}

		// Token: 0x060099A0 RID: 39328 RVA: 0x001DDF75 File Offset: 0x001DC175
		public override void CloseInventoryIfOpen()
		{
			CurrentScreenSingletonClass.Instance.ToggleScreen(EEftScreenType.Inventory, null);
		}

		// Token: 0x060099A1 RID: 39329 RVA: 0x001DDF84 File Offset: 0x001DC184
		public override IEnumerator CloseBattleUi()
		{
			yield return null;
			yield return null;
			CurrentScreenSingletonClass.Instance.ToggleScreen(EEftScreenType.BattleUI, null);
			yield break;
		}

		// Token: 0x060099A2 RID: 39330 RVA: 0x004C96BC File Offset: 0x004C78BC
		public override void ShowInventoryScreenLoot(CompoundItem loot, Action callback, bool isFakeContainer = false)
		{
			EftGamePlayerOwner.Class1709 @class = new EftGamePlayerOwner.Class1709();
			@class.eftGamePlayerOwner_0 = this;
			@class.callback = callback;
			base.Player.SetInventoryOpened(true);
			this.ShowInventoryScreen(new Action(@class.method_0), base.Player.HealthController, base.Player.InventoryController, base.Player.AbstractQuestControllerClass, base.Player.AbstractAchievementControllerClass, base.Player.AbstractPrestigeControllerClass, loot, EInventoryTab.Gear, isFakeContainer);
		}

		// Token: 0x060099A3 RID: 39331 RVA: 0x004C9738 File Offset: 0x004C7938
		public virtual void ShowInventoryScreen(Action exitAction, IHealthController healthController, InventoryController controller, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, AbstractPrestigeControllerClass prestigeController, [CanBeNull] CompoundItem lootItem, EInventoryTab tab, bool showAsGridContent = false)
		{
			EftGamePlayerOwner.Class1710 @class = new EftGamePlayerOwner.Class1710();
			@class.healthController = healthController;
			@class.eftGamePlayerOwner_0 = this;
			@class.exitAction = exitAction;
			if (!CurrentScreenSingletonClass.Instance.CheckCurrentScreen(EEftScreenType.BattleUI))
			{
				Debug.Log("<colo=red>Settings or menu screen is active. I can't search.</color>");
				@class.exitAction();
				return;
			}
			EItemViewType viewType = (base.Player.BtrState == EPlayerBtrState.Inside) ? EItemViewType.InventoryWithoutDiscard : EItemViewType.Inventory;
			@class.inventoryScreenController = new InventoryScreen.GClass3876(this.Session, base.Player.Profile, @class.healthController, controller, questController, achievementsController, prestigeController, lootItem, tab, showAsGridContent, viewType);
			@class.inventoryScreenController.OnClose += @class.method_1;
			@class.healthController.DiedEvent += @class.method_0;
			@class.inventoryScreenController.ShowScreen(EScreenState.Queued);
		}

		// Token: 0x060099A4 RID: 39332 RVA: 0x004C9804 File Offset: 0x004C7A04
		public override void ShowBattleUIScreen()
		{
			this.BattleUIScreenController.OnClose += this.method_28;
			this.BattleUIScreenController.OnShow += this.method_29;
			MonoBehaviourSingleton<PreloaderUI>.Instance.ResetTimersForShowRttAndLoss();
			this.BattleUIScreenController.ShowScreen(EScreenState.Root);
		}

		// Token: 0x060099A5 RID: 39333 RVA: 0x001DDF8C File Offset: 0x001DC18C
		public override void InitBattleUIScreen()
		{
			this.BattleUIScreenController = new EftBattleUIScreen.GClass3866(this, this._gameDateTime, this._location, this._insurance);
		}

		// Token: 0x060099A6 RID: 39334 RVA: 0x001DDFAC File Offset: 0x001DC1AC
		public override void MumbleStatusChangedHandler(bool active)
		{
			base.MumbleStatusChangedHandler(active);
			if (active)
			{
				base.ReleaseTactical();
			}
		}

		// Token: 0x060099A8 RID: 39336 RVA: 0x001DDFC6 File Offset: 0x001DC1C6
		[CompilerGenerated]
		public void method_22()
		{
			base.Player.HealthController.DiedEvent -= this.method_26;
		}

		// Token: 0x060099A9 RID: 39337 RVA: 0x001DDFE4 File Offset: 0x001DC1E4
		[CompilerGenerated]
		public void method_23()
		{
			CurrentScreenSingletonClass.Instance.OnScreenChanged -= this.method_25;
		}

		// Token: 0x060099AA RID: 39338 RVA: 0x001DDFFC File Offset: 0x001DC1FC
		[CompilerGenerated]
		public void method_24()
		{
			base.Player.HandsChangingEvent -= base.ReleaseTactical;
		}

		// Token: 0x060099AB RID: 39339 RVA: 0x001DE015 File Offset: 0x001DC215
		[CompilerGenerated]
		public void method_25(EEftScreenType screenType)
		{
			if (screenType != EEftScreenType.BattleUI)
			{
				base.ReleaseTactical();
			}
		}

		// Token: 0x060099AC RID: 39340 RVA: 0x001DE022 File Offset: 0x001DC222
		[CompilerGenerated]
		public void method_26(EDamageType damage)
		{
			base.ReleaseTactical();
		}

		// Token: 0x060099AD RID: 39341 RVA: 0x001DE02A File Offset: 0x001DC22A
		[CompilerGenerated]
		public void method_27()
		{
			base.Player.SetInventoryOpened(false);
		}

		// Token: 0x060099AE RID: 39342 RVA: 0x001DE038 File Offset: 0x001DC238
		[CompilerGenerated]
		public void method_28()
		{
			this._timerPanel.Hide();
			MonoBehaviourSingleton<PreloaderUI>.Instance.RaidInfoVisibility = false;
		}

		// Token: 0x060099AF RID: 39343 RVA: 0x001DE050 File Offset: 0x001DC250
		[CompilerGenerated]
		public void method_29()
		{
			this._timerPanel.Reveal();
			MonoBehaviourSingleton<PreloaderUI>.Instance.RaidInfoVisibility = true;
		}

		// Token: 0x02002C3A RID: 11322
		[CompilerGenerated]
		public class Class1709
		{
			// Token: 0x06013010 RID: 77840 RVA: 0x00246810 File Offset: 0x00244A10
			public void method_0()
			{
				this.eftGamePlayerOwner_0.Player.SetInventoryOpened(false);
				this.callback();
			}

			// Token: 0x0400F961 RID: 63841
			public EftGamePlayerOwner eftGamePlayerOwner_0;

			// Token: 0x0400F962 RID: 63842
			public Action callback;
		}

		// Token: 0x02002C3B RID: 11323
		[CompilerGenerated]
		public class Class1710
		{
			// Token: 0x06013012 RID: 77842 RVA: 0x00246836 File Offset: 0x00244A36
			public void method_0(EDamageType obj)
			{
				InventoryScreen.GClass3876 gclass = this.inventoryScreenController;
				if (gclass == null)
				{
					return;
				}
				gclass.CloseScreen();
			}

			// Token: 0x06013013 RID: 77843 RVA: 0x00246848 File Offset: 0x00244A48
			public void method_1()
			{
				this.healthController.DiedEvent -= this.method_0;
				this.eftGamePlayerOwner_0.Player.UpdateInteractionCast();
				this.exitAction();
			}

			// Token: 0x0400F963 RID: 63843
			public InventoryScreen.GClass3876 inventoryScreenController;

			// Token: 0x0400F964 RID: 63844
			public IHealthController healthController;

			// Token: 0x0400F965 RID: 63845
			public EftGamePlayerOwner eftGamePlayerOwner_0;

			// Token: 0x0400F966 RID: 63846
			public Action exitAction;
		}
	}
}
