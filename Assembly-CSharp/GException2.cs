using System;

// Token: 0x02000542 RID: 1346
public class GException2 : GException1
{
	// Token: 0x06002BF0 RID: 11248 RVA: 0x00193D07 File Offset: 0x00191F07
	public GException2(int code, string message) : base(code, message)
	{
	}

	// Token: 0x06002BF1 RID: 11249 RVA: 0x00193D11 File Offset: 0x00191F11
	public GException2(int code, string message, Exception innerException) : base(code, message, innerException)
	{
	}
}
