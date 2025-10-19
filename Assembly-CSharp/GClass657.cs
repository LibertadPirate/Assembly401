using System;

// Token: 0x0200053E RID: 1342
public class GClass657
{
	// Token: 0x06002BE0 RID: 11232 RVA: 0x00193C74 File Offset: 0x00191E74
	public override string ToString()
	{
		return string.Format("WSResponse:\n   Id: {0},\n   Error: {1}, \n Status: {2}", this.ID, this.Error, this.Status);
	}

	// Token: 0x040022F8 RID: 8952
	public GClass846 Result;

	// Token: 0x040022F9 RID: 8953
	public GClass657.GClass658 Error;

	// Token: 0x040022FA RID: 8954
	public string ID;

	// Token: 0x040022FB RID: 8955
	public string Method;

	// Token: 0x040022FC RID: 8956
	public string Status;

	// Token: 0x0200231B RID: 8987
	public class GClass658
	{
		// Token: 0x06010FEB RID: 69611 RVA: 0x00230E46 File Offset: 0x0022F046
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"[code: ",
				this.Code,
				", message: ",
				this.Message,
				"]"
			});
		}

		// Token: 0x0400D2DA RID: 53978
		public string Code;

		// Token: 0x0400D2DB RID: 53979
		public string Message;
	}
}
