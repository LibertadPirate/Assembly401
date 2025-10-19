using System;
using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using ChatShared;
using Comfort.Common;
using Comfort.Communication;
using Comfort.Net;
using UnityEngine;

namespace Communications
{
	// Token: 0x02000A03 RID: 2563
	public class ChatClient : MonoBehaviourSingleton<ChatClient>, IUnityScheduller
	{
		// Token: 0x06005382 RID: 21378 RVA: 0x003D89C4 File Offset: 0x003D6BC4
		public static ChatClient smethod_0(string versionId, GameObject gameObject = null, CommunicatorFactory communicatorFactory = null)
		{
			if (gameObject == null)
			{
				gameObject = new GameObject("GlobalChatClient");
			}
			ChatClient chatClient = gameObject.AddComponent<ChatClient>();
			chatClient.string_0 = versionId;
			chatClient.ChatController = ChatController.Create(chatClient);
			if (communicatorFactory == null)
			{
				communicatorFactory = GClass1049.Create(new Action<string>(chatClient.method_9));
			}
			chatClient.icommunicator_0 = communicatorFactory.CreateCommunicator(new Action<string>(chatClient.method_9));
			chatClient.itcpClient_0 = TcpClientFactory.CreateClient(new ConnectionAcceptor(chatClient.method_5), chatClient, false);
			chatClient.itcpClient_0.StatusChangedEvent += chatClient.method_7;
			return chatClient;
		}

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06005383 RID: 21379 RVA: 0x001AFCF1 File Offset: 0x001ADEF1
		// (set) Token: 0x06005384 RID: 21380 RVA: 0x001AFCF9 File Offset: 0x001ADEF9
		public IChatsSession Session { get; set; }

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x06005385 RID: 21381 RVA: 0x001AFD02 File Offset: 0x001ADF02
		// (set) Token: 0x06005386 RID: 21382 RVA: 0x001AFD0A File Offset: 0x001ADF0A
		public ChatController ChatController { get; set; }

		// Token: 0x140000FF RID: 255
		// (add) Token: 0x06005387 RID: 21383 RVA: 0x003D8A64 File Offset: 0x003D6C64
		// (remove) Token: 0x06005388 RID: 21384 RVA: 0x003D8A9C File Offset: 0x003D6C9C
		public event Action Event
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06005389 RID: 21385 RVA: 0x001AFD13 File Offset: 0x001ADF13
		public void method_0(ISession backEndSession)
		{
			this.iSession = backEndSession;
			if (!string.IsNullOrEmpty(this.string_1))
			{
				this.method_4();
				return;
			}
			this.iSession.GetChatServers(this.string_0, new Callback<ChatServerClass[]>(this.method_2));
		}

		// Token: 0x0600538A RID: 21386 RVA: 0x001AFD4D File Offset: 0x001ADF4D
		public void method_1()
		{
			this.itcpClient_0.Disconnect();
			this.iSession = null;
		}

		// Token: 0x0600538B RID: 21387 RVA: 0x003D8AD4 File Offset: 0x003D6CD4
		public void method_2(Result<ChatServerClass[]> result)
		{
			if (this.iSession == null)
			{
				return;
			}
			if (result.Succeed && result.Value.Length != 0)
			{
				ChatServerClass chatServerClass = result.Value.OrderByDescending(new Func<ChatServerClass, DateTime>(ChatClient.Class752.class752_0.method_0)).First<ChatServerClass>();
				this.string_1 = string.Format("{0}:{1}", chatServerClass.Ip, chatServerClass.Port);
				this.method_4();
				return;
			}
			base.StartCoroutine(this.method_8());
		}

		// Token: 0x0600538C RID: 21388 RVA: 0x001AFD61 File Offset: 0x001ADF61
		public void Reconnect(string ip, int port)
		{
			this.string_1 = string.Format("{0}:{1}", ip, port);
			this.ChatController.SessionStop();
			this.itcpClient_0.Disconnect();
			base.StartCoroutine(this.method_3());
		}

		// Token: 0x0600538D RID: 21389 RVA: 0x001AFD9D File Offset: 0x001ADF9D
		public IEnumerator method_3()
		{
			ChatClient.Class753 @class = new ChatClient.Class753(0);
			@class.chatClient_0 = this;
			return @class;
		}

		// Token: 0x0600538E RID: 21390 RVA: 0x003D8B64 File Offset: 0x003D6D64
		public void method_4()
		{
			Debug.Log("ChatClient connecting to:" + this.string_1);
			string phpSessionId = this.iSession.GetPhpSessionId();
			Status status = this.itcpClient_0.Status;
			if (status != Status.Disconnected)
			{
				if (status != Status.ConnectingTimeout)
				{
					Debug.Log("Invalid connection status:" + status.ToString());
					return;
				}
			}
			this.itcpClient_0.Connect(this.string_1, phpSessionId, this.string_0, TimeSpan.FromSeconds(30.0), TimeSpan.FromSeconds(30.0));
		}

		// Token: 0x0600538F RID: 21391 RVA: 0x003D8BF8 File Offset: 0x003D6DF8
		public void method_5(IConnection connection)
		{
			this.int_0 = 0;
			Debug.Log("ChatClient OnConnect begin");
			if (this.iSession == null)
			{
				connection.Close(Comfort.Net.ErrorCode.Disconnected);
				Debug.Log("ChatClient OnConnect failed");
				return;
			}
			connection.ClosedEvent += this.method_10;
			this.icommunicator_0.Connection = connection;
			Debug.Log("ChatClient OnConnect succeed");
			this.Session = this.icommunicator_0.Get<IChatsSession>();
			this.ChatController.SessionStart(this.iSession.SocialNetwork);
		}

		// Token: 0x06005390 RID: 21392 RVA: 0x001AFDAC File Offset: 0x001ADFAC
		public void method_6(ConnectionStateChangedEventArgs args)
		{
			Debug.Log("ConnectionClosedEventArgs ErrorCode:" + args.ErrorCode.ToString());
			this.ChatController.SessionStop();
			this.Session = null;
		}

		// Token: 0x06005391 RID: 21393 RVA: 0x003D8C80 File Offset: 0x003D6E80
		public void method_7(StatusChangedEventArgs args)
		{
			Debug.Log(string.Format("Client dateTime:{0} OnStatusChangedEvent State:{1}  ErrorCode:{2} StatusOld:{3}", new object[]
			{
				EFTDateTimeClass.UtcNow,
				args.Status,
				args.ErrorCode,
				args.StatusOld
			}));
			if (args.Status == Status.ConnectingTimeout)
			{
				this.icommunicator_0.Connection = null;
				base.StartCoroutine(this.method_8());
			}
		}

		// Token: 0x06005392 RID: 21394 RVA: 0x001AFDE0 File Offset: 0x001ADFE0
		public IEnumerator method_8()
		{
			ChatClient.Class754 @class = new ChatClient.Class754(0);
			@class.chatClient_0 = this;
			return @class;
		}

		// Token: 0x06005393 RID: 21395 RVA: 0x001AFDEF File Offset: 0x001ADFEF
		public void method_9(string error)
		{
			Debug.LogError(error);
			this.method_1();
		}

		// Token: 0x06005394 RID: 21396 RVA: 0x001AFDFD File Offset: 0x001ADFFD
		public void FixedUpdate()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x06005395 RID: 21397 RVA: 0x001AFE0F File Offset: 0x001AE00F
		public override void OnDestroy()
		{
			this.iSession = null;
			ITcpClient tcpClient = this.itcpClient_0;
			if (tcpClient != null)
			{
				tcpClient.Destroy();
			}
			base.OnDestroy();
		}

		// Token: 0x06005397 RID: 21399 RVA: 0x001AFE37 File Offset: 0x001AE037
		public new Coroutine StartCoroutine(IEnumerator enumerator)
		{
			return base.StartCoroutine(enumerator);
		}

		// Token: 0x06005398 RID: 21400 RVA: 0x001AFE40 File Offset: 0x001AE040
		[CompilerGenerated]
		public void method_10(object sender, ConnectionClosedEventArgs e)
		{
			this.method_6(e);
		}

		// Token: 0x040049FD RID: 18941
		private string string_0;

		// Token: 0x040049FE RID: 18942
		private ICommunicator icommunicator_0;

		// Token: 0x040049FF RID: 18943
		private ITcpClient itcpClient_0;

		// Token: 0x04004A00 RID: 18944
		private ISession iSession;

		// Token: 0x04004A01 RID: 18945
		private string string_1;

		// Token: 0x04004A02 RID: 18946
		private int int_0;

		// Token: 0x04004A03 RID: 18947
		[CompilerGenerated]
		private IChatsSession ichatsSession_0;

		// Token: 0x04004A04 RID: 18948
		[CompilerGenerated]
		private ChatController chatController_0;

		// Token: 0x04004A05 RID: 18949
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0200265A RID: 9818
		[CompilerGenerated]
		[Serializable]
		public class Class752
		{
			// Token: 0x0601194D RID: 72013 RVA: 0x00236F8D File Offset: 0x0023518D
			public DateTime method_0(ChatServerClass item)
			{
				return item.DateTime;
			}

			// Token: 0x0400E063 RID: 57443
			public static readonly ChatClient.Class752 class752_0 = new ChatClient.Class752();

			// Token: 0x0400E064 RID: 57444
			public static Func<ChatServerClass, DateTime> func_0;
		}
	}
}
