using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using UnityEngine;

// Token: 0x02000F94 RID: 3988
public abstract class GClass1805
{
	// Token: 0x06007C9B RID: 31899 RVA: 0x0046BE54 File Offset: 0x0046A054
	public static Task<IEasyAssets> CreateEasyAssets(GameObject gameObject, Func<string, bool> shouldExclude, IBundleLock bundleLock, string platformName, Func<string, Task> bundlesCheck)
	{
		GClass1805.Struct280 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IEasyAssets>.Create();
		@struct.gameObject = gameObject;
		@struct.shouldExclude = shouldExclude;
		@struct.bundleLock = bundleLock;
		@struct.platformName = platformName;
		@struct.bundlesCheck = bundlesCheck;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1805.Struct280>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06007C9C RID: 31900 RVA: 0x0046BEB8 File Offset: 0x0046A0B8
	public static Operation<IAssetsManager> CreateAssetsManager(bool updateBundles = false)
	{
		string platformName = Application.platform.GetPlatformName();
		Debug.Log("Using real bundles");
		return GClass3962.Run(new GStruct453
		{
			DownloadingUrl = GClass1805.GetDownloadingUrl(platformName),
			ManifestBundleName = platformName,
			ManifestAssetName = "AssetBundleManifest",
			UpdateUrl = (updateBundles ? GClass1805.smethod_0(platformName) : null)
		});
	}

	// Token: 0x06007C9D RID: 31901 RVA: 0x0046BF1C File Offset: 0x0046A11C
	public static string GetDownloadingUrl(string platformName)
	{
		string relativePath = GClass1805.GetRelativePath();
		return string.Format("{0}/{1}/", relativePath, platformName);
	}

	// Token: 0x06007C9E RID: 31902 RVA: 0x001CB313 File Offset: 0x001C9513
	public static string smethod_0(string platformName)
	{
		return GClass1805.GetDownloadingUrl(platformName);
	}

	// Token: 0x06007C9F RID: 31903 RVA: 0x0046BF3C File Offset: 0x0046A13C
	public static string GetRelativePath()
	{
		if (Application.isEditor)
		{
			return "file:///" + Environment.CurrentDirectory.Replace("\\", "/") + "/StreamingAssets";
		}
		if (!Application.isMobilePlatform && !Application.isConsolePlatform)
		{
			return "file:///" + Application.streamingAssetsPath;
		}
		return Application.streamingAssetsPath;
	}

	// Token: 0x06007CA0 RID: 31904 RVA: 0x001CB31B File Offset: 0x001C951B
	public static string GetPlatformName(this RuntimePlatform platform)
	{
		if (platform <= RuntimePlatform.WindowsPlayer)
		{
			if (platform == RuntimePlatform.OSXPlayer)
			{
				return "OSX";
			}
			if (platform == RuntimePlatform.WindowsPlayer)
			{
				return "Windows";
			}
		}
		else
		{
			if (platform == RuntimePlatform.IPhonePlayer)
			{
				return "iOS";
			}
			if (platform == RuntimePlatform.Android)
			{
				return "Android";
			}
		}
		return null;
	}

	// Token: 0x040069DB RID: 27099
	public const string BUNDLE_EXTENSION = ".bundle";

	// Token: 0x040069DC RID: 27100
	public const string STREAMING_ASSETS_DIR_NAME = "StreamingAssets";

	// Token: 0x040069DD RID: 27101
	[NonSerialized]
	public const string String_0 = "Assets/Scenes/";

	// Token: 0x040069DE RID: 27102
	[NonSerialized]
	public const string String_1 = null;
}
