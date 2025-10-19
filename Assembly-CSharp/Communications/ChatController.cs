using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using ChatShared;
using Comfort.Common;
using UnityEngine;

namespace Communications
{
	// Token: 0x02000A04 RID: 2564
	[RequireComponent(typeof(ChatClient))]
	public class ChatController : MonoBehaviour, IChatMember
	{
		// Token: 0x06005399 RID: 21401 RVA: 0x001AFE49 File Offset: 0x001AE049
		public static ChatController Create(ChatClient chatClient)
		{
			ChatController chatController = chatClient.gameObject.AddComponent<ChatController>();
			chatController.chatClient_0 = chatClient;
			return chatController;
		}

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x0600539A RID: 21402 RVA: 0x001AFE5D File Offset: 0x001AE05D
		// (set) Token: 0x0600539B RID: 21403 RVA: 0x001AFE65 File Offset: 0x001AE065
		public string ChatId { get; set; }

		// Token: 0x0600539C RID: 21404 RVA: 0x003D8CFC File Offset: 0x003D6EFC
		public void SessionStart(SocialNetworkClass socialNetwork)
		{
			this.socialNetworkClass = socialNetwork;
			if (string.IsNullOrEmpty(this.ChatId))
			{
				this.chatClient_0.Session.Start(this, new Callback<IChatHandle, ChatInfo>(this.method_0));
				return;
			}
			this.chatClient_0.Session.Start(this, this.ChatId, new Callback<IChatHandle, ChatInfo>(this.method_0));
		}

		// Token: 0x0600539D RID: 21405 RVA: 0x001AFE6E File Offset: 0x001AE06E
		public void SessionRestart(string chatId, string ip, int port)
		{
			this.ChatId = chatId;
			this.chatClient_0.Reconnect(ip, port);
		}

		// Token: 0x0600539E RID: 21406 RVA: 0x003D8D60 File Offset: 0x003D6F60
		public void SessionStop()
		{
			if (this.socialNetworkClass != null)
			{
				this.socialNetworkClass.GDelegate33_0 = null;
				if (this.dialogueClass != null)
				{
					this.socialNetworkClass.RemoveDialogue(this.dialogueClass);
				}
				this.socialNetworkClass = null;
			}
			this.dialogueClass = null;
			this.ichatHandle_0 = null;
		}

		// Token: 0x0600539F RID: 21407 RVA: 0x003D8DB0 File Offset: 0x003D6FB0
		public void method_0(Result<IChatHandle, ChatInfo> result)
		{
			if (this.socialNetworkClass == null)
			{
				if (result.Succeed)
				{
					Debug.LogError("IChatHandle created in closed ChatController");
				}
				return;
			}
			if (result.Succeed)
			{
				this.method_1(result);
				return;
			}
			Debug.LogError(result.Error);
			this.ChatId = null;
			this.chatClient_0.Session.Start(this, new Callback<IChatHandle, ChatInfo>(this.method_0));
		}

		// Token: 0x060053A0 RID: 21408 RVA: 0x003D8E1C File Offset: 0x003D701C
		public void method_1(Result<IChatHandle, ChatInfo> result)
		{
			this.socialNetworkClass.GDelegate33_0 = new GDelegate33(this.method_2);
			this.ichatHandle_0 = result.Value0;
			ChatInfo value = result.Value1;
			UpdatableChatMember[] users = value.Members.Select(new Func<ChatRoomMember, UpdatableChatMember>(ChatController.Class755.class755_0.method_0)).ToArray<UpdatableChatMember>();
			GClass1059 roomInformation = new GClass1059
			{
				type = 9,
				Id = value.Id,
				Name = value.Name,
				@new = 0,
				attachmentsNew = 0,
				pinned = true,
				message = new ChatMessageClass
				{
					LocalDateTime = EFTDateTimeClass.Now,
					UtcDateTime = EFTDateTimeClass.UtcNow,
					Text = "",
					Type = EMessageType.UserMessage,
					_id = Guid.NewGuid().ToString()
				},
				Users = users
			};
			this.dialogueClass = this.socialNetworkClass.CreateDialogue(roomInformation, true);
		}

		// Token: 0x060053A1 RID: 21409 RVA: 0x003D8F28 File Offset: 0x003D7128
		public void method_2(ChatMessageClass message, ChatMessageClass replayToMessage, Action callback)
		{
			if (this.ichatHandle_0 == null)
			{
				Debug.LogError("Invalid chat pointer");
				return;
			}
			if (replayToMessage != null)
			{
				this.ichatHandle_0.Replay(message.Text, replayToMessage._id);
				return;
			}
			this.ichatHandle_0.Send(message.Text);
		}

		// Token: 0x060053A2 RID: 21410 RVA: 0x003D8F74 File Offset: 0x003D7174
		public void Receive(Message message)
		{
			ChatController.Class756 @class = new ChatController.Class756();
			@class.message = message;
			ChatMessageClass chatMessageClass = new ChatMessageClass();
			chatMessageClass.LocalDateTime = EFTDateTimeClass.Now;
			chatMessageClass.UtcDateTime = EFTDateTimeClass.UtcNow;
			chatMessageClass.Text = @class.message.Text;
			chatMessageClass.Type = EMessageType.UserMessage;
			chatMessageClass._id = @class.message.Id;
			chatMessageClass.Member = this.dialogueClass.ActiveUsers.Where(new Func<UpdatableChatMember, bool>(ChatController.Class755.class755_0.method_2)).SingleOrDefault(new Func<UpdatableChatMember, bool>(@class.method_0));
			ChatMessageClass message2 = chatMessageClass;
			this.socialNetworkClass.DisplayMessage(message2, this.dialogueClass);
		}

		// Token: 0x060053A3 RID: 21411 RVA: 0x003D902C File Offset: 0x003D722C
		public void ReceiveReplay(Message message, Message replayMessage)
		{
			ChatController.Class757 @class = new ChatController.Class757();
			@class.replayMessage = replayMessage;
			@class.message = message;
			if (this.dialogueClass == null)
			{
				return;
			}
			ChatMessageClass chatMessageClass = new ChatMessageClass();
			chatMessageClass.LocalDateTime = EFTDateTimeClass.Now;
			chatMessageClass.UtcDateTime = EFTDateTimeClass.UtcNow;
			chatMessageClass.Text = @class.replayMessage.Text;
			chatMessageClass.Type = EMessageType.UserMessage;
			chatMessageClass.Member = this.dialogueClass.SessionMentionedUsers.Where(new Func<UpdatableChatMember, bool>(ChatController.Class755.class755_0.method_3)).FirstOrDefault(new Func<UpdatableChatMember, bool>(@class.method_0));
			chatMessageClass._id = @class.replayMessage.Id;
			ChatMessageClass replyTo = chatMessageClass;
			ChatMessageClass chatMessageClass2 = new ChatMessageClass();
			chatMessageClass2.LocalDateTime = EFTDateTimeClass.Now;
			chatMessageClass2.UtcDateTime = EFTDateTimeClass.UtcNow;
			chatMessageClass2.Text = @class.message.Text;
			chatMessageClass2.Type = EMessageType.UserMessage;
			chatMessageClass2._id = @class.message.Id;
			chatMessageClass2.Member = this.dialogueClass.ActiveUsers.Where(new Func<UpdatableChatMember, bool>(ChatController.Class755.class755_0.method_4)).FirstOrDefault(new Func<UpdatableChatMember, bool>(@class.method_1));
			chatMessageClass2.ReplyTo = replyTo;
			ChatMessageClass message2 = chatMessageClass2;
			this.socialNetworkClass.DisplayMessage(message2, this.dialogueClass);
		}

		// Token: 0x060053A4 RID: 21412 RVA: 0x001AFE84 File Offset: 0x001AE084
		public void Drop()
		{
			this.SessionStop();
		}

		// Token: 0x060053A5 RID: 21413 RVA: 0x003D9188 File Offset: 0x003D7388
		public void Add(ChatRoomMember[] members)
		{
			if (this.dialogueClass == null)
			{
				return;
			}
			if (this.dialogueClass.ActiveUsers == null)
			{
				Debug.LogError("ChatController.Add _dialogue.ActiveUsers == null");
				return;
			}
			if (this.dialogueClass.SessionMentionedUsers == null)
			{
				Debug.LogError("ChatController.Add _dialogue.SessionMentionedUsers == null");
				return;
			}
			if (members == null)
			{
				Debug.LogError("ChatController.Add members == null");
				return;
			}
			for (int i = 0; i < members.Length; i++)
			{
				ChatController.Class758 @class = new ChatController.Class758();
				@class.member = members[i];
				if (@class.member == null)
				{
					Debug.LogError("ChatController.Add members.member == null");
				}
				else
				{
					UpdatableChatMember updatableChatMember = UpdatableChatMember.FindOrCreate(@class.member.Id, new Func<string, UpdatableChatMember>(@class.method_0));
					if (!this.dialogueClass.ActiveUsers.Contains(updatableChatMember))
					{
						this.dialogueClass.ActiveUsers.Add(updatableChatMember);
					}
					if (this.dialogueClass.SessionMentionedUsers.Contains(updatableChatMember))
					{
						this.dialogueClass.SessionMentionedUsers.Remove(updatableChatMember);
					}
					this.dialogueClass.SessionMentionedUsers.AddLast(updatableChatMember);
				}
			}
		}

		// Token: 0x060053A6 RID: 21414 RVA: 0x003D9290 File Offset: 0x003D7490
		public void Remove(string[] members)
		{
			ChatController.Class759 @class = new ChatController.Class759();
			@class.members = members;
			if (this.dialogueClass == null)
			{
				return;
			}
			foreach (UpdatableChatMember existingItem in this.dialogueClass.ActiveUsers.Where(new Func<UpdatableChatMember, bool>(ChatController.Class755.class755_0.method_5)).Where(new Func<UpdatableChatMember, bool>(@class.method_0)).ToArray<UpdatableChatMember>())
			{
				this.dialogueClass.ActiveUsers.Remove(existingItem);
			}
		}

		// Token: 0x060053A7 RID: 21415 RVA: 0x003D9320 File Offset: 0x003D7520
		public void SetBanned(string memberId, DateTime toDateTime)
		{
			ChatController.Class760 @class = new ChatController.Class760();
			@class.memberId = memberId;
			this.socialNetworkClass.SetBannedPlayerStatus(this.dialogueClass.ActiveUsers.Where(new Func<UpdatableChatMember, bool>(ChatController.Class755.class755_0.method_6)).FirstOrDefault(new Func<UpdatableChatMember, bool>(@class.method_0)), toDateTime);
		}

		// Token: 0x060053A8 RID: 21416 RVA: 0x003D9388 File Offset: 0x003D7588
		public void SetUnbanned(string memberId)
		{
			ChatController.Class761 @class = new ChatController.Class761();
			@class.memberId = memberId;
			this.socialNetworkClass.SetUnbannedPlayerStatus(this.dialogueClass.ActiveUsers.Where(new Func<UpdatableChatMember, bool>(ChatController.Class755.class755_0.method_7)).FirstOrDefault(new Func<UpdatableChatMember, bool>(@class.method_0)));
		}

		// Token: 0x060053A9 RID: 21417 RVA: 0x003D93F0 File Offset: 0x003D75F0
		public void OnDestroy()
		{
			IChatHandle chatHandle = Interlocked.Exchange<IChatHandle>(ref this.ichatHandle_0, null);
			if (chatHandle != null)
			{
				chatHandle.Close(new Action(ChatController.Class755.class755_0.method_8));
			}
		}

		// Token: 0x04004A06 RID: 18950
		private ChatClient chatClient_0;

		// Token: 0x04004A07 RID: 18951
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x04004A08 RID: 18952
		private IChatHandle ichatHandle_0;

		// Token: 0x04004A09 RID: 18953
		private DialogueClass dialogueClass;

		// Token: 0x04004A0A RID: 18954
		[CompilerGenerated]
		private string string_0;

		// Token: 0x0200265D RID: 9821
		[CompilerGenerated]
		[Serializable]
		public class Class755
		{
			// Token: 0x0601195C RID: 72028 RVA: 0x00236FF9 File Offset: 0x002351F9
			public UpdatableChatMember method_0(ChatRoomMember info)
			{
				UpdatableChatMember updatableChatMember = UpdatableChatMember.FindOrCreate(info.Id, new Func<string, UpdatableChatMember>(ChatController.Class755.class755_0.method_1));
				updatableChatMember.UpdateFromChatMember(info);
				return updatableChatMember;
			}

			// Token: 0x0601195D RID: 72029 RVA: 0x0023702C File Offset: 0x0023522C
			public UpdatableChatMember method_1(string id)
			{
				return new UpdatableChatMember(id);
			}

			// Token: 0x0601195E RID: 72030 RVA: 0x00237034 File Offset: 0x00235234
			public bool method_2(UpdatableChatMember x)
			{
				return x != null;
			}

			// Token: 0x0601195F RID: 72031 RVA: 0x0023703A File Offset: 0x0023523A
			public bool method_3(UpdatableChatMember x)
			{
				return x != null;
			}

			// Token: 0x06011960 RID: 72032 RVA: 0x00237040 File Offset: 0x00235240
			public bool method_4(UpdatableChatMember x)
			{
				return x != null;
			}

			// Token: 0x06011961 RID: 72033 RVA: 0x00237046 File Offset: 0x00235246
			public bool method_5(UpdatableChatMember x)
			{
				return x != null;
			}

			// Token: 0x06011962 RID: 72034 RVA: 0x0023704C File Offset: 0x0023524C
			public bool method_6(UpdatableChatMember x)
			{
				return x != null;
			}

			// Token: 0x06011963 RID: 72035 RVA: 0x00237052 File Offset: 0x00235252
			public bool method_7(UpdatableChatMember x)
			{
				return x != null;
			}

			// Token: 0x06011964 RID: 72036 RVA: 0x00237058 File Offset: 0x00235258
			public void method_8()
			{
			}

			// Token: 0x0400E06B RID: 57451
			public static readonly ChatController.Class755 class755_0 = new ChatController.Class755();

			// Token: 0x0400E06C RID: 57452
			public static Func<string, UpdatableChatMember> func_0;

			// Token: 0x0400E06D RID: 57453
			public static Func<ChatRoomMember, UpdatableChatMember> func_1;

			// Token: 0x0400E06E RID: 57454
			public static Func<UpdatableChatMember, bool> func_2;

			// Token: 0x0400E06F RID: 57455
			public static Func<UpdatableChatMember, bool> func_3;

			// Token: 0x0400E070 RID: 57456
			public static Func<UpdatableChatMember, bool> func_4;

			// Token: 0x0400E071 RID: 57457
			public static Func<UpdatableChatMember, bool> func_5;

			// Token: 0x0400E072 RID: 57458
			public static Func<UpdatableChatMember, bool> func_6;

			// Token: 0x0400E073 RID: 57459
			public static Func<UpdatableChatMember, bool> func_7;

			// Token: 0x0400E074 RID: 57460
			public static Action action_0;
		}

		// Token: 0x0200265E RID: 9822
		[CompilerGenerated]
		public class Class756
		{
			// Token: 0x06011966 RID: 72038 RVA: 0x00237062 File Offset: 0x00235262
			public bool method_0(UpdatableChatMember member)
			{
				return member.Id == this.message.SenderId;
			}

			// Token: 0x0400E075 RID: 57461
			public Message message;
		}

		// Token: 0x0200265F RID: 9823
		[CompilerGenerated]
		public class Class757
		{
			// Token: 0x06011968 RID: 72040 RVA: 0x00237082 File Offset: 0x00235282
			public bool method_0(UpdatableChatMember member)
			{
				return member.Id == this.replayMessage.SenderId;
			}

			// Token: 0x06011969 RID: 72041 RVA: 0x0023709A File Offset: 0x0023529A
			public bool method_1(UpdatableChatMember member)
			{
				return member.Id == this.message.SenderId;
			}

			// Token: 0x0400E076 RID: 57462
			public Message replayMessage;

			// Token: 0x0400E077 RID: 57463
			public Message message;
		}

		// Token: 0x02002660 RID: 9824
		[CompilerGenerated]
		public class Class758
		{
			// Token: 0x0601196B RID: 72043 RVA: 0x002370BA File Offset: 0x002352BA
			public UpdatableChatMember method_0(string id)
			{
				UpdatableChatMember updatableChatMember = new UpdatableChatMember(id);
				updatableChatMember.UpdateFromChatMember(this.member);
				return updatableChatMember;
			}

			// Token: 0x0400E078 RID: 57464
			public ChatRoomMember member;
		}

		// Token: 0x02002661 RID: 9825
		[CompilerGenerated]
		public class Class759
		{
			// Token: 0x0601196D RID: 72045 RVA: 0x002370D6 File Offset: 0x002352D6
			public bool method_0(UpdatableChatMember member)
			{
				return this.members.Contains(member.Id);
			}

			// Token: 0x0400E079 RID: 57465
			public string[] members;
		}

		// Token: 0x02002662 RID: 9826
		[CompilerGenerated]
		public class Class760
		{
			// Token: 0x0601196F RID: 72047 RVA: 0x002370F1 File Offset: 0x002352F1
			public bool method_0(UpdatableChatMember x)
			{
				return x.Id == this.memberId;
			}

			// Token: 0x0400E07A RID: 57466
			public string memberId;
		}

		// Token: 0x02002663 RID: 9827
		[CompilerGenerated]
		public class Class761
		{
			// Token: 0x06011971 RID: 72049 RVA: 0x0023710C File Offset: 0x0023530C
			public bool method_0(UpdatableChatMember x)
			{
				return x.Id == this.memberId;
			}

			// Token: 0x0400E07B RID: 57467
			public string memberId;
		}
	}
}
