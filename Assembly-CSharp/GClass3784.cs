using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Chat;
using TMPro;

// Token: 0x02002057 RID: 8279
public class GClass3784 : ItemInfoInteractionsAbstractClass<EDialogueInteractionButton>
{
	// Token: 0x0601018A RID: 65930 RVA: 0x00226D58 File Offset: 0x00224F58
	public GClass3784(SocialNetworkClass social, ChatInvitePlayersPanel invitePlayersPanel, DialogueClass selectedDialogue) : base(null)
	{
		this.SocialNetworkClass = social;
		this.DialogueClass = selectedDialogue;
		this.UpdatableChatMember_0_1 = social.PlayerMember;
		this.ChatInvitePlayersPanel_0 = invitePlayersPanel;
	}

	// Token: 0x0601018B RID: 65931 RVA: 0x00613490 File Offset: 0x00611690
	public void method_6()
	{
		bool flag = this.DialogueClass.Owner == this.UpdatableChatMember_0_1.Id;
		if (this.DialogueClass.ActiveUsers.Count > 1 && flag)
		{
			this.SocialNetworkClass.TransferLeadership(this.DialogueClass, this.UpdatableChatMember_0, new Callback(this.method_12));
			return;
		}
		this.method_7();
	}

	// Token: 0x0601018C RID: 65932 RVA: 0x00226D82 File Offset: 0x00224F82
	public void method_7()
	{
		this.SocialNetworkClass.LeaveDialogue(this.DialogueClass, new Callback(this.method_13));
	}

	// Token: 0x17002A98 RID: 10904
	// (get) Token: 0x0601018D RID: 65933 RVA: 0x00226DA1 File Offset: 0x00224FA1
	public UpdatableChatMember UpdatableChatMember_0
	{
		get
		{
			return this.DialogueClass.ActiveUsers.Where(new Func<UpdatableChatMember, bool>(this.method_14)).RandomElement<UpdatableChatMember>();
		}
	}

	// Token: 0x0601018E RID: 65934 RVA: 0x00226DC4 File Offset: 0x00224FC4
	public void method_8()
	{
		this.ChatInvitePlayersPanel_0.Show(this.SocialNetworkClass, this.DialogueClass);
	}

	// Token: 0x0601018F RID: 65935 RVA: 0x006134FC File Offset: 0x006116FC
	public void method_9()
	{
		ItemUiContext.Instance.ShowMessageWindow(string.Format("Do you really want to delete all messages with user: {0}?".Localized(null), this.DialogueClass.Profile.LocalizedNickname), new Action(this.method_15), new Action(GClass3784.Class3389.class3389_0.method_0), null, 0f, false, TextAlignmentOptions.Center);
	}

	// Token: 0x06010190 RID: 65936 RVA: 0x0061356C File Offset: 0x0061176C
	public void method_10()
	{
		string dialogueHeaderByType = this.SocialNetworkClass.GetDialogueHeaderByType(this.DialogueClass);
		string id = this.DialogueClass.IsMultiUsersDialog ? "UI/Chat/delete_group_dialog_confirmation" : "UI/Chat/delete_dialog_confirmation";
		ItemUiContext.Instance.ShowMessageWindow(string.Format(id.Localized(null), dialogueHeaderByType), new Action(this.method_16), new Action(GClass3784.Class3389.class3389_0.method_1), null, 0f, false, TextAlignmentOptions.Center);
	}

	// Token: 0x06010191 RID: 65937 RVA: 0x006135F4 File Offset: 0x006117F4
	public override void ExecuteInteractionInternal(EDialogueInteractionButton interaction)
	{
		switch (interaction)
		{
		case EDialogueInteractionButton.LeaveDialogue:
			this.method_6();
			return;
		case EDialogueInteractionButton.InvitePlayers:
			this.method_8();
			return;
		case EDialogueInteractionButton.DeleteMessages:
			this.method_9();
			return;
		case EDialogueInteractionButton.DeleteDialog:
			this.method_10();
			return;
		case EDialogueInteractionButton.WatchProfile:
			this.method_11();
			return;
		default:
			throw new InvalidEnumArgumentException(interaction.ToString());
		}
	}

	// Token: 0x06010192 RID: 65938 RVA: 0x00226DDD File Offset: 0x00224FDD
	public void method_11()
	{
		ItemUiContext.Instance.ShowPlayerProfileScreen(this.DialogueClass.Profile.AccountId, EItemViewType.OtherPlayerProfile).HandleExceptions();
	}

	// Token: 0x06010193 RID: 65939 RVA: 0x00613650 File Offset: 0x00611850
	public override bool IsActive(EDialogueInteractionButton button)
	{
		bool flag = this.DialogueClass.Owner == this.UpdatableChatMember_0_1.Id;
		bool flag2 = this.DialogueClass.Type == EMessageType.GroupChatMessage;
		switch (button)
		{
		case EDialogueInteractionButton.LeaveDialogue:
			return flag2;
		case EDialogueInteractionButton.InvitePlayers:
			return flag2 && flag;
		case EDialogueInteractionButton.DeleteMessages:
			return this.DialogueClass.Type == EMessageType.UserMessage && this.DialogueClass.ChatMessages.Count > 0;
		case EDialogueInteractionButton.DeleteDialog:
			return this.DialogueClass.Type != EMessageType.SystemMessage;
		case EDialogueInteractionButton.WatchProfile:
			return this.DialogueClass.Type != EMessageType.SystemMessage && this.DialogueClass.Profile.Info.MemberCategory != EMemberCategory.Trader;
		default:
			throw new ArgumentOutOfRangeException("button", button, null);
		}
	}

	// Token: 0x06010194 RID: 65940 RVA: 0x00226E00 File Offset: 0x00225000
	public override IResult IsInteractive(EDialogueInteractionButton button)
	{
		return SuccessfulResult.New;
	}

	// Token: 0x06010195 RID: 65941 RVA: 0x00226E07 File Offset: 0x00225007
	[CompilerGenerated]
	public void method_12(IResult callback)
	{
		this.method_7();
	}

	// Token: 0x06010196 RID: 65942 RVA: 0x0061371C File Offset: 0x0061191C
	[CompilerGenerated]
	public void method_13(IResult result)
	{
		NotificationManagerClass.DisplayMessageNotification("You have left the dialogue ".Localized(null) + this.DialogueClass.Name.SubstringIfNecessary(20), ENotificationDurationType.Default, ENotificationIconType.Default, null);
	}

	// Token: 0x06010197 RID: 65943 RVA: 0x00226E0F File Offset: 0x0022500F
	[CompilerGenerated]
	public bool method_14(UpdatableChatMember item)
	{
		return item != this.UpdatableChatMember_0_1;
	}

	// Token: 0x06010198 RID: 65944 RVA: 0x00226E1D File Offset: 0x0022501D
	[CompilerGenerated]
	public void method_15()
	{
		this.SocialNetworkClass.DeleteDialogMessages(this.DialogueClass);
		this.DialogueClass.OnLastMessageUpdated.Invoke(new ChatMessageClass());
	}

	// Token: 0x06010199 RID: 65945 RVA: 0x00226E45 File Offset: 0x00225045
	[CompilerGenerated]
	public void method_16()
	{
		this.SocialNetworkClass.DeleteDialog(this.DialogueClass);
	}

	// Token: 0x0400C5BC RID: 50620
	[NonSerialized]
	public const string String_0 = "You have left the dialogue ";

	// Token: 0x0400C5BD RID: 50621
	[NonSerialized]
	public const string String_1 = "Do you really want to delete all messages with user: {0}?";

	// Token: 0x0400C5BE RID: 50622
	[NonSerialized]
	public const string String_2 = "UI/Chat/delete_group_dialog_confirmation";

	// Token: 0x0400C5BF RID: 50623
	[NonSerialized]
	public const string String_3 = "UI/Chat/delete_dialog_confirmation";

	// Token: 0x0400C5C0 RID: 50624
	[NonSerialized]
	public UpdatableChatMember UpdatableChatMember_0_1;

	// Token: 0x0400C5C1 RID: 50625
	[NonSerialized]
	public ChatInvitePlayersPanel ChatInvitePlayersPanel_0;

	// Token: 0x0400C5C2 RID: 50626
	[NonSerialized]
	public SocialNetworkClass SocialNetworkClass;

	// Token: 0x0400C5C3 RID: 50627
	[NonSerialized]
	public DialogueClass DialogueClass;

	// Token: 0x020037A6 RID: 14246
	[CompilerGenerated]
	[Serializable]
	public class Class3389
	{
		// Token: 0x06015584 RID: 87428 RVA: 0x002602F6 File Offset: 0x0025E4F6
		public void method_0()
		{
		}

		// Token: 0x06015585 RID: 87429 RVA: 0x002602F8 File Offset: 0x0025E4F8
		public void method_1()
		{
		}

		// Token: 0x0401214F RID: 74063
		public static readonly GClass3784.Class3389 class3389_0 = new GClass3784.Class3389();

		// Token: 0x04012150 RID: 74064
		public static Action action_0;

		// Token: 0x04012151 RID: 74065
		public static Action action_1;
	}
}
