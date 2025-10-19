using System;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002029 RID: 8233
	public class QuestItemView : StaticGridItemView
	{
		// Token: 0x0601000D RID: 65549 RVA: 0x0060D938 File Offset: 0x0060BB38
		public static QuestItemView Create(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
		{
			QuestItemView questItemView = ItemViewFactory.CreateFromPool<QuestItemView>("quest_layout").method_37(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance);
			questItemView.Init();
			return questItemView;
		}

		// Token: 0x0601000E RID: 65550 RVA: 0x0060D968 File Offset: 0x0060BB68
		public QuestItemView method_37(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
		{
			base.NewGridItemView(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance, itemUiContext.WishlistManager);
			return this;
		}

		// Token: 0x0601000F RID: 65551 RVA: 0x00225873 File Offset: 0x00223A73
		public override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
		{
			if (button == PointerEventData.InputButton.Left)
			{
				TasksScreen.OnQuestItemSelected(this);
				if (doubleClick)
				{
					base.NewContextInteractions.ExecuteInteraction(EItemInfoButton.Inspect);
				}
				return;
			}
			if (button != PointerEventData.InputButton.Right)
			{
				return;
			}
			base.ShowContextMenu(position);
		}

		// Token: 0x06010010 RID: 65552 RVA: 0x002258A0 File Offset: 0x00223AA0
		public void SetSelectedStatus(bool value)
		{
			this._selectedQuestItemBorder.SetActive(value);
		}

		// Token: 0x0400C43D RID: 50237
		[SerializeField]
		private GameObject _selectedQuestItemBorder;
	}
}
