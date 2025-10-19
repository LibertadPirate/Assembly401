using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace EFT.Hideout
{
	// Token: 0x020013E5 RID: 5093
	public class ScavCaseView : ProduceViewBase<GClass2436, GClass2441>
	{
		// Token: 0x1700185A RID: 6234
		// (get) Token: 0x0600A3CC RID: 41932 RVA: 0x001E4C00 File Offset: 0x001E2E00
		public override bool ShowItemsListWindow
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700185B RID: 6235
		// (get) Token: 0x0600A3CD RID: 41933 RVA: 0x001E4C03 File Offset: 0x001E2E03
		// (set) Token: 0x0600A3CE RID: 41934 RVA: 0x001E4C0B File Offset: 0x001E2E0B
		public bool Boolean_0
		{
			get
			{
				return this.bool_1;
			}
			set
			{
				if (this.bool_1 == value)
				{
					return;
				}
				this.bool_1 = value;
				this.method_4();
			}
		}

		// Token: 0x1700185C RID: 6236
		// (set) Token: 0x0600A3CF RID: 41935 RVA: 0x001E4C24 File Offset: 0x001E2E24
		public bool AnyItemsReady
		{
			set
			{
				if (this.bool_2 == value)
				{
					return;
				}
				this.bool_2 = value;
				this.method_4();
			}
		}

		// Token: 0x0600A3D0 RID: 41936 RVA: 0x004EC894 File Offset: 0x004EAA94
		public void Awake()
		{
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			this.multiLineTooltip_0 = ItemUiContext.Instance.MultiLineTooltip;
			HoverTrigger orAddComponent = this._resultItemImage.GetOrAddComponent<HoverTrigger>();
			HoverTrigger orAddComponent2 = this._timerPanel.GetOrAddComponent<HoverTrigger>();
			orAddComponent2.OnHoverStart += this.method_6;
			orAddComponent2.OnHoverEnd += this.method_7;
			orAddComponent.Init(new Action<PointerEventData>(this.method_8), new Action<PointerEventData>(this.method_9));
		}

		// Token: 0x0600A3D1 RID: 41937 RVA: 0x004EC918 File Offset: 0x004EAB18
		public new void Show(ItemUiContext itemUiContext, InventoryController inventoryController, GClass2441 scheme, GClass2436 producer, Action<string> onStartProducing, Action<string> getProducedItems)
		{
			ScavCaseView.Class1955 @class = new ScavCaseView.Class1955();
			@class.scavCaseView_0 = this;
			@class.itemUiContext = itemUiContext;
			@class.inventoryController = inventoryController;
			base.Show(@class.itemUiContext, @class.inventoryController, scheme, producer, onStartProducing, getProducedItems);
			this._startButton.OnClick.AddListener(new UnityAction(@class.method_0));
			this._getItemsButton.OnClick.AddListener(new UnityAction(base.GetProducedItems));
			this.method_2();
			if (!base.Scheme.HasRequirements)
			{
				return;
			}
			@class.allItems = Singleton<HideoutClass>.Instance.GetAvailableItemsByFilter<Item>(null, null, false).ToList<Item>();
			this.Boolean_0 = true;
			this.gclass3843_0 = this.method_1(base.Scheme);
			this.gclass3822_0 = this.UI.AddViewList<ItemRequirement, HideoutProductionRequirementView>(base.Scheme.RequiredItems, this._requiredItemTemplate, this._requiredItemsContainer, new Action<ItemRequirement, HideoutProductionRequirementView>(@class.method_1));
			this.method_4();
		}

		// Token: 0x0600A3D2 RID: 41938 RVA: 0x004ECA10 File Offset: 0x004EAC10
		public GClass3843 method_1(ProductionBuildAbstractClass scheme)
		{
			if (scheme.SchemeOwnerType != EOwnerType.ScavCase)
			{
				return null;
			}
			GClass3843 gclass = null;
			Requirement[] requirements = scheme.requirements;
			for (int i = 0; i < requirements.Length; i++)
			{
				ItemRequirement itemRequirement = requirements[i] as ItemRequirement;
				ECurrencyType currencyType;
				if (itemRequirement != null && GClass3130.TryGetCurrencyType(itemRequirement.TemplateId, out currencyType))
				{
					if (gclass != null)
					{
						Debug.LogError("More than 1 requirement is eligible for charisma discount in this scheme. The tooltip will only display last one");
						return gclass;
					}
					gclass = new GClass3843(currencyType, ECharismaDiscountType.ScavCaseCharismaDiscount, itemRequirement.BaseCount, itemRequirement.IntCount, itemRequirement.UserItemsCount, "");
				}
			}
			return gclass;
		}

		// Token: 0x0600A3D3 RID: 41939 RVA: 0x004ECA90 File Offset: 0x004EAC90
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
			List<Item> allItems = Singleton<HideoutClass>.Instance.GetAvailableItemsByFilter<Item>(null, null, false).ToList<Item>();
			bool flag = true;
			foreach (KeyValuePair<ItemRequirement, HideoutProductionRequirementView> keyValuePair in this.gclass3822_0)
			{
				ItemRequirement itemRequirement;
				HideoutProductionRequirementView hideoutProductionRequirementView;
				keyValuePair.Deconstruct(out itemRequirement, out hideoutProductionRequirementView);
				ItemRequirement requirement = itemRequirement;
				HideoutProductionRequirementView hideoutProductionRequirementView2 = hideoutProductionRequirementView;
				hideoutProductionRequirementView2.Show(base.ItemUiContext, base.InventoryController, requirement, base.Scheme, allItems, base.Producer.CanStartByProductionCount());
				flag &= hideoutProductionRequirementView2.IsFulfilled;
			}
			this.Boolean_0 = flag;
			this.method_4();
		}

		// Token: 0x0600A3D4 RID: 41940 RVA: 0x004ECB5C File Offset: 0x004EAD5C
		public void method_2()
		{
			this.AnyItemsReady = base.Producer.HasCompletedItems;
			bool flag = base.Producer.CompleteItemsStorage.GetItemsCount(base.Scheme._id) > 0;
			GClass2438 producingItem;
			bool flag2 = base.Producer.ProducingItems.TryGetValue(base.Scheme._id, out producingItem);
			if (base.Producer.ProducingItems.Any<KeyValuePair<string, GClass2438>>() || flag)
			{
				if (flag2)
				{
					this.method_5(producingItem);
				}
				else
				{
					this._productionPercentages.text = string.Empty;
				}
			}
			else
			{
				this._expectedTime.SetMonospaceText(new TimeSpan(0, 0, (int)base.Producer.CalculateProductionTime(base.Scheme)).TimeLeftShortFormat(' '), true);
			}
			this._productionPercentagesPanel.SetActive(flag || flag2);
			this._expectedTimePanel.SetActive(base.Producer.CanStartByProductionCount() && !flag2 && !flag);
			this._canvasGroup.SetUnlockStatus(base.Producer.CanStartByProductionCount() || flag2 || flag, true);
			this._productionBackground.SetActive(flag2);
			this._loaderPanel.SetActive(base.GettingItems);
			this._getItemsButton.gameObject.SetActive(flag && !base.GettingItems);
			this._productionStatus.gameObject.SetActive(!flag && flag2);
			this._startButton.gameObject.SetActive(!flag && !flag2);
			this._resultItemImage.SetActive(flag);
		}

		// Token: 0x0600A3D5 RID: 41941 RVA: 0x004ECCD8 File Offset: 0x004EAED8
		public Task method_3()
		{
			ScavCaseView.Struct655 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.scavCaseView_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ScavCaseView.Struct655>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A3D6 RID: 41942 RVA: 0x004ECD1C File Offset: 0x004EAF1C
		public void method_4()
		{
			bool flag = this.bool_1 && base.Producer.CanStart && base.Producer.CanStartByProductionCount();
			string tooltip = string.Empty;
			if (!flag)
			{
				if (!this.bool_1)
				{
					tooltip = "hideout/Requirements are not fulfilled";
				}
				else if (this.bool_2)
				{
					tooltip = "hideout/Take crafted items";
				}
				else if (!base.Producer.CanStart)
				{
					tooltip = "hideout/Cannot start production without the fuel in Generator";
				}
			}
			this._startButton.SetDisabledTooltip(tooltip, false);
			this._startButton.Interactable = flag;
		}

		// Token: 0x0600A3D7 RID: 41943 RVA: 0x004ECDA4 File Offset: 0x004EAFA4
		public void Update()
		{
			DateTime utcNow = EFTDateTimeClass.UtcNow;
			if ((utcNow - this.dateTime_0).TotalSeconds < 0.5)
			{
				return;
			}
			this.dateTime_0 = utcNow;
			GClass2438 producingItem;
			if (!base.Producer.ProducingItems.TryGetValue(base.Scheme._id, out producingItem))
			{
				return;
			}
			this.method_5(producingItem);
		}

		// Token: 0x0600A3D8 RID: 41944 RVA: 0x004ECE08 File Offset: 0x004EB008
		public void method_5(GClass2438 producingItem)
		{
			this._productionStatus.SetMonospaceText(ScavCaseView.string_0.Localized(null) + " (" + producingItem.EstimatedTimeInt.ToTimeString() + ")", true);
			this._productionPercentages.SetMonospaceText(string.Format("{0}%", Mathf.FloorToInt((float)producingItem.Progress * 100f)), true);
		}

		// Token: 0x0600A3D9 RID: 41945 RVA: 0x004ECE74 File Offset: 0x004EB074
		public override void Close()
		{
			this._startButton.OnClick.RemoveAllListeners();
			this._getItemsButton.OnClick.RemoveAllListeners();
			this.gclass3822_0 = null;
			if (this.simpleTooltip_0 != null)
			{
				this.simpleTooltip_0.Close();
			}
			if (this.multiLineTooltip_0 != null)
			{
				this.multiLineTooltip_0.Close();
			}
			base.Close();
		}

		// Token: 0x0600A3DC RID: 41948 RVA: 0x001E4C5C File Offset: 0x001E2E5C
		[CompilerGenerated]
		public void method_6(PointerEventData arg)
		{
			if (this.gclass3843_0 != null)
			{
				this.multiLineTooltip_0.Show(this.gclass3843_0);
			}
		}

		// Token: 0x0600A3DD RID: 41949 RVA: 0x001E4C77 File Offset: 0x001E2E77
		[CompilerGenerated]
		public void method_7(PointerEventData arg)
		{
			if (this.multiLineTooltip_0 != null && this.multiLineTooltip_0.isActiveAndEnabled)
			{
				this.multiLineTooltip_0.Close();
			}
		}

		// Token: 0x0600A3DE RID: 41950 RVA: 0x004ECEE0 File Offset: 0x004EB0E0
		[CompilerGenerated]
		public void method_8(PointerEventData arg)
		{
			int min = base.Producer.CompleteItemsCount.Min;
			int max = base.Producer.CompleteItemsCount.Max;
			string text = (min == max) ? string.Format("{0} item(s)".Localized(null), min) : string.Format("from {0} to {1} items".Localized(null), min, max);
			this.simpleTooltip_0.Show(text, null, 0f, null);
		}

		// Token: 0x0600A3DF RID: 41951 RVA: 0x001E4C9F File Offset: 0x001E2E9F
		[CompilerGenerated]
		public void method_9(PointerEventData arg)
		{
			this.simpleTooltip_0.Close();
		}

		// Token: 0x040084EB RID: 34027
		private const float float_0 = 0.5f;

		// Token: 0x040084EC RID: 34028
		private static readonly string string_0 = "hideout/" + EDetailsType.Collecting.ToStringNoBox<EDetailsType>();

		// Token: 0x040084ED RID: 34029
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x040084EE RID: 34030
		[SerializeField]
		private HideoutProductionRequirementView _requiredItemTemplate;

		// Token: 0x040084EF RID: 34031
		[SerializeField]
		private Transform _requiredItemsContainer;

		// Token: 0x040084F0 RID: 34032
		[SerializeField]
		private GameObject _expectedTimePanel;

		// Token: 0x040084F1 RID: 34033
		[SerializeField]
		private TextMeshProUGUI _expectedTime;

		// Token: 0x040084F2 RID: 34034
		[SerializeField]
		private GameObject _productionPercentagesPanel;

		// Token: 0x040084F3 RID: 34035
		[SerializeField]
		private GameObject _productionBackground;

		// Token: 0x040084F4 RID: 34036
		[SerializeField]
		private TextMeshProUGUI _productionPercentages;

		// Token: 0x040084F5 RID: 34037
		[SerializeField]
		private GameObject _resultItemImage;

		// Token: 0x040084F6 RID: 34038
		[SerializeField]
		private DefaultUIButton _startButton;

		// Token: 0x040084F7 RID: 34039
		[SerializeField]
		private DefaultUIButton _getItemsButton;

		// Token: 0x040084F8 RID: 34040
		[SerializeField]
		private TextMeshProUGUI _productionStatus;

		// Token: 0x040084F9 RID: 34041
		[SerializeField]
		private GameObject _loaderPanel;

		// Token: 0x040084FA RID: 34042
		[SerializeField]
		private GameObject _timerPanel;

		// Token: 0x040084FB RID: 34043
		private GClass3822<ItemRequirement, HideoutProductionRequirementView> gclass3822_0;

		// Token: 0x040084FC RID: 34044
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x040084FD RID: 34045
		private MultiLineTooltip multiLineTooltip_0;

		// Token: 0x040084FE RID: 34046
		private GClass3843 gclass3843_0;

		// Token: 0x040084FF RID: 34047
		private bool bool_1;

		// Token: 0x04008500 RID: 34048
		private bool bool_2;

		// Token: 0x04008501 RID: 34049
		private DateTime dateTime_0;

		// Token: 0x02002DB6 RID: 11702
		[CompilerGenerated]
		[Serializable]
		public class Class1954
		{
			// Token: 0x06013478 RID: 78968 RVA: 0x00249667 File Offset: 0x00247867
			public ItemRequirement method_0(KeyValuePair<ItemRequirement, HideoutProductionRequirementView> _)
			{
				return _.Key;
			}

			// Token: 0x0400FEC0 RID: 65216
			public static readonly ScavCaseView.Class1954 class1954_0 = new ScavCaseView.Class1954();

			// Token: 0x0400FEC1 RID: 65217
			public static Func<KeyValuePair<ItemRequirement, HideoutProductionRequirementView>, ItemRequirement> func_0;
		}

		// Token: 0x02002DB7 RID: 11703
		[CompilerGenerated]
		public class Class1955
		{
			// Token: 0x0601347A RID: 78970 RVA: 0x00249678 File Offset: 0x00247878
			public void method_0()
			{
				this.scavCaseView_0.method_3().HandleExceptions();
			}

			// Token: 0x0601347B RID: 78971 RVA: 0x006BCF38 File Offset: 0x006BB138
			public void method_1(ItemRequirement requirement, HideoutProductionRequirementView view)
			{
				view.Show(this.itemUiContext, this.inventoryController, requirement, this.scavCaseView_0.Scheme, this.allItems, this.scavCaseView_0.Producer.CanStartByProductionCount());
				this.scavCaseView_0.Boolean_0 = (this.scavCaseView_0.Boolean_0 & view.IsFulfilled);
			}

			// Token: 0x0400FEC2 RID: 65218
			public ScavCaseView scavCaseView_0;

			// Token: 0x0400FEC3 RID: 65219
			public ItemUiContext itemUiContext;

			// Token: 0x0400FEC4 RID: 65220
			public InventoryController inventoryController;

			// Token: 0x0400FEC5 RID: 65221
			public List<Item> allItems;
		}
	}
}
