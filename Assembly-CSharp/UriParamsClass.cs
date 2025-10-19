using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

// Token: 0x020014AE RID: 5294
public abstract class UriParamsClass : IConnectionHandler
{
	// Token: 0x1700195F RID: 6495
	// (get) Token: 0x0600A9C9 RID: 43465
	public abstract string String_0 { get; }

	// Token: 0x0600A9CA RID: 43466 RVA: 0x004FC494 File Offset: 0x004FA694
	public UriParamsClass(string uri = null, IReadOnlyDictionary<string, string> uriParams = null, IReadOnlyDictionary<string, string> requestHeaders = null)
	{
		this.String_1 = uri;
		Dictionary<string, string> dictionary_;
		if (uriParams == null)
		{
			dictionary_ = new Dictionary<string, string>();
		}
		else
		{
			dictionary_ = uriParams.ToDictionary(new Func<KeyValuePair<string, string>, string>(UriParamsClass.Class2049.class2049_0.method_0), new Func<KeyValuePair<string, string>, string>(UriParamsClass.Class2049.class2049_0.method_1));
		}
		this.Dictionary_0 = dictionary_;
		Dictionary<string, string> dictionary_2;
		if (requestHeaders == null)
		{
			dictionary_2 = new Dictionary<string, string>();
		}
		else
		{
			dictionary_2 = requestHeaders.ToDictionary(new Func<KeyValuePair<string, string>, string>(UriParamsClass.Class2049.class2049_0.method_2), new Func<KeyValuePair<string, string>, string>(UriParamsClass.Class2049.class2049_0.method_3));
		}
		this.Dictionary_1 = dictionary_2;
	}

	// Token: 0x17001960 RID: 6496
	// (get) Token: 0x0600A9CB RID: 43467 RVA: 0x001E9048 File Offset: 0x001E7248
	public Action<long, byte[]> Action_0
	{
		get
		{
			return this.Action_0_1 ?? new Action<long, byte[]>(this.method_1);
		}
	}

	// Token: 0x17001961 RID: 6497
	// (get) Token: 0x0600A9CC RID: 43468 RVA: 0x001E9060 File Offset: 0x001E7260
	public Action<long, string> Action_1
	{
		get
		{
			return this.Action_1_1 ?? new Action<long, string>(this.method_2);
		}
	}

	// Token: 0x17001962 RID: 6498
	// (get) Token: 0x0600A9CD RID: 43469
	public abstract ENotificationTransportType TransportType { get; }

	// Token: 0x17001963 RID: 6499
	// (get) Token: 0x0600A9CE RID: 43470 RVA: 0x001E9078 File Offset: 0x001E7278
	public IReadOnlyDictionary<string, string> UriParams
	{
		get
		{
			return this.Dictionary_0;
		}
	}

	// Token: 0x17001964 RID: 6500
	// (get) Token: 0x0600A9CF RID: 43471 RVA: 0x001E9080 File Offset: 0x001E7280
	public IReadOnlyDictionary<string, string> RequestHeaders
	{
		get
		{
			return this.Dictionary_1;
		}
	}

	// Token: 0x0600A9D0 RID: 43472 RVA: 0x001E9088 File Offset: 0x001E7288
	public void SetUri(string uri)
	{
		this.String_1 = uri;
	}

	// Token: 0x0600A9D1 RID: 43473 RVA: 0x001E9091 File Offset: 0x001E7291
	public void SetUriParam(string key, string value)
	{
		this.Dictionary_0[key] = value;
	}

	// Token: 0x0600A9D2 RID: 43474 RVA: 0x001E90A0 File Offset: 0x001E72A0
	public void SetRequestHeader(string key, string value)
	{
		this.Dictionary_1[key] = value;
	}

	// Token: 0x0600A9D3 RID: 43475 RVA: 0x004FC558 File Offset: 0x004FA758
	public void Open(Action<long, byte[]> onMessage, Action<long, string> onError)
	{
		UriParamsClass.smethod_2(this.String_0 + ".Open", Array.Empty<object>());
		if (!this.Closed)
		{
			throw new InvalidOperationException(this.String_0 + ".Open");
		}
		this.Action_0_1 = onMessage;
		this.Action_1_1 = onError;
		this.vmethod_0();
	}

	// Token: 0x0600A9D4 RID: 43476 RVA: 0x001E90AF File Offset: 0x001E72AF
	public void Close()
	{
		UriParamsClass.smethod_2(this.String_0 + ".Close", Array.Empty<object>());
		if (this.Closed)
		{
			return;
		}
		this.vmethod_1();
		this.Action_0_1 = null;
		this.Action_1_1 = null;
	}

	// Token: 0x17001965 RID: 6501
	// (get) Token: 0x0600A9D5 RID: 43477 RVA: 0x001E90E8 File Offset: 0x001E72E8
	public bool Closed
	{
		get
		{
			return this.Action_0_1 == null || this.Action_1_1 == null;
		}
	}

	// Token: 0x0600A9D6 RID: 43478
	public abstract void vmethod_0();

	// Token: 0x0600A9D7 RID: 43479
	public abstract void vmethod_1();

	// Token: 0x0600A9D8 RID: 43480 RVA: 0x004FC5B4 File Offset: 0x004FA7B4
	public Uri method_0()
	{
		string text = this.String_1;
		string text2 = this.Dictionary_0.Aggregate("", new Func<string, KeyValuePair<string, string>, string>(UriParamsClass.Class2049.class2049_0.method_4));
		if (text2.Length > 0)
		{
			text2 = text2.Remove(text2.Length - 1, 1);
		}
		if (text2.Length > 0)
		{
			text = text + "?" + text2;
		}
		return new Uri(text);
	}

	// Token: 0x0600A9D9 RID: 43481 RVA: 0x004FC630 File Offset: 0x004FA830
	public static long smethod_0(string message)
	{
		MatchCollection matchCollection = new Regex("([0-9]{3})", RegexOptions.IgnoreCase).Matches(message);
		return (long)((matchCollection.Count > 0) ? int.Parse(matchCollection[0].Value) : 0);
	}

	// Token: 0x0600A9DA RID: 43482 RVA: 0x004FC670 File Offset: 0x004FA870
	public static string smethod_1(IDictionary<string, string> responseHeaders)
	{
		string text = string.Empty;
		if (responseHeaders != null)
		{
			text = responseHeaders.Aggregate(text, new Func<string, KeyValuePair<string, string>, string>(UriParamsClass.Class2049.class2049_0.method_5));
		}
		return text;
	}

	// Token: 0x0600A9DB RID: 43483 RVA: 0x001E90FD File Offset: 0x001E72FD
	public static void smethod_2(string format, params object[] args)
	{
		NotificationManagerClass.Logger.LogTrace(format, args);
	}

	// Token: 0x0600A9DC RID: 43484 RVA: 0x001E910B File Offset: 0x001E730B
	public static void smethod_3(string format, params object[] args)
	{
		NotificationManagerClass.Logger.LogInfo(format, args);
	}

	// Token: 0x0600A9DD RID: 43485 RVA: 0x001E9119 File Offset: 0x001E7319
	public static void smethod_4(string format, params object[] args)
	{
		NotificationManagerClass.Logger.LogWarn(format, args);
	}

	// Token: 0x0600A9DE RID: 43486 RVA: 0x001E9127 File Offset: 0x001E7327
	public static void smethod_5(string format, params object[] args)
	{
		NotificationManagerClass.Logger.LogError(format, args);
	}

	// Token: 0x0600A9DF RID: 43487 RVA: 0x001E9135 File Offset: 0x001E7335
	public static void smethod_6(Exception e)
	{
		NotificationManagerClass.Logger.LogException(e);
	}

	// Token: 0x0600A9E0 RID: 43488 RVA: 0x001E9142 File Offset: 0x001E7342
	[CompilerGenerated]
	public void method_1(long code, byte[] data)
	{
		UriParamsClass.smethod_3(this.String_0 + " closed", Array.Empty<object>());
	}

	// Token: 0x0600A9E1 RID: 43489 RVA: 0x001E915E File Offset: 0x001E735E
	[CompilerGenerated]
	public void method_2(long code, string error)
	{
		UriParamsClass.smethod_3(this.String_0 + " closed", Array.Empty<object>());
	}

	// Token: 0x04008942 RID: 35138
	[NonSerialized]
	public const string String_0_1 = "STATUS";

	// Token: 0x04008943 RID: 35139
	[NonSerialized]
	public string String_1;

	// Token: 0x04008944 RID: 35140
	[NonSerialized]
	public Dictionary<string, string> Dictionary_0;

	// Token: 0x04008945 RID: 35141
	[NonSerialized]
	public Dictionary<string, string> Dictionary_1;

	// Token: 0x04008946 RID: 35142
	[NonSerialized]
	public Action<long, byte[]> Action_0_1;

	// Token: 0x04008947 RID: 35143
	[NonSerialized]
	public Action<long, string> Action_1_1;

	// Token: 0x02002E91 RID: 11921
	[CompilerGenerated]
	[Serializable]
	public class Class2049
	{
		// Token: 0x0601369B RID: 79515 RVA: 0x0024ACA2 File Offset: 0x00248EA2
		public string method_0(KeyValuePair<string, string> pair)
		{
			return pair.Key;
		}

		// Token: 0x0601369C RID: 79516 RVA: 0x0024ACAB File Offset: 0x00248EAB
		public string method_1(KeyValuePair<string, string> pair)
		{
			return pair.Value;
		}

		// Token: 0x0601369D RID: 79517 RVA: 0x0024ACB4 File Offset: 0x00248EB4
		public string method_2(KeyValuePair<string, string> pair)
		{
			return pair.Key;
		}

		// Token: 0x0601369E RID: 79518 RVA: 0x0024ACBD File Offset: 0x00248EBD
		public string method_3(KeyValuePair<string, string> pair)
		{
			return pair.Value;
		}

		// Token: 0x0601369F RID: 79519 RVA: 0x0024ACC6 File Offset: 0x00248EC6
		public string method_4(string current, KeyValuePair<string, string> pair)
		{
			return string.Concat(new string[]
			{
				current,
				pair.Key,
				"=",
				pair.Value,
				"&"
			});
		}

		// Token: 0x060136A0 RID: 79520 RVA: 0x0024ACFB File Offset: 0x00248EFB
		public string method_5(string current, KeyValuePair<string, string> item)
		{
			return string.Concat(new string[]
			{
				current,
				"{",
				item.Key,
				":",
				item.Value,
				"},"
			});
		}

		// Token: 0x04010240 RID: 66112
		public static readonly UriParamsClass.Class2049 class2049_0 = new UriParamsClass.Class2049();

		// Token: 0x04010241 RID: 66113
		public static Func<KeyValuePair<string, string>, string> func_0;

		// Token: 0x04010242 RID: 66114
		public static Func<KeyValuePair<string, string>, string> func_1;

		// Token: 0x04010243 RID: 66115
		public static Func<KeyValuePair<string, string>, string> func_2;

		// Token: 0x04010244 RID: 66116
		public static Func<KeyValuePair<string, string>, string> func_3;

		// Token: 0x04010245 RID: 66117
		public static Func<string, KeyValuePair<string, string>, string> func_4;

		// Token: 0x04010246 RID: 66118
		public static Func<string, KeyValuePair<string, string>, string> func_5;
	}
}
