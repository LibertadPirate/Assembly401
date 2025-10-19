using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using Communications;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200126F RID: 4719
public class SocialNetworkClass
{
	// Token: 0x17001695 RID: 5781
	// (get) Token: 0x0600961E RID: 38430 RVA: 0x001DBAED File Offset: 0x001D9CED
	public IEnumerable<DialogueClass> Dialogues
	{
		get
		{
			return this.UnpinnedDialogues.Concat(this.PinnedDialogues);
		}
	}

	// Token: 0x17001696 RID: 5782
	// (get) Token: 0x0600961F RID: 38431 RVA: 0x001DBB00 File Offset: 0x001D9D00
	// (set) Token: 0x06009620 RID: 38432 RVA: 0x001DBB08 File Offset: 0x001D9D08
	public GClass1630<DialogueClass> PinnedDialogues { get; set; }

	// Token: 0x17001697 RID: 5783
	// (get) Token: 0x06009621 RID: 38433 RVA: 0x001DBB11 File Offset: 0x001D9D11
	// (set) Token: 0x06009622 RID: 38434 RVA: 0x001DBB19 File Offset: 0x001D9D19
	public GClass1630<DialogueClass> UnpinnedDialogues { get; set; }

	// Token: 0x17001698 RID: 5784
	// (get) Token: 0x06009623 RID: 38435 RVA: 0x001DBB22 File Offset: 0x001D9D22
	// (set) Token: 0x06009624 RID: 38436 RVA: 0x001DBB2A File Offset: 0x001D9D2A
	public List<DialogueClass> List_0 { get; set; }

	// Token: 0x17001699 RID: 5785
	// (get) Token: 0x06009625 RID: 38437 RVA: 0x001DBB33 File Offset: 0x001D9D33
	// (set) Token: 0x06009626 RID: 38438 RVA: 0x001DBB3B File Offset: 0x001D9D3B
	public ChatMessageClass ReplyToMessage { get; set; }

	// Token: 0x1700169A RID: 5786
	// (get) Token: 0x06009627 RID: 38439 RVA: 0x001DBB44 File Offset: 0x001D9D44
	// (set) Token: 0x06009628 RID: 38440 RVA: 0x001DBB4C File Offset: 0x001D9D4C
	public DialogueClass SelectedDialogue { get; set; }

	// Token: 0x1700169B RID: 5787
	// (get) Token: 0x06009629 RID: 38441 RVA: 0x001DBB55 File Offset: 0x001D9D55
	// (set) Token: 0x0600962A RID: 38442 RVA: 0x001DBB5D File Offset: 0x001D9D5D
	public UpdatableChatMember PlayerMember { get; set; }

	// Token: 0x1700169C RID: 5788
	// (get) Token: 0x0600962B RID: 38443 RVA: 0x001DBB66 File Offset: 0x001D9D66
	// (set) Token: 0x0600962C RID: 38444 RVA: 0x001DBB6E File Offset: 0x001D9D6E
	public UpdatableChatMember SystemMember { get; set; }

	// Token: 0x1700169D RID: 5789
	// (get) Token: 0x0600962D RID: 38445 RVA: 0x001DBB77 File Offset: 0x001D9D77
	// (set) Token: 0x0600962E RID: 38446 RVA: 0x001DBB7F File Offset: 0x001D9D7F
	public GDelegate33 GDelegate33_0 { get; set; }

	// Token: 0x1700169E RID: 5790
	// (get) Token: 0x0600962F RID: 38447 RVA: 0x001DBB88 File Offset: 0x001D9D88
	// (set) Token: 0x06009630 RID: 38448 RVA: 0x001DBB90 File Offset: 0x001D9D90
	public GClass1630<UpdatableChatMember> SearchedFriendsList { get; set; }

	// Token: 0x1700169F RID: 5791
	// (get) Token: 0x06009631 RID: 38449 RVA: 0x001DBB99 File Offset: 0x001D9D99
	// (set) Token: 0x06009632 RID: 38450 RVA: 0x001DBBA1 File Offset: 0x001D9DA1
	public GClass1630<UpdatableChatMember> FriendsList { get; set; }

	// Token: 0x170016A0 RID: 5792
	// (get) Token: 0x06009633 RID: 38451 RVA: 0x001DBBAA File Offset: 0x001D9DAA
	// (set) Token: 0x06009634 RID: 38452 RVA: 0x001DBBB1 File Offset: 0x001D9DB1
	public static GClass1630<UpdatableChatMember> IgnoringYouList { get; set; }

	// Token: 0x170016A1 RID: 5793
	// (get) Token: 0x06009635 RID: 38453 RVA: 0x001DBBB9 File Offset: 0x001D9DB9
	// (set) Token: 0x06009636 RID: 38454 RVA: 0x001DBBC1 File Offset: 0x001D9DC1
	public GClass1630<GClass1070> InputFriendsInvitations { get; set; }

	// Token: 0x170016A2 RID: 5794
	// (get) Token: 0x06009637 RID: 38455 RVA: 0x001DBBCA File Offset: 0x001D9DCA
	// (set) Token: 0x06009638 RID: 38456 RVA: 0x001DBBD2 File Offset: 0x001D9DD2
	public GClass1630<GClass1070> OutputFriendsInvitations { get; set; }

	// Token: 0x170016A3 RID: 5795
	// (get) Token: 0x06009639 RID: 38457 RVA: 0x001DBBDB File Offset: 0x001D9DDB
	// (set) Token: 0x0600963A RID: 38458 RVA: 0x001DBBE3 File Offset: 0x001D9DE3
	public bool FullyRead { get; set; }

	// Token: 0x170016A4 RID: 5796
	// (get) Token: 0x0600963B RID: 38459 RVA: 0x001DBBEC File Offset: 0x001D9DEC
	// (set) Token: 0x0600963C RID: 38460 RVA: 0x001DBBF4 File Offset: 0x001D9DF4
	public bool MessageListUpdating { get; set; }

	// Token: 0x170016A5 RID: 5797
	// (get) Token: 0x0600963D RID: 38461 RVA: 0x001DBBFD File Offset: 0x001D9DFD
	public bool ReportAvailable
	{
		get
		{
			return this.IChatInteractions.ReportAvailable;
		}
	}

	// Token: 0x0600963E RID: 38462 RVA: 0x001DBC0A File Offset: 0x001D9E0A
	public bool PlayerAlreadyReported(string aId, EReportType reportType)
	{
		return this.IChatInteractions.PlayerAlreadyReported(aId, reportType);
	}

	// Token: 0x0600963F RID: 38463 RVA: 0x001DBC19 File Offset: 0x001D9E19
	public void ReportNickname(string playerId, Callback callback)
	{
		this.IChatInteractions.ReportNickname(playerId, callback);
	}

	// Token: 0x06009640 RID: 38464 RVA: 0x004BE178 File Offset: 0x004BC378
	public ChatMessageClass method_0(UpdatableChatMember member, EMessageParamsAction paramsAction)
	{
		return new ChatMessageClass
		{
			_id = Guid.NewGuid().ToString(),
			LocalDateTime = EFTDateTimeClass.Now,
			UtcDateTime = EFTDateTimeClass.UtcNow,
			Text = "System message!",
			Type = EMessageType.SystemMessage,
			Member = this.SystemMember,
			Params = new ChatMessageClass.GClass1067
			{
				Member = member,
				Action = paramsAction
			}
		};
	}

	// Token: 0x06009641 RID: 38465 RVA: 0x004BE1F0 File Offset: 0x004BC3F0
	public void method_1(IChatInteractions session, InventoryController inventoryController, string matchingVersion)
	{
		this.IChatInteractions = session;
		this.InventoryController_0 = inventoryController;
		this.String_3 = matchingVersion;
		this.PinnedDialogues = new GClass1630<DialogueClass>();
		this.UnpinnedDialogues = new GClass1630<DialogueClass>();
		this.List_0 = new List<DialogueClass>();
		this.SearchedFriendsList = new GClass1630<UpdatableChatMember>();
		this.FriendsList = new GClass1630<UpdatableChatMember>();
		SocialNetworkClass.IgnoringYouList = new GClass1630<UpdatableChatMember>();
		this.InputFriendsInvitations = new GClass1630<GClass1070>();
		this.OutputFriendsInvitations = new GClass1630<GClass1070>();
		this.PlayerMember = UpdatableChatMember.FindOrCreate(this.IChatInteractions.Profile.Id, new Func<string, UpdatableChatMember>(SocialNetworkClass.Class1610.class1610_0.method_0));
		this.PlayerMember.SetNickname(this.IChatInteractions.Profile.Nickname);
		this.PlayerMember.SetCategory(this.IChatInteractions.Profile.Info.SelectedMemberCategory);
		this.SystemMember = UpdatableChatMember.FindOrCreate("59e7125688a45068a6249071", new Func<string, UpdatableChatMember>(SocialNetworkClass.Class1610.class1610_0.method_1));
		this.SystemMember.SetNickname("SYSTEM");
		this.SystemMember.SetCategory(EMemberCategory.System);
		this.UpdateDialogueList(new Action(this.method_12));
		this.IChatInteractions.GetFriendsList(new Callback<GClass1055>(this.method_13));
		this.IChatInteractions.GetInputFriendsRequests(new Callback<GClass1056[]>(this.method_14));
		this.IChatInteractions.GetOutputFriendsRequests(new Callback<GClass1056[]>(this.method_15));
		Singleton<NotificationManagerClass>.Instance.OnNotificationReceived -= this.method_2;
		Singleton<NotificationManagerClass>.Instance.OnNotificationReceived += this.method_2;
	}

	// Token: 0x06009642 RID: 38466 RVA: 0x004BE3B0 File Offset: 0x004BC5B0
	public void method_2(NotificationAbstractClass notification)
	{
		SocialNetworkClass.Class1625 @class = new SocialNetworkClass.Class1625();
		GClass2514 gclass = notification as GClass2514;
		if (gclass == null)
		{
			GClass2515 gclass2 = notification as GClass2515;
			if (gclass2 != null)
			{
				this.FriendsList.Remove(gclass2.Profile);
				Singleton<GUISounds>.Instance.PlayChatSound(ESocialNetworkSoundType.DeclinedRequest);
				return;
			}
			@class.<friendsAccept>5__2 = (notification as GClass2519);
			if (@class.<friendsAccept>5__2 != null)
			{
				this.FriendsList.Add(@class.<friendsAccept>5__2.Profile);
				this.OutputFriendsInvitations.Remove(this.OutputFriendsInvitations.FirstOrDefault(new Func<GClass1070, bool>(@class.method_0)));
				Singleton<GUISounds>.Instance.PlayChatSound(ESocialNetworkSoundType.AcceptedRequest);
				return;
			}
			@class.<friendsDecline>5__3 = (notification as GClass2523);
			if (@class.<friendsDecline>5__3 != null)
			{
				this.OutputFriendsInvitations.Remove(this.OutputFriendsInvitations.FirstOrDefault(new Func<GClass1070, bool>(@class.method_1)));
				Singleton<GUISounds>.Instance.PlayChatSound(ESocialNetworkSoundType.DeclinedRequest);
				return;
			}
			@class.<kickedFromGroup>5__4 = (notification as GClass2520);
			if (@class.<kickedFromGroup>5__4 != null)
			{
				this.RemoveDialogue(this.Dialogues.FirstOrDefault(new Func<DialogueClass, bool>(@class.method_2)));
				return;
			}
			GClass2521 gclass3 = notification as GClass2521;
			if (gclass3 != null)
			{
				SocialNetworkClass.IgnoringYouList.Add(gclass3.Profile);
				Singleton<GUISounds>.Instance.PlayChatSound(ESocialNetworkSoundType.StartIgnore);
				return;
			}
			GClass2522 gclass4 = notification as GClass2522;
			if (gclass4 != null)
			{
				SocialNetworkClass.IgnoringYouList.Remove(gclass4.Profile);
				return;
			}
			GClass2517 gclass5 = notification as GClass2517;
			if (gclass5 != null)
			{
				this.method_3(gclass5);
				return;
			}
			GClass2518 gclass6 = notification as GClass2518;
			if (gclass6 == null)
			{
				return;
			}
			this.method_4(gclass6);
		}
		else if (gclass.Message != null)
		{
			this.method_6(gclass.Message, gclass.DialogueId);
			return;
		}
	}

	// Token: 0x06009643 RID: 38467 RVA: 0x004BE56C File Offset: 0x004BC76C
	public void method_3(GClass2517 newFriend)
	{
		GClass1070 newItem = new GClass1070
		{
			_id = newFriend.Id,
			Date = EFTDateTimeClass.NowUnix,
			From = newFriend.Profile,
			To = this.PlayerMember,
			InputInvitation = true,
			Profile = newFriend.Profile
		};
		this.InputFriendsInvitations.Add(newItem);
		Singleton<GUISounds>.Instance.PlayChatSound(ESocialNetworkSoundType.IncomingFriendRequest);
	}

	// Token: 0x06009644 RID: 38468 RVA: 0x004BE5D8 File Offset: 0x004BC7D8
	public void method_4(GClass2518 friendRequestCanceled)
	{
		SocialNetworkClass.Class1626 @class = new SocialNetworkClass.Class1626();
		@class.friendRequestCanceled = friendRequestCanceled;
		GClass1070 gclass = this.InputFriendsInvitations.FirstOrDefault(new Func<GClass1070, bool>(@class.method_0));
		if (gclass == null)
		{
			Debug.LogErrorFormat("No invites from {0} | Profile id {1}", new object[]
			{
				@class.friendRequestCanceled.Profile.LocalizedNickname,
				@class.friendRequestCanceled.Profile.Id
			});
			return;
		}
		this.InputFriendsInvitations.Remove(gclass);
	}

	// Token: 0x06009645 RID: 38469 RVA: 0x004BE654 File Offset: 0x004BC854
	public Task<bool> RedeemProfileRewards(IEnumerable<ProfileChangeEvent> rewards)
	{
		SocialNetworkClass.Struct527 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.SocialNetworkClass = this;
		@struct.rewards = rewards;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<SocialNetworkClass.Struct527>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009646 RID: 38470 RVA: 0x004BE6A0 File Offset: 0x004BC8A0
	public bool TryGetDialog(string chatRoomId, out DialogueClass dialog)
	{
		SocialNetworkClass.Class1627 @class = new SocialNetworkClass.Class1627();
		@class.chatRoomId = chatRoomId;
		dialog = this.Dialogues.FirstOrDefault(new Func<DialogueClass, bool>(@class.method_0));
		return dialog != null;
	}

	// Token: 0x06009647 RID: 38471 RVA: 0x004BE6D8 File Offset: 0x004BC8D8
	[CanBeNull]
	public DialogueClass CreateDialogue(GClass1059 roomInformation, bool select = false)
	{
		DialogueClass dialogueClass;
		if (!this.TryGetDialog(roomInformation.Id, out dialogueClass))
		{
			dialogueClass = new DialogueClass(roomInformation, this.PlayerMember, null);
			if (roomInformation.pinned)
			{
				this.PinnedDialogues.Add(dialogueClass);
			}
			else
			{
				this.UnpinnedDialogues.Add(dialogueClass);
			}
		}
		if (select)
		{
			this.method_11(dialogueClass, true);
		}
		return dialogueClass;
	}

	// Token: 0x06009648 RID: 38472 RVA: 0x004BE734 File Offset: 0x004BC934
	public void UpdateDialogueList([CanBeNull] Action callback)
	{
		SocialNetworkClass.Class1628 @class = new SocialNetworkClass.Class1628();
		@class.SocialNetworkClass = this;
		@class.callback = callback;
		this.MessageListUpdating = true;
		this.IChatInteractions.ChatGetDialogList(30, this.Dialogues.Count<DialogueClass>(), new Callback<GClass1059[]>(@class.method_0));
	}

	// Token: 0x06009649 RID: 38473 RVA: 0x001DBC28 File Offset: 0x001D9E28
	public void UpdateDialogMessages(DialogueClass dialogue, double time)
	{
		dialogue.UpdateDialogMessages(this.IChatInteractions, time);
	}

	// Token: 0x0600964A RID: 38474 RVA: 0x004BE780 File Offset: 0x004BC980
	public void SendMessage(DialogueClass dialogue, EMessageType messageType, ChatMessageClass message, Action callback)
	{
		SocialNetworkClass.Class1629 @class = new SocialNetworkClass.Class1629();
		@class.message = message;
		@class.callback = callback;
		if (messageType == EMessageType.GlobalChat)
		{
			GDelegate33 gdelegate33_ = this.GDelegate33_0;
			if (gdelegate33_ == null)
			{
				return;
			}
			gdelegate33_(@class.message, this.ReplyToMessage, @class.callback);
			return;
		}
		else
		{
			if (!dialogue.ActiveUsers.Contains(this.PlayerMember))
			{
				NotificationManagerClass.DisplayWarningNotification("You were removed from this dialogue".Localized(null), ENotificationDurationType.Default);
				return;
			}
			if (string.IsNullOrEmpty(@class.message.Text))
			{
				return;
			}
			string text = @class.message.Text.SubstringIfNecessary(500);
			this.IChatInteractions.ChatSendMessage(dialogue._id, (int)messageType, text, (this.ReplyToMessage == null) ? string.Empty : this.ReplyToMessage._id, new Callback<string>(@class.method_0));
			Singleton<GUISounds>.Instance.PlayChatSound(ESocialNetworkSoundType.OutgoingMessage);
			this.method_7(@class.message, dialogue._id);
			return;
		}
	}

	// Token: 0x0600964B RID: 38475 RVA: 0x004BE870 File Offset: 0x004BCA70
	public void DeleteDialogMessages(DialogueClass dialogue)
	{
		SocialNetworkClass.Struct526 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.SocialNetworkClass = this;
		@struct.dialogue = dialogue;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<SocialNetworkClass.Struct526>(ref @struct);
	}

	// Token: 0x0600964C RID: 38476 RVA: 0x004BE8B0 File Offset: 0x004BCAB0
	public void DeleteDialog(DialogueClass dialogue)
	{
		SocialNetworkClass.Struct525 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.SocialNetworkClass = this;
		@struct.dialogue = dialogue;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<SocialNetworkClass.Struct525>(ref @struct);
	}

	// Token: 0x0600964D RID: 38477 RVA: 0x001DBC37 File Offset: 0x001D9E37
	public void DeleteMessage(DialogueClass dialogue, ChatMessageClass message)
	{
		this.IChatInteractions.ChatDeleteMessage(dialogue._id, message._id, new Callback<string>(SocialNetworkClass.Class1610.class1610_0.method_8));
		this.method_8(dialogue, message);
	}

	// Token: 0x0600964E RID: 38478 RVA: 0x004BE8F0 File Offset: 0x004BCAF0
	public void method_5(int secondsLeft)
	{
		string message = string.Format("NetworkError/TooManyFriendRequestsMessage".Localized(null), secondsLeft);
		MonoBehaviourSingleton<PreloaderUI>.Instance.ShowErrorScreen("NetworkError/TooManyFriendRequestsHeader".Localized(null), message, null);
	}

	// Token: 0x0600964F RID: 38479 RVA: 0x004BE92C File Offset: 0x004BCB2C
	public void SendFriendRequest(UpdatableChatMember member, Callback callback)
	{
		SocialNetworkClass.Class1611 @class = new SocialNetworkClass.Class1611();
		@class.member = member;
		@class.SocialNetworkClass = this;
		@class.callback = callback;
		bool flag = true;
		int num = 0;
		DateTime d;
		if (this.Dictionary_0.TryGetValue(@class.member.Id, out d))
		{
			num = (int)(d - DateTime.Now).TotalSeconds;
			flag = (num < 0);
		}
		if (!flag)
		{
			this.method_5(num);
			return;
		}
		if (this.OutputFriendsInvitations.Any(new Func<GClass1070, bool>(@class.method_0)) || this.InputFriendsInvitations.Any(new Func<GClass1070, bool>(@class.method_1)) || this.FriendsList.Contains(@class.member))
		{
			Debug.LogWarning("> You can't add this guy to your friends list!");
			return;
		}
		if (this.Bool_0)
		{
			return;
		}
		this.Bool_0 = true;
		this.IChatInteractions.SendFriendRequest(@class.member.Id, new Callback<GClass3934>(@class.method_2));
		Singleton<GUISounds>.Instance.PlayChatSound(ESocialNetworkSoundType.OutgoingFriendRequest);
	}

	// Token: 0x06009650 RID: 38480 RVA: 0x004BEA28 File Offset: 0x004BCC28
	public Task CancelFriendRequest(UpdatableChatMember member)
	{
		SocialNetworkClass.Struct524 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.SocialNetworkClass = this;
		@struct.member = member;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<SocialNetworkClass.Struct524>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009651 RID: 38481 RVA: 0x004BEA74 File Offset: 0x004BCC74
	public void AcceptFriendRequest(GClass1070 invitation, Action<GClass1070> callback)
	{
		SocialNetworkClass.Class1613 @class = new SocialNetworkClass.Class1613();
		@class.invitation = invitation;
		@class.SocialNetworkClass = this;
		@class.callback = callback;
		@class.request = this.InputFriendsInvitations.FirstOrDefault(new Func<GClass1070, bool>(@class.method_0));
		if (@class.request == null)
		{
			Debug.LogError("> > > Incoming request is null");
			return;
		}
		if (this.List_1.Contains(@class.request))
		{
			return;
		}
		this.InputFriendsInvitations.Remove(@class.request);
		this.List_1.Add(@class.request);
		this.IChatInteractions.AcceptFriendRequest(@class.request.From.Id, new Callback(@class.method_1));
	}

	// Token: 0x06009652 RID: 38482 RVA: 0x004BEB2C File Offset: 0x004BCD2C
	public Task AcceptAllFriendRequests()
	{
		SocialNetworkClass.Struct523 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.SocialNetworkClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<SocialNetworkClass.Struct523>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009653 RID: 38483 RVA: 0x004BEB70 File Offset: 0x004BCD70
	public void DeclineFriendRequest(GClass1070 invitation, Callback callback)
	{
		SocialNetworkClass.Class1614 @class = new SocialNetworkClass.Class1614();
		@class.invitation = invitation;
		this.IChatInteractions.DeclineFriendRequest(@class.invitation.From.Id, callback);
		this.InputFriendsInvitations.Remove(this.InputFriendsInvitations.FirstOrDefault(new Func<GClass1070, bool>(@class.method_0)));
		Singleton<GUISounds>.Instance.PlayChatSound(ESocialNetworkSoundType.DeclinedRequest);
	}

	// Token: 0x06009654 RID: 38484 RVA: 0x001DBC77 File Offset: 0x001D9E77
	public void RemoveFromFriendsList(UpdatableChatMember member, Callback callback)
	{
		this.IChatInteractions.RemoveFromFriendsList(member.Id, callback);
		this.FriendsList.Remove(member);
	}

	// Token: 0x06009655 RID: 38485 RVA: 0x001DBC98 File Offset: 0x001D9E98
	public void MutePlayer(UpdatableChatMember member, Callback callback)
	{
		this.IChatInteractions.MutePlayer(member.Id, callback);
		member.SetIgnoreStatus(true);
	}

	// Token: 0x06009656 RID: 38486 RVA: 0x001DBCB3 File Offset: 0x001D9EB3
	public void UnmutePlayer(UpdatableChatMember member, Callback callback)
	{
		this.IChatInteractions.UnmutePlayer(member.Id, callback);
		member.SetIgnoreStatus(false);
	}

	// Token: 0x06009657 RID: 38487 RVA: 0x001DBCCE File Offset: 0x001D9ECE
	public void BanPlayer(UpdatableChatMember member, TimeSpan duration)
	{
		Singleton<ChatClient>.Instance.Session.Ban(member.Id, duration, "", new Callback<DateTime>(SocialNetworkClass.Class1610.class1610_0.method_10));
	}

	// Token: 0x06009658 RID: 38488 RVA: 0x001DBD0A File Offset: 0x001D9F0A
	public void UnbanPlayer(UpdatableChatMember member)
	{
		Singleton<ChatClient>.Instance.Session.Unban(member.Id, "", new Callback(SocialNetworkClass.Class1610.class1610_0.method_11));
	}

	// Token: 0x06009659 RID: 38489 RVA: 0x004BEBD4 File Offset: 0x004BCDD4
	public void SetBannedPlayerStatus([CanBeNull] UpdatableChatMember member, DateTime toDateTime)
	{
		if (member == null)
		{
			return;
		}
		if (member.Info == null)
		{
			Debug.LogError("Member's info is null");
			return;
		}
		member.SetBanStatus(true);
		DialogueClass dialogueClass = this.Dialogues.FirstOrDefault(new Func<DialogueClass, bool>(SocialNetworkClass.Class1610.class1610_0.method_12));
		if (dialogueClass != null)
		{
			this.DisplayMessage(this.method_0(member, EMessageParamsAction.BanPlayer), dialogueClass);
		}
	}

	// Token: 0x0600965A RID: 38490 RVA: 0x004BEC3C File Offset: 0x004BCE3C
	public void SetUnbannedPlayerStatus([CanBeNull] UpdatableChatMember member)
	{
		if (member == null)
		{
			return;
		}
		if (member.Info == null)
		{
			Debug.LogError("Member's info is null");
			return;
		}
		DialogueClass dialogueClass = this.Dialogues.FirstOrDefault(new Func<DialogueClass, bool>(SocialNetworkClass.Class1610.class1610_0.method_13));
		if (dialogueClass != null)
		{
			this.DisplayMessage(this.method_0(member, EMessageParamsAction.UnbanPlayer), dialogueClass);
		}
		member.SetBanStatus(false);
	}

	// Token: 0x0600965B RID: 38491 RVA: 0x001DBD45 File Offset: 0x001D9F45
	public void CreateGroupDialogue(string name, string[] members, Callback callback)
	{
		this.IChatInteractions.ChatCreateGroupDialog(name, members, callback);
	}

	// Token: 0x0600965C RID: 38492 RVA: 0x001DBD55 File Offset: 0x001D9F55
	public void InviteToDialogue(DialogueClass dialogue, List<UpdatableChatMember> members, Callback callback)
	{
		this.IChatInteractions.InviteToDialogue(dialogue._id, members.Select(new Func<UpdatableChatMember, string>(SocialNetworkClass.Class1610.class1610_0.method_14)).ToArray<string>(), callback);
	}

	// Token: 0x0600965D RID: 38493 RVA: 0x001DBD93 File Offset: 0x001D9F93
	public void RemoveMemberFromDialogue(DialogueClass dialogue, UpdatableChatMember member, Callback callback)
	{
		this.IChatInteractions.RemoveFromDialogue(dialogue._id, member.Id, callback);
	}

	// Token: 0x0600965E RID: 38494 RVA: 0x001DBDAD File Offset: 0x001D9FAD
	public void TransferLeadership(DialogueClass dialogue, UpdatableChatMember to, Callback callback)
	{
		this.IChatInteractions.TransferChatLeadership(dialogue._id, to.Id, callback);
	}

	// Token: 0x0600965F RID: 38495 RVA: 0x004BECA4 File Offset: 0x004BCEA4
	public void LeaveDialogue(DialogueClass dialogue, Callback callback)
	{
		SocialNetworkClass.Class1615 @class = new SocialNetworkClass.Class1615();
		@class.dialogue = dialogue;
		this.IChatInteractions.LeaveChatDialogue(@class.dialogue._id, callback);
		this.RemoveDialogue(this.Dialogues.FirstOrDefault(new Func<DialogueClass, bool>(@class.method_0)));
	}

	// Token: 0x06009660 RID: 38496 RVA: 0x004BECF4 File Offset: 0x004BCEF4
	public void GetChatServersList(Action<ChatServerClass[]> callback)
	{
		SocialNetworkClass.Class1616 @class = new SocialNetworkClass.Class1616();
		@class.callback = callback;
		this.IChatInteractions.GetChatServers(this.String_3, new Callback<ChatServerClass[]>(@class.method_0));
	}

	// Token: 0x06009661 RID: 38497 RVA: 0x001DBDC7 File Offset: 0x001D9FC7
	public void SetReplyToMessage([CanBeNull] ChatMessageClass replyMessage)
	{
		this.ReplyToMessage = replyMessage;
	}

	// Token: 0x06009662 RID: 38498 RVA: 0x004BED2C File Offset: 0x004BCF2C
	public void FindAccountByNickname(string nickname, Action callback)
	{
		SocialNetworkClass.Class1617 @class = new SocialNetworkClass.Class1617();
		@class.SocialNetworkClass = this;
		@class.callback = callback;
		this.IChatInteractions.FindAccountByNickname(nickname, new Callback<UpdatableChatMember[]>(@class.method_0));
	}

	// Token: 0x06009663 RID: 38499 RVA: 0x004BED68 File Offset: 0x004BCF68
	public string GetDialogueHeaderByType(DialogueClass info)
	{
		switch (info.Type)
		{
		case EMessageType.UserMessage:
			if (info.Profile != null)
			{
				return info.Profile.LocalizedNickname;
			}
			return "NULL";
		case EMessageType.NpcTraderMessage:
		case EMessageType.AuctionMessage:
		case EMessageType.FleamarketMessage:
		case EMessageType.InsuranceReturn:
		case EMessageType.QuestStart:
		case EMessageType.QuestFail:
		case EMessageType.QuestSuccess:
		case EMessageType.MessageWithItems:
		case EMessageType.InitialSupport:
		case EMessageType.BtrItemsDelivery:
			return Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[info._id].Nickname.Localized(null);
		case EMessageType.GroupChatMessage:
		case EMessageType.GlobalChat:
			return info.Name;
		case EMessageType.SystemMessage:
		{
			UpdatableChatMember member = info.Message.Member;
			string result;
			if (member != null)
			{
				if ((result = member.LocalizedNickname) != null)
				{
					return result;
				}
			}
			result = "Unknown";
			return result;
		}
		}
		return string.Empty;
	}

	// Token: 0x06009664 RID: 38500 RVA: 0x004BEE30 File Offset: 0x004BD030
	[CanBeNull]
	public GClass1070 GetInvitationByProfile(UpdatableChatMember member)
	{
		SocialNetworkClass.Class1618 @class = new SocialNetworkClass.Class1618();
		@class.member = member;
		IEnumerable<GClass1070> inputFriendsInvitations = this.InputFriendsInvitations;
		Func<GClass1070, bool> predicate;
		if ((predicate = @class.func_0) == null)
		{
			predicate = (@class.func_0 = new Func<GClass1070, bool>(@class.method_0));
		}
		using (IEnumerator<GClass1070> enumerator = inputFriendsInvitations.Where(predicate).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return this.OutputFriendsInvitations.FirstOrDefault(new Func<GClass1070, bool>(@class.method_1));
	}

	// Token: 0x06009665 RID: 38501 RVA: 0x004BEEC0 File Offset: 0x004BD0C0
	public void method_6(ChatMessageClass message, string dialogueId)
	{
		if (message.Member == this.PlayerMember)
		{
			return;
		}
		ESocialNetworkSoundType soundType = ESocialNetworkSoundType.IncomingMessage;
		if (message.HasRewards)
		{
			soundType = ((message.Type == EMessageType.InsuranceReturn || message.Type == EMessageType.BtrItemsDelivery) ? ESocialNetworkSoundType.IncomingMessageInsurance : ESocialNetworkSoundType.IncomingMessageAttachments);
		}
		Singleton<GUISounds>.Instance.PlayChatSound(soundType);
		this.method_7(message, dialogueId);
	}

	// Token: 0x06009666 RID: 38502 RVA: 0x004BEF14 File Offset: 0x004BD114
	public void method_7(ChatMessageClass message, string dialogueId)
	{
		SocialNetworkClass.Class1619 @class = new SocialNetworkClass.Class1619();
		@class.SocialNetworkClass = this;
		@class.message = message;
		if (this.TryGetDialog(dialogueId, out @class.dialogue))
		{
			this.DisplayMessage(@class.message, @class.dialogue);
			return;
		}
		this.IChatInteractions.GetDialogInformation(dialogueId, new Callback<GClass1059>(@class.method_0));
	}

	// Token: 0x06009667 RID: 38503 RVA: 0x004BEF70 File Offset: 0x004BD170
	public void DisplayMessage(ChatMessageClass message, DialogueClass dialogue)
	{
		this.OnLastMessageUpdatedGlobal.Invoke(new KeyValuePair<DialogueClass, ChatMessageClass>(dialogue, message));
		if (dialogue.Type == EMessageType.UserMessage || dialogue.Type == EMessageType.GlobalChat)
		{
			message.Text = message.Text.SubstringIfNecessary(500);
		}
		dialogue.Message = message;
		if (this.SelectedDialogue == dialogue && MonoBehaviourSingleton<CommonUI>.Instance.ChatScreen.gameObject.activeSelf)
		{
			dialogue.New = 0;
			dialogue.AttachmentsNew = 0;
		}
		else if (message.HasRewards)
		{
			dialogue.AttachmentsNew++;
		}
		else
		{
			dialogue.New++;
		}
		if (dialogue.Type == EMessageType.GlobalChat && dialogue.ChatMessages.Count >= 100)
		{
			ChatMessageClass messageToDelete = dialogue.ChatMessages.FirstOrDefault<ChatMessageClass>();
			this.method_8(dialogue, messageToDelete);
		}
		dialogue.ChatMessages.Add(message);
		dialogue.OnLastMessageUpdated.Invoke(message);
		if (message.Params != null)
		{
			switch (message.Params.Action)
			{
			case EMessageParamsAction.KickUserFromDialog:
			case EMessageParamsAction.LeaveDialog:
				if (dialogue.ActiveUsers.Contains(message.Params.Member))
				{
					dialogue.ActiveUsers.Remove(message.Params.Member);
				}
				break;
			case EMessageParamsAction.AddUserToDialog:
				if (!dialogue.ActiveUsers.Contains(message.Params.Member))
				{
					dialogue.ActiveUsers.Add(message.Params.Member);
				}
				break;
			case EMessageParamsAction.NewOwner:
				dialogue.Owner = message.Params.Member.Id;
				break;
			}
		}
		if (dialogue == this.SelectedDialogue)
		{
			this.method_9(dialogue);
			return;
		}
		this.method_10(dialogue);
	}

	// Token: 0x06009668 RID: 38504 RVA: 0x004BF11C File Offset: 0x004BD31C
	public void method_8([CanBeNull] DialogueClass dialogue, [CanBeNull] ChatMessageClass messageToDelete)
	{
		SocialNetworkClass.Class1620 @class = new SocialNetworkClass.Class1620();
		@class.messageToDelete = messageToDelete;
		if (dialogue != null && @class.messageToDelete != null)
		{
			dialogue.ChatMessages.Remove(@class.messageToDelete);
			if (dialogue.ChatMessages.Select(new Func<ChatMessageClass, UpdatableChatMember>(SocialNetworkClass.Class1610.class1610_0.method_15)).Count(new Func<UpdatableChatMember, bool>(@class.method_0)) <= 0 && !dialogue.ActiveUsers.Contains(@class.messageToDelete.Member))
			{
				dialogue.SessionMentionedUsers.Remove(@class.messageToDelete.Member);
			}
			return;
		}
		Debug.LogWarningFormat("Something is null. Dialog: {0}. Message: {1}.", new object[]
		{
			(dialogue == null) ? "is null" : "not null",
			(@class.messageToDelete == null) ? "is null" : "not null"
		});
	}

	// Token: 0x06009669 RID: 38505 RVA: 0x004BF200 File Offset: 0x004BD400
	public void RemoveDialogue([CanBeNull] DialogueClass dialogue)
	{
		if (dialogue == null)
		{
			return;
		}
		if (this.UnpinnedDialogues.Contains(dialogue))
		{
			this.UnpinnedDialogues.Remove(dialogue);
		}
		else if (this.PinnedDialogues.Contains(dialogue))
		{
			this.PinnedDialogues.Remove(dialogue);
		}
		else
		{
			Debug.LogError("Critical error removing dialogue " + dialogue._id);
		}
		this.SetSelectedStatus(this.Dialogues.LastOrDefault<DialogueClass>(), true);
	}

	// Token: 0x0600966A RID: 38506 RVA: 0x004BF274 File Offset: 0x004BD474
	public void ReadDialogues(Action callback = null)
	{
		SocialNetworkClass.Class1621 @class = new SocialNetworkClass.Class1621();
		@class.SocialNetworkClass = this;
		@class.callback = callback;
		if (this.List_0 != null && this.List_0.Any<DialogueClass>())
		{
			this.IChatInteractions.ChatReadDialogues(this.List_0.Select(new Func<DialogueClass, string>(SocialNetworkClass.Class1610.class1610_0.method_16)).ToArray<string>(), new Callback(@class.method_0));
			return;
		}
		Action callback2 = @class.callback;
		if (callback2 == null)
		{
			return;
		}
		callback2();
	}

	// Token: 0x0600966B RID: 38507 RVA: 0x001DBDD0 File Offset: 0x001D9FD0
	public void method_9(DialogueClass dialogue)
	{
		if (dialogue.New <= 0 || dialogue.AttachmentsNew == 0)
		{
			return;
		}
		if (dialogue.Type == EMessageType.GlobalChat)
		{
			return;
		}
		if (!this.List_0.Contains(dialogue))
		{
			this.List_0.Add(dialogue);
		}
	}

	// Token: 0x0600966C RID: 38508 RVA: 0x001DBE09 File Offset: 0x001DA009
	public void method_10(DialogueClass dialogue)
	{
		if (dialogue.Type == EMessageType.GlobalChat)
		{
			return;
		}
		if (this.List_0.Contains(dialogue))
		{
			this.List_0.Remove(dialogue);
		}
	}

	// Token: 0x0600966D RID: 38509 RVA: 0x004BF304 File Offset: 0x004BD504
	public void SetSelectedStatus(DialogueClass dialogue, bool isSelected)
	{
		if (isSelected && dialogue != null && !dialogue.Updating && dialogue.Type != EMessageType.GlobalChat && !dialogue.MessagesLoaded)
		{
			this.UpdateDialogMessages(dialogue, 0.0);
			this.method_11(dialogue, true);
			return;
		}
		this.method_11(dialogue, isSelected);
	}

	// Token: 0x0600966E RID: 38510 RVA: 0x004BF354 File Offset: 0x004BD554
	public void method_11(DialogueClass dialogue, bool status)
	{
		if (status)
		{
			this.SetReplyToMessage(null);
			DialogueClass selectedDialogue = this.SelectedDialogue;
			if (selectedDialogue != null)
			{
				selectedDialogue.SelectDialogue(false);
			}
			this.SelectedDialogue = dialogue;
		}
		if (dialogue != null)
		{
			dialogue.SelectDialogue(status);
		}
		if (status)
		{
			OnEventClass<DialogueClass> onDialogueSelectedGlobal = this.OnDialogueSelectedGlobal;
			if (onDialogueSelectedGlobal == null)
			{
				return;
			}
			onDialogueSelectedGlobal.Invoke(dialogue);
		}
	}

	// Token: 0x0600966F RID: 38511 RVA: 0x001DBE31 File Offset: 0x001DA031
	public void UpdateReadMessages()
	{
		if (this.SelectedDialogue != null)
		{
			OnEventClass<DialogueClass> onDialogueSelectedGlobal = this.OnDialogueSelectedGlobal;
			if (onDialogueSelectedGlobal == null)
			{
				return;
			}
			onDialogueSelectedGlobal.Invoke(this.SelectedDialogue);
		}
	}

	// Token: 0x06009670 RID: 38512 RVA: 0x004BF3A4 File Offset: 0x004BD5A4
	public void PinDialog(DialogueClass dialogue)
	{
		SocialNetworkClass.Class1622 @class = new SocialNetworkClass.Class1622();
		@class.dialogue = dialogue;
		@class.dialogue.Pinned = true;
		this.UnpinnedDialogues.Remove(@class.dialogue);
		this.PinnedDialogues.Add(@class.dialogue);
		@class.dialogue.OnDialoguePinStatusChanged.Invoke(true);
		if (@class.dialogue.Type != EMessageType.GlobalChat)
		{
			this.IChatInteractions.PinDialog(@class.dialogue._id, new Callback(@class.method_0));
		}
		Singleton<GUISounds>.Instance.PlayChatSound(ESocialNetworkSoundType.Pinned);
	}

	// Token: 0x06009671 RID: 38513 RVA: 0x004BF43C File Offset: 0x004BD63C
	public void AllAttachmentsFromDialog(string dialogId, Action<ChatMessageClass[]> callback)
	{
		SocialNetworkClass.Class1623 @class = new SocialNetworkClass.Class1623();
		@class.callback = callback;
		@class.SocialNetworkClass = this;
		@class.dialogId = dialogId;
		this.IChatInteractions.AllAttachmentsFromDialog(@class.dialogId, new Callback<GClass1061>(@class.method_0));
	}

	// Token: 0x06009672 RID: 38514 RVA: 0x004BF484 File Offset: 0x004BD684
	public void UnpinDialog(DialogueClass dialogue)
	{
		SocialNetworkClass.Class1624 @class = new SocialNetworkClass.Class1624();
		@class.dialogue = dialogue;
		@class.dialogue.Pinned = false;
		this.PinnedDialogues.Remove(@class.dialogue);
		this.UnpinnedDialogues.Add(@class.dialogue);
		@class.dialogue.OnDialoguePinStatusChanged.Invoke(true);
		if (@class.dialogue.Type != EMessageType.GlobalChat)
		{
			this.IChatInteractions.UnpinDialog(@class.dialogue._id, new Callback(@class.method_0));
		}
		Singleton<GUISounds>.Instance.PlayChatSound(ESocialNetworkSoundType.Unpinned);
	}

	// Token: 0x06009673 RID: 38515 RVA: 0x001DBE51 File Offset: 0x001DA051
	public void SetChatScreenOpenStatus(bool status)
	{
		this.Bool_1 = status;
	}

	// Token: 0x06009674 RID: 38516 RVA: 0x001DBE5A File Offset: 0x001DA05A
	public bool CanReadDialogue(DialogueClass dialogue)
	{
		return dialogue.Type != EMessageType.GlobalChat && (dialogue != this.SelectedDialogue || !this.Bool_1);
	}

	// Token: 0x06009677 RID: 38519 RVA: 0x001DBEC6 File Offset: 0x001DA0C6
	[CompilerGenerated]
	public void method_12()
	{
		if (MonoBehaviourSingleton<PreloaderUI>.Instantiated)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.MenuTaskBar.InitSocial(this);
		}
	}

	// Token: 0x06009678 RID: 38520 RVA: 0x004BF51C File Offset: 0x004BD71C
	[CompilerGenerated]
	public void method_13(Result<GClass1055> arg)
	{
		UpdatableChatMember[] newItems = arg.Value.Friends.Where(new Func<UpdatableChatMember, bool>(SocialNetworkClass.Class1610.class1610_0.method_2)).ToArray<UpdatableChatMember>();
		this.FriendsList.UpdateItems(newItems);
		foreach (string id in arg.Value.InIgnoreList)
		{
			SocialNetworkClass.IgnoringYouList.Add(UpdatableChatMember.FindOrCreate(id, new Func<string, UpdatableChatMember>(SocialNetworkClass.Class1610.class1610_0.method_3)));
		}
		foreach (string key in arg.Value.Ignore.Where(new Func<string, bool>(SocialNetworkClass.Class1610.class1610_0.method_4)))
		{
			SocialNetworkClass.AllMembers[key].SetIgnoreStatus(true);
		}
	}

	// Token: 0x06009679 RID: 38521 RVA: 0x001DBEDF File Offset: 0x001DA0DF
	[CompilerGenerated]
	public void method_14(Result<GClass1056[]> result)
	{
		this.InputFriendsInvitations.UpdateItems(result.Value.Select(new Func<GClass1056, GClass1070>(SocialNetworkClass.Class1610.class1610_0.method_5)).ToArray<GClass1070>());
	}

	// Token: 0x0600967A RID: 38522 RVA: 0x001DBF1C File Offset: 0x001DA11C
	[CompilerGenerated]
	public void method_15(Result<GClass1056[]> result)
	{
		this.OutputFriendsInvitations.UpdateItems(result.Value.Select(new Func<GClass1056, GClass1070>(SocialNetworkClass.Class1610.class1610_0.method_6)).ToArray<GClass1070>());
	}

	// Token: 0x04007BDF RID: 31711
	public const int MAXIMUM_MESSAGES_RECEIVE_COUNT = 30;

	// Token: 0x04007BE0 RID: 31712
	[NonSerialized]
	public const int Int_0 = 30;

	// Token: 0x04007BE1 RID: 31713
	[NonSerialized]
	public const int Int_1 = 500;

	// Token: 0x04007BE2 RID: 31714
	[NonSerialized]
	public const int Int_2 = 100;

	// Token: 0x04007BE3 RID: 31715
	[NonSerialized]
	public const string String_0 = "59e7125688a45068a6249071";

	// Token: 0x04007BE4 RID: 31716
	[NonSerialized]
	public const string String_1 = "NetworkError/TooManyFriendRequestsHeader";

	// Token: 0x04007BE5 RID: 31717
	[NonSerialized]
	public const string String_2 = "NetworkError/TooManyFriendRequestsMessage";

	// Token: 0x04007BE6 RID: 31718
	[CompilerGenerated]
	[NonSerialized]
	public GClass1630<DialogueClass> Gclass1630_0;

	// Token: 0x04007BE7 RID: 31719
	[CompilerGenerated]
	[NonSerialized]
	public GClass1630<DialogueClass> Gclass1630_1;

	// Token: 0x04007BE8 RID: 31720
	[CompilerGenerated]
	[NonSerialized]
	public List<DialogueClass> List_0_1;

	// Token: 0x04007BE9 RID: 31721
	[CompilerGenerated]
	[NonSerialized]
	public ChatMessageClass ChatMessageClass;

	// Token: 0x04007BEA RID: 31722
	[CompilerGenerated]
	[NonSerialized]
	public DialogueClass DialogueClass;

	// Token: 0x04007BEB RID: 31723
	[CompilerGenerated]
	[NonSerialized]
	public UpdatableChatMember UpdatableChatMember_0;

	// Token: 0x04007BEC RID: 31724
	[CompilerGenerated]
	[NonSerialized]
	public UpdatableChatMember UpdatableChatMember_1;

	// Token: 0x04007BED RID: 31725
	[CompilerGenerated]
	[NonSerialized]
	public GDelegate33 Gdelegate33_0;

	// Token: 0x04007BEE RID: 31726
	[CompilerGenerated]
	[NonSerialized]
	public GClass1630<UpdatableChatMember> Gclass1630_2;

	// Token: 0x04007BEF RID: 31727
	[CompilerGenerated]
	[NonSerialized]
	public GClass1630<UpdatableChatMember> Gclass1630_3;

	// Token: 0x04007BF0 RID: 31728
	[CompilerGenerated]
	[NonSerialized]
	public static GClass1630<UpdatableChatMember> Gclass1630_4;

	// Token: 0x04007BF1 RID: 31729
	[CompilerGenerated]
	[NonSerialized]
	public GClass1630<GClass1070> Gclass1630_5;

	// Token: 0x04007BF2 RID: 31730
	[CompilerGenerated]
	[NonSerialized]
	public GClass1630<GClass1070> Gclass1630_6;

	// Token: 0x04007BF3 RID: 31731
	public static bool MuteChatSounds;

	// Token: 0x04007BF4 RID: 31732
	public static readonly Dictionary<string, UpdatableChatMember> AllMembers = new Dictionary<string, UpdatableChatMember>();

	// Token: 0x04007BF5 RID: 31733
	public static readonly Dictionary<string, ChatMessageClass> AllMessages = new Dictionary<string, ChatMessageClass>();

	// Token: 0x04007BF6 RID: 31734
	[NonSerialized]
	public readonly OnEventClass<KeyValuePair<DialogueClass, ChatMessageClass>> OnLastMessageUpdatedGlobal = new OnEventClass<KeyValuePair<DialogueClass, ChatMessageClass>>();

	// Token: 0x04007BF7 RID: 31735
	[NonSerialized]
	public readonly OnEventClass<DialogueClass> OnDialogueSelectedGlobal = new OnEventClass<DialogueClass>();

	// Token: 0x04007BF8 RID: 31736
	[NonSerialized]
	public List<GClass1070> List_1 = new List<GClass1070>();

	// Token: 0x04007BF9 RID: 31737
	[NonSerialized]
	public IChatInteractions IChatInteractions;

	// Token: 0x04007BFA RID: 31738
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x04007BFB RID: 31739
	[NonSerialized]
	public string String_3;

	// Token: 0x04007BFC RID: 31740
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04007BFD RID: 31741
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04007BFE RID: 31742
	[NonSerialized]
	public Dictionary<string, DateTime> Dictionary_0 = new Dictionary<string, DateTime>();

	// Token: 0x04007BFF RID: 31743
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04007C00 RID: 31744
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x02002BB5 RID: 11189
	[CompilerGenerated]
	[Serializable]
	public class Class1610
	{
		// Token: 0x06012E52 RID: 77394 RVA: 0x002455D3 File Offset: 0x002437D3
		public UpdatableChatMember method_0(string id)
		{
			return new UpdatableChatMember(id);
		}

		// Token: 0x06012E53 RID: 77395 RVA: 0x002455DB File Offset: 0x002437DB
		public UpdatableChatMember method_1(string id)
		{
			return new UpdatableChatMember(id);
		}

		// Token: 0x06012E54 RID: 77396 RVA: 0x002455E3 File Offset: 0x002437E3
		public bool method_2(UpdatableChatMember x)
		{
			return x != null;
		}

		// Token: 0x06012E55 RID: 77397 RVA: 0x002455E9 File Offset: 0x002437E9
		public UpdatableChatMember method_3(string id)
		{
			return new UpdatableChatMember(id);
		}

		// Token: 0x06012E56 RID: 77398 RVA: 0x002455F1 File Offset: 0x002437F1
		public bool method_4(string item)
		{
			return SocialNetworkClass.AllMembers.ContainsKey(item);
		}

		// Token: 0x06012E57 RID: 77399 RVA: 0x002455FE File Offset: 0x002437FE
		public GClass1070 method_5(GClass1056 x)
		{
			return new GClass1070(x, true);
		}

		// Token: 0x06012E58 RID: 77400 RVA: 0x00245607 File Offset: 0x00243807
		public GClass1070 method_6(GClass1056 x)
		{
			return new GClass1070(x, false);
		}

		// Token: 0x06012E59 RID: 77401 RVA: 0x00245610 File Offset: 0x00243810
		public bool method_7(GClass1059 x)
		{
			return x.pinned;
		}

		// Token: 0x06012E5A RID: 77402 RVA: 0x00245618 File Offset: 0x00243818
		public void method_8(Result<string> res)
		{
		}

		// Token: 0x06012E5B RID: 77403 RVA: 0x0024561A File Offset: 0x0024381A
		public UpdatableChatMember method_9(GClass1070 invitation)
		{
			return invitation.Profile;
		}

		// Token: 0x06012E5C RID: 77404 RVA: 0x00245622 File Offset: 0x00243822
		public void method_10(Result<DateTime> result)
		{
		}

		// Token: 0x06012E5D RID: 77405 RVA: 0x00245624 File Offset: 0x00243824
		public void method_11(IResult result)
		{
		}

		// Token: 0x06012E5E RID: 77406 RVA: 0x00245626 File Offset: 0x00243826
		public bool method_12(DialogueClass x)
		{
			return x.Type == EMessageType.GlobalChat;
		}

		// Token: 0x06012E5F RID: 77407 RVA: 0x00245632 File Offset: 0x00243832
		public bool method_13(DialogueClass x)
		{
			return x.Type == EMessageType.GlobalChat;
		}

		// Token: 0x06012E60 RID: 77408 RVA: 0x0024563E File Offset: 0x0024383E
		public string method_14(UpdatableChatMember x)
		{
			return x.Id;
		}

		// Token: 0x06012E61 RID: 77409 RVA: 0x00245646 File Offset: 0x00243846
		public UpdatableChatMember method_15(ChatMessageClass x)
		{
			return x.Member;
		}

		// Token: 0x06012E62 RID: 77410 RVA: 0x0024564E File Offset: 0x0024384E
		public string method_16(DialogueClass x)
		{
			return x._id;
		}

		// Token: 0x0400F71E RID: 63262
		public static readonly SocialNetworkClass.Class1610 class1610_0 = new SocialNetworkClass.Class1610();

		// Token: 0x0400F71F RID: 63263
		public static Func<string, UpdatableChatMember> func_0;

		// Token: 0x0400F720 RID: 63264
		public static Func<string, UpdatableChatMember> func_1;

		// Token: 0x0400F721 RID: 63265
		public static Func<UpdatableChatMember, bool> func_2;

		// Token: 0x0400F722 RID: 63266
		public static Func<string, UpdatableChatMember> func_3;

		// Token: 0x0400F723 RID: 63267
		public static Func<string, bool> func_4;

		// Token: 0x0400F724 RID: 63268
		public static Func<GClass1056, GClass1070> func_5;

		// Token: 0x0400F725 RID: 63269
		public static Func<GClass1056, GClass1070> func_6;

		// Token: 0x0400F726 RID: 63270
		public static Func<GClass1059, bool> func_7;

		// Token: 0x0400F727 RID: 63271
		public static Callback<string> callback_0;

		// Token: 0x0400F728 RID: 63272
		public static Func<GClass1070, UpdatableChatMember> func_8;

		// Token: 0x0400F729 RID: 63273
		public static Callback<DateTime> callback_1;

		// Token: 0x0400F72A RID: 63274
		public static Callback callback_2;

		// Token: 0x0400F72B RID: 63275
		public static Func<DialogueClass, bool> func_9;

		// Token: 0x0400F72C RID: 63276
		public static Func<DialogueClass, bool> func_10;

		// Token: 0x0400F72D RID: 63277
		public static Func<UpdatableChatMember, string> func_11;

		// Token: 0x0400F72E RID: 63278
		public static Func<ChatMessageClass, UpdatableChatMember> func_12;

		// Token: 0x0400F72F RID: 63279
		public static Func<DialogueClass, string> func_13;
	}

	// Token: 0x02002BB6 RID: 11190
	[CompilerGenerated]
	public class Class1611
	{
		// Token: 0x06012E64 RID: 77412 RVA: 0x0024565E File Offset: 0x0024385E
		public bool method_0(GClass1070 x)
		{
			return x.To == this.member;
		}

		// Token: 0x06012E65 RID: 77413 RVA: 0x0024566E File Offset: 0x0024386E
		public bool method_1(GClass1070 x)
		{
			return x.From == this.member;
		}

		// Token: 0x06012E66 RID: 77414 RVA: 0x006A60D0 File Offset: 0x006A42D0
		public void method_2(Result<GClass3934> result)
		{
			this.SocialNetworkClass.Bool_0 = false;
			if (result.Failed)
			{
				return;
			}
			GClass3934 value = result.Value;
			this.SocialNetworkClass.Dictionary_0[this.member.Id] = DateTime.Now.AddSeconds((double)value.RetryAfter);
			EBackendErrorCode error = result.Value.Error;
			if (error != EBackendErrorCode.None)
			{
				if (error == EBackendErrorCode.TooManyFriendRequests)
				{
					this.SocialNetworkClass.method_5(value.RetryAfter);
				}
			}
			else
			{
				GClass1070 newItem = new GClass1070
				{
					_id = value.RequestId,
					Date = EFTDateTimeClass.NowUnix,
					From = this.SocialNetworkClass.PlayerMember,
					To = this.member,
					InputInvitation = false,
					Profile = this.member
				};
				this.SocialNetworkClass.OutputFriendsInvitations.Add(newItem);
			}
			this.callback.Invoke(result);
		}

		// Token: 0x0400F730 RID: 63280
		public UpdatableChatMember member;

		// Token: 0x0400F731 RID: 63281
		public SocialNetworkClass SocialNetworkClass;

		// Token: 0x0400F732 RID: 63282
		public Callback callback;
	}

	// Token: 0x02002BB7 RID: 11191
	[CompilerGenerated]
	public class Class1612
	{
		// Token: 0x06012E68 RID: 77416 RVA: 0x00245686 File Offset: 0x00243886
		public bool method_0(GClass1070 x)
		{
			return x.To.Id == this.member.Id;
		}

		// Token: 0x0400F733 RID: 63283
		public UpdatableChatMember member;
	}

	// Token: 0x02002BB8 RID: 11192
	[CompilerGenerated]
	public class Class1613
	{
		// Token: 0x06012E6A RID: 77418 RVA: 0x002456AB File Offset: 0x002438AB
		public bool method_0(GClass1070 x)
		{
			return x.Compare(this.invitation);
		}

		// Token: 0x06012E6B RID: 77419 RVA: 0x006A61C0 File Offset: 0x006A43C0
		public void method_1(IResult result)
		{
			this.SocialNetworkClass.FriendsList.Add(this.request.Profile);
			this.SocialNetworkClass.List_1.Remove(this.request);
			Singleton<GUISounds>.Instance.PlayChatSound(ESocialNetworkSoundType.AcceptedRequest);
			Action<GClass1070> action = this.callback;
			if (action == null)
			{
				return;
			}
			action(this.invitation);
		}

		// Token: 0x0400F734 RID: 63284
		public GClass1070 invitation;

		// Token: 0x0400F735 RID: 63285
		public SocialNetworkClass SocialNetworkClass;

		// Token: 0x0400F736 RID: 63286
		public GClass1070 request;

		// Token: 0x0400F737 RID: 63287
		public Action<GClass1070> callback;
	}

	// Token: 0x02002BB9 RID: 11193
	[CompilerGenerated]
	public class Class1614
	{
		// Token: 0x06012E6D RID: 77421 RVA: 0x002456C1 File Offset: 0x002438C1
		public bool method_0(GClass1070 x)
		{
			return x == this.invitation;
		}

		// Token: 0x0400F738 RID: 63288
		public GClass1070 invitation;
	}

	// Token: 0x02002BBA RID: 11194
	[CompilerGenerated]
	public class Class1615
	{
		// Token: 0x06012E6F RID: 77423 RVA: 0x002456D4 File Offset: 0x002438D4
		public bool method_0(DialogueClass x)
		{
			return x == this.dialogue;
		}

		// Token: 0x0400F739 RID: 63289
		public DialogueClass dialogue;
	}

	// Token: 0x02002BBB RID: 11195
	[CompilerGenerated]
	public class Class1616
	{
		// Token: 0x06012E71 RID: 77425 RVA: 0x002456E7 File Offset: 0x002438E7
		public void method_0(Result<ChatServerClass[]> result)
		{
			if (result.Succeed)
			{
				this.callback(result.Value);
			}
		}

		// Token: 0x0400F73A RID: 63290
		public Action<ChatServerClass[]> callback;
	}

	// Token: 0x02002BBC RID: 11196
	[CompilerGenerated]
	public class Class1617
	{
		// Token: 0x06012E73 RID: 77427 RVA: 0x0024570C File Offset: 0x0024390C
		public void method_0(Result<UpdatableChatMember[]> result)
		{
			this.SocialNetworkClass.SearchedFriendsList.Clear();
			this.SocialNetworkClass.SearchedFriendsList.UpdateItems(result.Value);
			this.callback();
		}

		// Token: 0x0400F73B RID: 63291
		public SocialNetworkClass SocialNetworkClass;

		// Token: 0x0400F73C RID: 63292
		public Action callback;
	}

	// Token: 0x02002BBD RID: 11197
	[CompilerGenerated]
	public class Class1618
	{
		// Token: 0x06012E75 RID: 77429 RVA: 0x00245748 File Offset: 0x00243948
		public bool method_0(GClass1070 item)
		{
			return item.From == this.member;
		}

		// Token: 0x06012E76 RID: 77430 RVA: 0x00245758 File Offset: 0x00243958
		public bool method_1(GClass1070 item)
		{
			return item.To == this.member;
		}

		// Token: 0x0400F73D RID: 63293
		public UpdatableChatMember member;

		// Token: 0x0400F73E RID: 63294
		public Func<GClass1070, bool> func_0;
	}

	// Token: 0x02002BBE RID: 11198
	[CompilerGenerated]
	public class Class1619
	{
		// Token: 0x06012E78 RID: 77432 RVA: 0x006A6220 File Offset: 0x006A4420
		public void method_0(Result<GClass1059> arg)
		{
			this.dialogue = this.SocialNetworkClass.CreateDialogue(arg.Value, false);
			if (this.dialogue == null)
			{
				return;
			}
			if (!string.IsNullOrEmpty(this.message._id))
			{
				GClass1630<ChatMessageClass> chatMessages = this.dialogue.ChatMessages;
				List<ChatMessageClass> newItems;
				if (!this.dialogue.ChatMessages.Any<ChatMessageClass>())
				{
					(newItems = new List<ChatMessageClass>()).Add(this.message);
				}
				else
				{
					newItems = this.dialogue.ChatMessages.Concat(new ChatMessageClass[]
					{
						this.message
					}).ToList<ChatMessageClass>();
				}
				chatMessages.UpdateItems(newItems);
			}
			if (this.SocialNetworkClass.SelectedDialogue == null)
			{
				this.SocialNetworkClass.method_11(this.dialogue, true);
			}
			this.SocialNetworkClass.OnLastMessageUpdatedGlobal.Invoke(new KeyValuePair<DialogueClass, ChatMessageClass>(this.dialogue, this.message));
		}

		// Token: 0x0400F73F RID: 63295
		public DialogueClass dialogue;

		// Token: 0x0400F740 RID: 63296
		public SocialNetworkClass SocialNetworkClass;

		// Token: 0x0400F741 RID: 63297
		public ChatMessageClass message;
	}

	// Token: 0x02002BBF RID: 11199
	[CompilerGenerated]
	public class Class1620
	{
		// Token: 0x06012E7A RID: 77434 RVA: 0x00245778 File Offset: 0x00243978
		public bool method_0(UpdatableChatMember y)
		{
			return y == this.messageToDelete.Member;
		}

		// Token: 0x0400F742 RID: 63298
		public ChatMessageClass messageToDelete;
	}

	// Token: 0x02002BC0 RID: 11200
	[CompilerGenerated]
	public class Class1621
	{
		// Token: 0x06012E7C RID: 77436 RVA: 0x00245790 File Offset: 0x00243990
		public void method_0(IResult result)
		{
			this.SocialNetworkClass.List_0.Clear();
			Action action = this.callback;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400F743 RID: 63299
		public SocialNetworkClass SocialNetworkClass;

		// Token: 0x0400F744 RID: 63300
		public Action callback;
	}

	// Token: 0x02002BC1 RID: 11201
	[CompilerGenerated]
	public class Class1622
	{
		// Token: 0x06012E7E RID: 77438 RVA: 0x002457BA File Offset: 0x002439BA
		public void method_0(IResult result)
		{
			Debug.Log("Room pinned: " + this.dialogue._id);
		}

		// Token: 0x0400F745 RID: 63301
		public DialogueClass dialogue;
	}

	// Token: 0x02002BC2 RID: 11202
	[CompilerGenerated]
	public class Class1623
	{
		// Token: 0x06012E80 RID: 77440 RVA: 0x006A62FC File Offset: 0x006A44FC
		public void method_0(Result<GClass1061> result)
		{
			if (!result.Succeed)
			{
				this.callback(null);
				return;
			}
			ChatMessageClass[] messages = result.Value.messages;
			DialogueClass dialogueClass;
			if (this.SocialNetworkClass.TryGetDialog(this.dialogId, out dialogueClass))
			{
				dialogueClass.HasMessagesWithRewards = result.Value.hasMessagesWithRewards;
			}
			if (messages == null || !messages.Any<ChatMessageClass>())
			{
				this.callback(null);
				return;
			}
			this.callback(messages);
		}

		// Token: 0x0400F746 RID: 63302
		public Action<ChatMessageClass[]> callback;

		// Token: 0x0400F747 RID: 63303
		public SocialNetworkClass SocialNetworkClass;

		// Token: 0x0400F748 RID: 63304
		public string dialogId;
	}

	// Token: 0x02002BC3 RID: 11203
	[CompilerGenerated]
	public class Class1624
	{
		// Token: 0x06012E82 RID: 77442 RVA: 0x002457E6 File Offset: 0x002439E6
		public void method_0(IResult result)
		{
			Debug.Log("Room unpinned: " + this.dialogue._id);
		}

		// Token: 0x0400F749 RID: 63305
		public DialogueClass dialogue;
	}

	// Token: 0x02002BC4 RID: 11204
	[CompilerGenerated]
	public class Class1625
	{
		// Token: 0x06012E84 RID: 77444 RVA: 0x0024580A File Offset: 0x00243A0A
		public bool method_0(GClass1070 x)
		{
			return x.To == this.<friendsAccept>5__2.Profile;
		}

		// Token: 0x06012E85 RID: 77445 RVA: 0x0024581F File Offset: 0x00243A1F
		public bool method_1(GClass1070 x)
		{
			return x.To == this.<friendsDecline>5__3.Profile;
		}

		// Token: 0x06012E86 RID: 77446 RVA: 0x00245834 File Offset: 0x00243A34
		public bool method_2(DialogueClass x)
		{
			return x._id == this.<kickedFromGroup>5__4.GroupId;
		}

		// Token: 0x0400F74A RID: 63306
		public GClass2519 <friendsAccept>5__2;

		// Token: 0x0400F74B RID: 63307
		public GClass2523 <friendsDecline>5__3;

		// Token: 0x0400F74C RID: 63308
		public GClass2520 <kickedFromGroup>5__4;
	}

	// Token: 0x02002BC5 RID: 11205
	[CompilerGenerated]
	public class Class1626
	{
		// Token: 0x06012E88 RID: 77448 RVA: 0x00245854 File Offset: 0x00243A54
		public bool method_0(GClass1070 x)
		{
			return x.Profile.Id == this.friendRequestCanceled.Profile.Id;
		}

		// Token: 0x0400F74D RID: 63309
		public GClass2518 friendRequestCanceled;
	}

	// Token: 0x02002BC6 RID: 11206
	[CompilerGenerated]
	public class Class1627
	{
		// Token: 0x06012E8A RID: 77450 RVA: 0x0024587E File Offset: 0x00243A7E
		public bool method_0(DialogueClass x)
		{
			return x._id == this.chatRoomId;
		}

		// Token: 0x0400F74E RID: 63310
		public string chatRoomId;
	}

	// Token: 0x02002BC7 RID: 11207
	[CompilerGenerated]
	public class Class1628
	{
		// Token: 0x06012E8C RID: 77452 RVA: 0x006A6380 File Offset: 0x006A4580
		public void method_0(Result<GClass1059[]> result)
		{
			try
			{
				object obj;
				if (!result.Succeed)
				{
					obj = 0;
				}
				else
				{
					GClass1059[] value = result.Value;
					obj = ((value != null) ? value.Length : 0);
				}
				object obj2 = obj;
				if (obj2 < 30)
				{
					this.SocialNetworkClass.FullyRead = true;
				}
				if (obj2 > 0)
				{
					GClass1059[] array = result.Value.OrderBy(new Func<GClass1059, bool>(SocialNetworkClass.Class1610.class1610_0.method_7)).ToArray<GClass1059>();
					for (int i = 0; i < array.Length; i++)
					{
						this.SocialNetworkClass.CreateDialogue(array[i], i == 0);
					}
					Action action = this.callback;
					if (action != null)
					{
						action();
					}
					return;
				}
				Action action2 = this.callback;
				if (action2 != null)
				{
					action2();
				}
			}
			catch (Exception ex)
			{
				string str = "Critical error receiving dialog list: ";
				Exception ex2 = ex;
				Debug.LogError(str + ((ex2 != null) ? ex2.ToString() : null));
				Action action3 = this.callback;
				if (action3 != null)
				{
					action3();
				}
			}
			this.SocialNetworkClass.MessageListUpdating = false;
		}

		// Token: 0x0400F74F RID: 63311
		public SocialNetworkClass SocialNetworkClass;

		// Token: 0x0400F750 RID: 63312
		public Action callback;
	}

	// Token: 0x02002BC8 RID: 11208
	[CompilerGenerated]
	public class Class1629
	{
		// Token: 0x06012E8E RID: 77454 RVA: 0x006A6484 File Offset: 0x006A4684
		public void method_0(Result<string> result)
		{
			if (string.IsNullOrEmpty(result.Error))
			{
				if (string.IsNullOrEmpty(this.message._id))
				{
					this.message._id = result.Value;
				}
				this.callback();
				return;
			}
			NotificationManagerClass.DisplayWarningNotification(result.Error, ENotificationDurationType.Default);
		}

		// Token: 0x0400F751 RID: 63313
		public ChatMessageClass message;

		// Token: 0x0400F752 RID: 63314
		public Action callback;
	}
}
