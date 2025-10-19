using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Insurance
{
	// Token: 0x020020BD RID: 8381
	public class ItemToInsurePanel : UIElement, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x17002B4F RID: 11087
		// (get) Token: 0x060105E8 RID: 67048 RVA: 0x0022A2E5 File Offset: 0x002284E5
		// (set) Token: 0x060105E9 RID: 67049 RVA: 0x0022A2ED File Offset: 0x002284ED
		public ItemClass ItemClass { get; set; }

		// Token: 0x17002B50 RID: 11088
		// (get) Token: 0x060105EA RID: 67050 RVA: 0x0022A2F6 File Offset: 0x002284F6
		public InsuranceCompanyClass.GStruct452 GStruct452_0
		{
			get
			{
				return this.insuranceCompanyClass.OverallPrice;
			}
		}

		// Token: 0x060105EB RID: 67051 RVA: 0x0022A303 File Offset: 0x00228503
		public void Awake()
		{
			this._dropdownButton.AddSubscription(new Action(this.method_5), true);
			this._childItemSpace.gameObject.SetActive(false);
		}

		// Token: 0x060105EC RID: 67052 RVA: 0x00628440 File Offset: 0x00626640
		public void Show(ItemClass insuredItem, EItemType itemType, InsuranceCompanyClass insurance, ItemToInsurePanel panelTemplate, ItemsToInsureScreen insureScreen)
		{
			ItemToInsurePanel.Class3485 @class = new ItemToInsurePanel.Class3485();
			@class.itemToInsurePanel_0 = this;
			@class.panelTemplate = panelTemplate;
			@class.insureScreen = insureScreen;
			base.ShowGameObject();
			this.insuranceCompanyClass = insurance;
			this.bool_0 = true;
			this.ItemClass = insuredItem;
			this._itemNameLabel.text = insuredItem.Name.Localized(null);
			this._itemType.Show(itemType);
			this.method_4(-1, 0);
			this.UpdateInsuranceItemsPrices(new List<ItemClass>
			{
				this.ItemClass
			});
			this.method_1(false);
			this.UI.AddDisposable(@class.insureScreen.OnTraderChanged.Subscribe(new Action(this.method_0)));
			GClass3823<ItemClass, ItemToInsurePanel> gclass = this.gclass3823_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			this.gclass3823_0 = this.UI.AddDisposable<GClass3823<ItemClass, ItemToInsurePanel>>(new GClass3823<ItemClass, ItemToInsurePanel>(insuredItem.ChildrenToInsure, @class.panelTemplate, this._childContainer, new Action<ItemClass, ItemToInsurePanel>(@class.method_0)));
			this.UpdateInsuranceItemsPrices(insuredItem.ChildrenToInsure);
		}

		// Token: 0x060105ED RID: 67053 RVA: 0x0022A32E File Offset: 0x0022852E
		public void method_0()
		{
			GClass3823<ItemClass, ItemToInsurePanel> gclass = this.gclass3823_0;
			if (gclass == null)
			{
				return;
			}
			gclass.UpdateItems(new Action<ItemToInsurePanel>(this.method_6));
		}

		// Token: 0x060105EE RID: 67054 RVA: 0x0022A34C File Offset: 0x0022854C
		public void method_1(bool value)
		{
			this._dropdownButton.gameObject.SetActive(value);
			this._childContainer.gameObject.SetActive(value);
		}

		// Token: 0x060105EF RID: 67055 RVA: 0x00628548 File Offset: 0x00626748
		public void method_2()
		{
			InsuranceCompanyClass.GStruct452 gstruct452_ = this.GStruct452_0;
			this._insurerParametersPanel.UpdateLabels(gstruct452_.Price, true, false);
			this._insurerParametersPanel.UpdateInsureButtonStatus(gstruct452_.Error);
			this._itemsToInsureCount.text = string.Format("{0} items to insure".Localized(null), this.insuranceCompanyClass.AllItemsToInsure.Count);
		}

		// Token: 0x060105F0 RID: 67056 RVA: 0x0022A370 File Offset: 0x00228570
		public void UpdateInsuranceItemsPrices(IEnumerable<ItemClass> items)
		{
			this.insuranceCompanyClass.UpdateInsuranceItemsPrices(items, new Action<ItemClass[]>(this.method_7));
		}

		// Token: 0x060105F1 RID: 67057 RVA: 0x006285B0 File Offset: 0x006267B0
		public void SetAsChild(ItemToInsurePanel child, int parentsLevel)
		{
			for (int i = 0; i < parentsLevel; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this._childItemSpace, child._childItemSpace.transform.parent);
				gameObject.gameObject.SetActive(true);
				gameObject.transform.SetAsFirstSibling();
			}
		}

		// Token: 0x060105F2 RID: 67058 RVA: 0x006285FC File Offset: 0x006267FC
		public void method_3()
		{
			ItemToInsurePanel.Class3486 @class = new ItemToInsurePanel.Class3486();
			@class.selectedInsurer = this.insuranceCompanyClass.InsureSummary[this.insuranceCompanyClass.SelectedInsurerId];
			GClass3948 gclass = @class.selectedInsurer[this.ItemClass];
			int childPrice = this.insuranceCompanyClass.GetFlattenChildren(this.ItemClass).Sum(new Func<ItemClass, int>(@class.method_0));
			this.method_4((gclass != null) ? gclass.Amount : -1, childPrice);
		}

		// Token: 0x060105F3 RID: 67059 RVA: 0x00628678 File Offset: 0x00626878
		public void method_4(int price, int childPrice)
		{
			this._itemPriceLabel.text = ((price >= 0) ? ((this.ItemClass.ChildrenToInsure.Count > 0) ? (this.bool_0 ? price.ToString() : string.Concat(new string[]
			{
				price.ToString(),
				" + ",
				childPrice.ToString(),
				" (",
				this.insuranceCompanyClass.GetFlattenChildren(this.ItemClass).Count.ToString(),
				" ",
				"embedded".Localized(null),
				")"
			})) : price.ToString()) : "...");
			this._canvasGroup.SetUnlockStatus(price > 0, false);
		}

		// Token: 0x060105F4 RID: 67060 RVA: 0x0022A38A File Offset: 0x0022858A
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Right)
			{
				this.insuranceCompanyClass.RemoveItemFromInsuranceQueue(this.ItemClass, true);
			}
		}

		// Token: 0x060105F5 RID: 67061 RVA: 0x0022A3A7 File Offset: 0x002285A7
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this._background.color = this._selectedColor;
		}

		// Token: 0x060105F6 RID: 67062 RVA: 0x0022A3BA File Offset: 0x002285BA
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this._background.color = this._defaultColor;
		}

		// Token: 0x060105F8 RID: 67064 RVA: 0x0022A3D5 File Offset: 0x002285D5
		[CompilerGenerated]
		public void method_5()
		{
			this.bool_0 = !this.bool_0;
			this._childContainer.gameObject.SetActive(this.bool_0);
			this.method_3();
		}

		// Token: 0x060105F9 RID: 67065 RVA: 0x0022A402 File Offset: 0x00228602
		[CompilerGenerated]
		public void method_6(ItemToInsurePanel arg)
		{
			arg.UpdateInsuranceItemsPrices(this.insuranceCompanyClass.AllItemsToInsure);
		}

		// Token: 0x060105FA RID: 67066 RVA: 0x0022A415 File Offset: 0x00228615
		[CompilerGenerated]
		public void method_7(ItemClass[] insuredItems)
		{
			this.method_3();
			this.method_2();
		}

		// Token: 0x0400C9BD RID: 51645
		[SerializeField]
		private TextMeshProUGUI _itemNameLabel;

		// Token: 0x0400C9BE RID: 51646
		[SerializeField]
		private TextMeshProUGUI _itemPriceLabel;

		// Token: 0x0400C9BF RID: 51647
		[SerializeField]
		private Image _background;

		// Token: 0x0400C9C0 RID: 51648
		[SerializeField]
		private Color _defaultColor;

		// Token: 0x0400C9C1 RID: 51649
		[SerializeField]
		private Color _selectedColor;

		// Token: 0x0400C9C2 RID: 51650
		[SerializeField]
		private TradeItemType _itemType;

		// Token: 0x0400C9C3 RID: 51651
		[SerializeField]
		private GameObject _childItemSpace;

		// Token: 0x0400C9C4 RID: 51652
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400C9C5 RID: 51653
		[SerializeField]
		private TextMeshProUGUI _itemsToInsureCount;

		// Token: 0x0400C9C6 RID: 51654
		[SerializeField]
		private InsurerParametersPanel _insurerParametersPanel;

		// Token: 0x0400C9C7 RID: 51655
		[SerializeField]
		private RectTransform _childContainer;

		// Token: 0x0400C9C8 RID: 51656
		[SerializeField]
		private SwitchableParamsButton _dropdownButton;

		// Token: 0x0400C9C9 RID: 51657
		private GClass3823<ItemClass, ItemToInsurePanel> gclass3823_0;

		// Token: 0x0400C9CA RID: 51658
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400C9CB RID: 51659
		private bool bool_0;

		// Token: 0x0400C9CC RID: 51660
		[CompilerGenerated]
		private ItemClass itemClass;

		// Token: 0x02003822 RID: 14370
		[CompilerGenerated]
		public class Class3485
		{
			// Token: 0x060156F9 RID: 87801 RVA: 0x00715930 File Offset: 0x00713B30
			public void method_0(ItemClass child, ItemToInsurePanel view)
			{
				view.Show(child, ItemViewFactory.GetItemType(child.Type), this.itemToInsurePanel_0.insuranceCompanyClass, this.panelTemplate, this.insureScreen);
				int parentsCount = this.itemToInsurePanel_0.insuranceCompanyClass.GetParentsCount(child, 0);
				if (parentsCount > 0)
				{
					this.itemToInsurePanel_0.SetAsChild(view, parentsCount);
				}
				this.itemToInsurePanel_0.method_1(true);
			}

			// Token: 0x040122DC RID: 74460
			public ItemToInsurePanel itemToInsurePanel_0;

			// Token: 0x040122DD RID: 74461
			public ItemToInsurePanel panelTemplate;

			// Token: 0x040122DE RID: 74462
			public ItemsToInsureScreen insureScreen;
		}

		// Token: 0x02003823 RID: 14371
		[CompilerGenerated]
		public class Class3486
		{
			// Token: 0x060156FB RID: 87803 RVA: 0x0026146D File Offset: 0x0025F66D
			public int method_0(ItemClass x)
			{
				return this.selectedInsurer[x].Amount;
			}

			// Token: 0x040122DF RID: 74463
			public GClass3949 selectedInsurer;
		}
	}
}
