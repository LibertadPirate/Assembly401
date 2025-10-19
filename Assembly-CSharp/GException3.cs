using System;

// Token: 0x02000543 RID: 1347
public class GException3 : GException1
{
	// Token: 0x06002BF2 RID: 11250 RVA: 0x00193D1C File Offset: 0x00191F1C
	public GException3(int code, string message) : base(code, message)
	{
	}

	// Token: 0x06002BF3 RID: 11251 RVA: 0x00193D26 File Offset: 0x00191F26
	public GException3(int code, string message, Exception innerException) : base(code, message, innerException)
	{
	}
}
