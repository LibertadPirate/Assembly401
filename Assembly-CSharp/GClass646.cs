using System;
using System.Threading.Tasks;
using Comfort.Common;

// Token: 0x02000522 RID: 1314
public abstract class GClass646
{
	// Token: 0x06002B31 RID: 11057 RVA: 0x00193663 File Offset: 0x00191863
	public static void SetFromRequestResult<T>(this TaskCompletionSource<T> completionSource, Result<T> result)
	{
		if (result.Failed)
		{
			completionSource.SetException(new GException1(result.ErrorCode, result.Error));
			return;
		}
		completionSource.SetResult(result.Value);
	}
}
