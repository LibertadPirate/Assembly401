using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

// Token: 0x02001495 RID: 5269
public class GClass2460
{
	// Token: 0x17001943 RID: 6467
	// (get) Token: 0x0600A8CF RID: 43215 RVA: 0x001E8621 File Offset: 0x001E6821
	public bool Enabled
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x17001944 RID: 6468
	// (get) Token: 0x0600A8D0 RID: 43216 RVA: 0x001E8629 File Offset: 0x001E6829
	public bool Disabled
	{
		get
		{
			return !this.Bool_0;
		}
	}

	// Token: 0x0600A8D1 RID: 43217 RVA: 0x004FA31C File Offset: 0x004F851C
	public virtual Task Start(CancellationToken token)
	{
		GClass2460.Struct743 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2460_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2460.Struct743>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8D2 RID: 43218 RVA: 0x004FA360 File Offset: 0x004F8560
	public virtual Task Complete(CancellationToken token)
	{
		GClass2460.Struct742 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2460_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2460.Struct742>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8D3 RID: 43219 RVA: 0x001E8634 File Offset: 0x001E6834
	public virtual void Cancel()
	{
		this.Bool_0 = false;
		Action action_ = this.Action_2;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600A8D4 RID: 43220 RVA: 0x001E864D File Offset: 0x001E684D
	public void OnStart(Action callback)
	{
		this.Action_0 = callback;
	}

	// Token: 0x0600A8D5 RID: 43221 RVA: 0x001E8656 File Offset: 0x001E6856
	public void OnComplete(Action callback)
	{
		this.Action_1 = callback;
	}

	// Token: 0x0600A8D6 RID: 43222 RVA: 0x001E865F File Offset: 0x001E685F
	public void OnCancel(Action callback)
	{
		this.Action_2 = callback;
	}

	// Token: 0x04008871 RID: 34929
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04008872 RID: 34930
	[NonSerialized]
	public Action Action_1;

	// Token: 0x04008873 RID: 34931
	[NonSerialized]
	public Action Action_2;

	// Token: 0x04008874 RID: 34932
	[NonSerialized]
	public bool Bool_0;
}
