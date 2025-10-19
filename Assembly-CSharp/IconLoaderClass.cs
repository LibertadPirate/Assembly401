using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x02001D5A RID: 7514
public class IconLoaderClass
{
	// Token: 0x0600E5F6 RID: 58870 RVA: 0x00210F32 File Offset: 0x0020F132
	public IconLoaderClass(ISession session)
	{
		this.ISession = session;
	}

	// Token: 0x0600E5F7 RID: 58871 RVA: 0x00210F57 File Offset: 0x0020F157
	public void GetIcon(string url, Action<Sprite> callback)
	{
		this.method_0(url, this.Dictionary_0, callback).HandleExceptions();
	}

	// Token: 0x0600E5F8 RID: 58872 RVA: 0x005AAE98 File Offset: 0x005A9098
	public Task<Sprite> LoadAvatar(string avatar)
	{
		if (string.IsNullOrEmpty(avatar))
		{
			return Task.FromResult<Sprite>(null);
		}
		TaskCompletionSource<Sprite> taskCompletionSource = new TaskCompletionSource<Sprite>();
		this.method_0(avatar, this.Dictionary_1, new Action<Sprite>(taskCompletionSource.SetResult)).HandleExceptions();
		return taskCompletionSource.Task;
	}

	// Token: 0x0600E5F9 RID: 58873 RVA: 0x005AAEE0 File Offset: 0x005A90E0
	public Task method_0(string url, Dictionary<string, Sprite> cache, Action<Sprite> callback)
	{
		IconLoaderClass.Struct990 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.IconLoaderClass = this;
		@struct.url = url;
		@struct.cache = cache;
		@struct.callback = callback;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<IconLoaderClass.Struct990>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0400AE1C RID: 44572
	[NonSerialized]
	public Dictionary<string, Sprite> Dictionary_0 = new Dictionary<string, Sprite>();

	// Token: 0x0400AE1D RID: 44573
	[NonSerialized]
	public Dictionary<string, Sprite> Dictionary_1 = new Dictionary<string, Sprite>();

	// Token: 0x0400AE1E RID: 44574
	[NonSerialized]
	public ISession ISession;
}
