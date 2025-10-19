using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using UnityEngine.SceneManagement;

// Token: 0x02001203 RID: 4611
public abstract class GClass2288
{
	// Token: 0x060090BD RID: 37053 RVA: 0x004AF498 File Offset: 0x004AD698
	public static Task<GClass2288.GClass2289> Load(ResourceKey preset)
	{
		GClass2288.Struct350 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass2288.GClass2289>.Create();
		@struct.preset = preset;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2288.Struct350>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060090BE RID: 37054 RVA: 0x004AF4DC File Offset: 0x004AD6DC
	public static Task Unload(GClass2288.GClass2289 sceneToken)
	{
		GClass2288.Struct352 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.sceneToken = sceneToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2288.Struct352>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060090BF RID: 37055 RVA: 0x004AF520 File Offset: 0x004AD720
	public static Task LoadScene(string sceneName, LoadSceneMode loadSceneMode, Action<float> progressCallback = null)
	{
		GClass2288.Struct351 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.sceneName = sceneName;
		@struct.loadSceneMode = loadSceneMode;
		@struct.progressCallback = progressCallback;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2288.Struct351>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060090C0 RID: 37056 RVA: 0x004AF574 File Offset: 0x004AD774
	public static Task UnloadScene(string sceneName, Action<float> progressCallback = null)
	{
		GClass2288.Struct353 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.sceneName = sceneName;
		@struct.progressCallback = progressCallback;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2288.Struct353>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x02002A86 RID: 10886
	public class GClass2289
	{
		// Token: 0x0400F195 RID: 61845
		public ScenesPreset ScenesPreset;

		// Token: 0x0400F196 RID: 61846
		public DependencyGraphClass<IEasyBundle>.GClass1661 Resources;
	}
}
