using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using UnityEngine;

// Token: 0x0200128A RID: 4746
public class GClass2342
{
	// Token: 0x06009716 RID: 38678 RVA: 0x001DC5A8 File Offset: 0x001DA7A8
	public bool IsValid(Profile.ETraderType vendor, out GClass2344 sceneInfo)
	{
		return this.narrateScenes.TryGetValue(vendor, out sceneInfo);
	}

	// Token: 0x06009717 RID: 38679 RVA: 0x004C1A84 File Offset: 0x004BFC84
	public Task Load(Profile.ETraderType vendor)
	{
		GClass2342.Struct541 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2342_0 = this;
		@struct.vendor = vendor;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2342.Struct541>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009718 RID: 38680 RVA: 0x004C1AD0 File Offset: 0x004BFCD0
	public Task UnloadAll()
	{
		GClass2342.Struct542 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2342_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2342.Struct542>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009719 RID: 38681 RVA: 0x001DC5B7 File Offset: 0x001DA7B7
	public bool GetSceneInfo(Profile.ETraderType vendor, out GClass2344 scene)
	{
		return this.narrateScenes.TryGetValue(vendor, out scene);
	}

	// Token: 0x04007C69 RID: 31849
	public readonly Dictionary<Profile.ETraderType, GClass2344> narrateScenes = new Dictionary<Profile.ETraderType, GClass2344>
	{
		{
			Profile.ETraderType.Fence,
			new GClass2344
			{
				sceneName = "Vendors_Fence",
				playerPosition = new Vector3(48.7f, 0.2f, 2f),
				targetPosition = new Vector3(49.5f, 1.1f, -1.9f)
			}
		},
		{
			Profile.ETraderType.Mechanic,
			new GClass2344
			{
				sceneName = "Vendors_Mechanic",
				playerPosition = new Vector3(88.6f, 0.1f, -3.4f),
				targetPosition = new Vector3(84.8f, 1f, -3.4f)
			}
		},
		{
			Profile.ETraderType.Prapor,
			new GClass2344
			{
				sceneName = "Vendors_Prapor",
				playerPosition = new Vector3(116.2f, 34.3f, 0.7f),
				targetPosition = new Vector3(116.2f, 35.6f, -2.7f)
			}
		},
		{
			Profile.ETraderType.Terapevt,
			new GClass2344
			{
				sceneName = "Vendors_Therapist",
				playerPosition = new Vector3(146.7f, 0.2f, 0.9f),
				targetPosition = new Vector3(143.6f, 1.1f, 1.8f)
			}
		},
		{
			Profile.ETraderType.Lightkeeper,
			new GClass2344
			{
				sceneName = "Ligtkeeper_test_scene",
				playerPosition = new Vector3(178.2f, 13.8f, 93.3f),
				targetPosition = new Vector3(175.3f, 15.2f, 93.3f)
			}
		}
	};

	// Token: 0x04007C6A RID: 31850
	public readonly List<GClass2343> commonScenes = new List<GClass2343>
	{
		new GClass2343
		{
			sceneName = "Vendors_Scripts"
		}
	};

	// Token: 0x04007C6B RID: 31851
	[NonSerialized]
	public HashSet<Task> HashSet_0 = new HashSet<Task>();
}
