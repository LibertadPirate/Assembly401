using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using NLog;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020020DC RID: 8412
public class AssetsManagerClass : IAssetsManager
{
	// Token: 0x17002B75 RID: 11125
	// (get) Token: 0x06010712 RID: 67346 RVA: 0x0022B164 File Offset: 0x00229364
	// (set) Token: 0x06010713 RID: 67347 RVA: 0x0022B16C File Offset: 0x0022936C
	public BundlesManagerClass BundlesManager { get; set; }

	// Token: 0x06010714 RID: 67348 RVA: 0x0022B175 File Offset: 0x00229375
	public AssetsManagerClass(BundlesManagerClass manager)
	{
		this.BundlesManager = manager;
	}

	// Token: 0x06010715 RID: 67349 RVA: 0x0062CA4C File Offset: 0x0062AC4C
	public string GetAssetName(ResourceKey resourceKey)
	{
		AssetBundle assetBundle = this.BundlesManager.FindBundle(resourceKey.path);
		if (assetBundle != null)
		{
			return assetBundle.FixAssetName(resourceKey.ToAssetName());
		}
		this.Gclass730_0.BundleNotFound(resourceKey);
		return null;
	}

	// Token: 0x06010716 RID: 67350 RVA: 0x0062CA90 File Offset: 0x0062AC90
	public UnityEngine.Object method_0(string assetName)
	{
		UnityEngine.Object result;
		this.Dictionary_0.TryGetValue(assetName, out result);
		return result;
	}

	// Token: 0x06010717 RID: 67351 RVA: 0x0062CAB0 File Offset: 0x0062ACB0
	public UnityEngine.Object method_1(string assetName, out string mask)
	{
		string extension = Path.GetExtension(assetName);
		if (!string.IsNullOrEmpty(extension))
		{
			assetName = assetName.Replace(extension, "");
		}
		mask = assetName + ".prefab";
		UnityEngine.Object result;
		if (this.Dictionary_0.TryGetValue(mask, out result))
		{
			return result;
		}
		mask = assetName + ".asset";
		this.Dictionary_0.TryGetValue(mask, out result);
		return result;
	}

	// Token: 0x17002B76 RID: 11126
	// (get) Token: 0x06010718 RID: 67352 RVA: 0x0022B1A6 File Offset: 0x002293A6
	// (set) Token: 0x06010719 RID: 67353 RVA: 0x0022B1B3 File Offset: 0x002293B3
	public string[] Variants
	{
		get
		{
			return this.BundlesManager.Variants;
		}
		set
		{
			this.BundlesManager.Variants = value;
		}
	}

	// Token: 0x0601071A RID: 67354 RVA: 0x0062CB1C File Offset: 0x0062AD1C
	public UnityEngine.Object GetAsset(string assetName)
	{
		assetName = assetName.ToLower();
		UnityEngine.Object @object = this.method_0(assetName);
		if (@object != null)
		{
			return @object;
		}
		string text;
		@object = this.method_1(assetName, out text);
		if (@object == null)
		{
			this.Gclass730_0.CantGetAsset(assetName);
		}
		return @object;
	}

	// Token: 0x0601071B RID: 67355 RVA: 0x0062CB68 File Offset: 0x0062AD68
	public T GetAsset<T>(string assetName) where T : UnityEngine.Object
	{
		UnityEngine.Object asset = this.GetAsset(assetName);
		T t = asset as T;
		if (t == null)
		{
			GameObject gameObject = asset as GameObject;
			if (gameObject != null)
			{
				t = gameObject.GetComponent<T>();
			}
		}
		if (t == null && asset != null)
		{
			this.Gclass730_0.CantGetAssetOfType(assetName, typeof(T));
		}
		return t;
	}

	// Token: 0x0601071C RID: 67356 RVA: 0x0062CBDC File Offset: 0x0062ADDC
	public IOperation<object> LoadAssetAsync(ResourceKey resourceKey)
	{
		string assetName = resourceKey.ToAssetName();
		return this.LoadAssetAsync(resourceKey.path, assetName);
	}

	// Token: 0x0601071D RID: 67357 RVA: 0x0022B1C1 File Offset: 0x002293C1
	public IOperation<object> LoadAssetAsync(string bundleName, string assetName)
	{
		return AssetsManagerClass.Class3516.smethod_0<AssetsManagerClass.Class3517>(this, bundleName.ToLower(), "{0}:Asset:{1}", assetName.ToLower(), true);
	}

	// Token: 0x0601071E RID: 67358 RVA: 0x0022B1DB File Offset: 0x002293DB
	public IOperation<object> LoadMainAssetAsync(string bundleName)
	{
		return AssetsManagerClass.Class3516.smethod_0<AssetsManagerClass.Class3518>(this, bundleName, "{0}:MainAsset", null, true);
	}

	// Token: 0x0601071F RID: 67359 RVA: 0x0022B1EB File Offset: 0x002293EB
	public IOperation LoadAssetsAsync(string bundleName)
	{
		return AssetsManagerClass.Class3516.smethod_0<AssetsManagerClass.Class3519>(this, bundleName, "{0}:AllAssets", null, true);
	}

	// Token: 0x06010720 RID: 67360 RVA: 0x0022B1FB File Offset: 0x002293FB
	public IOperation LoadBundlesAsync(string[] bundleNames)
	{
		bundleNames = bundleNames.Select(new Func<string, string>(AssetsManagerClass.Class3520.class3520_0.method_0)).ToArray<string>();
		return AssetsManagerClass.Class3515.smethod_0(this, bundleNames, "{0}:MainAsset");
	}

	// Token: 0x06010721 RID: 67361 RVA: 0x0022B237 File Offset: 0x00229437
	public GClass3968 LoadScene(string bundleName, string sceneName, LoadSceneMode loadSceneMode, bool allowSceneActivation, Action<float> progressCallback)
	{
		return AssetsManagerClass.Class3526.smethod_0(this, bundleName, sceneName, loadSceneMode, allowSceneActivation, progressCallback);
	}

	// Token: 0x06010722 RID: 67362 RVA: 0x0062CC00 File Offset: 0x0062AE00
	public void UnloadUnusedResources()
	{
		this.Gclass730_0.UnloadingUnusedResources();
		bool flag = true;
		foreach (KeyValuePair<string, AssetsManagerClass.Class3516> keyValuePair in this.Dictionary_1)
		{
			AssetsManagerClass.Class3516 value = keyValuePair.Value;
			if (!(flag &= value.Completed))
			{
				Debug.LogError(string.Format("Attemption to unload unused resources while loadinOperation wasn't completed. Operation; '{0}' ", value.BundleName));
				return;
			}
		}
		foreach (KeyValuePair<string, AssetsManagerClass.Class3516> keyValuePair2 in this.Dictionary_1)
		{
			AssetsManagerClass.Class3516 value2 = keyValuePair2.Value;
			this.UnloadBundle(value2.BundleName, false);
		}
		this.Dictionary_1.Clear();
		Resources.UnloadUnusedAssets();
	}

	// Token: 0x06010723 RID: 67363 RVA: 0x0062CCEC File Offset: 0x0062AEEC
	public void UnloadBundle(string bundleName, bool unloadAllLoadedObjects)
	{
		if (this.Dictionary_1.ContainsKey(bundleName) && !this.Dictionary_1[bundleName].Completed)
		{
			Debug.LogError(string.Format("Attemption to bundle while loadinOperation wasn't completed. Operation; '{0}' ", bundleName));
			return;
		}
		bundleName = bundleName.ToLower();
		this.method_2(bundleName);
		this.BundlesManager.UnloadBundle(bundleName, unloadAllLoadedObjects);
	}

	// Token: 0x06010724 RID: 67364 RVA: 0x0062CD4C File Offset: 0x0062AF4C
	public void UnloadBundleWithDependences(string bundleName, bool unloadAllLoadedObjects)
	{
		if (this.Dictionary_1.ContainsKey(bundleName) && !this.Dictionary_1[bundleName].Completed)
		{
			Debug.LogError(string.Format("REALLY BAD SITUATION! Attemption to bundle with dependences while loadinOperation wasn't completed. Operation; '{0}' ", bundleName));
			return;
		}
		this.method_2(bundleName);
		this.BundlesManager.UnloadBundle(bundleName, unloadAllLoadedObjects);
		foreach (string bundleName2 in this.BundlesManager.FindDependences(bundleName))
		{
			this.UnloadBundleWithDependences(bundleName2, unloadAllLoadedObjects);
		}
	}

	// Token: 0x06010725 RID: 67365 RVA: 0x0062CDE8 File Offset: 0x0062AFE8
	public void method_2(string bundleName)
	{
		AssetBundle assetBundle = this.BundlesManager.FindBundle(bundleName);
		if (assetBundle == null)
		{
			return;
		}
		foreach (string key in assetBundle.GetAllAssetNames())
		{
			this.Dictionary_0.Remove(key);
		}
	}

	// Token: 0x0400CAB3 RID: 51891
	[NonSerialized]
	public Dictionary<string, UnityEngine.Object> Dictionary_0 = new Dictionary<string, UnityEngine.Object>();

	// Token: 0x0400CAB4 RID: 51892
	[NonSerialized]
	public Dictionary<string, AssetsManagerClass.Class3516> Dictionary_1 = new Dictionary<string, AssetsManagerClass.Class3516>();

	// Token: 0x0400CAB5 RID: 51893
	[NonSerialized]
	public AssetsManagerClass.GClass730 Gclass730_0 = new AssetsManagerClass.GClass730(LoggerMode.Add);

	// Token: 0x0400CAB6 RID: 51894
	[NonSerialized]
	public const string String_0 = "{0}:";

	// Token: 0x0400CAB7 RID: 51895
	[NonSerialized]
	public const string String_1 = "{0}:Asset:{1}";

	// Token: 0x0400CAB8 RID: 51896
	[NonSerialized]
	public const string String_2 = "{0}:MainAsset";

	// Token: 0x0400CAB9 RID: 51897
	[NonSerialized]
	public const string String_3 = "{0}:AllAssets";

	// Token: 0x0400CABA RID: 51898
	[CompilerGenerated]
	[NonSerialized]
	public BundlesManagerClass BundlesManagerClass;

	// Token: 0x02003853 RID: 14419
	public class GClass730 : LoggerClass
	{
		// Token: 0x06015786 RID: 87942 RVA: 0x00261AC7 File Offset: 0x0025FCC7
		public GClass730(LoggerMode mode) : base(LogManager.GetLogger("assets"), mode, false)
		{
		}

		// Token: 0x06015787 RID: 87943 RVA: 0x00261ADB File Offset: 0x0025FCDB
		public void BundleNotFound(ResourceKey resourceKey)
		{
			base.LogError("No bundle found for '{0}'", new object[]
			{
				resourceKey.path
			});
		}

		// Token: 0x06015788 RID: 87944 RVA: 0x00261AF7 File Offset: 0x0025FCF7
		public void CantGetAsset(string assetName)
		{
			base.LogError("Can't get asset:'{0}'", new object[]
			{
				assetName
			});
		}

		// Token: 0x06015789 RID: 87945 RVA: 0x00261B0E File Offset: 0x0025FD0E
		public void CantGetAssetOfType(string assetName, Type type)
		{
			base.LogError("Can't get asset:'{0}' of type:'{1}'", new object[]
			{
				assetName,
				type
			});
		}

		// Token: 0x0601578A RID: 87946 RVA: 0x00261B29 File Offset: 0x0025FD29
		public void UnloadingUnusedResources()
		{
			base.LogInfo("Unloading unused resources", Array.Empty<object>());
		}

		// Token: 0x0601578B RID: 87947 RVA: 0x00261B3B File Offset: 0x0025FD3B
		public void StartLoadBundlesListOperation(string[] bundleNames)
		{
			base.LogInfo("LoadListBundleOperation started, bundles count: {0}", new object[]
			{
				bundleNames.Length
			});
		}

		// Token: 0x0601578C RID: 87948 RVA: 0x00261B59 File Offset: 0x0025FD59
		public void FinishLoadBundlesListOperation(string[] bundleNames)
		{
			base.LogInfo("LoadListBundleOperation finished, bundles count: {0}", new object[]
			{
				bundleNames.Length
			});
		}

		// Token: 0x0601578D RID: 87949 RVA: 0x00261B77 File Offset: 0x0025FD77
		public void LoadAllAssetOperationStarted(AssetBundle bundle)
		{
			this.Log(LogLevel.Trace, "LoadAllAssetOperation started. Bundle name: {0}: ", new object[]
			{
				bundle.name
			});
		}

		// Token: 0x0601578E RID: 87950 RVA: 0x00261B98 File Offset: 0x0025FD98
		public void LoadAllAssetOperationFinished(AssetBundle bundle)
		{
			this.Log(LogLevel.Trace, "LoadAllAssetOperation finished. Bundle name: {0}", new object[]
			{
				bundle.name
			});
		}

		// Token: 0x0601578F RID: 87951 RVA: 0x00261BB9 File Offset: 0x0025FDB9
		public void CantLoadAssetFromBundle(string bundleName)
		{
			base.LogError("Can't load assets from bundle:'{0}'", new object[]
			{
				bundleName
			});
		}

		// Token: 0x06015790 RID: 87952 RVA: 0x00261BD0 File Offset: 0x0025FDD0
		public void AssetLoadFromBundleFinished(string name, string bundleName)
		{
			this.Log(LogLevel.Trace, "Loaded asset:'{0}' from bundle:'{1}'", new object[]
			{
				name,
				bundleName
			});
		}

		// Token: 0x06015791 RID: 87953 RVA: 0x00261BF0 File Offset: 0x0025FDF0
		public void method_3(string assetName, string bundleName)
		{
			this.Log(LogLevel.Error, "Can't load asset:'{0}' from bundle:'{1}'", new object[]
			{
				assetName,
				bundleName
			});
		}

		// Token: 0x06015792 RID: 87954 RVA: 0x00261C10 File Offset: 0x0025FE10
		public void AssetLoadedFromBundle(string assetName, string bundleName)
		{
			this.Log(LogLevel.Trace, "Loaded asset:'{0}' from bundle:'{1}'", new object[]
			{
				assetName,
				bundleName
			});
		}
	}

	// Token: 0x02003854 RID: 14420
	public class Class3515 : Operation<object>
	{
		// Token: 0x06015793 RID: 87955 RVA: 0x00261C30 File Offset: 0x0025FE30
		public static AssetsManagerClass.Class3515 smethod_0(AssetsManagerClass manager, string[] bundleNames, string keyFormat)
		{
			AssetsManagerClass.Class3515 @class = new AssetsManagerClass.Class3515();
			@class.method_0(manager, bundleNames);
			return @class;
		}

		// Token: 0x06015794 RID: 87956 RVA: 0x007176BC File Offset: 0x007158BC
		public void method_0(AssetsManagerClass manager, string[] bundleNames)
		{
			AssetsManagerClass.Class3515.Struct1262 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.class3515_0 = this;
			@struct.manager = manager;
			@struct.bundleNames = bundleNames;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<AssetsManagerClass.Class3515.Struct1262>(ref @struct);
		}
	}

	// Token: 0x02003855 RID: 14421
	public abstract class Class3516 : Operation<object>
	{
		// Token: 0x06015796 RID: 87958 RVA: 0x00717704 File Offset: 0x00715904
		public static AssetsManagerClass.Class3516 smethod_0<T>(AssetsManagerClass manager, string bundleName, string keyFormat, string assetName, bool loadAssetAsync) where T : AssetsManagerClass.Class3516, new()
		{
			string key = string.Format(keyFormat, bundleName, assetName);
			AssetsManagerClass.Class3516 result;
			if (manager.Dictionary_1.TryGetValue(key, out result))
			{
				return result;
			}
			T t = Activator.CreateInstance<T>();
			t.BundleName = bundleName;
			t.AssetName = assetName;
			t.Key = key;
			t.method_0(manager, loadAssetAsync);
			return t;
		}

		// Token: 0x17003506 RID: 13574
		// (get) Token: 0x06015797 RID: 87959 RVA: 0x00261C47 File Offset: 0x0025FE47
		// (set) Token: 0x06015798 RID: 87960 RVA: 0x00261C4F File Offset: 0x0025FE4F
		public string BundleName { get; set; }

		// Token: 0x17003507 RID: 13575
		// (get) Token: 0x06015799 RID: 87961 RVA: 0x00261C58 File Offset: 0x0025FE58
		// (set) Token: 0x0601579A RID: 87962 RVA: 0x00261C60 File Offset: 0x0025FE60
		public string AssetName { get; set; }

		// Token: 0x17003508 RID: 13576
		// (get) Token: 0x0601579B RID: 87963 RVA: 0x00261C69 File Offset: 0x0025FE69
		// (set) Token: 0x0601579C RID: 87964 RVA: 0x00261C71 File Offset: 0x0025FE71
		public string Key { get; set; }

		// Token: 0x0601579D RID: 87965 RVA: 0x00717768 File Offset: 0x00715968
		public void method_0(AssetsManagerClass manager, bool loadAssetAsync)
		{
			UnityEngine.Object @object = manager.method_0(this.Key);
			if (@object != null)
			{
				Debug.LogWarningFormat("Asset '{0}' already loaded", new object[]
				{
					this.Key
				});
				base.Result = @object;
				return;
			}
			manager.Dictionary_1.Add(this.Key, this);
			AssetBundle assetBundle = manager.BundlesManager.FindBundle(this.BundleName);
			if (assetBundle != null)
			{
				if (loadAssetAsync)
				{
					this.vmethod_1(manager, assetBundle);
					return;
				}
				this.vmethod_0(manager, assetBundle);
				return;
			}
			else
			{
				IOperation<AssetBundle> operation = manager.BundlesManager.LoadBundleAsync(this.BundleName, true);
				if (operation.Completed)
				{
					this.method_2(manager, operation, loadAssetAsync);
					return;
				}
				this.method_1(manager, operation, loadAssetAsync);
				return;
			}
		}

		// Token: 0x0601579E RID: 87966 RVA: 0x00717820 File Offset: 0x00715A20
		public void method_1(AssetsManagerClass manager, IOperation<AssetBundle> loadBundleOperation, bool loadAssetAsync)
		{
			AssetsManagerClass.Class3516.Struct1263 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.class3516_0 = this;
			@struct.manager = manager;
			@struct.loadBundleOperation = loadBundleOperation;
			@struct.loadAssetAsync = loadAssetAsync;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<AssetsManagerClass.Class3516.Struct1263>(ref @struct);
		}

		// Token: 0x0601579F RID: 87967 RVA: 0x00717870 File Offset: 0x00715A70
		public void method_2(AssetsManagerClass manager, IOperation<AssetBundle> loadBundleOperation, bool loadAssetAsync)
		{
			if (!loadBundleOperation.Succeed)
			{
				manager.Dictionary_1.Remove(this.Key);
				this.Error = loadBundleOperation.Error;
				return;
			}
			AssetBundle result = loadBundleOperation.Result;
			if (loadAssetAsync)
			{
				this.vmethod_1(manager, result);
				return;
			}
			this.vmethod_0(manager, result);
		}

		// Token: 0x060157A0 RID: 87968
		public abstract void vmethod_0(AssetsManagerClass manager, AssetBundle bundle);

		// Token: 0x060157A1 RID: 87969
		public abstract Task vmethod_1(AssetsManagerClass manager, AssetBundle bundle);

		// Token: 0x060157A2 RID: 87970 RVA: 0x00261C7A File Offset: 0x0025FE7A
		public Class3516()
		{
		}

		// Token: 0x0401239A RID: 74650
		[CompilerGenerated]
		[NonSerialized]
		public string String_0;

		// Token: 0x0401239B RID: 74651
		[CompilerGenerated]
		[NonSerialized]
		public string String_1;

		// Token: 0x0401239C RID: 74652
		[CompilerGenerated]
		[NonSerialized]
		public string String_2;
	}

	// Token: 0x02003856 RID: 14422
	public class Class3517 : AssetsManagerClass.Class3516
	{
		// Token: 0x060157A3 RID: 87971 RVA: 0x007178C0 File Offset: 0x00715AC0
		public override Task vmethod_1(AssetsManagerClass manager, AssetBundle bundle)
		{
			AssetsManagerClass.Class3517.Struct1264 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.class3517_0 = this;
			@struct.manager = manager;
			@struct.bundle = bundle;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AssetsManagerClass.Class3517.Struct1264>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060157A4 RID: 87972 RVA: 0x00717914 File Offset: 0x00715B14
		public override void vmethod_0(AssetsManagerClass manager, AssetBundle bundle)
		{
			string text = bundle.FixAssetName(base.AssetName);
			UnityEngine.Object asset = bundle.LoadAsset(text);
			this.method_3(manager, text, asset);
		}

		// Token: 0x060157A5 RID: 87973 RVA: 0x00717940 File Offset: 0x00715B40
		public void method_3(AssetsManagerClass manager, string bundleName, UnityEngine.Object asset)
		{
			if (asset != null)
			{
				manager.Dictionary_0.Add(bundleName, asset);
				manager.Gclass730_0.AssetLoadedFromBundle(base.AssetName, base.BundleName);
				base.Result = asset;
				return;
			}
			manager.Dictionary_1.Remove(base.Key);
			this.Error = string.Format("Can't load asset:'{0}' from bundle:'{1}'", base.AssetName, base.BundleName);
			manager.Gclass730_0.method_3(base.AssetName, base.BundleName);
		}
	}

	// Token: 0x02003857 RID: 14423
	public class Class3518 : AssetsManagerClass.Class3516
	{
		// Token: 0x060157A7 RID: 87975 RVA: 0x00261C8A File Offset: 0x0025FE8A
		public override Task vmethod_1(AssetsManagerClass manager, AssetBundle bundle)
		{
			this.vmethod_0(manager, bundle);
			return Task.CompletedTask;
		}

		// Token: 0x060157A8 RID: 87976 RVA: 0x007179C8 File Offset: 0x00715BC8
		public override void vmethod_0(AssetsManagerClass manager, AssetBundle bundle)
		{
			string bundleName = bundle.FixAssetName(base.AssetName);
			UnityEngine.Object mainAsset = bundle.mainAsset;
			this.method_3(manager, bundleName, mainAsset);
		}

		// Token: 0x060157A9 RID: 87977 RVA: 0x007179F4 File Offset: 0x00715BF4
		public void method_3(AssetsManagerClass manager, string bundleName, UnityEngine.Object asset)
		{
			if (asset != null)
			{
				manager.Dictionary_0.Add(bundleName, asset);
				base.Result = asset;
				return;
			}
			manager.Dictionary_1.Remove(base.Key);
			this.Error = string.Format("Can't load asset:'{0}' from bundle:'{1}'", base.AssetName, base.BundleName);
			Debug.LogError(this.Error);
		}
	}

	// Token: 0x02003858 RID: 14424
	public class Class3519 : AssetsManagerClass.Class3516
	{
		// Token: 0x060157AB RID: 87979 RVA: 0x00717A58 File Offset: 0x00715C58
		public override Task vmethod_1(AssetsManagerClass manager, AssetBundle bundle)
		{
			AssetsManagerClass.Class3519.Struct1265 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.class3519_0 = this;
			@struct.manager = manager;
			@struct.bundle = bundle;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AssetsManagerClass.Class3519.Struct1265>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060157AC RID: 87980 RVA: 0x00717AAC File Offset: 0x00715CAC
		public override void vmethod_0(AssetsManagerClass manager, AssetBundle bundle)
		{
			UnityEngine.Object[] assets = bundle.LoadAllAssets();
			this.method_3(manager, bundle, assets);
		}

		// Token: 0x060157AD RID: 87981 RVA: 0x00717ACC File Offset: 0x00715CCC
		public void method_3(AssetsManagerClass manager, AssetBundle bundle, UnityEngine.Object[] assets)
		{
			if (assets != null)
			{
				string[] allAssetNames = bundle.GetAllAssetNames();
				if (allAssetNames.Length == assets.Length)
				{
					for (int i = 0; i < allAssetNames.Length; i++)
					{
						string text = allAssetNames[i];
						UnityEngine.Object value = assets[i];
						if (manager.Dictionary_0.ContainsKey(text))
						{
							Debug.LogErrorFormat("Name {0}, already exists", new object[]
							{
								text
							});
						}
						else
						{
							manager.Dictionary_0.Add(text, value);
							manager.Gclass730_0.AssetLoadFromBundleFinished(text, base.BundleName);
						}
					}
					base.Result = assets;
					return;
				}
			}
			manager.Dictionary_1.Remove(base.Key);
			this.Error = string.Format("Can't load assets from bundle:'{0}'", base.BundleName);
			manager.Gclass730_0.CantLoadAssetFromBundle(base.BundleName);
		}
	}

	// Token: 0x02003859 RID: 14425
	public class Class3526 : GClass3968
	{
		// Token: 0x060157AF RID: 87983 RVA: 0x00261CA9 File Offset: 0x0025FEA9
		public static AssetsManagerClass.Class3526 smethod_0(AssetsManagerClass manager, string bundleName, string sceneName, LoadSceneMode loadSceneMode, bool allowSceneActivation, Action<float> progressCallback)
		{
			AssetsManagerClass.Class3526 @class = new AssetsManagerClass.Class3526();
			@class.method_0(manager, bundleName, sceneName, loadSceneMode, allowSceneActivation, progressCallback);
			return @class;
		}

		// Token: 0x060157B0 RID: 87984 RVA: 0x00717B88 File Offset: 0x00715D88
		public void method_0(AssetsManagerClass manager, string bundleName, string sceneName, LoadSceneMode loadSceneMode, bool allowSceneActivation, Action<float> progressCallback)
		{
			AssetsManagerClass.Class3526.Struct1266 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.class3526_0 = this;
			@struct.manager = manager;
			@struct.bundleName = bundleName;
			@struct.sceneName = sceneName;
			@struct.loadSceneMode = loadSceneMode;
			@struct.allowSceneActivation = allowSceneActivation;
			@struct.progressCallback = progressCallback;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<AssetsManagerClass.Class3526.Struct1266>(ref @struct);
		}

		// Token: 0x0401239D RID: 74653
		[NonSerialized]
		public static AssetsManagerClass.Class3526.Class411 Class411_0 = new AssetsManagerClass.Class3526.Class411();

		// Token: 0x02003AF4 RID: 15092
		public class Class411 : LoggerClass
		{
			// Token: 0x06016231 RID: 90673 RVA: 0x00269F64 File Offset: 0x00268164
			public Class411() : base("scenes", LoggerMode.Add, false)
			{
			}
		}
	}

	// Token: 0x0200385A RID: 14426
	[CompilerGenerated]
	[Serializable]
	public class Class3520
	{
		// Token: 0x060157B5 RID: 87989 RVA: 0x00261CE6 File Offset: 0x0025FEE6
		public string method_0(string name)
		{
			return name.ToLower();
		}

		// Token: 0x0401239E RID: 74654
		public static readonly AssetsManagerClass.Class3520 class3520_0 = new AssetsManagerClass.Class3520();

		// Token: 0x0401239F RID: 74655
		public static Func<string, string> func_0;
	}
}
