using System;
using MultiFlare;
using Unity.Collections;
using Unity.Jobs;

// Token: 0x020009B1 RID: 2481
public class GClass1028 : GClass1027
{
	// Token: 0x17000BDE RID: 3038
	// (get) Token: 0x06005143 RID: 20803 RVA: 0x001AE309 File Offset: 0x001AC509
	public override bool IsInstant
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06005144 RID: 20804 RVA: 0x001AE30C File Offset: 0x001AC50C
	public GClass1028(ProFlareAtlas atlas, FlareOverlapSettings settings, GClass1030 lightStorage) : base(atlas, settings, lightStorage)
	{
		this.FlareOverlapSettings_0 = settings;
		this.Gclass1030_1 = lightStorage;
	}

	// Token: 0x06005145 RID: 20805 RVA: 0x003CB08C File Offset: 0x003C928C
	public override JobHandle ScheduleInternal(JobHandle dependsOn, NativeList<GStruct74> flares, NativeList<GStruct75> gpuData)
	{
		NativeArray<GStruct75> data = gpuData.AsDeferredJobArray();
		JobHandle jobHandle = new GStruct79(this.Gclass1030_1, flares, this.FlareOverlapSettings_0, gpuData).Schedule(flares.Length, 100, dependsOn);
		if (this.FlareOverlapSettings_0.IsNvEnabled)
		{
			return jobHandle;
		}
		return new GStruct78(data, this.FlareOverlapSettings_0).Schedule(jobHandle);
	}

	// Token: 0x040047D9 RID: 18393
	[NonSerialized]
	public FlareOverlapSettings FlareOverlapSettings_0;

	// Token: 0x040047DA RID: 18394
	[NonSerialized]
	public GClass1030 Gclass1030_1;
}
