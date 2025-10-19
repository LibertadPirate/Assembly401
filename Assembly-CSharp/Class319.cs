using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

// Token: 0x0200052E RID: 1326
public class Class319 : Interface2
{
	// Token: 0x06002B9F RID: 11167 RVA: 0x00325314 File Offset: 0x00323514
	public Task<GClass650> WaitResponse(string url, byte[] data, Dictionary<string, string> headers, int timeoutSeconds)
	{
		Class319.Struct33 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass650>.Create();
		@struct.class319_0 = this;
		@struct.url = url;
		@struct.data = data;
		@struct.headers = headers;
		@struct.timeoutSeconds = timeoutSeconds;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class319.Struct33>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002BA0 RID: 11168 RVA: 0x00325378 File Offset: 0x00323578
	public Task<GClass650> method_0(string url, HttpWebRequest request, Stopwatch stopwatch)
	{
		Class319.Struct32 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass650>.Create();
		@struct.url = url;
		@struct.request = request;
		@struct.stopwatch = stopwatch;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class319.Struct32>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002BA1 RID: 11169 RVA: 0x003253CC File Offset: 0x003235CC
	public bool method_1(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslpolicyerrors)
	{
		if (sslpolicyerrors != SslPolicyErrors.None)
		{
			GClass651.Logger.LogError("SSL certificate error: {0}", new object[]
			{
				GClass866<SslPolicyErrors>.GetName(sslpolicyerrors)
			});
			return false;
		}
		bool flag = SslCertPatchClass.ValidateCertificate(certificate);
		if (!flag)
		{
			LoggerClass logger = GClass651.Logger;
			string str = "Certificate validation error! Key ";
			string publicKeyString = certificate.GetPublicKeyString();
			logger.LogError(str + ((publicKeyString != null) ? publicKeyString.ToLower() : null) + " doesn't match to any related keys", Array.Empty<object>());
		}
		return flag;
	}
}
