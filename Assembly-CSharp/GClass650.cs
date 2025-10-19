using System;
using System.Collections.Generic;
using System.Diagnostics;

// Token: 0x02000535 RID: 1333
public class GClass650 : IDisposable
{
	// Token: 0x06002BAD RID: 11181 RVA: 0x00325438 File Offset: 0x00323638
	public GClass650(int code, string error, Dictionary<string, string> headers, byte[] data, int dataLength, string textResponse, Stopwatch watch)
	{
		this.responseCode = code;
		this.responseHeaders = headers;
		if (data != null)
		{
			this.responseData = new byte[data.Length];
			Array.Copy(data, 0, this.responseData, 0, data.Length);
		}
		this.responseText = textResponse;
		this.stopwatch = watch;
		this.errorText = error;
		this.responseDataLength = dataLength;
	}

	// Token: 0x06002BAE RID: 11182 RVA: 0x00193A07 File Offset: 0x00191C07
	public GClass650(string error, int code = 0)
	{
		this.responseCode = code;
		this.errorText = error;
		this.responseHeaders = null;
		this.responseData = null;
		this.responseDataLength = 0;
		this.responseText = string.Empty;
		this.stopwatch = null;
	}

	// Token: 0x06002BAF RID: 11183 RVA: 0x003254A0 File Offset: 0x003236A0
	public void Dispose()
	{
		this.errorText = string.Empty;
		this.responseText = string.Empty;
		this.responseCode = -1;
		this.stopwatch = null;
		this.responseData = null;
		this.responseDataLength = 0;
		if (this.responseHeaders != null)
		{
			this.responseHeaders.Clear();
			this.responseHeaders = null;
		}
	}

	// Token: 0x040022D4 RID: 8916
	public int responseCode;

	// Token: 0x040022D5 RID: 8917
	public Dictionary<string, string> responseHeaders;

	// Token: 0x040022D6 RID: 8918
	public byte[] responseData;

	// Token: 0x040022D7 RID: 8919
	public int responseDataLength;

	// Token: 0x040022D8 RID: 8920
	public string responseText;

	// Token: 0x040022D9 RID: 8921
	public Stopwatch stopwatch;

	// Token: 0x040022DA RID: 8922
	public string errorText;
}
