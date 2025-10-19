using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EE6 RID: 7910
	public class MerchantsList : UIScreen
	{
		// Token: 0x0600F363 RID: 62307 RVA: 0x005DF72C File Offset: 0x005DD92C
		public void Show(IEnumerable<TraderClass> tradersList, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, InventoryController inventoryController, IHealthController healthController, ISession session, Profile profile)
		{
			if (tradersList == null)
			{
				throw new Exception("Traders list is null");
			}
			this.list_1 = tradersList.ToList<TraderClass>();
			this.abstractQuestControllerClass = questController;
			this.abstractAchievementControllerClass = achievementsController;
			this.inventoryController_0 = inventoryController;
			this.ihealthController_0 = healthController;
			this.profile_0 = profile;
			this.iSession = session;
			this.ShowGameObject(false);
			this.UI.AddDisposable<GClass3822<TraderClass, TraderPanel>>(new GClass3822<TraderClass, TraderPanel>(this.list_1, this._traderPanelTemplate, this._tradersContainer, new Action<TraderClass, TraderPanel>(this.method_3)));
		}

		// Token: 0x0600F364 RID: 62308 RVA: 0x0021BA3A File Offset: 0x00219C3A
		public void method_2(TraderClass trader)
		{
			this.traderClass = trader;
			new TraderScreensGroup.GClass3888(trader, this.list_1, this.profile_0, this.inventoryController_0, this.ihealthController_0, this.abstractQuestControllerClass, this.abstractAchievementControllerClass, this.iSession).ShowScreen(EScreenState.Queued);
		}

		// Token: 0x0600F365 RID: 62309 RVA: 0x0021BA79 File Offset: 0x00219C79
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command == ECommand.Escape)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.Close();
				return InputNode.ETranslateResult.Ignore;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600F366 RID: 62310 RVA: 0x0021BA9A File Offset: 0x00219C9A
		public override void Close()
		{
			this.traderClass = null;
			if (this._tooltip != null && this._tooltip.gameObject.activeSelf)
			{
				this._tooltip.Hide();
			}
			base.Close();
		}

		// Token: 0x0600F368 RID: 62312 RVA: 0x005DF7B8 File Offset: 0x005DD9B8
		[CompilerGenerated]
		public void method_3(TraderClass trader, TraderPanel traderPanel)
		{
			MerchantsList.Class3081 @class = new MerchantsList.Class3081();
			@class.merchantsList_0 = this;
			@class.trader = trader;
			if (this.traderClass == null)
			{
				traderPanel.Show(@class.trader.Info, this.abstractQuestControllerClass, this._tooltip, new Action(@class.method_0));
				return;
			}
			if (this.traderClass == @class.trader)
			{
				this.method_2(@class.trader);
			}
		}

		// Token: 0x0400BA3F RID: 47679
		[SerializeField]
		private RectTransform _tradersContainer;

		// Token: 0x0400BA40 RID: 47680
		[SerializeField]
		private TraderTooltip _tooltip;

		// Token: 0x0400BA41 RID: 47681
		[SerializeField]
		private TraderPanel _traderPanelTemplate;

		// Token: 0x0400BA42 RID: 47682
		private TraderClass traderClass;

		// Token: 0x0400BA43 RID: 47683
		private AbstractQuestControllerClass abstractQuestControllerClass;

		// Token: 0x0400BA44 RID: 47684
		private AbstractAchievementControllerClass abstractAchievementControllerClass;

		// Token: 0x0400BA45 RID: 47685
		private InventoryController inventoryController_0;

		// Token: 0x0400BA46 RID: 47686
		private IHealthController ihealthController_0;

		// Token: 0x0400BA47 RID: 47687
		private Profile profile_0;

		// Token: 0x0400BA48 RID: 47688
		private ISession iSession;

		// Token: 0x0400BA49 RID: 47689
		private List<TraderClass> list_1;

		// Token: 0x020035D9 RID: 13785
		[CompilerGenerated]
		public class Class3081
		{
			// Token: 0x06014FC3 RID: 85955 RVA: 0x0025BF4E File Offset: 0x0025A14E
			public void method_0()
			{
				this.merchantsList_0.method_2(this.trader);
			}

			// Token: 0x04011B39 RID: 72505
			public TraderClass trader;

			// Token: 0x04011B3A RID: 72506
			public MerchantsList merchantsList_0;
		}
	}
}
