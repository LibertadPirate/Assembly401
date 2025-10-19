using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Diz.DependencyManager;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000FD3 RID: 4051
public abstract class GClass1857
{
	// Token: 0x06007D91 RID: 32145 RVA: 0x0046D464 File Offset: 0x0046B664
	public static T InstantiateAsset<T>(this IEasyAssets easyAssets, string key) where T : UnityEngine.Object
	{
		T t = UnityEngine.Object.Instantiate<T>(easyAssets.GetAsset(key, null));
		t.name = t.name.Replace("(Clone)", string.Empty);
		return t;
	}

	// Token: 0x06007D92 RID: 32146 RVA: 0x0046D4A8 File Offset: 0x0046B6A8
	public static T InstantiateAsset<T>(this IEasyAssets easyAssets, ResourceKey key, Transform parent = null) where T : UnityEngine.Object
	{
		T t = UnityEngine.Object.Instantiate<T>(easyAssets.GetAsset(key.path, key.rcid), parent);
		t.name = t.name.Replace("(Clone)", string.Empty);
		return t;
	}

	// Token: 0x06007D93 RID: 32147 RVA: 0x001CBD3D File Offset: 0x001C9F3D
	[CanBeNull]
	public static T GetAsset<T>(this IEasyAssets easyAssets, ResourceKey key) where T : UnityEngine.Object
	{
		return easyAssets.GetAsset(key.path, key.rcid);
	}

	// Token: 0x06007D94 RID: 32148 RVA: 0x001CBD51 File Offset: 0x001C9F51
	[CanBeNull]
	public static UnityEngine.Object GetDefaultAsset(this IEasyAssets easyAssets)
	{
		return easyAssets.System.GetDefaultNode().Data.Assets.FirstOrDefault<UnityEngine.Object>();
	}

	// Token: 0x06007D95 RID: 32149 RVA: 0x0046D4F4 File Offset: 0x0046B6F4
	[CanBeNull]
	public static T GetAsset<T>(this IEasyAssets easyAssets, string key, string assetName = null) where T : UnityEngine.Object
	{
		GClass1857.Class1147<T> @class = new GClass1857.Class1147<T>();
		@class.assetName = assetName;
		IEasyBundle data = easyAssets.System.GetNode(key).Data;
		if (data.LoadState.Value == ELoadState.Failed)
		{
			return (T)((object)easyAssets.System.GetDefaultNode().Data.Assets.FirstOrDefault<UnityEngine.Object>());
		}
		if (data.LoadState.Value != ELoadState.Loaded)
		{
			throw new Exception(key + " is not loaded. You should load it first.");
		}
		UnityEngine.Object @object;
		if (string.IsNullOrEmpty(@class.assetName))
		{
			if (data.SameNameAsset != null && data.SameNameAsset is T)
			{
				@object = data.SameNameAsset;
			}
			else
			{
				@object = data.Assets.FirstOrDefault(new Func<UnityEngine.Object, bool>(GClass1857.Class1146<T>.class1146_0.method_0));
			}
		}
		else
		{
			@object = data.Assets.FirstOrDefault(new Func<UnityEngine.Object, bool>(@class.method_0));
		}
		UnityEngine.Object object2 = @object;
		T t = (object2 is T) ? ((T)((object)object2)) : ((object2 is GameObject) ? ((GameObject)object2).GetComponent<T>() : default(T));
		if (t == null)
		{
			string str = "Error: could not find component ";
			Type typeFromHandle = typeof(T);
			string str2 = (typeFromHandle != null) ? typeFromHandle.ToString() : null;
			string str3 = " on object ";
			UnityEngine.Object object3 = object2;
			Debug.LogError(str + str2 + str3 + ((object3 != null) ? object3.ToString() : null));
		}
		return t;
	}

	// Token: 0x06007D96 RID: 32150 RVA: 0x0046D654 File Offset: 0x0046B854
	public static bool TryGetAsset<T>(this IEasyAssets easyAssets, out T asset, string key, string assetName = null) where T : UnityEngine.Object
	{
		asset = default(T);
		if (!easyAssets.IsAssetLoaded(key))
		{
			Debug.LogWarning("Bundle " + key + " not loaded");
			return false;
		}
		asset = easyAssets.GetAsset(key, assetName);
		return asset != null;
	}

	// Token: 0x06007D97 RID: 32151 RVA: 0x001CBD6D File Offset: 0x001C9F6D
	public static DependencyGraphClass<IEasyBundle>.GClass1661 Retain(this IEasyAssets easyAssets, string key, [CanBeNull] Func<string, bool> dependencyPredicate, IProgress<float> progress)
	{
		return easyAssets.System.Retain(key, progress);
	}

	// Token: 0x06007D98 RID: 32152 RVA: 0x001CBD7C File Offset: 0x001C9F7C
	public static DependencyGraphClass<IEasyBundle>.GClass1661 Retain(this IEasyAssets easyAssets, IEnumerable<string> keys, IProgress<float> progress = null, CancellationToken ct = default(CancellationToken))
	{
		return easyAssets.System.Retain(keys, progress, ct);
	}

	// Token: 0x06007D99 RID: 32153 RVA: 0x001CBD8C File Offset: 0x001C9F8C
	public static DependencyGraphClass<IEasyBundle>.GClass1660 RetainSeparate(this IEasyAssets easyAssets, IEnumerable<string> keys, IProgress<float> progress = null, CancellationToken ct = default(CancellationToken))
	{
		return easyAssets.System.RetainSeparate(keys, progress, ct);
	}

	// Token: 0x06007D9A RID: 32154 RVA: 0x001CBD9C File Offset: 0x001C9F9C
	public static Task<DependencyGraphClass<IEasyBundle>.GClass1660> RetainSeparateTask(this IEasyAssets easyAssets, IEnumerable<string> keys, IProgress<float> progress = null, CancellationToken ct = default(CancellationToken))
	{
		return easyAssets.System.RetainSeparateAsync(keys, progress, ct);
	}

	// Token: 0x06007D9B RID: 32155 RVA: 0x0046D6A8 File Offset: 0x0046B8A8
	public static void WaitForAllBundles(DependencyGraphClass<IEasyBundle>.GClass1661[] bundles, Action onFinished, CancellationToken cancellationToken = default(CancellationToken), IProgress<float> progress = null)
	{
		GClass1857.Struct286 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.bundles = bundles;
		@struct.onFinished = onFinished;
		@struct.cancellationToken = cancellationToken;
		@struct.progress = progress;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<GClass1857.Struct286>(ref @struct);
	}

	// Token: 0x06007D9C RID: 32156 RVA: 0x0046D6F8 File Offset: 0x0046B8F8
	public static void WaitForAllBundles(DependencyGraphClass<IEasyBundle>.GClass1661 bundles, Action onFinished, CancellationToken cancellationToken = default(CancellationToken), IProgress<float> progress = null)
	{
		GClass1857.Struct287 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.bundles = bundles;
		@struct.onFinished = onFinished;
		@struct.cancellationToken = cancellationToken;
		@struct.progress = progress;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<GClass1857.Struct287>(ref @struct);
	}

	// Token: 0x06007D9D RID: 32157 RVA: 0x0046D748 File Offset: 0x0046B948
	public static Task smethod_0(DependencyGraphClass<IEasyBundle>.GClass1661[] bundles, Action onFinished, CancellationToken cancellationToken = default(CancellationToken), IProgress<float> progress = null)
	{
		GClass1857.Struct288 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.bundles = bundles;
		@struct.onFinished = onFinished;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1857.Struct288>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06007D9E RID: 32158 RVA: 0x0046D79C File Offset: 0x0046B99C
	public static Task WaitForAllBundlesJob(DependencyGraphClass<IEasyBundle>.GClass1661 bundles, Action onFinished, CancellationToken cancellationToken = default(CancellationToken), IProgress<float> progress = null)
	{
		GClass1857.Struct289 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.bundles = bundles;
		@struct.onFinished = onFinished;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1857.Struct289>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06007D9F RID: 32159 RVA: 0x001CBDAC File Offset: 0x001C9FAC
	public static Task LoadBundles(DependencyGraphClass<IEasyBundle>.GClass1661[] bundles)
	{
		return Task.WhenAll(bundles.Select(new Func<DependencyGraphClass<IEasyBundle>.GClass1661, Task>(GClass1857.Class1145.class1145_0.method_0)).ToArray<Task>());
	}

	// Token: 0x06007DA0 RID: 32160 RVA: 0x001CBDDD File Offset: 0x001C9FDD
	public static Task LoadBundles(DependencyGraphClass<IEasyBundle>.GClass1661 bundles)
	{
		return bundles.LoadingJob;
	}

	// Token: 0x06007DA1 RID: 32161 RVA: 0x001CBDE5 File Offset: 0x001C9FE5
	public static bool IsAssetLoaded(this IEasyAssets easyAssets, string key)
	{
		return easyAssets.System.GetNode(key).Data.LoadState.Value == ELoadState.Loaded;
	}

	// Token: 0x02002926 RID: 10534
	[CompilerGenerated]
	[Serializable]
	public class Class1145
	{
		// Token: 0x06012215 RID: 74261 RVA: 0x0023D2D5 File Offset: 0x0023B4D5
		public Task method_0(DependencyGraphClass<IEasyBundle>.GClass1661 x)
		{
			return x.LoadingJob;
		}

		// Token: 0x0400EC1D RID: 60445
		public static readonly GClass1857.Class1145 class1145_0 = new GClass1857.Class1145();

		// Token: 0x0400EC1E RID: 60446
		public static Func<DependencyGraphClass<IEasyBundle>.GClass1661, Task> func_0;
	}

	// Token: 0x02002927 RID: 10535
	[CompilerGenerated]
	[Serializable]
	public class Class1146<T> where T : UnityEngine.Object
	{
		// Token: 0x06012218 RID: 74264 RVA: 0x0067D29C File Offset: 0x0067B49C
		public bool method_0(UnityEngine.Object a)
		{
			if (!(a is T))
			{
				GameObject gameObject = a as GameObject;
				return gameObject != null && gameObject.GetComponent<T>() != null;
			}
			return true;
		}

		// Token: 0x0400EC1F RID: 60447
		public static readonly GClass1857.Class1146<T> class1146_0 = new GClass1857.Class1146<T>();

		// Token: 0x0400EC20 RID: 60448
		public static Func<UnityEngine.Object, bool> func_0;
	}

	// Token: 0x02002928 RID: 10536
	[CompilerGenerated]
	public class Class1147<T> where T : UnityEngine.Object
	{
		// Token: 0x0601221A RID: 74266 RVA: 0x0023D2F9 File Offset: 0x0023B4F9
		public bool method_0(UnityEngine.Object x)
		{
			return string.Equals(x.name, this.assetName, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x0400EC21 RID: 60449
		public string assetName;
	}
}
