using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;
using Newtonsoft.Json;
using Sirenix.Utilities;

// Token: 0x02000A18 RID: 2584
public class GClass1061
{
	// Token: 0x04004A3B RID: 19003
	public ChatMessageClass[] messages;

	// Token: 0x04004A3C RID: 19004
	public UpdatableChatMember[] profiles;

	// Token: 0x04004A3D RID: 19005
	public bool hasMessagesWithRewards;

	// Token: 0x02002667 RID: 9831
	public class GClass1062 : ISerializer<ChatMessageClass.GClass1067>
	{
		// Token: 0x0601197A RID: 72058 RVA: 0x006697E4 File Offset: 0x006679E4
		public ChatMessageClass.GClass1067 Deserialize()
		{
			return new ChatMessageClass.GClass1067
			{
				Action = this.Action.ParseEnum<EMessageParamsAction>(),
				Member = this.method_0(this.uid),
				Users = ((this.users == null) ? new UpdatableChatMember[0] : this.users.Select(new Func<string, UpdatableChatMember>(this.method_0)).ToArray<UpdatableChatMember>())
			};
		}

		// Token: 0x0601197B RID: 72059 RVA: 0x00237167 File Offset: 0x00235367
		public UpdatableChatMember method_0(string memberId)
		{
			UpdatableChatMember result;
			if ((result = this.profile) == null)
			{
				result = UpdatableChatMember.FindOrCreate(memberId, new Func<string, UpdatableChatMember>(GClass1061.GClass1062.Class764.class764_0.method_0));
			}
			return result;
		}

		// Token: 0x0601197C RID: 72060 RVA: 0x00237198 File Offset: 0x00235398
		public object Serialize(ChatMessageClass.GClass1067 t)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400E088 RID: 57480
		public string Action;

		// Token: 0x0400E089 RID: 57481
		public string uid;

		// Token: 0x0400E08A RID: 57482
		public string uid2;

		// Token: 0x0400E08B RID: 57483
		public string[] users;

		// Token: 0x0400E08C RID: 57484
		public UpdatableChatMember profile;

		// Token: 0x0200395A RID: 14682
		[CompilerGenerated]
		[Serializable]
		public class Class764
		{
			// Token: 0x06015A6A RID: 88682 RVA: 0x00263BC4 File Offset: 0x00261DC4
			public UpdatableChatMember method_0(string id)
			{
				return new UpdatableChatMember(id);
			}

			// Token: 0x04012737 RID: 75575
			public static readonly GClass1061.GClass1062.Class764 class764_0 = new GClass1061.GClass1062.Class764();

			// Token: 0x04012738 RID: 75576
			public static Func<string, UpdatableChatMember> func_0;
		}
	}

	// Token: 0x02002668 RID: 9832
	public class GClass1063 : ISerializer<GClass1065>
	{
		// Token: 0x17002DF9 RID: 11769
		// (get) Token: 0x0601197E RID: 72062 RVA: 0x002371A7 File Offset: 0x002353A7
		// (set) Token: 0x0601197F RID: 72063 RVA: 0x002371AF File Offset: 0x002353AF
		[JsonProperty("stash")]
		public MongoID StashId { get; set; }

		// Token: 0x17002DFA RID: 11770
		// (get) Token: 0x06011980 RID: 72064 RVA: 0x002371B8 File Offset: 0x002353B8
		// (set) Token: 0x06011981 RID: 72065 RVA: 0x002371C0 File Offset: 0x002353C0
		[JsonProperty("data")]
		public FlatItemsDataClass[] Items { get; set; }

		// Token: 0x06011982 RID: 72066 RVA: 0x0066984C File Offset: 0x00667A4C
		public GClass1065 Deserialize()
		{
			StashItemClass stashItemClass = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(new MongoID?(this.StashId));
			stashItemClass.Grids[0] = new StashGridClass("main", 10, 25, true, new ItemFilter[0], stashItemClass);
			if (this.Items != null)
			{
				Singleton<ItemFactoryClass>.Instance.FlatItemsToTree(this.Items.Where(new Func<FlatItemsDataClass, bool>(GClass1061.GClass1063.Class765.class765_0.method_0)).ToArray<FlatItemsDataClass>(), false, new Dictionary<string, Item>
				{
					{
						stashItemClass.Id,
						stashItemClass
					}
				});
			}
			return new GClass1065
			{
				Stash = stashItemClass
			};
		}

		// Token: 0x06011983 RID: 72067 RVA: 0x002371C9 File Offset: 0x002353C9
		public object Serialize(GClass1065 t)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400E08D RID: 57485
		[CompilerGenerated]
		[NonSerialized]
		public MongoID MongoID_0;

		// Token: 0x0400E08E RID: 57486
		[CompilerGenerated]
		[NonSerialized]
		public FlatItemsDataClass[] Gclass1390_0;

		// Token: 0x0200395B RID: 14683
		[CompilerGenerated]
		[Serializable]
		public class Class765
		{
			// Token: 0x06015A6D RID: 88685 RVA: 0x00263BE0 File Offset: 0x00261DE0
			public bool method_0(FlatItemsDataClass x)
			{
				return x != null;
			}

			// Token: 0x04012739 RID: 75577
			public static readonly GClass1061.GClass1063.Class765 class765_0 = new GClass1061.GClass1063.Class765();

			// Token: 0x0401273A RID: 75578
			public static Func<FlatItemsDataClass, bool> func_0;
		}
	}

	// Token: 0x02002669 RID: 9833
	public class GClass1064 : ISerializer<ChatMessageClass>
	{
		// Token: 0x06011985 RID: 72069 RVA: 0x002371D8 File Offset: 0x002353D8
		public ChatMessageClass Deserialize()
		{
			return ChatMessageClass.FindOrCreate(this._id, new Func<ChatMessageClass>(this.method_0));
		}

		// Token: 0x06011986 RID: 72070 RVA: 0x002371F1 File Offset: 0x002353F1
		public object Serialize(ChatMessageClass t)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06011988 RID: 72072 RVA: 0x006698F0 File Offset: 0x00667AF0
		[CompilerGenerated]
		public ChatMessageClass method_0()
		{
			if (this.items != null)
			{
				new TraderControllerClass(this.items.Stash, this._id, Guid.NewGuid().ToString(), false, EOwnerType.Mail);
			}
			ChatMessageClass chatMessageClass = new ChatMessageClass();
			chatMessageClass._id = this._id;
			chatMessageClass.templateId = this.templateId;
			chatMessageClass.systemData = this.systemData;
			chatMessageClass.Type = (EMessageType)this.type;
			chatMessageClass.Text = this.text;
			chatMessageClass.LocalDateTime = EFTDateTimeClass.LocalDateTimeFromUnixTime(this.dt);
			chatMessageClass.UtcDateTime = EFTDateTimeClass.UniversalDateTimeFromUnixTime(this.dt);
			chatMessageClass.Member = UpdatableChatMember.FindOrCreate(this.uid, new Func<string, UpdatableChatMember>(GClass1061.GClass1064.Class766.class766_0.method_0));
			chatMessageClass.ReplyTo = this.replyTo;
			chatMessageClass.Params = this.@params;
			chatMessageClass.HasRewards = this.hasRewards;
			chatMessageClass.MaxStorageTime = this.maxStorageTime;
			chatMessageClass.Items = this.items;
			ProfileChangeEvent[] profileChangeEvents = this.ProfileChangeEvents;
			ProfileChangeEvent[] profileChangeEvents2;
			if (profileChangeEvents != null)
			{
				if ((profileChangeEvents2 = profileChangeEvents.ForEach(new Action<ProfileChangeEvent>(this.method_1)).ToArray<ProfileChangeEvent>()) != null)
				{
					goto IL_131;
				}
			}
			profileChangeEvents2 = new ProfileChangeEvent[0];
			IL_131:
			chatMessageClass.ProfileChangeEvents = profileChangeEvents2;
			return chatMessageClass;
		}

		// Token: 0x06011989 RID: 72073 RVA: 0x00237200 File Offset: 0x00235400
		[CompilerGenerated]
		public void method_1(ProfileChangeEvent @event)
		{
			@event.MessageId = this._id;
		}

		// Token: 0x0400E08F RID: 57487
		public string _id;

		// Token: 0x0400E090 RID: 57488
		public string templateId;

		// Token: 0x0400E091 RID: 57489
		public GClass1060 systemData;

		// Token: 0x0400E092 RID: 57490
		public int type;

		// Token: 0x0400E093 RID: 57491
		public string text;

		// Token: 0x0400E094 RID: 57492
		public double dt;

		// Token: 0x0400E095 RID: 57493
		public string uid;

		// Token: 0x0400E096 RID: 57494
		public bool hasRewards;

		// Token: 0x0400E097 RID: 57495
		public long maxStorageTime;

		// Token: 0x0400E098 RID: 57496
		public ChatMessageClass replyTo;

		// Token: 0x0400E099 RID: 57497
		public ChatMessageClass.GClass1067 @params;

		// Token: 0x0400E09A RID: 57498
		public GClass1065 items;

		// Token: 0x0400E09B RID: 57499
		public ProfileChangeEvent[] ProfileChangeEvents;

		// Token: 0x0200395C RID: 14684
		[CompilerGenerated]
		[Serializable]
		public class Class766
		{
			// Token: 0x06015A70 RID: 88688 RVA: 0x00263BFA File Offset: 0x00261DFA
			public UpdatableChatMember method_0(string id)
			{
				return new UpdatableChatMember(id);
			}

			// Token: 0x0401273B RID: 75579
			public static readonly GClass1061.GClass1064.Class766 class766_0 = new GClass1061.GClass1064.Class766();

			// Token: 0x0401273C RID: 75580
			public static Func<string, UpdatableChatMember> func_0;
		}
	}
}
