using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace EFT.Hideout
{
	// Token: 0x020013D0 RID: 5072
	public class ProduceView : ProduceViewBase<GClass2431, GClass2440>
	{
		// Token: 0x1400026E RID: 622
		// (add) Token: 0x0600A2EE RID: 41710 RVA: 0x004EA170 File Offset: 0x004E8370
		// (remove) Token: 0x0600A2EF RID: 41711 RVA: 0x004EA1A8 File Offset: 0x004E83A8
		public event Action<GClass2440> OnUpdateFavoriteSchemesList
		{
			[CompilerGenerated]
			add
			{
				Action<GClass2440> action = this.action_2;
				Action<GClass2440> action2;
				do
				{
					action2 = action;
					Action<GClass2440> value2 = (Action<GClass2440>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<GClass2440>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<GClass2440> action = this.action_2;
				Action<GClass2440> action2;
				do
				{
					action2 = action;
					Action<GClass2440> value2 = (Action<GClass2440>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<GClass2440>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17001821 RID: 6177
		// (get) Token: 0x0600A2F0 RID: 41712 RVA: 0x001E44DE File Offset: 0x001E26DE
		public override bool ShowItemsListWindow
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001822 RID: 6178
		// (get) Token: 0x0600A2F1 RID: 41713 RVA: 0x001E44E1 File Offset: 0x001E26E1
		// (set) Token: 0x0600A2F2 RID: 41714 RVA: 0x001E44E9 File Offset: 0x001E26E9
		public bool Boolean_0
		{
			get
			{
				return this.bool_2;
			}
			set
			{
				if (this.bool_2 == value)
				{
					return;
				}
				this.bool_2 = value;
				this.method_5();
			}
		}

		// Token: 0x17001823 RID: 6179
		// (set) Token: 0x0600A2F3 RID: 41715 RVA: 0x001E4502 File Offset: 0x001E2702
		public bool AnyItemsReady
		{
			set
			{
				if (this.bool_1 == value)
				{
					return;
				}
				this.bool_1 = value;
				this.method_5();
			}
		}

		// Token: 0x0600A2F4 RID: 41716 RVA: 0x001E451B File Offset: 0x001E271B
		public void Awake()
		{
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			this._expectedTimePanel.GetOrAddComponent<HoverTrigger>().Init(new Action<PointerEventData>(this.method_8), new Action<PointerEventData>(this.method_9));
		}

		// Token: 0x0600A2F5 RID: 41717 RVA: 0x004EA1E0 File Offset: 0x004E83E0
		public void method_1(bool isClick = false)
		{
			base.Scheme.FavoriteScheme = !base.Scheme.FavoriteScheme;
			this._favoriteButton.SetSelectedStatus(base.Scheme.FavoriteScheme);
			Action<GClass2440> action = this.action_2;
			if (action != null)
			{
				action(base.Scheme);
			}
			this.gclass3822_0.UpdateItems(new Action<HideoutProductionRequirementView>(ProduceView.Class1936.class1936_0.method_0));
		}

		// Token: 0x0600A2F6 RID: 41718 RVA: 0x004EA260 File Offset: 0x004E8460
		public void Show(ItemUiContext itemUiContext, InventoryController inventoryController, GClass2440 scheme, GClass2431 producer, Action<string> onStartProducing, Action<string> getProducedItems, bool availableFavorites)
		{
			ProduceView.Class1937 @class = new ProduceView.Class1937();
			@class.produceView_0 = this;
			base.Show(itemUiContext, inventoryController, scheme, producer, onStartProducing, getProducedItems);
			this._startButton.OnClick.AddListener(new UnityAction(this.method_3));
			this._restartButton.OnClick.AddListener(new UnityAction(@class.method_0));
			this._cancelButton.OnClick.AddListener(new UnityAction(@class.method_1));
			this._getItemsButton.OnClick.AddListener(new UnityAction(base.GetProducedItems));
			base.Producer.OnProduceStatusChanged += this.UpdateView;
			this.UI.AddDisposable(new Action(@class.method_2));
			Item hideoutSchemeItem = Singleton<ItemFactoryClass>.Instance.GetHideoutSchemeItem(base.Scheme.endProduct, base.Scheme._id, EOwnerType.HideoutProduction, false);
			if (hideoutSchemeItem is GInterface412)
			{
				hideoutSchemeItem.GetItemComponentsInChildren(true).First<RecodableComponent>().SetEncoded(base.Scheme.isEncoded);
			}
			this._favoriteButton.gameObject.SetActive(availableFavorites);
			if (availableFavorites)
			{
				this._favoriteButton.Show(new Action<bool>(this.method_1), null, null, true, 0);
				this._favoriteButton.SetSelectedStatus(scheme.FavoriteScheme);
				this.UI.AddDisposable<ComplementaryButton>(this._favoriteButton);
			}
			if (this._buyButton != null)
			{
				this._buyButton.Show(new Action<bool>(this.method_4), null, null, true, 0);
				this._buyButton.SetSelectedStatus(false);
				this._buyButton.SetTooltipMessages(new Func<string>(ProduceView.Class1936.class1936_0.method_1), new Func<string>(this.method_7));
				this.UI.AddDisposable<ComplementaryButton>(this._buyButton);
			}
			this._resultItemIconViewFactory.Show(hideoutSchemeItem, base.InventoryController, base.ItemUiContext);
			this.UI.AddDisposable<HideoutItemViewFactory>(this._resultItemIconViewFactory);
			this.method_2();
			if (!base.Scheme.HasRequirements)
			{
				return;
			}
			@class.allItems = Singleton<HideoutClass>.Instance.AllStashItems;
			this.Boolean_0 = true;
			this.gclass3822_0 = this.UI.AddViewList<ItemRequirement, HideoutProductionRequirementView>(base.Scheme.RequiredItems, this._requiredItemTemplate, this._requiredItemsContainer, new Action<ItemRequirement, HideoutProductionRequirementView>(@class.method_3));
			this.method_5();
		}

		// Token: 0x0600A2F7 RID: 41719 RVA: 0x004EA4D0 File Offset: 0x004E86D0
		public override void UpdateView()
		{
			if (this == null)
			{
				return;
			}
			base.UpdateView();
			this.method_2();
			if (this.gclass3822_0 == null)
			{
				return;
			}
			IEnumerable<Item> allStashItems = Singleton<HideoutClass>.Instance.AllStashItems;
			bool flag = true;
			foreach (KeyValuePair<ItemRequirement, HideoutProductionRequirementView> keyValuePair in this.gclass3822_0)
			{
				ItemRequirement itemRequirement;
				HideoutProductionRequirementView hideoutProductionRequirementView;
				keyValuePair.Deconstruct(out itemRequirement, out hideoutProductionRequirementView);
				ItemRequirement requirement = itemRequirement;
				HideoutProductionRequirementView hideoutProductionRequirementView2 = hideoutProductionRequirementView;
				hideoutProductionRequirementView2.Show(base.ItemUiContext, base.InventoryController, requirement, base.Scheme, allStashItems, base.Producer.CanStartByProductionCount());
				flag &= hideoutProductionRequirementView2.IsFulfilled;
			}
			this.Boolean_0 = flag;
			this.method_5();
		}

		// Token: 0x0600A2F8 RID: 41720 RVA: 0x004EA594 File Offset: 0x004E8794
		public void method_2()
		{
			this.AnyItemsReady = base.Producer.HasCompletedItems;
			bool flag = base.Producer.CompleteItemsStorage.GetItemsCount(base.Scheme._id) > 0;
			GClass2438 producingItem;
			bool flag2 = base.Producer.ProducingItems.TryGetValue(base.Scheme._id, out producingItem);
			bool flag3 = base.Producer.GetProductionState(base.Scheme._id) == EProductionState.Error;
			this._productionBackground.SetActive(flag2);
			if (!flag && !flag2 && (base.Producer.CanStartByProductionCount() || !base.Producer.IsWorking))
			{
				string text = TimeSpan.FromSeconds(base.Producer.CalculateProductionTime(base.Scheme)).TimeLeftShortFormat('\n');
				this._expectedTime.SetMonospaceText(text, true);
				this._productionPercentagesPanel.SetActive(false);
			}
			else
			{
				this._expectedTimePanel.SetActive(false);
				this._productionPercentagesPanel.SetActive(true);
				if (flag2)
				{
					this.method_6(producingItem);
				}
				else
				{
					this._productionPercentages.text = string.Empty;
				}
			}
			bool value = base.Producer.CanStartByProductionCount() || flag2 || flag;
			this._viewCanvas.SetUnlockStatus(value, false);
			this._getItemsButton.gameObject.SetActive(flag && !base.GettingItems);
			this._productionStatus.gameObject.SetActive(!flag && flag2);
			this._startButton.gameObject.SetActive(!flag && !flag2 && !flag3);
			this._loaderPanel.SetActive(base.GettingItems);
			this._resultItemIconViewFactory.ShowInfo(base.Scheme.count > 1 || base.Scheme.isCodeProduction, false);
			string text2;
			base.Producer.DecryptedCodeProductionStorage.TryGetValue(base.Scheme._id, out text2);
			if (base.Scheme.isCodeProduction)
			{
				this._resultItemIconViewFactory.SetCounterText(text2 ?? "*********");
				return;
			}
			this._resultItemIconViewFactory.SetCounterText(base.Scheme.count.ToString());
		}

		// Token: 0x0600A2F9 RID: 41721 RVA: 0x004EA7AC File Offset: 0x004E89AC
		public void method_3()
		{
			if (!this.Boolean_0)
			{
				return;
			}
			if (!base.Producer.CanStartByProductionCount())
			{
				return;
			}
			if (!base.Producer.CanStartScheme(base.Scheme))
			{
				return;
			}
			HideoutClass.Class404.Instance.LogInfo("Button StartProduction pressed | scheme {0} | area {1} | Can start {2}", new object[]
			{
				base.Scheme._id,
				base.Scheme.areaType,
				base.Producer.CanStart
			});
			HideoutClass.Class404.Instance.LogInfo("Producer data | any items ready: {0} | any items producing now: {1} | If any is true, we have a problem", new object[]
			{
				base.Producer.HasCompletedItems,
				base.Producer.ProducingItems.Any<KeyValuePair<string, GClass2438>>()
			});
			Singleton<HideoutClass>.Instance.StartSingleProduction(base.Scheme, new Action(this.method_10)).HandleExceptions();
		}

		// Token: 0x0600A2FA RID: 41722 RVA: 0x004EA890 File Offset: 0x004E8A90
		public void method_4(bool isClick = false)
		{
			ProduceView.Struct645 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.produceView_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<ProduceView.Struct645>(ref @struct);
		}

		// Token: 0x0600A2FB RID: 41723 RVA: 0x004EA8C8 File Offset: 0x004E8AC8
		public void method_5()
		{
			bool flag = this.bool_2 && base.Producer.CanStart && base.Producer.CanStartByProductionCount() && base.Producer.CanStartScheme(base.Scheme);
			string tooltip = string.Empty;
			if (!flag)
			{
				if (this.bool_1)
				{
					tooltip = "hideout/Take crafted items";
				}
				else if (!this.bool_2)
				{
					tooltip = "hideout/Requirements are not fulfilled";
				}
				else if (!base.Producer.CanStart || !base.Producer.CanStartScheme(base.Scheme))
				{
					tooltip = "hideout/Cannot start production without the fuel in Generator";
				}
			}
			this._startButton.SetDisabledTooltip(tooltip, false);
			this._startButton.Interactable = (flag && base.Producer.GetErrorsCountRaw() == 0);
			this._restartButton.Interactable = flag;
			this._restartButton.SetDisabledTooltip(tooltip, false);
			this._cancelButton.Interactable = true;
			bool flag2 = base.Scheme.RequiredItems.Any(new Func<ItemRequirement, bool>(ProduceView.Class1936.class1936_0.method_2));
			bool flag3 = !base.ItemUiContext.Session.RagFair.Disabled && base.ItemUiContext.Session.RagFair.Status != RagFairClass.ERagFairStatus.Banned;
			if (this._buyButton != null)
			{
				this._buyButton.SetUnlockStatus(flag3 && flag2);
			}
		}

		// Token: 0x0600A2FC RID: 41724 RVA: 0x004EAA30 File Offset: 0x004E8C30
		public void Update()
		{
			DateTime utcNow = EFTDateTimeClass.UtcNow;
			if ((utcNow - this.dateTime_0).TotalSeconds < 1.0)
			{
				return;
			}
			this.dateTime_0 = utcNow;
			GClass2438 producingItem;
			if (!base.Producer.ProducingItems.TryGetValue(base.Scheme._id, out producingItem))
			{
				return;
			}
			this.method_6(producingItem);
		}

		// Token: 0x0600A2FD RID: 41725 RVA: 0x004EAA94 File Offset: 0x004E8C94
		public void method_6(GClass2438 producingItem)
		{
			this._productionStatus.SetMonospaceText(ProduceView.string_0.Localized(null) + " (" + producingItem.EstimatedTimeInt.ToTimeString() + ")", true);
			this._productionPercentages.SetMonospaceText(string.Format("{0}%", Mathf.FloorToInt((float)producingItem.Progress * 100f)), true);
		}

		// Token: 0x0600A2FE RID: 41726 RVA: 0x004EAB00 File Offset: 0x004E8D00
		public string method_7()
		{
			bool flag = !base.ItemUiContext.Session.RagFair.Disabled && base.ItemUiContext.Session.RagFair.Status != RagFairClass.ERagFairStatus.Banned;
			bool flag2 = base.Scheme.RequiredItems.Any(new Func<ItemRequirement, bool>(ProduceView.Class1936.class1936_0.method_3));
			bool flag3 = base.Scheme.RequiredItems.Any(new Func<ItemRequirement, bool>(ProduceView.Class1936.class1936_0.method_4));
			if (!flag)
			{
				return "ragfair/Flea market is not available now";
			}
			if (flag2)
			{
				return string.Empty;
			}
			if (!flag3)
			{
				return "Hideout/Craft/HaveAllCraftItems";
			}
			return "Hideout/Craft/CantBuyFIRItems";
		}

		// Token: 0x0600A2FF RID: 41727 RVA: 0x004EABC4 File Offset: 0x004E8DC4
		public override void Close()
		{
			this.action_2 = null;
			this.simpleTooltip_0.Close();
			this._startButton.OnClick.RemoveAllListeners();
			this._restartButton.OnClick.RemoveAllListeners();
			this._cancelButton.OnClick.RemoveAllListeners();
			this._getItemsButton.OnClick.RemoveAllListeners();
			this.gclass3822_0 = null;
			base.Close();
		}

		// Token: 0x0600A302 RID: 41730 RVA: 0x004EAC30 File Offset: 0x004E8E30
		[CompilerGenerated]
		public void method_8(PointerEventData arg)
		{
			if (base.Producer.TimeReduction.ZeroOrNegative())
			{
				return;
			}
			this.simpleTooltip_0.Show(string.Format("Production time reduced by {0:0.##%}".Localized(null), base.Producer.TimeReduction), null, 0f, null);
		}

		// Token: 0x0600A303 RID: 41731 RVA: 0x001E4574 File Offset: 0x001E2774
		[CompilerGenerated]
		public void method_9(PointerEventData arg)
		{
			this.simpleTooltip_0.Close();
		}

		// Token: 0x0600A304 RID: 41732 RVA: 0x001E4581 File Offset: 0x001E2781
		[CompilerGenerated]
		public void method_10()
		{
			Action<string> onStartProducing = base.OnStartProducing;
			if (onStartProducing == null)
			{
				return;
			}
			onStartProducing(base.Scheme._id);
		}

		// Token: 0x04008463 RID: 33891
		private const int int_0 = 1;

		// Token: 0x04008464 RID: 33892
		private static readonly string string_0 = "hideout/" + EDetailsType.Producing.ToStringNoBox<EDetailsType>();

		// Token: 0x04008465 RID: 33893
		private const string string_1 = "*********";

		// Token: 0x04008466 RID: 33894
		[SerializeField]
		private CanvasGroup _viewCanvas;

		// Token: 0x04008467 RID: 33895
		[SerializeField]
		private HideoutProductionRequirementView _requiredItemTemplate;

		// Token: 0x04008468 RID: 33896
		[SerializeField]
		private Transform _requiredItemsContainer;

		// Token: 0x04008469 RID: 33897
		[SerializeField]
		private GameObject _expectedTimePanel;

		// Token: 0x0400846A RID: 33898
		[SerializeField]
		private TextMeshProUGUI _expectedTime;

		// Token: 0x0400846B RID: 33899
		[SerializeField]
		private GameObject _productionPercentagesPanel;

		// Token: 0x0400846C RID: 33900
		[SerializeField]
		private GameObject _productionBackground;

		// Token: 0x0400846D RID: 33901
		[SerializeField]
		private TextMeshProUGUI _productionPercentages;

		// Token: 0x0400846E RID: 33902
		[SerializeField]
		private HideoutItemViewFactory _resultItemIconViewFactory;

		// Token: 0x0400846F RID: 33903
		[SerializeField]
		private DefaultUIButton _startButton;

		// Token: 0x04008470 RID: 33904
		[SerializeField]
		private DefaultUIButton _getItemsButton;

		// Token: 0x04008471 RID: 33905
		[SerializeField]
		private ComplementaryButton _favoriteButton;

		// Token: 0x04008472 RID: 33906
		[SerializeField]
		private ComplementaryButton _buyButton;

		// Token: 0x04008473 RID: 33907
		[SerializeField]
		private TextMeshProUGUI _productionStatus;

		// Token: 0x04008474 RID: 33908
		[SerializeField]
		private GameObject _loaderPanel;

		// Token: 0x04008475 RID: 33909
		private GClass3822<ItemRequirement, HideoutProductionRequirementView> gclass3822_0;

		// Token: 0x04008476 RID: 33910
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x04008477 RID: 33911
		private bool bool_1;

		// Token: 0x04008478 RID: 33912
		private bool bool_2;

		// Token: 0x04008479 RID: 33913
		private DateTime dateTime_0;

		// Token: 0x0400847A RID: 33914
		[CompilerGenerated]
		private Action<GClass2440> action_2;

		// Token: 0x02002D96 RID: 11670
		[CompilerGenerated]
		[Serializable]
		public class Class1936
		{
			// Token: 0x0601340A RID: 78858 RVA: 0x002490AE File Offset: 0x002472AE
			public void method_0(HideoutProductionRequirementView val)
			{
				val.ValidateFavorite();
			}

			// Token: 0x0601340B RID: 78859 RVA: 0x002490B6 File Offset: 0x002472B6
			public string method_1()
			{
				return null;
			}

			// Token: 0x0601340C RID: 78860 RVA: 0x002490B9 File Offset: 0x002472B9
			public bool method_2(ItemRequirement x)
			{
				return !x.Fulfilled && !x.IsSpawnedInSession;
			}

			// Token: 0x0601340D RID: 78861 RVA: 0x002490CE File Offset: 0x002472CE
			public bool method_3(ItemRequirement x)
			{
				return !x.Fulfilled && !x.IsSpawnedInSession;
			}

			// Token: 0x0601340E RID: 78862 RVA: 0x002490E3 File Offset: 0x002472E3
			public bool method_4(ItemRequirement x)
			{
				return !x.Fulfilled && x.IsSpawnedInSession;
			}

			// Token: 0x0400FE42 RID: 65090
			public static readonly ProduceView.Class1936 class1936_0 = new ProduceView.Class1936();

			// Token: 0x0400FE43 RID: 65091
			public static Action<HideoutProductionRequirementView> action_0;

			// Token: 0x0400FE44 RID: 65092
			public static Func<string> func_0;

			// Token: 0x0400FE45 RID: 65093
			public static Func<ItemRequirement, bool> func_1;

			// Token: 0x0400FE46 RID: 65094
			public static Func<ItemRequirement, bool> func_2;

			// Token: 0x0400FE47 RID: 65095
			public static Func<ItemRequirement, bool> func_3;
		}

		// Token: 0x02002D97 RID: 11671
		[CompilerGenerated]
		public class Class1937
		{
			// Token: 0x06013410 RID: 78864 RVA: 0x002490FD File Offset: 0x002472FD
			public void method_0()
			{
				this.produceView_0.RestartProducing().HandleExceptions();
			}

			// Token: 0x06013411 RID: 78865 RVA: 0x0024910F File Offset: 0x0024730F
			public void method_1()
			{
				this.produceView_0.CancelProducing().HandleExceptions();
			}

			// Token: 0x06013412 RID: 78866 RVA: 0x00249121 File Offset: 0x00247321
			public void method_2()
			{
				this.produceView_0.Producer.OnProduceStatusChanged -= this.produceView_0.UpdateView;
			}

			// Token: 0x06013413 RID: 78867 RVA: 0x006BBA98 File Offset: 0x006B9C98
			public void method_3(ItemRequirement requirement, HideoutProductionRequirementView view)
			{
				view.Show(this.produceView_0.ItemUiContext, this.produceView_0.InventoryController, requirement, this.produceView_0.Scheme, this.allItems, this.produceView_0.Producer.CanStartByProductionCount());
				this.produceView_0.Boolean_0 = (this.produceView_0.Boolean_0 & view.IsFulfilled);
			}

			// Token: 0x0400FE48 RID: 65096
			public ProduceView produceView_0;

			// Token: 0x0400FE49 RID: 65097
			public IEnumerable<Item> allItems;
		}
	}
}
