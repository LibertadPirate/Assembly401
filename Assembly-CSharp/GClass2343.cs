using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;

// Token: 0x0200128B RID: 4747
public class GClass2343
{
	// Token: 0x0600971B RID: 38683 RVA: 0x004C1CD8 File Offset: 0x004BFED8
	public static void CacheCurrentScenes()
	{
		GClass2343.HashSet_0.Clear();
		int sceneCount = SceneManager.sceneCount;
		for (int i = 0; i < sceneCount; i++)
		{
			GClass2343.HashSet_0.Add(SceneManager.GetSceneAt(i).name);
		}
	}

	// Token: 0x0600971C RID: 38684 RVA: 0x001DC5C6 File Offset: 0x001DA7C6
	public bool method_0()
	{
		return GClass2343.HashSet_0.Contains(this.sceneName);
	}

	// Token: 0x0600971D RID: 38685 RVA: 0x004C1D1C File Offset: 0x004BFF1C
	public Task Load()
	{
		GClass2343.Struct543 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2343_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2343.Struct543>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600971E RID: 38686 RVA: 0x004C1D60 File Offset: 0x004BFF60
	public Task Unload()
	{
		GClass2343.Struct544 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2343_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2343.Struct544>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x04007C6C RID: 31852
	public string sceneName;

	// Token: 0x04007C6D RID: 31853
	[NonSerialized]
	public static HashSet<string> HashSet_0 = new HashSet<string>();
}
