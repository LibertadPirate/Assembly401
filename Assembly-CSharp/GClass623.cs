using System;

// Token: 0x020004CD RID: 1229
public class GClass623<T, U, V>
{
	// Token: 0x06002930 RID: 10544 RVA: 0x00191FEC File Offset: 0x001901EC
	public GClass623(T PrimaryKey, U SecondaryKey, V Val)
	{
		this.PrimaryKey = PrimaryKey;
		this.SecondaryKey = SecondaryKey;
		this.Value = Val;
	}

	// Token: 0x0400209A RID: 8346
	public T PrimaryKey;

	// Token: 0x0400209B RID: 8347
	public U SecondaryKey;

	// Token: 0x0400209C RID: 8348
	public V Value;
}
