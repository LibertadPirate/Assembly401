using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x020017E0 RID: 6112
public class GClass2950 : GClass2905<GClass2890, GClass2950.GStruct364>
{
	// Token: 0x0600C184 RID: 49540 RVA: 0x001F8515 File Offset: 0x001F6715
	public static GClass2950 CreateInstance()
	{
		return new GClass2950();
	}

	// Token: 0x0600C185 RID: 49541 RVA: 0x0053F434 File Offset: 0x0053D634
	public override GClass2950.GStruct364 Start(GClass2890 input)
	{
		this.method_0(this.TaskCompletionClass, input.RangeValue, input.LastRangeValue);
		return new GClass2950.GStruct364
		{
			Complete = this.TaskCompletionClass.Task
		};
	}

	// Token: 0x0600C186 RID: 49542 RVA: 0x001F851C File Offset: 0x001F671C
	public override void FastForward()
	{
		this.TaskCompletionClass.Complete();
	}

	// Token: 0x0600C187 RID: 49543 RVA: 0x0053F478 File Offset: 0x0053D678
	public Task method_0(TaskCompletionClass safeTaskCompleteSource, int targetValue, int currentValue)
	{
		GClass2950.Struct884 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2950_0 = this;
		@struct.safeTaskCompleteSource = safeTaskCompleteSource;
		@struct.targetValue = targetValue;
		@struct.currentValue = currentValue;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2950.Struct884>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x04009923 RID: 39203
	[NonSerialized]
	public TaskCompletionClass TaskCompletionClass = new TaskCompletionClass();

	// Token: 0x02002FDE RID: 12254
	public struct GStruct364 : GInterface320
	{
		// Token: 0x1700313F RID: 12607
		// (get) Token: 0x06013A64 RID: 80484 RVA: 0x0024D438 File Offset: 0x0024B638
		// (set) Token: 0x06013A65 RID: 80485 RVA: 0x0024D440 File Offset: 0x0024B640
		public Task Complete { readonly get; set; }

		// Token: 0x04010732 RID: 67378
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;
	}
}
