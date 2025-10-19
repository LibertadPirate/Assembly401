using System;
using System.Runtime.CompilerServices;
using ChatShared;
using UnityEngine;

namespace EFT.UI.Chat
{
	// Token: 0x02002048 RID: 8264
	public class ChatFriendsListPanel : UIElement
	{
		// Token: 0x0601013D RID: 65853 RVA: 0x00612514 File Offset: 0x00610714
		public void Show(SocialNetworkClass social)
		{
			ChatFriendsListPanel.Class3381 @class = new ChatFriendsListPanel.Class3381();
			@class.social = social;
			@class.chatFriendsListPanel_0 = this;
			base.ShowGameObject();
			this.socialNetworkClass = @class.social;
			this.UI.AddDisposable<GClass3823<UpdatableChatMember, ChatMember>>(new GClass3823<UpdatableChatMember, ChatMember>(@class.social.FriendsList, this._chatMember, this._membersContainer, new Action<UpdatableChatMember, ChatMember>(@class.method_0)));
			this.UI.BindEvent(@class.social.FriendsList.ItemsChanged, new Action(this.method_0));
		}

		// Token: 0x0601013E RID: 65854 RVA: 0x006125A4 File Offset: 0x006107A4
		public void method_0()
		{
			if (this.int_0 == this.socialNetworkClass.FriendsList.Count)
			{
				return;
			}
			this.int_0 = this.socialNetworkClass.FriendsList.Count;
			this._friendsLabel.text = "Friends".Localized(null) + " (" + this.int_0.ToString() + ")";
		}

		// Token: 0x0400C548 RID: 50504
		[SerializeField]
		private SimpleContextMenu _contextMenu;

		// Token: 0x0400C549 RID: 50505
		[SerializeField]
		private ChatMember _chatMember;

		// Token: 0x0400C54A RID: 50506
		[SerializeField]
		private RectTransform _membersContainer;

		// Token: 0x0400C54B RID: 50507
		[SerializeField]
		private CustomTextMeshProUGUI _friendsLabel;

		// Token: 0x0400C54C RID: 50508
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x0400C54D RID: 50509
		private int int_0 = -1;

		// Token: 0x0200379D RID: 14237
		[CompilerGenerated]
		public class Class3381
		{
			// Token: 0x06015563 RID: 87395 RVA: 0x007132E0 File Offset: 0x007114E0
			public void method_0(UpdatableChatMember member, ChatMember view)
			{
				ChatFriendsListPanel.Class3382 @class = new ChatFriendsListPanel.Class3382();
				@class.class3381_0 = this;
				@class.member = member;
				view.Show(@class.member, this.social.PlayerMember, true, new Action<Vector2>(@class.method_0));
			}

			// Token: 0x04012134 RID: 74036
			public SocialNetworkClass social;

			// Token: 0x04012135 RID: 74037
			public ChatFriendsListPanel chatFriendsListPanel_0;
		}

		// Token: 0x0200379E RID: 14238
		[CompilerGenerated]
		public class Class3382
		{
			// Token: 0x06015565 RID: 87397 RVA: 0x00713328 File Offset: 0x00711528
			public void method_0(Vector2 pos)
			{
				this.class3381_0.chatFriendsListPanel_0._contextMenu.Show<EFriendInteractionButton>(pos, new GClass3785(this.class3381_0.social, null, this.member, this.class3381_0.social.GetInvitationByProfile(this.member)), null, null);
			}

			// Token: 0x04012136 RID: 74038
			public UpdatableChatMember member;

			// Token: 0x04012137 RID: 74039
			public ChatFriendsListPanel.Class3381 class3381_0;
		}
	}
}
