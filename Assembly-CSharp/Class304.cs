using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using JetBrains.Annotations;
using NLog;

// Token: 0x02000523 RID: 1315
public class Class304
{
	// Token: 0x17000753 RID: 1875
	// (get) Token: 0x06002B32 RID: 11058 RVA: 0x00193695 File Offset: 0x00191895
	public GInterface17 Cache
	{
		get
		{
			return this.Class310_0;
		}
	}

	// Token: 0x17000754 RID: 1876
	// (get) Token: 0x06002B33 RID: 11059 RVA: 0x0019369D File Offset: 0x0019189D
	// (set) Token: 0x06002B34 RID: 11060 RVA: 0x001936A5 File Offset: 0x001918A5
	public bool Destroyed { get; set; }

	// Token: 0x17000755 RID: 1877
	// (get) Token: 0x06002B35 RID: 11061 RVA: 0x001936AE File Offset: 0x001918AE
	public string String_0
	{
		get
		{
			return GClass651.AppVersion;
		}
	}

	// Token: 0x17000756 RID: 1878
	// (get) Token: 0x06002B36 RID: 11062 RVA: 0x001936B5 File Offset: 0x001918B5
	[CanBeNull]
	public string String_1
	{
		get
		{
			return GClass651.PhpSessionId;
		}
	}

	// Token: 0x17000757 RID: 1879
	// (get) Token: 0x06002B37 RID: 11063 RVA: 0x001936BC File Offset: 0x001918BC
	public DateTime DateTime_0
	{
		get
		{
			return this.DataHandlerClass.LastSucceedResponse;
		}
	}

	// Token: 0x06002B38 RID: 11064 RVA: 0x001936C9 File Offset: 0x001918C9
	public Class304(DataHandlerClass httpTransport, Class321 wsTransport, Class310 cache = null)
	{
		this.Class310_0 = cache;
		this.Class386_0 = new Class304.Class386(LoggerMode.Add);
		this.DataHandlerClass = httpTransport;
		this.Class321_0 = wsTransport;
	}

	// Token: 0x06002B39 RID: 11065 RVA: 0x001936F2 File Offset: 0x001918F2
	public void method_0(bool webDiagnosticsEnabled)
	{
		this.DataHandlerClass.WebDiagnosticsEnabled = webDiagnosticsEnabled;
	}

	// Token: 0x06002B3A RID: 11066 RVA: 0x00323CB0 File Offset: 0x00321EB0
	public void method_1(string url, float delay, CancellationToken cts, bool inBackground = true, object @params = null)
	{
		Class304.Struct21 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.class304_0 = this;
		@struct.url = url;
		@struct.delay = delay;
		@struct.cts = cts;
		@struct.inBackground = inBackground;
		@struct.@params = @params;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<Class304.Struct21>(ref @struct);
	}

	// Token: 0x06002B3B RID: 11067 RVA: 0x00323D14 File Offset: 0x00321F14
	public void AddNotification(string notificationType, Action<string> action)
	{
		try
		{
			this.Class321_0.AddNotificationToHandle(notificationType, action);
		}
		catch (Exception e)
		{
			GClass651.Logger.LogException(e);
			throw;
		}
	}

	// Token: 0x06002B3C RID: 11068 RVA: 0x00323D50 File Offset: 0x00321F50
	public void RemoveNotificationHandling(string notificationType)
	{
		try
		{
			this.Class321_0.RemoveHandlingNotification(notificationType);
		}
		catch (Exception e)
		{
			GClass651.Logger.LogException(e);
			throw;
		}
	}

	// Token: 0x06002B3D RID: 11069 RVA: 0x00323D8C File Offset: 0x00321F8C
	public Task<T> method_2<T>(Class312 backRequest)
	{
		Class304.Struct22<T> @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<T>.Create();
		@struct.class304_0 = this;
		@struct.backRequest = backRequest;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class304.Struct22<T>>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002B3E RID: 11070 RVA: 0x00323DD8 File Offset: 0x00321FD8
	public Task<T> method_3<T>(LegacyParamsStruct request)
	{
		Class304.Struct23<T> @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<T>.Create();
		@struct.class304_0 = this;
		@struct.request = request;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class304.Struct23<T>>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002B3F RID: 11071 RVA: 0x00323E24 File Offset: 0x00322024
	public Task<IResult> method_4(LegacyParamsStruct request)
	{
		Class304.Struct24 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.class304_0 = this;
		@struct.request = request;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class304.Struct24>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002B40 RID: 11072 RVA: 0x00323E70 File Offset: 0x00322070
	public Task method_5<T>(LegacyParamsStruct request, Callback<T> onFinished)
	{
		Class304.Struct25<T> @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class304_0 = this;
		@struct.request = request;
		@struct.onFinished = onFinished;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class304.Struct25<T>>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002B41 RID: 11073 RVA: 0x00323EC4 File Offset: 0x003220C4
	public Task<IResult> method_6(LegacyParamsStruct request, Callback onFinished)
	{
		Class304.Struct27 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.class304_0 = this;
		@struct.request = request;
		@struct.onFinished = onFinished;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class304.Struct27>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002B42 RID: 11074 RVA: 0x00323F18 File Offset: 0x00322118
	public Task method_7()
	{
		Class304.Struct28 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class304_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class304.Struct28>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002B43 RID: 11075 RVA: 0x00193700 File Offset: 0x00191900
	public void method_8(IEnumerable<string> wssMethods)
	{
		if (wssMethods == null)
		{
			throw new Exception("RequestsMadeThroughLobby collection is null, so it's not presented in parsed data.");
		}
		this.HashSet_0 = new HashSet<string>(wssMethods);
	}

	// Token: 0x06002B44 RID: 11076 RVA: 0x00323F5C File Offset: 0x0032215C
	public Task<Result<T>> method_9<T>(LegacyParamsStruct request)
	{
		Class304.Struct26<T> @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Result<T>>.Create();
		@struct.class304_0 = this;
		@struct.request = request;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class304.Struct26<T>>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002B45 RID: 11077 RVA: 0x0019371C File Offset: 0x0019191C
	public ETransportProtocolType method_10(string methodPath)
	{
		if (this.Bool_0 && this.HashSet_0 != null && this.HashSet_0.Contains(methodPath))
		{
			return ETransportProtocolType.WSS;
		}
		return ETransportProtocolType.HTTPS;
	}

	// Token: 0x06002B46 RID: 11078 RVA: 0x00323FA8 File Offset: 0x003221A8
	public static string GetMd5Hash(string input)
	{
		string result;
		using (MD5 md = MD5.Create())
		{
			byte[] array = md.ComputeHash(Encoding.UTF8.GetBytes(input));
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(array[i].ToString("x2"));
			}
			result = stringBuilder.ToString();
		}
		return result;
	}

	// Token: 0x06002B47 RID: 11079 RVA: 0x0019373F File Offset: 0x0019193F
	[CompilerGenerated]
	public void method_11(IResult result)
	{
		Interlocked.Exchange(ref this.Int_0, 0);
	}

	// Token: 0x04002280 RID: 8832
	[NonSerialized]
	public Class304.Class386 Class386_0;

	// Token: 0x04002281 RID: 8833
	[CanBeNull]
	[NonSerialized]
	public Class310 Class310_0;

	// Token: 0x04002282 RID: 8834
	[NonSerialized]
	public DataHandlerClass DataHandlerClass;

	// Token: 0x04002283 RID: 8835
	[NonSerialized]
	public Class321 Class321_0;

	// Token: 0x04002284 RID: 8836
	[NonSerialized]
	public string[] String_0_1;

	// Token: 0x04002285 RID: 8837
	[NonSerialized]
	public string[] String_1_1;

	// Token: 0x04002286 RID: 8838
	[NonSerialized]
	public Class304.EBackEndCoreState EbackEndCoreState_0;

	// Token: 0x04002287 RID: 8839
	[NonSerialized]
	public int Int_0;

	// Token: 0x04002288 RID: 8840
	[NonSerialized]
	public HashSet<string> HashSet_0;

	// Token: 0x04002289 RID: 8841
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400228A RID: 8842
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x020022FF RID: 8959
	public class Class386 : LoggerClass
	{
		// Token: 0x06010FB8 RID: 69560 RVA: 0x00230BFD File Offset: 0x0022EDFD
		public Class386(LoggerMode mode) : base(LogManager.GetLogger("backend"), mode, false)
		{
		}
	}

	// Token: 0x02002300 RID: 8960
	public enum EBackEndCoreState
	{
		// Token: 0x0400D248 RID: 53832
		Free,
		// Token: 0x0400D249 RID: 53833
		Stopping,
		// Token: 0x0400D24A RID: 53834
		Stopped
	}

	// Token: 0x02002301 RID: 8961
	[CompilerGenerated]
	public class Class309<T>
	{
		// Token: 0x06010FBA RID: 69562 RVA: 0x00230C19 File Offset: 0x0022EE19
		public void method_0()
		{
			this.backRequest.SetupCacheValidation(this.class304_0.Class310_0);
		}

		// Token: 0x0400D24B RID: 53835
		public Class312 backRequest;

		// Token: 0x0400D24C RID: 53836
		public Class304 class304_0;
	}
}
