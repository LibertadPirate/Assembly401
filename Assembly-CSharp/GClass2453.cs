using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

// Token: 0x0200142F RID: 5167
public class GClass2453
{
	// Token: 0x170018C0 RID: 6336
	// (get) Token: 0x0600A5ED RID: 42477 RVA: 0x001E61F4 File Offset: 0x001E43F4
	public Dictionary<Item, PlayerModelLoader> LoadedPlayerModels { get; } = new Dictionary<Item, PlayerModelLoader>();

	// Token: 0x0600A5EE RID: 42478 RVA: 0x004F36B4 File Offset: 0x004F18B4
	public Task<GameObject> Load(InventoryEquipment equipment, InventoryController inventoryController, Dictionary<string, StashItemModelSpawnPoint> stashObjectsSpawnPoints, Dictionary<string, MongoID> mannequinPoses, CancellationTokenSource cts)
	{
		GClass2453.Struct683 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GameObject>.Create();
		@struct.gclass2453_0 = this;
		@struct.equipment = equipment;
		@struct.inventoryController = inventoryController;
		@struct.stashObjectsSpawnPoints = stashObjectsSpawnPoints;
		@struct.mannequinPoses = mannequinPoses;
		@struct.cts = cts;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2453.Struct683>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A5EF RID: 42479 RVA: 0x004F3724 File Offset: 0x004F1924
	public Task<bool> method_0(CancellationTokenSource cts)
	{
		GClass2453.Struct685 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.gclass2453_0 = this;
		@struct.cts = cts;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2453.Struct685>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A5F0 RID: 42480 RVA: 0x004F3770 File Offset: 0x004F1970
	public Task<DependencyGraphClass<IEasyBundle>.GClass1661> method_1(List<GClass3682> suits)
	{
		GClass2453.Struct684 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<DependencyGraphClass<IEasyBundle>.GClass1661>.Create();
		@struct.suits = suits;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2453.Struct684>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A5F1 RID: 42481 RVA: 0x004F37B4 File Offset: 0x004F19B4
	public static List<GClass3682> GetLowerSuits(EPlayerSide playerSide)
	{
		IEnumerable<GClass3682> availableSuites = Singleton<CustomizationSolverClass>.Instance.GetAvailableSuites(playerSide);
		List<GClass3682> list = new List<GClass3682>();
		foreach (GClass3682 gclass in availableSuites)
		{
			GClass3684 gclass2 = gclass as GClass3684;
			if (gclass2 != null && !gclass2.DisableForMannequin)
			{
				list.Add(gclass2);
			}
		}
		GClass3684 item = new GClass3684
		{
			Id = "6644d32235d958070c02642e",
			Feet = "6644d32235d958070c02642e"
		};
		list.Insert(0, item);
		return list;
	}

	// Token: 0x0600A5F2 RID: 42482 RVA: 0x004F384C File Offset: 0x004F1A4C
	public static GClass3682 GetSelectedLowerSuit(string mannequinId, List<GClass3682> lowerSuites)
	{
		GClass2453.Class1994 @class = new GClass2453.Class1994();
		@class.savedMannequinLowerSuitItemId = PlayerPrefs.GetString(string.Format("MannequinSuit {0} {1}", mannequinId, EBodyModelPart.Feet));
		GClass3682 result;
		if (@class.savedMannequinLowerSuitItemId.IsNullOrEmpty())
		{
			if ((result = lowerSuites[0]) != null)
			{
				return result;
			}
		}
		else if ((result = lowerSuites.FirstOrDefault(new Func<GClass3682, bool>(@class.method_0))) != null)
		{
			return result;
		}
		result = lowerSuites[0];
		return result;
	}

	// Token: 0x0600A5F3 RID: 42483 RVA: 0x001E61FC File Offset: 0x001E43FC
	public static List<GClass3680> GetMannequinPoses(bool onlyAvailable)
	{
		if (!onlyAvailable)
		{
			return Singleton<CustomizationSolverClass>.Instance.HideoutMannequinPoses.ToList<GClass3680>();
		}
		return Singleton<CustomizationSolverClass>.Instance.GetAvailableHideoutMannequinPoses().ToList<GClass3680>();
	}

	// Token: 0x0600A5F4 RID: 42484 RVA: 0x004F38B4 File Offset: 0x004F1AB4
	public static GClass3680 GetSelectedMannequinPose(MongoID? selectedPoseItemId)
	{
		GClass2453.Class1995 @class = new GClass2453.Class1995();
		@class.selectedPoseItemId = selectedPoseItemId;
		MongoID value = @class.selectedPoseItemId.GetValueOrDefault();
		if (@class.selectedPoseItemId == null)
		{
			value = "67600aa8e9db590d5601665f";
			@class.selectedPoseItemId = new MongoID?(value);
		}
		return GClass2453.GetMannequinPoses(false).FirstOrDefault(new Func<GClass3680, bool>(@class.method_0));
	}

	// Token: 0x0600A5F5 RID: 42485 RVA: 0x004F3918 File Offset: 0x004F1B18
	public void method_2(Dictionary<EquipmentSlot, Transform> alternativeBones, PlayerModelLoader playerModelLoader)
	{
		foreach (KeyValuePair<EquipmentSlot, Transform> keyValuePair in alternativeBones)
		{
			EquipmentSlot equipmentSlot;
			Transform transform;
			keyValuePair.Deconstruct(out equipmentSlot, out transform);
			EquipmentSlot equipmentSlot2 = equipmentSlot;
			Transform transform2 = transform;
			PlayerBody.EquipmentSlotClass equipmentSlotClass;
			if (!playerModelLoader.PlayerBody.SlotViews.TryGetByKey(equipmentSlot2, out equipmentSlotClass))
			{
				Debug.LogError(string.Format("InventoryEquipmentStashLoader: No slot view for slot {0}. Skipping.", equipmentSlot2));
			}
			else
			{
				InventoryEquipmentStashItemModel positionTuner;
				if (!transform2.gameObject.TryGetComponent<InventoryEquipmentStashItemModel>(out positionTuner))
				{
					positionTuner = transform2.gameObject.AddComponent<InventoryEquipmentStashItemModel>();
				}
				equipmentSlotClass.SetPositionTuner(positionTuner);
			}
		}
	}

	// Token: 0x0600A5F6 RID: 42486 RVA: 0x004F39C4 File Offset: 0x004F1BC4
	public Task UpdateAnimator(Item item, CancellationTokenSource cts)
	{
		GClass2453.Struct686 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2453_0 = this;
		@struct.item = item;
		@struct.cts = cts;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2453.Struct686>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A5F7 RID: 42487 RVA: 0x004F3A18 File Offset: 0x004F1C18
	public Dictionary<EquipmentSlot, Transform> method_3(Item item, Dictionary<string, StashItemModelSpawnPoint> stashObjectsSpawnPoints)
	{
		string id = item.Parent.Container.ID;
		Dictionary<EquipmentSlot, Transform> dictionary = new Dictionary<EquipmentSlot, Transform>();
		foreach (KeyValuePair<string, StashItemModelSpawnPoint> keyValuePair in stashObjectsSpawnPoints)
		{
			string text;
			StashItemModelSpawnPoint stashItemModelSpawnPoint;
			keyValuePair.Deconstruct(out text, out stashItemModelSpawnPoint);
			string text2 = text;
			StashItemModelSpawnPoint stashItemModelSpawnPoint2 = stashItemModelSpawnPoint;
			EquipmentSlot key;
			if (GClass866<EquipmentSlot>.TryGetValueByName(text2.Replace(id, ""), out key))
			{
				dictionary.Add(key, stashItemModelSpawnPoint2.transform);
			}
		}
		return dictionary;
	}

	// Token: 0x0600A5F8 RID: 42488 RVA: 0x004F3AAC File Offset: 0x004F1CAC
	public LastPlayerStateClass method_4(InventoryEquipment equipment)
	{
		string text = PlayerPrefs.GetString(string.Format("MannequinSuit {0} {1}", equipment.Id, EBodyModelPart.Feet));
		if (text.IsNullOrEmpty())
		{
			text = "6644d32235d958070c02642e";
		}
		return new LastPlayerStateClass(new GClass1410
		{
			Side = EPlayerSide.Bear
		}, new GClass2197
		{
			{
				EBodyModelPart.Body,
				new MongoID("6644d2ffd85107e63500a61c")
			},
			{
				EBodyModelPart.Feet,
				new MongoID(text)
			},
			{
				EBodyModelPart.Head,
				new MongoID("6644d2da35d958070c02642c")
			}
		}, equipment);
	}

	// Token: 0x0600A5F9 RID: 42489 RVA: 0x004F3B2C File Offset: 0x004F1D2C
	public Task UpdateMannequinSuit(Item equipment, GClass3682 suite)
	{
		GClass2453.Struct687 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2453_0 = this;
		@struct.equipment = equipment;
		@struct.suite = suite;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2453.Struct687>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A5FA RID: 42490 RVA: 0x004F3B80 File Offset: 0x004F1D80
	public void UpdateMannequinPose(Item equipment, string poseAnimationClipName)
	{
		PlayerModelLoader playerModelLoader;
		if (this.LoadedPlayerModels.TryGetValue(equipment, out playerModelLoader))
		{
			playerModelLoader.ModelPlayerPoser.PlayerAnimatorController.Play(poseAnimationClipName);
		}
	}

	// Token: 0x0600A5FB RID: 42491 RVA: 0x004F3BB0 File Offset: 0x004F1DB0
	public void Dispose()
	{
		CancellationTokenSource cancellationTokenSource_ = this.CancellationTokenSource_0;
		if (cancellationTokenSource_ != null)
		{
			cancellationTokenSource_.Cancel();
		}
		foreach (KeyValuePair<Item, PlayerModelLoader> keyValuePair in this.LoadedPlayerModels)
		{
			Item item;
			PlayerModelLoader playerModelLoader;
			keyValuePair.Deconstruct(out item, out playerModelLoader);
			playerModelLoader.Clear();
		}
		this.LoadedPlayerModels.Clear();
	}

	// Token: 0x04008657 RID: 34391
	[NonSerialized]
	public const string String_0 = "6644d32235d958070c02642e";

	// Token: 0x04008658 RID: 34392
	[NonSerialized]
	public const string String_1 = "6644d2ffd85107e63500a61c";

	// Token: 0x04008659 RID: 34393
	[NonSerialized]
	public const string String_2 = "6644d2da35d958070c02642c";

	// Token: 0x0400865A RID: 34394
	[NonSerialized]
	public const string String_3 = "67600aa8e9db590d5601665f";

	// Token: 0x0400865B RID: 34395
	[NonSerialized]
	public const string String_4 = "Hideout/EquipmentPresetsStand/Mannequin_animator_controller";

	// Token: 0x0400865C RID: 34396
	[NonSerialized]
	public RuntimeAnimatorController RuntimeAnimatorController_0;

	// Token: 0x0400865D RID: 34397
	[NonSerialized]
	public DependencyGraphClass<IEasyBundle>.GClass1661 Gclass1661_0;

	// Token: 0x0400865E RID: 34398
	[NonSerialized]
	public List<GClass3682> List_0 = new List<GClass3682>();

	// Token: 0x0400865F RID: 34399
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x04008660 RID: 34400
	[NonSerialized]
	public EPlayerSide EplayerSide_0;

	// Token: 0x04008661 RID: 34401
	[NonSerialized]
	public Dictionary<string, MongoID> Dictionary_0 = new Dictionary<string, MongoID>();

	// Token: 0x04008662 RID: 34402
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<Item, PlayerModelLoader> Dictionary_1;

	// Token: 0x02002DF9 RID: 11769
	[CompilerGenerated]
	[Serializable]
	public class Class1992
	{
		// Token: 0x06013537 RID: 79159 RVA: 0x00249EA7 File Offset: 0x002480A7
		public void method_0(GameObject go)
		{
			if (go != null)
			{
				go.SetActive(false);
			}
		}

		// Token: 0x06013538 RID: 79160 RVA: 0x00249EB9 File Offset: 0x002480B9
		public bool method_1(ResourceKey x)
		{
			return x != null;
		}

		// Token: 0x06013539 RID: 79161 RVA: 0x00249EC2 File Offset: 0x002480C2
		public string method_2(ResourceKey x)
		{
			return x.path;
		}

		// Token: 0x0601353A RID: 79162 RVA: 0x00249ECA File Offset: 0x002480CA
		public bool method_3(string x)
		{
			return !string.IsNullOrEmpty(x);
		}

		// Token: 0x0400FFD3 RID: 65491
		public static readonly GClass2453.Class1992 class1992_0 = new GClass2453.Class1992();

		// Token: 0x0400FFD4 RID: 65492
		public static Action<GameObject> action_0;

		// Token: 0x0400FFD5 RID: 65493
		public static Func<ResourceKey, bool> func_0;

		// Token: 0x0400FFD6 RID: 65494
		public static Func<ResourceKey, string> func_1;

		// Token: 0x0400FFD7 RID: 65495
		public static Func<string, bool> func_2;
	}

	// Token: 0x02002DFA RID: 11770
	[CompilerGenerated]
	public class Class1993
	{
		// Token: 0x0601353C RID: 79164 RVA: 0x00249EDD File Offset: 0x002480DD
		public ResourceKey method_0(GClass3682 x)
		{
			return this.solver.GetBundle(x.MainBodyPartItem);
		}

		// Token: 0x0601353D RID: 79165 RVA: 0x00249EF0 File Offset: 0x002480F0
		public string method_1(GClass3682 x)
		{
			ResourceKey watchPrefab = this.solver.GetWatchBundle(x.MainBodyPartItem).WatchPrefab;
			if (watchPrefab == null)
			{
				return null;
			}
			return watchPrefab.path;
		}

		// Token: 0x0400FFD8 RID: 65496
		public CustomizationSolverClass solver;
	}

	// Token: 0x02002DFB RID: 11771
	[CompilerGenerated]
	public class Class1994
	{
		// Token: 0x0601353F RID: 79167 RVA: 0x006C07C4 File Offset: 0x006BE9C4
		public bool method_0(GClass3682 s)
		{
			return s.MainBodyPartItem.EqualsToString(this.savedMannequinLowerSuitItemId);
		}

		// Token: 0x0400FFD9 RID: 65497
		public string savedMannequinLowerSuitItemId;
	}

	// Token: 0x02002DFC RID: 11772
	[CompilerGenerated]
	public class Class1995
	{
		// Token: 0x06013541 RID: 79169 RVA: 0x006C07E8 File Offset: 0x006BE9E8
		public bool method_0(GClass3680 availablePose)
		{
			return availablePose.Id == this.selectedPoseItemId;
		}

		// Token: 0x0400FFDA RID: 65498
		public MongoID? selectedPoseItemId;
	}

	// Token: 0x02002DFD RID: 11773
	[CompilerGenerated]
	public class Class1996
	{
		// Token: 0x06013543 RID: 79171 RVA: 0x00249F2B File Offset: 0x0024812B
		public bool method_0(GClass3682 s)
		{
			return s.MainBodyPartItem == this.suite.MainBodyPartItem;
		}

		// Token: 0x0400FFDB RID: 65499
		public GClass3682 suite;
	}
}
