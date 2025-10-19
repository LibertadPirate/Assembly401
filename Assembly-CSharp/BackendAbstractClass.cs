using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;

// Token: 0x02001251 RID: 4689
public abstract class BackendAbstractClass<T> : Class304 where T : IBackEndSession
{
	// Token: 0x17001641 RID: 5697
	// (get) Token: 0x060093A5 RID: 37797 RVA: 0x001DAF44 File Offset: 0x001D9144
	// (set) Token: 0x060093A6 RID: 37798 RVA: 0x001DAF4C File Offset: 0x001D914C
	public BackendStatus Status { get; set; }

	// Token: 0x17001642 RID: 5698
	// (get) Token: 0x060093A7 RID: 37799 RVA: 0x001DAF55 File Offset: 0x001D9155
	// (set) Token: 0x060093A8 RID: 37800 RVA: 0x001DAF5D File Offset: 0x001D915D
	public T Session { get; set; }

	// Token: 0x17001643 RID: 5699
	// (get) Token: 0x060093A9 RID: 37801 RVA: 0x001DAF66 File Offset: 0x001D9166
	public ESessionMode SessionMode
	{
		get
		{
			return this.EsessionMode_0;
		}
	}

	// Token: 0x060093AA RID: 37802 RVA: 0x001DAF6E File Offset: 0x001D916E
	public BackendAbstractClass(DataHandlerClass httpTransport, Class321 wsTransport, VersionNumberClass version, string backendUrl, string deviceId, bool developMode, ESessionMode sessionMode, Class310 cache) : base(httpTransport, wsTransport, cache)
	{
		this.VersionNumberClass = version;
		this.EsessionMode_0 = sessionMode;
		this.String_2 = backendUrl;
		this.String_3 = deviceId;
		this.Bool_2 = developMode;
		this.Status = BackendStatus.Stopped;
	}

	// Token: 0x060093AB RID: 37803 RVA: 0x004B84EC File Offset: 0x004B66EC
	public Task<Result<GClass903>> Login(string login, string password)
	{
		BackendAbstractClass<T>.Struct471 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Result<GClass903>>.Create();
		@struct.class305_0 = this;
		@struct.login = login;
		@struct.password = password;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BackendAbstractClass<T>.Struct471>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060093AC RID: 37804 RVA: 0x004B8540 File Offset: 0x004B6740
	public Task<ESessionMode> GetSessionMode(ESessionMode sessionMode, bool sessionIsRecreated)
	{
		BackendAbstractClass<T>.Struct470 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<ESessionMode>.Create();
		@struct.class305_0 = this;
		@struct.sessionMode = sessionMode;
		@struct.sessionIsRecreated = sessionIsRecreated;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BackendAbstractClass<T>.Struct470>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060093AD RID: 37805 RVA: 0x004B8594 File Offset: 0x004B6794
	public Task<GClass1408> GetTemplates(GClass1408 returnInCaseOfCache)
	{
		TaskCompletionSource<GClass1408> taskCompletionSource = new TaskCompletionSource<GClass1408>();
		base.method_5<GClass1408>(new LegacyParamsStruct
		{
			Url = this.String_2 + "/client/items",
			UseCache = true,
			DefaultObjectInCaseOfCache = returnInCaseOfCache,
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			HandlingMode = ERequestHandlingMode.AbortOnFail
		}, new Callback<GClass1408>(taskCompletionSource.SetFromRequestResult<GClass1408>));
		return taskCompletionSource.Task;
	}

	// Token: 0x060093AE RID: 37806 RVA: 0x004B8614 File Offset: 0x004B6814
	public Task<T> CreateClientSession()
	{
		BackendAbstractClass<T>.Struct467 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<T>.Create();
		@struct.class305_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BackendAbstractClass<T>.Struct467>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060093AF RID: 37807 RVA: 0x004B8658 File Offset: 0x004B6858
	public virtual Task Logout()
	{
		BackendAbstractClass<T>.Struct472 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class305_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BackendAbstractClass<T>.Struct472>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060093B0 RID: 37808 RVA: 0x004B869C File Offset: 0x004B689C
	public Task Destroy()
	{
		BackendAbstractClass<T>.Struct468 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class305_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BackendAbstractClass<T>.Struct468>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060093B1 RID: 37809
	public abstract T vmethod_0(LoginResponseClass loginDataResponse);

	// Token: 0x060093B2 RID: 37810 RVA: 0x001DAFA8 File Offset: 0x001D91A8
	public void EnableDiagnostics(bool webDiagnosticsEnabled)
	{
		base.method_0(webDiagnosticsEnabled);
	}

	// Token: 0x060093B3 RID: 37811 RVA: 0x004B86E0 File Offset: 0x004B68E0
	public void RegisterDevice(string email, string activateCode, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.String_2 + "/client/game/hardwareCode/activate",
			Params = new Class4<string, string, string>(email, this.String_3, activateCode),
			Retries = LegacyParamsStruct.NoRetries,
			HandlingMode = ERequestHandlingMode.AbortOnFail
		}, callback);
	}

	// Token: 0x060093B4 RID: 37812 RVA: 0x004B8740 File Offset: 0x004B6940
	public Task RegenerateToken()
	{
		BackendAbstractClass<T>.Struct473 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class305_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BackendAbstractClass<T>.Struct473>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060093B5 RID: 37813 RVA: 0x004B8784 File Offset: 0x004B6984
	public Task ValidateVersion()
	{
		BackendAbstractClass<T>.Struct474 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class305_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BackendAbstractClass<T>.Struct474>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060093B6 RID: 37814 RVA: 0x004B87C8 File Offset: 0x004B69C8
	public Task<GClass1807> GetMainMenuLocalization(string locale)
	{
		TaskCompletionSource<GClass1807> taskCompletionSource = new TaskCompletionSource<GClass1807>();
		base.method_5<GClass1807>(new LegacyParamsStruct
		{
			Url = this.String_2 + "/client/menu/locale/" + locale,
			ParseInBackground = true,
			UseCache = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, new Callback<GClass1807>(taskCompletionSource.SetFromRequestResult<GClass1807>));
		return taskCompletionSource.Task;
	}

	// Token: 0x060093B7 RID: 37815 RVA: 0x004B8838 File Offset: 0x004B6A38
	public Task<Dictionary<string, string>> GetAvailableLanguages()
	{
		BackendAbstractClass<T>.Struct469 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Dictionary<string, string>>.Create();
		@struct.class305_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BackendAbstractClass<T>.Struct469>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x04007B59 RID: 31577
	[CompilerGenerated]
	[NonSerialized]
	public BackendStatus BackendStatus_0;

	// Token: 0x04007B5A RID: 31578
	[CompilerGenerated]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04007B5B RID: 31579
	[NonSerialized]
	public ESessionMode EsessionMode_0;

	// Token: 0x04007B5C RID: 31580
	[NonSerialized]
	public string String_2;

	// Token: 0x04007B5D RID: 31581
	[NonSerialized]
	public VersionNumberClass VersionNumberClass;

	// Token: 0x04007B5E RID: 31582
	[NonSerialized]
	public string String_3;

	// Token: 0x04007B5F RID: 31583
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x02002B39 RID: 11065
	[CompilerGenerated]
	public class Class1536
	{
		// Token: 0x06012C19 RID: 76825 RVA: 0x0024402E File Offset: 0x0024222E
		public void method_0(Result<LoginResponseClass> result)
		{
			this.loginTaskSource.SetResult(result);
		}

		// Token: 0x0400F54D RID: 62797
		public TaskCompletionSource<Result<LoginResponseClass>> loginTaskSource;
	}
}
