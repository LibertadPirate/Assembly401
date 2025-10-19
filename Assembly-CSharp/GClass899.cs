using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;

// Token: 0x0200072D RID: 1837
public class GClass899
{
	// Token: 0x06003CDE RID: 15582 RVA: 0x00362FDC File Offset: 0x003611DC
	public static Task<GClass899> InstantiateSingleton()
	{
		GClass899.Struct100 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass899>.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass899.Struct100>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06003CDF RID: 15583 RVA: 0x0019FE29 File Offset: 0x0019E029
	public void method_0()
	{
		this.IEasyAssets = Singleton<IEasyAssets>.Instance;
	}

	// Token: 0x06003CE0 RID: 15584 RVA: 0x00363018 File Offset: 0x00361218
	public Task<Voice> LoadVoice(string name)
	{
		GClass899.Struct101 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Voice>.Create();
		@struct.gclass899_0 = this;
		@struct.name = name;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass899.Struct101>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06003CE1 RID: 15585 RVA: 0x00363064 File Offset: 0x00361264
	public Task<TagBank> TakeVoice(string voiceName, EPhraseTrigger trigger = EPhraseTrigger.OnMutter)
	{
		GClass899.Struct102 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<TagBank>.Create();
		@struct.gclass899_0 = this;
		@struct.voiceName = voiceName;
		@struct.trigger = trigger;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass899.Struct102>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06003CE2 RID: 15586 RVA: 0x003630B8 File Offset: 0x003612B8
	public Task<TagBank> method_1(string voiceName, EPhraseTrigger trigger)
	{
		GClass899.Struct99 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<TagBank>.Create();
		@struct.gclass899_0 = this;
		@struct.voiceName = voiceName;
		@struct.trigger = trigger;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass899.Struct99>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06003CE3 RID: 15587 RVA: 0x0036310C File Offset: 0x0036130C
	public void UnloadVoices()
	{
		foreach (DependencyGraphClass<IEasyBundle>.GClass1661 gclass in this.List_0)
		{
			gclass.Release();
		}
		this.List_0.Clear();
		this.Dictionary_0.Clear();
	}

	// Token: 0x04003200 RID: 12800
	[NonSerialized]
	public Dictionary<string, Voice> Dictionary_0 = new Dictionary<string, Voice>();

	// Token: 0x04003201 RID: 12801
	[NonSerialized]
	public List<DependencyGraphClass<IEasyBundle>.GClass1661> List_0 = new List<DependencyGraphClass<IEasyBundle>.GClass1661>();

	// Token: 0x04003202 RID: 12802
	[NonSerialized]
	public IEasyAssets IEasyAssets;
}
