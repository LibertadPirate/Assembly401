using System;
using Comfort.Common;
using EFT;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020020E3 RID: 8419
public interface IAssetsManager
{
	// Token: 0x0601073F RID: 67391
	string GetAssetName(ResourceKey resourceKey);

	// Token: 0x06010740 RID: 67392
	UnityEngine.Object GetAsset(string assetName);

	// Token: 0x06010741 RID: 67393
	T GetAsset<T>(string assetName) where T : UnityEngine.Object;

	// Token: 0x17002B7B RID: 11131
	// (get) Token: 0x06010742 RID: 67394
	// (set) Token: 0x06010743 RID: 67395
	string[] Variants { get; set; }

	// Token: 0x06010744 RID: 67396
	IOperation<object> LoadAssetAsync(string bundleName, string assetName);

	// Token: 0x06010745 RID: 67397
	IOperation<object> LoadAssetAsync(ResourceKey resourceKey);

	// Token: 0x06010746 RID: 67398
	IOperation<object> LoadMainAssetAsync(string bundleName);

	// Token: 0x06010747 RID: 67399
	IOperation LoadAssetsAsync(string bundleName);

	// Token: 0x06010748 RID: 67400
	IOperation LoadBundlesAsync(string[] resourceKeys);

	// Token: 0x06010749 RID: 67401
	GClass3968 LoadScene(string bundleName, string sceneName, LoadSceneMode loadSceneMode = LoadSceneMode.Single, bool allowSceneActivation = true, Action<float> progressCallback = null);

	// Token: 0x0601074A RID: 67402
	void UnloadBundle(string prefubId, bool unloadAllLoadedObjects);

	// Token: 0x0601074B RID: 67403
	void UnloadBundleWithDependences(string assetName, bool unloadAllLoadedObjects);

	// Token: 0x0601074C RID: 67404
	void UnloadUnusedResources();
}
