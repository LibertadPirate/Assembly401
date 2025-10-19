using System;
using System.Runtime.CompilerServices;
using Comfort.Common;

// Token: 0x020020E0 RID: 8416
public class GClass3964 : Operation<GClass3960>
{
	// Token: 0x0601072C RID: 67372 RVA: 0x0022B264 File Offset: 0x00229464
	public static Operation<GClass3960> Run(string path, string bandleName, string assetName)
	{
		GClass3964 gclass = new GClass3964();
		gclass.method_0(path, bandleName, assetName);
		return gclass;
	}

	// Token: 0x0601072D RID: 67373 RVA: 0x0062CF24 File Offset: 0x0062B124
	public void method_0(string path, string bundleName, string assetName)
	{
		GClass3964.Struct1269 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.gclass3964_0 = this;
		@struct.path = path;
		@struct.bundleName = bundleName;
		@struct.assetName = assetName;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<GClass3964.Struct1269>(ref @struct);
	}
}
