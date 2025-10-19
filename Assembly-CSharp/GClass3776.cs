using System;
using System.Runtime.CompilerServices;
using Communications;
using EFT.UI;

// Token: 0x02001E11 RID: 7697
public class GClass3776 : GClass3775
{
	// Token: 0x17002851 RID: 10321
	// (get) Token: 0x0600EC56 RID: 60502 RVA: 0x002162A7 File Offset: 0x002144A7
	public override bool HasIcons
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600EC57 RID: 60503 RVA: 0x005C1488 File Offset: 0x005BF688
	public GClass3776(SocialNetworkClass social)
	{
		GClass3776.Class2869 @class = new GClass3776.Class2869();
		base..ctor(ItemUiContext.Instance);
		@class.gclass3776_0 = this;
		@class.loadingLocalized = "Loading...".Localized(null);
		base.method_2("LoadingId", @class.loadingLocalized, new Action(GClass3776.Class2868.class2868_0.method_0), null);
		social.GetChatServersList(new Action<ChatServerClass[]>(@class.method_0));
	}

	// Token: 0x0400B3B8 RID: 46008
	[NonSerialized]
	public const string String_0 = "Loading...";

	// Token: 0x020034A2 RID: 13474
	[CompilerGenerated]
	[Serializable]
	public class Class2868
	{
		// Token: 0x06014C2E RID: 85038 RVA: 0x00259550 File Offset: 0x00257750
		public void method_0()
		{
		}

		// Token: 0x0401173F RID: 71487
		public static readonly GClass3776.Class2868 class2868_0 = new GClass3776.Class2868();

		// Token: 0x04011740 RID: 71488
		public static Action action_0;
	}

	// Token: 0x020034A3 RID: 13475
	[CompilerGenerated]
	public class Class2869
	{
		// Token: 0x06014C30 RID: 85040 RVA: 0x006FBD8C File Offset: 0x006F9F8C
		public void method_0(ChatServerClass[] serversList)
		{
			GClass3776.Class2870 @class = new GClass3776.Class2870();
			this.gclass3776_0.method_3(this.loadingLocalized);
			if (!MonoBehaviourSingleton<ChatClient>.Instantiated)
			{
				this.gclass3776_0.method_0();
				return;
			}
			@class.chatClient = MonoBehaviourSingleton<ChatClient>.Instance;
			foreach (ChatServerClass chatServerClass in serversList)
			{
				GClass3776.Class2871 class2 = new GClass3776.Class2871();
				class2.class2870_0 = @class;
				class2.ip = chatServerClass.Ip;
				class2.port = chatServerClass.Port;
				foreach (GClass1051 gclass in chatServerClass.Chats)
				{
					GClass3776.Class2872 class3 = new GClass3776.Class2872();
					class3.class2871_0 = class2;
					class3.chatId = gclass.Id;
					this.gclass3776_0.method_2(chatServerClass.RegistrationId.ToString(), chatServerClass.RegistrationId.ToString() + " #" + gclass.Id, new Action(class3.method_0), null);
				}
			}
			this.gclass3776_0.method_0();
		}

		// Token: 0x04011741 RID: 71489
		public GClass3776 gclass3776_0;

		// Token: 0x04011742 RID: 71490
		public string loadingLocalized;
	}

	// Token: 0x020034A4 RID: 13476
	[CompilerGenerated]
	public class Class2870
	{
		// Token: 0x04011743 RID: 71491
		public ChatClient chatClient;
	}

	// Token: 0x020034A5 RID: 13477
	[CompilerGenerated]
	public class Class2871
	{
		// Token: 0x04011744 RID: 71492
		public string ip;

		// Token: 0x04011745 RID: 71493
		public int port;

		// Token: 0x04011746 RID: 71494
		public GClass3776.Class2870 class2870_0;
	}

	// Token: 0x020034A6 RID: 13478
	[CompilerGenerated]
	public class Class2872
	{
		// Token: 0x06014C34 RID: 85044 RVA: 0x00259572 File Offset: 0x00257772
		public void method_0()
		{
			this.class2871_0.class2870_0.chatClient.ChatController.SessionRestart(this.chatId, this.class2871_0.ip, this.class2871_0.port);
		}

		// Token: 0x04011747 RID: 71495
		public string chatId;

		// Token: 0x04011748 RID: 71496
		public GClass3776.Class2871 class2871_0;
	}
}
