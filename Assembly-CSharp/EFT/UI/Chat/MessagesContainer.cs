using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using EFT.UI.Utilities.LightScroller;
using UnityEngine;

namespace EFT.UI.Chat
{
	// Token: 0x02002051 RID: 8273
	public class MessagesContainer : UIElement
	{
		// Token: 0x06010166 RID: 65894 RVA: 0x00226B59 File Offset: 0x00224D59
		public override void Display()
		{
			base.Display();
			this.method_0();
		}

		// Token: 0x06010167 RID: 65895 RVA: 0x00612BD4 File Offset: 0x00610DD4
		public void Show(SocialNetworkClass social, ChatScreen screen, DialogueClass dialogue, Action<ChatMessageClass> onItemsTransferClicked, Action<string> onOfferSelected)
		{
			this.UI.Dispose();
			this.socialNetworkClass = social;
			this.chatScreen_0 = screen;
			this.dialogueClass = dialogue;
			this.action_1 = onItemsTransferClicked;
			this.action_0 = onOfferSelected;
			this.gclass1629_0 = new GClass1629<ChatMessageClass, GClass3935>(dialogue.ChatMessages, new GClass1629<ChatMessageClass, GClass3935>.GDelegate63(this.method_1), new Comparison<GClass3935>(GClass3935.Comparer));
			if (this.dialogueClass.Updating)
			{
				this._loader.SetActive(true);
			}
			this.UI.AddDisposable(dialogue.OnLastMessageUpdated.Subscribe(new Action<ChatMessageClass>(this.method_5)));
			this.UI.SubscribeEvent<bool>(dialogue.OnDialogueLoadingStatus, new Action<bool>(this.method_6));
			this.UI.AddDisposable<LightScroller>(this._scroller);
			this.UI.AddDisposable<GClass1629<ChatMessageClass, GClass3935>>(this.gclass1629_0);
			this._scroller.Show<GClass3935, MessageFork>(this.gclass1629_0, new LightScroller.GDelegate86<GClass3935, MessageFork>(this.method_7), new LightScroller.GDelegate87<GClass3935, Enum>(MessagesContainer.Class3386.class3386_0.method_0), new Action<GClass3935, MessageFork>(MessagesContainer.Class3386.class3386_0.method_1));
			this.method_4();
			this.Display();
		}

		// Token: 0x06010168 RID: 65896 RVA: 0x00612D20 File Offset: 0x00610F20
		public void method_0()
		{
			if (this.dialogueClass.IsMultiUsersDialog)
			{
				if (this._chatMembersPanel.gameObject.activeSelf)
				{
					this._chatMembersPanel.Close();
				}
				this._chatMembersPanel.Show(this.socialNetworkClass, this.dialogueClass.ActiveUsers);
				return;
			}
			this._chatMembersPanel.Close();
		}

		// Token: 0x06010169 RID: 65897 RVA: 0x00612D80 File Offset: 0x00610F80
		public bool method_1(ChatMessageClass info, out GClass3935 messageData)
		{
			GClass1068 quote = null;
			if (info.ReplyTo != null)
			{
				quote = ((info.ReplyTo.Type == EMessageType.SystemMessage) ? new GClass1068(string.Empty, info.ReplyTo.SystemText.SubstringIfNecessary(50)) : new GClass1068((info.ReplyTo.Member != null) ? info.ReplyTo.Member.LocalizedNickname : string.Empty, info.ReplyTo.Text.SubstringIfNecessary(50)));
			}
			EMessageViewType messageType = EMessageViewType.OpponentMessage;
			if (info.Member.Id == this.socialNetworkClass.PlayerMember.Id)
			{
				messageType = EMessageViewType.YourMessage;
			}
			else if (info.Type == EMessageType.SystemMessage && (info.Params != null || info.Type == EMessageType.SystemMessage))
			{
				messageType = EMessageViewType.SystemMessage;
			}
			else if (info.Type == EMessageType.InsuranceReturn || info.Type == EMessageType.BtrItemsDelivery || info.Type == EMessageType.QuestFail || info.Type == EMessageType.QuestStart || info.Type == EMessageType.QuestSuccess || info.Type == EMessageType.MessageWithItems || info.Type == EMessageType.FleamarketMessage || info.Type == EMessageType.InitialSupport)
			{
				messageType = EMessageViewType.TraderMessage;
			}
			messageData = new GClass3935
			{
				LocalDateTime = info.LocalDateTime,
				Message = info,
				SocialNetwork = this.socialNetworkClass,
				DialogueType = this.dialogueClass.Type,
				MessageType = messageType,
				Member = this.method_2(info),
				Quote = quote,
				ItemsTransfer = this.action_1,
				ContextMenuClicked = new Action<ChatMessageClass, Vector2>(this.method_3),
				MessageDoubleClicked = new Action<ChatMessageClass>(this.chatScreen_0.SetQuotedMessage),
				OfferSelected = this.action_0
			};
			return true;
		}

		// Token: 0x0601016A RID: 65898 RVA: 0x00612F2C File Offset: 0x0061112C
		public void Update()
		{
			if (Input.GetKeyDown(KeyCode.PageUp))
			{
				this._scroller.SetScrollPosition(1f);
			}
			if (Input.GetKeyDown(KeyCode.PageDown))
			{
				this.method_4();
			}
			if (this.dialogueClass != null && this.gclass1629_0.Any<GClass3935>())
			{
				SocialNetworkClass socialNetworkClass = this.socialNetworkClass;
				if (((socialNetworkClass != null) ? socialNetworkClass.SelectedDialogue : null) == this.dialogueClass && !this.dialogueClass.FullyRead && !this.dialogueClass.Updating && this._scroller.NormalizedScrollPosition > 0.99f)
				{
					GClass3935 gclass = this.gclass1629_0.Last<GClass3935>();
					if (gclass == null)
					{
						Debug.LogError("Last message is null");
						return;
					}
					this.socialNetworkClass.UpdateDialogMessages(this.dialogueClass, gclass.Message.UtcDateTime.ToUnixTime());
				}
			}
		}

		// Token: 0x0601016B RID: 65899 RVA: 0x00613004 File Offset: 0x00611204
		public UpdatableChatMember method_2(ChatMessageClass message)
		{
			EMessageType type = message.Type;
			if (type != EMessageType.NpcTraderMessage && type != EMessageType.FleamarketMessage)
			{
				if (type != EMessageType.SystemMessage)
				{
					return message.Member;
				}
				return this.socialNetworkClass.SystemMember;
			}
			else
			{
				MessagesContainer.Class3387 @class = new MessagesContainer.Class3387();
				if (Singleton<BackendConfigSettingsClass>.Instance.TradersSettings.TryGetValue(message.Member.Id, out @class.traderSettings))
				{
					return UpdatableChatMember.FindOrCreate(message.Member.Id, new Func<string, UpdatableChatMember>(@class.method_0));
				}
				return this.socialNetworkClass.SystemMember;
			}
		}

		// Token: 0x0601016C RID: 65900 RVA: 0x00226B67 File Offset: 0x00224D67
		public void method_3(ChatMessageClass message, Vector2 pos)
		{
			this._contextMenu.Show<EMessageContextInteraction>(pos, new GClass3786(this.chatScreen_0, this.socialNetworkClass, this._banTimeWindow, this.dialogueClass, message), null, null);
		}

		// Token: 0x0601016D RID: 65901 RVA: 0x00226B95 File Offset: 0x00224D95
		public void method_4()
		{
			this._scroller.SetScrollPosition(0f);
		}

		// Token: 0x0601016E RID: 65902 RVA: 0x00226BA7 File Offset: 0x00224DA7
		public override void Close()
		{
			base.Close();
			this._chatMembersPanel.Close();
		}

		// Token: 0x06010170 RID: 65904 RVA: 0x00226BC2 File Offset: 0x00224DC2
		[CompilerGenerated]
		public void method_5(ChatMessageClass message)
		{
			this.method_4();
		}

		// Token: 0x06010171 RID: 65905 RVA: 0x00226BCA File Offset: 0x00224DCA
		[CompilerGenerated]
		public void method_6(bool isLoading)
		{
			this._loader.SetActive(isLoading);
		}

		// Token: 0x06010172 RID: 65906 RVA: 0x00226BD8 File Offset: 0x00224DD8
		[CompilerGenerated]
		public MessageFork method_7(GClass3935 messageData)
		{
			return this._cellViewPrefab;
		}

		// Token: 0x0400C58F RID: 50575
		[SerializeField]
		private LightScroller _scroller;

		// Token: 0x0400C590 RID: 50576
		[SerializeField]
		private MessageFork _cellViewPrefab;

		// Token: 0x0400C591 RID: 50577
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400C592 RID: 50578
		[SerializeField]
		private SimpleContextMenu _contextMenu;

		// Token: 0x0400C593 RID: 50579
		[SerializeField]
		private BanTimeWindow _banTimeWindow;

		// Token: 0x0400C594 RID: 50580
		[SerializeField]
		private ChatMembersPanel _chatMembersPanel;

		// Token: 0x0400C595 RID: 50581
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x0400C596 RID: 50582
		private ChatScreen chatScreen_0;

		// Token: 0x0400C597 RID: 50583
		private DialogueClass dialogueClass;

		// Token: 0x0400C598 RID: 50584
		private GClass1629<ChatMessageClass, GClass3935> gclass1629_0;

		// Token: 0x0400C599 RID: 50585
		private IEnumerable<ChatMessageClass> ienumerable_0;

		// Token: 0x0400C59A RID: 50586
		private Action<string> action_0;

		// Token: 0x0400C59B RID: 50587
		private Action<ChatMessageClass> action_1;

		// Token: 0x020037A3 RID: 14243
		[CompilerGenerated]
		[Serializable]
		public class Class3386
		{
			// Token: 0x0601557B RID: 87419 RVA: 0x00260296 File Offset: 0x0025E496
			public Enum method_0(GClass3935 messageData)
			{
				return EMessageType.UserMessage;
			}

			// Token: 0x0601557C RID: 87420 RVA: 0x0026029E File Offset: 0x0025E49E
			public void method_1(GClass3935 messageData, MessageFork view)
			{
				view.Show(messageData);
			}

			// Token: 0x04012149 RID: 74057
			public static readonly MessagesContainer.Class3386 class3386_0 = new MessagesContainer.Class3386();

			// Token: 0x0401214A RID: 74058
			public static LightScroller.GDelegate87<GClass3935, Enum> gdelegate87_0;

			// Token: 0x0401214B RID: 74059
			public static Action<GClass3935, MessageFork> action_0;
		}

		// Token: 0x020037A4 RID: 14244
		[CompilerGenerated]
		public class Class3387
		{
			// Token: 0x0601557E RID: 87422 RVA: 0x002602AF File Offset: 0x0025E4AF
			public UpdatableChatMember method_0(string id)
			{
				UpdatableChatMember updatableChatMember = new UpdatableChatMember(id);
				updatableChatMember.UpdateFromTrader(this.traderSettings);
				return updatableChatMember;
			}

			// Token: 0x0401214C RID: 74060
			public BackendConfigSettingsClass.TraderSettings traderSettings;
		}
	}
}
