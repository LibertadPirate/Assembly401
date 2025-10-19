using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02001202 RID: 4610
public class GClass2287 : Operation
{
	// Token: 0x060090AE RID: 37038 RVA: 0x001D8D70 File Offset: 0x001D6F70
	public static GClass2287 smethod_0(ServerScenesDataStruct preset, IAssetsManager assetsManager, bool loadFirstAsSingle, bool loadInParallelMode, bool allowSceneActivation, CancellationToken cancellationToken = default(CancellationToken), IProgress<float> progress = null)
	{
		GClass2287 gclass = new GClass2287();
		gclass.IAssetsManager = assetsManager;
		gclass.Bool_1 = loadFirstAsSingle;
		gclass.Bool_2 = loadInParallelMode;
		gclass.Bool_3 = allowSceneActivation;
		gclass.CancellationToken_0 = cancellationToken;
		gclass.Iprogress_0 = progress;
		gclass.method_0(preset).HandleExceptions();
		return gclass;
	}

	// Token: 0x060090AF RID: 37039 RVA: 0x001D8DB0 File Offset: 0x001D6FB0
	public static GClass2287 smethod_1(ScenesPreset preset, IAssetsManager assetsManager, bool loadFirstAsSingle, bool loadInParallelMode, bool allowSceneActivation, CancellationToken cancellationToken = default(CancellationToken), IProgress<float> progress = null)
	{
		GClass2287 gclass = new GClass2287();
		gclass.IAssetsManager = assetsManager;
		gclass.Bool_1 = loadFirstAsSingle;
		gclass.Bool_2 = loadInParallelMode;
		gclass.Bool_3 = allowSceneActivation;
		gclass.CancellationToken_0 = cancellationToken;
		gclass.Iprogress_0 = progress;
		gclass.method_1(preset).HandleExceptions();
		return gclass;
	}

	// Token: 0x170015FB RID: 5627
	// (get) Token: 0x060090B0 RID: 37040 RVA: 0x001D8DF0 File Offset: 0x001D6FF0
	// (set) Token: 0x060090B1 RID: 37041 RVA: 0x001D8DF8 File Offset: 0x001D6FF8
	public bool IsCanceled { get; set; }

	// Token: 0x060090B2 RID: 37042 RVA: 0x004AF2B0 File Offset: 0x004AD4B0
	public Task method_0(ServerScenesDataStruct preset)
	{
		GClass2287.Struct347 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2287_0 = this;
		@struct.preset = preset;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2287.Struct347>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060090B3 RID: 37043 RVA: 0x004AF2FC File Offset: 0x004AD4FC
	public Task method_1(ScenesPreset preset)
	{
		GClass2287.Struct346 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2287_0 = this;
		@struct.preset = preset;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2287.Struct346>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060090B4 RID: 37044 RVA: 0x004AF348 File Offset: 0x004AD548
	public Task method_2(IList<ResourceKey> scenes, IProgress<float> progress = null)
	{
		GClass2287.Struct349 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2287_0 = this;
		@struct.scenes = scenes;
		@struct.progress = progress;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2287.Struct349>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060090B5 RID: 37045 RVA: 0x004AF39C File Offset: 0x004AD59C
	public Task method_3(IList<ResourceKey> scenes, IProgress<float> progress = null)
	{
		GClass2287.Struct348 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2287_0 = this;
		@struct.scenes = scenes;
		@struct.progress = progress;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2287.Struct348>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060090B6 RID: 37046 RVA: 0x004AF3F0 File Offset: 0x004AD5F0
	public Task method_4(IList<ResourceKey> scenes, IProgress<float> progress = null)
	{
		GClass2287.Struct345 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2287_0 = this;
		@struct.scenes = scenes;
		@struct.progress = progress;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2287.Struct345>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060090B7 RID: 37047 RVA: 0x004AF444 File Offset: 0x004AD644
	public string method_5()
	{
		string text = "";
		for (int i = 0; i < this.List_0.Count; i++)
		{
			GClass3968 gclass = this.List_0[i];
			if (gclass.Failed)
			{
				text = text + gclass.Error + "; ";
			}
		}
		return text;
	}

	// Token: 0x060090B8 RID: 37048 RVA: 0x001D8E01 File Offset: 0x001D7001
	public void method_6(string error)
	{
		GClass2287.Class395_0.LogError(error, Array.Empty<object>());
		this.Error = error;
	}

	// Token: 0x060090B9 RID: 37049 RVA: 0x001D8E1A File Offset: 0x001D701A
	public void method_7()
	{
		this.Error = "Cancelled";
		this.IsCanceled = true;
		GClass2287.Class395_0.LogInfo(this.Error, Array.Empty<object>());
	}

	// Token: 0x060090BC RID: 37052 RVA: 0x001D8E6D File Offset: 0x001D706D
	[CompilerGenerated]
	public float method_8(float x)
	{
		this.Float_0 += x;
		this.Float_0 = Mathf.Clamp(this.Float_0, 0f, (float)this.Int_0);
		return this.Float_0 / (float)this.Int_0;
	}

	// Token: 0x04007941 RID: 31041
	[NonSerialized]
	public static GClass2287.Class395 Class395_0 = new GClass2287.Class395();

	// Token: 0x04007942 RID: 31042
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04007943 RID: 31043
	[NonSerialized]
	public IAssetsManager IAssetsManager;

	// Token: 0x04007944 RID: 31044
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04007945 RID: 31045
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04007946 RID: 31046
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04007947 RID: 31047
	[NonSerialized]
	public CancellationToken CancellationToken_0;

	// Token: 0x04007948 RID: 31048
	[NonSerialized]
	public IProgress<float> Iprogress_0;

	// Token: 0x04007949 RID: 31049
	[NonSerialized]
	public List<GClass3968> List_0 = new List<GClass3968>();

	// Token: 0x0400794A RID: 31050
	[NonSerialized]
	public List<GClass2287> List_1 = new List<GClass2287>();

	// Token: 0x0400794B RID: 31051
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400794C RID: 31052
	[NonSerialized]
	public int Int_0;

	// Token: 0x02002A7F RID: 10879
	public class Class395 : LoggerClass
	{
		// Token: 0x06012A3F RID: 76351 RVA: 0x00242DCC File Offset: 0x00240FCC
		public Class395() : base("scenes", LoggerMode.Add, false)
		{
		}
	}

	// Token: 0x02002A80 RID: 10880
	[CompilerGenerated]
	[Serializable]
	public class Class1459
	{
		// Token: 0x06012A42 RID: 76354 RVA: 0x00242DEF File Offset: 0x00240FEF
		public bool method_0(ScenesPreset child)
		{
			return child != null;
		}

		// Token: 0x0400F16C RID: 61804
		public static readonly GClass2287.Class1459 class1459_0 = new GClass2287.Class1459();

		// Token: 0x0400F16D RID: 61805
		public static Func<ScenesPreset, bool> func_0;
	}
}
