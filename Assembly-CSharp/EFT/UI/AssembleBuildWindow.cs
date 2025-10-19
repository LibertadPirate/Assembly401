using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D7C RID: 7548
	public class AssembleBuildWindow : Window<GClass3829>
	{
		// Token: 0x170027E0 RID: 10208
		// (get) Token: 0x0600E73A RID: 59194 RVA: 0x0021201D File Offset: 0x0021021D
		public override bool ShowOnTop
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170027E1 RID: 10209
		// (get) Token: 0x0600E73B RID: 59195 RVA: 0x00212020 File Offset: 0x00210220
		public override bool DragEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600E73C RID: 59196 RVA: 0x005AF830 File Offset: 0x005ADA30
		public override void Awake()
		{
			base.Awake();
			this._ignoreButton.OnClick.AddListener(new UnityAction(this.method_3));
			this._buyButton.OnClick.AddListener(new UnityAction(this.method_4));
			this._includePartsLabel.text = "Include parts that you have".Localized(null);
			this._includePartsToggle.onValueChanged.AddListener(new UnityAction<bool>(this.method_5));
			base.Caption.text = "ASSEMBLE".Localized(null);
			this._warningTitle.text = "Warning! You have missing parts required for assemble!".Localized(null);
			this._warningDescription.text = "All needed parts must be uninstalled and located in inventory.".Localized(null);
		}

		// Token: 0x0600E73D RID: 59197 RVA: 0x005AF8F0 File Offset: 0x005ADAF0
		public GClass3829 Show(HandbookClass handbook, IReadOnlyCollection<Item> outOfCollectionItems, IReadOnlyCollection<Item> itemsInBuild, TraderControllerClass itemController, InsuranceCompanyClass insuranceCompany, bool needShowIncludeItemsToggle, Action onIgnoreButtonClicked, Action<bool> onBuyButtonClicked)
		{
			AssembleBuildWindow.Class2756 @class = new AssembleBuildWindow.Class2756();
			@class.handbook = handbook;
			@class.itemController = itemController;
			@class.insuranceCompany = insuranceCompany;
			GClass3829 result = base.Show();
			this.ireadOnlyCollection_0 = outOfCollectionItems;
			this.ireadOnlyCollection_1 = itemsInBuild;
			this.action_1 = onIgnoreButtonClicked;
			this.action_0 = onBuyButtonClicked;
			this.ShowGameObject(false);
			this._includePartsToggle.gameObject.SetActive(needShowIncludeItemsToggle);
			this._includePartsLabel.gameObject.SetActive(needShowIncludeItemsToggle);
			if (!needShowIncludeItemsToggle)
			{
				this.bool_0 = true;
			}
			this.UI.AddDisposable<GClass3823<Item, AssembleModPanel>>(new GClass3823<Item, AssembleModPanel>(this.gclass1628_0, this._modPanel, this._modPanelContainer, new Action<Item, AssembleModPanel>(@class.method_0)));
			this.method_2(this.bool_0 ? this.ireadOnlyCollection_0 : this.ireadOnlyCollection_1);
			return result;
		}

		// Token: 0x0600E73E RID: 59198 RVA: 0x00212023 File Offset: 0x00210223
		public void method_2(IReadOnlyCollection<Item> items)
		{
			this.gclass1628_0.Clear();
			this.gclass1628_0.AddRange(items);
		}

		// Token: 0x0600E740 RID: 59200 RVA: 0x00212056 File Offset: 0x00210256
		[CompilerGenerated]
		public void method_3()
		{
			Action action = this.action_1;
			if (action != null)
			{
				action();
			}
			this.Close();
		}

		// Token: 0x0600E741 RID: 59201 RVA: 0x0021206F File Offset: 0x0021026F
		[CompilerGenerated]
		public void method_4()
		{
			Action<bool> action = this.action_0;
			if (action != null)
			{
				action(this.bool_0);
			}
			this.Close();
		}

		// Token: 0x0600E742 RID: 59202 RVA: 0x0021208E File Offset: 0x0021028E
		[CompilerGenerated]
		public void method_5(bool arg)
		{
			this.bool_0 = arg;
			this.method_2(this.bool_0 ? this.ireadOnlyCollection_0 : this.ireadOnlyCollection_1);
		}

		// Token: 0x0400AF06 RID: 44806
		[SerializeField]
		private TextMeshProUGUI _warningTitle;

		// Token: 0x0400AF07 RID: 44807
		[SerializeField]
		private TextMeshProUGUI _warningDescription;

		// Token: 0x0400AF08 RID: 44808
		[SerializeField]
		private AssembleModPanel _modPanel;

		// Token: 0x0400AF09 RID: 44809
		[SerializeField]
		private RectTransform _modPanelContainer;

		// Token: 0x0400AF0A RID: 44810
		[SerializeField]
		private Toggle _includePartsToggle;

		// Token: 0x0400AF0B RID: 44811
		[SerializeField]
		private TextMeshProUGUI _includePartsLabel;

		// Token: 0x0400AF0C RID: 44812
		[SerializeField]
		private DefaultUIButton _ignoreButton;

		// Token: 0x0400AF0D RID: 44813
		[SerializeField]
		private DefaultUIButton _buyButton;

		// Token: 0x0400AF0E RID: 44814
		private readonly GClass1628<Item> gclass1628_0 = new GClass1628<Item>();

		// Token: 0x0400AF0F RID: 44815
		private Action<bool> action_0;

		// Token: 0x0400AF10 RID: 44816
		private Action action_1;

		// Token: 0x0400AF11 RID: 44817
		private bool bool_0 = true;

		// Token: 0x0400AF12 RID: 44818
		private IReadOnlyCollection<Item> ireadOnlyCollection_0;

		// Token: 0x0400AF13 RID: 44819
		private IReadOnlyCollection<Item> ireadOnlyCollection_1;

		// Token: 0x020033C8 RID: 13256
		[CompilerGenerated]
		public class Class2756
		{
			// Token: 0x06014965 RID: 84325 RVA: 0x00257828 File Offset: 0x00255A28
			public void method_0(Item item, AssembleModPanel view)
			{
				view.Show(this.handbook[item.TemplateId], item, this.itemController, ItemUiContext.Instance, this.insuranceCompany);
			}

			// Token: 0x04011410 RID: 70672
			public HandbookClass handbook;

			// Token: 0x04011411 RID: 70673
			public TraderControllerClass itemController;

			// Token: 0x04011412 RID: 70674
			public InsuranceCompanyClass insuranceCompany;
		}
	}
}
