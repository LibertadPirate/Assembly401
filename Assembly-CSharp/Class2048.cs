using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

// Token: 0x020014AF RID: 5295
public class Class2048 : UriParamsClass
{
	// Token: 0x17001966 RID: 6502
	// (get) Token: 0x0600A9E2 RID: 43490 RVA: 0x001E917A File Offset: 0x001E737A
	public override string String_0
	{
		get
		{
			return "LongPollingWebSocketRequest";
		}
	}

	// Token: 0x0600A9E3 RID: 43491 RVA: 0x001E9181 File Offset: 0x001E7381
	public Class2048(string uri = null, IReadOnlyDictionary<string, string> uriParams = null, IReadOnlyDictionary<string, string> requestHeaders = null) : base(uri, uriParams, requestHeaders)
	{
		UriParamsClass.smethod_2(this.String_0 + "()", Array.Empty<object>());
	}

	// Token: 0x17001967 RID: 6503
	// (get) Token: 0x0600A9E4 RID: 43492 RVA: 0x001E91A6 File Offset: 0x001E73A6
	public override ENotificationTransportType TransportType
	{
		get
		{
			return ENotificationTransportType.WebSocket;
		}
	}

	// Token: 0x0600A9E5 RID: 43493 RVA: 0x004FC6B0 File Offset: 0x004FA8B0
	public override void vmethod_0()
	{
		if (base.Closed)
		{
			throw new InvalidOperationException(this.String_0 + ".Connect");
		}
		UriParamsClass.smethod_2(this.String_0 + ".Connect", Array.Empty<object>());
		this.CancellationTokenSource_0 = new CancellationTokenSource();
		this.method_3(this.CancellationTokenSource_0.Token).HandleExceptions();
	}

	// Token: 0x0600A9E6 RID: 43494 RVA: 0x001E91A9 File Offset: 0x001E73A9
	public override void vmethod_1()
	{
		UriParamsClass.smethod_2(this.String_0 + ".Disconnect", Array.Empty<object>());
		CancellationTokenSource cancellationTokenSource = Interlocked.Exchange<CancellationTokenSource>(ref this.CancellationTokenSource_0, null);
		if (cancellationTokenSource == null)
		{
			return;
		}
		cancellationTokenSource.Cancel();
	}

	// Token: 0x0600A9E7 RID: 43495 RVA: 0x004FC718 File Offset: 0x004FA918
	public Task method_3(CancellationToken token)
	{
		Class2048.Struct770 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class2048_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class2048.Struct770>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A9E8 RID: 43496 RVA: 0x004FC764 File Offset: 0x004FA964
	public Task method_4(CancellationToken token)
	{
		Class2048.Struct768 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class2048_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class2048.Struct768>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A9E9 RID: 43497 RVA: 0x004FC7B0 File Offset: 0x004FA9B0
	public Task method_5(WebSocket webSocket, CancellationToken token)
	{
		Class2048.Struct769 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class2048_0 = this;
		@struct.webSocket = webSocket;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class2048.Struct769>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x04008948 RID: 35144
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;
}
