using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Chat
{
	// Token: 0x02002040 RID: 8256
	public class ChatInvitePlayersPanel : UIElement, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x060100E1 RID: 65761 RVA: 0x006109C0 File Offset: 0x0060EBC0
		public void Awake()
		{
			this._captionPanel.AddComponent<UIDragComponent>().Init(base.RectTransform, true);
			this._inviteButtonSpawner.OnClick.AddListener(new UnityAction(this.method_1));
			this._closeButton.onClick.AddListener(new UnityAction(this.Close));
		}

		// Token: 0x060100E2 RID: 65762 RVA: 0x00610A20 File Offset: 0x0060EC20
		public void Show(SocialNetworkClass social, DialogueClass selectedDialogue)
		{
			ChatInvitePlayersPanel.Class3370 @class = new ChatInvitePlayersPanel.Class3370();
			@class.social = social;
			@class.selectedDialogue = selectedDialogue;
			@class.chatInvitePlayersPanel_0 = this;
			base.ShowGameObject();
			this.method_0();
			this.socialNetworkClass = @class.social;
			this.dialogueClass = @class.selectedDialogue;
			this.list_0.Clear();
			this.UI.AddDisposable<GClass3823<UpdatableChatMember, ChatMember>>(new GClass3823<UpdatableChatMember, ChatMember>(@class.social.FriendsList, this._chatMemberTemplate, this._membersPlaceholder, new Action<UpdatableChatMember, ChatMember>(@class.method_0)));
		}

		// Token: 0x060100E3 RID: 65763 RVA: 0x002262DF File Offset: 0x002244DF
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			this.method_0();
		}

		// Token: 0x060100E4 RID: 65764 RVA: 0x002262E7 File Offset: 0x002244E7
		public void method_0()
		{
			base.transform.SetAsLastSibling();
		}

		// Token: 0x060100E6 RID: 65766 RVA: 0x00610AAC File Offset: 0x0060ECAC
		[CompilerGenerated]
		public void method_1()
		{
			if (this.list_0.Count <= 0)
			{
				return;
			}
			this.socialNetworkClass.InviteToDialogue(this.dialogueClass, this.list_0, new Callback(ChatInvitePlayersPanel.Class3369.class3369_0.method_0));
			this.Close();
		}

		// Token: 0x0400C4C3 RID: 50371
		[SerializeField]
		private GameObject _captionPanel;

		// Token: 0x0400C4C4 RID: 50372
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400C4C5 RID: 50373
		[SerializeField]
		private DefaultUIButton _inviteButtonSpawner;

		// Token: 0x0400C4C6 RID: 50374
		[SerializeField]
		private ChatMember _chatMemberTemplate;

		// Token: 0x0400C4C7 RID: 50375
		[SerializeField]
		private RectTransform _membersPlaceholder;

		// Token: 0x0400C4C8 RID: 50376
		private readonly List<UpdatableChatMember> list_0 = new List<UpdatableChatMember>();

		// Token: 0x0400C4C9 RID: 50377
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x0400C4CA RID: 50378
		private DialogueClass dialogueClass;

		// Token: 0x0200378E RID: 14222
		[CompilerGenerated]
		[Serializable]
		public class Class3369
		{
			// Token: 0x06015537 RID: 87351 RVA: 0x0025FFA5 File Offset: 0x0025E1A5
			public void method_0(IResult result)
			{
				Debug.Log("User(s) has been invited successfully");
			}

			// Token: 0x040120FA RID: 73978
			public static readonly ChatInvitePlayersPanel.Class3369 class3369_0 = new ChatInvitePlayersPanel.Class3369();

			// Token: 0x040120FB RID: 73979
			public static Callback callback_0;
		}

		// Token: 0x0200378F RID: 14223
		[CompilerGenerated]
		public class Class3370
		{
			// Token: 0x06015539 RID: 87353 RVA: 0x00712A4C File Offset: 0x00710C4C
			public void method_0(UpdatableChatMember member, ChatMember view)
			{
				ChatInvitePlayersPanel.Class3371 @class = new ChatInvitePlayersPanel.Class3371();
				@class.class3370_0 = this;
				@class.member = member;
				@class.view = view;
				@class.view.Show(@class.member, this.social.PlayerMember, !this.selectedDialogue.ActiveUsers.Contains(@class.member), new Action<Vector2>(@class.method_0));
			}

			// Token: 0x040120FC RID: 73980
			public SocialNetworkClass social;

			// Token: 0x040120FD RID: 73981
			public DialogueClass selectedDialogue;

			// Token: 0x040120FE RID: 73982
			public ChatInvitePlayersPanel chatInvitePlayersPanel_0;
		}

		// Token: 0x02003790 RID: 14224
		[CompilerGenerated]
		public class Class3371
		{
			// Token: 0x0601553B RID: 87355 RVA: 0x00712AB8 File Offset: 0x00710CB8
			public void method_0(Vector2 pos)
			{
				if (this.class3370_0.chatInvitePlayersPanel_0.list_0.Contains(this.member))
				{
					this.class3370_0.chatInvitePlayersPanel_0.list_0.Remove(this.member);
					this.view.MarkAsChosen(false);
					return;
				}
				this.class3370_0.chatInvitePlayersPanel_0.list_0.Add(this.member);
				this.view.MarkAsChosen(true);
			}

			// Token: 0x040120FF RID: 73983
			public UpdatableChatMember member;

			// Token: 0x04012100 RID: 73984
			public ChatMember view;

			// Token: 0x04012101 RID: 73985
			public ChatInvitePlayersPanel.Class3370 class3370_0;
		}
	}
}
