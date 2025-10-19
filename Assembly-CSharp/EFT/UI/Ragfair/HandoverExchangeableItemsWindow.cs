using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.Trading;
using EFT.UI.DragAndDrop;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x0200207E RID: 8318
	public class HandoverExchangeableItemsWindow : HandoverSelectItemsWindow
	{
		// Token: 0x17002AE6 RID: 10982
		// (get) Token: 0x06010371 RID: 66417 RVA: 0x002284EF File Offset: 0x002266EF
		public TimeSpan TimeSpan_0
		{
			get
			{
				return this.dateTime_0 - EFTDateTimeClass.UtcNow;
			}
		}

		// Token: 0x06010372 RID: 66418 RVA: 0x00228501 File Offset: 0x00226701
		public override void Awake()
		{
			base.Awake();
			this._inputField.onValueChanged.AddListener(new UnityAction<string>(this.method_13));
			this._allItemsButton.onClick.AddListener(new UnityAction(this.method_15));
		}

		// Token: 0x06010373 RID: 66419 RVA: 0x0061B6D4 File Offset: 0x006198D4
		public Task<CustomizationClass> SelectItemsAsync(EExchangeableWindowType windowType, Dictionary<GInterface234, int> goods, bool displayInputField, Profile profile, InventoryController controller, Predicate<Item> allowedItemPredicate = null)
		{
			HandoverExchangeableItemsWindow.Class3425 @class = new HandoverExchangeableItemsWindow.Class3425();
			@class.source = new TaskCompletionSource<CustomizationClass>();
			@class.context = this.Show(windowType, goods, displayInputField, profile, controller, new Action<CustomizationClass>(@class.method_0), true, allowedItemPredicate);
			@class.context.OnDecline += @class.method_1;
			return @class.source.Task;
		}

		// Token: 0x06010374 RID: 66420 RVA: 0x0061B738 File Offset: 0x00619938
		public GClass3834 Show(EExchangeableWindowType windowType, Dictionary<GInterface234, int> goods, bool displayInputField, Profile profile, InventoryController controller, Action<CustomizationClass> acceptAction, bool canShowCloseButton, Predicate<Item> allowedItemPredicate = null)
		{
			HandoverExchangeableItemsWindow.Class3426 @class = new HandoverExchangeableItemsWindow.Class3426();
			@class.allowedItemPredicate = allowedItemPredicate;
			this.Goods = goods;
			this.dictionary_0 = new Dictionary<GInterface234, List<GClass2571>>();
			this.eexchangeableWindowType_0 = windowType;
			this.action_1 = acceptAction;
			foreach (GClass2571 gclass in this.list_1)
			{
				gclass.Clear();
			}
			this.list_2.Clear();
			profile.Inventory.Stash.GetAllAssembledItemsNonAlloc(this.list_2);
			profile.Inventory.QuestStashItems.GetAllAssembledItemsNonAlloc(this.list_2);
			profile.Inventory.QuestRaidItems.GetAllAssembledItemsNonAlloc(this.list_2);
			if (@class.allowedItemPredicate != null)
			{
				this.list_2.RemoveAll(new Predicate<Item>(@class.method_0));
			}
			this.hashSet_1.Clear();
			this.method_11();
			foreach (KeyValuePair<GInterface234, int> keyValuePair in this.Goods)
			{
				GInterface234 ginterface;
				int i;
				keyValuePair.Deconstruct(out ginterface, out i);
				GInterface234 ginterface2 = ginterface;
				List<GClass2571> list = new List<GClass2571>();
				this.dictionary_0.Add(ginterface2, list);
				foreach (IExchangeRequirement exchangeRequirement in ginterface2.Requirements)
				{
					HandoverExchangeableItemsWindow.Class3427 class2 = new HandoverExchangeableItemsWindow.Class3427();
					Item item = exchangeRequirement.Item;
					int level = 0;
					EDogtagExchangeSide side = EDogtagExchangeSide.Any;
					HandoverRequirement handoverRequirement = exchangeRequirement as HandoverRequirement;
					if (handoverRequirement == null)
					{
						ToolRequirement toolRequirement = exchangeRequirement as ToolRequirement;
						if (toolRequirement != null)
						{
							this.hashSet_1.Add(toolRequirement.TemplateId);
						}
					}
					else
					{
						level = handoverRequirement.Level;
						side = handoverRequirement.Side;
					}
					class2.requisite = new GClass2571(item, (double)exchangeRequirement.IntCount, level, side, exchangeRequirement.IsEncoded, exchangeRequirement.OnlyFunctional);
					GClass2571 gclass2 = this.list_1.FirstOrDefault(new Func<GClass2571, bool>(class2.method_0));
					if (gclass2 != null)
					{
						gclass2.Consume(class2.requisite);
					}
					else
					{
						this.list_1.Add(class2.requisite);
						class2.requisite.OnChangedFromInventory += this.method_10;
						list.Add(class2.requisite);
					}
				}
			}
			this.method_6();
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			this.ememberCategory_0 = (this.Goods.Any(new Func<KeyValuePair<GInterface234, int>, bool>(HandoverExchangeableItemsWindow.Class3424.class3424_0.method_1)) ? EMemberCategory.Default : EMemberCategory.Trader);
			this.dateTime_0 = this.Goods.Min(new Func<KeyValuePair<GInterface234, int>, DateTime>(HandoverExchangeableItemsWindow.Class3424.class3424_0.method_2));
			this.dictionary_1 = new Dictionary<GClass2571, HandoverRequirementBarterIcon>();
			if (displayInputField)
			{
				this._inputField.text = "1";
				TMP_Text maxCountLabel = this._maxCountLabel;
				string str = " / ";
				int i = this.Goods.Min(new Func<KeyValuePair<GInterface234, int>, int>(HandoverExchangeableItemsWindow.Class3424.class3424_0.method_3));
				maxCountLabel.text = str + i.ToString();
			}
			else
			{
				this._inputField.text = string.Empty;
				this._maxCountLabel.text = string.Empty;
			}
			if (this.eexchangeableWindowType_0 == EExchangeableWindowType.Hideout)
			{
				this._expirationLabel.text = string.Empty;
			}
			EExchangeableWindowType eexchangeableWindowType = this.eexchangeableWindowType_0;
			GClass3455 itemContext;
			string title;
			if (eexchangeableWindowType != EExchangeableWindowType.Ragfair)
			{
				if (eexchangeableWindowType != EExchangeableWindowType.Hideout)
				{
					throw new ArgumentOutOfRangeException();
				}
				itemContext = new GClass3455(EItemViewType.Hideout, this);
				title = "hideout/Handover".Localized(null);
			}
			else
			{
				itemContext = new GClass3455(EItemViewType.Ragfair, this);
				title = "ragfair/Handover ragfair".Localized(null);
			}
			base.Show(title, "ragfair/Items in stash selected:".Localized(null), profile, controller, itemContext, canShowCloseButton);
			if (this.ememberCategory_0 != EMemberCategory.Trader)
			{
				this.method_7();
				this.ienumerator_0 = this.StartBehaviourTimer(1f, true, new Action(this.method_7));
			}
			else
			{
				this._expirationLabel.text = string.Empty;
			}
			this._countPanel.gameObject.SetActive(!this.Goods.Any(new Func<KeyValuePair<GInterface234, int>, bool>(HandoverExchangeableItemsWindow.Class3424.class3424_0.method_4)) && displayInputField);
			this.UpdateItems(this.list_2);
			return base.WindowContext;
		}

		// Token: 0x06010375 RID: 66421 RVA: 0x0061BBD4 File Offset: 0x00619DD4
		public override void Accept()
		{
			CustomizationClass customizationClass = new CustomizationClass();
			foreach (KeyValuePair<GInterface234, List<GClass2571>> keyValuePair in this.dictionary_0)
			{
				GInterface234 ginterface;
				List<GClass2571> list;
				keyValuePair.Deconstruct(out ginterface, out list);
				GInterface234 ginterface2 = ginterface;
				IEnumerable<GClass2571> source = list;
				int count = this.Goods[ginterface2];
				List<GClass2358> items = source.SelectMany(new Func<GClass2571, IEnumerable<GClass2358>>(HandoverExchangeableItemsWindow.Class3424.class3424_0.method_5)).ToList<GClass2358>();
				customizationClass.Add(new GClass2362(ginterface2, count, items));
			}
			Action<CustomizationClass> action = this.action_1;
			if (action != null)
			{
				action(customizationClass);
			}
			if (!base.isActiveAndEnabled)
			{
				this.method_12();
			}
			base.Accept();
		}

		// Token: 0x06010376 RID: 66422 RVA: 0x0061BCA8 File Offset: 0x00619EA8
		public override void UpdateItems(IEnumerable<Item> playerItems)
		{
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			this.ClearSelectedList();
			GClass3822<GClass2571, HandoverRequirementBarterIcon> gclass = this.gclass3822_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			this.dictionary_1.Clear();
			this.gclass3822_0 = this.UI.AddViewList<GClass2571, HandoverRequirementBarterIcon>(this.list_1, this._barterIcon, this._barterContainer, new Action<GClass2571, HandoverRequirementBarterIcon>(this.method_16));
			this.icollection_0 = playerItems.Where(new Func<Item, bool>(this.method_17)).ToList<Item>();
			this.list_1.AutoFill(playerItems, new Predicate<Item>(this.method_4));
			this.icollection_1 = new List<Item>();
			using (List<GClass2571>.Enumerator enumerator = this.list_1.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					HandoverExchangeableItemsWindow.Class3429 @class = new HandoverExchangeableItemsWindow.Class3429();
					@class.requisite = enumerator.Current;
					if (!this.icollection_0.Any(new Func<Item, bool>(@class.method_0)))
					{
						this.icollection_1.Add(@class.requisite.RequiredItem.CloneItem(null));
					}
				}
			}
			base.UpdateItems(this.icollection_1.Concat(this.icollection_0));
			this.method_3();
			this.method_5();
		}

		// Token: 0x06010377 RID: 66423 RVA: 0x0061BDF4 File Offset: 0x00619FF4
		public void method_3()
		{
			foreach (ItemView itemView in base.GridView.GridItemViews)
			{
				GridItemView gridItemView = itemView as GridItemView;
				if (gridItemView != null && this.hashSet_1.Contains(itemView.Item.TemplateId))
				{
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this._toolMarker);
					gridItemView.AddCustomObjectToInfoPanel(gameObject.RectTransform(), Vector2.zero);
					gameObject.SetActive(true);
				}
			}
		}

		// Token: 0x06010378 RID: 66424 RVA: 0x00228541 File Offset: 0x00226741
		public override bool IsSelected(Item item)
		{
			return this.ItemsList.Contains(item);
		}

		// Token: 0x06010379 RID: 66425 RVA: 0x0061BE8C File Offset: 0x0061A08C
		public bool method_4(Item item)
		{
			string text;
			return this.IsActive(item, out text);
		}

		// Token: 0x0601037A RID: 66426 RVA: 0x0061BEA4 File Offset: 0x0061A0A4
		public override bool IsActive(Item item, out string tooltip)
		{
			tooltip = string.Empty;
			if (this.icollection_1.Contains(item))
			{
				tooltip = string.Format("<b>" + "Item {0} is not found in stash".Localized(null) + "</b>", item.ShortName.Localized(null));
				return false;
			}
			return this.icollection_0.Contains(item) && (this.ememberCategory_0 == EMemberCategory.Trader || RagFairClass.CanUseForBarterExchange(item, out tooltip));
		}

		// Token: 0x0601037B RID: 66427 RVA: 0x0061BF18 File Offset: 0x0061A118
		public void method_5()
		{
			List<Item> list = this.list_1.SelectMany(new Func<GClass2571, IEnumerable<Item>>(HandoverExchangeableItemsWindow.Class3424.class3424_0.method_7)).ToList<Item>();
			foreach (Item item in this.icollection_0)
			{
				if (list.Contains(item))
				{
					base.SelectView(item);
					this.ItemsList.Add(item);
				}
				else
				{
					base.DeselectView(item);
				}
			}
			this.SetAcceptActive(this.list_1.All(new Func<GClass2571, bool>(HandoverExchangeableItemsWindow.Class3424.class3424_0.method_9)));
			foreach (HandoverRequirementBarterIcon handoverRequirementBarterIcon in this.dictionary_1.Values)
			{
				handoverRequirementBarterIcon.UpdateView();
			}
		}

		// Token: 0x0601037C RID: 66428 RVA: 0x0022854F File Offset: 0x0022674F
		public override void AutoSelectButtonPressedHandler()
		{
			this.UpdateItems(this.list_2);
		}

		// Token: 0x0601037D RID: 66429 RVA: 0x0061C02C File Offset: 0x0061A22C
		public void method_6()
		{
			foreach (KeyValuePair<GInterface234, int> keyValuePair in this.Goods)
			{
				GInterface234 key = keyValuePair.Key;
				int value = keyValuePair.Value;
				foreach (GClass2571 gclass in this.dictionary_0[key])
				{
					gclass.Quantity = (key.SellInOnePiece ? 1 : value);
				}
			}
		}

		// Token: 0x0601037E RID: 66430 RVA: 0x0061C0DC File Offset: 0x0061A2DC
		public void method_7()
		{
			if (this.TimeSpan_0.TotalSeconds <= 0.0)
			{
				this.Close();
				return;
			}
			this._expirationLabel.text = this.TimeSpan_0.RagfairDateFormatLong();
		}

		// Token: 0x0601037F RID: 66431 RVA: 0x0061C120 File Offset: 0x0061A320
		public override void TrySelectItemToHandover(Item item)
		{
			if (!this.method_4(item))
			{
				return;
			}
			if (this.list_1.IsPreparedForTrade(item))
			{
				this.method_9(item);
			}
			else
			{
				this.method_8(item);
			}
			this.SetAcceptActive(this.list_1.All(new Func<GClass2571, bool>(HandoverExchangeableItemsWindow.Class3424.class3424_0.method_10)));
		}

		// Token: 0x06010380 RID: 66432 RVA: 0x0061C188 File Offset: 0x0061A388
		public void method_8(Item item)
		{
			HandoverExchangeableItemsWindow.Class3430 @class = new HandoverExchangeableItemsWindow.Class3430();
			@class.item = item;
			if (this.list_1.IsPreparedForTrade(@class.item))
			{
				return;
			}
			List<GClass2571> list = this.list_1.Where(new Func<GClass2571, bool>(@class.method_0)).OrderByDescending(new Func<GClass2571, int>(HandoverExchangeableItemsWindow.Class3424.class3424_0.method_11)).ThenBy(new Func<GClass2571, int>(HandoverExchangeableItemsWindow.Class3424.class3424_0.method_12)).ToList<GClass2571>();
			if (list.Count == 0)
			{
				return;
			}
			GClass2571 gclass = list[0];
			gclass.PrepareItem(@class.item);
			this.dictionary_1[gclass].UpdateView();
			base.SelectView(@class.item);
			this.ItemsList.Add(@class.item);
		}

		// Token: 0x06010381 RID: 66433 RVA: 0x0061C268 File Offset: 0x0061A468
		public void method_9(Item item)
		{
			HandoverExchangeableItemsWindow.Class3431 @class = new HandoverExchangeableItemsWindow.Class3431();
			@class.item = item;
			GClass2571 gclass = this.list_1.Find(new Predicate<GClass2571>(@class.method_0));
			if (gclass == null)
			{
				return;
			}
			gclass.RemoveItem(@class.item);
			if (base.isActiveAndEnabled)
			{
				this.dictionary_1[gclass].UpdateView();
				base.DeselectView(@class.item);
			}
			this.ItemsList.Remove(@class.item);
		}

		// Token: 0x06010382 RID: 66434 RVA: 0x0061C2E4 File Offset: 0x0061A4E4
		public override void ClearSelectedList()
		{
			for (int i = this.ItemsList.Count - 1; i >= 0; i--)
			{
				this.method_9(this.ItemsList[i]);
			}
			base.ClearSelectedList();
		}

		// Token: 0x06010383 RID: 66435 RVA: 0x0022855D File Offset: 0x0022675D
		public void method_10()
		{
			this.method_5();
		}

		// Token: 0x06010384 RID: 66436 RVA: 0x0061C324 File Offset: 0x0061A524
		public void method_11()
		{
			foreach (GClass2571 gclass in this.list_1)
			{
				gclass.OnChangedFromInventory -= this.method_10;
				gclass.Clear();
			}
			this.list_1.Clear();
		}

		// Token: 0x06010385 RID: 66437 RVA: 0x00228565 File Offset: 0x00226765
		public void method_12()
		{
			this.ClearSelectedList();
			this.method_11();
			if (this.ememberCategory_0 != EMemberCategory.Trader)
			{
				this.StopBehaviourTimer(ref this.ienumerator_0);
			}
			Dictionary<GClass2571, HandoverRequirementBarterIcon> dictionary = this.dictionary_1;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			this.action_1 = null;
		}

		// Token: 0x06010386 RID: 66438 RVA: 0x002285A0 File Offset: 0x002267A0
		public override void Close()
		{
			this.method_12();
			base.Close();
		}

		// Token: 0x06010388 RID: 66440 RVA: 0x002285ED File Offset: 0x002267ED
		[CompilerGenerated]
		public void method_13(string arg)
		{
			if (!base.gameObject.activeSelf)
			{
				return;
			}
			GClass942.RagfairValidation(arg, this._inputField, ref this.Goods, new Action<bool>(this.SetAcceptActive), new Action(this.method_14));
		}

		// Token: 0x06010389 RID: 66441 RVA: 0x00228628 File Offset: 0x00226828
		[CompilerGenerated]
		public void method_14()
		{
			this.method_6();
			this.UpdateItems(this.list_2);
		}

		// Token: 0x0601038A RID: 66442 RVA: 0x0061C394 File Offset: 0x0061A594
		[CompilerGenerated]
		public void method_15()
		{
			int num = this.Goods.Min(new Func<KeyValuePair<GInterface234, int>, int>(HandoverExchangeableItemsWindow.Class3424.class3424_0.method_0));
			this._inputField.text = num.ToString();
		}

		// Token: 0x0601038B RID: 66443 RVA: 0x0022863C File Offset: 0x0022683C
		[CompilerGenerated]
		public void method_16(GClass2571 requisite, HandoverRequirementBarterIcon panel)
		{
			panel.Show(requisite, this.simpleTooltip_0);
			this.dictionary_1.Add(requisite, panel);
		}

		// Token: 0x0601038C RID: 66444 RVA: 0x0061C3E0 File Offset: 0x0061A5E0
		[CompilerGenerated]
		public bool method_17(Item item)
		{
			HandoverExchangeableItemsWindow.Class3428 @class = new HandoverExchangeableItemsWindow.Class3428();
			@class.item = item;
			return this.list_1.Any(new Func<GClass2571, bool>(@class.method_0));
		}

		// Token: 0x0400C720 RID: 50976
		[SerializeField]
		private HandoverRequirementBarterIcon _barterIcon;

		// Token: 0x0400C721 RID: 50977
		[SerializeField]
		private RectTransform _barterContainer;

		// Token: 0x0400C722 RID: 50978
		[SerializeField]
		private TextMeshProUGUI _expirationLabel;

		// Token: 0x0400C723 RID: 50979
		[SerializeField]
		private TMP_InputField _inputField;

		// Token: 0x0400C724 RID: 50980
		[SerializeField]
		private TextMeshProUGUI _maxCountLabel;

		// Token: 0x0400C725 RID: 50981
		[SerializeField]
		private Button _allItemsButton;

		// Token: 0x0400C726 RID: 50982
		[SerializeField]
		private GameObject _countPanel;

		// Token: 0x0400C727 RID: 50983
		[SerializeField]
		private GameObject _toolMarker;

		// Token: 0x0400C728 RID: 50984
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400C729 RID: 50985
		[NonSerialized]
		public Dictionary<GInterface234, int> Goods;

		// Token: 0x0400C72A RID: 50986
		private Dictionary<GInterface234, List<GClass2571>> dictionary_0;

		// Token: 0x0400C72B RID: 50987
		private Dictionary<GClass2571, HandoverRequirementBarterIcon> dictionary_1;

		// Token: 0x0400C72C RID: 50988
		private GClass3822<GClass2571, HandoverRequirementBarterIcon> gclass3822_0;

		// Token: 0x0400C72D RID: 50989
		private List<GClass2571> list_1 = new List<GClass2571>();

		// Token: 0x0400C72E RID: 50990
		private Action<CustomizationClass> action_1;

		// Token: 0x0400C72F RID: 50991
		private List<Item> list_2 = new List<Item>();

		// Token: 0x0400C730 RID: 50992
		private EMemberCategory ememberCategory_0;

		// Token: 0x0400C731 RID: 50993
		private EExchangeableWindowType eexchangeableWindowType_0;

		// Token: 0x0400C732 RID: 50994
		private DateTime dateTime_0;

		// Token: 0x0400C733 RID: 50995
		private IEnumerator ienumerator_0;

		// Token: 0x0400C734 RID: 50996
		private readonly HashSet<string> hashSet_1 = new HashSet<string>();

		// Token: 0x0400C735 RID: 50997
		private ICollection<Item> icollection_0 = new List<Item>();

		// Token: 0x0400C736 RID: 50998
		private ICollection<Item> icollection_1 = new List<Item>();

		// Token: 0x020037D8 RID: 14296
		[CompilerGenerated]
		[Serializable]
		public class Class3424
		{
			// Token: 0x06015610 RID: 87568 RVA: 0x0026093B File Offset: 0x0025EB3B
			public int method_0(KeyValuePair<GInterface234, int> x)
			{
				return x.Key.CurrentItemCount;
			}

			// Token: 0x06015611 RID: 87569 RVA: 0x00260949 File Offset: 0x0025EB49
			public bool method_1(KeyValuePair<GInterface234, int> x)
			{
				return x.Key.MemberType != EMemberCategory.Trader;
			}

			// Token: 0x06015612 RID: 87570 RVA: 0x0026095D File Offset: 0x0025EB5D
			public DateTime method_2(KeyValuePair<GInterface234, int> x)
			{
				return x.Key.EndTime;
			}

			// Token: 0x06015613 RID: 87571 RVA: 0x0026096B File Offset: 0x0025EB6B
			public int method_3(KeyValuePair<GInterface234, int> x)
			{
				return x.Key.CurrentItemCount;
			}

			// Token: 0x06015614 RID: 87572 RVA: 0x00260979 File Offset: 0x0025EB79
			public bool method_4(KeyValuePair<GInterface234, int> x)
			{
				return x.Key.SellInOnePiece;
			}

			// Token: 0x06015615 RID: 87573 RVA: 0x00260987 File Offset: 0x0025EB87
			public IEnumerable<GClass2358> method_5(GClass2571 requisite)
			{
				return requisite.PreparedItems.Select(new Func<TradingItemReference, GClass2358>(HandoverExchangeableItemsWindow.Class3424.class3424_0.method_6));
			}

			// Token: 0x06015616 RID: 87574 RVA: 0x002609B3 File Offset: 0x0025EBB3
			public GClass2358 method_6(TradingItemReference reference)
			{
				return reference.AsItemReference();
			}

			// Token: 0x06015617 RID: 87575 RVA: 0x002609BB File Offset: 0x0025EBBB
			public IEnumerable<Item> method_7(GClass2571 x)
			{
				return x.PreparedItems.Select(new Func<TradingItemReference, Item>(HandoverExchangeableItemsWindow.Class3424.class3424_0.method_8));
			}

			// Token: 0x06015618 RID: 87576 RVA: 0x002609E7 File Offset: 0x0025EBE7
			public Item method_8(TradingItemReference itemReference)
			{
				return itemReference.Item;
			}

			// Token: 0x06015619 RID: 87577 RVA: 0x002609EF File Offset: 0x0025EBEF
			public bool method_9(GClass2571 x)
			{
				return x.Enough;
			}

			// Token: 0x0601561A RID: 87578 RVA: 0x002609F7 File Offset: 0x0025EBF7
			public bool method_10(GClass2571 x)
			{
				return x.Enough;
			}

			// Token: 0x0601561B RID: 87579 RVA: 0x002609FF File Offset: 0x0025EBFF
			public int method_11(GClass2571 requisite)
			{
				return requisite.Level;
			}

			// Token: 0x0601561C RID: 87580 RVA: 0x00260A07 File Offset: 0x0025EC07
			public int method_12(GClass2571 requisite)
			{
				return requisite.RequiredItemsCount;
			}

			// Token: 0x040121F6 RID: 74230
			public static readonly HandoverExchangeableItemsWindow.Class3424 class3424_0 = new HandoverExchangeableItemsWindow.Class3424();

			// Token: 0x040121F7 RID: 74231
			public static Func<KeyValuePair<GInterface234, int>, int> func_0;

			// Token: 0x040121F8 RID: 74232
			public static Func<KeyValuePair<GInterface234, int>, bool> func_1;

			// Token: 0x040121F9 RID: 74233
			public static Func<KeyValuePair<GInterface234, int>, DateTime> func_2;

			// Token: 0x040121FA RID: 74234
			public static Func<KeyValuePair<GInterface234, int>, int> func_3;

			// Token: 0x040121FB RID: 74235
			public static Func<KeyValuePair<GInterface234, int>, bool> func_4;

			// Token: 0x040121FC RID: 74236
			public static Func<TradingItemReference, GClass2358> func_5;

			// Token: 0x040121FD RID: 74237
			public static Func<GClass2571, IEnumerable<GClass2358>> func_6;

			// Token: 0x040121FE RID: 74238
			public static Func<TradingItemReference, Item> func_7;

			// Token: 0x040121FF RID: 74239
			public static Func<GClass2571, IEnumerable<Item>> func_8;

			// Token: 0x04012200 RID: 74240
			public static Func<GClass2571, bool> func_9;

			// Token: 0x04012201 RID: 74241
			public static Func<GClass2571, bool> func_10;

			// Token: 0x04012202 RID: 74242
			public static Func<GClass2571, int> func_11;

			// Token: 0x04012203 RID: 74243
			public static Func<GClass2571, int> func_12;
		}

		// Token: 0x020037D9 RID: 14297
		[CompilerGenerated]
		public class Class3425
		{
			// Token: 0x0601561E RID: 87582 RVA: 0x00260A17 File Offset: 0x0025EC17
			public void method_0(CustomizationClass acceptResult)
			{
				this.source.SetResult(acceptResult);
			}

			// Token: 0x0601561F RID: 87583 RVA: 0x00260A25 File Offset: 0x0025EC25
			public void method_1()
			{
				this.source.SetResult(null);
				this.context.OnDecline -= this.method_1;
			}

			// Token: 0x04012204 RID: 74244
			public TaskCompletionSource<CustomizationClass> source;

			// Token: 0x04012205 RID: 74245
			public GClass3834 context;
		}

		// Token: 0x020037DA RID: 14298
		[CompilerGenerated]
		public class Class3426
		{
			// Token: 0x06015621 RID: 87585 RVA: 0x00260A52 File Offset: 0x0025EC52
			public bool method_0(Item x)
			{
				return !this.allowedItemPredicate(x);
			}

			// Token: 0x04012206 RID: 74246
			public Predicate<Item> allowedItemPredicate;
		}

		// Token: 0x020037DB RID: 14299
		[CompilerGenerated]
		public class Class3427
		{
			// Token: 0x06015623 RID: 87587 RVA: 0x00260A6B File Offset: 0x0025EC6B
			public bool method_0(GClass2571 r)
			{
				return r.IsEqual(this.requisite);
			}

			// Token: 0x04012207 RID: 74247
			public GClass2571 requisite;
		}

		// Token: 0x020037DC RID: 14300
		[CompilerGenerated]
		public class Class3428
		{
			// Token: 0x06015625 RID: 87589 RVA: 0x00260A81 File Offset: 0x0025EC81
			public bool method_0(GClass2571 requisite)
			{
				return requisite.IsRequired(this.item);
			}

			// Token: 0x04012208 RID: 74248
			public Item item;
		}

		// Token: 0x020037DD RID: 14301
		[CompilerGenerated]
		public class Class3429
		{
			// Token: 0x06015627 RID: 87591 RVA: 0x00260A97 File Offset: 0x0025EC97
			public bool method_0(Item item)
			{
				return this.requisite.IsRequired(item);
			}

			// Token: 0x04012209 RID: 74249
			public GClass2571 requisite;
		}

		// Token: 0x020037DE RID: 14302
		[CompilerGenerated]
		public class Class3430
		{
			// Token: 0x06015629 RID: 87593 RVA: 0x00260AAD File Offset: 0x0025ECAD
			public bool method_0(GClass2571 requisite)
			{
				return !requisite.Enough && requisite.IsRequired(this.item);
			}

			// Token: 0x0401220A RID: 74250
			public Item item;
		}

		// Token: 0x020037DF RID: 14303
		[CompilerGenerated]
		public class Class3431
		{
			// Token: 0x0601562B RID: 87595 RVA: 0x00260ACD File Offset: 0x0025ECCD
			public bool method_0(GClass2571 requisite)
			{
				return requisite.IsPreparedForTrade(this.item);
			}

			// Token: 0x0401220B RID: 74251
			public Item item;
		}
	}
}
