using System;
using System.Collections.Generic;
using EFT;

// Token: 0x02000F9C RID: 3996
public abstract class GClass1810
{
	// Token: 0x06007CB4 RID: 31924 RVA: 0x0046C26C File Offset: 0x0046A46C
	static GClass1810()
	{
		foreach (string text in Enum.GetNames(typeof(EBackendErrorCode)))
		{
			EBackendErrorCode code;
			if (text.ToLower().StartsWith("http") && Enum.TryParse<EBackendErrorCode>(text, out code))
			{
				GClass1810.HashSet_0.Add(code.GetIntCode());
			}
		}
	}

	// Token: 0x06007CB5 RID: 31925 RVA: 0x001CB44A File Offset: 0x001C964A
	public static void RemoveCodeFromImportantErrorsList(EBackendErrorCode code)
	{
		GClass1810.HashSet_0.Remove((int)code);
	}

	// Token: 0x06007CB6 RID: 31926 RVA: 0x001CB458 File Offset: 0x001C9658
	public static void AddCodeToImportantErrorsList(EBackendErrorCode code)
	{
		GClass1810.HashSet_0.Add((int)code);
	}

	// Token: 0x06007CB7 RID: 31927 RVA: 0x001CB466 File Offset: 0x001C9666
	public static bool IsHTTPError(int errorCode)
	{
		return GClass1810.HashSet_0.Contains(errorCode);
	}

	// Token: 0x06007CB8 RID: 31928 RVA: 0x001CB473 File Offset: 0x001C9673
	public static bool IsUnknownError(int errorCode)
	{
		return GClass1810.IsHTTPError(errorCode) || EBackendErrorCode.UnknownNginxError.EqualsToInt(errorCode);
	}

	// Token: 0x06007CB9 RID: 31929 RVA: 0x001CB48A File Offset: 0x001C968A
	public static int GetIntCode(this EBackendErrorCode code)
	{
		return (int)code;
	}

	// Token: 0x06007CBA RID: 31930 RVA: 0x001CB48D File Offset: 0x001C968D
	public static bool EqualsToInt(this EBackendErrorCode code, int errorCode)
	{
		return errorCode == code.GetIntCode();
	}

	// Token: 0x06007CBB RID: 31931 RVA: 0x0046C2D4 File Offset: 0x0046A4D4
	public static int GetIntCode(string errorCode)
	{
		EBackendErrorCode code;
		if (Enum.TryParse<EBackendErrorCode>(errorCode, out code))
		{
			return code.GetIntCode();
		}
		int result;
		if (int.TryParse(errorCode, out result))
		{
			return result;
		}
		return EBackendErrorCode.UnknownError.GetIntCode();
	}

	// Token: 0x06007CBC RID: 31932 RVA: 0x001CB498 File Offset: 0x001C9698
	public static bool TryParse(string errorCode, out EBackendErrorCode error)
	{
		if (Enum.TryParse<EBackendErrorCode>(errorCode, out error) && Enum.IsDefined(typeof(EBackendErrorCode), error))
		{
			return true;
		}
		error = EBackendErrorCode.UnknownError;
		return false;
	}

	// Token: 0x04006A4B RID: 27211
	[NonSerialized]
	public const string String_0 = "http";

	// Token: 0x04006A4C RID: 27212
	[NonSerialized]
	public static HashSet<int> HashSet_0 = new HashSet<int>();
}
