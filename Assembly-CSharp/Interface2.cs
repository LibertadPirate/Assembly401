using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// Token: 0x02000534 RID: 1332
public interface Interface2
{
	// Token: 0x06002BAC RID: 11180
	Task<GClass650> WaitResponse(string url, byte[] data, Dictionary<string, string> headers, int timeoutSeconds);
}
