using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using Diz.Binding;
using EFT.Communications;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Chat
{
	// Token: 0x02002044 RID: 8260
	public class ChatScreen : UIScreen, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x17002A94 RID: 10900
		// (get) Token: 0x060100FE RID: 65790 RVA: 0x00226463 File Offset: 0x00224663
		public GameObject GameObject_0
		{
			get
			{
				return this._chatScreenObject;
			}
		}

		// Token: 0x17002A95 RID: 10901
		// (get) Token: 0x060100FF RID: 65791 RVA: 0x00611030 File Offset: 0x0060F230
		public ChatMessageClass ChatMessageClass
		{
			get
			{
				return new ChatMessageClass
				{
					_id = string.Empty,
					LocalDateTime = EFTDateTimeClass.Now,
					UtcDateTime = EFTDateTimeClass.UtcNow,
					Text = this._chatInputField.text,
					Type = this.socialNetworkClass.SelectedDialogue.Type,
					Member = this.socialNetworkClass.PlayerMember,
					ReplyTo = this.socialNetworkClass.ReplyToMessage
				};
			}
		}

		// Token: 0x06010100 RID: 65792 RVA: 0x006110AC File Offset: 0x0060F2AC
		public void Awake()
		{
			this._captionPanel.AddComponent<UIDragComponent>().Init(this.RectTransform, true);
			this._closeButton.onClick.AddListener(new UnityAction(this.Close));
			this._createGroupDialog.onClick.AddListener(new UnityAction(this.method_14));
			this._friendsButton.onClick.AddListener(new UnityAction(this.method_15));
			SocialNetworkClass.MuteChatSounds = PlayerPrefHelperClass.GetBool("ChatSoundState", false);
			this._switchableParamsButton.AddSubscription(new Action(ChatScreen.Class3376.class3376_0.method_0), SocialNetworkClass.MuteChatSounds);
			this._sendButton.OnClick.AddListener(new UnityAction(this.method_10));
			if (MonoBehaviourSingleton<PreloaderUI>.Instantiated)
			{
				MonoBehaviourSingleton<PreloaderUI>.Instance.SetCanvasAsParent(this.GameObject_0);
			}
		}

		// Token: 0x06010101 RID: 65793 RVA: 0x00611198 File Offset: 0x0060F398
		public void Show(SocialNetworkClass social, InfoClass profileInfo, TraderControllerClass itemController, Action<IEnumerable<ChatMessageClass>, DateTime?> onTransferItems, Action<string> onOfferSelected)
		{
			this.ShowGameObject(false);
			base.CorrectPosition(default(MarginsStruct));
			this.socialNetworkClass = social;
			this.infoClass = profileInfo;
			this.traderControllerClass = itemController;
			this.action_0 = onTransferItems;
			this.action_1 = onOfferSelected;
			this.socialNetworkClass.SetChatScreenOpenStatus(true);
			this._dialoguesContainer.Show(this.socialNetworkClass, new Action<DialogueClass>(this.method_3), new Action<DialogueClass, DialogueView>(this.method_5), new Action<DialogueClass>(this.method_8));
			this.UI.BindEvent<DialogueClass>(this.socialNetworkClass.OnDialogueSelectedGlobal, new Action<DialogueClass>(this.method_4), this.socialNetworkClass.SelectedDialogue);
			this.UI.BindEvent(this.socialNetworkClass.FriendsList.ItemsChanged, new Action(this.method_12));
			this.UI.BindEvent(this.socialNetworkClass.InputFriendsInvitations.ItemsChanged, new Action(this.method_12));
			this.UI.BindEvent(this.socialNetworkClass.OutputFriendsInvitations.ItemsChanged, new Action(this.method_12));
			this.infoClass.OnBanChanged += this.method_2;
			this.method_2(EBanType.Friends);
			this.UI.AddDisposable(new Action(this.method_16));
			this.SetQuotedMessage(null);
		}

		// Token: 0x06010102 RID: 65794 RVA: 0x0022646B File Offset: 0x0022466B
		public void method_2(EBanType banType = EBanType.Friends)
		{
			if (banType != EBanType.Friends)
			{
				return;
			}
			if (this.infoClass.GetBan(EBanType.Friends) != null)
			{
				this._friendsBlocker.StartBlock("Exhibition/BlockedMessage");
				return;
			}
			this._friendsBlocker.RemoveBlock();
		}

		// Token: 0x06010103 RID: 65795 RVA: 0x00611300 File Offset: 0x0060F500
		public void Update()
		{
			bool flag = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
			if (Input.GetKeyDown(KeyCode.Return) && !flag && this._chatInputField.text.Length > 0)
			{
				this._chatInputField.text = this._chatInputField.text.Remove(this._chatInputField.text.Length - 1);
				this.method_10();
			}
			this.method_9();
		}

		// Token: 0x06010104 RID: 65796 RVA: 0x0022649C File Offset: 0x0022469C
		public void method_3(DialogueClass dialog)
		{
			this.socialNetworkClass.AllAttachmentsFromDialog(dialog._id, new Action<ChatMessageClass[]>(this.method_17));
		}

		// Token: 0x06010105 RID: 65797 RVA: 0x00611380 File Offset: 0x0060F580
		public void method_4(DialogueClass dialog)
		{
			this._quoteGameObject.SetActive(false);
			this._quoteLabel.text = string.Empty;
			if (dialog != null)
			{
				return;
			}
			foreach (KeyValuePair<DialogueClass, MessagesContainer> keyValuePair in this.dictionary_0)
			{
				keyValuePair.Value.HideGameObject();
			}
			this._inputPanel.CloseMessageSendBlock(null);
			this._chatMembersPanel.Close();
		}

		// Token: 0x06010106 RID: 65798 RVA: 0x00611410 File Offset: 0x0060F610
		public void method_5(DialogueClass dialogue, DialogueView dialogueView)
		{
			this.method_11();
			foreach (KeyValuePair<DialogueClass, MessagesContainer> keyValuePair in this.dictionary_0)
			{
				keyValuePair.Value.HideGameObject();
			}
			MessagesContainer messagesContainer;
			if (this.dictionary_0.TryGetValue(dialogue, out messagesContainer))
			{
				messagesContainer.Display();
			}
			else
			{
				MessagesContainer messagesContainer2 = UnityEngine.Object.Instantiate<MessagesContainer>(this._messagesContainerTemplate, this._messagesContainerParent);
				messagesContainer2.transform.SetAsFirstSibling();
				messagesContainer2.Show(this.socialNetworkClass, this, dialogue, new Action<ChatMessageClass>(this.method_18), new Action<string>(this.method_19));
				this.dictionary_0.Add(dialogue, messagesContainer2);
			}
			this.socialNetworkClass.UpdateReadMessages();
		}

		// Token: 0x06010107 RID: 65799 RVA: 0x006114E4 File Offset: 0x0060F6E4
		public Task method_6(ChatMessageClass[] messages)
		{
			ChatScreen.Struct1229 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.chatScreen_0 = this;
			@struct.messages = messages;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ChatScreen.Struct1229>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06010108 RID: 65800 RVA: 0x00611530 File Offset: 0x0060F730
		public Task method_7(List<ChatMessageClass> messagesWithQuestItems, IEnumerable<Item> items)
		{
			ChatScreen.Struct1230 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.chatScreen_0 = this;
			@struct.messagesWithQuestItems = messagesWithQuestItems;
			@struct.items = items;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ChatScreen.Struct1230>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06010109 RID: 65801 RVA: 0x00611584 File Offset: 0x0060F784
		public void method_8(DialogueClass dialogue)
		{
			MessagesContainer messagesContainer;
			if (this.dictionary_0.TryGetValue(dialogue, out messagesContainer))
			{
				this.dictionary_0.Remove(dialogue);
				messagesContainer.Close();
				UnityEngine.Object.DestroyImmediate(messagesContainer.gameObject);
			}
		}

		// Token: 0x0601010A RID: 65802 RVA: 0x006115C0 File Offset: 0x0060F7C0
		public void SetQuotedMessage([CanBeNull] ChatMessageClass message)
		{
			this.socialNetworkClass.SetReplyToMessage(message);
			this._quoteGameObject.SetActive(message != null);
			if (message != null && message.Type == EMessageType.SystemMessage)
			{
				this._quoteLabel.text = ((message.Params != null) ? ("> " + string.Format(message.Params.Action.ToString().Localized(null), message.Params.Member.LocalizedNickname).SubstringIfNecessary(70)) : string.Empty);
			}
			else
			{
				this._quoteLabel.text = ((message != null) ? ("> " + message.Member.LocalizedNickname + ": " + message.Text.SubstringIfNecessary(70)) : string.Empty);
			}
			if (message != null)
			{
				this.method_11();
			}
		}

		// Token: 0x0601010B RID: 65803 RVA: 0x00611698 File Offset: 0x0060F898
		public void method_9()
		{
			if (this.socialNetworkClass == null)
			{
				return;
			}
			DateTime utcNow = EFTDateTimeClass.UtcNow;
			DateTime t = this.dateTime_0.AddSeconds(80.0);
			if (!(utcNow < t) && !(utcNow == this.dateTime_0))
			{
				this.socialNetworkClass.ReadDialogues(null);
				this.dateTime_0 = utcNow;
				return;
			}
		}

		// Token: 0x0601010C RID: 65804 RVA: 0x006116F4 File Offset: 0x0060F8F4
		public void method_10()
		{
			if (!string.IsNullOrEmpty(this._chatInputField.text) && this.socialNetworkClass.SelectedDialogue != null)
			{
				this.socialNetworkClass.SendMessage(this.socialNetworkClass.SelectedDialogue, this.socialNetworkClass.SelectedDialogue.Type, this.ChatMessageClass, new Action(ChatScreen.Class3376.class3376_0.method_8));
				this.SetQuotedMessage(null);
				this._chatInputField.text = string.Empty;
				this.method_11();
				return;
			}
		}

		// Token: 0x0601010D RID: 65805 RVA: 0x002264BB File Offset: 0x002246BB
		public void method_11()
		{
			this._chatInputField.ActivateInputField();
			this._chatInputField.Select();
		}

		// Token: 0x0601010E RID: 65806 RVA: 0x0061178C File Offset: 0x0060F98C
		public void method_12()
		{
			int count = this.socialNetworkClass.InputFriendsInvitations.Count;
			if (this.int_0 == this.socialNetworkClass.FriendsList.Count && this.int_1 == count)
			{
				return;
			}
			this.int_0 = this.socialNetworkClass.FriendsList.Count;
			this.int_1 = count;
			this._friendsButtonLabel.text = ((count <= 0) ? ("Friends".Localized(EStringCase.Upper) + ": " + this.int_0.ToString()) : string.Concat(new string[]
			{
				"Friends".Localized(EStringCase.Upper),
				": ",
				this.int_0.ToString(),
				" <color=#4cae3e>(+",
				count.ToString(),
				")</color>"
			}));
		}

		// Token: 0x0601010F RID: 65807 RVA: 0x002264D3 File Offset: 0x002246D3
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			this.method_13();
		}

		// Token: 0x06010110 RID: 65808 RVA: 0x002264DB File Offset: 0x002246DB
		public void method_13()
		{
			base.transform.SetAsLastSibling();
		}

		// Token: 0x06010111 RID: 65809 RVA: 0x00611864 File Offset: 0x0060FA64
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				if (this.socialNetworkClass.ReplyToMessage != null)
				{
					this.SetQuotedMessage(null);
				}
				else if (this._chatCreateDialoguePanel.gameObject.activeSelf)
				{
					this._chatCreateDialoguePanel.Close();
				}
				else if (this._chatFriendsPanel.gameObject.activeSelf)
				{
					this._chatFriendsPanel.Close();
				}
				else
				{
					Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
					this.Close();
				}
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x06010112 RID: 65810 RVA: 0x006118EC File Offset: 0x0060FAEC
		public override void Close()
		{
			this._dialoguesContainer.Close();
			this._messagesContainerTemplate.Close();
			this._chatCreateDialoguePanel.Close();
			this._chatFriendsPanel.Close();
			if (this.socialNetworkClass != null)
			{
				this.socialNetworkClass.ReadDialogues(null);
				this.socialNetworkClass.SetChatScreenOpenStatus(false);
			}
			MonoBehaviourSingleton<PreloaderUI>.Instance.MenuTaskBar.ChatToggle.isOn = false;
			base.Close();
		}

		// Token: 0x06010114 RID: 65812 RVA: 0x00226509 File Offset: 0x00224709
		[CompilerGenerated]
		public void method_14()
		{
			if (this._chatCreateDialoguePanel.gameObject.activeSelf)
			{
				this._chatCreateDialoguePanel.Close();
				return;
			}
			this._chatCreateDialoguePanel.Show(this.socialNetworkClass);
		}

		// Token: 0x06010115 RID: 65813 RVA: 0x0022653A File Offset: 0x0022473A
		[CompilerGenerated]
		public void method_15()
		{
			if (this._chatFriendsPanel.gameObject.activeSelf)
			{
				this._chatFriendsPanel.Close();
				return;
			}
			this._chatFriendsPanel.Show(this.socialNetworkClass);
		}

		// Token: 0x06010116 RID: 65814 RVA: 0x0022656B File Offset: 0x0022476B
		[CompilerGenerated]
		public void method_16()
		{
			this.infoClass.OnBanChanged -= this.method_2;
		}

		// Token: 0x06010117 RID: 65815 RVA: 0x00226584 File Offset: 0x00224784
		[CompilerGenerated]
		public void method_17(ChatMessageClass[] messages)
		{
			this.method_6(messages).HandleExceptions();
		}

		// Token: 0x06010118 RID: 65816 RVA: 0x00226592 File Offset: 0x00224792
		[CompilerGenerated]
		public void method_18(ChatMessageClass chatMessage)
		{
			this.method_6(new ChatMessageClass[]
			{
				chatMessage
			}).HandleExceptions();
		}

		// Token: 0x06010119 RID: 65817 RVA: 0x002265A9 File Offset: 0x002247A9
		[CompilerGenerated]
		public void method_19(string arg)
		{
			this.Close();
			this.action_1(arg);
		}

		// Token: 0x0400C4E7 RID: 50407
		private const float float_0 = 80f;

		// Token: 0x0400C4E8 RID: 50408
		[SerializeField]
		private GameObject _chatScreenObject;

		// Token: 0x0400C4E9 RID: 50409
		[SerializeField]
		private GameObject _captionPanel;

		// Token: 0x0400C4EA RID: 50410
		[SerializeField]
		private ChatMessageSendBlock _inputPanel;

		// Token: 0x0400C4EB RID: 50411
		[SerializeField]
		private ChatMembersPanel _chatMembersPanel;

		// Token: 0x0400C4EC RID: 50412
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400C4ED RID: 50413
		[SerializeField]
		private SwitchableParamsButton _switchableParamsButton;

		// Token: 0x0400C4EE RID: 50414
		[SerializeField]
		private Button _friendsButton;

		// Token: 0x0400C4EF RID: 50415
		[SerializeField]
		private CustomTextMeshProUGUI _friendsButtonLabel;

		// Token: 0x0400C4F0 RID: 50416
		[SerializeField]
		private Button _createGroupDialog;

		// Token: 0x0400C4F1 RID: 50417
		[SerializeField]
		private GameObject _quoteGameObject;

		// Token: 0x0400C4F2 RID: 50418
		[SerializeField]
		private CustomTextMeshProUGUI _quoteLabel;

		// Token: 0x0400C4F3 RID: 50419
		[SerializeField]
		private RectTransform _messagesContainerParent;

		// Token: 0x0400C4F4 RID: 50420
		[SerializeField]
		private MessagesContainer _messagesContainerTemplate;

		// Token: 0x0400C4F5 RID: 50421
		[SerializeField]
		private DialoguesContainer _dialoguesContainer;

		// Token: 0x0400C4F6 RID: 50422
		[SerializeField]
		private ChatFriendsPanel _chatFriendsPanel;

		// Token: 0x0400C4F7 RID: 50423
		[SerializeField]
		private ChatCreateDialoguePanel _chatCreateDialoguePanel;

		// Token: 0x0400C4F8 RID: 50424
		[SerializeField]
		private ValidationInputField _chatInputField;

		// Token: 0x0400C4F9 RID: 50425
		[SerializeField]
		private DefaultUIButton _sendButton;

		// Token: 0x0400C4FA RID: 50426
		[SerializeField]
		private ProfileEventsWindow _profileEventsWindow;

		// Token: 0x0400C4FB RID: 50427
		[SerializeField]
		private UiElementBlocker _friendsBlocker;

		// Token: 0x0400C4FC RID: 50428
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x0400C4FD RID: 50429
		private InfoClass infoClass;

		// Token: 0x0400C4FE RID: 50430
		private TraderControllerClass traderControllerClass;

		// Token: 0x0400C4FF RID: 50431
		private Action<IEnumerable<ChatMessageClass>, DateTime?> action_0;

		// Token: 0x0400C500 RID: 50432
		private Action<string> action_1;

		// Token: 0x0400C501 RID: 50433
		private DateTime dateTime_0;

		// Token: 0x0400C502 RID: 50434
		private int int_0 = -1;

		// Token: 0x0400C503 RID: 50435
		private int int_1 = -1;

		// Token: 0x0400C504 RID: 50436
		private readonly Dictionary<DialogueClass, MessagesContainer> dictionary_0 = new Dictionary<DialogueClass, MessagesContainer>();

		// Token: 0x02003795 RID: 14229
		[CompilerGenerated]
		[Serializable]
		public class Class3376
		{
			// Token: 0x06015549 RID: 87369 RVA: 0x00260029 File Offset: 0x0025E229
			public void method_0()
			{
				SocialNetworkClass.MuteChatSounds = !SocialNetworkClass.MuteChatSounds;
				PlayerPrefHelperClass.SetBool("ChatSoundState", SocialNetworkClass.MuteChatSounds);
			}

			// Token: 0x0601554A RID: 87370 RVA: 0x00260047 File Offset: 0x0025E247
			public bool method_1(ProfileChangeEvent evt)
			{
				return !evt.Redeemed;
			}

			// Token: 0x0601554B RID: 87371 RVA: 0x00260052 File Offset: 0x0025E252
			public IEnumerable<Item> method_2(ChatMessageClass message)
			{
				if (message == null)
				{
					return null;
				}
				GClass1065 items = message.Items;
				if (items == null)
				{
					return null;
				}
				StashItemClass stash = items.Stash;
				if (stash == null)
				{
					return null;
				}
				return stash.Grid.Items;
			}

			// Token: 0x0601554C RID: 87372 RVA: 0x0026007A File Offset: 0x0025E27A
			public bool method_3(Item item)
			{
				return item.QuestItem;
			}

			// Token: 0x0601554D RID: 87373 RVA: 0x00260082 File Offset: 0x0025E282
			public string method_4(Item item)
			{
				return item.LocalizedName();
			}

			// Token: 0x0601554E RID: 87374 RVA: 0x0026008A File Offset: 0x0025E28A
			public bool method_5(ProfileChangeEvent evt)
			{
				return !evt.Redeemed;
			}

			// Token: 0x0601554F RID: 87375 RVA: 0x00260095 File Offset: 0x0025E295
			public void method_6(ProfileChangeEvent evt)
			{
				evt.Redeem();
			}

			// Token: 0x06015550 RID: 87376 RVA: 0x0026009D File Offset: 0x0025E29D
			public void method_7(ChatMessageClass message)
			{
				BindableEvent updateRewardStatus = message.UpdateRewardStatus;
				if (updateRewardStatus == null)
				{
					return;
				}
				updateRewardStatus.Invoke();
			}

			// Token: 0x06015551 RID: 87377 RVA: 0x002600AF File Offset: 0x0025E2AF
			public void method_8()
			{
			}

			// Token: 0x0401210A RID: 73994
			public static readonly ChatScreen.Class3376 class3376_0 = new ChatScreen.Class3376();

			// Token: 0x0401210B RID: 73995
			public static Action action_0;

			// Token: 0x0401210C RID: 73996
			public static Func<ProfileChangeEvent, bool> func_0;

			// Token: 0x0401210D RID: 73997
			public static Func<ChatMessageClass, IEnumerable<Item>> func_1;

			// Token: 0x0401210E RID: 73998
			public static Func<Item, bool> func_2;

			// Token: 0x0401210F RID: 73999
			public static Func<Item, string> func_3;

			// Token: 0x04012110 RID: 74000
			public static Func<ProfileChangeEvent, bool> func_4;

			// Token: 0x04012111 RID: 74001
			public static Action<ProfileChangeEvent> action_1;

			// Token: 0x04012112 RID: 74002
			public static Action<ChatMessageClass> action_2;

			// Token: 0x04012113 RID: 74003
			public static Action action_3;
		}
	}
}
