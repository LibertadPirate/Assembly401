using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020020DA RID: 8410
public abstract class Class3513
{
	// Token: 0x06010710 RID: 67344 RVA: 0x0062C988 File Offset: 0x0062AB88
	public static string FixAssetName(this AssetBundle bundle, string assetName)
	{
		Class3513.Class3514 @class = new Class3513.Class3514();
		@class.assetName = assetName;
		@class.assetName = @class.assetName.ToLower();
		string[] allAssetNames = bundle.GetAllAssetNames();
		string text = allAssetNames.FirstOrDefault(new Func<string, bool>(@class.method_0));
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(@class.assetName);
		if (!string.IsNullOrEmpty(fileNameWithoutExtension))
		{
			foreach (string text2 in allAssetNames)
			{
				string text3 = Path.GetFileNameWithoutExtension(text2).ToLower();
				if (!string.IsNullOrEmpty(text3) && text3.EndsWith(fileNameWithoutExtension))
				{
					return text2;
				}
			}
		}
		Debug.LogError("Can't fix assetName:" + @class.assetName);
		return @class.assetName;
	}

	// Token: 0x02003852 RID: 14418
	[CompilerGenerated]
	public class Class3514
	{
		// Token: 0x06015785 RID: 87941 RVA: 0x00261AB9 File Offset: 0x0025FCB9
		public bool method_0(string name)
		{
			return name.EndsWith(this.assetName);
		}

		// Token: 0x04012399 RID: 74649
		public string assetName;
	}
}
