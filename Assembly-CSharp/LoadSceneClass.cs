using System;
using System.IO;
using System.Threading;
using Comfort.Common;
using EFT;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000F95 RID: 3989
public abstract class LoadSceneClass
{
	// Token: 0x06007CA1 RID: 31905 RVA: 0x0046BF98 File Offset: 0x0046A198
	public static T Instantiate<T>(this IAssetsManager assetsManager, string assetName) where T : UnityEngine.Object
	{
		T asset = assetsManager.GetAsset<T>(assetName);
		if (asset != null)
		{
			T t = UnityEngine.Object.Instantiate<T>(asset);
			if (t != null)
			{
				return t;
			}
		}
		Debug.LogErrorFormat("Can't instantiate assetName:{0} as:{1}", new object[]
		{
			assetName,
			typeof(T)
		});
		return default(T);
	}

	// Token: 0x06007CA2 RID: 31906 RVA: 0x0046BFFC File Offset: 0x0046A1FC
	public static T Instantiate<T>(this IAssetsManager assetsManager, string assetName, Vector3 position, Quaternion rotation) where T : UnityEngine.Object
	{
		T asset = assetsManager.GetAsset<T>(assetName);
		if (asset != null)
		{
			T t = UnityEngine.Object.Instantiate<T>(asset, position, rotation);
			if (t != null)
			{
				return t;
			}
		}
		Debug.LogErrorFormat("Can't instantiate assetName:{0} as:{1}", new object[]
		{
			assetName,
			typeof(T)
		});
		return default(T);
	}

	// Token: 0x06007CA3 RID: 31907 RVA: 0x0046C064 File Offset: 0x0046A264
	public static T Instantiate<T>(this IAssetsManager assetsManager, ResourceKey resourceKey) where T : UnityEngine.Object
	{
		string assetName = assetsManager.GetAssetName(resourceKey);
		if (!string.IsNullOrEmpty(assetName))
		{
			return assetsManager.Instantiate(assetName);
		}
		return UnityEngine.Object.Instantiate<T>(GClass861.Load<T>("Doge"));
	}

	// Token: 0x06007CA4 RID: 31908 RVA: 0x0046C098 File Offset: 0x0046A298
	public static T Instantiate<T>(this IAssetsManager assetsManager, ResourceKey resourceKey, Vector3 position, Quaternion rotation) where T : UnityEngine.Object
	{
		string assetName = assetsManager.GetAssetName(resourceKey);
		if (!string.IsNullOrEmpty(assetName))
		{
			return assetsManager.Instantiate(assetName, position, rotation);
		}
		return UnityEngine.Object.Instantiate<T>(GClass861.Load<T>("Doge"));
	}

	// Token: 0x06007CA5 RID: 31909 RVA: 0x001CB34D File Offset: 0x001C954D
	public static GClass2287 LoadScenesFromPreset(this IAssetsManager assetsManager, ServerScenesDataStruct preset, bool loadFirstAsSingle, bool loadInParallelMode, bool allowSceneActivation, CancellationToken cancellationToken = default(CancellationToken), IProgress<float> progress = null)
	{
		return GClass2287.smethod_0(preset, assetsManager, loadFirstAsSingle, loadInParallelMode, allowSceneActivation, cancellationToken, progress);
	}

	// Token: 0x06007CA6 RID: 31910 RVA: 0x001CB35E File Offset: 0x001C955E
	public static GClass2287 LoadScenesFromPreset(this IAssetsManager assetsManager, ScenesPreset preset, bool loadFirstAsSingle, bool loadInParallelMode, bool allowSceneActivation, CancellationToken cancellationToken = default(CancellationToken))
	{
		return GClass2287.smethod_1(preset, assetsManager, loadFirstAsSingle, loadInParallelMode, allowSceneActivation, cancellationToken, null);
	}

	// Token: 0x06007CA7 RID: 31911 RVA: 0x0046C0D0 File Offset: 0x0046A2D0
	public static GClass3968 LoadScene(this IAssetsManager manager, ResourceKey resourceKey, LoadSceneMode loadSceneMode = LoadSceneMode.Single, bool allowSceneActivation = true, Action<float> progressCallback = null)
	{
		string sceneName = resourceKey.ToAssetName();
		string path = resourceKey.path;
		return manager.LoadScene(path, sceneName, loadSceneMode, allowSceneActivation, progressCallback);
	}

	// Token: 0x06007CA8 RID: 31912 RVA: 0x0046C0F8 File Offset: 0x0046A2F8
	public static IOperation LoadSceneByReference(this IAssetsManager manager, string reference, LoadSceneMode loadSceneMode = LoadSceneMode.Single, bool allowSceneActivation = true, Action<float> progressCallback = null)
	{
		if (string.IsNullOrEmpty(reference))
		{
			return Operation.FailedOperation("invalid argument");
		}
		ResourceKey resourceKey = LoadSceneClass.smethod_0(reference);
		if (resourceKey != null)
		{
			return manager.LoadScene(resourceKey, loadSceneMode, allowSceneActivation, progressCallback);
		}
		SceneManager.LoadScene(Path.GetFileNameWithoutExtension(reference), loadSceneMode);
		return Operation.SucceedOperation();
	}

	// Token: 0x06007CA9 RID: 31913 RVA: 0x001CB36E File Offset: 0x001C956E
	public static ResourceKey smethod_0(string reference)
	{
		if (reference.Contains(".bundle"))
		{
			return new ResourceKey
			{
				path = reference
			};
		}
		return null;
	}
}
