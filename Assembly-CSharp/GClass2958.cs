using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x02001790 RID: 6032
public class GClass2958 : Dictionary<int, ObservedPlayerControllerClass>
{
	// Token: 0x0600BE31 RID: 48689 RVA: 0x001F630F File Offset: 0x001F450F
	public GClass2958(GClass2959 factory)
	{
		this.Gclass2959_0 = factory;
	}

	// Token: 0x0600BE32 RID: 48690 RVA: 0x00534950 File Offset: 0x00532B50
	public Task CreateInstance(int id, GStruct330 message)
	{
		GClass2958.Struct823 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2958_0 = this;
		@struct.id = id;
		@struct.message = message;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2958.Struct823>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE33 RID: 48691 RVA: 0x005349A4 File Offset: 0x00532BA4
	public void RemoveInstance(int id)
	{
		ObservedPlayerControllerClass observedPlayerControllerClass;
		if (base.TryGetValue(id, out observedPlayerControllerClass))
		{
			observedPlayerControllerClass.Dispose();
			base.Remove(id);
		}
	}

	// Token: 0x040097A8 RID: 38824
	[NonSerialized]
	public GClass2959 Gclass2959_0;
}
