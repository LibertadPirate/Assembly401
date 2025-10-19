using System;

// Token: 0x02000545 RID: 1349
public class GException5 : GException3
{
	// Token: 0x06002BF7 RID: 11255 RVA: 0x00193D4E File Offset: 0x00191F4E
	public GException5(string message) : base(9001, message)
	{
	}

	// Token: 0x06002BF8 RID: 11256 RVA: 0x00193D5C File Offset: 0x00191F5C
	public GException5(string message, Exception innerException) : base(9001, message, innerException)
	{
	}
}
