using System;
using System.Text;
using EFT;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001223 RID: 4643
public abstract class Class1481
{
	// Token: 0x060091C7 RID: 37319 RVA: 0x001D9AFB File Offset: 0x001D7CFB
	public static string smethod_0()
	{
		return Convert.ToBase64String(Encoding.UTF8.GetBytes("l.o.g.i.n"));
	}

	// Token: 0x060091C8 RID: 37320 RVA: 0x004B2748 File Offset: 0x004B0948
	public static string smethod_1(Login login)
	{
		string s = login.ToJson(Array.Empty<JsonConverter>());
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(s));
	}

	// Token: 0x060091C9 RID: 37321 RVA: 0x004B2774 File Offset: 0x004B0974
	public static Login smethod_2()
	{
		string @string = PlayerPrefs.GetString(Class1481.smethod_0());
		if (string.IsNullOrEmpty(@string))
		{
			return new Login();
		}
		return Encoding.UTF8.GetString(Convert.FromBase64String(@string)).ParseJsonTo(Array.Empty<JsonConverter>());
	}

	// Token: 0x060091CA RID: 37322 RVA: 0x001D9B11 File Offset: 0x001D7D11
	public static void smethod_3(Login login)
	{
		PlayerPrefs.SetString(Class1481.smethod_0(), Class1481.smethod_1(login));
	}

	// Token: 0x060091CB RID: 37323 RVA: 0x004B27B4 File Offset: 0x004B09B4
	public static void smethod_4(string codedJson)
	{
		try
		{
			byte[] bytes = Convert.FromBase64String(codedJson);
			if (Encoding.UTF8.GetString(bytes).ParseJsonTo(Array.Empty<JsonConverter>()) != null)
			{
				PlayerPrefs.SetString(Class1481.smethod_0(), codedJson);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			Debug.LogError("Invalid codedJson:" + codedJson);
		}
	}

	// Token: 0x060091CC RID: 37324 RVA: 0x001D9B23 File Offset: 0x001D7D23
	public static void smethod_5()
	{
		PlayerPrefs.DeleteKey(Class1481.smethod_0());
	}

	// Token: 0x040079ED RID: 31213
	[NonSerialized]
	public const string String_0 = "l.o.g.i.n";
}
