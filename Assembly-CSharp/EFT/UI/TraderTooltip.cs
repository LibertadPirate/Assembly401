using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F1C RID: 7964
	public class TraderTooltip : MonoBehaviour
	{
		// Token: 0x0600F551 RID: 62801 RVA: 0x005E79FC File Offset: 0x005E5BFC
		public void Show(Profile.TraderInfo traderInfo)
		{
			base.gameObject.SetActive(true);
			BackendConfigSettingsClass.TraderSettings settings = traderInfo.Settings;
			bool available = traderInfo.Available;
			bool disabled = traderInfo.Disabled;
			this._detailsPanel.SetActive(available);
			this._separator.SetActive(available);
			this._lockedPanel.SetActive(!available);
			this._lockedText.text = ((!disabled || available) ? "traders/trader_is_locked".Localized(null) : "TraderError/TraderDisabled".Localized(null));
			this._nickname.text = settings.Nickname.Localized(null);
			this._location.text = "<b>" + "Location".Localized(null) + "</b>: " + settings.Location.Localized(null);
			this._description.text = settings.Description.Localized(null);
			string text = GClass3932.GetStandingRating(traderInfo.Standing).Localized(null);
			string moneyString = GClass3932.GetMoneyString(traderInfo.SalesSum);
			string currencyString = GClass3130.GetCurrencyString(settings.Currency);
			this._loyaltyLevel.text = string.Format("{0}: <color={1}>{2}</color>", "Loyalty level (LL)".Localized(null), "#747b7e", traderInfo.LoyaltyLevel);
			this._standing.text = string.Format("{0}: <color={1}>{2} ({3})</color>", new object[]
			{
				"Standing".Localized(null),
				"#747b7e",
				traderInfo.Standing,
				text
			});
			this._moneySpent.text = string.Concat(new string[]
			{
				"Spent".Localized(null),
				": <color=#747b7e>",
				moneyString,
				" ",
				currencyString,
				"</color>"
			});
			BackendConfigSettingsClass.TraderLoyaltyLevel traderLoyaltyLevel;
			bool flag = traderInfo.TryGetNextLoyalty(out traderLoyaltyLevel);
			this._nextLevelContainer.SetActive(flag);
			if (flag)
			{
				bool active = traderInfo.Standing >= traderLoyaltyLevel.MinStanding;
				bool flag2 = traderInfo.SalesSum >= traderLoyaltyLevel.MinSalesSum;
				bool flag3 = traderInfo.ProfileLevel >= traderLoyaltyLevel.MinProfileLevel;
				text = GClass3932.GetStandingRating(traderLoyaltyLevel.MinStanding).Localized(null);
				moneyString = GClass3932.GetMoneyString(traderLoyaltyLevel.MinSalesSum);
				string text2 = flag2 ? "#54c1ff" : "#c40000";
				string arg = flag3 ? "#54c1ff" : "#c40000";
				this._standingRequired.text = string.Format("{0}: <color={1}>{2} ({3})</color>", new object[]
				{
					"Standing".Localized(null),
					"#747b7e",
					traderLoyaltyLevel.MinStanding,
					text
				});
				this._moneySpentRequired.text = string.Concat(new string[]
				{
					"To spend".Localized(null),
					": <color=",
					text2,
					">",
					moneyString,
					" ",
					currencyString,
					"</color>"
				});
				this._playerLevelRequired.text = string.Format("{0}: <color={1}>{2}</color>", "Player level".Localized(null), arg, traderLoyaltyLevel.MinProfileLevel);
				this._standingMet.SetActive(active);
				this._moneySpentMet.SetActive(flag2);
				this._playerLevelMet.SetActive(flag3);
			}
			this.method_0(Input.mousePosition);
		}

		// Token: 0x0600F552 RID: 62802 RVA: 0x0021D33C File Offset: 0x0021B53C
		public void Update()
		{
			this.method_0(Input.mousePosition);
		}

		// Token: 0x0600F553 RID: 62803 RVA: 0x005E7D5C File Offset: 0x005E5F5C
		public void method_0(Vector2 position)
		{
			position.x = Mathf.Clamp(position.x, 0f, (float)Screen.width);
			position.y = Mathf.Clamp(position.y, 0f, (float)Screen.height);
			base.transform.position = position + new Vector2(15f, 15f);
		}

		// Token: 0x0600F554 RID: 62804 RVA: 0x0021D34E File Offset: 0x0021B54E
		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x0400BC1C RID: 48156
		[SerializeField]
		private CustomTextMeshProUGUI _nickname;

		// Token: 0x0400BC1D RID: 48157
		[SerializeField]
		private CustomTextMeshProUGUI _location;

		// Token: 0x0400BC1E RID: 48158
		[SerializeField]
		private CustomTextMeshProUGUI _description;

		// Token: 0x0400BC1F RID: 48159
		[SerializeField]
		private CustomTextMeshProUGUI _loyaltyLevel;

		// Token: 0x0400BC20 RID: 48160
		[SerializeField]
		private CustomTextMeshProUGUI _standing;

		// Token: 0x0400BC21 RID: 48161
		[SerializeField]
		private CustomTextMeshProUGUI _moneySpent;

		// Token: 0x0400BC22 RID: 48162
		[SerializeField]
		private GameObject _nextLevelContainer;

		// Token: 0x0400BC23 RID: 48163
		[SerializeField]
		private CustomTextMeshProUGUI _standingRequired;

		// Token: 0x0400BC24 RID: 48164
		[SerializeField]
		private CustomTextMeshProUGUI _moneySpentRequired;

		// Token: 0x0400BC25 RID: 48165
		[SerializeField]
		private CustomTextMeshProUGUI _playerLevelRequired;

		// Token: 0x0400BC26 RID: 48166
		[SerializeField]
		private GameObject _standingMet;

		// Token: 0x0400BC27 RID: 48167
		[SerializeField]
		private GameObject _moneySpentMet;

		// Token: 0x0400BC28 RID: 48168
		[SerializeField]
		private GameObject _playerLevelMet;

		// Token: 0x0400BC29 RID: 48169
		[SerializeField]
		private GameObject _detailsPanel;

		// Token: 0x0400BC2A RID: 48170
		[SerializeField]
		private GameObject _lockedPanel;

		// Token: 0x0400BC2B RID: 48171
		[SerializeField]
		private CustomTextMeshProUGUI _lockedText;

		// Token: 0x0400BC2C RID: 48172
		[SerializeField]
		private GameObject _separator;

		// Token: 0x0400BC2D RID: 48173
		private const string string_0 = "traders/trader_is_locked";

		// Token: 0x0400BC2E RID: 48174
		private const string string_1 = "#747b7e";

		// Token: 0x0400BC2F RID: 48175
		private const string string_2 = "#54c1ff";

		// Token: 0x0400BC30 RID: 48176
		private const string string_3 = "#c40000";
	}
}
