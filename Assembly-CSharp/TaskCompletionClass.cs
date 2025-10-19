using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x020017DB RID: 6107
public class TaskCompletionClass : TaskCompletionSource<bool>
{
	// Token: 0x0600C16F RID: 49519 RVA: 0x001F847F File Offset: 0x001F667F
	public void Complete()
	{
		base.TrySetResult(true);
	}

	// Token: 0x0600C170 RID: 49520 RVA: 0x001F8489 File Offset: 0x001F6689
	public TaskCompletionClass WithCompleteByTimeout(string name, float t, Action callback = null)
	{
		this.method_0(name, t, callback).HandleExceptions();
		return this;
	}

	// Token: 0x0600C171 RID: 49521 RVA: 0x0053F17C File Offset: 0x0053D37C
	public Task method_0(string name, float t, Action callback = null)
	{
		TaskCompletionClass.Struct883 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.TaskCompletionClass = this;
		@struct.name = name;
		@struct.t = t;
		@struct.callback = callback;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<TaskCompletionClass.Struct883>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}
}
