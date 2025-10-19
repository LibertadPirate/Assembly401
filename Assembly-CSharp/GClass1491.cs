using System;

// Token: 0x02000E35 RID: 3637
public class GClass1491<T> : IDisposable where T : GInterface144
{
	// Token: 0x06007109 RID: 28937 RVA: 0x001C3D08 File Offset: 0x001C1F08
	public GClass1491(T lockable)
	{
		this.Gparam_0 = lockable;
		this.Gparam_0.Locked.Value = true;
	}

	// Token: 0x0600710A RID: 28938 RVA: 0x0044B520 File Offset: 0x00449720
	public void Dispose()
	{
		T gparam_ = this.Gparam_0;
		gparam_.Locked.Value = false;
	}

	// Token: 0x04006220 RID: 25120
	[NonSerialized]
	public T Gparam_0;
}
