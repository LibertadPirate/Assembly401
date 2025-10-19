using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x0200208C RID: 8332
	[UsedImplicitly]
	public class RagfairFilterWindow : UIElement
	{
		// Token: 0x060103E1 RID: 66529 RVA: 0x0061D9B8 File Offset: 0x0061BBB8
		[UsedImplicitly]
		public void Awake()
		{
			this._applyButton.OnClick.AddListener(new UnityAction(this.method_1));
			this._resetButton.OnClick.AddListener(new UnityAction(this.method_2));
			this._captionPanel.AddComponent<UIDragComponent>().Init(base.RectTransform, false);
			this._closeButton.onClick.AddListener(new UnityAction(this.Close));
			RagfairFilterWindow.smethod_0(this._estimatedPriceFrom, this._estimatedPriceTo, RagfairFilterWindow.EManageInputFieldType.DependencyClamp);
			RagfairFilterWindow.smethod_0(this._estimatedPriceTo, this._estimatedPriceFrom, RagfairFilterWindow.EManageInputFieldType.InfinityOverflow);
			RagfairFilterWindow.smethod_0(this._quantityFrom, this._quantityTo, RagfairFilterWindow.EManageInputFieldType.DependencyClamp);
			RagfairFilterWindow.smethod_0(this._quantityTo, this._quantityFrom, RagfairFilterWindow.EManageInputFieldType.InfinityOverflow);
			RagfairFilterWindow.smethod_0(this._conditionFrom, this._conditionTo, RagfairFilterWindow.EManageInputFieldType.DependencyClamp);
			RagfairFilterWindow.smethod_0(this._conditionTo, this._conditionFrom, RagfairFilterWindow.EManageInputFieldType.HundredOverflow);
		}

		// Token: 0x060103E2 RID: 66530 RVA: 0x0061DAA0 File Offset: 0x0061BCA0
		public void Show(RagFairClass ragfair)
		{
			base.ShowGameObject();
			this.ragFairClass = ragfair;
			FilterRule filterRule = this.ragFairClass.FilterRule;
			this.UI.AddDisposable<DropDownBox>(this._currencyDropdown);
			this._currencyDropdown.Show(new string[]
			{
				"Currency/Any"
			}.Concat(Enum.GetNames(typeof(ECurrencyType))).Select(new Func<string, string>(RagfairFilterWindow.Class3445.class3445_0.method_0)).ToArray<string>(), null);
			this._currencyDropdown.UpdateValue(filterRule.CurrencyType, true, null, null);
			this.method_0(filterRule.CurrencyType > 0);
			this.UI.SubscribeEvent<int>(this._currencyDropdown.OnValueChanged, new Action<int>(this.method_3));
			this._currencyImage.gameObject.SetActive(filterRule.CurrencyType > 0);
			this._estimatedPriceFrom.text = filterRule.PriceFrom.ToString();
			this._estimatedPriceTo.text = filterRule.PriceTo.ToString();
			this._quantityTo.text = filterRule.QuantityTo.ToString();
			this._quantityFrom.text = filterRule.QuantityFrom.ToString();
			this._conditionFrom.text = filterRule.ConditionFrom.ToString();
			this._conditionTo.text = filterRule.ConditionTo.ToString();
			this._estimatedPriceFrom.onEndEdit.Invoke(this._estimatedPriceFrom.text);
			this._estimatedPriceTo.onEndEdit.Invoke(this._estimatedPriceTo.text);
			this._quantityTo.onEndEdit.Invoke(this._quantityTo.text);
			this._quantityFrom.onEndEdit.Invoke(this._quantityFrom.text);
			this._conditionFrom.onEndEdit.Invoke(this._conditionFrom.text);
			this._conditionTo.onEndEdit.Invoke(this._conditionTo.text);
			this._hourExpiration.UpdateValue(filterRule.OneHourExpiration, false, null, null);
			this._removeBartering.UpdateValue(filterRule.RemoveBartering, false, null, null);
			this.UI.AddDisposable<DropDownBox>(this._displayOwnerDropdown);
			this._displayOwnerDropdown.Show(Enum.GetNames(typeof(EOfferOwnerType)).Localized(EStringCase.None).ToArray<string>(), null);
			bool available = this.ragFairClass.Available;
			this._displayOwnerDropdown.UpdateValue(available ? filterRule.OfferOwnerType : 0, true, null, null);
			this._displayOwnerDropdown.Interactable = available;
			if (!available)
			{
				this._displayOwnerDropdown.SetDisabledTooltip(new Func<string>(this.ragFairClass.GetFormattedStatusDescription));
			}
			this._onlyFunctional.UpdateValue(filterRule.OnlyFunctional, false, null, null);
			this._rememberSelected.isOn = false;
		}

		// Token: 0x060103E3 RID: 66531 RVA: 0x00228B41 File Offset: 0x00226D41
		public void method_0(bool status)
		{
			this._estimatedPriceFrom.interactable = status;
			this._estimatedPriceTo.interactable = status;
			this._priceFromGroup.SetUnlockStatus(status, true);
			this._priceToGroup.SetUnlockStatus(status, true);
		}

		// Token: 0x060103E4 RID: 66532 RVA: 0x0061DDDC File Offset: 0x0061BFDC
		public static void smethod_0(TMP_InputField currentField, TMP_InputField dependField, RagfairFilterWindow.EManageInputFieldType type)
		{
			RagfairFilterWindow.Class3446 @class = new RagfairFilterWindow.Class3446();
			@class.type = type;
			@class.currentField = currentField;
			@class.dependField = dependField;
			@class.currentField.onEndEdit.AddListener(new UnityAction<string>(@class.method_0));
		}

		// Token: 0x060103E6 RID: 66534 RVA: 0x0061DE20 File Offset: 0x0061C020
		[CompilerGenerated]
		public void method_1()
		{
			int currentIndex = this._currencyDropdown.CurrentIndex;
			int currentIndex2 = this._displayOwnerDropdown.CurrentIndex;
			FilterRule filterRule = this.ragFairClass.FilterRule;
			filterRule.CurrencyType = currentIndex;
			filterRule.PriceFrom = ((currentIndex > 0) ? this._estimatedPriceFrom.text.ParseToInt() : 0);
			filterRule.PriceTo = ((currentIndex > 0) ? this._estimatedPriceTo.text.ParseToInt() : 0);
			filterRule.QuantityFrom = this._quantityFrom.text.ParseToInt();
			filterRule.QuantityTo = this._quantityTo.text.ParseToInt();
			filterRule.ConditionFrom = this._conditionFrom.text.ParseToInt();
			filterRule.ConditionTo = this._conditionTo.text.ParseToInt();
			filterRule.OneHourExpiration = this._hourExpiration.isOn;
			filterRule.RemoveBartering = this._removeBartering.isOn;
			filterRule.OfferOwnerType = currentIndex2;
			filterRule.OnlyFunctional = this._onlyFunctional.isOn;
			filterRule.OfferId = 0L;
			this.ragFairClass.AddSearchesInRule(filterRule, true);
			if (this._rememberSelected.isOn)
			{
				this.ragFairClass.SaveRuleAsDefault();
			}
			this.Close();
		}

		// Token: 0x060103E7 RID: 66535 RVA: 0x0061DF6C File Offset: 0x0061C16C
		[CompilerGenerated]
		public void method_2()
		{
			switch (this.ragFairClass.FilterRule.ViewListType)
			{
			case EViewListType.AllOffers:
				this.ragFairClass.AddSearchesInRule(this.ragFairClass.DefaultFilterRule, true);
				this.ragFairClass.SaveRuleAsDefault();
				goto IL_7F;
			case EViewListType.WishList:
				this.ragFairClass.AddSearchesInRule(this.ragFairClass.WishListFilterRule, true);
				this.ragFairClass.SaveRuleAsDefault();
				goto IL_7F;
			case EViewListType.MyOffers:
			case EViewListType.WeaponBuild:
				goto IL_7F;
			}
			throw new ArgumentOutOfRangeException();
			IL_7F:
			this.Close();
		}

		// Token: 0x060103E8 RID: 66536 RVA: 0x0061E000 File Offset: 0x0061C200
		[CompilerGenerated]
		public void method_3(int index)
		{
			this.method_0(this._currencyDropdown.CurrentIndex > 0);
			this._currencyImage.gameObject.SetActive(this._currencyDropdown.CurrentIndex > 0);
			if (this._currencyDropdown.CurrentIndex <= 0)
			{
				return;
			}
			MongoID currencyId = GClass3130.GetCurrencyId((ECurrencyType)(this._currencyDropdown.CurrentIndex - 1));
			Sprite smallCurrencySign = EFTHardSettings.Instance.StaticIcons.GetSmallCurrencySign(new MongoID?(currencyId), false);
			this._currencyImage.sprite = smallCurrencySign;
		}

		// Token: 0x0400C797 RID: 51095
		private const string string_0 = "∞";

		// Token: 0x0400C798 RID: 51096
		[SerializeField]
		private GameObject _captionPanel;

		// Token: 0x0400C799 RID: 51097
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400C79A RID: 51098
		[SerializeField]
		private DropDownBox _currencyDropdown;

		// Token: 0x0400C79B RID: 51099
		[SerializeField]
		private TMP_InputField _estimatedPriceFrom;

		// Token: 0x0400C79C RID: 51100
		[SerializeField]
		private TMP_InputField _estimatedPriceTo;

		// Token: 0x0400C79D RID: 51101
		[SerializeField]
		private CanvasGroup _priceFromGroup;

		// Token: 0x0400C79E RID: 51102
		[SerializeField]
		private CanvasGroup _priceToGroup;

		// Token: 0x0400C79F RID: 51103
		[SerializeField]
		private TMP_InputField _quantityFrom;

		// Token: 0x0400C7A0 RID: 51104
		[SerializeField]
		private TMP_InputField _quantityTo;

		// Token: 0x0400C7A1 RID: 51105
		[SerializeField]
		private TMP_InputField _conditionFrom;

		// Token: 0x0400C7A2 RID: 51106
		[SerializeField]
		private TMP_InputField _conditionTo;

		// Token: 0x0400C7A3 RID: 51107
		[SerializeField]
		private Image _currencyImage;

		// Token: 0x0400C7A4 RID: 51108
		[SerializeField]
		private UpdatableToggle _hourExpiration;

		// Token: 0x0400C7A5 RID: 51109
		[SerializeField]
		private UpdatableToggle _removeBartering;

		// Token: 0x0400C7A6 RID: 51110
		[SerializeField]
		private DropDownBox _displayOwnerDropdown;

		// Token: 0x0400C7A7 RID: 51111
		[SerializeField]
		private UpdatableToggle _onlyFunctional;

		// Token: 0x0400C7A8 RID: 51112
		[SerializeField]
		private UpdatableToggle _rememberSelected;

		// Token: 0x0400C7A9 RID: 51113
		[SerializeField]
		private DefaultUIButton _applyButton;

		// Token: 0x0400C7AA RID: 51114
		[SerializeField]
		private DefaultUIButton _resetButton;

		// Token: 0x0400C7AB RID: 51115
		private RagFairClass ragFairClass;

		// Token: 0x020037EE RID: 14318
		public enum EManageInputFieldType
		{
			// Token: 0x04012235 RID: 74293
			InfinityOverflow,
			// Token: 0x04012236 RID: 74294
			HundredOverflow,
			// Token: 0x04012237 RID: 74295
			DependencyClamp
		}

		// Token: 0x020037EF RID: 14319
		[CompilerGenerated]
		[Serializable]
		public class Class3445
		{
			// Token: 0x06015664 RID: 87652 RVA: 0x00260D5A File Offset: 0x0025EF5A
			public string method_0(string x)
			{
				return x.Localized(null);
			}

			// Token: 0x04012238 RID: 74296
			public static readonly RagfairFilterWindow.Class3445 class3445_0 = new RagfairFilterWindow.Class3445();

			// Token: 0x04012239 RID: 74297
			public static Func<string, string> func_0;
		}

		// Token: 0x020037F0 RID: 14320
		[CompilerGenerated]
		public class Class3446
		{
			// Token: 0x06015666 RID: 87654 RVA: 0x00714644 File Offset: 0x00712844
			public void method_0(string arg)
			{
				if (arg.Length <= 0 || arg == "∞")
				{
					return;
				}
				int num;
				if (!int.TryParse(arg, out num))
				{
					GClass854.LogRagfair("<color=red>bad character!</color>");
					this.currentField.text = arg.Remove(arg.Length - 1);
					return;
				}
				int num2 = num;
				switch (this.type)
				{
				case RagfairFilterWindow.EManageInputFieldType.InfinityOverflow:
					if (num <= 0)
					{
						this.currentField.text = "∞";
						return;
					}
					if (this.dependField.text.ParseToInt() > 0)
					{
						num2 = Mathf.Clamp(num, this.dependField.text.ParseToInt(), int.MaxValue);
					}
					break;
				case RagfairFilterWindow.EManageInputFieldType.HundredOverflow:
					if (this.dependField.text.ParseToInt() > 0)
					{
						num2 = Mathf.Clamp(num, this.dependField.text.ParseToInt(), 100);
					}
					break;
				case RagfairFilterWindow.EManageInputFieldType.DependencyClamp:
					if (this.dependField.text.ParseToInt() > 0)
					{
						num2 = Mathf.Clamp(num, 0, this.dependField.text.ParseToInt());
					}
					break;
				default:
					throw new ArgumentOutOfRangeException("type", this.type, null);
				}
				if (num2 == num)
				{
					return;
				}
				this.currentField.text = num2.ToString();
			}

			// Token: 0x0401223A RID: 74298
			public RagfairFilterWindow.EManageInputFieldType type;

			// Token: 0x0401223B RID: 74299
			public TMP_InputField currentField;

			// Token: 0x0401223C RID: 74300
			public TMP_InputField dependField;
		}
	}
}
