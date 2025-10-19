using System;
using Diz.LanguageExtensions;

// Token: 0x02000E7C RID: 3708
public class GClass1522 : Error
{
	// Token: 0x0600729D RID: 29341 RVA: 0x001C4EB5 File Offset: 0x001C30B5
	public GClass1522(string error)
	{
		this.Error = error;
	}

	// Token: 0x0600729E RID: 29342 RVA: 0x001C4EC4 File Offset: 0x001C30C4
	public override string ToString()
	{
		return this.Error;
	}

	// Token: 0x04006374 RID: 25460
	public readonly string Error;
}
