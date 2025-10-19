using System;
using System.Runtime.CompilerServices;
using ChatShared;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Chat
{
	// Token: 0x0200203D RID: 8253
	public class AttachmentMessageView : MessageView
	{
		// Token: 0x17002A91 RID: 10897
		// (get) Token: 0x060100C9 RID: 65737 RVA: 0x002261A8 File Offset: 0x002243A8
		public DateTime DateTime_0
		{
			get
			{
				return this.DialogueChatMessage.UtcDateTime.Add(this.timeSpan_0);
			}
		}

		// Token: 0x17002A92 RID: 10898
		// (get) Token: 0x060100CA RID: 65738 RVA: 0x002261C0 File Offset: 0x002243C0
		public bool Boolean_0
		{
			get
			{
				return this.DateTime_0 > EFTDateTimeClass.UtcNow;
			}
		}

		// Token: 0x17002A93 RID: 10899
		// (get) Token: 0x060100CB RID: 65739 RVA: 0x002261D2 File Offset: 0x002243D2
		public bool Boolean_1
		{
			get
			{
				return this.DialogueChatMessage.DisplayRewardStatus;
			}
		}

		// Token: 0x060100CC RID: 65740 RVA: 0x002261DF File Offset: 0x002243DF
		public void Awake()
		{
			this._transferButtonSpawner.OnClick.AddListener(new UnityAction(this.method_4));
		}

		// Token: 0x060100CD RID: 65741 RVA: 0x006102DC File Offset: 0x0060E4DC
		public void Show(ChatMessageClass chatMessage, UpdatableChatMember member, [CanBeNull] GClass1068 quote, Action<ChatMessageClass, Vector2> onMessageClicked, Action<ChatMessageClass> onMessageDoubleClicked, Action<ChatMessageClass> onItemsTransfer, Action<string> onOfferSelected)
		{
			this.UI.Dispose();
			base.Show(chatMessage, member, quote, onMessageClicked, onMessageDoubleClicked, onOfferSelected);
			this.UI.AddDisposable(LocaleManagerClass.LocaleManagerClass.AddLocaleUpdateListener(new Action(this.method_3)));
			this.action_4 = onItemsTransfer;
			this.dateTime_0 = DateTime.MinValue;
			if (this._messageAttachmentsObject == null)
			{
				return;
			}
			this._messageAttachmentsObject.SetActive(this.DialogueChatMessage.HasRewards);
			this._insuranceLimiter.SetActive(this.DialogueChatMessage.HasRewards);
			if (!chatMessage.HasRewards)
			{
				return;
			}
			this.long_0 = chatMessage.MaxStorageTime;
			this.timeSpan_0 = TimeSpan.FromSeconds((double)((this.long_0 > 0L) ? this.long_0 : 2147483647L));
			this.UI.AddDisposable(this.DialogueChatMessage.UpdateRewardStatus.Bind(new Action(this.method_2)));
			this.method_0(chatMessage.Type);
		}

		// Token: 0x060100CE RID: 65742 RVA: 0x006103E8 File Offset: 0x0060E5E8
		public void method_0(EMessageType type)
		{
			switch (type)
			{
			case EMessageType.FleamarketMessage:
			case EMessageType.SystemMessage:
			case EMessageType.MessageWithItems:
			case EMessageType.InitialSupport:
				this._messageBackground.color = this._systemColor;
				this._messageDescriptionLabel.color = this._systemTextColor;
				this._messageIcon.sprite = this._systemIcon;
				goto IL_121;
			case EMessageType.InsuranceReturn:
				this._messageBackground.color = this._insuranceColor;
				this._messageDescriptionLabel.color = this._insuranceTextColor;
				this._messageIcon.sprite = this._insuranceIcon;
				goto IL_121;
			case EMessageType.QuestStart:
			case EMessageType.QuestFail:
			case EMessageType.QuestSuccess:
				this._messageBackground.color = this._questColor;
				this._messageDescriptionLabel.color = this._questTextColor;
				this._messageIcon.sprite = this._questIcon;
				goto IL_121;
			case EMessageType.BtrItemsDelivery:
				this._messageBackground.color = this._deliveryColor;
				this._messageDescriptionLabel.color = this._insuranceTextColor;
				this._messageIcon.sprite = this._deliveryIcon;
				goto IL_121;
			}
			throw new ArgumentOutOfRangeException("type", type, null);
			IL_121:
			this._messageIcon.SetNativeSize();
			this.method_1(type);
		}

		// Token: 0x060100CF RID: 65743 RVA: 0x00610528 File Offset: 0x0060E728
		public void method_1(EMessageType type)
		{
			if (this._messageDescriptionLabel == null)
			{
				return;
			}
			switch (type)
			{
			case EMessageType.FleamarketMessage:
			case EMessageType.SystemMessage:
			case EMessageType.MessageWithItems:
			case EMessageType.InitialSupport:
				this._messageDescriptionLabel.text = "Incoming package".Localized(null);
				return;
			case EMessageType.InsuranceReturn:
				this._messageDescriptionLabel.text = "Insurance return".Localized(null);
				return;
			case EMessageType.QuestStart:
				this._messageDescriptionLabel.text = "Quest start".Localized(null);
				return;
			case EMessageType.QuestFail:
				this._messageDescriptionLabel.text = "Quest fail".Localized(null);
				return;
			case EMessageType.QuestSuccess:
				this._messageDescriptionLabel.text = "Quest success".Localized(null);
				return;
			case EMessageType.BtrItemsDelivery:
				this._messageDescriptionLabel.text = "BtrItemsDeliveryHeader".Localized(null);
				return;
			}
			throw new ArgumentOutOfRangeException("type", type, null);
		}

		// Token: 0x060100D0 RID: 65744 RVA: 0x0061061C File Offset: 0x0060E81C
		public new void Update()
		{
			if (this.DialogueChatMessage == null)
			{
				return;
			}
			DateTime utcNow = EFTDateTimeClass.UtcNow;
			DateTime t = this.dateTime_0.AddSeconds(1.0);
			if (!(utcNow < t) && !(utcNow == this.dateTime_0) && this.long_0 != 0L)
			{
				this.dateTime_0 = utcNow;
				if (this.Boolean_0)
				{
					TimeSpan timeSpan = this.DateTime_0 - utcNow;
					this._timeToGetLabel.text = ((timeSpan.Days <= 0) ? string.Format("({0:D2}:{1:D2}:{2:D2})", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds) : string.Format("({0:D2}:{1:D2}:{2:D2}:{3:D2})", new object[]
					{
						timeSpan.Days,
						timeSpan.Hours,
						timeSpan.Minutes,
						timeSpan.Seconds
					}));
				}
				this.method_2();
				return;
			}
		}

		// Token: 0x060100D1 RID: 65745 RVA: 0x002261FD File Offset: 0x002243FD
		public void OnEnable()
		{
			if (this.DialogueChatMessage != null)
			{
				this.method_2();
			}
		}

		// Token: 0x060100D2 RID: 65746 RVA: 0x0061072C File Offset: 0x0060E92C
		public void method_2()
		{
			this._timeToGetLabel.gameObject.SetActive(this.Boolean_0 && this.Boolean_1 && this.long_0 > 0L);
			bool flag = !this.Boolean_0 && this.long_0 > 0L;
			this._outOfTimeLabel.gameObject.SetActive(flag);
			this._receivedLabel.gameObject.SetActive(!this.Boolean_1 && !flag);
			this._transferButtonSpawner.gameObject.SetActive(this.Boolean_1 && this.Boolean_0);
		}

		// Token: 0x060100D3 RID: 65747 RVA: 0x0022620D File Offset: 0x0022440D
		public void method_3()
		{
			base.SetSenderName();
			base.SetSenderMessage(this.DialogueChatMessage);
			this.method_1(this.DialogueChatMessage.Type);
		}

		// Token: 0x060100D4 RID: 65748 RVA: 0x00226232 File Offset: 0x00224432
		public override void UpdateMessageStatus()
		{
			if (this._messageAttachmentsObject != null)
			{
				this.method_2();
			}
		}

		// Token: 0x060100D6 RID: 65750 RVA: 0x00226250 File Offset: 0x00224450
		[CompilerGenerated]
		public void method_4()
		{
			Action<ChatMessageClass> action = this.action_4;
			if (action == null)
			{
				return;
			}
			action(this.DialogueChatMessage);
		}

		// Token: 0x0400C4A0 RID: 50336
		[SerializeField]
		private DefaultUIButton _transferButtonSpawner;

		// Token: 0x0400C4A1 RID: 50337
		[SerializeField]
		private LocalizedText _receivedLabel;

		// Token: 0x0400C4A2 RID: 50338
		[SerializeField]
		private LocalizedText _outOfTimeLabel;

		// Token: 0x0400C4A3 RID: 50339
		[SerializeField]
		private TextMeshProUGUI _timeToGetLabel;

		// Token: 0x0400C4A4 RID: 50340
		[SerializeField]
		private Image _messageIcon;

		// Token: 0x0400C4A5 RID: 50341
		[SerializeField]
		private Sprite _insuranceIcon;

		// Token: 0x0400C4A6 RID: 50342
		[SerializeField]
		private Sprite _questIcon;

		// Token: 0x0400C4A7 RID: 50343
		[SerializeField]
		private Sprite _systemIcon;

		// Token: 0x0400C4A8 RID: 50344
		[SerializeField]
		private Sprite _deliveryIcon;

		// Token: 0x0400C4A9 RID: 50345
		[SerializeField]
		private TextMeshProUGUI _messageDescriptionLabel;

		// Token: 0x0400C4AA RID: 50346
		[SerializeField]
		private Color _insuranceTextColor;

		// Token: 0x0400C4AB RID: 50347
		[SerializeField]
		private Color _questTextColor;

		// Token: 0x0400C4AC RID: 50348
		[SerializeField]
		private Color _systemTextColor;

		// Token: 0x0400C4AD RID: 50349
		[SerializeField]
		private Image _messageBackground;

		// Token: 0x0400C4AE RID: 50350
		[SerializeField]
		private GameObject _insuranceLimiter;

		// Token: 0x0400C4AF RID: 50351
		[SerializeField]
		private GameObject _messageAttachmentsObject;

		// Token: 0x0400C4B0 RID: 50352
		[SerializeField]
		private Color _insuranceColor;

		// Token: 0x0400C4B1 RID: 50353
		[SerializeField]
		private Color _questColor;

		// Token: 0x0400C4B2 RID: 50354
		[SerializeField]
		private Color _systemColor;

		// Token: 0x0400C4B3 RID: 50355
		[SerializeField]
		private Color _deliveryColor;

		// Token: 0x0400C4B4 RID: 50356
		private Action action_3;

		// Token: 0x0400C4B5 RID: 50357
		private Action<ChatMessageClass> action_4;

		// Token: 0x0400C4B6 RID: 50358
		private DateTime dateTime_0;

		// Token: 0x0400C4B7 RID: 50359
		private TimeSpan timeSpan_0;

		// Token: 0x0400C4B8 RID: 50360
		private long long_0;
	}
}
