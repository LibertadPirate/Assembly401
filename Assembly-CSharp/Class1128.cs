using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000FA0 RID: 4000
public abstract class Class1128
{
	// Token: 0x06007CC6 RID: 31942 RVA: 0x0046C474 File Offset: 0x0046A674
	public static string[] smethod_0(this IEnumerable<string> urls, string url)
	{
		Class1128.Class1130 @class = new Class1128.Class1130();
		@class.url = url;
		return urls.Select(new Func<string, string>(@class.method_0)).ToArray<string>();
	}

	// Token: 0x06007CC7 RID: 31943 RVA: 0x0046C4A8 File Offset: 0x0046A6A8
	public static string smethod_1(this string url)
	{
		while (!string.IsNullOrEmpty(url))
		{
			char c = url[url.Length - 1];
			if (c != '/' && c != '\\')
			{
				break;
			}
			url = url.Substring(0, url.Length - 1);
		}
		return url;
	}

	// Token: 0x06007CC8 RID: 31944 RVA: 0x0046C4F0 File Offset: 0x0046A6F0
	public static string[] smethod_2(string backendUrl, string[] alternativeUrls)
	{
		string[] array = new string[]
		{
			backendUrl.smethod_1()
		};
		if (alternativeUrls == null)
		{
			return array;
		}
		alternativeUrls = alternativeUrls.Where(new Func<string, bool>(Class1128.Class1129.class1129_0.method_0)).Select(new Func<string, string>(Class1128.Class1129.class1129_0.method_1)).ToArray<string>();
		array = array.Concat(alternativeUrls).ToArray<string>();
		return Class1128.smethod_3(array, 3);
	}

	// Token: 0x06007CC9 RID: 31945 RVA: 0x0046C578 File Offset: 0x0046A778
	public static string[] smethod_3(string[] urls, int count = 3)
	{
		if (urls.Length <= 1)
		{
			return urls;
		}
		for (int i = 0; i < count; i++)
		{
			int num = UnityEngine.Random.Range(0, urls.Length);
			int num2 = UnityEngine.Random.Range(0, urls.Length);
			string text = urls[num];
			urls[num] = urls[num2];
			urls[num2] = text;
		}
		return urls;
	}

	// Token: 0x02002917 RID: 10519
	[CompilerGenerated]
	[Serializable]
	public class Class1129
	{
		// Token: 0x060121D3 RID: 74195 RVA: 0x0023CF7D File Offset: 0x0023B17D
		public bool method_0(string url)
		{
			return !string.IsNullOrWhiteSpace(url);
		}

		// Token: 0x060121D4 RID: 74196 RVA: 0x0023CF88 File Offset: 0x0023B188
		public string method_1(string url)
		{
			return url.smethod_1();
		}

		// Token: 0x0400EBF7 RID: 60407
		public static readonly Class1128.Class1129 class1129_0 = new Class1128.Class1129();

		// Token: 0x0400EBF8 RID: 60408
		public static Func<string, bool> func_0;

		// Token: 0x0400EBF9 RID: 60409
		public static Func<string, string> func_1;
	}

	// Token: 0x02002918 RID: 10520
	[CompilerGenerated]
	public class Class1130
	{
		// Token: 0x060121D6 RID: 74198 RVA: 0x0023CF98 File Offset: 0x0023B198
		public string method_0(string u)
		{
			return u + this.url;
		}

		// Token: 0x0400EBFA RID: 60410
		public string url;
	}
}
