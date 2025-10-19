using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Ragfair;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.HandBook
{
	// Token: 0x02001B55 RID: 6997
	public class HandbookScreen : EftScreen<HandbookScreen.GClass3862, HandbookScreen>
	{
		// Token: 0x0600D45E RID: 54366 RVA: 0x00204911 File Offset: 0x00202B11
		public void Awake()
		{
			this._backButton.OnClick.AddListener(new UnityAction(this.method_3));
		}

		// Token: 0x0600D45F RID: 54367 RVA: 0x0020492F File Offset: 0x00202B2F
		public override void Show(HandbookScreen.GClass3862 controller)
		{
			this.Show(controller.InventoryController, controller.Session, controller.Handbook, controller.HealthController);
		}

		// Token: 0x0600D460 RID: 54368 RVA: 0x0057126C File Offset: 0x0056F46C
		public void Show(InventoryController inventoryController, ISession session, HandbookClass handbook, IHealthController healthController)
		{
			this.ShowGameObject(false);
			this.itemUiContext_0 = ItemUiContext.Instance;
			this.itemUiContext_0.Configure(inventoryController, session.Profile, session, session.InsuranceCompany, null, healthController, new CompoundItem[]
			{
				inventoryController.Inventory.Stash
			}, EItemUiContextType.RagfairScreen, ECursorResult.ShowCursor, null, inventoryController.Inventory.Equipment, null);
			handbook.ValidateWishlistNodes();
			GClass1625 encyclopediaNodes = handbook.EncyclopediaNodes;
			GClass1625 filteredNodes = new GClass1625(encyclopediaNodes);
			this._categoriesPanel.Show(session.RagFair, handbook, encyclopediaNodes, filteredNodes, this.itemUiContext_0, session.Profile.EftStats.CarriedQuestItems, new Action<NodeBaseView, string>(this.method_4)).HandleExceptions();
		}

		// Token: 0x0600D461 RID: 54369 RVA: 0x0020494F File Offset: 0x00202B4F
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600D462 RID: 54370 RVA: 0x0020497A File Offset: 0x00202B7A
		public override void Close()
		{
			this._categoriesPanel.Close();
			base.Close();
		}

		// Token: 0x0600D464 RID: 54372 RVA: 0x00204995 File Offset: 0x00202B95
		[CompilerGenerated]
		public void method_3()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600D465 RID: 54373 RVA: 0x002049A2 File Offset: 0x00202BA2
		[CompilerGenerated]
		public void method_4(NodeBaseView view, string id)
		{
			if (this.nodeBaseView_0 != null)
			{
				this.nodeBaseView_0.DeselectView();
			}
			this.nodeBaseView_0 = view;
		}

		// Token: 0x0400A3DD RID: 41949
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400A3DE RID: 41950
		[SerializeField]
		private HandbookCategoriesPanel _categoriesPanel;

		// Token: 0x0400A3DF RID: 41951
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400A3E0 RID: 41952
		private NodeBaseView nodeBaseView_0;

		// Token: 0x0200324E RID: 12878
		public class GClass3862 : CurrentScreenSingletonClass.GClass3861<HandbookScreen.GClass3862, HandbookScreen>
		{
			// Token: 0x170032A4 RID: 12964
			// (get) Token: 0x06014420 RID: 82976 RVA: 0x00254625 File Offset: 0x00252825
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.Handbook;
				}
			}

			// Token: 0x06014421 RID: 82977 RVA: 0x00254629 File Offset: 0x00252829
			public GClass3862(InventoryController inventoryController, ISession session, HandbookClass handbook, IHealthController healthController)
			{
				this.InventoryController = inventoryController;
				this.Session = session;
				this.Handbook = handbook;
				this.HealthController = healthController;
			}

			// Token: 0x04010E8B RID: 69259
			public readonly InventoryController InventoryController;

			// Token: 0x04010E8C RID: 69260
			public readonly ISession Session;

			// Token: 0x04010E8D RID: 69261
			public readonly HandbookClass Handbook;

			// Token: 0x04010E8E RID: 69262
			public readonly IHealthController HealthController;
		}
	}
}
