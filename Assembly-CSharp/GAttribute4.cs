using System;

// Token: 0x020004CB RID: 1227
[AttributeUsage(AttributeTargets.Field)]
public class GAttribute4 : Attribute
{
	// Token: 0x1700070A RID: 1802
	// (get) Token: 0x0600291B RID: 10523 RVA: 0x00191F8F File Offset: 0x0019018F
	public string Comment
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x0600291C RID: 10524 RVA: 0x00191F97 File Offset: 0x00190197
	public GAttribute4(string commentText)
	{
		this.String_0 = commentText;
	}

	// Token: 0x04002095 RID: 8341
	[NonSerialized]
	public string String_0;
}
