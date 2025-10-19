using System;
using System.Runtime.CompilerServices;
using Comfort.Common;

// Token: 0x020020DF RID: 8415
public class GClass3963 : Operation<GClass3960>
{
	// Token: 0x06010729 RID: 67369 RVA: 0x0062CE74 File Offset: 0x0062B074
	public static Operation<GClass3960> Run(GStruct453 settings)
	{
		if (string.IsNullOrEmpty(settings.UpdateUrl))
		{
			return GClass3964.Run(settings.DownloadingUrl, settings.ManifestBundleName, settings.ManifestAssetName);
		}
		GClass3963 gclass = new GClass3963();
		gclass.method_0(settings.DownloadingUrl, settings.ManifestBundleName, settings.ManifestAssetName, settings.UpdateUrl);
		return gclass;
	}

	// Token: 0x0601072A RID: 67370 RVA: 0x0062CECC File Offset: 0x0062B0CC
	public void method_0(string downloadingUrl, string bundleName, string assetName, string updateUrl)
	{
		GClass3963.Struct1268 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.gclass3963_0 = this;
		@struct.downloadingUrl = downloadingUrl;
		@struct.bundleName = bundleName;
		@struct.assetName = assetName;
		@struct.updateUrl = updateUrl;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<GClass3963.Struct1268>(ref @struct);
	}
}
