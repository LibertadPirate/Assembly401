using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001F1A RID: 7962
	public class TraderPanel : UIElement
	{
		// Token: 0x17002931 RID: 10545
		// (get) Token: 0x0600F524 RID: 62756 RVA: 0x0021D060 File Offset: 0x0021B260
		public string TraderId
		{
			get
			{
				return this.traderInfo_0.Id;
			}
		}

		// Token: 0x0600F525 RID: 62757 RVA: 0x0021D06D File Offset: 0x0021B26D
		public void Awake()
		{
			HoverTrigger orAddComponent = this._questionMark.gameObject.GetOrAddComponent<HoverTrigger>();
			orAddComponent.OnHoverStart += this.method_3;
			orAddComponent.OnHoverEnd += this.method_4;
		}

		// Token: 0x0600F526 RID: 62758 RVA: 0x005E71D4 File Offset: 0x005E53D4
		public void Show(Profile.TraderInfo trader, AbstractQuestControllerClass quests, TraderTooltip tooltip, Action onBarterSelected)
		{
			base.ShowGameObject();
			this.action_0 = onBarterSelected;
			this.traderInfo_0 = trader;
			this.traderTooltip_0 = tooltip;
			this.method_0();
			this._proceedPanel.Show(new Action(this.method_5));
			this.UI.AddDisposable<TraderHoverPanel>(this._proceedPanel);
			this._traderAvatar.Show(this.traderInfo_0, quests);
			this.UI.AddDisposable<TraderAvatar>(this._traderAvatar);
			this.traderInfo_0.OnStandingChanged += this.method_1;
			this.UI.AddDisposable(new Action(this.method_6));
			this.traderInfo_0.OnLoyaltyChanged += this.method_2;
			this.UI.AddDisposable(new Action(this.method_7));
		}

		// Token: 0x0600F527 RID: 62759 RVA: 0x0021D0A2 File Offset: 0x0021B2A2
		public void SelectBarter()
		{
			this.action_0();
		}

		// Token: 0x0600F528 RID: 62760 RVA: 0x005E72AC File Offset: 0x005E54AC
		public void method_0()
		{
			bool available = this.traderInfo_0.Available;
			this._baseInfoGroup.SetUnlockStatus(available, false);
			this._detailsGroup.SetActive(available);
			this._hiddenGroup.SetActive(!available);
			this._nickName.text = this.traderInfo_0.Settings.Nickname.Localized(null);
			this._newTraderLabel.SetActive(false);
			this.method_1();
			this.method_2();
		}

		// Token: 0x0600F529 RID: 62761 RVA: 0x005E7328 File Offset: 0x005E5528
		public void method_1()
		{
			if (!(base.gameObject == null) && base.gameObject.activeSelf)
			{
				this._standing.text = this.traderInfo_0.Standing.ToString("N2");
				return;
			}
		}

		// Token: 0x0600F52A RID: 62762 RVA: 0x0021D0AF File Offset: 0x0021B2AF
		public void method_2()
		{
			if (!(base.gameObject == null) && base.gameObject.activeSelf)
			{
				this._rankPanel.Show(this.traderInfo_0.LoyaltyLevel, this.traderInfo_0.MaxLoyaltyLevel);
				return;
			}
		}

		// Token: 0x0600F52B RID: 62763 RVA: 0x005E7374 File Offset: 0x005E5574
		public void Update()
		{
			DateTime utcNow = EFTDateTimeClass.UtcNow;
			if (this.traderInfo_0 != null && (utcNow - this.dateTime_0).TotalSeconds >= 1.0)
			{
				this.dateTime_0 = utcNow;
				TimeSpan timeLeft = EFTDateTimeClass.UnixEpoch.AddSeconds((double)this.traderInfo_0.NextResupply) - utcNow;
				bool flag = timeLeft.Ticks <= 0L;
				this._timeLeft.SetMonospaceText((!flag) ? timeLeft.TraderFormat() : TimeSpan.Zero.TraderFormat(), true);
				this._timeGroup.SetActive(!flag);
				this._restockedGroup.SetActive(flag);
				return;
			}
		}

		// Token: 0x0600F52D RID: 62765 RVA: 0x0021D0F6 File Offset: 0x0021B2F6
		[CompilerGenerated]
		public void method_3(PointerEventData _)
		{
			this.traderTooltip_0.Show(this.traderInfo_0);
		}

		// Token: 0x0600F52E RID: 62766 RVA: 0x0021D109 File Offset: 0x0021B309
		[CompilerGenerated]
		public void method_4(PointerEventData _)
		{
			this.traderTooltip_0.Hide();
		}

		// Token: 0x0600F52F RID: 62767 RVA: 0x0021D116 File Offset: 0x0021B316
		[CompilerGenerated]
		public void method_5()
		{
			this.action_0();
		}

		// Token: 0x0600F530 RID: 62768 RVA: 0x0021D123 File Offset: 0x0021B323
		[CompilerGenerated]
		public void method_6()
		{
			this.traderInfo_0.OnStandingChanged -= this.method_1;
		}

		// Token: 0x0600F531 RID: 62769 RVA: 0x0021D13C File Offset: 0x0021B33C
		[CompilerGenerated]
		public void method_7()
		{
			this.traderInfo_0.OnLoyaltyChanged -= this.method_2;
		}

		// Token: 0x0400BBF6 RID: 48118
		private const double double_0 = 1.0;

		// Token: 0x0400BBF7 RID: 48119
		[SerializeField]
		private CustomTextMeshProUGUI _nickName;

		// Token: 0x0400BBF8 RID: 48120
		[SerializeField]
		private RankPanel _rankPanel;

		// Token: 0x0400BBF9 RID: 48121
		[SerializeField]
		private GameObject _questionMark;

		// Token: 0x0400BBFA RID: 48122
		[SerializeField]
		private GameObject _newTraderLabel;

		// Token: 0x0400BBFB RID: 48123
		[SerializeField]
		private TraderAvatar _traderAvatar;

		// Token: 0x0400BBFC RID: 48124
		[SerializeField]
		private CustomTextMeshProUGUI _standing;

		// Token: 0x0400BBFD RID: 48125
		[SerializeField]
		private CustomTextMeshProUGUI _timeLeft;

		// Token: 0x0400BBFE RID: 48126
		[SerializeField]
		private TraderHoverPanel _proceedPanel;

		// Token: 0x0400BBFF RID: 48127
		[SerializeField]
		private CanvasGroup _baseInfoGroup;

		// Token: 0x0400BC00 RID: 48128
		[SerializeField]
		private GameObject _detailsGroup;

		// Token: 0x0400BC01 RID: 48129
		[SerializeField]
		private GameObject _hiddenGroup;

		// Token: 0x0400BC02 RID: 48130
		[SerializeField]
		private GameObject _timeGroup;

		// Token: 0x0400BC03 RID: 48131
		[SerializeField]
		private GameObject _restockedGroup;

		// Token: 0x0400BC04 RID: 48132
		private TraderTooltip traderTooltip_0;

		// Token: 0x0400BC05 RID: 48133
		private DateTime dateTime_0;

		// Token: 0x0400BC06 RID: 48134
		private Profile.TraderInfo traderInfo_0;

		// Token: 0x0400BC07 RID: 48135
		private Action action_0;
	}
}
