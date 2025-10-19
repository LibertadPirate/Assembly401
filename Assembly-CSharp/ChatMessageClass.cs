using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using ChatShared;
using Diz.Binding;
using EFT.Communications;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000A1E RID: 2590
public class ChatMessageClass : IUpdatable<ChatMessageClass>
{
	// Token: 0x17000C25 RID: 3109
	// (get) Token: 0x060053E6 RID: 21478 RVA: 0x001B015F File Offset: 0x001AE35F
	public bool AnyItems
	{
		get
		{
			return this.Items != null && this.Items.Stash.Grid.Items.Any<Item>();
		}
	}

	// Token: 0x17000C26 RID: 3110
	// (get) Token: 0x060053E7 RID: 21479 RVA: 0x003D94FC File Offset: 0x003D76FC
	public bool AnyNonQuestItems
	{
		get
		{
			if (this.Items != null)
			{
				return this.Items.Stash.Grid.Items.Any(new Func<Item, bool>(ChatMessageClass.Class767.class767_0.method_0));
			}
			return false;
		}
	}

	// Token: 0x17000C27 RID: 3111
	// (get) Token: 0x060053E8 RID: 21480 RVA: 0x003D954C File Offset: 0x003D774C
	public bool AnyQuestItems
	{
		get
		{
			if (this.Items != null)
			{
				return this.Items.Stash.Grid.Items.Any(new Func<Item, bool>(ChatMessageClass.Class767.class767_0.method_1));
			}
			return false;
		}
	}

	// Token: 0x17000C28 RID: 3112
	// (get) Token: 0x060053E9 RID: 21481 RVA: 0x001B0185 File Offset: 0x001AE385
	public DateTime ExpirationTime
	{
		get
		{
			return this.UtcDateTime.AddSeconds((double)((this.MaxStorageTime > 0L) ? this.MaxStorageTime : 2147483647L));
		}
	}

	// Token: 0x17000C29 RID: 3113
	// (get) Token: 0x060053EA RID: 21482 RVA: 0x001B01B5 File Offset: 0x001AE3B5
	public bool HasProfileEvents
	{
		get
		{
			return this.ProfileChangeEvents.Any(new Func<ProfileChangeEvent, bool>(ChatMessageClass.Class767.class767_0.method_2));
		}
	}

	// Token: 0x17000C2A RID: 3114
	// (get) Token: 0x060053EB RID: 21483 RVA: 0x003D959C File Offset: 0x003D779C
	public bool DisplayRewardStatus
	{
		get
		{
			return this.HasRewards && (this.MaxStorageTime <= 0L || this.UtcDateTime.AddSeconds((double)this.MaxStorageTime) > EFTDateTimeClass.UtcNow) && (this.AnyItems || this.HasProfileEvents);
		}
	}

	// Token: 0x17000C2B RID: 3115
	// (get) Token: 0x060053EC RID: 21484 RVA: 0x003D95F4 File Offset: 0x003D77F4
	public string SystemText
	{
		get
		{
			ChatMessageClass.GClass1067 @params = this.Params;
			bool flag;
			if (@params == null)
			{
				flag = (null != null);
			}
			else
			{
				UpdatableChatMember member = @params.Member;
				flag = (((member != null) ? member.Info : null) != null);
			}
			if (!flag)
			{
				Debug.LogError("> > Something went wrong getting system text!");
				return string.Empty;
			}
			return string.Format(this.Params.Action.ToString().Localized(null), this.Params.Member.LocalizedNickname);
		}
	}

	// Token: 0x17000C2C RID: 3116
	// (get) Token: 0x060053ED RID: 21485 RVA: 0x003D9664 File Offset: 0x003D7864
	public bool ParseLocalizationForMessage
	{
		get
		{
			return this.Type == EMessageType.InsuranceReturn || this.Type == EMessageType.BtrItemsDelivery || this.Type == EMessageType.NpcTraderMessage || this.Type == EMessageType.SystemMessage || this.Type == EMessageType.FleamarketMessage || this.Type == EMessageType.QuestFail || this.Type == EMessageType.QuestStart || this.Type == EMessageType.QuestSuccess || this.Type == EMessageType.MessageWithItems || this.Type == EMessageType.InitialSupport || this.Type == EMessageType.AuctionMessage;
		}
	}

	// Token: 0x060053EE RID: 21486 RVA: 0x001B01E1 File Offset: 0x001AE3E1
	public string ParsedText()
	{
		return this.ParsedText(this.Text, EViewRule.MessageText);
	}

	// Token: 0x060053EF RID: 21487 RVA: 0x003D96DC File Offset: 0x003D78DC
	public string ParsedText(string startingValue, EViewRule viewRule)
	{
		string text = startingValue;
		GClass1060 gclass = this.systemData;
		if (this.Type == EMessageType.SystemMessage)
		{
			if (this.Params == null)
			{
				string text2 = this.Text;
				text = text2;
			}
			else
			{
				string text2 = (this.Params.Member.Info == null) ? "Player".Localized(null) : this.Params.Member.LocalizedNickname;
				text = string.Format(this.Params.Action.ToStringNoBox<EMessageParamsAction>().Localized(null), text2);
			}
		}
		string text3 = string.IsNullOrEmpty(this.templateId) ? (this.ParseLocalizationForMessage ? text.ParseLocalization() : text) : this.templateId.Localized(null);
		if (string.IsNullOrEmpty(text3))
		{
			if (!string.IsNullOrEmpty(this.Text))
			{
				Debug.LogError("Localized string is null or empty in (" + this._id + ")");
			}
			return string.Empty;
		}
		if (viewRule.HasFlagNoBox(EViewRule.RemoveRichText))
		{
			text3 = Regex.Replace(text3, "<.*?>", string.Empty);
		}
		if (viewRule.HasFlagNoBox(EViewRule.AddHyperlink))
		{
			foreach (object obj in new Regex("#\\d+").Matches(text3))
			{
				Match match = (Match)obj;
				text3 = text3.ReplaceFirst(match.Value, ChatMessageClass.smethod_1("#4db1d0", match.Value));
			}
		}
		if (viewRule.HasFlagNoBox(EViewRule.ParseTags) && gclass != null && ChatMessageClass.Regex_0.IsMatch(text3))
		{
			return ChatMessageClass.smethod_0(text3, gclass);
		}
		return text3;
	}

	// Token: 0x060053F0 RID: 21488 RVA: 0x003D987C File Offset: 0x003D7A7C
	public static string smethod_0(string text, GClass1060 data)
	{
		ChatMessageClass.Class768 @class = new ChatMessageClass.Class768();
		@class.data = data;
		return ChatMessageClass.Regex_0.Replace(text, new MatchEvaluator(@class.method_0));
	}

	// Token: 0x060053F1 RID: 21489 RVA: 0x001B01F0 File Offset: 0x001AE3F0
	public static string smethod_1(string color, string link)
	{
		return string.Concat(new string[]
		{
			"<color=",
			color,
			"><u><link=",
			link.Substring(1),
			">",
			link,
			"</link></u></color>"
		});
	}

	// Token: 0x060053F2 RID: 21490 RVA: 0x001B022F File Offset: 0x001AE42F
	public bool Compare(ChatMessageClass other)
	{
		return other._id == this._id;
	}

	// Token: 0x060053F3 RID: 21491 RVA: 0x003D98B0 File Offset: 0x003D7AB0
	public static ChatMessageClass FindOrCreate(string id, Func<ChatMessageClass> constructor)
	{
		ChatMessageClass chatMessageClass = constructor();
		if (string.IsNullOrEmpty(id))
		{
			return chatMessageClass;
		}
		ChatMessageClass chatMessageClass2;
		if (SocialNetworkClass.AllMessages.TryGetValue(id, out chatMessageClass2))
		{
			chatMessageClass2.UpdateFromAnotherItem(chatMessageClass);
		}
		else
		{
			chatMessageClass2 = chatMessageClass;
			SocialNetworkClass.AllMessages[id] = chatMessageClass2;
		}
		return chatMessageClass2;
	}

	// Token: 0x060053F4 RID: 21492 RVA: 0x003D98F8 File Offset: 0x003D7AF8
	public void UpdateFromAnotherItem(ChatMessageClass other)
	{
		this.Type = other.Type;
		this.Text = other.Text;
		this.LocalDateTime = other.LocalDateTime;
		this.UtcDateTime = other.UtcDateTime;
		this.Member = other.Member;
		if (other.ReplyTo != null)
		{
			this.ReplyTo = new ChatMessageClass
			{
				_id = other.ReplyTo._id,
				LocalDateTime = other.ReplyTo.LocalDateTime,
				UtcDateTime = other.ReplyTo.UtcDateTime,
				Member = other.ReplyTo.Member,
				Params = other.ReplyTo.Params,
				ReplyTo = other.ReplyTo.ReplyTo,
				Text = other.ReplyTo.Text,
				Type = other.ReplyTo.Type
			};
		}
		if (other.Params != null)
		{
			this.Params = new ChatMessageClass.GClass1067
			{
				Action = other.Params.Action,
				Member = other.Params.Member,
				Users = other.Params.Users
			};
		}
	}

	// Token: 0x060053F5 RID: 21493 RVA: 0x003D9A28 File Offset: 0x003D7C28
	public ChatMessageClass ToSystemMessage()
	{
		return new ChatMessageClass
		{
			_id = this._id,
			templateId = this.templateId,
			systemData = this.systemData,
			Text = this.Text,
			LocalDateTime = this.LocalDateTime,
			UtcDateTime = this.UtcDateTime,
			Type = EMessageType.SystemMessage,
			MaxStorageTime = this.MaxStorageTime,
			Items = this.Items,
			ProfileChangeEvents = this.ProfileChangeEvents,
			HasRewards = this.HasRewards
		};
	}

	// Token: 0x060053F6 RID: 21494 RVA: 0x003D9ABC File Offset: 0x003D7CBC
	public ChatMessageClass ToSystemMessageWithParams()
	{
		return new ChatMessageClass
		{
			_id = this._id,
			Text = this.SystemText,
			LocalDateTime = this.LocalDateTime,
			UtcDateTime = this.UtcDateTime,
			Type = EMessageType.SystemMessage,
			Params = new ChatMessageClass.GClass1067
			{
				Action = this.Params.Action,
				Member = this.Params.Member,
				Users = this.Params.Users
			}
		};
	}

	// Token: 0x04004A60 RID: 19040
	public const string RICH_TEXT_TAG = "<.*?>";

	// Token: 0x04004A61 RID: 19041
	[NonSerialized]
	public const string String_0 = "#4db1d0";

	// Token: 0x04004A62 RID: 19042
	[NonSerialized]
	public static Regex Regex_0 = new Regex("\\{([^{}]+)\\}", RegexOptions.Compiled);

	// Token: 0x04004A63 RID: 19043
	[NonSerialized]
	public static IReadOnlyDictionary<string, Func<GClass1060, string>> IreadOnlyDictionary_0 = new Dictionary<string, Func<GClass1060, string>>
	{
		{
			"date",
			new Func<GClass1060, string>(ChatMessageClass.Class767.class767_0.method_3)
		},
		{
			"time",
			new Func<GClass1060, string>(ChatMessageClass.Class767.class767_0.method_4)
		},
		{
			"location",
			new Func<GClass1060, string>(ChatMessageClass.Class767.class767_0.method_5)
		},
		{
			"buyerNickname",
			new Func<GClass1060, string>(ChatMessageClass.Class767.class767_0.method_6)
		},
		{
			"soldItem",
			new Func<GClass1060, string>(ChatMessageClass.Class767.class767_0.method_7)
		},
		{
			"itemCount",
			new Func<GClass1060, string>(ChatMessageClass.Class767.class767_0.method_8)
		}
	};

	// Token: 0x04004A64 RID: 19044
	public string _id;

	// Token: 0x04004A65 RID: 19045
	public string templateId;

	// Token: 0x04004A66 RID: 19046
	public GClass1060 systemData;

	// Token: 0x04004A67 RID: 19047
	public EMessageType Type;

	// Token: 0x04004A68 RID: 19048
	public string Text;

	// Token: 0x04004A69 RID: 19049
	public DateTime LocalDateTime;

	// Token: 0x04004A6A RID: 19050
	public DateTime UtcDateTime;

	// Token: 0x04004A6B RID: 19051
	public UpdatableChatMember Member;

	// Token: 0x04004A6C RID: 19052
	public ChatMessageClass ReplyTo;

	// Token: 0x04004A6D RID: 19053
	public ChatMessageClass.GClass1067 Params;

	// Token: 0x04004A6E RID: 19054
	public long MaxStorageTime;

	// Token: 0x04004A6F RID: 19055
	public GClass1065 Items;

	// Token: 0x04004A70 RID: 19056
	public ProfileChangeEvent[] ProfileChangeEvents;

	// Token: 0x04004A71 RID: 19057
	public bool HasRewards;

	// Token: 0x04004A72 RID: 19058
	[NonSerialized]
	public BindableEvent UpdateRewardStatus = new BindableEvent();

	// Token: 0x0200266A RID: 9834
	public class GClass1067
	{
		// Token: 0x0400E09C RID: 57500
		public EMessageParamsAction Action;

		// Token: 0x0400E09D RID: 57501
		public UpdatableChatMember Member;

		// Token: 0x0400E09E RID: 57502
		public UpdatableChatMember[] Users;
	}

	// Token: 0x0200266B RID: 9835
	[CompilerGenerated]
	[Serializable]
	public class Class767
	{
		// Token: 0x0601198D RID: 72077 RVA: 0x0023722A File Offset: 0x0023542A
		public bool method_0(Item item)
		{
			return !item.QuestItem;
		}

		// Token: 0x0601198E RID: 72078 RVA: 0x00237235 File Offset: 0x00235435
		public bool method_1(Item item)
		{
			return item.QuestItem;
		}

		// Token: 0x0601198F RID: 72079 RVA: 0x0023723D File Offset: 0x0023543D
		public bool method_2(ProfileChangeEvent @event)
		{
			return !@event.Redeemed;
		}

		// Token: 0x06011990 RID: 72080 RVA: 0x00237248 File Offset: 0x00235448
		public string method_3(GClass1060 data)
		{
			return data.date;
		}

		// Token: 0x06011991 RID: 72081 RVA: 0x00237250 File Offset: 0x00235450
		public string method_4(GClass1060 data)
		{
			return data.time;
		}

		// Token: 0x06011992 RID: 72082 RVA: 0x00237258 File Offset: 0x00235458
		public string method_5(GClass1060 data)
		{
			return data.location.Localized(null);
		}

		// Token: 0x06011993 RID: 72083 RVA: 0x00237266 File Offset: 0x00235466
		public string method_6(GClass1060 data)
		{
			return data.buyerNickname;
		}

		// Token: 0x06011994 RID: 72084 RVA: 0x0023726E File Offset: 0x0023546E
		public string method_7(GClass1060 data)
		{
			return (data.soldItem + " Name").Localized(null);
		}

		// Token: 0x06011995 RID: 72085 RVA: 0x00237286 File Offset: 0x00235486
		public string method_8(GClass1060 data)
		{
			return "(x" + data.itemCount.ToString() + ")";
		}

		// Token: 0x0400E09F RID: 57503
		public static readonly ChatMessageClass.Class767 class767_0 = new ChatMessageClass.Class767();

		// Token: 0x0400E0A0 RID: 57504
		public static Func<Item, bool> func_0;

		// Token: 0x0400E0A1 RID: 57505
		public static Func<Item, bool> func_1;

		// Token: 0x0400E0A2 RID: 57506
		public static Func<ProfileChangeEvent, bool> func_2;
	}

	// Token: 0x0200266C RID: 9836
	[CompilerGenerated]
	public class Class768
	{
		// Token: 0x06011997 RID: 72087 RVA: 0x00669A34 File Offset: 0x00667C34
		public string method_0(Match match)
		{
			string value = match.Groups[1].Value;
			Func<GClass1060, string> func;
			if (!ChatMessageClass.IreadOnlyDictionary_0.TryGetValue(value, out func))
			{
				return match.Value;
			}
			return func(this.data);
		}

		// Token: 0x0400E0A3 RID: 57507
		public GClass1060 data;
	}
}
