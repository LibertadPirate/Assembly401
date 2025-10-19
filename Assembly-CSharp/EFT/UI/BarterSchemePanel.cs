using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EE3 RID: 7907
	public class BarterSchemePanel : UIElement
	{
		// Token: 0x17002904 RID: 10500
		// (get) Token: 0x0600F33F RID: 62271 RVA: 0x0021B883 File Offset: 0x00219A83
		[CanBeNull]
		public Item Item_0
		{
			get
			{
				return this.traderAssortmentControllerClass.SelectedItem;
			}
		}

		// Token: 0x17002905 RID: 10501
		// (get) Token: 0x0600F340 RID: 62272 RVA: 0x0021B890 File Offset: 0x00219A90
		public bool Boolean_0
		{
			get
			{
				return this.Item_0 != null && (this.traderAssortmentControllerClass.SelectedItemBuyRestrictionMax > 0 || this.Item_0.IsEmptyStack);
			}
		}

		// Token: 0x17002906 RID: 10502
		// (get) Token: 0x0600F341 RID: 62273 RVA: 0x0021B8B7 File Offset: 0x00219AB7
		public int Int32_0
		{
			get
			{
				if (this.Item_0 == null)
				{
					return 0;
				}
				return this.traderAssortmentControllerClass.SelectedItemBuyRestrictionMax - this.Item_0.BuyRestrictionCurrent;
			}
		}

		// Token: 0x17002907 RID: 10503
		// (get) Token: 0x0600F342 RID: 62274 RVA: 0x005DEDFC File Offset: 0x005DCFFC
		public int Int32_1
		{
			get
			{
				int result;
				if (!int.TryParse(this._quantity.text, out result))
				{
					return 0;
				}
				return result;
			}
		}

		// Token: 0x17002908 RID: 10504
		// (get) Token: 0x0600F343 RID: 62275 RVA: 0x0021B8DA File Offset: 0x00219ADA
		public bool AutoFillEnabled
		{
			get
			{
				return this._autoFillRequirements.isOn;
			}
		}

		// Token: 0x140003F6 RID: 1014
		// (add) Token: 0x0600F344 RID: 62276 RVA: 0x005DEE20 File Offset: 0x005DD020
		// (remove) Token: 0x0600F345 RID: 62277 RVA: 0x005DEE58 File Offset: 0x005DD058
		public event Action OnAutoFillChanged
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

		// Token: 0x0600F346 RID: 62278 RVA: 0x005DEE90 File Offset: 0x005DD090
		public void Awake()
		{
			this._quantity.onValueChanged.AddListener(new UnityAction<string>(this.method_8));
			this._autoButton.OnClick.AddListener(new UnityAction(this.method_9));
			this._autoFillRequirements.onValueChanged.AddListener(new UnityAction<bool>(this.method_10));
			this.updatableToggle_0 = this._autoButton.GetComponent<UpdatableToggle>();
		}

		// Token: 0x0600F347 RID: 62279 RVA: 0x005DEF04 File Offset: 0x005DD104
		public void Show(TraderAssortmentControllerClass traderAssortment, InventoryController inventoryController, StashGridClass userStashGrid, GClass937 autoExchange)
		{
			base.ShowGameObject();
			this.traderAssortmentControllerClass = traderAssortment;
			this.inventoryController_0 = inventoryController;
			this.stashGridClass = userStashGrid;
			this.gclass937_0 = autoExchange;
			this._autoFillRequirements.isOn = PlayerPrefHelperClass.GetBool("AutoFillRequirements", false);
			this.method_1();
			this.method_6(true);
			this.inventoryController_0.ExamineEvent += this.method_2;
			this.inventoryController_0.AddItemEvent += new Action<GEventArgs2>(this.method_3);
			this.inventoryController_0.RemoveItemEvent += new Action<GEventArgs3>(this.method_3);
			this.inventoryController_0.RefreshItemEvent += new Action<GEventArgs18>(this.method_3);
			this.UI.AddDisposable(new Action(this.method_11));
			this.UI.BindEvent(this.traderAssortmentControllerClass.SelectedItemChanged, new Action(this.method_1));
			this.UI.BindEvent(this.traderAssortmentControllerClass.ValidityChanged, new Action(this.method_0));
			this.UI.BindEvent(this.traderAssortmentControllerClass.QuantityChanged, new Action(this.method_12));
			this.UI.BindEvent(this.traderAssortmentControllerClass.TransactionChanged, new Action(this.method_13));
			this.method_0();
		}

		// Token: 0x0600F348 RID: 62280 RVA: 0x005DF058 File Offset: 0x005DD258
		public void method_0()
		{
			this._validSchemeWarning.SetActive(false);
			if (this.gclass937_0 == null)
			{
				return;
			}
			if (this.traderAssortmentControllerClass.IsValid)
			{
				return;
			}
			GClass937.GStruct62 gstruct;
			if (this.gclass937_0.CanPurchaseAssortmentWithAutoExchange(this.traderAssortmentControllerClass, out gstruct))
			{
				return;
			}
			this._validSchemeWarning.SetActive(true);
		}

		// Token: 0x0600F349 RID: 62281 RVA: 0x005DF0AC File Offset: 0x005DD2AC
		public void method_1()
		{
			GClass3822<GClass2571, TradingRequisitePanel> gclass = this.gclass3822_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			this._mainPart.gameObject.SetActive(this.Item_0 != null);
			this._noItemsSelectedPanel.gameObject.SetActive(this.Item_0 == null);
			if (this._mainPart.GetIsScrollActive())
			{
				this._mainPart.normalizedPosition = Vector2.one;
			}
			if (this._itemOnDisplay.gameObject.activeSelf)
			{
				this._itemOnDisplay.Close();
			}
			if (this.Item_0 != null)
			{
				this.method_4(this.Item_0);
				this.gclass3822_0 = new GClass3822<GClass2571, TradingRequisitePanel>(this.traderAssortmentControllerClass.CurrentRequisites, this._requisiteTemplate, this._requisitesContainer, new Action<GClass2571, TradingRequisitePanel>(this.method_14));
				LayoutRebuilder.ForceRebuildLayoutImmediate(this._requisitesContainer.RectTransform());
				this.method_5();
				if (this._autoFillRequirements.isOn)
				{
					this.method_7();
				}
			}
			else
			{
				this._itemOnDisplay.Show(null, true, true);
			}
			this.method_0();
		}

		// Token: 0x0600F34A RID: 62282 RVA: 0x0021B8E7 File Offset: 0x00219AE7
		public void method_2(GEventArgs6 examineArgs)
		{
			if (examineArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			Item item_ = this.Item_0;
			if (((item_ != null) ? item_.Id : null) == examineArgs.Item.Id)
			{
				this.method_4(this.Item_0);
			}
		}

		// Token: 0x0600F34B RID: 62283 RVA: 0x005DF1B8 File Offset: 0x005DD3B8
		public void method_3(EventArgs eventArgs)
		{
			GEventArgs1 geventArgs = eventArgs as GEventArgs1;
			if (geventArgs != null && geventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			if (this._autoFillRequirements.isOn)
			{
				this.method_7();
			}
		}

		// Token: 0x0600F34C RID: 62284 RVA: 0x005DF1EC File Offset: 0x005DD3EC
		public void method_4(Item selectedItem)
		{
			bool examined;
			string str = (examined = this.inventoryController_0.Examined(selectedItem)) ? selectedItem.ShortName.Localized(null) : "Unknown item".Localized(null);
			this._purchaseCaption.text = "Item to purchase".Localized(null) + ": " + str;
			this._itemOnDisplay.Show(selectedItem, true, examined);
			EventSystem.current.SetSelectedGameObject(this._quantity.gameObject, null);
			this._quantity.ActivateInputField();
			this._quantity.Select();
		}

		// Token: 0x0600F34D RID: 62285 RVA: 0x005DF280 File Offset: 0x005DD480
		public void method_5()
		{
			if (this.Item_0 == null)
			{
				return;
			}
			this._buyRestrictionWarning.SetActive(this.Boolean_0);
			if (this.Boolean_0)
			{
				if (this.Item_0.IsEmptyStack)
				{
					this._buyRestrictionLabel.text = "Item is out of stock".Localized(null);
				}
				else if (this.Item_0.BuyRestrictionCurrent < this.traderAssortmentControllerClass.SelectedItemBuyRestrictionMax)
				{
					this._buyRestrictionLabel.text = string.Format("This item is purchased in quantities of {0} pcs. (Max: {1}) limited for you in one restock".Localized(null), this.Item_0.BuyRestrictionCurrent.ToString(), this.traderAssortmentControllerClass.SelectedItemBuyRestrictionMax.ToString());
				}
				else
				{
					this._buyRestrictionLabel.text = "You have already bought the maximum amount of this item in the current restock.".Localized(null);
				}
			}
			bool flag = !this.Boolean_0 || this.Int32_0 > 0;
			this._quantity.gameObject.SetActive(flag);
			this.method_6(flag);
		}

		// Token: 0x0600F34E RID: 62286 RVA: 0x0021B923 File Offset: 0x00219B23
		public void method_6(bool state)
		{
			this._autoButton.Interactable = state;
			if (this.updatableToggle_0 != null)
			{
				this.updatableToggle_0.interactable = state;
			}
		}

		// Token: 0x0600F34F RID: 62287 RVA: 0x005DF374 File Offset: 0x005DD574
		public void method_7()
		{
			List<Item> source = this.stashGridClass.ContainedItems.SelectMany(new Func<KeyValuePair<Item, LocationInGrid>, IEnumerable<Item>>(BarterSchemePanel.Class3079.class3079_0.method_0)).ToList<Item>();
			TraderAssortmentControllerClass traderAssortmentControllerClass = this.traderAssortmentControllerClass;
			if (traderAssortmentControllerClass == null)
			{
				return;
			}
			List<GClass2571> currentRequisites = traderAssortmentControllerClass.CurrentRequisites;
			if (currentRequisites == null)
			{
				return;
			}
			currentRequisites.AutoFill(source.Where(new Func<Item, bool>(BarterSchemePanel.Class3079.class3079_0.method_1)), null);
		}

		// Token: 0x0600F350 RID: 62288 RVA: 0x0021B94B File Offset: 0x00219B4B
		public override void Close()
		{
			this.method_6(false);
			if (this.inventoryController_0 != null)
			{
				this.inventoryController_0.ExamineEvent -= this.method_2;
			}
			GClass3822<GClass2571, TradingRequisitePanel> gclass = this.gclass3822_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			base.Close();
		}

		// Token: 0x0600F352 RID: 62290 RVA: 0x0021B992 File Offset: 0x00219B92
		[CompilerGenerated]
		public void method_8(string x)
		{
			this.traderAssortmentControllerClass.CurrentQuantity = this.Int32_1;
		}

		// Token: 0x0600F353 RID: 62291 RVA: 0x0021B9A5 File Offset: 0x00219BA5
		[CompilerGenerated]
		public void method_9()
		{
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.ButtonBottomBarClick);
			this.method_7();
		}

		// Token: 0x0600F354 RID: 62292 RVA: 0x0021B9B8 File Offset: 0x00219BB8
		[CompilerGenerated]
		public void method_10(bool arg)
		{
			PlayerPrefHelperClass.SetBool("AutoFillRequirements", arg);
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600F355 RID: 62293 RVA: 0x005DF3F8 File Offset: 0x005DD5F8
		[CompilerGenerated]
		public void method_11()
		{
			this.inventoryController_0.ExamineEvent -= this.method_2;
			this.inventoryController_0.AddItemEvent -= new Action<GEventArgs2>(this.method_3);
			this.inventoryController_0.RemoveItemEvent -= new Action<GEventArgs3>(this.method_3);
			this.inventoryController_0.RefreshItemEvent -= new Action<GEventArgs18>(this.method_3);
		}

		// Token: 0x0600F356 RID: 62294 RVA: 0x005DF464 File Offset: 0x005DD664
		[CompilerGenerated]
		public void method_12()
		{
			this._quantity.SetTextWithoutNotify(this.traderAssortmentControllerClass.CurrentQuantity.ToString());
			if (this._autoFillRequirements.isOn)
			{
				this.method_7();
			}
			this.method_0();
		}

		// Token: 0x0600F357 RID: 62295 RVA: 0x005DF4A8 File Offset: 0x005DD6A8
		[CompilerGenerated]
		public void method_13()
		{
			bool transactionInProgress = this.traderAssortmentControllerClass.TransactionInProgress;
			this._canvasGroup.interactable = !transactionInProgress;
			this._canvasGroup.alpha = (transactionInProgress ? 0.3f : 1f);
			this._canvasGroup.blocksRaycasts = !transactionInProgress;
			this.method_5();
			if (this.Item_0 != null && !this.traderAssortmentControllerClass.TransactionInProgress)
			{
				this._quantity.text = Mathf.Min(this.Int32_1, this.Int32_0).ToString();
			}
			this.method_0();
		}

		// Token: 0x0600F358 RID: 62296 RVA: 0x0021B9D5 File Offset: 0x00219BD5
		[CompilerGenerated]
		public void method_14(GClass2571 anItem, TradingRequisitePanel view)
		{
			view.Show(anItem, this.traderAssortmentControllerClass);
		}

		// Token: 0x0400BA28 RID: 47656
		[SerializeField]
		private DefaultUIButton _autoButton;

		// Token: 0x0400BA29 RID: 47657
		[SerializeField]
		private CustomTextMeshProInputField _quantity;

		// Token: 0x0400BA2A RID: 47658
		[SerializeField]
		private CustomTextMeshProUGUI _purchaseCaption;

		// Token: 0x0400BA2B RID: 47659
		[SerializeField]
		private ItemOnGrid _itemOnDisplay;

		// Token: 0x0400BA2C RID: 47660
		[SerializeField]
		private GameObject _validSchemeWarning;

		// Token: 0x0400BA2D RID: 47661
		[SerializeField]
		private CustomTextMeshProUGUI _buyRestrictionLabel;

		// Token: 0x0400BA2E RID: 47662
		[SerializeField]
		private GameObject _buyRestrictionWarning;

		// Token: 0x0400BA2F RID: 47663
		[SerializeField]
		private TradingRequisitePanel _requisiteTemplate;

		// Token: 0x0400BA30 RID: 47664
		[SerializeField]
		private Transform _requisitesContainer;

		// Token: 0x0400BA31 RID: 47665
		[SerializeField]
		private ScrollRect _mainPart;

		// Token: 0x0400BA32 RID: 47666
		[SerializeField]
		private GameObject _noItemsSelectedPanel;

		// Token: 0x0400BA33 RID: 47667
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400BA34 RID: 47668
		[SerializeField]
		private UpdatableToggle _autoFillRequirements;

		// Token: 0x0400BA35 RID: 47669
		private UpdatableToggle updatableToggle_0;

		// Token: 0x0400BA36 RID: 47670
		private InventoryController inventoryController_0;

		// Token: 0x0400BA37 RID: 47671
		private GClass3822<GClass2571, TradingRequisitePanel> gclass3822_0;

		// Token: 0x0400BA38 RID: 47672
		private TraderAssortmentControllerClass traderAssortmentControllerClass;

		// Token: 0x0400BA39 RID: 47673
		private StashGridClass stashGridClass;

		// Token: 0x0400BA3A RID: 47674
		private GClass937 gclass937_0;

		// Token: 0x0400BA3B RID: 47675
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x020035D7 RID: 13783
		[CompilerGenerated]
		[Serializable]
		public class Class3079
		{
			// Token: 0x06014FBE RID: 85950 RVA: 0x0025BF27 File Offset: 0x0025A127
			public IEnumerable<Item> method_0(KeyValuePair<Item, LocationInGrid> x)
			{
				return x.Key.GetAllItems();
			}

			// Token: 0x06014FBF RID: 85951 RVA: 0x0025BF35 File Offset: 0x0025A135
			public bool method_1(Item item)
			{
				return item.IsExchangeable(true);
			}

			// Token: 0x04011B33 RID: 72499
			public static readonly BarterSchemePanel.Class3079 class3079_0 = new BarterSchemePanel.Class3079();

			// Token: 0x04011B34 RID: 72500
			public static Func<KeyValuePair<Item, LocationInGrid>, IEnumerable<Item>> func_0;

			// Token: 0x04011B35 RID: 72501
			public static Func<Item, bool> func_1;
		}
	}
}
