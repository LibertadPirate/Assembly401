using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using EFT;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020014AD RID: 5293
public class Class2047 : UriParamsClass
{
	// Token: 0x1700195D RID: 6493
	// (get) Token: 0x0600A9C3 RID: 43459 RVA: 0x001E900A File Offset: 0x001E720A
	public override string String_0
	{
		get
		{
			return "LongPollingRequest";
		}
	}

	// Token: 0x0600A9C4 RID: 43460 RVA: 0x001E9011 File Offset: 0x001E7211
	public Class2047(string uri = null, IReadOnlyDictionary<string, string> uriParams = null, IReadOnlyDictionary<string, string> requestHeaders = null) : base(uri, uriParams, requestHeaders)
	{
		UriParamsClass.smethod_3(this.String_0 + "()", Array.Empty<object>());
	}

	// Token: 0x1700195E RID: 6494
	// (get) Token: 0x0600A9C5 RID: 43461 RVA: 0x001E9036 File Offset: 0x001E7236
	public override ENotificationTransportType TransportType
	{
		get
		{
			return ENotificationTransportType.Default;
		}
	}

	// Token: 0x0600A9C6 RID: 43462 RVA: 0x004FC3E4 File Offset: 0x004FA5E4
	public override void vmethod_0()
	{
		if (base.Closed)
		{
			throw new InvalidOperationException(this.String_0 + ".Connect");
		}
		UriParamsClass.smethod_3(this.String_0 + ".Connect", Array.Empty<object>());
		this.Coroutine_0 = StaticManager.BeginCoroutine(this.method_3());
	}

	// Token: 0x0600A9C7 RID: 43463 RVA: 0x004FC43C File Offset: 0x004FA63C
	public override void vmethod_1()
	{
		UriParamsClass.smethod_3(this.String_0 + ".Disconnect", Array.Empty<object>());
		if (this.Coroutine_0 != null)
		{
			StaticManager.KillCoroutine(this.Coroutine_0);
		}
		this.Coroutine_0 = null;
		UnityWebRequest unityWebRequest = Interlocked.Exchange<UnityWebRequest>(ref this.UnityWebRequest_0, null);
		if (unityWebRequest == null)
		{
			return;
		}
		unityWebRequest.Dispose();
	}

	// Token: 0x0600A9C8 RID: 43464 RVA: 0x001E9039 File Offset: 0x001E7239
	public IEnumerator method_3()
	{
		Class2047.Class2045 @class = new Class2047.Class2045(0);
		@class.class2047_0 = this;
		return @class;
	}

	// Token: 0x0400893F RID: 35135
	[NonSerialized]
	public Coroutine Coroutine_0;

	// Token: 0x04008940 RID: 35136
	[NonSerialized]
	public UnityWebRequest UnityWebRequest_0;

	// Token: 0x04008941 RID: 35137
	[NonSerialized]
	public const int Int_0 = 900;
}
