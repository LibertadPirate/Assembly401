using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Insurance
{
	// Token: 0x020020B7 RID: 8375
	public class InsurerParametersPanel : UIElement
	{
		// Token: 0x14000453 RID: 1107
		// (add) Token: 0x060105A6 RID: 66982 RVA: 0x00627118 File Offset: 0x00625318
		// (remove) Token: 0x060105A7 RID: 66983 RVA: 0x00627150 File Offset: 0x00625350
		public event Action<bool> OnInsuranceAvailableChanged
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002B47 RID: 11079
		// (get) Token: 0x060105A8 RID: 66984 RVA: 0x00229F21 File Offset: 0x00228121
		// (set) Token: 0x060105A9 RID: 66985 RVA: 0x00229F29 File Offset: 0x00228129
		public bool Boolean_0
		{
			get
			{
				return this.bool_0;
			}
			set
			{
				if (this.bool_0 == value)
				{
					return;
				}
				this.bool_0 = value;
				Action<bool> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(!value);
			}
		}

		// Token: 0x17002B48 RID: 11080
		// (get) Token: 0x060105AA RID: 66986 RVA: 0x00229F50 File Offset: 0x00228150
		public Dictionary<Item, LocationInGrid>.KeyCollection KeyCollection_0
		{
			get
			{
				return this.inventory_0.Stash.Grid.ContainedItems.Keys;
			}
		}

		// Token: 0x17002B49 RID: 11081
		// (get) Token: 0x060105AB RID: 66987 RVA: 0x00229F6C File Offset: 0x0022816C
		public BackendConfigSettingsClass.TraderInsurance TraderInsurance_0
		{
			get
			{
				return this.insuranceCompanyClass.SelectedInsurer.Settings.Insurance;
			}
		}

		// Token: 0x060105AC RID: 66988 RVA: 0x00229F83 File Offset: 0x00228183
		public void Awake()
		{
			this.multiLineTooltip_0 = ItemUiContext.Instance.MultiLineTooltip;
			HoverTrigger orAddComponent = this._sumToPay.GetOrAddComponent<HoverTrigger>();
			orAddComponent.OnHoverStart += this.method_2;
			orAddComponent.OnHoverEnd += this.method_3;
		}

		// Token: 0x060105AD RID: 66989 RVA: 0x00229FC3 File Offset: 0x002281C3
		public void OnDisable()
		{
			if (this.multiLineTooltip_0 != null && this.multiLineTooltip_0.isActiveAndEnabled)
			{
				this.multiLineTooltip_0.Close();
			}
		}

		// Token: 0x060105AE RID: 66990 RVA: 0x00627188 File Offset: 0x00625388
		public void Show(Inventory inventory, InsuranceCompanyClass insurance, Action updateItemsPrices, SkillManager skills)
		{
			base.ShowGameObject();
			this.UI.SubscribeEvent<int>(this._tradersDropDown.OnValueChanged, new Action<int>(this.method_0));
			this.skillManager_0 = skills;
			this.inventory_0 = inventory;
			this.insuranceCompanyClass = insurance;
			this.list_0 = this.insuranceCompanyClass.Insurers.ToList<TraderClass>();
			this.list_1 = this.list_0.Select(new Func<TraderClass, string>(InsurerParametersPanel.Class3478.class3478_0.method_0)).ToList<string>();
			this.action_1 = updateItemsPrices;
			this.UI.AddDisposable<DropDownBox>(this._tradersDropDown);
			this._tradersDropDown.Show(this.list_0.Select(new Func<TraderClass, string>(InsurerParametersPanel.Class3478.class3478_0.method_1)), null);
			this._tradersDropDown.UpdateValue(this.list_1.IndexOf(this.insuranceCompanyClass.SelectedInsurerId), true, null, null);
			this.double_0 = this.skillManager_0.CalculateCharismaInsuranceDiscount(this.insuranceCompanyClass.SelectedInsurer.Info);
		}

		// Token: 0x060105AF RID: 66991 RVA: 0x006272C4 File Offset: 0x006254C4
		public void UpdateInsureButtonStatus(InsuranceCompanyClass.EInsuranceError? error)
		{
			string tooltip = string.Empty;
			if (error == null && this.Boolean_0)
			{
				error = new InsuranceCompanyClass.EInsuranceError?(InsuranceCompanyClass.EInsuranceError.NotEnoughMoney);
			}
			if (error != null)
			{
				switch (error.GetValueOrDefault())
				{
				case InsuranceCompanyClass.EInsuranceError.NothingToInsure:
					tooltip = "Trading/NoSelectedItems";
					break;
				case InsuranceCompanyClass.EInsuranceError.NotEnoughMoney:
					tooltip = "ragfair/Not enough money";
					break;
				case InsuranceCompanyClass.EInsuranceError.InvalidItem:
					tooltip = "Item is not available for insurance";
					break;
				}
			}
			this._insureButton.SetDisabledTooltip(tooltip, false);
			this._insureButton.Interactable = (error == null);
		}

		// Token: 0x060105B0 RID: 66992 RVA: 0x00627350 File Offset: 0x00625550
		public void method_0(int index)
		{
			this.insuranceCompanyClass.SelectedInsurerId = this.list_1[index];
			BackendConfigSettingsClass.TraderSettings settings = this.insuranceCompanyClass.SelectedInsurer.Settings;
			Profile.TraderInfo info = this.insuranceCompanyClass.SelectedInsurer.Info;
			BonusController bonusController = this.skillManager_0.BonusController;
			this.double_0 = this.skillManager_0.CalculateCharismaInsuranceDiscount(this.insuranceCompanyClass.SelectedInsurer.Info);
			this.int_0 = (int)Math.Ceiling(bonusController.Calculate(EBonusType.InsuranceReturnTime, (double)this.TraderInsurance_0.MinReturnHours));
			this.int_1 = (int)Math.Ceiling(bonusController.Calculate(EBonusType.InsuranceReturnTime, (double)this.TraderInsurance_0.MaxReturnHours));
			this.action_1();
			this.compositeDisposableClass.Dispose();
			settings.GetAndAssignAvatar(this._avatar, this.compositeDisposableClass.CancellationToken).HandleExceptions();
			this._minPayment.text = this.TraderInsurance_0.MinPayment.ToString();
			this._returnRate.text = this.method_1(this.int_0, this.int_1).Localized(null);
			this._repairerStanding.text = info.Standing.ToString("N2");
			this._rankPanel.Show(info.LoyaltyLevel, info.MaxLoyaltyLevel);
			IEnumerable<EItemType> items = settings.Insurance.ExcludedCategories.Select(new Func<string, EItemType>(InsurerParametersPanel.Class3478.class3478_0.method_2)).Distinct<EItemType>();
			foreach (object obj in this._sellTypesContainer.transform)
			{
				UnityEngine.Object.Destroy(((Transform)obj).gameObject);
			}
			GClass3822<EItemType, TradeItemType> gclass = this.gclass3822_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			this.gclass3822_0 = new GClass3822<EItemType, TradeItemType>(items, new Func<EItemType, TradeItemType>(this.method_4), new Func<EItemType, Transform>(this.method_5), new Action<EItemType, TradeItemType>(InsurerParametersPanel.Class3478.class3478_0.method_3));
		}

		// Token: 0x060105B1 RID: 66993 RVA: 0x0062758C File Offset: 0x0062578C
		public void UpdateLabels(int moneyToPay, bool updateMoneyToPay = true, bool updateMoneySums = true)
		{
			if (updateMoneySums)
			{
				this.dictionary_0 = GClass3373.GetMoneySums(this.KeyCollection_0);
				if (this._cashInStash != null)
				{
					this._cashInStash.text = this.dictionary_0[ECurrencyType.RUB].ToString();
				}
			}
			if (updateMoneyToPay)
			{
				this.int_2 = moneyToPay;
				this.gclass3843_0 = (this.double_0.ApproxEquals(1.0) ? null : new GClass3843(ECurrencyType.RUB, ECharismaDiscountType.InsuranceCharismaDiscount, (int)((double)this.int_2 / this.double_0), this.int_2, this.dictionary_0[ECurrencyType.RUB], ""));
				if (this._sumToPay != null)
				{
					this._sumToPay.text = ((moneyToPay >= 0) ? this.int_2.ToString() : "...");
				}
				if (this._returnTime != null)
				{
					this._returnTime.text = string.Format("{0} - {1}{2}", this.int_0, this.int_1, "HOURS".Localized(null));
				}
			}
			this.Boolean_0 = (this.int_2 > this.dictionary_0[ECurrencyType.RUB]);
			if (this._sumToPay != null)
			{
				this._sumToPay.color = (this.Boolean_0 ? this._criticalColor : this._defaultColor);
			}
		}

		// Token: 0x060105B2 RID: 66994 RVA: 0x006276F0 File Offset: 0x006258F0
		public string method_1(int start, int end)
		{
			if (end > 24)
			{
				return "very slow";
			}
			if (start >= 12)
			{
				return "slow";
			}
			if (start >= 6 && end < 12)
			{
				return "normal";
			}
			if (start >= 2 && end < 6)
			{
				return "fast";
			}
			if (end <= 6)
			{
				return "very fast";
			}
			return "unknown";
		}

		// Token: 0x060105B3 RID: 66995 RVA: 0x00229FEB File Offset: 0x002281EB
		public override void Close()
		{
			this.compositeDisposableClass.Dispose();
			base.Close();
		}

		// Token: 0x060105B5 RID: 66997 RVA: 0x0022A02B File Offset: 0x0022822B
		[CompilerGenerated]
		public void method_2(PointerEventData arg)
		{
			if (this.gclass3843_0 != null)
			{
				this.multiLineTooltip_0.Show(this.gclass3843_0);
			}
		}

		// Token: 0x060105B6 RID: 66998 RVA: 0x0022A046 File Offset: 0x00228246
		[CompilerGenerated]
		public void method_3(PointerEventData arg)
		{
			if (this.multiLineTooltip_0 != null && this.multiLineTooltip_0.isActiveAndEnabled)
			{
				this.multiLineTooltip_0.Close();
			}
		}

		// Token: 0x060105B7 RID: 66999 RVA: 0x0022A06E File Offset: 0x0022826E
		[CompilerGenerated]
		public TradeItemType method_4(EItemType arg)
		{
			return this._sellTypeTemplate;
		}

		// Token: 0x060105B8 RID: 67000 RVA: 0x0022A076 File Offset: 0x00228276
		[CompilerGenerated]
		public Transform method_5(EItemType arg)
		{
			return this._sellTypesContainer;
		}

		// Token: 0x0400C971 RID: 51569
		public const string NO_SELECTED_ITEMS = "Trading/NoSelectedItems";

		// Token: 0x0400C972 RID: 51570
		[CompilerGenerated]
		private Action<bool> action_0;

		// Token: 0x0400C973 RID: 51571
		[SerializeField]
		private DropDownBox _tradersDropDown;

		// Token: 0x0400C974 RID: 51572
		[SerializeField]
		private RankPanel _rankPanel;

		// Token: 0x0400C975 RID: 51573
		[SerializeField]
		private Image _avatar;

		// Token: 0x0400C976 RID: 51574
		[SerializeField]
		private TextMeshProUGUI _minPayment;

		// Token: 0x0400C977 RID: 51575
		[SerializeField]
		private TextMeshProUGUI _returnRate;

		// Token: 0x0400C978 RID: 51576
		[SerializeField]
		private TextMeshProUGUI _repairerStanding;

		// Token: 0x0400C979 RID: 51577
		[SerializeField]
		private DefaultUIButton _insureButton;

		// Token: 0x0400C97A RID: 51578
		[SerializeField]
		private TextMeshProUGUI _returnTime;

		// Token: 0x0400C97B RID: 51579
		[SerializeField]
		private TextMeshProUGUI _cashInStash;

		// Token: 0x0400C97C RID: 51580
		[SerializeField]
		private TextMeshProUGUI _sumToPay;

		// Token: 0x0400C97D RID: 51581
		[SerializeField]
		private TradeItemType _sellTypeTemplate;

		// Token: 0x0400C97E RID: 51582
		[SerializeField]
		private RectTransform _sellTypesContainer;

		// Token: 0x0400C97F RID: 51583
		[SerializeField]
		private Color _criticalColor;

		// Token: 0x0400C980 RID: 51584
		[SerializeField]
		private Color _defaultColor;

		// Token: 0x0400C981 RID: 51585
		private Inventory inventory_0;

		// Token: 0x0400C982 RID: 51586
		private SkillManager skillManager_0;

		// Token: 0x0400C983 RID: 51587
		private GClass3822<EItemType, TradeItemType> gclass3822_0;

		// Token: 0x0400C984 RID: 51588
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400C985 RID: 51589
		private Action action_1;

		// Token: 0x0400C986 RID: 51590
		private int int_0;

		// Token: 0x0400C987 RID: 51591
		private int int_1;

		// Token: 0x0400C988 RID: 51592
		private Dictionary<ECurrencyType, int> dictionary_0 = new Dictionary<ECurrencyType, int>();

		// Token: 0x0400C989 RID: 51593
		private int int_2;

		// Token: 0x0400C98A RID: 51594
		private bool bool_0;

		// Token: 0x0400C98B RID: 51595
		private double double_0 = 1.0;

		// Token: 0x0400C98C RID: 51596
		private List<TraderClass> list_0;

		// Token: 0x0400C98D RID: 51597
		private List<string> list_1;

		// Token: 0x0400C98E RID: 51598
		private CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x0400C98F RID: 51599
		private MultiLineTooltip multiLineTooltip_0;

		// Token: 0x0400C990 RID: 51600
		private GClass3843 gclass3843_0;

		// Token: 0x0200381B RID: 14363
		[CompilerGenerated]
		[Serializable]
		public class Class3478
		{
			// Token: 0x060156DE RID: 87774 RVA: 0x002612C0 File Offset: 0x0025F4C0
			public string method_0(TraderClass trader)
			{
				return trader.Id;
			}

			// Token: 0x060156DF RID: 87775 RVA: 0x002612C8 File Offset: 0x0025F4C8
			public string method_1(TraderClass trader)
			{
				return trader.Settings.Nickname.Localized(null);
			}

			// Token: 0x060156E0 RID: 87776 RVA: 0x002612DB File Offset: 0x0025F4DB
			public EItemType method_2(string x)
			{
				return ItemViewFactory.GetItemType(TemplateIdToObjectMappingsClass.TypeTable[x]);
			}

			// Token: 0x060156E1 RID: 87777 RVA: 0x002612ED File Offset: 0x0025F4ED
			public void method_3(EItemType itemType, TradeItemType itemTypeView)
			{
				itemTypeView.Show(itemType);
			}

			// Token: 0x040122C8 RID: 74440
			public static readonly InsurerParametersPanel.Class3478 class3478_0 = new InsurerParametersPanel.Class3478();

			// Token: 0x040122C9 RID: 74441
			public static Func<TraderClass, string> func_0;

			// Token: 0x040122CA RID: 74442
			public static Func<TraderClass, string> func_1;

			// Token: 0x040122CB RID: 74443
			public static Func<string, EItemType> func_2;

			// Token: 0x040122CC RID: 74444
			public static Action<EItemType, TradeItemType> action_0;
		}
	}
}
