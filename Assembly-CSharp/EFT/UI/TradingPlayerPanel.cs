using System;
using System.Collections.Generic;
using System.Globalization;
using EFT.InventoryLogic;
using PlayerIcons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F1E RID: 7966
	public class TradingPlayerPanel : UIElement
	{
		// Token: 0x0600F557 RID: 62807 RVA: 0x005E7DC8 File Offset: 0x005E5FC8
		public static GStruct445 GetMoneyTuple(Dictionary<ECurrencyType, int> moneySums)
		{
			int num = moneySums[ECurrencyType.USD];
			int num2 = moneySums[ECurrencyType.EUR];
			int num3 = moneySums[ECurrencyType.RUB];
			NumberFormatInfo provider = new NumberFormatInfo
			{
				NumberGroupSeparator = " "
			};
			return new GStruct445(num3.ToString("N0", provider), num2.ToString("N0", provider), num.ToString("N0", provider));
		}

		// Token: 0x0600F558 RID: 62808 RVA: 0x005E7E2C File Offset: 0x005E602C
		public void Set(Profile profile, Profile.TraderInfo traderInfo)
		{
			base.ShowGameObject();
			PlayerLevelPanel.SetLevelIcon(this._levelIcon, profile.Info.Level);
			this._nickname.text = profile.GetCorrectedNickname() + " (" + "You in trading".Localized(null) + ")";
			this._moneyCountPanel.Show(profile.Inventory.Stash.Grid.Items);
			this._playerIconImage.SetPresetIcon(profile);
			this.UpdateStats(traderInfo);
		}

		// Token: 0x0600F559 RID: 62809 RVA: 0x005E7EB4 File Offset: 0x005E60B4
		public void UpdateStats(Profile.TraderInfo traderInfo)
		{
			string currencyChar = GClass3130.GetCurrencyChar(traderInfo.Settings.Currency);
			this._currentStanding.text = traderInfo.Standing.ToString("N2");
			this._currentMoney.text = string.Concat(new string[]
			{
				currencyChar,
				" ",
				GClass3932.GetMoneyString(traderInfo.SalesSum),
				" (",
				"Spent short".Localized(null),
				")"
			});
			this._level.text = traderInfo.ProfileLevel.ToString();
			this._currentLevel.text = traderInfo.ProfileLevel.ToString();
			this._currentRank.Show(traderInfo.LoyaltyLevel, traderInfo.MaxLoyaltyLevel);
			BackendConfigSettingsClass.TraderLoyaltyLevel traderLoyaltyLevel;
			bool flag = traderInfo.TryGetNextLoyalty(out traderLoyaltyLevel);
			this._nextRankPanel.SetActive(flag);
			if (!flag)
			{
				return;
			}
			bool flag2 = traderInfo.ProfileLevel >= traderLoyaltyLevel.MinProfileLevel;
			bool flag3 = traderInfo.Standing >= traderLoyaltyLevel.MinStanding;
			bool flag4 = traderInfo.SalesSum >= traderLoyaltyLevel.MinSalesSum;
			this._nextRank.Show(traderInfo.LoyaltyLevel + 1, traderInfo.MaxLoyaltyLevel);
			this._nextLevel.text = string.Format("<color={1}>{0}</color>", traderLoyaltyLevel.MinProfileLevel, flag2 ? "#54c1ff" : "#c40000");
			this._nextStanding.text = string.Format("<color={1}>{0:N2}</color>", traderLoyaltyLevel.MinStanding, flag3 ? "#54c1ff" : "#c40000");
			this._nextMoney.text = ((traderLoyaltyLevel.MinSalesSum > 0L) ? string.Concat(new string[]
			{
				currencyChar,
				" <color=",
				flag4 ? "#54c1ff" : "#c40000",
				">",
				GClass3932.GetMoneyString(traderLoyaltyLevel.MinSalesSum),
				" (",
				"Spent short".Localized(null),
				")</color>"
			}) : string.Empty);
		}

		// Token: 0x0400BC34 RID: 48180
		[SerializeField]
		private TMP_Text _level;

		// Token: 0x0400BC35 RID: 48181
		[SerializeField]
		private Image _levelIcon;

		// Token: 0x0400BC36 RID: 48182
		[SerializeField]
		private CustomTextMeshProUGUI _nickname;

		// Token: 0x0400BC37 RID: 48183
		[SerializeField]
		private DisplayMoneyPanelTMPText _moneyCountPanel;

		// Token: 0x0400BC38 RID: 48184
		[SerializeField]
		private GameObject _nextRankPanel;

		// Token: 0x0400BC39 RID: 48185
		[SerializeField]
		private RankPanel _currentRank;

		// Token: 0x0400BC3A RID: 48186
		[SerializeField]
		private RankPanel _nextRank;

		// Token: 0x0400BC3B RID: 48187
		[SerializeField]
		private CustomTextMeshProUGUI _currentLevel;

		// Token: 0x0400BC3C RID: 48188
		[SerializeField]
		private CustomTextMeshProUGUI _nextLevel;

		// Token: 0x0400BC3D RID: 48189
		[SerializeField]
		private CustomTextMeshProUGUI _currentStanding;

		// Token: 0x0400BC3E RID: 48190
		[SerializeField]
		private CustomTextMeshProUGUI _nextStanding;

		// Token: 0x0400BC3F RID: 48191
		[SerializeField]
		private CustomTextMeshProUGUI _currentMoney;

		// Token: 0x0400BC40 RID: 48192
		[SerializeField]
		private CustomTextMeshProUGUI _nextMoney;

		// Token: 0x0400BC41 RID: 48193
		[SerializeField]
		private PlayerIconImage _playerIconImage;

		// Token: 0x0400BC42 RID: 48194
		private const string string_0 = "#54c1ff";

		// Token: 0x0400BC43 RID: 48195
		private const string string_1 = "#c40000";
	}
}
