using System;
using System.IO;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

// Token: 0x020020E1 RID: 8417
public class GClass3965 : Operation
{
	// Token: 0x0601072F RID: 67375 RVA: 0x0022B27C File Offset: 0x0022947C
	public static Operation smethod_0(GClass3960 primaryManifest, string primaryPath, GClass3960 updateManifest, string updatePath)
	{
		GClass3965 gclass = new GClass3965();
		gclass.method_0(primaryManifest, primaryPath, updateManifest, updatePath);
		return gclass;
	}

	// Token: 0x06010730 RID: 67376 RVA: 0x0062CF74 File Offset: 0x0062B174
	public void method_0(GClass3960 primaryManifest, string primaryPath, GClass3960 updateManifest, string updatePath)
	{
		GClass3965.Struct1270 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.gclass3965_0 = this;
		@struct.primaryManifest = primaryManifest;
		@struct.primaryPath = primaryPath;
		@struct.updateManifest = updateManifest;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<GClass3965.Struct1270>(ref @struct);
	}

	// Token: 0x06010731 RID: 67377 RVA: 0x0062CFC4 File Offset: 0x0062B1C4
	public void method_1(string name, string primaryPath, byte[] bytes)
	{
		using (FileStream fileStream = File.Open(primaryPath + name, FileMode.Create))
		{
			fileStream.Write(bytes, 0, bytes.Length);
			fileStream.Flush();
			fileStream.Close();
		}
	}

	// Token: 0x0200385E RID: 14430
	[CompilerGenerated]
	[Serializable]
	public class Class3521
	{
		// Token: 0x060157BE RID: 87998 RVA: 0x00261D2C File Offset: 0x0025FF2C
		public string method_0(string x)
		{
			return x;
		}

		// Token: 0x060157BF RID: 87999 RVA: 0x00261D2F File Offset: 0x0025FF2F
		public string method_1(string x)
		{
			return x;
		}

		// Token: 0x040123BA RID: 74682
		public static readonly GClass3965.Class3521 class3521_0 = new GClass3965.Class3521();

		// Token: 0x040123BB RID: 74683
		public static Func<string, string> func_0;

		// Token: 0x040123BC RID: 74684
		public static Func<string, string> func_1;
	}

	// Token: 0x0200385F RID: 14431
	[CompilerGenerated]
	public class Class3522
	{
		// Token: 0x060157C1 RID: 88001 RVA: 0x00261D3A File Offset: 0x0025FF3A
		public Hash128 method_0(string x)
		{
			return this.primaryManifest.Manifest.GetAssetBundleHash(x);
		}

		// Token: 0x060157C2 RID: 88002 RVA: 0x00261D4D File Offset: 0x0025FF4D
		public Hash128 method_1(string x)
		{
			return this.updateManifest.Manifest.GetAssetBundleHash(x);
		}

		// Token: 0x040123BD RID: 74685
		public GClass3960 primaryManifest;

		// Token: 0x040123BE RID: 74686
		public GClass3960 updateManifest;
	}
}
