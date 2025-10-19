using System;
using System.Diagnostics;

// Token: 0x02000D1D RID: 3357
public abstract class GClass1372
{
	// Token: 0x06006880 RID: 26752 RVA: 0x001BDAC5 File Offset: 0x001BBCC5
	[Conditional("SERIALIZATION_VALIDATION")]
	public static void DefineDependedCheck(this ISerializer stream, uint checkNumber, string message = null)
	{
		stream.SerializeCheck(checkNumber, message);
	}
}
