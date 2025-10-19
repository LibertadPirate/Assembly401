using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using WebSocketSharp;

// Token: 0x02000549 RID: 1353
public class WsWebSender : MonoBehaviour
{
	// Token: 0x17000786 RID: 1926
	// (get) Token: 0x06002BFB RID: 11259 RVA: 0x00193D7D File Offset: 0x00191F7D
	public WsConnectionStatus ConnectionStatus
	{
		get
		{
			return this.wsConnectionStatus_0;
		}
	}

	// Token: 0x17000787 RID: 1927
	// (get) Token: 0x06002BFC RID: 11260 RVA: 0x00193D85 File Offset: 0x00191F85
	public CloseStatusCode CloseStatusCode
	{
		get
		{
			return this.closeStatusCode_0;
		}
	}

	// Token: 0x17000788 RID: 1928
	// (get) Token: 0x06002BFD RID: 11261 RVA: 0x00193D8D File Offset: 0x00191F8D
	public bool DebugLastPingResult
	{
		get
		{
			return this.bool_0;
		}
	}

	// Token: 0x17000789 RID: 1929
	// (get) Token: 0x06002BFE RID: 11262 RVA: 0x00325920 File Offset: 0x00323B20
	public bool DebugIsPingResultOutdated
	{
		get
		{
			return (DateTime.Now - this.dateTime_0).TotalSeconds >= (double)this.float_4;
		}
	}

	// Token: 0x1700078A RID: 1930
	// (get) Token: 0x06002BFF RID: 11263 RVA: 0x00193D95 File Offset: 0x00191F95
	public int DebugCurrRunningRequestsCount
	{
		get
		{
			return this.gclass656_0.Count + this.gclass656_1.Count + this.dictionary_1.Count;
		}
	}

	// Token: 0x1700078B RID: 1931
	// (get) Token: 0x06002C00 RID: 11264 RVA: 0x00193DBA File Offset: 0x00191FBA
	public int DebugCurrSerializingReqs
	{
		get
		{
			return this.gclass656_0.Count;
		}
	}

	// Token: 0x1700078C RID: 1932
	// (get) Token: 0x06002C01 RID: 11265 RVA: 0x00193DC7 File Offset: 0x00191FC7
	public int DebugCurrSendingReqs
	{
		get
		{
			return this.gclass656_1.Count;
		}
	}

	// Token: 0x1700078D RID: 1933
	// (get) Token: 0x06002C02 RID: 11266 RVA: 0x00193DD4 File Offset: 0x00191FD4
	public int DebugCurrWaitingResponseReqs
	{
		get
		{
			return this.dictionary_1.Count;
		}
	}

	// Token: 0x1700078E RID: 1934
	// (get) Token: 0x06002C03 RID: 11267 RVA: 0x00193DE1 File Offset: 0x00191FE1
	public float DebugCurrReconnectIntervalTimer
	{
		get
		{
			return this.float_6;
		}
	}

	// Token: 0x1700078F RID: 1935
	// (get) Token: 0x06002C04 RID: 11268 RVA: 0x00193DE9 File Offset: 0x00191FE9
	public bool DebugReqConfirmInProgress
	{
		get
		{
			return this.bool_1;
		}
	}

	// Token: 0x17000790 RID: 1936
	// (get) Token: 0x06002C05 RID: 11269 RVA: 0x00193DF1 File Offset: 0x00191FF1
	public bool Boolean_0
	{
		get
		{
			return this.float_5 != null && this.float_5.Length != 0;
		}
	}

	// Token: 0x06002C06 RID: 11270 RVA: 0x00325954 File Offset: 0x00323B54
	public Task EstablishConnection(Struct36 connParams)
	{
		WsWebSender.Struct44 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.wsWebSender_0 = this;
		@struct.connParams = connParams;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct44>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C07 RID: 11271 RVA: 0x003259A0 File Offset: 0x00323BA0
	public Task CloseConnection()
	{
		WsWebSender.Struct42 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.wsWebSender_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct42>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C08 RID: 11272 RVA: 0x00193E07 File Offset: 0x00192007
	public bool method_0(WsConnectionStatus connectionStatus)
	{
		return connectionStatus == WsConnectionStatus.Connected || connectionStatus == WsConnectionStatus.AwaitingReconnect;
	}

	// Token: 0x06002C09 RID: 11273 RVA: 0x003259E4 File Offset: 0x00323BE4
	public Task<GClass657> SendRequest(GClass655 requestJson, int timeoutSeconds)
	{
		WsWebSender.Struct57 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass657>.Create();
		@struct.wsWebSender_0 = this;
		@struct.requestJson = requestJson;
		@struct.timeoutSeconds = timeoutSeconds;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct57>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C0A RID: 11274 RVA: 0x00193E13 File Offset: 0x00192013
	public void AddNotificationToHandle(string notificationId, Action<string> action)
	{
		if (notificationId == "0")
		{
			throw new GException6("Request/response logic shouldn't handle request [id = 0]");
		}
		this.dictionary_0.Add(notificationId, action);
	}

	// Token: 0x06002C0B RID: 11275 RVA: 0x00193E3A File Offset: 0x0019203A
	public void RemoveHandlingNotification(string notificationId)
	{
		if (this.dictionary_0.ContainsKey(notificationId))
		{
			this.dictionary_0.Remove(notificationId);
		}
	}

	// Token: 0x06002C0C RID: 11276 RVA: 0x00325A38 File Offset: 0x00323C38
	public Task SendNotification(GClass655 requestJson)
	{
		WsWebSender.Struct56 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct56>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C0D RID: 11277 RVA: 0x00325A74 File Offset: 0x00323C74
	public Task method_1(CancellationToken cancellationToken)
	{
		WsWebSender.Struct49 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.wsWebSender_0 = this;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct49>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C0E RID: 11278 RVA: 0x00325AC0 File Offset: 0x00323CC0
	public Task method_2(CancellationToken cancellationToken)
	{
		WsWebSender.Struct52 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.wsWebSender_0 = this;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct52>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C0F RID: 11279 RVA: 0x00325B0C File Offset: 0x00323D0C
	public Task method_3(CancellationToken cancellationToken)
	{
		WsWebSender.Struct55 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.wsWebSender_0 = this;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct55>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C10 RID: 11280 RVA: 0x00325B58 File Offset: 0x00323D58
	public Task method_4(CancellationToken cancellationToken)
	{
		WsWebSender.Struct54 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.wsWebSender_0 = this;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct54>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C11 RID: 11281 RVA: 0x00325BA4 File Offset: 0x00323DA4
	public Task method_5(CancellationToken cancellationToken)
	{
		WsWebSender.Struct53 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.wsWebSender_0 = this;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct53>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C12 RID: 11282 RVA: 0x00325BF0 File Offset: 0x00323DF0
	public Task method_6(GClass654 reqToSend, CancellationToken cancellationToken)
	{
		WsWebSender.Struct48 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.wsWebSender_0 = this;
		@struct.reqToSend = reqToSend;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct48>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C13 RID: 11283 RVA: 0x00325C44 File Offset: 0x00323E44
	public Task method_7(GClass654 reqToSend, CancellationToken cancellationToken)
	{
		WsWebSender.Struct46 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.wsWebSender_0 = this;
		@struct.reqToSend = reqToSend;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct46>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C14 RID: 11284 RVA: 0x00325C98 File Offset: 0x00323E98
	public Task method_8(GClass654 reqToSend, CancellationToken cancellationToken)
	{
		WsWebSender.Struct47 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.wsWebSender_0 = this;
		@struct.reqToSend = reqToSend;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct47>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C15 RID: 11285 RVA: 0x00325CEC File Offset: 0x00323EEC
	public Task<bool> method_9(GClass654 requestToSend)
	{
		WsWebSender.Struct58 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.wsWebSender_0 = this;
		@struct.requestToSend = requestToSend;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct58>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C16 RID: 11286 RVA: 0x00193E57 File Offset: 0x00192057
	public bool method_10(GClass654 req)
	{
		return req.ReceivingConfirmed || req.IsFinished;
	}

	// Token: 0x06002C17 RID: 11287 RVA: 0x00325D38 File Offset: 0x00323F38
	public void method_11(object sender, MessageEventArgs e)
	{
		WsWebSender.Struct45 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.wsWebSender_0 = this;
		@struct.e = e;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<WsWebSender.Struct45>(ref @struct);
	}

	// Token: 0x06002C18 RID: 11288 RVA: 0x00325D78 File Offset: 0x00323F78
	public Task method_12(Func<bool> updateContinueCondition, CancellationToken cancellationToken)
	{
		WsWebSender.Struct41 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.wsWebSender_0 = this;
		@struct.updateContinueCondition = updateContinueCondition;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct41>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C19 RID: 11289 RVA: 0x00193E69 File Offset: 0x00192069
	public void method_13()
	{
		this.float_6 = 0f;
		this.int_2 = 0;
	}

	// Token: 0x06002C1A RID: 11290 RVA: 0x00193E7D File Offset: 0x0019207D
	public GClass654 method_14()
	{
		if (this.stack_0.Count != 0)
		{
			return this.stack_0.Pop();
		}
		return new GClass654();
	}

	// Token: 0x06002C1B RID: 11291 RVA: 0x00193E9D File Offset: 0x0019209D
	public void method_15(GClass654 req)
	{
		req.Dispose();
		this.stack_0.Push(req);
	}

	// Token: 0x06002C1C RID: 11292 RVA: 0x00325DCC File Offset: 0x00323FCC
	public bool method_16()
	{
		try
		{
			this.bool_0 = (this.webSocket_0 != null && this.webSocket_0.Ping());
		}
		catch (Exception e)
		{
			GClass651.Logger.LogException(e);
			this.bool_0 = false;
		}
		finally
		{
			this.dateTime_0 = DateTime.Now;
		}
		return this.bool_0;
	}

	// Token: 0x06002C1D RID: 11293 RVA: 0x00325E3C File Offset: 0x0032403C
	public Task<bool> method_17()
	{
		WsWebSender.Struct50 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.wsWebSender_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct50>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C1E RID: 11294 RVA: 0x00325E80 File Offset: 0x00324080
	public Task<bool> method_18(float outdateIntervalSec)
	{
		WsWebSender.Struct51 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.wsWebSender_0 = this;
		@struct.outdateIntervalSec = outdateIntervalSec;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct51>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C1F RID: 11295 RVA: 0x00193EB1 File Offset: 0x001920B1
	public void method_19(object sender, EventArgs e)
	{
		this.wsConnectionStatus_0 = WsConnectionStatus.Connected;
		GClass651.Logger.LogInfo(string.Format("WsWebSender - Connection opened on url [{0}]", this.webSocket_0.Url), Array.Empty<object>());
	}

	// Token: 0x06002C20 RID: 11296 RVA: 0x00325ECC File Offset: 0x003240CC
	public void method_20(object sender, CloseEventArgs e)
	{
		this.closeStatusCode_0 = (CloseStatusCode)e.Code;
		this.wsConnectionStatus_0 = (e.WasClean ? WsConnectionStatus.Disconnected : WsConnectionStatus.AwaitingReconnect);
		if (e.WasClean)
		{
			GClass651.Logger.LogInfo(string.Format("WsWebSender - Connection closed cleanly on [{0}], ", this.webSocket_0.Url) + string.Format("code: [{0}] {1}, reason: {2}, wasClean: {3}", new object[]
			{
				e.Code,
				(CloseStatusCode)e.Code,
				e.Reason,
				e.WasClean
			}), Array.Empty<object>());
			return;
		}
		GClass651.Logger.LogError(string.Format("WsWebSender - Connection terminated abnormal on [{0}], ", this.webSocket_0.Url) + string.Format("code: [{0}] {1}, reason: {2}, wasClean: {3}", new object[]
		{
			e.Code,
			(CloseStatusCode)e.Code,
			e.Reason,
			e.WasClean
		}), Array.Empty<object>());
	}

	// Token: 0x06002C21 RID: 11297 RVA: 0x00325FD8 File Offset: 0x003241D8
	public void method_21(object sender, MessageEventArgs e)
	{
		try
		{
			this.method_11(sender, e);
		}
		catch (Exception e2)
		{
			GClass651.Logger.LogException(e2);
		}
	}

	// Token: 0x06002C22 RID: 11298 RVA: 0x00193EDE File Offset: 0x001920DE
	public void method_22(object sender, ErrorEventArgs e)
	{
		GClass651.Logger.LogError(string.Format("WebSocketSharp internal error - {0}", e), Array.Empty<object>());
	}

	// Token: 0x06002C23 RID: 11299 RVA: 0x00193EFA File Offset: 0x001920FA
	public void method_23(LogData data, string message)
	{
		GClass651.Logger.LogTrace("WebSocketSharp internal log - " + ((data != null) ? data.ToString() : null), Array.Empty<object>());
	}

	// Token: 0x06002C24 RID: 11300 RVA: 0x00326010 File Offset: 0x00324210
	public Task<bool> DebugPingManuallyAsync()
	{
		WsWebSender.Struct43 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.wsWebSender_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WsWebSender.Struct43>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002C26 RID: 11302 RVA: 0x00193F22 File Offset: 0x00192122
	[CompilerGenerated]
	public void method_24()
	{
		this.webSocket_0.Connect();
	}

	// Token: 0x06002C27 RID: 11303 RVA: 0x00193F2F File Offset: 0x0019212F
	[CompilerGenerated]
	public bool method_25()
	{
		this.gclass656_1.FinishTimedOutRequests();
		return this.gclass656_1.Count > 0;
	}

	// Token: 0x04002305 RID: 8965
	private const int int_0 = 1000;

	// Token: 0x04002306 RID: 8966
	private const int int_1 = 2000;

	// Token: 0x04002307 RID: 8967
	private const float float_0 = 1f;

	// Token: 0x04002308 RID: 8968
	private const float float_1 = 1f;

	// Token: 0x04002309 RID: 8969
	private readonly float[] float_2 = new float[]
	{
		0.2f,
		0.4f,
		0.8f,
		1.6f,
		3.2f,
		6.4f,
		12.8f
	};

	// Token: 0x0400230A RID: 8970
	private const float float_3 = 30f;

	// Token: 0x0400230B RID: 8971
	private WsConnectionStatus wsConnectionStatus_0;

	// Token: 0x0400230C RID: 8972
	private CloseStatusCode closeStatusCode_0;

	// Token: 0x0400230D RID: 8973
	private CancellationTokenSource cancellationTokenSource_0;

	// Token: 0x0400230E RID: 8974
	private bool bool_0;

	// Token: 0x0400230F RID: 8975
	private DateTime dateTime_0;

	// Token: 0x04002310 RID: 8976
	private float float_4 = 1f;

	// Token: 0x04002311 RID: 8977
	private float[] float_5;

	// Token: 0x04002312 RID: 8978
	private bool bool_1;

	// Token: 0x04002313 RID: 8979
	private int int_2;

	// Token: 0x04002314 RID: 8980
	private float float_6;

	// Token: 0x04002315 RID: 8981
	private WebSocket webSocket_0;

	// Token: 0x04002316 RID: 8982
	private readonly Dictionary<string, Action<string>> dictionary_0 = new Dictionary<string, Action<string>>();

	// Token: 0x04002317 RID: 8983
	private readonly Stack<GClass654> stack_0 = new Stack<GClass654>();

	// Token: 0x04002318 RID: 8984
	private readonly GClass656 gclass656_0 = new GClass656();

	// Token: 0x04002319 RID: 8985
	private readonly GClass656 gclass656_1 = new GClass656();

	// Token: 0x0400231A RID: 8986
	private readonly Dictionary<string, GClass654> dictionary_1 = new Dictionary<string, GClass654>();

	// Token: 0x0400231B RID: 8987
	private readonly List<string> list_0 = new List<string>();

	// Token: 0x0400231C RID: 8988
	private readonly float[] float_7 = new float[]
	{
		1f,
		1f,
		1f,
		3f,
		5f,
		10f
	};

	// Token: 0x0400231D RID: 8989
	private Action action_0;

	// Token: 0x0200231F RID: 8991
	[CompilerGenerated]
	public class Class322
	{
		// Token: 0x06010FF4 RID: 69620 RVA: 0x00230EB7 File Offset: 0x0022F0B7
		public void method_0()
		{
			this.wsWebSender_0.webSocket_0.Connect();
		}

		// Token: 0x06010FF5 RID: 69621 RVA: 0x0064A844 File Offset: 0x00648A44
		public bool method_1()
		{
			return (DateTime.Now - this.startTime).TotalSeconds < 30.0;
		}

		// Token: 0x0400D2EA RID: 53994
		public WsWebSender wsWebSender_0;

		// Token: 0x0400D2EB RID: 53995
		public DateTime startTime;
	}

	// Token: 0x02002320 RID: 8992
	[CompilerGenerated]
	public class Class323
	{
		// Token: 0x06010FF7 RID: 69623 RVA: 0x00230ED1 File Offset: 0x0022F0D1
		public bool method_0()
		{
			return !this.reqToSend.CheckTimedOut();
		}

		// Token: 0x0400D2EC RID: 53996
		public GClass654 reqToSend;

		// Token: 0x0400D2ED RID: 53997
		public Func<bool> func_0;
	}

	// Token: 0x02002321 RID: 8993
	[CompilerGenerated]
	public class Class324
	{
		// Token: 0x06010FF9 RID: 69625 RVA: 0x00230EE9 File Offset: 0x0022F0E9
		public void method_0()
		{
			this.wsWebSender_0.webSocket_0.Send(this.requestToSend.RequestJsonText);
		}

		// Token: 0x0400D2EE RID: 53998
		public WsWebSender wsWebSender_0;

		// Token: 0x0400D2EF RID: 53999
		public GClass654 requestToSend;
	}

	// Token: 0x02002322 RID: 8994
	[CompilerGenerated]
	public class Class325
	{
		// Token: 0x06010FFB RID: 69627 RVA: 0x00230F0E File Offset: 0x0022F10E
		public GClass657 method_0()
		{
			return this.payload.ParseJsonTo(Array.Empty<JsonConverter>());
		}

		// Token: 0x06010FFC RID: 69628 RVA: 0x00230F20 File Offset: 0x0022F120
		public void method_1()
		{
			this.wsWebSender_0.webSocket_0.Send(GClass653.GetConfirmationText(this.wsMessageId));
		}

		// Token: 0x0400D2F0 RID: 54000
		public WsWebSender wsWebSender_0;

		// Token: 0x0400D2F1 RID: 54001
		public string payload;

		// Token: 0x0400D2F2 RID: 54002
		public string wsMessageId;
	}

	// Token: 0x02002323 RID: 8995
	[CompilerGenerated]
	public class Class326
	{
		// Token: 0x06010FFE RID: 69630 RVA: 0x00230F45 File Offset: 0x0022F145
		public void method_0()
		{
			this.action(this.notificationParams);
		}

		// Token: 0x0400D2F3 RID: 54003
		public Action<string> action;

		// Token: 0x0400D2F4 RID: 54004
		public string notificationParams;
	}
}
