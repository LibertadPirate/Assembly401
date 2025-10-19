using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;

// Token: 0x02001B38 RID: 6968
public class GClass3521 : GClass3519
{
	// Token: 0x0600D381 RID: 54145 RVA: 0x00203E29 File Offset: 0x00202029
	public GClass3521(ushort id, TraderControllerClass controller, AbstractQuestControllerClass questController, QuestClass quest) : base(id, controller, questController, quest)
	{
	}

	// Token: 0x0600D382 RID: 54146 RVA: 0x0056E9CC File Offset: 0x0056CBCC
	public override Task<IResult> ExecuteAsync()
	{
		GClass3521.Struct924 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.gclass3521_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3521.Struct924>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D383 RID: 54147 RVA: 0x00203E36 File Offset: 0x00202036
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1992
		{
			Operation = this,
			QuestId = this.QuestClass.Id
		};
	}

	// Token: 0x0600D384 RID: 54148 RVA: 0x00203E5A File Offset: 0x0020205A
	public override void Dispose()
	{
	}
}
