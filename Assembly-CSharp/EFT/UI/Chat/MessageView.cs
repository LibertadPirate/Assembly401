using System;
using System.Linq;
using ChatShared;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Chat
{
	// Token: 0x02002052 RID: 8274
	public class MessageView : UIElement, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x06010173 RID: 65907 RVA: 0x0061308C File Offset: 0x0061128C
		public void Show(ChatMessageClass chatMessage, UpdatableChatMember chatMember, [CanBeNull] GClass1068 quote, Action<ChatMessageClass, Vector2> onMessageClicked, Action<ChatMessageClass> onMessageDoubleClicked, Action<string> onOfferSelected)
		{
			base.ShowGameObject();
			this.DialogueChatMessage = chatMessage;
			this.updatableChatMember_0 = chatMember;
			this.action_0 = onMessageClicked;
			this.action_1 = onMessageDoubleClicked;
			this.action_2 = onOfferSelected;
			if (this._quoteGameObject != null)
			{
				this._quoteGameObject.SetActive(quote != null);
				if (quote != null)
				{
					this._quotedName.gameObject.SetActive(!string.IsNullOrEmpty(quote.QuotedNickname));
					this._quotedName.text = quote.QuotedNickname;
					this._quotedMessage.text = quote.QuotedText;
				}
			}
			this.SetSenderName();
			this.SetSenderMessage(chatMessage);
			DateTime localDateTime = chatMessage.LocalDateTime;
			this._timestampLabel.text = localDateTime.ToString(((EFTDateTimeClass.Now.ToLocalTime() - localDateTime).TotalDays < 1.0) ? "HH:mm" : "dd/MM");
			if (this._specialIcon != null && chatMember.Info != null)
			{
				this._specialIcon.Show(chatMember.Info.SelectedMemberCategory, null, true, 0);
			}
		}

		// Token: 0x06010174 RID: 65908 RVA: 0x006131AC File Offset: 0x006113AC
		public void SetSenderName()
		{
			if (this._senderName == null)
			{
				return;
			}
			if (MessageView.emessageType_0.Contains(this.DialogueChatMessage.Type))
			{
				this._senderName.text = (this.updatableChatMember_0.Id + " Nickname").Localized(null);
				return;
			}
			if (this.updatableChatMember_0.Info == null)
			{
				return;
			}
			string str = (this.updatableChatMember_0.Info.Level > 0) ? (" [" + this.updatableChatMember_0.Info.Level.ToString() + "]") : string.Empty;
			this._senderName.text = this.updatableChatMember_0.LocalizedNickname + str;
			this._senderName.gameObject.SetActive(this.updatableChatMember_0.HasNickname);
		}

		// Token: 0x06010175 RID: 65909 RVA: 0x00226BE0 File Offset: 0x00224DE0
		public void SetSenderMessage(ChatMessageClass message)
		{
			if (this._senderMessage == null)
			{
				return;
			}
			this._senderMessage.SetText(message.ParsedText(), new Action<PointerEventData>(this.OnPointerClick), this.action_2);
		}

		// Token: 0x06010176 RID: 65910 RVA: 0x00226C15 File Offset: 0x00224E15
		public virtual void UpdateMessageStatus()
		{
		}

		// Token: 0x06010177 RID: 65911 RVA: 0x00226C17 File Offset: 0x00224E17
		public void Update()
		{
			if (this.bool_0)
			{
				this.float_1 += Time.deltaTime;
			}
			if (this.float_1 < 0.3f)
			{
				return;
			}
			this.float_1 = 0f;
			this.bool_0 = false;
		}

		// Token: 0x06010178 RID: 65912 RVA: 0x0061328C File Offset: 0x0061148C
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			if (this.DialogueChatMessage == null)
			{
				return;
			}
			if (eventData.button == PointerEventData.InputButton.Right)
			{
				this.action_0(this.DialogueChatMessage, eventData.position);
			}
			if (this.bool_0 && this.float_1 < 0.3f)
			{
				this.action_1(this.DialogueChatMessage);
			}
			if (eventData.button == PointerEventData.InputButton.Left && !this.bool_0)
			{
				this.bool_0 = true;
			}
		}

		// Token: 0x06010179 RID: 65913 RVA: 0x00226C53 File Offset: 0x00224E53
		public override void Close()
		{
			base.Close();
			this.DialogueChatMessage = null;
		}

		// Token: 0x0400C59C RID: 50588
		[SerializeField]
		private TextMeshProUGUI _senderName;

		// Token: 0x0400C59D RID: 50589
		[SerializeField]
		private ClickableUIText _senderMessage;

		// Token: 0x0400C59E RID: 50590
		[SerializeField]
		private TextMeshProUGUI _timestampLabel;

		// Token: 0x0400C59F RID: 50591
		[SerializeField]
		private GameObject _quoteGameObject;

		// Token: 0x0400C5A0 RID: 50592
		[SerializeField]
		private TextMeshProUGUI _quotedName;

		// Token: 0x0400C5A1 RID: 50593
		[SerializeField]
		private TextMeshProUGUI _quotedMessage;

		// Token: 0x0400C5A2 RID: 50594
		[SerializeField]
		private ChatSpecialIcon _specialIcon;

		// Token: 0x0400C5A3 RID: 50595
		protected ChatMessageClass DialogueChatMessage;

		// Token: 0x0400C5A4 RID: 50596
		private UpdatableChatMember updatableChatMember_0;

		// Token: 0x0400C5A5 RID: 50597
		private Action<ChatMessageClass, Vector2> action_0;

		// Token: 0x0400C5A6 RID: 50598
		private Action<ChatMessageClass> action_1;

		// Token: 0x0400C5A7 RID: 50599
		private Action<string> action_2;

		// Token: 0x0400C5A8 RID: 50600
		private const float float_0 = 0.3f;

		// Token: 0x0400C5A9 RID: 50601
		private float float_1;

		// Token: 0x0400C5AA RID: 50602
		private bool bool_0;

		// Token: 0x0400C5AB RID: 50603
		private static readonly EMessageType[] emessageType_0 = new EMessageType[]
		{
			EMessageType.AuctionMessage,
			EMessageType.FleamarketMessage,
			EMessageType.InsuranceReturn,
			EMessageType.BtrItemsDelivery,
			EMessageType.NpcTraderMessage,
			EMessageType.QuestFail,
			EMessageType.QuestStart,
			EMessageType.QuestSuccess,
			EMessageType.MessageWithItems,
			EMessageType.InitialSupport
		};
	}
}
