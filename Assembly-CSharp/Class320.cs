using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine.Networking;

// Token: 0x02000537 RID: 1335
public class Class320 : Interface2
{
	// Token: 0x06002BBA RID: 11194 RVA: 0x00325550 File Offset: 0x00323750
	public Task<GClass650> WaitResponse(string url, byte[] data, Dictionary<string, string> headers, int timeoutSeconds)
	{
		Class320.Struct35 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass650>.Create();
		@struct.class320_0 = this;
		@struct.url = url;
		@struct.data = data;
		@struct.headers = headers;
		@struct.timeoutSeconds = timeoutSeconds;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class320.Struct35>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002BBB RID: 11195 RVA: 0x003255B4 File Offset: 0x003237B4
	public Task<GClass650> method_0(string url, UnityWebRequest request, Stopwatch stopwatch)
	{
		Class320.Struct34 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass650>.Create();
		@struct.url = url;
		@struct.request = request;
		@struct.stopwatch = stopwatch;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class320.Struct34>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}
}
