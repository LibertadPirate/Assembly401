using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Communications;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020014B3 RID: 5299
public class NotificationManagerClass
{
	// Token: 0x17001970 RID: 6512
	// (get) Token: 0x0600A9FC RID: 43516 RVA: 0x001E924C File Offset: 0x001E744C
	// (set) Token: 0x0600A9FD RID: 43517 RVA: 0x001E9254 File Offset: 0x001E7454
	public bool Boolean_0 { get; set; }

	// Token: 0x17001971 RID: 6513
	// (get) Token: 0x0600A9FE RID: 43518 RVA: 0x001E925D File Offset: 0x001E745D
	// (set) Token: 0x0600A9FF RID: 43519 RVA: 0x001E9265 File Offset: 0x001E7465
	public bool Boolean_1 { get; set; }

	// Token: 0x1400028D RID: 653
	// (add) Token: 0x0600AA00 RID: 43520 RVA: 0x004FCBEC File Offset: 0x004FADEC
	// (remove) Token: 0x0600AA01 RID: 43521 RVA: 0x004FCC24 File Offset: 0x004FAE24
	public event Action<NotificationAbstractClass> OnNotificationReceived
	{
		[CompilerGenerated]
		add
		{
			Action<NotificationAbstractClass> action = this.action_0;
			Action<NotificationAbstractClass> action2;
			do
			{
				action2 = action;
				Action<NotificationAbstractClass> value2 = (Action<NotificationAbstractClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<NotificationAbstractClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<NotificationAbstractClass> action = this.action_0;
			Action<NotificationAbstractClass> action2;
			do
			{
				action2 = action;
				Action<NotificationAbstractClass> value2 = (Action<NotificationAbstractClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<NotificationAbstractClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600AA02 RID: 43522 RVA: 0x004FCC5C File Offset: 0x004FAE5C
	public void Activate(IBackEndSession backEndSession, ENotificationTransportType transportType)
	{
		if (this.Boolean_0)
		{
			throw new InvalidOperationException("Activate");
		}
		if (this.Boolean_1)
		{
			throw new InvalidOperationException("Activate");
		}
		this.IBackEndSession = backEndSession;
		this.method_1(transportType);
		this.Boolean_0 = true;
		this.Class2050_0.Reset();
		this.method_10();
	}

	// Token: 0x0600AA03 RID: 43523 RVA: 0x004FCCB8 File Offset: 0x004FAEB8
	public void Activate()
	{
		if (this.Boolean_0)
		{
			throw new InvalidOperationException("Activate");
		}
		if (this.Boolean_1)
		{
			throw new InvalidOperationException("Activate");
		}
		if (this.IBackEndSession == null)
		{
			throw new InvalidOperationException("Activate");
		}
		if (this.IConnectionHandler == null)
		{
			throw new InvalidOperationException("Activate");
		}
		this.Boolean_0 = true;
		this.Class2050_0.Reset();
		this.method_2();
	}

	// Token: 0x0600AA04 RID: 43524 RVA: 0x001E926E File Offset: 0x001E746E
	public void Deactivate()
	{
		NotificationManagerClass.Logger.LogTrace("Notification Manager: Deactivating", Array.Empty<object>());
		this.Boolean_0 = false;
		this.method_3();
	}

	// Token: 0x0600AA05 RID: 43525 RVA: 0x004FCD2C File Offset: 0x004FAF2C
	public void ChangeTransport(ENotificationTransportType transportType)
	{
		if (this.IBackEndSession == null)
		{
			throw new InvalidOperationException("ChangeTransport");
		}
		NotificationManagerClass.Logger.LogInfo(string.Format("{0} ENotificationTransportType:{1}", "ChangeTransport", transportType), Array.Empty<object>());
		if (this.IConnectionHandler != null && this.IConnectionHandler.TransportType == transportType)
		{
			return;
		}
		IConnectionHandler iconnectionHandler = this.IConnectionHandler;
		if (iconnectionHandler != null)
		{
			iconnectionHandler.Close();
		}
		this.method_1(transportType);
		if (this.Boolean_1)
		{
			this.IConnectionHandler.Open(new Action<long, byte[]>(this.method_5), new Action<long, string>(this.method_4));
		}
	}

	// Token: 0x0600AA06 RID: 43526 RVA: 0x004FCDCC File Offset: 0x004FAFCC
	public void method_0(NotificationAbstractClass notification)
	{
		notification.Time = (float)EFTDateTimeClass.UtcNowUnix;
		this.Notifications.Add(notification);
		if (this.Notifications.Count > 100)
		{
			this.Notifications.RemoveRange(0, this.Notifications.Count - 100);
		}
		GClass2482 gclass = notification as GClass2482;
		if (gclass != null)
		{
			this.ProfileChangeNotifications.Add(gclass);
		}
		Action<NotificationAbstractClass> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(notification);
	}

	// Token: 0x0600AA07 RID: 43527 RVA: 0x004FCE44 File Offset: 0x004FB044
	public void method_1(ENotificationTransportType transportType)
	{
		NotificationManagerClass.Logger.LogTrace(string.Format("NotificationManager.RequestCreate transportType:{0}", transportType), Array.Empty<object>());
		IConnectionHandler iconnectionHandler = this.IConnectionHandler;
		IReadOnlyDictionary<string, string> uriParams = (iconnectionHandler != null) ? iconnectionHandler.UriParams : null;
		IConnectionHandler iconnectionHandler2 = this.IConnectionHandler;
		IReadOnlyDictionary<string, string> requestHeaders = (iconnectionHandler2 != null) ? iconnectionHandler2.RequestHeaders : null;
		GClass1437 gclass1437_ = this.Gclass1437_0;
		this.IConnectionHandler = new Class2048((gclass1437_ != null) ? gclass1437_.ws : null, uriParams, requestHeaders);
	}

	// Token: 0x0600AA08 RID: 43528 RVA: 0x004FCEB8 File Offset: 0x004FB0B8
	public void method_2()
	{
		NotificationManagerClass.Logger.LogTrace("NotificationManager.RequestOpen", Array.Empty<object>());
		this.Boolean_1 = true;
		this.Class2051_0.Reset();
		this.String_2 = "default_id";
		string ws = this.Gclass1437_0.ws;
		this.IConnectionHandler.SetUri(ws);
		this.IConnectionHandler.SetUriParam("last_id", this.String_2);
		this.IConnectionHandler.SetRequestHeader("Content-Type", "application/octet-stream");
		this.IConnectionHandler.Open(new Action<long, byte[]>(this.method_5), new Action<long, string>(this.method_4));
	}

	// Token: 0x0600AA09 RID: 43529 RVA: 0x001E9291 File Offset: 0x001E7491
	public void method_3()
	{
		NotificationManagerClass.Logger.LogTrace("NotificationManager.RequestClose", Array.Empty<object>());
		this.Boolean_1 = false;
		IConnectionHandler iconnectionHandler = this.IConnectionHandler;
		if (iconnectionHandler == null)
		{
			return;
		}
		iconnectionHandler.Close();
	}

	// Token: 0x0600AA0A RID: 43530 RVA: 0x004FCF5C File Offset: 0x004FB15C
	public void method_4(long responseCode, string message)
	{
		if (!this.Boolean_1)
		{
			NotificationManagerClass.Logger.LogTrace("NotificationManager: Error processing - aborted due to Opened == false, response code: {0}", new object[]
			{
				responseCode
			});
			return;
		}
		string format = "long polling request finished error: " + message;
		if (responseCode == 0L && message == null && this.IConnectionHandler != null && this.IConnectionHandler.TransportType == ENotificationTransportType.WebSocket)
		{
			NotificationManagerClass.Logger.LogInfo(format, Array.Empty<object>());
		}
		else
		{
			NotificationManagerClass.Logger.LogError(format, Array.Empty<object>());
		}
		this.method_8(responseCode);
	}

	// Token: 0x0600AA0B RID: 43531 RVA: 0x001E92BE File Offset: 0x001E74BE
	public void method_5(long responseCode, byte[] bytes)
	{
		if (!this.Boolean_1)
		{
			return;
		}
		if (this.Class2051_0.method_1(true))
		{
			this.Deactivate();
			return;
		}
		if (responseCode == 200L)
		{
			this.method_6(bytes);
			return;
		}
		this.method_8(responseCode);
	}

	// Token: 0x0600AA0C RID: 43532 RVA: 0x004FCFE4 File Offset: 0x004FB1E4
	public void method_6(byte[] bytes)
	{
		string text = Encoding.UTF8.GetString(bytes).Trim();
		NotificationManagerClass.Logger.LogTrace("notification manager received message: " + text, Array.Empty<object>());
		foreach (string message in text.Split('\n', StringSplitOptions.None))
		{
			switch (this.method_7(message))
			{
			case NotificationManagerClass.EProcessError.None:
				this.Class2050_0.Reset();
				break;
			case NotificationManagerClass.EProcessError.ParseError:
			case NotificationManagerClass.EProcessError.NotificationCreateFailed:
				NotificationManagerClass.Logger.LogError("Notification message queue canceled, all response:\n" + text, Array.Empty<object>());
				this.method_9(false);
				break;
			case NotificationManagerClass.EProcessError.ChannelDeleted:
				if (!this.IBackEndSession.Destroyed)
				{
					this.Class2050_0.Reset();
					this.method_9(false);
				}
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
	}

	// Token: 0x0600AA0D RID: 43533 RVA: 0x004FD0B4 File Offset: 0x004FB2B4
	public NotificationManagerClass.EProcessError method_7(string message)
	{
		NotificationManagerClass.Logger.LogTrace("NotificationManager.ProcessMessage | message '" + message + "'", Array.Empty<object>());
		NotificationManagerClass.EProcessError result;
		try
		{
			if (message.Trim().ToLower() == "channel deleted")
			{
				result = NotificationManagerClass.EProcessError.ChannelDeleted;
			}
			else
			{
				GClass2479 gclass = message.ParseJsonTo(Array.Empty<JsonConverter>());
				GClass846 data = message.ParseJsonTo(Array.Empty<JsonConverter>());
				NotificationManagerClass.Logger.LogTrace(string.Format("{0} | responseMap type:'{1}', eventId: {2}", "NotificationManager.ProcessMessage", gclass.Type, gclass.EventId), Array.Empty<object>());
				this.String_2 = gclass.EventId;
				this.IConnectionHandler.SetUriParam("last_id", this.String_2);
				if (this.EnotificationType_0.Contains(gclass.Type))
				{
					NotificationManagerClass.Logger.LogInfo(string.Format("{0} | Received Service Notifications {1}", "NotificationManager.ProcessMessage", gclass.Type), Array.Empty<object>());
					result = ((gclass.Type == ENotificationType.ChannelDeleted) ? NotificationManagerClass.EProcessError.ChannelDeleted : NotificationManagerClass.EProcessError.None);
				}
				else
				{
					NotificationAbstractClass notificationAbstractClass = GClass2568.ParseNotificationByType(gclass.Type, data);
					if (notificationAbstractClass != null)
					{
						NotificationManagerClass.Logger.LogInfo(string.Format("{0} | Received notification: {1}", "NotificationManager.ProcessMessage", notificationAbstractClass), Array.Empty<object>());
						this.method_0(notificationAbstractClass);
						result = NotificationManagerClass.EProcessError.None;
					}
					else
					{
						NotificationManagerClass.Logger.LogInfo("NotificationManager.ProcessMessage | notification is null - NotificationCreateFailed will be returned", Array.Empty<object>());
						result = NotificationManagerClass.EProcessError.NotificationCreateFailed;
					}
				}
			}
		}
		catch (Exception arg)
		{
			NotificationManagerClass.Logger.LogError(string.Format("{0} | Exception: {1}", "NotificationManager.ProcessMessage", arg), Array.Empty<object>());
			result = NotificationManagerClass.EProcessError.ParseError;
		}
		return result;
	}

	// Token: 0x0600AA0E RID: 43534 RVA: 0x004FD248 File Offset: 0x004FB448
	public void method_8(long responseCode)
	{
		if (this.Long_0.Contains(responseCode))
		{
			NotificationManagerClass.Logger.LogInfo(string.Format("Reconnecting notification manager by code: {0}", responseCode), Array.Empty<object>());
			return;
		}
		if (this.Long_1.Contains(responseCode))
		{
			NotificationManagerClass.Logger.LogInfo(string.Format("Requesting new notifications links by code: {0}", responseCode), Array.Empty<object>());
		}
		else
		{
			NotificationManagerClass.Logger.LogWarn(string.Format("Notification channel has been [dropped] by server error with code: {0}", responseCode), Array.Empty<object>());
		}
		this.method_9(true);
	}

	// Token: 0x0600AA0F RID: 43535 RVA: 0x004FD2D8 File Offset: 0x004FB4D8
	public void method_9(bool withDelay = false)
	{
		NotificationManagerClass.Struct772 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.NotificationManagerClass = this;
		@struct.withDelay = withDelay;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<NotificationManagerClass.Struct772>(ref @struct);
	}

	// Token: 0x0600AA10 RID: 43536 RVA: 0x001E92F9 File Offset: 0x001E74F9
	public void method_10()
	{
		NotificationManagerClass.Logger.LogTrace("Creating new notifier channel", Array.Empty<object>());
		this.IBackEndSession.CreateNotifierChannel(new Callback<GClass1437>(this.method_11));
	}

	// Token: 0x0600AA11 RID: 43537 RVA: 0x001E9326 File Offset: 0x001E7526
	public static void DisplayMessageNotification(string message, ENotificationDurationType duration = ENotificationDurationType.Default, ENotificationIconType iconType = ENotificationIconType.Default, Color? textColor = null)
	{
		NotificationManagerClass.DisplayNotification(new GClass2551(message, duration, iconType, textColor));
	}

	// Token: 0x0600AA12 RID: 43538 RVA: 0x004FD318 File Offset: 0x004FB518
	public static void DisplayWarningNotification(string message, ENotificationDurationType duration = ENotificationDurationType.Default)
	{
		NotificationManagerClass.DisplayMessageNotification(message, duration, ENotificationIconType.Alert, null);
	}

	// Token: 0x0600AA13 RID: 43539 RVA: 0x001E9336 File Offset: 0x001E7536
	public static void DisplaySingletonWarningNotification(string message, ENotificationDurationType duration = ENotificationDurationType.Default)
	{
		NotificationManagerClass.DisplayNotification(new GClass2564(message, duration));
	}

	// Token: 0x0600AA14 RID: 43540 RVA: 0x001E9344 File Offset: 0x001E7544
	public static void DisplaySingletonNotification(string message, ENotificationDurationType duration = ENotificationDurationType.Default)
	{
		NotificationManagerClass.DisplayNotification(new GClass2565(message, duration));
	}

	// Token: 0x0600AA15 RID: 43541 RVA: 0x001E9352 File Offset: 0x001E7552
	public static void DisplayNotification(NotificationAbstractClass notification)
	{
		if (Singleton<NotificationManagerClass>.Instantiated)
		{
			Singleton<NotificationManagerClass>.Instance.method_0(notification);
		}
	}

	// Token: 0x0600AA18 RID: 43544 RVA: 0x004FD3D0 File Offset: 0x004FB5D0
	[CompilerGenerated]
	public void method_11(Result<GClass1437> result)
	{
		NotificationManagerClass.Struct771 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.NotificationManagerClass = this;
		@struct.result = result;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<NotificationManagerClass.Struct771>(ref @struct);
	}

	// Token: 0x04008957 RID: 35159
	public static readonly LoggerClass Logger = new NotificationManagerClass.Class405();

	// Token: 0x04008958 RID: 35160
	[NonSerialized]
	public const int Int_0 = 100;

	// Token: 0x04008959 RID: 35161
	[NonSerialized]
	public const char Char_0 = '\n';

	// Token: 0x0400895A RID: 35162
	[NonSerialized]
	public const string String_0 = "default_id";

	// Token: 0x0400895B RID: 35163
	[NonSerialized]
	public const string String_1 = "channel deleted";

	// Token: 0x0400895C RID: 35164
	[NonSerialized]
	public long[] Long_0 = new long[]
	{
		304L
	};

	// Token: 0x0400895D RID: 35165
	[NonSerialized]
	public long[] Long_1 = new long[]
	{
		403L,
		404L
	};

	// Token: 0x0400895E RID: 35166
	[NonSerialized]
	public ENotificationType[] EnotificationType_0 = new ENotificationType[]
	{
		ENotificationType.Ping,
		ENotificationType.ChannelDeleted
	};

	// Token: 0x0400895F RID: 35167
	[NonSerialized]
	public NotificationManagerClass.Class2051 Class2051_0 = new NotificationManagerClass.Class2051();

	// Token: 0x04008960 RID: 35168
	[NonSerialized]
	public NotificationManagerClass.Class2050 Class2050_0 = new NotificationManagerClass.Class2050();

	// Token: 0x04008961 RID: 35169
	[NonSerialized]
	public string String_2 = "default_id";

	// Token: 0x04008962 RID: 35170
	[NonSerialized]
	public GClass1437 Gclass1437_0;

	// Token: 0x04008963 RID: 35171
	[NonSerialized]
	public IConnectionHandler IConnectionHandler;

	// Token: 0x04008964 RID: 35172
	[NonSerialized]
	public IBackEndSession IBackEndSession;

	// Token: 0x04008965 RID: 35173
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008966 RID: 35174
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04008967 RID: 35175
	public readonly List<GClass2482> ProfileChangeNotifications = new List<GClass2482>();

	// Token: 0x04008968 RID: 35176
	public readonly List<NotificationAbstractClass> Notifications = new List<NotificationAbstractClass>();

	// Token: 0x04008969 RID: 35177
	[CompilerGenerated]
	private Action<NotificationAbstractClass> action_0;

	// Token: 0x02002E96 RID: 11926
	public class Class2050
	{
		// Token: 0x060136A7 RID: 79527 RVA: 0x0024AD62 File Offset: 0x00248F62
		public void Reset()
		{
			this.Int_3 = 0;
		}

		// Token: 0x060136A8 RID: 79528 RVA: 0x006C82B8 File Offset: 0x006C64B8
		public int method_0(bool update = true)
		{
			if (!update)
			{
				return this.Int_3;
			}
			if (this.Int_3 < 60)
			{
				this.Int_3 = 60;
			}
			else if (this.Int_3 < 120)
			{
				this.Int_3 += 30;
				if (this.Int_3 > 120)
				{
					this.Int_3 = 120;
				}
			}
			return this.Int_3;
		}

		// Token: 0x060136A9 RID: 79529 RVA: 0x006C8314 File Offset: 0x006C6514
		public Task method_1(bool update = true)
		{
			int num = this.method_0(true);
			if (num >= 120)
			{
				NotificationManagerClass.Logger.LogError(string.Format("Notification channel creation timeout:{0}", num), Array.Empty<object>());
			}
			else
			{
				NotificationManagerClass.Logger.LogInfo(string.Format("Notification channel creation timeout:{0}", num), Array.Empty<object>());
			}
			return TasksExtensions.Delay((float)num);
		}

		// Token: 0x04010264 RID: 66148
		[NonSerialized]
		public const int Int_0 = 60;

		// Token: 0x04010265 RID: 66149
		[NonSerialized]
		public const int Int_1 = 120;

		// Token: 0x04010266 RID: 66150
		[NonSerialized]
		public const int Int_2 = 30;

		// Token: 0x04010267 RID: 66151
		[NonSerialized]
		public int Int_3;
	}

	// Token: 0x02002E97 RID: 11927
	public class Class405 : LoggerClass
	{
		// Token: 0x060136AB RID: 79531 RVA: 0x0024AD73 File Offset: 0x00248F73
		public Class405() : base("push-notifications", LoggerMode.Add, false)
		{
		}
	}

	// Token: 0x02002E98 RID: 11928
	public enum EProcessError
	{
		// Token: 0x04010269 RID: 66153
		None,
		// Token: 0x0401026A RID: 66154
		ParseError,
		// Token: 0x0401026B RID: 66155
		ChannelDeleted,
		// Token: 0x0401026C RID: 66156
		NotificationCreateFailed
	}

	// Token: 0x02002E99 RID: 11929
	public class Class2051
	{
		// Token: 0x060136AC RID: 79532 RVA: 0x0024AD82 File Offset: 0x00248F82
		public void Reset()
		{
			this.Float_1 = Time.time;
			this.Int_1 = 0;
		}

		// Token: 0x060136AD RID: 79533 RVA: 0x0024AD96 File Offset: 0x00248F96
		public void method_0()
		{
			this.Int_1++;
		}

		// Token: 0x060136AE RID: 79534 RVA: 0x006C8378 File Offset: 0x006C6578
		public bool method_1(bool messageReceived = true)
		{
			if (messageReceived)
			{
				this.method_0();
			}
			if (this.Int_1 < 60)
			{
				return false;
			}
			float num = (Time.time - this.Float_1) / (float)this.Int_1;
			if (num > 0.5f)
			{
				return false;
			}
			NotificationManagerClass.Logger.LogError(string.Format("notification manager is receiving messages too often: {0}", num), Array.Empty<object>());
			return true;
		}

		// Token: 0x0401026D RID: 66157
		[NonSerialized]
		public const int Int_0 = 60;

		// Token: 0x0401026E RID: 66158
		[NonSerialized]
		public const float Float_0 = 0.5f;

		// Token: 0x0401026F RID: 66159
		[NonSerialized]
		public int Int_1;

		// Token: 0x04010270 RID: 66160
		[NonSerialized]
		public float Float_1;
	}
}
