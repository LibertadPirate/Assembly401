using System;
using System.Runtime.CompilerServices;

// Token: 0x02000541 RID: 1345
public class GException1 : GException0
{
	// Token: 0x17000784 RID: 1924
	// (get) Token: 0x06002BEC RID: 11244 RVA: 0x00193CE5 File Offset: 0x00191EE5
	public int Code { get; }

	// Token: 0x06002BED RID: 11245 RVA: 0x00193CED File Offset: 0x00191EED
	public GException1(int code, string message) : base(message)
	{
		this.Code = code;
	}

	// Token: 0x06002BEE RID: 11246 RVA: 0x00193CFD File Offset: 0x00191EFD
	public GException1(int code, string message, Exception innerException) : base(message, innerException)
	{
	}

	// Token: 0x06002BEF RID: 11247 RVA: 0x003258F4 File Offset: 0x00323AF4
	public override string ToString()
	{
		return this.Code.ToString() + ", " + base.ToString();
	}

	// Token: 0x040022FE RID: 8958
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;
}
