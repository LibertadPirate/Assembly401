using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using ComponentAce.Compression.Libs.zlib;
using Diz.Utils;
using EFT;
using JetBrains.Annotations;
using Microsoft.Extensions.ObjectPool;
using Newtonsoft.Json;
using NLog;

// Token: 0x0200052D RID: 1325
public class DataHandlerClass
{
	// Token: 0x06002B87 RID: 11143 RVA: 0x003246A8 File Offset: 0x003228A8
	static DataHandlerClass()
	{
		int num = DataHandlerClass.Byte_0.Length % 8;
		if (num != 0)
		{
			Array.Resize<byte>(ref DataHandlerClass.Byte_0, DataHandlerClass.Byte_0.Length + (8 - num));
		}
		DataHandlerClass.ObjectPool_0 = new DefaultObjectPool<byte[]>(new DataHandlerClass.Class314());
		DataHandlerClass.ObjectPool_0.Preallocate(2);
	}

	// Token: 0x06002B88 RID: 11144 RVA: 0x00324708 File Offset: 0x00322908
	public static string smethod_0(IDictionary<string, string> responseHeaders)
	{
		string result;
		if (responseHeaders.TryGetValue("X-Encryption", out result))
		{
			return result;
		}
		return string.Empty;
	}

	// Token: 0x06002B89 RID: 11145 RVA: 0x0032472C File Offset: 0x0032292C
	public byte[] method_0(byte[] data, string encryption)
	{
		if (string.IsNullOrEmpty(encryption))
		{
			throw new ArgumentException("Decryption type exception: decryption type is null or empty");
		}
		if (encryption == "aes")
		{
			byte[] array = DataHandlerClass.ObjectPool_0.Get();
			int num = data.Length - array.Length;
			byte[] array2 = ArrayPool<byte>.Shared.Rent(num);
			Array.Copy(data, array.Length, array2, 0, num);
			Array.Copy(data, array, array.Length);
			byte[] result;
			try
			{
				result = DataHandlerClass.smethod_1(array2, num, DataHandlerClass.Byte_0, array);
				goto IL_90;
			}
			catch
			{
				DataHandlerClass.ObjectPool_0.Return(array);
				ArrayPool<byte>.Shared.Return(array2, true);
				throw;
			}
			goto IL_7F;
			IL_90:
			DataHandlerClass.ObjectPool_0.Return(array);
			ArrayPool<byte>.Shared.Return(array2, true);
			return result;
		}
		IL_7F:
		throw new ArgumentException("Unknown encryption type: " + encryption);
	}

	// Token: 0x06002B8A RID: 11146 RVA: 0x003247F4 File Offset: 0x003229F4
	public static byte[] smethod_1(byte[] cipherText, int cipherBytesLength, byte[] Key, byte[] IV)
	{
		if (cipherText == null || cipherText.Length == 0)
		{
			throw new ArgumentNullException("cipherText");
		}
		if (Key != null && Key.Length != 0)
		{
			if (IV != null && IV.Length != 0)
			{
				byte[] result = null;
				using (Aes aes = Aes.Create())
				{
					aes.Padding = PaddingMode.Zeros;
					aes.Key = Key;
					aes.IV = IV;
					ICryptoTransform transform = aes.CreateDecryptor(aes.Key, aes.IV);
					byte[] array = ArrayPool<byte>.Shared.Rent(cipherBytesLength);
					try
					{
						using (MemoryStream memoryStream = new MemoryStream(array))
						{
							using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
							{
								cryptoStream.Write(cipherText, 0, cipherBytesLength);
								cryptoStream.Close();
							}
							result = memoryStream.ToArray();
						}
					}
					catch
					{
						ArrayPool<byte>.Shared.Return(array, true);
						throw;
					}
					ArrayPool<byte>.Shared.Return(array, true);
					return result;
				}
			}
			throw new ArgumentNullException("IV");
		}
		throw new ArgumentNullException("Key");
	}

	// Token: 0x17000770 RID: 1904
	// (get) Token: 0x06002B8B RID: 11147 RVA: 0x0032492C File Offset: 0x00322B2C
	// (set) Token: 0x06002B8C RID: 11148 RVA: 0x0032496C File Offset: 0x00322B6C
	public DateTime LastSucceedResponse
	{
		get
		{
			DateTime dateTime_;
			lock (this)
			{
				dateTime_ = this.DateTime_0;
			}
			return dateTime_;
		}
		set
		{
			lock (this)
			{
				this.DateTime_0 = value;
			}
		}
	}

	// Token: 0x1400006C RID: 108
	// (add) Token: 0x06002B8D RID: 11149 RVA: 0x003249A8 File Offset: 0x00322BA8
	// (remove) Token: 0x06002B8E RID: 11150 RVA: 0x003249E0 File Offset: 0x00322BE0
	public event Action<EBackendErrorCode, string> OnSessionError
	{
		[CompilerGenerated]
		add
		{
			Action<EBackendErrorCode, string> action = this.action_0;
			Action<EBackendErrorCode, string> action2;
			do
			{
				action2 = action;
				Action<EBackendErrorCode, string> value2 = (Action<EBackendErrorCode, string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EBackendErrorCode, string>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EBackendErrorCode, string> action = this.action_0;
			Action<EBackendErrorCode, string> action2;
			do
			{
				action2 = action;
				Action<EBackendErrorCode, string> value2 = (Action<EBackendErrorCode, string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EBackendErrorCode, string>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400006D RID: 109
	// (add) Token: 0x06002B8F RID: 11151 RVA: 0x00324A18 File Offset: 0x00322C18
	// (remove) Token: 0x06002B90 RID: 11152 RVA: 0x00324A50 File Offset: 0x00322C50
	public event Action<ERequestErrorHandlingResult> OnErrorHandledWithResult
	{
		[CompilerGenerated]
		add
		{
			Action<ERequestErrorHandlingResult> action = this.action_1;
			Action<ERequestErrorHandlingResult> action2;
			do
			{
				action2 = action;
				Action<ERequestErrorHandlingResult> value2 = (Action<ERequestErrorHandlingResult>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<ERequestErrorHandlingResult>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ERequestErrorHandlingResult> action = this.action_1;
			Action<ERequestErrorHandlingResult> action2;
			do
			{
				action2 = action;
				Action<ERequestErrorHandlingResult> value2 = (Action<ERequestErrorHandlingResult>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<ERequestErrorHandlingResult>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000771 RID: 1905
	// (get) Token: 0x06002B91 RID: 11153 RVA: 0x001939AD File Offset: 0x00191BAD
	public Interface2 Interface2_0
	{
		get
		{
			return GClass651.Interface2_0;
		}
	}

	// Token: 0x17000772 RID: 1906
	// (get) Token: 0x06002B92 RID: 11154 RVA: 0x001939B4 File Offset: 0x00191BB4
	public GClass651.GClass711 GClass711_0
	{
		get
		{
			return GClass651.Logger;
		}
	}

	// Token: 0x06002B93 RID: 11155 RVA: 0x001939BB File Offset: 0x00191BBB
	public DataHandlerClass(string appVersion, [CanBeNull] string phpSessionId = null, bool zipped = false, GDelegate8 failHandler = null)
	{
		this.Bool_0 = zipped;
		this.Gdelegate8_0 = failHandler;
		GClass651.PhpSessionId = phpSessionId;
		GClass651.AppVersion = appVersion;
	}

	// Token: 0x17000773 RID: 1907
	// (get) Token: 0x06002B94 RID: 11156 RVA: 0x001939EE File Offset: 0x00191BEE
	// (set) Token: 0x06002B95 RID: 11157 RVA: 0x001939F6 File Offset: 0x00191BF6
	public bool WebDiagnosticsEnabled { get; set; }

	// Token: 0x06002B96 RID: 11158 RVA: 0x00324A88 File Offset: 0x00322C88
	public Task<T> SendAndHandleRetries<T>(Class312 backRequest)
	{
		DataHandlerClass.Struct31<T> @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<T>.Create();
		@struct.DataHandlerClass = this;
		@struct.backRequest = backRequest;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<DataHandlerClass.Struct31<T>>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002B97 RID: 11159 RVA: 0x00324AD4 File Offset: 0x00322CD4
	public static string ToString(IDictionary<string, string> responseHeaders, string separator = "\n")
	{
		DataHandlerClass.Class317 @class = new DataHandlerClass.Class317();
		@class.separator = separator;
		string text = string.Empty;
		if (responseHeaders != null)
		{
			text = responseHeaders.Aggregate(text, new Func<string, KeyValuePair<string, string>, string>(@class.method_0));
		}
		return text;
	}

	// Token: 0x06002B98 RID: 11160 RVA: 0x00324B0C File Offset: 0x00322D0C
	public Task<DataHandlerClass.Struct29<T>> method_1<T>(Class312 backRequest)
	{
		DataHandlerClass.Struct30<T> @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<DataHandlerClass.Struct29<T>>.Create();
		@struct.DataHandlerClass = this;
		@struct.backRequest = backRequest;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<DataHandlerClass.Struct30<T>>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002B99 RID: 11161 RVA: 0x00324B58 File Offset: 0x00322D58
	public void method_2()
	{
		if (!this.WebDiagnosticsEnabled)
		{
			return;
		}
		GClass651.Logger.LogInfo("try run connection diagnostics", Array.Empty<object>());
		AsyncWorker.RunInMainTread(new Action(DataHandlerClass.Class315.class315_0.method_0));
	}

	// Token: 0x06002B9A RID: 11162 RVA: 0x00324BA8 File Offset: 0x00322DA8
	public Dictionary<string, string> method_3(Class312 bRequest)
	{
		string value = bRequest.RequestId.ToString();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("App-Version", GClass651.AppVersion);
		if (!string.IsNullOrEmpty(GClass651.PhpSessionId))
		{
			dictionary.Add("Cookie", "PHPSESSID=" + GClass651.PhpSessionId);
		}
		dictionary.Add("GClient-RequestId", value);
		if (bRequest.CacheValidationConfigured)
		{
			dictionary.Add("If-None-Match", string.Format("\"{0}\"", bRequest.Crc));
		}
		return dictionary;
	}

	// Token: 0x06002B9B RID: 11163 RVA: 0x00324C38 File Offset: 0x00322E38
	public T method_4<T>(Class312 backRequest, GClass650 backResponse)
	{
		string responseJsonText = this.method_5(backRequest, backResponse);
		return this.method_7<T>(backRequest, responseJsonText);
	}

	// Token: 0x06002B9C RID: 11164 RVA: 0x00324C58 File Offset: 0x00322E58
	public string method_5(Class312 backRequest, GClass650 bResponse)
	{
		byte[] array = bResponse.responseData;
		int responseDataLength = bResponse.responseDataLength;
		string responseText = bResponse.responseText;
		long num = (long)bResponse.responseCode;
		Dictionary<string, string> responseHeaders = bResponse.responseHeaders;
		string text = DataHandlerClass.smethod_0(responseHeaders);
		if (array != null && (array.Length != 0 || responseDataLength != 0 || !string.IsNullOrEmpty(responseText) || num != 0L || (responseHeaders != null && responseHeaders.Count != 0)))
		{
			string text2;
			if (this.Bool_0)
			{
				try
				{
					if (!string.IsNullOrEmpty(text))
					{
						GClass651.Logger.LogTrace("{0} encrypted with {1}", new object[]
						{
							backRequest.CurSelectedURLFull,
							text
						});
						array = this.method_0(array, text);
					}
					text2 = Pooled9LevelZLib.DecompressNonAlloc(array, responseDataLength, null);
					if (string.IsNullOrEmpty(text2))
					{
						throw new GException5("Empty result of DecompressNonAlloc");
					}
					goto IL_21F;
				}
				catch (Exception innerException)
				{
					DataHandlerClass.ToString(responseHeaders, "\n");
					string text3 = string.Concat(new string[]
					{
						"Decompress error: ",
						responseText,
						". Data length:",
						(array == null) ? "null" : "0",
						". Text:",
						responseText ?? "null",
						"."
					});
					GClass651.Logger.LogTrace(text3, Array.Empty<object>());
					this.method_2();
					throw new GException5(text3, innerException);
				}
			}
			if (string.IsNullOrEmpty(responseText))
			{
				long num2 = num;
				string s;
				if (responseHeaders != null && responseHeaders.TryGetValue("STATUS", out s))
				{
					long.TryParse(s, out num2);
				}
				DataHandlerClass.ToString(responseHeaders, "\n");
				string text4 = string.Format("Empty text received: (parsed:{0}). Data length:{1}. Text length:{2}.", num2, (array == null) ? "null" : responseDataLength.ToString(), (responseText == null) ? "null" : "0");
				GClass651.Logger.LogTrace(text4, Array.Empty<object>());
				this.method_2();
				throw new GException5(text4);
			}
			text2 = responseText;
			if (!string.IsNullOrEmpty(text))
			{
				GClass651.Logger.LogTrace("{0} encrypted with {1}", new object[]
				{
					backRequest.CurSelectedURLFull,
					text
				});
				array = this.method_0(array, text);
				text2 = Encoding.UTF8.GetString(array);
				GClass651.Logger.LogTrace(text2, Array.Empty<object>());
			}
			IL_21F:
			if (responseHeaders != null)
			{
				this.method_6(responseHeaders);
			}
			float num3 = (float)bResponse.stopwatch.ElapsedMilliseconds / 1000f;
			if (GClass651.Logger.IsEnabled(LogLevel.Trace))
			{
				GClass651.Logger.LogTrace("ParseResponseToText: id [{0}]: {1}, time: {2} seconds\r\n responseHeaders:{3} \r\n{4}", new object[]
				{
					backRequest.RequestId,
					backRequest.CurSelectedURLFull,
					num3,
					DataHandlerClass.ToString(responseHeaders, "\n"),
					text2
				});
			}
			return text2;
		}
		this.method_2();
		throw new GException5(string.Format("Empty response received. Zipped:{0}. Data length:{1}", this.Bool_0, (array == null) ? "null" : "0"));
	}

	// Token: 0x06002B9D RID: 11165 RVA: 0x00324F44 File Offset: 0x00323144
	public void method_6(IDictionary<string, string> responseHeaders)
	{
		foreach (KeyValuePair<string, string> keyValuePair in responseHeaders)
		{
			string text;
			string text2;
			keyValuePair.Deconstruct(out text, out text2);
			string text3 = text;
			string text4 = text2;
			if (!(text3.ToUpper() != "SET-COOKIE") || text3.Contains("PHPSESSID="))
			{
				foreach (string text5 in text4.Split(';', StringSplitOptions.None))
				{
					int num = text5.IndexOf("PHPSESSID=", StringComparison.Ordinal);
					if (num >= 0)
					{
						GClass651.PhpSessionId = text5.Substring(num).Substring("PHPSESSID=".Length);
						break;
					}
				}
			}
		}
	}

	// Token: 0x06002B9E RID: 11166 RVA: 0x00325014 File Offset: 0x00323214
	public T method_7<T>(Class312 backRequest, string responseJsonText)
	{
		GenericParsedJsonResponseClass<T> genericParsedJsonResponseClass;
		try
		{
			GClass648 gclass = responseJsonText.ParseJsonTo(Array.Empty<JsonConverter>());
			genericParsedJsonResponseClass = new GenericParsedJsonResponseClass<T>
			{
				err = gclass.err,
				errmsg = gclass.errmsg,
				crc = gclass.crc,
				data = (gclass.data.IsNotNull() ? gclass.data.ParseJsonTo(Array.Empty<JsonConverter>()) : ((backRequest.CachedResponse == null || !backRequest.CachedResponse.data.IsNotNull()) ? default(T) : ((backRequest.DefaultObjectInCaseOfCache != null) ? ((T)((object)backRequest.DefaultObjectInCaseOfCache)) : backRequest.CachedResponse.data.ParseJsonTo(Array.Empty<JsonConverter>()))))
			};
		}
		catch (JsonSerializationException ex)
		{
			JsonParserClass.LogJsonDeserializationError<T>(responseJsonText);
			string text = (ex.InnerException != null) ? ("\nInner exception: " + ex.InnerException.Message) : string.Empty;
			GClass651.Logger.LogError(string.Concat(new string[]
			{
				"JSON parsing error in response to ",
				backRequest.CurSelectedURLFull,
				"\r\nJSON parsing into ",
				typeof(T).FullName,
				" failed on response:\r\n",
				responseJsonText,
				"\r\nError details: ",
				ex.Message,
				text
			}), Array.Empty<object>());
			GClass2634.LogExceptionWithFullStackTrace(ex, "JSON parsing error in response to " + backRequest.CurSelectedURLFull);
			throw new GException5(string.Format("JSON parsing error in response to {0} at line {1}, position {2}: {3}{4}", new object[]
			{
				backRequest.CurSelectedURLFull,
				ex.LineNumber,
				ex.LinePosition,
				ex.Message,
				text
			}), ex);
		}
		catch (Exception ex2)
		{
			GClass651.Logger.LogError("JSON parsing into " + typeof(T).FullName + " failed on response:\r\n" + responseJsonText, Array.Empty<object>());
			GClass2634.LogExceptionWithFullStackTrace(ex2, "JSON parsing error in response to " + backRequest.CurSelectedURLFull);
			throw new GException5("In response to " + backRequest.CurSelectedURLFull + ": " + ex2.Message, ex2);
		}
		if (genericParsedJsonResponseClass.err == 0 && genericParsedJsonResponseClass.errmsg == null)
		{
			GClass648 cachedResponse = backRequest.CachedResponse;
			uint num = (cachedResponse != null) ? cachedResponse.crc : 0U;
			GClass651.Logger.LogDebug(string.Concat(new string[]
			{
				"crc: ",
				genericParsedJsonResponseClass.crc.ToString(),
				" requestCacheConfigured: ",
				backRequest.CacheValidationConfigured.ToString(),
				" url: ",
				backRequest.CurSelectedURLFull
			}), Array.Empty<object>());
			if (backRequest.ShouldUseCache && genericParsedJsonResponseClass.crc != 0U && genericParsedJsonResponseClass.crc != num)
			{
				backRequest.SaveResponseToCache(responseJsonText);
			}
			return genericParsedJsonResponseClass.data;
		}
		throw new GException2(genericParsedJsonResponseClass.err, genericParsedJsonResponseClass.errmsg);
	}

	// Token: 0x040022C1 RID: 8897
	[NonSerialized]
	public const int Int_0 = 16;

	// Token: 0x040022C2 RID: 8898
	[NonSerialized]
	public static byte[] Byte_0 = Encoding.UTF8.GetBytes("A@l*vx*0ZRL9@IZDfRXShD9J");

	// Token: 0x040022C3 RID: 8899
	[NonSerialized]
	public static ObjectPool<byte[]> ObjectPool_0;

	// Token: 0x040022C4 RID: 8900
	[NonSerialized]
	public DateTime DateTime_0;

	// Token: 0x040022C5 RID: 8901
	[CompilerGenerated]
	private Action<EBackendErrorCode, string> action_0;

	// Token: 0x040022C6 RID: 8902
	[CompilerGenerated]
	private Action<ERequestErrorHandlingResult> action_1;

	// Token: 0x040022C7 RID: 8903
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040022C8 RID: 8904
	[NonSerialized]
	public GDelegate8 Gdelegate8_0;

	// Token: 0x040022C9 RID: 8905
	[NonSerialized]
	public StringBuilder StringBuilder_0 = new StringBuilder(256);

	// Token: 0x040022CA RID: 8906
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0200230B RID: 8971
	public class Class314 : IPooledObjectPolicy<byte[]>
	{
		// Token: 0x06010FCC RID: 69580 RVA: 0x00230CB0 File Offset: 0x0022EEB0
		public byte[] Create()
		{
			return new byte[16];
		}

		// Token: 0x06010FCD RID: 69581 RVA: 0x00230CB9 File Offset: 0x0022EEB9
		public bool Return(byte[] obj)
		{
			Array.Clear(obj, 0, 16);
			return true;
		}
	}

	// Token: 0x0200230C RID: 8972
	public struct Struct29<T>
	{
		// Token: 0x0400D27E RID: 53886
		public T ParsedObject;

		// Token: 0x0400D27F RID: 53887
		public string ResponseText;
	}

	// Token: 0x0200230D RID: 8973
	[CompilerGenerated]
	[Serializable]
	public class Class315
	{
		// Token: 0x06010FD1 RID: 69585 RVA: 0x00230CE1 File Offset: 0x0022EEE1
		public void method_0()
		{
			if (Singleton<Class2723>.Instantiated)
			{
				Singleton<Class2723>.Instance.method_0(CancellationToken.None).HandleExceptions();
				return;
			}
			GClass651.Logger.LogInfo("ConnectionDiagnostics not started", Array.Empty<object>());
		}

		// Token: 0x0400D280 RID: 53888
		public static readonly DataHandlerClass.Class315 class315_0 = new DataHandlerClass.Class315();

		// Token: 0x0400D281 RID: 53889
		public static Action action_0;
	}

	// Token: 0x0200230E RID: 8974
	[CompilerGenerated]
	public class Class316<T>
	{
		// Token: 0x06010FD3 RID: 69587 RVA: 0x00648720 File Offset: 0x00646920
		public ERequestErrorHandlingResult method_0(int code, string message)
		{
			try
			{
				Action<EBackendErrorCode, string> action_ = this.DataHandlerClass.action_0;
				if (action_ != null)
				{
					action_(GClass866<EBackendErrorCode>.GetValue(code), message);
				}
			}
			catch (Exception e)
			{
				GClass651.Logger.LogException(e);
			}
			ERequestErrorHandlingResult erequestErrorHandlingResult = ERequestErrorHandlingResult.Default;
			bool abortOnFail = this.backRequest.HandlingMode == ERequestHandlingMode.AbortOnFail;
			if (this.backRequest.HandlingMode != ERequestHandlingMode.Ignore)
			{
				erequestErrorHandlingResult = this.DataHandlerClass.Gdelegate8_0(code, message, abortOnFail);
				try
				{
					Action<ERequestErrorHandlingResult> action_2 = this.DataHandlerClass.action_1;
					if (action_2 != null)
					{
						action_2(erequestErrorHandlingResult);
					}
				}
				catch (Exception e2)
				{
					GClass651.Logger.LogException(e2);
				}
				return erequestErrorHandlingResult;
			}
			return ERequestErrorHandlingResult.Default;
		}

		// Token: 0x06010FD4 RID: 69588 RVA: 0x00230D1B File Offset: 0x0022EF1B
		public ERequestErrorHandlingResult method_1(GException4 netwExc)
		{
			if (netwExc.Code >= 501 && netwExc.Code <= 506)
			{
				if (netwExc.Code != 505)
				{
					return this.method_0(netwExc.Code, netwExc.Message);
				}
			}
			return ERequestErrorHandlingResult.Default;
		}

		// Token: 0x06010FD5 RID: 69589 RVA: 0x00230D5A File Offset: 0x0022EF5A
		public void method_2()
		{
			this.backRequest.SetupDataBlock(this.DataHandlerClass.Bool_0);
		}

		// Token: 0x0400D282 RID: 53890
		public DataHandlerClass DataHandlerClass;

		// Token: 0x0400D283 RID: 53891
		public Class312 backRequest;
	}

	// Token: 0x0200230F RID: 8975
	[CompilerGenerated]
	public class Class317
	{
		// Token: 0x06010FD7 RID: 69591 RVA: 0x006487D4 File Offset: 0x006469D4
		public string method_0(string current, KeyValuePair<string, string> item)
		{
			return string.Concat(new string[]
			{
				current,
				"{",
				item.Key,
				":",
				item.Value,
				"}",
				this.separator
			});
		}

		// Token: 0x0400D284 RID: 53892
		public string separator;
	}

	// Token: 0x02002310 RID: 8976
	[CompilerGenerated]
	public class Class318<T>
	{
		// Token: 0x06010FD9 RID: 69593 RVA: 0x00230D82 File Offset: 0x0022EF82
		public T method_0()
		{
			return this.backRequest.CachedResponse.data.ParseJsonTo(Array.Empty<JsonConverter>());
		}

		// Token: 0x06010FDA RID: 69594 RVA: 0x00230D9E File Offset: 0x0022EF9E
		public string method_1()
		{
			return this.DataHandlerClass.method_5(this.backRequest, this.responseData);
		}

		// Token: 0x06010FDB RID: 69595 RVA: 0x00230DB7 File Offset: 0x0022EFB7
		public T method_2()
		{
			return this.DataHandlerClass.method_7<T>(this.backRequest, this.responseText);
		}

		// Token: 0x0400D285 RID: 53893
		public Class312 backRequest;

		// Token: 0x0400D286 RID: 53894
		public DataHandlerClass DataHandlerClass;

		// Token: 0x0400D287 RID: 53895
		public GClass650 responseData;

		// Token: 0x0400D288 RID: 53896
		public string responseText;
	}
}
