using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using EFT.UI;
using EFT.UI.Chat;

// Token: 0x0200205B RID: 8283
public class GClass3786 : ItemInfoInteractionsAbstractClass<EMessageContextInteraction>
{
	// Token: 0x060101B8 RID: 65976 RVA: 0x00613FB0 File Offset: 0x006121B0
	public GClass3786(ChatScreen screen, SocialNetworkClass social, BanTimeWindow banTimeWindow, DialogueClass dialogue, ChatMessageClass clickedMessage) : base(null)
	{
		this.ChatScreen_0 = screen;
		this.SocialNetworkClass = social;
		this.ChatMessageClass = clickedMessage;
		this.DialogueClass = dialogue;
		this.BanTimeWindow_0 = banTimeWindow;
		this.UpdatableChatMember_0 = social.PlayerMember;
		this.UpdatableChatMember_1 = clickedMessage.Member;
	}

	// Token: 0x060101B9 RID: 65977 RVA: 0x00227041 File Offset: 0x00225241
	public void method_6()
	{
		this.method_10(new Action<int>(this.method_11));
	}

	// Token: 0x060101BA RID: 65978 RVA: 0x00227056 File Offset: 0x00225256
	public void method_7()
	{
		this.SocialNetworkClass.UnbanPlayer(this.UpdatableChatMember_1);
	}

	// Token: 0x060101BB RID: 65979 RVA: 0x00227069 File Offset: 0x00225269
	public void method_8()
	{
		this.ChatScreen_0.SetQuotedMessage(this.ChatMessageClass);
	}

	// Token: 0x060101BC RID: 65980 RVA: 0x0022707C File Offset: 0x0022527C
	public void method_9()
	{
		this.SocialNetworkClass.DeleteMessage(this.DialogueClass, this.ChatMessageClass);
	}

	// Token: 0x060101BD RID: 65981 RVA: 0x00227095 File Offset: 0x00225295
	public GClass3834 method_10(Action<int> acceptAction)
	{
		if (this.BanTimeWindow_0.isActiveAndEnabled)
		{
			this.BanTimeWindow_0.Decline();
		}
		return this.BanTimeWindow_0.Show(GClass3785.BanTimeNotches.Keys.ToArray<string>(), acceptAction);
	}

	// Token: 0x060101BE RID: 65982 RVA: 0x00614004 File Offset: 0x00612204
	public override void ExecuteInteractionInternal(EMessageContextInteraction interaction)
	{
		switch (interaction)
		{
		case EMessageContextInteraction.SetMessageResponse:
			this.method_8();
			return;
		case EMessageContextInteraction.Ban:
			this.method_6();
			return;
		case EMessageContextInteraction.Unban:
			this.method_7();
			return;
		case EMessageContextInteraction.DeleteMessage:
			this.method_9();
			return;
		default:
			throw new InvalidEnumArgumentException(interaction.ToString());
		}
	}

	// Token: 0x060101BF RID: 65983 RVA: 0x00614058 File Offset: 0x00612258
	public override bool IsActive(EMessageContextInteraction button)
	{
		string id = this.UpdatableChatMember_0.Id;
		UpdatableChatMember updatableChatMember_ = this.UpdatableChatMember_1;
		bool flag = id == ((updatableChatMember_ != null) ? updatableChatMember_.Id : null);
		bool flag2 = this.SocialNetworkClass.SelectedDialogue != null && this.SocialNetworkClass.SelectedDialogue.Type == EMessageType.GlobalChat && (this.UpdatableChatMember_0.Info.MemberCategory.Is(EMemberCategory.Developer) || this.UpdatableChatMember_0.Info.MemberCategory.Is(EMemberCategory.ChatModerator) || this.UpdatableChatMember_0.Info.MemberCategory.Is(EMemberCategory.ChatModeratorWithPermanentBan)) && this.BanTimeWindow_0 != null;
		switch (button)
		{
		case EMessageContextInteraction.SetMessageResponse:
		{
			string text;
			return this.DialogueClass.CanSendMessage(this.SocialNetworkClass, out text);
		}
		case EMessageContextInteraction.Ban:
			if (flag2 && !flag)
			{
				UpdatableChatMember updatableChatMember_2 = this.UpdatableChatMember_1;
				return updatableChatMember_2 != null && !updatableChatMember_2.Info.Banned;
			}
			return false;
		case EMessageContextInteraction.Unban:
			if (flag2 && !flag)
			{
				UpdatableChatMember updatableChatMember_3 = this.UpdatableChatMember_1;
				return updatableChatMember_3 != null && updatableChatMember_3.Info.Banned;
			}
			return false;
		case EMessageContextInteraction.DeleteMessage:
			return false;
		default:
			throw new ArgumentOutOfRangeException("button", button, null);
		}
	}

	// Token: 0x060101C0 RID: 65984 RVA: 0x002270CA File Offset: 0x002252CA
	public override IResult IsInteractive(EMessageContextInteraction button)
	{
		return SuccessfulResult.New;
	}

	// Token: 0x060101C1 RID: 65985 RVA: 0x00614184 File Offset: 0x00612384
	[CompilerGenerated]
	public void method_11(int index)
	{
		TimeSpan duration = TimeSpan.FromHours((double)GClass3785.BanTimeNotches.ElementAt(index).Value);
		this.SocialNetworkClass.BanPlayer(this.UpdatableChatMember_1, duration);
	}

	// Token: 0x0400C5E1 RID: 50657
	[NonSerialized]
	public ChatMessageClass ChatMessageClass;

	// Token: 0x0400C5E2 RID: 50658
	[NonSerialized]
	public DialogueClass DialogueClass;

	// Token: 0x0400C5E3 RID: 50659
	[NonSerialized]
	public ChatScreen ChatScreen_0;

	// Token: 0x0400C5E4 RID: 50660
	[NonSerialized]
	public BanTimeWindow BanTimeWindow_0;

	// Token: 0x0400C5E5 RID: 50661
	[NonSerialized]
	public SocialNetworkClass SocialNetworkClass;

	// Token: 0x0400C5E6 RID: 50662
	[NonSerialized]
	public UpdatableChatMember UpdatableChatMember_0;

	// Token: 0x0400C5E7 RID: 50663
	[NonSerialized]
	public UpdatableChatMember UpdatableChatMember_1;
}
