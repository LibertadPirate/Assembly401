using System;
using System.Linq;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Chat
{
	// Token: 0x02002047 RID: 8263
	public class DialogueView : UIElement, IPointerExitHandler, IEventSystemHandler, IPointerEnterHandler, IPointerClickHandler
	{
		// Token: 0x17002A96 RID: 10902
		// (set) Token: 0x06010125 RID: 65829 RVA: 0x00611CA4 File Offset: 0x0060FEA4
		public int Int32_0
		{
			set
			{
				this.dialogueClass.New = value;
				this._newMessagesObject.SetActive(this.dialogueClass.New > 0);
				this._newMessagesCount.text = this.dialogueClass.New.SubstringIfNecessary();
			}
		}

		// Token: 0x17002A97 RID: 10903
		// (set) Token: 0x06010126 RID: 65830 RVA: 0x00611CF4 File Offset: 0x0060FEF4
		public int Int32_1
		{
			set
			{
				this.dialogueClass.AttachmentsNew = value;
				this._newAttachmentsMessagesObject.SetActive(this.dialogueClass.AttachmentsNew > 0);
				this._newAttachmentsMessagesCount.text = this.dialogueClass.AttachmentsNew.SubstringIfNecessary();
			}
		}

		// Token: 0x06010127 RID: 65831 RVA: 0x0022664E File Offset: 0x0022484E
		public void Awake()
		{
			this._settingsButton.onClick.AddListener(new UnityAction(this.method_13));
		}

		// Token: 0x06010128 RID: 65832 RVA: 0x00611D44 File Offset: 0x0060FF44
		public void Show(GClass3933 data, ToggleGroup toggleGroup)
		{
			this.UI.Dispose();
			this.method_12();
			this.socialNetworkClass = data.SocialNetwork;
			this.dialogueClass = data.Dialogue;
			this.action_0 = data.OnPinned;
			this.action_1 = data.OnTransferAll;
			this.action_3 = data.OnDialogueSelected;
			this.action_4 = data.OnDialogueRemoved;
			this.action_2 = data.OnContextMenuCalled;
			this.action_5 = data.OnChannelListCalled;
			this.chatMessageSendBlock_0 = data.ChatMessageSendBlock;
			this.tmp_Text_0 = data.UsersCountLabel;
			this.updatableChatMember_0 = this.socialNetworkClass.PlayerMember;
			this._dialogueToggle.group = toggleGroup;
			base.ShowGameObject();
			this._settingsButton.gameObject.SetActive(this.dialogueClass.Type == EMessageType.GlobalChat);
			ChatMessageClass message = this.dialogueClass.Message ?? this.dialogueClass.ChatMessages.Last<ChatMessageClass>();
			this.method_8(message);
			this.Int32_0 = this.dialogueClass.New;
			this.Int32_1 = this.dialogueClass.AttachmentsNew;
			this.UI.AddDisposable(SocialNetworkClass.IgnoringYouList.ItemsChanged.Subscribe(new Action(this.method_6)));
			this.UI.AddDisposable(this.socialNetworkClass.FriendsList.ItemsChanged.Subscribe(new Action(this.method_6)));
			this.UI.AddDisposable(this.dialogueClass.OnDialogueSelected.Subscribe(new Action<bool>(this.method_9)));
			this.UI.AddDisposable(this.dialogueClass.OnDialogueRemoved.Subscribe(new Action(this.method_10)));
			if (this.dialogueClass == this.socialNetworkClass.SelectedDialogue)
			{
				if (this.dialogueClass.MessagesLoaded)
				{
					this.method_9(true);
				}
				else
				{
					this.socialNetworkClass.SetSelectedStatus(this.dialogueClass, true);
				}
			}
			this.UI.AddDisposable(this.dialogueClass.OnLastMessageUpdated.Subscribe(new Action<ChatMessageClass>(this.method_7)));
			this.UI.AddDisposable(this.dialogueClass.ActiveUsers.ItemsChanged.Bind(new Action(this.method_0)));
			this.UI.AddDisposable(LocaleManagerClass.LocaleManagerClass.AddLocaleUpdateListener(new Action(this.method_5)));
			this._pinButton.Set(this.dialogueClass.Pinned, false);
			this._pinImage.sprite = (this.dialogueClass.Pinned ? this._pinnedSprite : this._unpinnedSprite);
			this.method_2();
			this.UI.SubscribeEvent<bool>(this._pinButton.onValueChanged, new UnityAction<bool>(this.method_11));
			this.UI.SubscribeEvent<bool>(this._dialogueToggle.onValueChanged, new UnityAction<bool>(this.method_1));
		}

		// Token: 0x06010129 RID: 65833 RVA: 0x0061203C File Offset: 0x0061023C
		public void method_0()
		{
			if (this.dialogueClass == this.socialNetworkClass.SelectedDialogue && this.dialogueClass.Type != EMessageType.UserMessage)
			{
				this.tmp_Text_0.text = this.dialogueClass.ActiveUsers.Count.ToString();
			}
		}

		// Token: 0x0601012A RID: 65834 RVA: 0x0022666C File Offset: 0x0022486C
		public void method_1(bool selected)
		{
			if (selected)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.ChatSelect);
			}
			if (this.socialNetworkClass.SelectedDialogue == this.dialogueClass == selected)
			{
				return;
			}
			this.socialNetworkClass.SetSelectedStatus(this.dialogueClass, selected);
		}

		// Token: 0x0601012B RID: 65835 RVA: 0x00612090 File Offset: 0x00610290
		public void method_2()
		{
			this._playerNameLabel.text = this.socialNetworkClass.GetDialogueHeaderByType(this.dialogueClass).SubstringIfNecessary(14);
			switch (this.dialogueClass.Type)
			{
			case EMessageType.UserMessage:
			{
				this._dialogueIcon.sprite = this._singleDialogueSprite;
				UpdatableChatMember profile = this.dialogueClass.Profile;
				EMemberCategory ememberCategory = (profile != null) ? profile.Info.SelectedMemberCategory : EMemberCategory.Default;
				ChatSpecialIcon specialIcon = this._specialIcon;
				EMemberCategory category = ememberCategory;
				string playerName = null;
				bool isNameColored = true;
				UpdatableChatMember profile2 = this.dialogueClass.Profile;
				specialIcon.Show(category, playerName, isNameColored, (profile2 != null) ? profile2.Info.PrestigeLevel : 0);
				return;
			}
			case EMessageType.NpcTraderMessage:
			case EMessageType.FleamarketMessage:
			{
				DialogueView.Class3380 @class = new DialogueView.Class3380();
				string id = this.dialogueClass.Message.Member.Id;
				if (Singleton<BackendConfigSettingsClass>.Instance.TradersSettings.TryGetValue(id, out @class.traderSettings))
				{
					this.dialogueClass.Profile = UpdatableChatMember.FindOrCreate(id, new Func<string, UpdatableChatMember>(@class.method_0));
					this._specialIcon.Show(this.dialogueClass.Profile.Info.SelectedMemberCategory, null, true, 0);
					@class.traderSettings.GetAndAssignAvatar(this._dialogueIcon, base.CancellationToken).HandleExceptions();
					return;
				}
				this._dialogueIcon.sprite = this._systemDialogueSprite;
				this._specialIcon.Close();
				return;
			}
			case EMessageType.GroupChatMessage:
				this._dialogueIcon.sprite = this._groupDialogueSprite;
				this._specialIcon.Show(EMemberCategory.Group, null, true, 0);
				return;
			case EMessageType.SystemMessage:
				this._dialogueIcon.sprite = this._systemDialogueSprite;
				this._specialIcon.Close();
				return;
			case EMessageType.GlobalChat:
				this._dialogueIcon.sprite = this._groupDialogueSprite;
				this._specialIcon.Show(EMemberCategory.Group, null, true, 0);
				return;
			}
			this._specialIcon.Show(this.dialogueClass.Profile.Info.SelectedMemberCategory, null, true, 0);
			Debug.LogError("Category not found: " + this.dialogueClass.Type.ToString());
		}

		// Token: 0x0601012C RID: 65836 RVA: 0x002266A5 File Offset: 0x002248A5
		public void method_3(bool value)
		{
			this._dialogueToggle.isOn = value;
		}

		// Token: 0x0601012D RID: 65837 RVA: 0x006122B0 File Offset: 0x006104B0
		public void method_4()
		{
			this.bool_0 = false;
			this._backgroundImage.color = this._defaultImageColor;
			this._playerNameLabel.color = this._defaultHeaderColor;
			this._lastMessageLabel.color = this._defaultMessageColor;
			this._timeStamp.color = this._defaultTimestampColor;
			this.chatMessageSendBlock_0.CloseMessageSendBlock(this.dialogueClass);
		}

		// Token: 0x0601012E RID: 65838 RVA: 0x002266B3 File Offset: 0x002248B3
		public void method_5()
		{
			this.method_8(this.dialogueClass.Message);
		}

		// Token: 0x0601012F RID: 65839 RVA: 0x002266C6 File Offset: 0x002248C6
		public void method_6()
		{
			this.chatMessageSendBlock_0.Show(this.socialNetworkClass, this.dialogueClass, new Action(this.method_14));
		}

		// Token: 0x06010130 RID: 65840 RVA: 0x002266EB File Offset: 0x002248EB
		public void method_7(ChatMessageClass message)
		{
			if (!this.bool_0)
			{
				if (message.HasRewards)
				{
					this.Int32_1 = this.dialogueClass.AttachmentsNew;
				}
				else
				{
					this.Int32_0 = this.dialogueClass.New;
				}
			}
			this.method_8(message);
		}

		// Token: 0x06010131 RID: 65841 RVA: 0x0061231C File Offset: 0x0061051C
		public void method_8(ChatMessageClass message)
		{
			string startingValue = string.Empty;
			if (message.Type != EMessageType.SystemMessage)
			{
				if (this.dialogueClass.DeleteTime.GetValueOrDefault(DateTime.MinValue) < message.UtcDateTime)
				{
					startingValue = ((message.Member == this.updatableChatMember_0) ? ("You: ".Localized(null) + message.Text) : message.Text);
				}
				else
				{
					startingValue = string.Empty;
				}
			}
			this._lastMessageLabel.text = ((this.dialogueClass.DeleteTime.GetValueOrDefault(DateTime.MinValue) < message.UtcDateTime) ? message.ParsedText(startingValue, EViewRule.MessageHeader).SubstringIfNecessary(30) : string.Empty);
			DateTime localDateTime = message.LocalDateTime;
			string text = localDateTime.ToString(((EFTDateTimeClass.Now.ToLocalTime() - localDateTime).TotalDays >= 1.0) ? "dd/MM" : "[HH:mm]");
			this._timeStamp.SetMonospaceText(text, true);
		}

		// Token: 0x06010132 RID: 65842 RVA: 0x00612424 File Offset: 0x00610624
		public void method_9(bool value)
		{
			Action<bool, DialogueClass, DialogueView> action = this.action_3;
			if (action != null)
			{
				action(value, this.dialogueClass, this);
			}
			this.bool_0 = value;
			this._backgroundImage.color = (value ? this._selectedImageColor : this._defaultImageColor);
			this._playerNameLabel.color = (value ? this._selectedHeaderColor : this._defaultHeaderColor);
			this._lastMessageLabel.color = (value ? this._selectedMessageColor : this._defaultMessageColor);
			this._timeStamp.color = (value ? this._selectedMessageColor : this._defaultTimestampColor);
			this.method_3(value);
			if (!value)
			{
				return;
			}
			this.method_6();
			this.method_0();
			this.Int32_0 = 0;
			this.Int32_1 = 0;
			if (!this.dialogueClass.MessagesLoaded && !this.dialogueClass.Updating)
			{
				this.socialNetworkClass.SetSelectedStatus(this.dialogueClass, true);
			}
		}

		// Token: 0x06010133 RID: 65843 RVA: 0x00226728 File Offset: 0x00224928
		public void method_10()
		{
			Action<DialogueClass> action = this.action_4;
			if (action != null)
			{
				action(this.dialogueClass);
			}
			this.method_4();
		}

		// Token: 0x06010134 RID: 65844 RVA: 0x00226747 File Offset: 0x00224947
		public void method_11(bool state)
		{
			this._pinImage.sprite = (state ? this._pinnedSprite : this._unpinnedSprite);
			Action<bool, DialogueClass> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(state, this.dialogueClass);
		}

		// Token: 0x06010135 RID: 65845 RVA: 0x0022677C File Offset: 0x0022497C
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			if (!this.bool_0)
			{
				this._backgroundImage.color = this._hoverImageColor;
			}
		}

		// Token: 0x06010136 RID: 65846 RVA: 0x00226797 File Offset: 0x00224997
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			if (!this.bool_0)
			{
				this._backgroundImage.color = this._defaultImageColor;
			}
		}

		// Token: 0x06010137 RID: 65847 RVA: 0x002267B2 File Offset: 0x002249B2
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Right)
			{
				this.action_2(this.dialogueClass, eventData.position);
			}
		}

		// Token: 0x06010138 RID: 65848 RVA: 0x002267D4 File Offset: 0x002249D4
		public void method_12()
		{
			this.action_3 = null;
			this.action_4 = null;
			this.method_3(false);
			this.method_9(false);
		}

		// Token: 0x06010139 RID: 65849 RVA: 0x002267F2 File Offset: 0x002249F2
		public override void Close()
		{
			base.Close();
			this.method_12();
		}

		// Token: 0x0601013B RID: 65851 RVA: 0x00226808 File Offset: 0x00224A08
		[CompilerGenerated]
		public void method_13()
		{
			this.action_5(this._settingsButton.transform.position);
		}

		// Token: 0x0601013C RID: 65852 RVA: 0x0022682A File Offset: 0x00224A2A
		[CompilerGenerated]
		public void method_14()
		{
			Action<DialogueClass> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(this.dialogueClass);
		}

		// Token: 0x0400C521 RID: 50465
		[SerializeField]
		private TextMeshProUGUI _playerNameLabel;

		// Token: 0x0400C522 RID: 50466
		[SerializeField]
		private TextMeshProUGUI _lastMessageLabel;

		// Token: 0x0400C523 RID: 50467
		[SerializeField]
		private TextMeshProUGUI _timeStamp;

		// Token: 0x0400C524 RID: 50468
		[SerializeField]
		private GameObject _newMessagesObject;

		// Token: 0x0400C525 RID: 50469
		[SerializeField]
		private TextMeshProUGUI _newMessagesCount;

		// Token: 0x0400C526 RID: 50470
		[SerializeField]
		private GameObject _newAttachmentsMessagesObject;

		// Token: 0x0400C527 RID: 50471
		[SerializeField]
		private TextMeshProUGUI _newAttachmentsMessagesCount;

		// Token: 0x0400C528 RID: 50472
		[SerializeField]
		private ChatSpecialIcon _specialIcon;

		// Token: 0x0400C529 RID: 50473
		[SerializeField]
		private Toggle _pinButton;

		// Token: 0x0400C52A RID: 50474
		[SerializeField]
		private Image _pinImage;

		// Token: 0x0400C52B RID: 50475
		[SerializeField]
		private Sprite _pinnedSprite;

		// Token: 0x0400C52C RID: 50476
		[SerializeField]
		private Sprite _unpinnedSprite;

		// Token: 0x0400C52D RID: 50477
		[SerializeField]
		private Button _settingsButton;

		// Token: 0x0400C52E RID: 50478
		[SerializeField]
		private Image _backgroundImage;

		// Token: 0x0400C52F RID: 50479
		[SerializeField]
		private Toggle _dialogueToggle;

		// Token: 0x0400C530 RID: 50480
		[SerializeField]
		private Image _dialogueIcon;

		// Token: 0x0400C531 RID: 50481
		[SerializeField]
		private Sprite _singleDialogueSprite;

		// Token: 0x0400C532 RID: 50482
		[SerializeField]
		private Sprite _groupDialogueSprite;

		// Token: 0x0400C533 RID: 50483
		[SerializeField]
		private Sprite _systemDialogueSprite;

		// Token: 0x0400C534 RID: 50484
		[SerializeField]
		private Color _defaultImageColor;

		// Token: 0x0400C535 RID: 50485
		[SerializeField]
		private Color _hoverImageColor;

		// Token: 0x0400C536 RID: 50486
		[SerializeField]
		private Color _selectedImageColor;

		// Token: 0x0400C537 RID: 50487
		[SerializeField]
		private Color _defaultHeaderColor;

		// Token: 0x0400C538 RID: 50488
		[SerializeField]
		private Color _selectedHeaderColor;

		// Token: 0x0400C539 RID: 50489
		[SerializeField]
		private Color _defaultTimestampColor;

		// Token: 0x0400C53A RID: 50490
		[SerializeField]
		private Color _defaultMessageColor;

		// Token: 0x0400C53B RID: 50491
		[SerializeField]
		private Color _selectedMessageColor;

		// Token: 0x0400C53C RID: 50492
		private Action<bool, DialogueClass> action_0;

		// Token: 0x0400C53D RID: 50493
		private Action<DialogueClass> action_1;

		// Token: 0x0400C53E RID: 50494
		private Action<DialogueClass, Vector2> action_2;

		// Token: 0x0400C53F RID: 50495
		private Action<bool, DialogueClass, DialogueView> action_3;

		// Token: 0x0400C540 RID: 50496
		private Action<DialogueClass> action_4;

		// Token: 0x0400C541 RID: 50497
		private Action<Vector2> action_5;

		// Token: 0x0400C542 RID: 50498
		private bool bool_0;

		// Token: 0x0400C543 RID: 50499
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x0400C544 RID: 50500
		private DialogueClass dialogueClass;

		// Token: 0x0400C545 RID: 50501
		private UpdatableChatMember updatableChatMember_0;

		// Token: 0x0400C546 RID: 50502
		private ChatMessageSendBlock chatMessageSendBlock_0;

		// Token: 0x0400C547 RID: 50503
		private TMP_Text tmp_Text_0;

		// Token: 0x0200379C RID: 14236
		[CompilerGenerated]
		public class Class3380
		{
			// Token: 0x06015561 RID: 87393 RVA: 0x002601A2 File Offset: 0x0025E3A2
			public UpdatableChatMember method_0(string id)
			{
				UpdatableChatMember updatableChatMember = new UpdatableChatMember(id);
				updatableChatMember.UpdateFromTrader(this.traderSettings);
				return updatableChatMember;
			}

			// Token: 0x04012133 RID: 74035
			public BackendConfigSettingsClass.TraderSettings traderSettings;
		}
	}
}
