using System;
using ChatShared;
using UnityEngine;

namespace EFT.UI.Chat
{
	// Token: 0x0200204F RID: 8271
	public class MessageFork : UIElement
	{
		// Token: 0x06010161 RID: 65889 RVA: 0x00612AB0 File Offset: 0x00610CB0
		public void Show(GClass3935 data)
		{
			ChatMessageClass message = data.Message;
			SocialNetworkClass socialNetwork = data.SocialNetwork;
			EMessageType dialogueType = data.DialogueType;
			EMessageViewType messageType = data.MessageType;
			UpdatableChatMember member = data.Member;
			GClass1068 quote = data.Quote;
			Action<ChatMessageClass> itemsTransfer = data.ItemsTransfer;
			Action<ChatMessageClass, Vector2> contextMenuClicked = data.ContextMenuClicked;
			Action<ChatMessageClass> messageDoubleClicked = data.MessageDoubleClicked;
			Action<string> offerSelected = data.OfferSelected;
			base.ShowGameObject();
			switch (messageType)
			{
			case EMessageViewType.YourMessage:
				this._yourChatMessage.Show(message, member, quote, contextMenuClicked, messageDoubleClicked, offerSelected);
				return;
			case EMessageViewType.OpponentMessage:
				this._opponentChatMessage.Show(message, member, quote, contextMenuClicked, messageDoubleClicked, offerSelected);
				return;
			case EMessageViewType.SystemMessage:
				if (dialogueType != EMessageType.SystemMessage && message.Params != null)
				{
					this._systemMessage.Show(message.ToSystemMessageWithParams(), socialNetwork.SystemMember, quote, contextMenuClicked, messageDoubleClicked, offerSelected);
					return;
				}
				this._attachmentMessage.Show(message.ToSystemMessage(), socialNetwork.SystemMember, quote, contextMenuClicked, messageDoubleClicked, itemsTransfer, offerSelected);
				return;
			case EMessageViewType.TraderMessage:
				this._attachmentMessage.Show(message, member, quote, contextMenuClicked, messageDoubleClicked, itemsTransfer, offerSelected);
				return;
			default:
				throw new ArgumentOutOfRangeException(messageType.ToString(), messageType, null);
			}
		}

		// Token: 0x06010162 RID: 65890 RVA: 0x00226AE8 File Offset: 0x00224CE8
		public override void Close()
		{
			this._systemMessage.Close();
			this._attachmentMessage.Close();
			this._yourChatMessage.Close();
			this._opponentChatMessage.Close();
			base.Close();
		}

		// Token: 0x0400C580 RID: 50560
		[SerializeField]
		private MessageView _yourChatMessage;

		// Token: 0x0400C581 RID: 50561
		[SerializeField]
		private MessageView _opponentChatMessage;

		// Token: 0x0400C582 RID: 50562
		[SerializeField]
		private MessageView _systemMessage;

		// Token: 0x0400C583 RID: 50563
		[SerializeField]
		private AttachmentMessageView _attachmentMessage;
	}
}
