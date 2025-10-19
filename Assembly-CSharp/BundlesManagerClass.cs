using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;
using UnityEngine.Build.Pipeline;

// Token: 0x020020E2 RID: 8418
public class BundlesManagerClass
{
	// Token: 0x06010733 RID: 67379 RVA: 0x0022B295 File Offset: 0x00229495
	public BundlesManagerClass(CompatibilityAssetBundleManifest manifest, string downloadingUrl, List<string> excludedDependenciesMask)
	{
		this.Manifest = manifest;
		this.DownloadingUrl = downloadingUrl;
		this.LoadingUrl = downloadingUrl.Substring(7);
		this.List_0 = excludedDependenciesMask;
	}

	// Token: 0x17002B77 RID: 11127
	// (get) Token: 0x06010734 RID: 67380 RVA: 0x0022B2D5 File Offset: 0x002294D5
	public string DownloadingUrl { get; }

	// Token: 0x17002B78 RID: 11128
	// (get) Token: 0x06010735 RID: 67381 RVA: 0x0022B2DD File Offset: 0x002294DD
	public string LoadingUrl { get; }

	// Token: 0x17002B79 RID: 11129
	// (get) Token: 0x06010736 RID: 67382 RVA: 0x0022B2E5 File Offset: 0x002294E5
	public CompatibilityAssetBundleManifest Manifest { get; }

	// Token: 0x17002B7A RID: 11130
	// (get) Token: 0x06010737 RID: 67383 RVA: 0x0022B2ED File Offset: 0x002294ED
	// (set) Token: 0x06010738 RID: 67384 RVA: 0x0022B2F5 File Offset: 0x002294F5
	public string[] Variants { get; set; }

	// Token: 0x06010739 RID: 67385 RVA: 0x0022B2FE File Offset: 0x002294FE
	public IOperation<AssetBundle> LoadBundleAsync(string bundleName, bool logErrors = true)
	{
		return BundlesManagerClass.Class3524.smethod_0(this, bundleName, logErrors);
	}

	// Token: 0x0601073A RID: 67386 RVA: 0x0062D014 File Offset: 0x0062B214
	public void UnloadBundle(string bundleName, bool unloadAllLoadedObjects)
	{
		BundlesManagerClass.Class3523 @class;
		if (this.Dictionary_0.TryGetValue(bundleName, out @class))
		{
			@class.Counter--;
			if (@class.Counter == 0)
			{
				@class.AssetBundle.Unload(unloadAllLoadedObjects);
				this.Dictionary_0.Remove(bundleName);
				Debug.LogFormat("AssetBundle '{0}' has been unloaded successfully", new object[]
				{
					bundleName
				});
				return;
			}
		}
		else
		{
			Debug.LogWarningFormat("AssetBundle '{0}' already unloaded", new object[]
			{
				bundleName
			});
		}
	}

	// Token: 0x0601073B RID: 67387 RVA: 0x0062D08C File Offset: 0x0062B28C
	public AssetBundle FindBundle(string bundleName)
	{
		BundlesManagerClass.Class3523 @class;
		if (!this.Dictionary_0.TryGetValue(bundleName, out @class))
		{
			return null;
		}
		return @class.AssetBundle;
	}

	// Token: 0x0601073C RID: 67388 RVA: 0x0022B308 File Offset: 0x00229508
	public IEnumerable<string> FindDependences(string bundleName)
	{
		return this.Manifest.GetAllDependencies(bundleName).Select(new Func<string, string>(this.method_0)).Where(new Func<string, bool>(this.method_1)).ToArray<string>();
	}

	// Token: 0x0601073D RID: 67389 RVA: 0x0062D0B4 File Offset: 0x0062B2B4
	public string method_0(string bundleName)
	{
		string[] allAssetBundlesWithVariant = this.Manifest.GetAllAssetBundlesWithVariant();
		if (Array.IndexOf<string>(allAssetBundlesWithVariant, bundleName) < 0)
		{
			return bundleName;
		}
		string[] array = bundleName.Split('.', StringSplitOptions.None);
		int num = int.MaxValue;
		int num2 = -1;
		for (int i = 0; i < allAssetBundlesWithVariant.Length; i++)
		{
			string[] array2 = allAssetBundlesWithVariant[i].Split('.', StringSplitOptions.None);
			if (!(array2[0] != array[0]))
			{
				int num3 = Array.IndexOf<string>(this.Variants, array2[1]);
				if (num3 != -1 && num3 < num)
				{
					num = num3;
					num2 = i;
				}
			}
		}
		if (num2 == -1)
		{
			return bundleName;
		}
		return allAssetBundlesWithVariant[num2];
	}

	// Token: 0x0601073E RID: 67390 RVA: 0x0022B33D File Offset: 0x0022953D
	[CompilerGenerated]
	public bool method_1(string dependency)
	{
		return dependency != null && !this.List_0.Any(new Func<string, bool>(dependency.Contains));
	}

	// Token: 0x0400CABF RID: 51903
	[NonSerialized]
	public Dictionary<string, BundlesManagerClass.Class3523> Dictionary_0 = new Dictionary<string, BundlesManagerClass.Class3523>();

	// Token: 0x0400CAC0 RID: 51904
	[NonSerialized]
	public Dictionary<string, BundlesManagerClass.Class3524> Dictionary_1 = new Dictionary<string, BundlesManagerClass.Class3524>();

	// Token: 0x0400CAC1 RID: 51905
	[NonSerialized]
	public List<string> List_0;

	// Token: 0x0400CAC2 RID: 51906
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400CAC3 RID: 51907
	[CompilerGenerated]
	[NonSerialized]
	public string String_1;

	// Token: 0x0400CAC4 RID: 51908
	[CompilerGenerated]
	[NonSerialized]
	public CompatibilityAssetBundleManifest CompatibilityAssetBundleManifest_0;

	// Token: 0x0400CAC5 RID: 51909
	[CompilerGenerated]
	[NonSerialized]
	public string[] String_2;

	// Token: 0x02003861 RID: 14433
	public class Class3523
	{
		// Token: 0x060157C5 RID: 88005 RVA: 0x00261D6E File Offset: 0x0025FF6E
		public Class3523(AssetBundle assetBundle)
		{
			this.AssetBundle = assetBundle;
			this.Counter = 1;
		}

		// Token: 0x040123CB RID: 74699
		public readonly AssetBundle AssetBundle;

		// Token: 0x040123CC RID: 74700
		public int Counter;
	}

	// Token: 0x02003862 RID: 14434
	public class GClass3967 : Operation<byte[]>
	{
		// Token: 0x060157C6 RID: 88006 RVA: 0x00261D84 File Offset: 0x0025FF84
		public static BundlesManagerClass.GClass3967 smethod_0(string url, string bundleName)
		{
			BundlesManagerClass.GClass3967 gclass = new BundlesManagerClass.GClass3967();
			gclass.method_0(url, bundleName);
			return gclass;
		}

		// Token: 0x060157C7 RID: 88007 RVA: 0x007185D8 File Offset: 0x007167D8
		public void method_0(string url, string bundleName)
		{
			BundlesManagerClass.GClass3967.Struct1271 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.gclass3967_0 = this;
			@struct.url = url;
			@struct.bundleName = bundleName;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<BundlesManagerClass.GClass3967.Struct1271>(ref @struct);
		}
	}

	// Token: 0x02003863 RID: 14435
	public class Class3524 : Operation<AssetBundle>
	{
		// Token: 0x060157C9 RID: 88009 RVA: 0x00718620 File Offset: 0x00716820
		public static BundlesManagerClass.Class3524 smethod_0(BundlesManagerClass manager, string bundleName, bool logErrors)
		{
			BundlesManagerClass.Class3523 @class;
			if (manager.Dictionary_0.TryGetValue(bundleName, out @class))
			{
				@class.Counter++;
				return new BundlesManagerClass.Class3524
				{
					Result = @class.AssetBundle
				};
			}
			BundlesManagerClass.Class3524 class2;
			if (manager.Dictionary_1.TryGetValue(bundleName, out class2))
			{
				return class2;
			}
			class2 = new BundlesManagerClass.Class3524();
			manager.Dictionary_1.Add(bundleName, class2);
			class2.method_0(manager, bundleName, logErrors);
			return class2;
		}

		// Token: 0x060157CA RID: 88010 RVA: 0x0071868C File Offset: 0x0071688C
		public void method_0(BundlesManagerClass manager, string bundleName, bool logErrors)
		{
			BundlesManagerClass.Class3524.Struct1272 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.class3524_0 = this;
			@struct.manager = manager;
			@struct.bundleName = bundleName;
			@struct.logErrors = logErrors;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<BundlesManagerClass.Class3524.Struct1272>(ref @struct);
		}

		// Token: 0x02003AF7 RID: 15095
		[CompilerGenerated]
		public class Class3525
		{
			// Token: 0x06016237 RID: 90679 RVA: 0x00269F97 File Offset: 0x00268197
			public IOperation<AssetBundle> method_0(string dependency)
			{
				return this.manager.LoadBundleAsync(dependency, true);
			}

			// Token: 0x04012D3E RID: 77118
			public BundlesManagerClass manager;
		}
	}
}
