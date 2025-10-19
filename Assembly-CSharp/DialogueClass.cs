using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using Diz.Binding;

// Token: 0x02000A20 RID: 2592
public class DialogueClass : IUpdatable<DialogueClass>
{
	// Token: 0x17000C2D RID: 3117
	// (get) Token: 0x060053FA RID: 21498 RVA: 0x001B026B File Offset: 0x001AE46B
	// (set) Token: 0x060053FB RID: 21499 RVA: 0x001B0273 File Offset: 0x001AE473
	public bool HasMessagesWithRewards
	{
		get
		{
			return this.Bool_0;
		}
		set
		{
			if (this.Bool_0 == value)
			{
				return;
			}
			this.Bool_0 = value;
			this.OnDialogueAttachmentsChanged.Invoke();
		}
	}

	// Token: 0x17000C2E RID: 3118
	// (get) Token: 0x060053FC RID: 21500 RVA: 0x001B0291 File Offset: 0x001AE491
	// (set) Token: 0x060053FD RID: 21501 RVA: 0x001B0299 File Offset: 0x001AE499
	public bool MessagesLoaded { get; set; }

	// Token: 0x17000C2F RID: 3119
	// (get) Token: 0x060053FE RID: 21502 RVA: 0x001B02A2 File Offset: 0x001AE4A2
	// (set) Token: 0x060053FF RID: 21503 RVA: 0x001B02AA File Offset: 0x001AE4AA
	public bool FullyRead { get; set; }

	// Token: 0x17000C30 RID: 3120
	// (get) Token: 0x06005400 RID: 21504 RVA: 0x001B02B3 File Offset: 0x001AE4B3
	// (set) Token: 0x06005401 RID: 21505 RVA: 0x001B02BB File Offset: 0x001AE4BB
	public bool Updating { get; set; }

	// Token: 0x17000C31 RID: 3121
	// (get) Token: 0x06005402 RID: 21506 RVA: 0x001B02C4 File Offset: 0x001AE4C4
	public bool AnyRewardMessage
	{
		get
		{
			if (!this.HasMessagesWithRewards)
			{
				return this.ChatMessages.Any(new Func<ChatMessageClass, bool>(DialogueClass.Class769.class769_0.method_0));
			}
			return true;
		}
	}

	// Token: 0x17000C32 RID: 3122
	// (get) Token: 0x06005403 RID: 21507 RVA: 0x001B02FA File Offset: 0x001AE4FA
	public bool IsMultiUsersDialog
	{
		get
		{
			return this.ActiveUsers.Count > 0 && this.Type != EMessageType.UserMessage && this.Type != EMessageType.NpcTraderMessage && this.Type != EMessageType.SystemMessage && this.Type != EMessageType.FleamarketMessage;
		}
	}

	// Token: 0x06005404 RID: 21508 RVA: 0x003D9C10 File Offset: 0x003D7E10
	public DialogueClass()
	{
	}

	// Token: 0x06005405 RID: 21509 RVA: 0x003D9C70 File Offset: 0x003D7E70
	public DialogueClass(GClass1059 info, UpdatableChatMember playerMember, GClass1630<ChatMessageClass> messages = null)
	{
		this._id = info.Id;
		this.Type = (EMessageType)info.type;
		this.DeleteTime = ((info.deleteTime > 0f) ? new DateTime?(EFTDateTimeClass.UniversalDateTimeFromUnixTime((double)info.deleteTime)) : null);
		ChatMessageClass message;
		if (info.message != null)
		{
			ChatMessageClass chatMessageClass = new ChatMessageClass();
			chatMessageClass._id = info.message._id;
			chatMessageClass.templateId = info.message.templateId;
			chatMessageClass.systemData = info.message.systemData;
			chatMessageClass.LocalDateTime = info.message.LocalDateTime;
			chatMessageClass.UtcDateTime = info.message.UtcDateTime;
			chatMessageClass.Text = ((this.DeleteTime.GetValueOrDefault(DateTime.MinValue) > info.message.UtcDateTime) ? string.Empty : info.message.Text);
			chatMessageClass.Type = info.message.Type;
			chatMessageClass.Params = info.message.Params;
			chatMessageClass.ReplyTo = info.message.ReplyTo;
			message = chatMessageClass;
			chatMessageClass.Member = info.message.Member;
		}
		else
		{
			message = new ChatMessageClass();
		}
		this.Message = message;
		this.New = info.@new;
		this.AttachmentsNew = info.attachmentsNew;
		this.Owner = info.Owner;
		this.Name = info.Name;
		this.Pinned = info.pinned;
		List<UpdatableChatMember> list;
		if (info.Users != null)
		{
			list = info.Users.Where(new Func<UpdatableChatMember, bool>(DialogueClass.Class769.class769_0.method_1)).ToList<UpdatableChatMember>();
		}
		else
		{
			list = new List<UpdatableChatMember>();
		}
		List<UpdatableChatMember> list2 = list;
		foreach (UpdatableChatMember value in list2)
		{
			this.SessionMentionedUsers.AddLast(value);
		}
		if (!list2.Contains(playerMember))
		{
			list2.Add(playerMember);
		}
		this.ActiveUsers = new GClass1630<UpdatableChatMember>();
		this.ActiveUsers.UpdateItems(list2);
		UpdatableChatMember profile;
		if (this.ActiveUsers.Count <= 0)
		{
			profile = UpdatableChatMember.FindOrCreate(this._id, new Func<string, UpdatableChatMember>(DialogueClass.Class769.class769_0.method_2));
		}
		else
		{
			profile = this.ActiveUsers[0];
		}
		this.Profile = profile;
		this.ChatMessages = (messages ?? new GClass1630<ChatMessageClass>());
		this.MessagesLoaded = (this.Type == EMessageType.GlobalChat);
	}

	// Token: 0x06005406 RID: 21510 RVA: 0x003D9F60 File Offset: 0x003D8160
	public bool CanSendMessage(SocialNetworkClass socialNetwork, out string error)
	{
		bool flag = this.Type == EMessageType.GroupChatMessage;
		bool flag2 = SocialNetworkClass.IgnoringYouList.Contains(this.Profile);
		bool ignored = this.Profile.Info.Ignored;
		bool flag3 = socialNetwork.FriendsList.Contains(this.Profile);
		if (flag2)
		{
			error = "You can't send message to this user. You are in ignore list.";
		}
		else if (ignored)
		{
			error = "You can't send message to this user. He is in ignore list.";
		}
		else if (!flag3)
		{
			error = "You can't send message to this user. He is not in your friends list.";
		}
		else
		{
			error = null;
		}
		return flag || (!flag2 && !ignored && flag3);
	}

	// Token: 0x06005407 RID: 21511 RVA: 0x003D9FE4 File Offset: 0x003D81E4
	public void UpdateDialogMessages(IChatInteractions session, double time)
	{
		if (!this.Updating && (!this.MessagesLoaded || time > 0.0))
		{
			if (this.Type != EMessageType.GlobalChat)
			{
				this.Updating = true;
				OnEventClass<bool> onDialogueLoadingStatus = this.OnDialogueLoadingStatus;
				if (onDialogueLoadingStatus != null)
				{
					onDialogueLoadingStatus.Invoke(true);
				}
				session.ChatGetDialogMessages(this._id, (int)this.Type, 30, time, new Callback<GClass1061>(this.method_0));
				return;
			}
		}
	}

	// Token: 0x06005408 RID: 21512 RVA: 0x001B0333 File Offset: 0x001AE533
	public void SelectDialogue(bool value)
	{
		this.OnDialogueSelected.Invoke(value);
	}

	// Token: 0x06005409 RID: 21513 RVA: 0x001B0341 File Offset: 0x001AE541
	public void RemoveDialogue()
	{
		this.OnDialogueRemoved.Invoke();
	}

	// Token: 0x0600540A RID: 21514 RVA: 0x001B034E File Offset: 0x001AE54E
	public bool Compare(DialogueClass other)
	{
		return other._id == this._id;
	}

	// Token: 0x0600540B RID: 21515 RVA: 0x003DA054 File Offset: 0x003D8254
	public void UpdateFromAnotherItem(DialogueClass other)
	{
		this.Type = other.Type;
		this.Message = new ChatMessageClass
		{
			templateId = other.Message.templateId,
			systemData = other.Message.systemData,
			LocalDateTime = other.Message.LocalDateTime,
			UtcDateTime = other.Message.UtcDateTime,
			Text = other.Message.Text,
			Type = other.Message.Type,
			Params = other.Message.Params,
			Member = other.Message.Member,
			ReplyTo = other.Message.ReplyTo,
			_id = other.Message._id
		};
		this.New = other.New;
		this.AttachmentsNew = other.AttachmentsNew;
		this.HasMessagesWithRewards = other.HasMessagesWithRewards;
		this.Profile = other.Profile;
		this.Owner = other.Owner;
		this.Name = other.Name;
		this.Pinned = other.Pinned;
		this.ActiveUsers = other.ActiveUsers;
	}

	// Token: 0x0600540C RID: 21516 RVA: 0x003DA184 File Offset: 0x003D8384
	[CompilerGenerated]
	public void method_0(Result<GClass1061> result)
	{
		this.Updating = false;
		OnEventClass<bool> onDialogueLoadingStatus = this.OnDialogueLoadingStatus;
		if (onDialogueLoadingStatus != null)
		{
			onDialogueLoadingStatus.Invoke(false);
		}
		if (!string.IsNullOrEmpty(result.Error))
		{
			return;
		}
		ChatMessageClass[] messages = result.Value.messages;
		IEnumerable<ChatMessageClass> enumerable2;
		if (this.ChatMessages.Count <= 0)
		{
			IEnumerable<ChatMessageClass> enumerable = messages;
			enumerable2 = enumerable;
		}
		else
		{
			enumerable2 = this.ChatMessages.Concat(messages);
		}
		IEnumerable<ChatMessageClass> source = enumerable2;
		this.ChatMessages.UpdateItems(source.ToArray<ChatMessageClass>());
		this.MessagesLoaded = true;
		this.HasMessagesWithRewards = result.Value.hasMessagesWithRewards;
		if (messages.Length < 30)
		{
			this.FullyRead = true;
		}
	}

	// Token: 0x04004A75 RID: 19061
	[NonSerialized]
	public OnEventClass<bool> OnDialogueSelected = new OnEventClass<bool>();

	// Token: 0x04004A76 RID: 19062
	[NonSerialized]
	public BindableEvent OnDialogueRemoved = new BindableEvent();

	// Token: 0x04004A77 RID: 19063
	[NonSerialized]
	public OnEventClass<bool> OnDialoguePinStatusChanged = new OnEventClass<bool>();

	// Token: 0x04004A78 RID: 19064
	[NonSerialized]
	public OnEventClass<ChatMessageClass> OnLastMessageUpdated = new OnEventClass<ChatMessageClass>();

	// Token: 0x04004A79 RID: 19065
	[NonSerialized]
	public OnEventClass<bool> OnDialogueLoadingStatus = new OnEventClass<bool>();

	// Token: 0x04004A7A RID: 19066
	[NonSerialized]
	public BindableEvent OnDialogueAttachmentsChanged = new BindableEvent();

	// Token: 0x04004A7B RID: 19067
	public string _id;

	// Token: 0x04004A7C RID: 19068
	public EMessageType Type;

	// Token: 0x04004A7D RID: 19069
	public ChatMessageClass Message;

	// Token: 0x04004A7E RID: 19070
	public DateTime? DeleteTime;

	// Token: 0x04004A7F RID: 19071
	public int New;

	// Token: 0x04004A80 RID: 19072
	public int AttachmentsNew;

	// Token: 0x04004A81 RID: 19073
	public UpdatableChatMember Profile;

	// Token: 0x04004A82 RID: 19074
	public string Owner;

	// Token: 0x04004A83 RID: 19075
	public string Name;

	// Token: 0x04004A84 RID: 19076
	public bool Pinned;

	// Token: 0x04004A85 RID: 19077
	public GClass1630<UpdatableChatMember> ActiveUsers;

	// Token: 0x04004A86 RID: 19078
	public LinkedList<UpdatableChatMember> SessionMentionedUsers = new LinkedList<UpdatableChatMember>();

	// Token: 0x04004A87 RID: 19079
	public GClass1630<ChatMessageClass> ChatMessages;

	// Token: 0x04004A88 RID: 19080
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04004A89 RID: 19081
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04004A8A RID: 19082
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04004A8B RID: 19083
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x0200266D RID: 9837
	[CompilerGenerated]
	[Serializable]
	public class Class769
	{
		// Token: 0x0601199A RID: 72090 RVA: 0x002372BE File Offset: 0x002354BE
		public bool method_0(ChatMessageClass x)
		{
			return x.DisplayRewardStatus;
		}

		// Token: 0x0601199B RID: 72091 RVA: 0x002372C6 File Offset: 0x002354C6
		public bool method_1(UpdatableChatMember x)
		{
			return x != null;
		}

		// Token: 0x0601199C RID: 72092 RVA: 0x002372CC File Offset: 0x002354CC
		public UpdatableChatMember method_2(string id)
		{
			return new UpdatableChatMember(id);
		}

		// Token: 0x0400E0A4 RID: 57508
		public static readonly DialogueClass.Class769 class769_0 = new DialogueClass.Class769();

		// Token: 0x0400E0A5 RID: 57509
		public static Func<ChatMessageClass, bool> func_0;

		// Token: 0x0400E0A6 RID: 57510
		public static Func<UpdatableChatMember, bool> func_1;

		// Token: 0x0400E0A7 RID: 57511
		public static Func<string, UpdatableChatMember> func_2;
	}
}
