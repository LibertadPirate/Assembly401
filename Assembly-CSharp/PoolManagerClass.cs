using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using EFT.CameraControl;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using NLog;
using UnityEngine;

// Token: 0x020011F0 RID: 4592
public class PoolManagerClass
{
	// Token: 0x170015E8 RID: 5608
	// (get) Token: 0x06009019 RID: 36889 RVA: 0x001D87F7 File Offset: 0x001D69F7
	public int Int32_0
	{
		get
		{
			ICurrentRaidNumber icurrentRaidNumber = this.ICurrentRaidNumber;
			if (icurrentRaidNumber == null)
			{
				return 0;
			}
			return icurrentRaidNumber.CurrentTotalRaidNum;
		}
	}

	// Token: 0x170015E9 RID: 5609
	// (get) Token: 0x0600901A RID: 36890 RVA: 0x001D880A File Offset: 0x001D6A0A
	public static CancellationToken DefaultCancellationToken
	{
		get
		{
			return PoolManagerClass.CancellationTokenSource_0.Token;
		}
	}

	// Token: 0x170015EA RID: 5610
	// (get) Token: 0x0600901B RID: 36891 RVA: 0x004AD564 File Offset: 0x004AB764
	public CancellationToken PoolsCancellationToken
	{
		get
		{
			if (!this.Dictionary_2.Any<KeyValuePair<PoolManagerClass.PoolsCategory, CancellationToken>>())
			{
				return default(CancellationToken);
			}
			return CancellationTokenSource.CreateLinkedTokenSource(this.Dictionary_2.Select(new Func<KeyValuePair<PoolManagerClass.PoolsCategory, CancellationToken>, CancellationToken>(PoolManagerClass.Class1451.class1451_0.method_0)).ToArray<CancellationToken>()).Token;
		}
	}

	// Token: 0x0600901C RID: 36892 RVA: 0x004AD5C4 File Offset: 0x004AB7C4
	public PoolManagerClass(IEasyAssets easyAssets, GClass1408 itemTemplates, ICurrentRaidNumber raidCounter)
	{
		this.EasyAssets = easyAssets;
		this.Gclass1408_0 = itemTemplates;
		this.ICurrentRaidNumber = raidCounter;
	}

	// Token: 0x0600901D RID: 36893 RVA: 0x004AD698 File Offset: 0x004AB898
	public void RegisterPools(PoolManagerClass.PoolsCategory poolsCategory, Transform parentTransform, ObjectsFactoryDataClass config, PoolManagerClass.AssemblyType defaultAssemblyType = PoolManagerClass.AssemblyType.Nevermind)
	{
		PoolManagerClass.Logger.LogInfo("Initializing pool category: {0}", new object[]
		{
			poolsCategory
		});
		CancellationToken value2;
		PoolManagerClass.Class1448 value = new PoolManagerClass.Class1448(this.Gclass1408_0, this.EasyAssets, parentTransform, config, defaultAssemblyType, ref value2);
		this.Dictionary_2.Add(poolsCategory, value2);
		this.Dictionary_1.Add(poolsCategory, value);
	}

	// Token: 0x0600901E RID: 36894 RVA: 0x001D8816 File Offset: 0x001D6A16
	public bool GetPoolDontDestroy(ResourceType type)
	{
		return this.Dictionary_0.ContainsKey(type) && this.Dictionary_0[type];
	}

	// Token: 0x0600901F RID: 36895 RVA: 0x004AD6F8 File Offset: 0x004AB8F8
	public bool IsPoolReady(PoolManagerClass.PoolsCategory category)
	{
		PoolManagerClass.Class1448 @class;
		return this.Dictionary_1.TryGetValue(category, out @class);
	}

	// Token: 0x06009020 RID: 36896 RVA: 0x004AD714 File Offset: 0x004AB914
	public PoolManagerClass.Class1448 method_0(PoolManagerClass.PoolsCategory category)
	{
		PoolManagerClass.Class1448 result;
		this.Dictionary_1.TryGetValue(category, out result);
		return result;
	}

	// Token: 0x06009021 RID: 36897 RVA: 0x004AD734 File Offset: 0x004AB934
	public Task method_1(PoolManagerClass.Class1448 pools, List<PoolManagerClass.GStruct281> resources, PoolManagerClass.AssemblyType assemblyType, GDelegate62 yield, IProgress<LoadingProgressStruct> progress = null, CancellationToken ct = default(CancellationToken))
	{
		PoolManagerClass.Struct342 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.PoolManagerClass = this;
		@struct.pools = pools;
		@struct.resources = resources;
		@struct.assemblyType = assemblyType;
		@struct.yield = yield;
		@struct.progress = progress;
		@struct.ct = ct;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<PoolManagerClass.Struct342>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009022 RID: 36898 RVA: 0x004AD7AC File Offset: 0x004AB9AC
	public Task LoadBundlesAndCreatePools(PoolManagerClass.PoolsCategory poolsCategory, PoolManagerClass.AssemblyType assemblyType, ICollection<ResourceKey> resources, GDelegate62 yield, IProgress<LoadingProgressStruct> progress = null, CancellationToken ct = default(CancellationToken))
	{
		PoolManagerClass.Class1448 @class = this.method_0(poolsCategory);
		return this.method_1(@class, @class.ConvertResourceInfo(resources), assemblyType, yield, progress, ct);
	}

	// Token: 0x06009023 RID: 36899 RVA: 0x004AD7D8 File Offset: 0x004AB9D8
	public Task RegisterLoadBundlesAndCreatePools(PoolManagerClass.PoolsCategory poolsCategory, Transform parentTransform, ObjectsFactoryDataClass config, PoolManagerClass.AssemblyType assemblyType, ResourceKey[] resources, GDelegate62 yield, IProgress<LoadingProgressStruct> progress = null, CancellationToken ct = default(CancellationToken))
	{
		PoolManagerClass.Struct343 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.PoolManagerClass = this;
		@struct.poolsCategory = poolsCategory;
		@struct.parentTransform = parentTransform;
		@struct.config = config;
		@struct.assemblyType = assemblyType;
		@struct.resources = resources;
		@struct.yield = yield;
		@struct.progress = progress;
		@struct.ct = ct;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<PoolManagerClass.Struct343>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009024 RID: 36900 RVA: 0x004AD860 File Offset: 0x004ABA60
	public void UnloadBundles()
	{
		foreach (KeyValuePair<ResourceKey, List<DependencyGraphClass<IEasyBundle>.GClass1661>> keyValuePair in this.Dictionary_3)
		{
			keyValuePair.Value.Release<IEasyBundle>();
		}
		this.Dictionary_3.Clear();
		this.Dictionary_4.Clear();
		Singleton<GClass899>.Instance.UnloadVoices();
	}

	// Token: 0x06009025 RID: 36901 RVA: 0x004AD8DC File Offset: 0x004ABADC
	public void UnloadTemporaryPools(bool cleanUselessPools)
	{
		PoolManagerClass.CancellationTokenSource_0.Cancel();
		PoolManagerClass.CancellationTokenSource_0 = new CancellationTokenSource();
		foreach (KeyValuePair<PoolManagerClass.PoolsCategory, PoolManagerClass.Class1448> keyValuePair in this.Dictionary_1)
		{
			keyValuePair.Value.UnloadPools();
			if (cleanUselessPools)
			{
				keyValuePair.Value.UnloadUselessPools(this.Int32_0, 1);
			}
		}
	}

	// Token: 0x06009026 RID: 36902 RVA: 0x004AD960 File Offset: 0x004ABB60
	public void ClearPools(PoolManagerClass.PoolsCategory poolsCategory, bool quick)
	{
		PoolManagerClass.Class1448 @class = this.method_0(poolsCategory);
		if (@class == null)
		{
			return;
		}
		if (quick)
		{
			@class.QuickDispose();
		}
		else
		{
			@class.Dispose();
		}
		this.Dictionary_2.Remove(poolsCategory);
		this.Dictionary_1.Remove(poolsCategory);
		this.UnloadBundles();
	}

	// Token: 0x06009027 RID: 36903 RVA: 0x004AD9AC File Offset: 0x004ABBAC
	public GameObject CreatePlayerObject(ResourceKey assetName)
	{
		PoolManagerClass.Class1448 @class = this.method_0(PoolManagerClass.PoolsCategory.Raid);
		if (@class.PlayerZombieAssetPool.ResourceKey.Equals(assetName))
		{
			return @class.PlayerZombieAssetPool.PopOrCreate(false);
		}
		return @class.PlayerAssetPool.PopOrCreate(false);
	}

	// Token: 0x06009028 RID: 36904 RVA: 0x004AD9F0 File Offset: 0x004ABBF0
	public GameObject method_2(ResourceKey resourceKey, PoolManagerClass.PoolsCategory poolCategory)
	{
		PoolManagerClass.Class1448 @class = this.method_0(poolCategory);
		if (@class != null)
		{
			GameObject gameObject = @class.PopOrCreate(resourceKey, false);
			if (gameObject != null)
			{
				return gameObject;
			}
		}
		PoolManagerClass.Logger.LogInfoFields(new object[]
		{
			"Pools not initialized globally. Creating object without pool.",
			resourceKey.path
		});
		return PoolManagerClass.smethod_1(this.EasyAssets, this.Gclass1408_0, resourceKey);
	}

	// Token: 0x06009029 RID: 36905 RVA: 0x004ADA50 File Offset: 0x004ABC50
	public static GameObject smethod_0(IEasyAssets easyAssets, ResourceKey resourceKey, ResourceTypeStruct resourceType)
	{
		GameObject gameObject = easyAssets.InstantiateAsset(resourceKey, null);
		PoolManagerClass.SetupGameObjectWithoutPool(resourceType, gameObject);
		return gameObject;
	}

	// Token: 0x0600902A RID: 36906 RVA: 0x004ADA70 File Offset: 0x004ABC70
	public static void SetupGameObjectWithoutPool(ResourceTypeStruct resourceType, GameObject gameObject)
	{
		Type assetPoolObjectType = GClass3975.GetAssetPoolObjectType(resourceType.ResourceType);
		AssetPoolObject assetPoolObject = gameObject.GetOrAddComponent(assetPoolObjectType) as AssetPoolObject;
		assetPoolObject.Init(resourceType, true);
		assetPoolObject.OnCreatePoolRoleModel();
		gameObject.SetActive(false);
		assetPoolObject.InheritRoleModelData<AssetPoolObject>(assetPoolObject);
		assetPoolObject.OnCreatePoolObject<AssetPoolObject>(null);
		assetPoolObject.OnGetFromPool();
	}

	// Token: 0x0600902B RID: 36907 RVA: 0x004ADAC0 File Offset: 0x004ABCC0
	public static GameObject smethod_1(IEasyAssets easyAssets, GClass1408 itemTemplates, ResourceKey resourceKey)
	{
		ResourceTypeStruct resourceTypeByBundlePath = itemTemplates.GetResourceTypeByBundlePath(resourceKey.path);
		return PoolManagerClass.smethod_0(easyAssets, resourceKey, resourceTypeByBundlePath);
	}

	// Token: 0x0600902C RID: 36908 RVA: 0x004ADAE4 File Offset: 0x004ABCE4
	public Task method_3(GClass3248 containerCollection, GClass768 collectionView, ECameraType cameraType, IPlayer player, bool isAnimated, CancellationToken ct, GDelegate62 yield)
	{
		PoolManagerClass.Struct339 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.PoolManagerClass = this;
		@struct.containerCollection = containerCollection;
		@struct.collectionView = collectionView;
		@struct.cameraType = cameraType;
		@struct.player = player;
		@struct.isAnimated = isAnimated;
		@struct.ct = ct;
		@struct.yield = yield;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<PoolManagerClass.Struct339>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600902D RID: 36909 RVA: 0x001D8834 File Offset: 0x001D6A34
	public T CreateFromPool<T>(ResourceKey resourceKey)
	{
		return this.method_2(resourceKey, PoolManagerClass.PoolsCategory.Raid).GetComponent<T>();
	}

	// Token: 0x0600902E RID: 36910 RVA: 0x001D8843 File Offset: 0x001D6A43
	public GameObject CreateItem(Item item, bool isAnimated)
	{
		return this.CreateItem(item, ECameraType.Default, null, isAnimated);
	}

	// Token: 0x0600902F RID: 36911 RVA: 0x004ADB64 File Offset: 0x004ABD64
	public GameObject CreateItem(Item item, ECameraType cameraType, [CanBeNull] IPlayer player, bool isAnimated)
	{
		GameObject result;
		try
		{
			result = this.CreateItemAsync(item, cameraType, player, isAnimated, JobPriorityClass.Immediate, default(CancellationToken)).ResultWithHandleExceptions<GameObject>();
		}
		catch (Exception ex)
		{
			PoolManagerClass.Logger.LogError(string.Concat(new string[]
			{
				"Failed to create item with ID: ",
				item.Id,
				" and Name: ",
				item.LocalizedName(),
				" \r\n Error: ",
				ex.ToString()
			}), Array.Empty<object>());
			result = null;
		}
		return result;
	}

	// Token: 0x06009030 RID: 36912 RVA: 0x001D884F File Offset: 0x001D6A4F
	[CanBeNull]
	public GameObject CreateItemUsablePrefab(Item item, IPlayer player)
	{
		return this.CreateItemUsablePrefabAsync(item, player).ResultWithHandleExceptions<GameObject>();
	}

	// Token: 0x06009031 RID: 36913 RVA: 0x004ADBF8 File Offset: 0x004ABDF8
	public Task<GameObject> CreateItemUsablePrefabAsync(Item item, IPlayer player)
	{
		if (item.UsePrefab == null)
		{
			PoolManagerClass.Logger.LogError("Attempting to create usablePrefab for item '{0}'  - FAILED", new object[]
			{
				item
			});
			return null;
		}
		ResourceKey usePrefab = item.UsePrefab;
		GameObject gameObject = this.method_2(usePrefab, PoolManagerClass.PoolsCategory.Raid);
		UsableHandsPrefab component = gameObject.GetComponent<UsableHandsPrefab>();
		component.Init(player, player != null);
		component.ObjectInHands = new GClass2086();
		return Task.FromResult<GameObject>(gameObject);
	}

	// Token: 0x06009032 RID: 36914 RVA: 0x004ADC60 File Offset: 0x004ABE60
	public Task<GameObject> CreateItemAsync(Item item, ECameraType cameraType, [CanBeNull] IPlayer player, bool isAnimated, GDelegate62 yield, CancellationToken ct = default(CancellationToken))
	{
		PoolManagerClass.Struct341 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GameObject>.Create();
		@struct.PoolManagerClass = this;
		@struct.item = item;
		@struct.cameraType = cameraType;
		@struct.player = player;
		@struct.isAnimated = isAnimated;
		@struct.yield = yield;
		@struct.ct = ct;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<PoolManagerClass.Struct341>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009033 RID: 36915 RVA: 0x004ADCD8 File Offset: 0x004ABED8
	public Task<bool> method_4(GClass3248 collection, bool isHandsItem, ECameraType cameraType, IPlayer player, bool isAnimated, GameObject itemGameObject, AssetPoolObject poolObject, Transform weaponHierarchy, CancellationToken ct, GDelegate62 yield)
	{
		PoolManagerClass.Struct338 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.PoolManagerClass = this;
		@struct.collection = collection;
		@struct.isHandsItem = isHandsItem;
		@struct.cameraType = cameraType;
		@struct.player = player;
		@struct.isAnimated = isAnimated;
		@struct.itemGameObject = itemGameObject;
		@struct.poolObject = poolObject;
		@struct.weaponHierarchy = weaponHierarchy;
		@struct.ct = ct;
		@struct.yield = yield;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<PoolManagerClass.Struct338>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009034 RID: 36916 RVA: 0x004ADD74 File Offset: 0x004ABF74
	public GameObject CreateCleanLootPrefab(Item item, ECameraType cameraType, [CanBeNull] IPlayer player = null)
	{
		GameObject gameObject = this.CreateItem(item, cameraType, player, false);
		DressItem component = gameObject.GetComponent<DressItem>();
		if (component != null)
		{
			component.EnableLoot(true);
		}
		return gameObject;
	}

	// Token: 0x06009035 RID: 36917 RVA: 0x004ADDA4 File Offset: 0x004ABFA4
	public Task<GameObject> CreateCleanLootPrefabAsync(Item item, [CanBeNull] IPlayer player = null)
	{
		PoolManagerClass.Struct340 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GameObject>.Create();
		@struct.PoolManagerClass = this;
		@struct.item = item;
		@struct.player = player;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<PoolManagerClass.Struct340>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009036 RID: 36918 RVA: 0x004ADDF8 File Offset: 0x004ABFF8
	public GameObject CreateLootPrefab(Item item, ECameraType cameraType, [CanBeNull] IPlayer player = null)
	{
		GameObject gameObject = this.CreateCleanLootPrefab(item, cameraType, player);
		gameObject.transform.SetParent(null, false);
		gameObject.transform.localScale = Vector3.one;
		AssetPoolObject[] componentsInChildren = gameObject.GetComponentsInChildren<AssetPoolObject>();
		if (componentsInChildren.Length != 0)
		{
			foreach (AssetPoolObject assetPoolObject in componentsInChildren)
			{
				foreach (Collider collider in assetPoolObject.Colliders)
				{
					this.method_5(collider, assetPoolObject);
				}
			}
		}
		else
		{
			foreach (Collider collider2 in gameObject.GetComponentsInChildren<Collider>(true))
			{
				this.method_5(collider2, null);
			}
		}
		return gameObject;
	}

	// Token: 0x06009037 RID: 36919 RVA: 0x004ADEC4 File Offset: 0x004AC0C4
	public void method_5(Collider collider, AssetPoolObject asset)
	{
		bool flag = collider.gameObject.GetComponent<SingleFlareController>() == null;
		if (asset != null && flag)
		{
			asset.StoreCollider(collider);
		}
		if (flag)
		{
			collider.enabled = true;
		}
	}

	// Token: 0x06009039 RID: 36921 RVA: 0x004ADF00 File Offset: 0x004AC100
	[CompilerGenerated]
	public static void smethod_2(List<PoolManagerClass.GStruct281> bundlesList, Dictionary<ResourceKey, List<DependencyGraphClass<IEasyBundle>.GClass1661>> loadedBundles, DependencyGraphClass<IEasyBundle>.GClass1660 container)
	{
		foreach (PoolManagerClass.GStruct281 gstruct in bundlesList)
		{
			DependencyGraphClass<IEasyBundle>.GClass1661 item;
			if (container.TokenDict.TryGetValue(gstruct.ResourceKey.path, out item))
			{
				List<DependencyGraphClass<IEasyBundle>.GClass1661> list;
				if (loadedBundles.TryGetValue(gstruct.ResourceKey, out list))
				{
					list.Add(item);
				}
				else
				{
					loadedBundles.Add(gstruct.ResourceKey, new List<DependencyGraphClass<IEasyBundle>.GClass1661>
					{
						item
					});
				}
			}
		}
	}

	// Token: 0x04007902 RID: 30978
	public static readonly PoolManagerClass.GClass725 Logger = new PoolManagerClass.GClass725();

	// Token: 0x04007903 RID: 30979
	[NonSerialized]
	public Dictionary<ResourceType, bool> Dictionary_0 = new Dictionary<ResourceType, bool>(new PoolManagerClass.GClass2280())
	{
		{
			ResourceType.Ammo,
			true
		},
		{
			ResourceType.Weapon,
			false
		},
		{
			ResourceType.Magazine,
			false
		},
		{
			ResourceType.StationaryWeaponMagazine,
			false
		},
		{
			ResourceType.Item,
			true
		},
		{
			ResourceType.UsablePrefab,
			false
		},
		{
			ResourceType.Player,
			false
		},
		{
			ResourceType.WeaponModItem,
			false
		},
		{
			ResourceType.SynchronizableObject,
			false
		},
		{
			ResourceType.Other,
			false
		}
	};

	// Token: 0x04007904 RID: 30980
	public bool IgnorePools = !Application.isPlaying;

	// Token: 0x04007905 RID: 30981
	public readonly IEasyAssets EasyAssets;

	// Token: 0x04007906 RID: 30982
	[NonSerialized]
	public GClass1408 Gclass1408_0;

	// Token: 0x04007907 RID: 30983
	[NonSerialized]
	public ICurrentRaidNumber ICurrentRaidNumber;

	// Token: 0x04007908 RID: 30984
	[NonSerialized]
	public Dictionary<PoolManagerClass.PoolsCategory, PoolManagerClass.Class1448> Dictionary_1 = new Dictionary<PoolManagerClass.PoolsCategory, PoolManagerClass.Class1448>();

	// Token: 0x04007909 RID: 30985
	[NonSerialized]
	public Dictionary<PoolManagerClass.PoolsCategory, CancellationToken> Dictionary_2 = new Dictionary<PoolManagerClass.PoolsCategory, CancellationToken>();

	// Token: 0x0400790A RID: 30986
	[NonSerialized]
	public static CancellationTokenSource CancellationTokenSource_0 = new CancellationTokenSource();

	// Token: 0x0400790B RID: 30987
	[NonSerialized]
	public Dictionary<ResourceKey, List<DependencyGraphClass<IEasyBundle>.GClass1661>> Dictionary_3 = new Dictionary<ResourceKey, List<DependencyGraphClass<IEasyBundle>.GClass1661>>();

	// Token: 0x0400790C RID: 30988
	[NonSerialized]
	public Dictionary<ResourceKey, string> Dictionary_4 = new Dictionary<ResourceKey, string>();

	// Token: 0x02002A67 RID: 10855
	public class GClass725 : LoggerClass
	{
		// Token: 0x06012A01 RID: 76289 RVA: 0x00242AE1 File Offset: 0x00240CE1
		public GClass725() : base("objectPool", LoggerMode.Add, false)
		{
		}

		// Token: 0x06012A02 RID: 76290 RVA: 0x0068C1D8 File Offset: 0x0068A3D8
		[Conditional("UNITY_EDITOR")]
		public void TracePush<TAssetPoolObject>(TAssetPoolObject poolObject, AssetPoolAbstractClass<TAssetPoolObject> abstractAssetsPool) where TAssetPoolObject : AssetPoolObject
		{
			if (base.IsEnabled(LogLevel.Trace) && poolObject is AmmoPoolObject && !GClass4062.enabled)
			{
				poolObject.PoolHistory.Add(string.Format("push {0} to ammoPool {1}\n{2}", poolObject.GetInstanceID(), abstractAssetsPool.GetHashCode(), Environment.StackTrace));
			}
		}

		// Token: 0x06012A03 RID: 76291 RVA: 0x0068C240 File Offset: 0x0068A440
		[Conditional("UNITY_EDITOR")]
		public void TracePop<TAssetPoolObject>(TAssetPoolObject poolObject, AssetPoolAbstractClass<TAssetPoolObject> abstractAssetsPool) where TAssetPoolObject : AssetPoolObject
		{
			if (base.IsEnabled(LogLevel.Trace) && poolObject is AmmoPoolObject && !GClass4062.enabled)
			{
				poolObject.PoolHistory.Add(string.Format("popping {0} from ammoPool {1}\n{2}", poolObject.GetInstanceID(), abstractAssetsPool.GetHashCode(), Environment.StackTrace));
			}
		}

		// Token: 0x06012A04 RID: 76292 RVA: 0x00242AF0 File Offset: 0x00240CF0
		public void ErrorObjectIsAlreadyInPool<TAssetPoolObject>(TAssetPoolObject poolObject) where TAssetPoolObject : AssetPoolObject
		{
			base.LogError("Returning object {0} named {1} to pool when it's already in pool!\n{2}", new object[]
			{
				poolObject.GetInstanceID(),
				poolObject.name,
				Environment.StackTrace
			});
		}

		// Token: 0x06012A05 RID: 76293 RVA: 0x0068C2A8 File Offset: 0x0068A4A8
		public override void Log(LogLevel logLevel, string format, params object[] args)
		{
			format = Time.frameCount.ToString() + "|" + format;
			base.Log(logLevel, format, args);
		}
	}

	// Token: 0x02002A68 RID: 10856
	public enum AssemblyType
	{
		// Token: 0x0400F0E0 RID: 61664
		Local,
		// Token: 0x0400F0E1 RID: 61665
		Online,
		// Token: 0x0400F0E2 RID: 61666
		Nevermind
	}

	// Token: 0x02002A69 RID: 10857
	public enum PoolsCategory
	{
		// Token: 0x0400F0E4 RID: 61668
		Raid
	}

	// Token: 0x02002A6A RID: 10858
	public struct GStruct281
	{
		// Token: 0x0400F0E5 RID: 61669
		public ResourceKey ResourceKey;

		// Token: 0x0400F0E6 RID: 61670
		public bool CreatePool;

		// Token: 0x0400F0E7 RID: 61671
		public int PoolSize;

		// Token: 0x0400F0E8 RID: 61672
		public ResourceTypeStruct ResourceType;
	}

	// Token: 0x02002A6B RID: 10859
	public class GClass2280 : IEqualityComparer<ResourceType>
	{
		// Token: 0x06012A06 RID: 76294 RVA: 0x00242B2C File Offset: 0x00240D2C
		public bool Equals(ResourceType x, ResourceType y)
		{
			return x == y;
		}

		// Token: 0x06012A07 RID: 76295 RVA: 0x00242B32 File Offset: 0x00240D32
		public int GetHashCode(ResourceType obj)
		{
			return obj.GetHashCode();
		}
	}

	// Token: 0x02002A6C RID: 10860
	public class Class1448 : IDisposable
	{
		// Token: 0x06012A09 RID: 76297 RVA: 0x0068C2DC File Offset: 0x0068A4DC
		public Class1448(GClass1408 itemTemplates, IEasyAssets easyAssets, Transform parentTransform, ObjectsFactoryDataClass config, PoolManagerClass.AssemblyType defaultAssemblyType, out CancellationToken cancellationToken)
		{
			this.Gclass1408_0 = itemTemplates;
			this.IEasyAssets = easyAssets;
			this.AssemblyType_0 = defaultAssemblyType;
			this.Config = config;
			GameObject gameObject = new GameObject("POOLS");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			this.ParentTransform = gameObject.transform;
			cancellationToken = this.CancellationTokenSource_0.Token;
			this.Transform_0 = new GameObject("DontDestroy").transform;
			this.Transform_0.SetParent(this.ParentTransform);
		}

		// Token: 0x06012A0A RID: 76298 RVA: 0x00242B49 File Offset: 0x00240D49
		public void AddToken(ResourceKey key, DependencyGraphClass<IEasyBundle>.GClass1661 token)
		{
			if (!this.PoolsDictionary.ContainsKey(key))
			{
				this.PoolsDictionary.Add(key, new PoolManagerClass.Class1448.Class1449());
			}
			this.PoolsDictionary[key].BundleToken = token;
		}

		// Token: 0x06012A0B RID: 76299 RVA: 0x0068C380 File Offset: 0x0068A580
		public Task InitAndFillPools(IList<PoolManagerClass.GStruct281> resourceInfo, PoolManagerClass.AssemblyType assemblyType, GDelegate62 yield, IProgress<int> progress = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			PoolManagerClass.Class1448.Struct336 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.class1448_0 = this;
			@struct.resourceInfo = resourceInfo;
			@struct.assemblyType = assemblyType;
			@struct.yield = yield;
			@struct.progress = progress;
			@struct.cancellationToken = cancellationToken;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PoolManagerClass.Class1448.Struct336>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06012A0C RID: 76300 RVA: 0x0068C3F0 File Offset: 0x0068A5F0
		public Task method_0(PoolManagerClass.GStruct281 resourceKey, PoolManagerClass.AssemblyType assemblyType, GDelegate62 yield)
		{
			PoolManagerClass.Class1448.Struct337 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.class1448_0 = this;
			@struct.resourceKey = resourceKey;
			@struct.assemblyType = assemblyType;
			@struct.yield = yield;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PoolManagerClass.Class1448.Struct337>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06012A0D RID: 76301 RVA: 0x0068C44C File Offset: 0x0068A64C
		public List<PoolManagerClass.GStruct281> ConvertResourceInfo(ICollection<ResourceKey> resources)
		{
			List<PoolManagerClass.GStruct281> list = new List<PoolManagerClass.GStruct281>(resources.Count);
			foreach (ResourceKey resource in resources.Distinct<ResourceKey>())
			{
				PoolManagerClass.GStruct281 item = this.method_1(resource);
				list.Add(item);
			}
			return list;
		}

		// Token: 0x06012A0E RID: 76302 RVA: 0x0068C4B0 File Offset: 0x0068A6B0
		public PoolManagerClass.GStruct281 method_1(ResourceKey resource)
		{
			PoolManagerClass.GStruct281 gstruct;
			try
			{
				ResourceTypeStruct resourceTypeByBundlePath = this.Gclass1408_0.GetResourceTypeByBundlePath(resource.path);
				gstruct = default(PoolManagerClass.GStruct281);
				gstruct.ResourceKey = resource;
				gstruct.CreatePool = (resourceTypeByBundlePath.ResourceType != ResourceType.Other);
				gstruct.ResourceType = resourceTypeByBundlePath;
				gstruct.PoolSize = this.Config.GetPoolSizeForResourceType(resourceTypeByBundlePath.ResourceType);
				gstruct = gstruct;
			}
			catch (Exception)
			{
				UnityEngine.Debug.LogError("ALARM! Cant convert ResourceInfo for: " + resource.path + " | WIth asset name: " + resource.ToAssetName());
				gstruct = default(PoolManagerClass.GStruct281);
			}
			return gstruct;
		}

		// Token: 0x06012A0F RID: 76303 RVA: 0x0068C558 File Offset: 0x0068A758
		public GameObject PopOrCreate(ResourceKey resourceKey, bool canInitializeAssetPool = false)
		{
			if (canInitializeAssetPool && !this.PoolsDictionary.ContainsKey(resourceKey))
			{
				PoolManagerClass.GStruct281 resourceKey2 = this.method_1(resourceKey);
				PoolManagerClass.Logger.LogWarnFields(new object[]
				{
					"No pool initialized. Performing immediate initialization.",
					resourceKey
				});
				this.method_0(resourceKey2, this.AssemblyType_0, JobPriorityClass.Immediate).HandleExceptions(resourceKey);
			}
			PoolManagerClass.Class1448.Class1449 @class;
			if (!this.PoolsDictionary.TryGetValue(resourceKey, out @class))
			{
				PoolManagerClass.Logger.LogWarn("No pool found for {0}. Creating object without pool.", new object[]
				{
					resourceKey
				});
				return PoolManagerClass.smethod_1(this.IEasyAssets, this.Gclass1408_0, resourceKey);
			}
			if (@class.Source == null)
			{
				PoolManagerClass.GStruct281 resourceKey3 = this.method_1(resourceKey);
				this.method_0(resourceKey3, this.AssemblyType_0, JobPriorityClass.Immediate).HandleExceptions(resourceKey);
			}
			Task<GInterface503> task = @class.Source.Task;
			if (task.IsCompleted && !task.IsCanceled && !task.IsFaulted)
			{
				GInterface503 result = task.Result;
				GameObject result2 = result.PopOrCreate(false);
				this.method_2(result);
				return result2;
			}
			throw new Exception("Trying to get object from uninitialized pool: " + ((resourceKey != null) ? resourceKey.ToString() : null));
		}

		// Token: 0x06012A10 RID: 76304 RVA: 0x0068C674 File Offset: 0x0068A874
		public void method_2(GInterface503 assetPool)
		{
			int num;
			if (BackendConfigAbstractClass.Config.Pools.AutoMaintainMinPoolSize.TryGetValue(assetPool.ResourceType.ResourceType, out num))
			{
				int num2 = num - assetPool.FuturePoolSize;
				if (num2 > 0)
				{
					assetPool.ExpandPool(num2, JobPriorityClass.Low, default(CancellationToken), "MaintainMinPoolSize").HandleExceptions(assetPool.PoolShortName);
				}
			}
		}

		// Token: 0x06012A11 RID: 76305 RVA: 0x0068C6D8 File Offset: 0x0068A8D8
		public void UnloadUselessPools(int currentRaidNumber, int diff)
		{
			List<ResourceKey> list = new List<ResourceKey>();
			foreach (KeyValuePair<ResourceKey, PoolManagerClass.Class1448.Class1449> keyValuePair in this.PoolsDictionary)
			{
				PoolManagerClass.Class1448.Class1449 value = keyValuePair.Value;
				Task<GInterface503> task;
				if (value == null)
				{
					task = null;
				}
				else
				{
					TaskCompletionSource<GInterface503> source = value.Source;
					task = ((source != null) ? source.Task : null);
				}
				Task<GInterface503> task2 = task;
				if (task2 != null && task2.IsCompleted && !task2.IsCanceled && !task2.IsFaulted && keyValuePair.Value.DontDestroy && currentRaidNumber - keyValuePair.Value.LastRaidUseNumber > diff)
				{
					list.Add(keyValuePair.Key);
				}
			}
			list.ForEach(new Action<ResourceKey>(this.method_6));
		}

		// Token: 0x06012A12 RID: 76306 RVA: 0x0068C7A4 File Offset: 0x0068A9A4
		public void UnloadPools()
		{
			if (this.PlayerAssetPool != null)
			{
				this.PlayerAssetPool.QuickDispose();
				this.PlayerAssetPool = null;
			}
			List<ResourceKey> list = new List<ResourceKey>();
			foreach (KeyValuePair<ResourceKey, PoolManagerClass.Class1448.Class1449> keyValuePair in this.PoolsDictionary)
			{
				PoolManagerClass.Class1448.Class1449 value = keyValuePair.Value;
				Task<GInterface503> task;
				if (value == null)
				{
					task = null;
				}
				else
				{
					TaskCompletionSource<GInterface503> source = value.Source;
					task = ((source != null) ? source.Task : null);
				}
				Task<GInterface503> task2 = task;
				if (task2 != null && task2.IsCompleted && !task2.IsCanceled && !task2.IsFaulted)
				{
					if (keyValuePair.Value.DontDestroy)
					{
						task2.Result.ReturnPoolObjects();
						keyValuePair.Value.RequestCount = 0;
					}
					else
					{
						list.Add(keyValuePair.Key);
					}
				}
			}
			list.ForEach(new Action<ResourceKey>(this.method_7));
			if (this.UnloadableParent)
			{
				UnityEngine.Object.DestroyImmediate(this.UnloadableParent.gameObject);
				this.UnloadableParent = null;
			}
		}

		// Token: 0x06012A13 RID: 76307 RVA: 0x00242B7C File Offset: 0x00240D7C
		public void method_3(GInterface503 pool, bool quickDispose)
		{
			this.method_4(pool.ResourceKey, quickDispose);
		}

		// Token: 0x06012A14 RID: 76308 RVA: 0x0068C8BC File Offset: 0x0068AABC
		public void method_4(ResourceKey key, bool quickDispose)
		{
			PoolManagerClass.Class1448.Class1449 @class;
			if (this.PoolsDictionary.TryGetValue(key, out @class))
			{
				@class.RemovePool(quickDispose);
				this.PoolsDictionary.Remove(key);
			}
		}

		// Token: 0x06012A15 RID: 76309 RVA: 0x00242B8B File Offset: 0x00240D8B
		public void Dispose()
		{
			this.method_5(new Action<GInterface503>(PoolManagerClass.Class1448.Class1450.class1450_0.method_0));
		}

		// Token: 0x06012A16 RID: 76310 RVA: 0x00242BB2 File Offset: 0x00240DB2
		public void QuickDispose()
		{
			this.method_5(new Action<GInterface503>(PoolManagerClass.Class1448.Class1450.class1450_0.method_1));
		}

		// Token: 0x06012A17 RID: 76311 RVA: 0x0068C8F0 File Offset: 0x0068AAF0
		public void method_5(Action<GInterface503> disposeMethod)
		{
			this.CancellationTokenSource_0.Cancel();
			if (this.PlayerAssetPool != null)
			{
				disposeMethod(this.PlayerAssetPool);
				this.PlayerAssetPool = null;
			}
			foreach (PoolManagerClass.Class1448.Class1449 @class in this.PoolsDictionary.Values)
			{
				Task<GInterface503> task = @class.Source.Task;
				if (task.IsCompleted && !task.IsCanceled && !task.IsFaulted)
				{
					disposeMethod(task.Result);
				}
				@class.RemovePool(true);
			}
			this.PoolsDictionary.Clear();
			UnityEngine.Object.DestroyImmediate(this.ParentTransform.gameObject);
		}

		// Token: 0x06012A18 RID: 76312 RVA: 0x00242BD9 File Offset: 0x00240DD9
		[CompilerGenerated]
		public void method_6(ResourceKey x)
		{
			this.method_4(x, false);
		}

		// Token: 0x06012A19 RID: 76313 RVA: 0x00242BE3 File Offset: 0x00240DE3
		[CompilerGenerated]
		public void method_7(ResourceKey x)
		{
			this.method_4(x, true);
		}

		// Token: 0x0400F0E9 RID: 61673
		[NonSerialized]
		public GClass1408 Gclass1408_0;

		// Token: 0x0400F0EA RID: 61674
		[NonSerialized]
		public IEasyAssets IEasyAssets;

		// Token: 0x0400F0EB RID: 61675
		public readonly Transform ParentTransform;

		// Token: 0x0400F0EC RID: 61676
		[NonSerialized]
		public Transform Transform_0;

		// Token: 0x0400F0ED RID: 61677
		public Transform UnloadableParent;

		// Token: 0x0400F0EE RID: 61678
		public readonly ObjectsFactoryDataClass Config;

		// Token: 0x0400F0EF RID: 61679
		public readonly Dictionary<ResourceKey, PoolManagerClass.Class1448.Class1449> PoolsDictionary = new Dictionary<ResourceKey, PoolManagerClass.Class1448.Class1449>(2000);

		// Token: 0x0400F0F0 RID: 61680
		[NonSerialized]
		public PoolManagerClass.AssemblyType AssemblyType_0;

		// Token: 0x0400F0F1 RID: 61681
		public GClass3971<PlayerPoolObject> PlayerAssetPool;

		// Token: 0x0400F0F2 RID: 61682
		public GClass3971<PlayerZombiePoolObject> PlayerZombieAssetPool;

		// Token: 0x0400F0F3 RID: 61683
		[NonSerialized]
		public CancellationTokenSource CancellationTokenSource_0 = new CancellationTokenSource();

		// Token: 0x02003A44 RID: 14916
		public class Class1449
		{
			// Token: 0x0601601D RID: 90141 RVA: 0x00733DB8 File Offset: 0x00731FB8
			public void RemovePool(bool quick)
			{
				CancellationTokenSource cancellationSource = this.CancellationSource;
				if (cancellationSource != null)
				{
					cancellationSource.Cancel();
				}
				if (quick)
				{
					TaskCompletionSource<GInterface503> source = this.Source;
					if (source != null)
					{
						Task<GInterface503> task = source.Task;
						if (task != null)
						{
							GInterface503 result = task.Result;
							if (result != null)
							{
								result.QuickDispose();
							}
						}
					}
				}
				else
				{
					TaskCompletionSource<GInterface503> source2 = this.Source;
					if (source2 != null)
					{
						Task<GInterface503> task2 = source2.Task;
						if (task2 != null)
						{
							GInterface503 result2 = task2.Result;
							if (result2 != null)
							{
								result2.Dispose();
							}
						}
					}
				}
				DependencyGraphClass<IEasyBundle>.GClass1661 bundleToken = this.BundleToken;
				if (bundleToken == null)
				{
					return;
				}
				bundleToken.Release();
			}

			// Token: 0x04012A7B RID: 76411
			public TaskCompletionSource<GInterface503> Source;

			// Token: 0x04012A7C RID: 76412
			public int RequestCount;

			// Token: 0x04012A7D RID: 76413
			public CancellationTokenSource CancellationSource = new CancellationTokenSource();

			// Token: 0x04012A7E RID: 76414
			public DependencyGraphClass<IEasyBundle>.GClass1661 BundleToken;

			// Token: 0x04012A7F RID: 76415
			public bool DontDestroy;

			// Token: 0x04012A80 RID: 76416
			public int LastRaidUseNumber = -90;
		}

		// Token: 0x02003A45 RID: 14917
		[CompilerGenerated]
		[Serializable]
		public class Class1450
		{
			// Token: 0x06016021 RID: 90145 RVA: 0x0026890A File Offset: 0x00266B0A
			public void method_0(GInterface503 assetPool)
			{
				assetPool.Dispose();
			}

			// Token: 0x06016022 RID: 90146 RVA: 0x00268912 File Offset: 0x00266B12
			public void method_1(GInterface503 assetPool)
			{
				assetPool.QuickDispose();
			}

			// Token: 0x04012A81 RID: 76417
			public static readonly PoolManagerClass.Class1448.Class1450 class1450_0 = new PoolManagerClass.Class1448.Class1450();

			// Token: 0x04012A82 RID: 76418
			public static Action<GInterface503> action_0;

			// Token: 0x04012A83 RID: 76419
			public static Action<GInterface503> action_1;
		}
	}

	// Token: 0x02002A6D RID: 10861
	[CompilerGenerated]
	[Serializable]
	public class Class1451
	{
		// Token: 0x06012A1C RID: 76316 RVA: 0x00242C01 File Offset: 0x00240E01
		public CancellationToken method_0(KeyValuePair<PoolManagerClass.PoolsCategory, CancellationToken> kvp)
		{
			return kvp.Value;
		}

		// Token: 0x06012A1D RID: 76317 RVA: 0x0068C9B8 File Offset: 0x0068ABB8
		public LoadingProgressStruct method_1(float bp)
		{
			return new LoadingProgressStruct
			{
				Progress = bp,
				Stage = InitLevelStage.LoadingBundles
			};
		}

		// Token: 0x06012A1E RID: 76318 RVA: 0x00242C0A File Offset: 0x00240E0A
		public bool method_2(PoolManagerClass.GStruct281 x)
		{
			return x.CreatePool;
		}

		// Token: 0x0400F0F4 RID: 61684
		public static readonly PoolManagerClass.Class1451 class1451_0 = new PoolManagerClass.Class1451();

		// Token: 0x0400F0F5 RID: 61685
		public static Func<KeyValuePair<PoolManagerClass.PoolsCategory, CancellationToken>, CancellationToken> func_0;

		// Token: 0x0400F0F6 RID: 61686
		public static Func<float, LoadingProgressStruct> func_1;

		// Token: 0x0400F0F7 RID: 61687
		public static Func<PoolManagerClass.GStruct281, bool> func_2;
	}

	// Token: 0x02002A6E RID: 10862
	[CompilerGenerated]
	public class Class1452
	{
		// Token: 0x06012A20 RID: 76320 RVA: 0x00242C1A File Offset: 0x00240E1A
		public bool method_0(PoolManagerClass.GStruct281 x)
		{
			return this.poolsToCreate.Contains(x);
		}

		// Token: 0x06012A21 RID: 76321 RVA: 0x0068C9E0 File Offset: 0x0068ABE0
		public LoadingProgressStruct method_1(int x)
		{
			return new LoadingProgressStruct
			{
				Progress = (float)x / (float)this.poolsToCreate.Count,
				Stage = InitLevelStage.CreatingPools
			};
		}

		// Token: 0x06012A22 RID: 76322 RVA: 0x00242C28 File Offset: 0x00240E28
		public void method_2(PoolManagerClass.GStruct281 x)
		{
			this.pools.PoolsDictionary[x.ResourceKey].LastRaidUseNumber = this.PoolManagerClass.Int32_0;
		}

		// Token: 0x0400F0F8 RID: 61688
		public List<PoolManagerClass.GStruct281> poolsToCreate;

		// Token: 0x0400F0F9 RID: 61689
		public PoolManagerClass.Class1448 pools;

		// Token: 0x0400F0FA RID: 61690
		public PoolManagerClass PoolManagerClass;
	}

	// Token: 0x02002A6F RID: 10863
	[CompilerGenerated]
	public class Class1453
	{
		// Token: 0x06012A24 RID: 76324 RVA: 0x00242C58 File Offset: 0x00240E58
		public bool method_0(ResourceKey x)
		{
			return x.path != this.poolToCreate.ResourceKey.path;
		}

		// Token: 0x0400F0FB RID: 61691
		public PoolManagerClass.GStruct281 poolToCreate;
	}

	// Token: 0x02002A70 RID: 10864
	[CompilerGenerated]
	public class Class1454
	{
		// Token: 0x06012A26 RID: 76326 RVA: 0x00242C7D File Offset: 0x00240E7D
		public void method_0()
		{
			if (this.modPrefab != null)
			{
				AssetPoolObject.ReturnToPool(this.modPrefab, true);
			}
		}

		// Token: 0x0400F0FC RID: 61692
		public GameObject modPrefab;
	}

	// Token: 0x02002A71 RID: 10865
	[CompilerGenerated]
	public class Class1455
	{
		// Token: 0x06012A28 RID: 76328 RVA: 0x00242CA1 File Offset: 0x00240EA1
		public void method_0()
		{
			AssetPoolObject.ReturnToPool(this.itemGameObject, true);
		}

		// Token: 0x0400F0FD RID: 61693
		public GameObject itemGameObject;
	}
}
