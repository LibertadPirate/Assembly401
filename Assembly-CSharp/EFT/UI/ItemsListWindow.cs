using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E45 RID: 7749
	public class ItemsListWindow : UIElement
	{
		// Token: 0x0600EE01 RID: 60929 RVA: 0x00217895 File Offset: 0x00215A95
		public void Awake()
		{
			this._closeButton.onClick.AddListener(new UnityAction(this.Close));
			this._receiveButtonSpawner.OnClick.AddListener(new UnityAction(this.Close));
		}

		// Token: 0x0600EE02 RID: 60930 RVA: 0x005C9120 File Offset: 0x005C7320
		public void Show(IEnumerable<Item> newItems, HandbookClass handbook, InventoryController inventoryController, ItemUiContext itemUiContext, InsuranceCompanyClass insuranceCompany)
		{
			ItemsListWindow.Class2917 @class = new ItemsListWindow.Class2917();
			@class.itemsListWindow_0 = this;
			@class.handbook = handbook;
			@class.inventoryController = inventoryController;
			@class.itemUiContext = itemUiContext;
			@class.insuranceCompany = insuranceCompany;
			base.ShowGameObject();
			this._captionLabel.text = "LOOT FROM SCAVS".Localized(null);
			this._messageLabel.text = "Scavs has brought you:".Localized(null);
			this.UI.AddDisposable<GClass3822<Item, AssembleModPanel>>(new GClass3822<Item, AssembleModPanel>(newItems, new Func<Item, AssembleModPanel>(@class.method_0), new Func<Item, Transform>(@class.method_1), new Action<Item, AssembleModPanel>(@class.method_2)));
		}

		// Token: 0x0400B51C RID: 46364
		private const string string_0 = "LOOT FROM SCAVS";

		// Token: 0x0400B51D RID: 46365
		private const string string_1 = "Scavs has brought you:";

		// Token: 0x0400B51E RID: 46366
		[SerializeField]
		private CustomTextMeshProUGUI _captionLabel;

		// Token: 0x0400B51F RID: 46367
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400B520 RID: 46368
		[SerializeField]
		private AssembleModPanel _assemblePanelTemplate;

		// Token: 0x0400B521 RID: 46369
		[SerializeField]
		private RectTransform _assemblePanelContainer;

		// Token: 0x0400B522 RID: 46370
		[SerializeField]
		private CustomTextMeshProUGUI _messageLabel;

		// Token: 0x0400B523 RID: 46371
		[SerializeField]
		private DefaultUIButton _receiveButtonSpawner;

		// Token: 0x020034E9 RID: 13545
		[CompilerGenerated]
		public class Class2917
		{
			// Token: 0x06014D19 RID: 85273 RVA: 0x00259F99 File Offset: 0x00258199
			public AssembleModPanel method_0(Item arg)
			{
				return this.itemsListWindow_0._assemblePanelTemplate;
			}

			// Token: 0x06014D1A RID: 85274 RVA: 0x00259FA6 File Offset: 0x002581A6
			public Transform method_1(Item arg)
			{
				return this.itemsListWindow_0._assemblePanelContainer;
			}

			// Token: 0x06014D1B RID: 85275 RVA: 0x006FDBC4 File Offset: 0x006FBDC4
			public void method_2(Item item, AssembleModPanel panel)
			{
				EntityNodeClass entityNodeClass = this.handbook[item.TemplateId];
				if (entityNodeClass == null)
				{
					return;
				}
				panel.Show(entityNodeClass, item, this.inventoryController, this.itemUiContext, this.insuranceCompany);
			}

			// Token: 0x04011815 RID: 71701
			public ItemsListWindow itemsListWindow_0;

			// Token: 0x04011816 RID: 71702
			public HandbookClass handbook;

			// Token: 0x04011817 RID: 71703
			public InventoryController inventoryController;

			// Token: 0x04011818 RID: 71704
			public ItemUiContext itemUiContext;

			// Token: 0x04011819 RID: 71705
			public InsuranceCompanyClass insuranceCompany;
		}
	}
}
