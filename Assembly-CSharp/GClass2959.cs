using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x02001791 RID: 6033
public class GClass2959
{
	// Token: 0x0600BE34 RID: 48692 RVA: 0x005349CC File Offset: 0x00532BCC
	public Task<ObservedPlayerControllerClass> CreateInstance(int id, GStruct330 message)
	{
		GClass2959.Struct824 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<ObservedPlayerControllerClass>.Create();
		@struct.id = id;
		@struct.message = message;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2959.Struct824>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}
}
