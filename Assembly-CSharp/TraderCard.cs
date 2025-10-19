using System;
using System.Linq;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Diz.Binding;
using EFT;
using EFT.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02000822 RID: 2082
public class TraderCard : UIElement, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	// Token: 0x17000A6D RID: 2669
	// (get) Token: 0x060043D8 RID: 17368 RVA: 0x001A4BF7 File Offset: 0x001A2DF7
	public IBindableEvent OnClick
	{
		get
		{
			return this.bindableEvent_0;
		}
	}

	// Token: 0x060043D9 RID: 17369 RVA: 0x001A4BFF File Offset: 0x001A2DFF
	public void Awake()
	{
		HoverTrigger orAddComponent = this._questionMark.gameObject.GetOrAddComponent<HoverTrigger>();
		orAddComponent.OnHoverStart += this.method_4;
		orAddComponent.OnHoverEnd += this.method_5;
	}

	// Token: 0x060043DA RID: 17370 RVA: 0x0037AB84 File Offset: 0x00378D84
	public void Show(Profile.TraderInfo trader, AbstractQuestControllerClass questController, TraderTooltip tooltip)
	{
		TraderCard.Class584 @class = new TraderCard.Class584();
		@class.trader = trader;
		@class.traderCard_0 = this;
		this.traderInfo_0 = @class.trader;
		this.traderTooltip_0 = tooltip;
		this._traderAvatar.Show(@class.trader, questController);
		@class.trader.OnStandingChanged += this.method_0;
		@class.trader.OnLoyaltyChanged += this.method_0;
		@class.trader.OnAvailabilityChanged += this.method_0;
		this.UI.AddDisposable(new Action(@class.method_0));
		this.UI.AddDisposable(new Action(@class.method_1));
		this.UI.AddDisposable(new Action(@class.method_2));
		this.UI.AddDisposable<RankPanel>(this._rankPanel);
		this.UI.AddDisposable<TraderAvatar>(this._traderAvatar);
		this.ApplyState(TraderCard.ETraderCardState.Locked);
		this.method_0();
	}

	// Token: 0x060043DB RID: 17371 RVA: 0x0037AC88 File Offset: 0x00378E88
	public void OnDisable()
	{
		this._mouseOver.DOKill(false);
		this._mouseOver.color = this._mouseOver.color.SetAlpha(0f);
		this._borderOver.DOKill(false);
		this._borderOver.color = this._borderOver.color.SetAlpha(0f);
	}

	// Token: 0x060043DC RID: 17372 RVA: 0x0037ACF0 File Offset: 0x00378EF0
	public void method_0()
	{
		this._nickName.LocalizationKey = this.traderInfo_0.Settings.Nickname;
		this._standing.text = this.traderInfo_0.Standing.ToString("N2");
		this._rankPanel.Show(this.traderInfo_0.LoyaltyLevel, this.traderInfo_0.MaxLoyaltyLevel);
		this.SetCardState(this.traderInfo_0);
	}

	// Token: 0x060043DD RID: 17373 RVA: 0x001A4C34 File Offset: 0x001A2E34
	public void OnPointerClick(PointerEventData eventData)
	{
		this.bindableEvent_0.Invoke();
	}

	// Token: 0x060043DE RID: 17374 RVA: 0x0037AD68 File Offset: 0x00378F68
	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!this.traderInfo_0.Available)
		{
			return;
		}
		this._mouseOver.DOKill(false);
		this._mouseOver.DOColor(new Color(1f, 1f, 1f, 0.1f), 0.2f);
		this._borderOver.DOKill(false);
		this._borderOver.DOColor(new Color(1f, 1f, 1f, 0.6f), 0.2f);
	}

	// Token: 0x060043DF RID: 17375 RVA: 0x0037ADF4 File Offset: 0x00378FF4
	public void OnPointerExit(PointerEventData eventData)
	{
		if (!this.traderInfo_0.Available)
		{
			return;
		}
		this._mouseOver.DOKill(false);
		this._mouseOver.DOColor(new Color(1f, 1f, 1f, 0f), 0.2f);
		this._borderOver.DOKill(false);
		this._borderOver.DOColor(new Color(1f, 1f, 1f, 0f), 0.2f);
	}

	// Token: 0x060043E0 RID: 17376 RVA: 0x0037AE80 File Offset: 0x00379080
	public void LateUpdate()
	{
		DateTime utcNow = EFTDateTimeClass.UtcNow;
		if (this.traderInfo_0 != null && (utcNow - this.dateTime_0).TotalSeconds >= 1.0)
		{
			this.dateTime_0 = utcNow;
			TimeSpan timeLeft = EFTDateTimeClass.UnixEpoch.AddSeconds((double)this.traderInfo_0.NextResupply) - utcNow;
			bool flag = timeLeft.Ticks <= 0L;
			this._timeLeft.SetMonospaceText((!flag) ? timeLeft.TraderFormat() : TimeSpan.Zero.TraderFormat(), true);
			return;
		}
	}

	// Token: 0x060043E1 RID: 17377 RVA: 0x0037AF1C File Offset: 0x0037911C
	public void SetCardState(Profile.TraderInfo selectedTraderInfo)
	{
		if (!this.traderInfo_0.Available)
		{
			return;
		}
		TraderCard.ETraderCardState state = (this.traderInfo_0 == selectedTraderInfo) ? TraderCard.ETraderCardState.Selected : TraderCard.ETraderCardState.Available;
		this.ApplyState(state);
	}

	// Token: 0x060043E2 RID: 17378 RVA: 0x0037AF50 File Offset: 0x00379150
	public void ApplyState(TraderCard.ETraderCardState state)
	{
		TraderCard.Class585 @class = new TraderCard.Class585();
		@class.state = state;
		TraderCard.TraderCardState traderCardState = this._states.First(new Func<TraderCard.TraderCardState, bool>(@class.method_0));
		GameObject[] array = traderCardState.Enable;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(true);
		}
		array = traderCardState.Disable;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
		}
		foreach (TraderCard.TraderCardStateStyle traderCardStateStyle in traderCardState.SetStyles)
		{
			Graphic[] graphic = traderCardStateStyle.Graphic;
			for (int j = 0; j < graphic.Length; j++)
			{
				graphic[j].color = traderCardStateStyle.Color;
			}
		}
	}

	// Token: 0x060043E3 RID: 17379 RVA: 0x001A4C41 File Offset: 0x001A2E41
	public void method_1()
	{
		this.ApplyState(TraderCard.ETraderCardState.Locked);
	}

	// Token: 0x060043E4 RID: 17380 RVA: 0x001A4C4A File Offset: 0x001A2E4A
	public void method_2()
	{
		this.ApplyState(TraderCard.ETraderCardState.Available);
	}

	// Token: 0x060043E5 RID: 17381 RVA: 0x001A4C53 File Offset: 0x001A2E53
	public void method_3()
	{
		this.ApplyState(TraderCard.ETraderCardState.Selected);
	}

	// Token: 0x060043E7 RID: 17383 RVA: 0x001A4C6F File Offset: 0x001A2E6F
	[CompilerGenerated]
	public void method_4(PointerEventData _)
	{
		this.traderTooltip_0.Show(this.traderInfo_0);
	}

	// Token: 0x060043E8 RID: 17384 RVA: 0x001A4C82 File Offset: 0x001A2E82
	[CompilerGenerated]
	public void method_5(PointerEventData _)
	{
		this.traderTooltip_0.Hide();
	}

	// Token: 0x040037BE RID: 14270
	[SerializeField]
	private TraderCard.TraderCardState[] _states;

	// Token: 0x040037BF RID: 14271
	[SerializeField]
	private TraderAvatar _traderAvatar;

	// Token: 0x040037C0 RID: 14272
	[SerializeField]
	private LocalizedText _nickName;

	// Token: 0x040037C1 RID: 14273
	[SerializeField]
	private TMP_Text _standing;

	// Token: 0x040037C2 RID: 14274
	[SerializeField]
	private TMP_Text _timeLeft;

	// Token: 0x040037C3 RID: 14275
	[SerializeField]
	private RankPanel _rankPanel;

	// Token: 0x040037C4 RID: 14276
	[SerializeField]
	private Image _mouseOver;

	// Token: 0x040037C5 RID: 14277
	[SerializeField]
	private Image _borderOver;

	// Token: 0x040037C6 RID: 14278
	[SerializeField]
	private GameObject _questionMark;

	// Token: 0x040037C7 RID: 14279
	private DateTime dateTime_0;

	// Token: 0x040037C8 RID: 14280
	private TraderTooltip traderTooltip_0;

	// Token: 0x040037C9 RID: 14281
	private Profile.TraderInfo traderInfo_0;

	// Token: 0x040037CA RID: 14282
	private readonly BindableEvent bindableEvent_0 = new BindableEvent();

	// Token: 0x0200250A RID: 9482
	public enum ETraderCardState
	{
		// Token: 0x0400DAD3 RID: 56019
		Locked,
		// Token: 0x0400DAD4 RID: 56020
		Available,
		// Token: 0x0400DAD5 RID: 56021
		Selected
	}

	// Token: 0x0200250B RID: 9483
	[Serializable]
	public class TraderCardState
	{
		// Token: 0x0400DAD6 RID: 56022
		public TraderCard.ETraderCardState State;

		// Token: 0x0400DAD7 RID: 56023
		public TraderCard.TraderCardStateStyle[] SetStyles;

		// Token: 0x0400DAD8 RID: 56024
		public GameObject[] Enable;

		// Token: 0x0400DAD9 RID: 56025
		public GameObject[] Disable;
	}

	// Token: 0x0200250C RID: 9484
	[Serializable]
	public class TraderCardStateStyle
	{
		// Token: 0x0400DADA RID: 56026
		public Color Color;

		// Token: 0x0400DADB RID: 56027
		public Graphic[] Graphic;
	}

	// Token: 0x0200250D RID: 9485
	[CompilerGenerated]
	public class Class584
	{
		// Token: 0x06011627 RID: 71207 RVA: 0x002349F6 File Offset: 0x00232BF6
		public void method_0()
		{
			this.trader.OnAvailabilityChanged -= this.traderCard_0.method_0;
		}

		// Token: 0x06011628 RID: 71208 RVA: 0x00234A14 File Offset: 0x00232C14
		public void method_1()
		{
			this.trader.OnStandingChanged -= this.traderCard_0.method_0;
		}

		// Token: 0x06011629 RID: 71209 RVA: 0x00234A32 File Offset: 0x00232C32
		public void method_2()
		{
			this.trader.OnLoyaltyChanged -= this.traderCard_0.method_0;
		}

		// Token: 0x0400DADC RID: 56028
		public Profile.TraderInfo trader;

		// Token: 0x0400DADD RID: 56029
		public TraderCard traderCard_0;
	}

	// Token: 0x0200250E RID: 9486
	[CompilerGenerated]
	public class Class585
	{
		// Token: 0x0601162B RID: 71211 RVA: 0x00234A58 File Offset: 0x00232C58
		public bool method_0(TraderCard.TraderCardState currentState)
		{
			return currentState.State == this.state;
		}

		// Token: 0x0400DADE RID: 56030
		public TraderCard.ETraderCardState state;
	}
}
