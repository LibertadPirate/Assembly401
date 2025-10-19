using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChatShared;
using UnityEngine;

namespace EFT.UI.Chat
{
	// Token: 0x02002042 RID: 8258
	public class ChatMembersPanel : UIElement
	{
		// Token: 0x060100EF RID: 65775 RVA: 0x00610C34 File Offset: 0x0060EE34
		public void Show(SocialNetworkClass social, GClass1630<UpdatableChatMember> chatMembers)
		{
			ChatMembersPanel.Class3373 @class = new ChatMembersPanel.Class3373();
			@class.social = social;
			@class.chatMembersPanel_0 = this;
			this.UI.Dispose();
			base.ShowGameObject();
			this.socialNetworkClass = @class.social;
			this.gclass1630_0 = chatMembers;
			this.UI.AddDisposable<GClass3824<UpdatableChatMember, ChatMember>>(new GClass3824<UpdatableChatMember, ChatMember>(this.gclass1630_0, ChatMembersPanel.Class3372.Instance, this._chatMemberTemplate, this._membersPlaceholder, new Action<UpdatableChatMember, ChatMember>(@class.method_0)));
		}

		// Token: 0x060100F0 RID: 65776 RVA: 0x00610CB0 File Offset: 0x0060EEB0
		public override void Close()
		{
			base.Close();
			SocialNetworkClass socialNetworkClass = this.socialNetworkClass;
			if (socialNetworkClass != null)
			{
				socialNetworkClass.SearchedFriendsList.Clear();
			}
			this.socialNetworkClass = null;
			if (this._contextMenu.gameObject.activeSelf)
			{
				this._contextMenu.Close();
			}
		}

		// Token: 0x0400C4D8 RID: 50392
		[SerializeField]
		private SimpleContextMenu _contextMenu;

		// Token: 0x0400C4D9 RID: 50393
		[SerializeField]
		private BanTimeWindow _banTimeWindow;

		// Token: 0x0400C4DA RID: 50394
		[SerializeField]
		private ChatMember _chatMemberTemplate;

		// Token: 0x0400C4DB RID: 50395
		[SerializeField]
		private RectTransform _membersPlaceholder;

		// Token: 0x0400C4DC RID: 50396
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x0400C4DD RID: 50397
		private GClass1630<UpdatableChatMember> gclass1630_0;

		// Token: 0x02003791 RID: 14225
		public class Class3372 : IComparer<UpdatableChatMember>
		{
			// Token: 0x0601553C RID: 87356 RVA: 0x00712B34 File Offset: 0x00710D34
			public int Compare(UpdatableChatMember x, UpdatableChatMember y)
			{
				if (x == null || y == null)
				{
					return -1;
				}
				int num = (int)((x.Info != null) ? x.Info.SelectedMemberCategory : ((EMemberCategory)(-1)));
				int num2 = (int)((y.Info != null) ? y.Info.SelectedMemberCategory : ((EMemberCategory)(-1)));
				if (num == num2 && num != -1)
				{
					return string.CompareOrdinal(x.Info.Nickname, y.Info.Nickname);
				}
				return num2 - num;
			}

			// Token: 0x04012102 RID: 73986
			public static readonly ChatMembersPanel.Class3372 Instance = new ChatMembersPanel.Class3372();
		}

		// Token: 0x02003792 RID: 14226
		[CompilerGenerated]
		public class Class3373
		{
			// Token: 0x06015540 RID: 87360 RVA: 0x00712BA0 File Offset: 0x00710DA0
			public void method_0(UpdatableChatMember member, ChatMember view)
			{
				ChatMembersPanel.Class3374 @class = new ChatMembersPanel.Class3374();
				@class.class3373_0 = this;
				@class.member = member;
				view.Show(@class.member, this.social.PlayerMember, true, new Action<Vector2>(@class.method_0));
			}

			// Token: 0x04012103 RID: 73987
			public SocialNetworkClass social;

			// Token: 0x04012104 RID: 73988
			public ChatMembersPanel chatMembersPanel_0;
		}

		// Token: 0x02003793 RID: 14227
		[CompilerGenerated]
		public class Class3374
		{
			// Token: 0x06015542 RID: 87362 RVA: 0x00712BE8 File Offset: 0x00710DE8
			public void method_0(Vector2 pos)
			{
				this.class3373_0.chatMembersPanel_0._contextMenu.Show<EFriendInteractionButton>(pos, new GClass3785(this.class3373_0.social, this.class3373_0.chatMembersPanel_0._banTimeWindow, this.member, this.class3373_0.social.GetInvitationByProfile(this.member)), null, null);
			}

			// Token: 0x04012105 RID: 73989
			public UpdatableChatMember member;

			// Token: 0x04012106 RID: 73990
			public ChatMembersPanel.Class3373 class3373_0;
		}
	}
}
