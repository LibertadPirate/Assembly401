using System;
using System.Net;

// Token: 0x02000544 RID: 1348
public class GException4 : GException3
{
	// Token: 0x17000785 RID: 1925
	// (get) Token: 0x06002BF4 RID: 11252 RVA: 0x00193D31 File Offset: 0x00191F31
	public HttpStatusCode StatusCode
	{
		get
		{
			return (HttpStatusCode)base.Code;
		}
	}

	// Token: 0x06002BF5 RID: 11253 RVA: 0x00193D39 File Offset: 0x00191F39
	public GException4(int code, string message) : base(code, message)
	{
	}

	// Token: 0x06002BF6 RID: 11254 RVA: 0x00193D43 File Offset: 0x00191F43
	public GException4(int code, string message, Exception innerException) : base(code, message, innerException)
	{
	}
}
