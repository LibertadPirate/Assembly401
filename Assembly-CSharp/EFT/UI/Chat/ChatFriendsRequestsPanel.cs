using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Chat
{
	// Token: 0x0200204A RID: 8266
	public class ChatFriendsRequestsPanel : UIElement
	{
		// Token: 0x0601014C RID: 65868 RVA: 0x006127D0 File Offset: 0x006109D0
		public void Show(SocialNetworkClass social)
		{
			ChatFriendsRequestsPanel.Class3384 @class = new ChatFriendsRequestsPanel.Class3384();
			@class.chatFriendsRequestsPanel_0 = this;
			@class.social = social;
			base.ShowGameObject();
			this.socialNetworkClass = @class.social;
			this.UI.AddDisposable<GClass3823<GClass1070, FriendsInvitationView>>(new GClass3823<GClass1070, FriendsInvitationView>(@class.social.InputFriendsInvitations.BindWhere(new Predicate<GClass1070>(ChatFriendsRequestsPanel.Class3383.class3383_0.method_0)), this._friendsInvitation, this._invitationsContainer, new Action<GClass1070, FriendsInvitationView>(@class.method_0)));
			this.UI.AddDisposable<GClass3823<GClass1070, FriendsInvitationView>>(new GClass3823<GClass1070, FriendsInvitationView>(@class.social.OutputFriendsInvitations.BindWhere(new Predicate<GClass1070>(ChatFriendsRequestsPanel.Class3383.class3383_0.method_1)), this._friendsInvitation, this._invitationsContainer, new Action<GClass1070, FriendsInvitationView>(@class.method_2)));
			this.UI.BindEvent(@class.social.InputFriendsInvitations.ItemsChanged, new Action(this.method_3));
			this.UI.BindEvent(@class.social.OutputFriendsInvitations.ItemsChanged, new Action(this.method_3));
			this.method_0();
			Button acceptAllButton = this._acceptAllButton;
			if (acceptAllButton == null)
			{
				return;
			}
			acceptAllButton.onClick.AddListener(new UnityAction(this.method_1));
		}

		// Token: 0x0601014D RID: 65869 RVA: 0x0022691B File Offset: 0x00224B1B
		public override void Close()
		{
			base.Close();
			Button acceptAllButton = this._acceptAllButton;
			if (acceptAllButton == null)
			{
				return;
			}
			acceptAllButton.onClick.RemoveListener(new UnityAction(this.method_1));
		}

		// Token: 0x0601014E RID: 65870 RVA: 0x00226944 File Offset: 0x00224B44
		public void method_0()
		{
			this._acceptAllButton.gameObject.SetActive(this.socialNetworkClass.InputFriendsInvitations.Count > 0);
		}

		// Token: 0x0601014F RID: 65871 RVA: 0x00612928 File Offset: 0x00610B28
		public void method_1()
		{
			ItemUiContext.Instance.ShowMessageWindow("UI/Social/AllRequestsAccept".Localized(null), new Action(this.method_2), new Action(ChatFriendsRequestsPanel.Class3383.class3383_0.method_2), null, 0f, false, TextAlignmentOptions.Center);
		}

		// Token: 0x06010150 RID: 65872 RVA: 0x00612984 File Offset: 0x00610B84
		public void method_2()
		{
			ChatFriendsRequestsPanel.Struct1231 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.chatFriendsRequestsPanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<ChatFriendsRequestsPanel.Struct1231>(ref @struct);
		}

		// Token: 0x06010151 RID: 65873 RVA: 0x006129BC File Offset: 0x00610BBC
		public void method_3()
		{
			int num = this.socialNetworkClass.InputFriendsInvitations.Count + this.socialNetworkClass.OutputFriendsInvitations.Count;
			if (this.int_0 == num)
			{
				return;
			}
			this.int_0 = num;
			this._requestsLabel.text = "Pending requests".Localized(null) + " (" + num.ToString() + ")";
			this.method_0();
		}

		// Token: 0x0400C55C RID: 50524
		private const string string_0 = "UI/Social/AllRequestsAccept";

		// Token: 0x0400C55D RID: 50525
		private const string string_1 = "UI/Social/AllRequestsAccepted";

		// Token: 0x0400C55E RID: 50526
		[SerializeField]
		private Button _acceptAllButton;

		// Token: 0x0400C55F RID: 50527
		[SerializeField]
		private SimpleContextMenu _contextMenu;

		// Token: 0x0400C560 RID: 50528
		[SerializeField]
		private FriendsInvitationView _friendsInvitation;

		// Token: 0x0400C561 RID: 50529
		[SerializeField]
		private RectTransform _invitationsContainer;

		// Token: 0x0400C562 RID: 50530
		[SerializeField]
		private CustomTextMeshProUGUI _requestsLabel;

		// Token: 0x0400C563 RID: 50531
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x0400C564 RID: 50532
		private int int_0 = -1;

		// Token: 0x0200379F RID: 14239
		[CompilerGenerated]
		[Serializable]
		public class Class3383
		{
			// Token: 0x06015568 RID: 87400 RVA: 0x002601DA File Offset: 0x0025E3DA
			public bool method_0(GClass1070 x)
			{
				return x.Profile != null;
			}

			// Token: 0x06015569 RID: 87401 RVA: 0x002601E5 File Offset: 0x0025E3E5
			public bool method_1(GClass1070 x)
			{
				return x.Profile != null;
			}

			// Token: 0x0601556A RID: 87402 RVA: 0x002601F0 File Offset: 0x0025E3F0
			public void method_2()
			{
			}

			// Token: 0x0601556B RID: 87403 RVA: 0x002601F2 File Offset: 0x0025E3F2
			public void method_3()
			{
			}

			// Token: 0x04012138 RID: 74040
			public static readonly ChatFriendsRequestsPanel.Class3383 class3383_0 = new ChatFriendsRequestsPanel.Class3383();

			// Token: 0x04012139 RID: 74041
			public static Predicate<GClass1070> predicate_0;

			// Token: 0x0401213A RID: 74042
			public static Predicate<GClass1070> predicate_1;

			// Token: 0x0401213B RID: 74043
			public static Action action_0;

			// Token: 0x0401213C RID: 74044
			public static Action action_1;
		}

		// Token: 0x020037A0 RID: 14240
		[CompilerGenerated]
		public class Class3384
		{
			// Token: 0x0601556D RID: 87405 RVA: 0x0071337C File Offset: 0x0071157C
			public void method_0(GClass1070 arg, FriendsInvitationView view)
			{
				Action<GClass1070, Vector2> onClick;
				if ((onClick = this.action_0) == null)
				{
					onClick = (this.action_0 = new Action<GClass1070, Vector2>(this.method_1));
				}
				view.Show(arg, onClick);
			}

			// Token: 0x0601556E RID: 87406 RVA: 0x002601FC File Offset: 0x0025E3FC
			public void method_1(GClass1070 invitation, Vector2 pos)
			{
				this.chatFriendsRequestsPanel_0._contextMenu.Show<EFriendInteractionButton>(pos, new GClass3785(this.social, null, invitation.From, invitation), null, null);
			}

			// Token: 0x0601556F RID: 87407 RVA: 0x007133B0 File Offset: 0x007115B0
			public void method_2(GClass1070 arg, FriendsInvitationView view)
			{
				Action<GClass1070, Vector2> onClick;
				if ((onClick = this.action_1) == null)
				{
					onClick = (this.action_1 = new Action<GClass1070, Vector2>(this.method_3));
				}
				view.Show(arg, onClick);
			}

			// Token: 0x06015570 RID: 87408 RVA: 0x00260224 File Offset: 0x0025E424
			public void method_3(GClass1070 invitation, Vector2 pos)
			{
				this.chatFriendsRequestsPanel_0._contextMenu.Show<EFriendInteractionButton>(pos, new GClass3785(this.social, null, invitation.To, invitation), null, null);
			}

			// Token: 0x0401213D RID: 74045
			public ChatFriendsRequestsPanel chatFriendsRequestsPanel_0;

			// Token: 0x0401213E RID: 74046
			public SocialNetworkClass social;

			// Token: 0x0401213F RID: 74047
			public Action<GClass1070, Vector2> action_0;

			// Token: 0x04012140 RID: 74048
			public Action<GClass1070, Vector2> action_1;
		}
	}
}
