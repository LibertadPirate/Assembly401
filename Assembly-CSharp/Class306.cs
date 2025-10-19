using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine.Networking;

// Token: 0x02001257 RID: 4695
public class Class306 : BackendAbstractClass<ISession>, IBackendInterface<ISession>, IBackendStatus
{
	// Token: 0x060094A1 RID: 38049 RVA: 0x004BBF68 File Offset: 0x004BA168
	public static Class306 smethod_0(VersionNumberClass version, string backendUrl, string cacheDir, ESessionMode sessionMode, string deviceId = null, bool developMode = false, string phpSessionId = null, GDelegate8 failHandler = null)
	{
		UnityWebRequest.ClearCookieCache();
		if (string.IsNullOrEmpty(deviceId))
		{
			deviceId = Class1467.smethod_0();
		}
		DataHandlerClass httpTransport = new DataHandlerClass("EFT Client " + version.Major, phpSessionId, true, failHandler);
		Class321 wsTransport = new Class321();
		return new Class306(httpTransport, wsTransport, version, backendUrl.smethod_1(), Class304.GetMd5Hash(deviceId), developMode, sessionMode, new Class310(cacheDir));
	}

	// Token: 0x060094A2 RID: 38050 RVA: 0x004BBFCC File Offset: 0x004BA1CC
	public Class306(DataHandlerClass httpTransport, Class321 wsTransport, VersionNumberClass version, string backendUrl, string deviceId, bool developMode, ESessionMode sessionMode, Class310 cache) : base(httpTransport, wsTransport, version, backendUrl, deviceId, developMode, sessionMode, cache)
	{
	}

	// Token: 0x060094A3 RID: 38051 RVA: 0x004BBFEC File Offset: 0x004BA1EC
	public override ISession vmethod_0(LoginResponseClass loginDataResponse)
	{
		GClass1392 backend = loginDataResponse.backend;
		return new Class308(this.DataHandlerClass, this.Class321_0, backend, loginDataResponse, this.Class310_0, this.EsessionMode_0);
	}

	// Token: 0x060094A4 RID: 38052 RVA: 0x004BC020 File Offset: 0x004BA220
	public override Task Logout()
	{
		Class306.Struct492 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class306_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class306.Struct492>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094A5 RID: 38053 RVA: 0x001DB577 File Offset: 0x001D9777
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_12()
	{
		return base.Logout();
	}

	// Token: 0x02002B73 RID: 11123
	[CompilerGenerated]
	public class Class1576
	{
		// Token: 0x06012DA7 RID: 77223 RVA: 0x00244F0F File Offset: 0x0024310F
		public void method_0()
		{
			this.taskSource.SetResult(true);
		}

		// Token: 0x0400F629 RID: 63017
		public TaskCompletionSource<bool> taskSource;
	}
}
