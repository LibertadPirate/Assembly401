using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Chat;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02002059 RID: 8281
public class GClass3785 : ItemInfoInteractionsAbstractClass<EFriendInteractionButton>
{
	// Token: 0x17002A99 RID: 10905
	// (get) Token: 0x0601019A RID: 65946 RVA: 0x00226E58 File Offset: 0x00225058
	public override bool HasIcons
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0601019B RID: 65947 RVA: 0x0061375C File Offset: 0x0061195C
	public GClass3785(SocialNetworkClass social, [CanBeNull] BanTimeWindow banTimeWindow, UpdatableChatMember member, GClass1070 invitation) : base(null)
	{
		this.SocialNetworkClass = social;
		this.UpdatableChatMember_0 = member;
		this.UpdatableChatMember_1 = social.PlayerMember;
		this.Gclass1070_0 = invitation;
		this.BanTimeWindow_0 = banTimeWindow;
		this.Bool_0 = this.SocialNetworkClass.InputFriendsInvitations.Select(new Func<GClass1070, UpdatableChatMember>(GClass3785.Class3390.class3390_0.method_0)).Contains(this.UpdatableChatMember_0);
		this.Bool_1 = this.SocialNetworkClass.OutputFriendsInvitations.Select(new Func<GClass1070, UpdatableChatMember>(GClass3785.Class3390.class3390_0.method_1)).Contains(this.UpdatableChatMember_0);
	}

	// Token: 0x0601019C RID: 65948 RVA: 0x0061381C File Offset: 0x00611A1C
	public override void ExecuteInteractionInternal(EFriendInteractionButton interaction)
	{
		switch (interaction)
		{
		case EFriendInteractionButton.StartDialogue:
			this.method_6();
			return;
		case EFriendInteractionButton.SendFriendsRequest:
			this.method_7();
			return;
		case EFriendInteractionButton.CancelFriendRequest:
			this.method_8();
			return;
		case EFriendInteractionButton.DeleteFromFriendsList:
			this.method_11();
			return;
		case EFriendInteractionButton.AcceptFriendsRequest:
			this.method_9();
			return;
		case EFriendInteractionButton.DeclineFriendsRequest:
			this.method_10();
			return;
		case EFriendInteractionButton.Mute:
			this.method_12();
			return;
		case EFriendInteractionButton.Unmute:
			this.method_13();
			return;
		case EFriendInteractionButton.KickPlayer:
			this.method_14();
			return;
		case EFriendInteractionButton.WatchProfile:
			this.method_15();
			return;
		case EFriendInteractionButton.InviteToGroupDialogue:
			this.method_16();
			return;
		case EFriendInteractionButton.TransferLeadership:
			this.method_20();
			return;
		case EFriendInteractionButton.Ban:
			this.method_17();
			return;
		case EFriendInteractionButton.Unban:
			this.method_18();
			return;
		case EFriendInteractionButton.ReportNickname:
			this.method_21();
			return;
		default:
			throw new InvalidEnumArgumentException(interaction.ToString());
		}
	}

	// Token: 0x0601019D RID: 65949 RVA: 0x006138E8 File Offset: 0x00611AE8
	public void method_6()
	{
		DialogueClass dialogueClass;
		if (!this.SocialNetworkClass.TryGetDialog(this.UpdatableChatMember_0.Id, out dialogueClass))
		{
			dialogueClass = new DialogueClass(new GClass1059
			{
				Id = this.UpdatableChatMember_0.Id,
				message = new ChatMessageClass
				{
					LocalDateTime = EFTDateTimeClass.Now,
					UtcDateTime = EFTDateTimeClass.UtcNow,
					Text = "",
					Type = EMessageType.UserMessage,
					_id = this.UpdatableChatMember_1.Id
				},
				Name = this.UpdatableChatMember_0.LocalizedNickname,
				@new = 0,
				attachmentsNew = 0,
				pinned = false,
				type = 1,
				Users = new UpdatableChatMember[]
				{
					this.UpdatableChatMember_0,
					this.UpdatableChatMember_1
				}
			}, this.UpdatableChatMember_1, null);
			this.SocialNetworkClass.UnpinnedDialogues.Add(dialogueClass);
		}
		this.SocialNetworkClass.SetSelectedStatus(dialogueClass, true);
		CurrentScreenSingletonClass.Instance.OpenChatScreen();
	}

	// Token: 0x0601019E RID: 65950 RVA: 0x006139F0 File Offset: 0x00611BF0
	public void method_7()
	{
		if (!this.Bool_0 && !this.Bool_1)
		{
			this.SocialNetworkClass.SendFriendRequest(this.UpdatableChatMember_0, new Callback(this.method_22));
			return;
		}
		NotificationManagerClass.DisplayMessageNotification("Friends invite is already sent".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null);
	}

	// Token: 0x0601019F RID: 65951 RVA: 0x00226E5B File Offset: 0x0022505B
	public void method_8()
	{
		this.SocialNetworkClass.CancelFriendRequest(this.UpdatableChatMember_0).HandleExceptions();
	}

	// Token: 0x060101A0 RID: 65952 RVA: 0x00226E73 File Offset: 0x00225073
	public void method_9()
	{
		if (this.Gclass1070_0 == null)
		{
			Debug.LogError("Invitation ID is empty!");
			return;
		}
		this.SocialNetworkClass.AcceptFriendRequest(this.Gclass1070_0, new Action<GClass1070>(this.method_23));
	}

	// Token: 0x060101A1 RID: 65953 RVA: 0x00226EA5 File Offset: 0x002250A5
	public void method_10()
	{
		if (this.Gclass1070_0 == null)
		{
			Debug.LogError("Invitation ID is empty!");
			return;
		}
		this.SocialNetworkClass.DeclineFriendRequest(this.Gclass1070_0, new Callback(this.method_24));
	}

	// Token: 0x060101A2 RID: 65954 RVA: 0x00226ED7 File Offset: 0x002250D7
	public void method_11()
	{
		this.SocialNetworkClass.RemoveFromFriendsList(this.UpdatableChatMember_0, new Callback(this.method_25));
	}

	// Token: 0x060101A3 RID: 65955 RVA: 0x00226EF6 File Offset: 0x002250F6
	public void method_12()
	{
		this.SocialNetworkClass.MutePlayer(this.UpdatableChatMember_0, new Callback(GClass3785.Class3390.class3390_0.method_2));
	}

	// Token: 0x060101A4 RID: 65956 RVA: 0x00226F28 File Offset: 0x00225128
	public void method_13()
	{
		this.SocialNetworkClass.UnmutePlayer(this.UpdatableChatMember_0, new Callback(GClass3785.Class3390.class3390_0.method_3));
	}

	// Token: 0x060101A5 RID: 65957 RVA: 0x00226F5A File Offset: 0x0022515A
	public void method_14()
	{
		this.SocialNetworkClass.RemoveMemberFromDialogue(this.SocialNetworkClass.SelectedDialogue, this.UpdatableChatMember_0, new Callback(this.method_26));
	}

	// Token: 0x060101A6 RID: 65958 RVA: 0x00226F84 File Offset: 0x00225184
	public void method_15()
	{
		ItemUiContext.Instance.ShowPlayerProfileScreen(this.UpdatableChatMember_0.AccountId, EItemViewType.OtherPlayerProfile).HandleExceptions();
	}

	// Token: 0x060101A7 RID: 65959 RVA: 0x00226FA2 File Offset: 0x002251A2
	public void method_16()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060101A8 RID: 65960 RVA: 0x00226FA9 File Offset: 0x002251A9
	public void method_17()
	{
		this.method_19(new Action<int>(this.method_27));
	}

	// Token: 0x060101A9 RID: 65961 RVA: 0x00226FBD File Offset: 0x002251BD
	public void method_18()
	{
		this.SocialNetworkClass.UnbanPlayer(this.UpdatableChatMember_0);
	}

	// Token: 0x060101AA RID: 65962 RVA: 0x00613A48 File Offset: 0x00611C48
	public void method_19(Action<int> acceptAction)
	{
		if (this.BanTimeWindow_0 == null)
		{
			return;
		}
		if (this.BanTimeWindow_0.isActiveAndEnabled)
		{
			this.BanTimeWindow_0.Decline();
		}
		this.BanTimeWindow_0.Show(GClass3785.BanTimeNotches.Keys.ToArray<string>(), acceptAction);
	}

	// Token: 0x060101AB RID: 65963 RVA: 0x00226FD0 File Offset: 0x002251D0
	public void method_20()
	{
		this.SocialNetworkClass.TransferLeadership(this.SocialNetworkClass.SelectedDialogue, this.UpdatableChatMember_0, new Callback(this.method_28));
	}

	// Token: 0x060101AC RID: 65964 RVA: 0x00226FFA File Offset: 0x002251FA
	public void method_21()
	{
		this.SocialNetworkClass.ReportNickname(this.UpdatableChatMember_0.Id, new Callback(GClass3785.smethod_0));
	}

	// Token: 0x060101AD RID: 65965 RVA: 0x00613A98 File Offset: 0x00611C98
	public override bool IsActive(EFriendInteractionButton button)
	{
		bool flag = this.UpdatableChatMember_1.Id == this.UpdatableChatMember_0.Id;
		bool flag2 = this.SocialNetworkClass.FriendsList.Contains(this.UpdatableChatMember_0);
		bool flag3 = this.SocialNetworkClass.SelectedDialogue != null && this.SocialNetworkClass.SelectedDialogue.Owner == this.UpdatableChatMember_1.Id;
		DialogueClass selectedDialogue = this.SocialNetworkClass.SelectedDialogue;
		bool flag4 = selectedDialogue != null && selectedDialogue.ActiveUsers.Contains(this.UpdatableChatMember_0);
		bool flag5 = this.SocialNetworkClass.SelectedDialogue != null && this.SocialNetworkClass.SelectedDialogue.Type == EMessageType.GlobalChat && (this.UpdatableChatMember_1.Info.MemberCategory.Is(EMemberCategory.Developer) || this.UpdatableChatMember_1.Info.MemberCategory.Is(EMemberCategory.ChatModerator) || this.UpdatableChatMember_1.Info.MemberCategory.Is(EMemberCategory.ChatModeratorWithPermanentBan)) && this.BanTimeWindow_0 != null;
		switch (button)
		{
		case EFriendInteractionButton.StartDialogue:
			return !flag && flag2;
		case EFriendInteractionButton.SendFriendsRequest:
			return !flag && !flag2 && !this.Bool_0;
		case EFriendInteractionButton.CancelFriendRequest:
			return !flag && !flag2 && this.Bool_1;
		case EFriendInteractionButton.DeleteFromFriendsList:
			return !flag && flag2;
		case EFriendInteractionButton.AcceptFriendsRequest:
		case EFriendInteractionButton.DeclineFriendsRequest:
			return !flag && this.Bool_0;
		case EFriendInteractionButton.Mute:
			return !flag && flag2 && !this.UpdatableChatMember_0.Info.Ignored;
		case EFriendInteractionButton.Unmute:
			return !flag && flag2 && this.UpdatableChatMember_0.Info.Ignored;
		case EFriendInteractionButton.KickPlayer:
			return !flag && flag3 && this.SocialNetworkClass.SelectedDialogue.ActiveUsers.Contains(this.UpdatableChatMember_0);
		case EFriendInteractionButton.WatchProfile:
			if (this.UpdatableChatMember_0 != null)
			{
				DialogueClass selectedDialogue2 = this.SocialNetworkClass.SelectedDialogue;
				if (selectedDialogue2 == null || selectedDialogue2.Type != EMessageType.SystemMessage || !flag4)
				{
					return !this.UpdatableChatMember_0.Info.IsTrader;
				}
			}
			return false;
		case EFriendInteractionButton.InviteToGroupDialogue:
			return false;
		case EFriendInteractionButton.TransferLeadership:
			return !flag && flag3 && flag4;
		case EFriendInteractionButton.Ban:
			return flag5 && !flag && !this.UpdatableChatMember_0.Info.Banned;
		case EFriendInteractionButton.Unban:
			return flag5 && !flag && this.UpdatableChatMember_0.Info.Banned;
		case EFriendInteractionButton.ReportNickname:
			return !flag && !this.SocialNetworkClass.PlayerAlreadyReported(this.UpdatableChatMember_0.AccountId, EReportType.OffensiveNickname);
		default:
			throw new ArgumentOutOfRangeException("button", button, null);
		}
	}

	// Token: 0x060101AE RID: 65966 RVA: 0x0022701E File Offset: 0x0022521E
	public override IResult IsInteractive(EFriendInteractionButton button)
	{
		return SuccessfulResult.New;
	}

	// Token: 0x060101AF RID: 65967 RVA: 0x00227025 File Offset: 0x00225225
	public static void smethod_0(IResult result)
	{
		if (result.Failed)
		{
			NotificationManagerClass.DisplayWarningNotification(result.Error.Localized(null), ENotificationDurationType.Default);
		}
	}

	// Token: 0x060101B1 RID: 65969 RVA: 0x00613DF0 File Offset: 0x00611FF0
	[CompilerGenerated]
	public void method_22(IResult result)
	{
		NotificationManagerClass.DisplayMessageNotification((this.UpdatableChatMember_0.Info != null) ? string.Format("Friend invite to {0} was sent successfully".Localized(null), this.UpdatableChatMember_0.LocalizedNickname) : "Friend invite was sent successfully".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null);
	}

	// Token: 0x060101B2 RID: 65970 RVA: 0x00613E44 File Offset: 0x00612044
	[CompilerGenerated]
	public void method_23(GClass1070 result)
	{
		NotificationManagerClass.DisplayMessageNotification(string.Format("Friend request from {0} accepted successfully!".Localized(null), this.Gclass1070_0.From.LocalizedNickname), ENotificationDurationType.Default, ENotificationIconType.Default, null);
	}

	// Token: 0x060101B3 RID: 65971 RVA: 0x00613E84 File Offset: 0x00612084
	[CompilerGenerated]
	public void method_24(IResult result)
	{
		NotificationManagerClass.DisplayMessageNotification(string.Format("Friend request from {0} declined successfully!".Localized(null), this.Gclass1070_0.From.LocalizedNickname), ENotificationDurationType.Default, ENotificationIconType.Default, null);
	}

	// Token: 0x060101B4 RID: 65972 RVA: 0x00613EC4 File Offset: 0x006120C4
	[CompilerGenerated]
	public void method_25(IResult arg)
	{
		NotificationManagerClass.DisplayMessageNotification(string.Format("has been removed from friends list successfully!".Localized(null), this.UpdatableChatMember_0.LocalizedNickname), ENotificationDurationType.Default, ENotificationIconType.Default, null);
	}

	// Token: 0x060101B5 RID: 65973 RVA: 0x00613EFC File Offset: 0x006120FC
	[CompilerGenerated]
	public void method_26(IResult result)
	{
		NotificationManagerClass.DisplayMessageNotification(this.UpdatableChatMember_0.LocalizedNickname + " " + "has been kicked from the dialog".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null);
	}

	// Token: 0x060101B6 RID: 65974 RVA: 0x00613F3C File Offset: 0x0061213C
	[CompilerGenerated]
	public void method_27(int index)
	{
		TimeSpan duration = TimeSpan.FromHours((double)GClass3785.BanTimeNotches.ElementAt(index).Value);
		this.SocialNetworkClass.BanPlayer(this.UpdatableChatMember_0, duration);
	}

	// Token: 0x060101B7 RID: 65975 RVA: 0x00613F78 File Offset: 0x00612178
	[CompilerGenerated]
	public void method_28(IResult result)
	{
		NotificationManagerClass.DisplayMessageNotification(string.Format("Group leadership has been transferred to {0}!".Localized(null), this.UpdatableChatMember_0.LocalizedNickname), ENotificationDurationType.Default, ENotificationIconType.Default, null);
	}

	// Token: 0x0400C5D4 RID: 50644
	[NonSerialized]
	public SocialNetworkClass SocialNetworkClass;

	// Token: 0x0400C5D5 RID: 50645
	[NonSerialized]
	public UpdatableChatMember UpdatableChatMember_0;

	// Token: 0x0400C5D6 RID: 50646
	[NonSerialized]
	public UpdatableChatMember UpdatableChatMember_1;

	// Token: 0x0400C5D7 RID: 50647
	[CanBeNull]
	[NonSerialized]
	public GClass1070 Gclass1070_0;

	// Token: 0x0400C5D8 RID: 50648
	[CanBeNull]
	[NonSerialized]
	public BanTimeWindow BanTimeWindow_0;

	// Token: 0x0400C5D9 RID: 50649
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400C5DA RID: 50650
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400C5DB RID: 50651
	public static readonly Dictionary<string, int> BanTimeNotches = new Dictionary<string, int>
	{
		{
			"1 hour",
			1
		},
		{
			"6 hours",
			6
		},
		{
			"12 hours",
			12
		},
		{
			"1 day",
			24
		},
		{
			"2 days",
			48
		},
		{
			"7 days",
			168
		},
		{
			"14 days",
			336
		},
		{
			"1 month",
			730
		},
		{
			"6 month",
			4380
		},
		{
			"1 year",
			8760
		},
		{
			"Forever",
			87600
		}
	};

	// Token: 0x020037A7 RID: 14247
	[CompilerGenerated]
	[Serializable]
	public class Class3390
	{
		// Token: 0x06015588 RID: 87432 RVA: 0x0026030E File Offset: 0x0025E50E
		public UpdatableChatMember method_0(GClass1070 x)
		{
			return x.From;
		}

		// Token: 0x06015589 RID: 87433 RVA: 0x00260316 File Offset: 0x0025E516
		public UpdatableChatMember method_1(GClass1070 x)
		{
			return x.To;
		}

		// Token: 0x0601558A RID: 87434 RVA: 0x0026031E File Offset: 0x0025E51E
		public void method_2(IResult arg)
		{
		}

		// Token: 0x0601558B RID: 87435 RVA: 0x00260320 File Offset: 0x0025E520
		public void method_3(IResult arg)
		{
		}

		// Token: 0x04012152 RID: 74066
		public static readonly GClass3785.Class3390 class3390_0 = new GClass3785.Class3390();

		// Token: 0x04012153 RID: 74067
		public static Func<GClass1070, UpdatableChatMember> func_0;

		// Token: 0x04012154 RID: 74068
		public static Func<GClass1070, UpdatableChatMember> func_1;

		// Token: 0x04012155 RID: 74069
		public static Callback callback_0;

		// Token: 0x04012156 RID: 74070
		public static Callback callback_1;
	}
}
