using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using ChatShared;
using Comfort.Common;
using EFT.Communications;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Chat
{
	// Token: 0x0200203E RID: 8254
	public class ChatCreateDialoguePanel : UIElement, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x060100D7 RID: 65751 RVA: 0x006107DC File Offset: 0x0060E9DC
		public void Awake()
		{
			this._captionPanel.AddComponent<UIDragComponent>().Init(base.RectTransform, true);
			this._createButton.OnClick.AddListener(new UnityAction(this.method_2));
			this._dialogNameInputField.onValueChanged.AddListener(new UnityAction<string>(this.method_3));
			this._closeButton.onClick.AddListener(new UnityAction(this.Close));
			this._cancelButton.OnClick.AddListener(new UnityAction(this.Close));
		}

		// Token: 0x060100D8 RID: 65752 RVA: 0x00610874 File Offset: 0x0060EA74
		public void Show(SocialNetworkClass social)
		{
			ChatCreateDialoguePanel.Class3366 @class = new ChatCreateDialoguePanel.Class3366();
			@class.social = social;
			@class.chatCreateDialoguePanel_0 = this;
			base.ShowGameObject();
			this.method_1();
			this.socialNetworkClass = @class.social;
			this.UI.AddDisposable<GClass3823<UpdatableChatMember, ChatMember>>(new GClass3823<UpdatableChatMember, ChatMember>(@class.social.FriendsList, this._chatMemberTemplate, this._membersPlaceholder, new Action<UpdatableChatMember, ChatMember>(@class.method_0)));
			this.method_0();
			this._cancelButton.SetHeaderText("CANCEL", 24);
		}

		// Token: 0x060100D9 RID: 65753 RVA: 0x00226268 File Offset: 0x00224468
		public void method_0()
		{
			this._createButton.Interactable = (this.list_0.Count > 1 && this._dialogNameInputField.text.Length > 2);
		}

		// Token: 0x060100DA RID: 65754 RVA: 0x00226299 File Offset: 0x00224499
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			this.method_1();
		}

		// Token: 0x060100DB RID: 65755 RVA: 0x002262A1 File Offset: 0x002244A1
		public void method_1()
		{
			base.transform.SetAsLastSibling();
		}

		// Token: 0x060100DD RID: 65757 RVA: 0x006108FC File Offset: 0x0060EAFC
		[CompilerGenerated]
		public void method_2()
		{
			ChatCreateDialoguePanel.Class3368 @class = new ChatCreateDialoguePanel.Class3368();
			@class.dialogName = Regex.Replace(this._dialogNameInputField.text, "<.*?>", string.Empty);
			if (@class.dialogName.Length < 3)
			{
				NotificationManagerClass.DisplayWarningNotification("Dialog name is too short", ENotificationDurationType.Default);
				return;
			}
			if (this.list_0.Count < 2)
			{
				NotificationManagerClass.DisplayWarningNotification("Too few dialogue members to invite", ENotificationDurationType.Default);
				return;
			}
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.ChatSelect);
			this.socialNetworkClass.CreateGroupDialogue(@class.dialogName, this.list_0.Select(new Func<UpdatableChatMember, string>(ChatCreateDialoguePanel.Class3365.class3365_0.method_0)).ToArray<string>(), new Callback(@class.method_0));
			this.Close();
		}

		// Token: 0x060100DE RID: 65758 RVA: 0x002262C1 File Offset: 0x002244C1
		[CompilerGenerated]
		public void method_3(string arg)
		{
			this.method_0();
		}

		// Token: 0x0400C4B9 RID: 50361
		[SerializeField]
		private GameObject _captionPanel;

		// Token: 0x0400C4BA RID: 50362
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400C4BB RID: 50363
		[SerializeField]
		private ValidationInputField _dialogNameInputField;

		// Token: 0x0400C4BC RID: 50364
		[SerializeField]
		private DefaultUIButton _createButton;

		// Token: 0x0400C4BD RID: 50365
		[SerializeField]
		private DefaultUIButton _cancelButton;

		// Token: 0x0400C4BE RID: 50366
		[SerializeField]
		private ChatMember _chatMemberTemplate;

		// Token: 0x0400C4BF RID: 50367
		[SerializeField]
		private RectTransform _membersPlaceholder;

		// Token: 0x0400C4C0 RID: 50368
		private readonly List<UpdatableChatMember> list_0 = new List<UpdatableChatMember>();

		// Token: 0x0400C4C1 RID: 50369
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x0200378A RID: 14218
		[CompilerGenerated]
		[Serializable]
		public class Class3365
		{
			// Token: 0x0601552E RID: 87342 RVA: 0x0025FF55 File Offset: 0x0025E155
			public string method_0(UpdatableChatMember x)
			{
				return x.Id;
			}

			// Token: 0x040120F2 RID: 73970
			public static readonly ChatCreateDialoguePanel.Class3365 class3365_0 = new ChatCreateDialoguePanel.Class3365();

			// Token: 0x040120F3 RID: 73971
			public static Func<UpdatableChatMember, string> func_0;
		}

		// Token: 0x0200378B RID: 14219
		[CompilerGenerated]
		public class Class3366
		{
			// Token: 0x06015530 RID: 87344 RVA: 0x0071296C File Offset: 0x00710B6C
			public void method_0(UpdatableChatMember member, ChatMember view)
			{
				ChatCreateDialoguePanel.Class3367 @class = new ChatCreateDialoguePanel.Class3367();
				@class.class3366_0 = this;
				@class.member = member;
				@class.view = view;
				@class.view.Show(@class.member, this.social.PlayerMember, true, new Action<Vector2>(@class.method_0));
			}

			// Token: 0x040120F4 RID: 73972
			public SocialNetworkClass social;

			// Token: 0x040120F5 RID: 73973
			public ChatCreateDialoguePanel chatCreateDialoguePanel_0;
		}

		// Token: 0x0200378C RID: 14220
		[CompilerGenerated]
		public class Class3367
		{
			// Token: 0x06015532 RID: 87346 RVA: 0x007129C0 File Offset: 0x00710BC0
			public void method_0(Vector2 pos)
			{
				if (this.class3366_0.chatCreateDialoguePanel_0.list_0.Contains(this.member))
				{
					this.class3366_0.chatCreateDialoguePanel_0.list_0.Remove(this.member);
					this.view.MarkAsChosen(false);
				}
				else
				{
					this.class3366_0.chatCreateDialoguePanel_0.list_0.Add(this.member);
					this.view.MarkAsChosen(true);
				}
				this.class3366_0.chatCreateDialoguePanel_0.method_0();
			}

			// Token: 0x040120F6 RID: 73974
			public UpdatableChatMember member;

			// Token: 0x040120F7 RID: 73975
			public ChatMember view;

			// Token: 0x040120F8 RID: 73976
			public ChatCreateDialoguePanel.Class3366 class3366_0;
		}

		// Token: 0x0200378D RID: 14221
		[CompilerGenerated]
		public class Class3368
		{
			// Token: 0x06015534 RID: 87348 RVA: 0x0025FF75 File Offset: 0x0025E175
			public void method_0(IResult _)
			{
				Debug.Log("Group called " + this.dialogName + " has been created");
			}

			// Token: 0x040120F9 RID: 73977
			public string dialogName;
		}
	}
}
