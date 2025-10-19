using System;

// Token: 0x02002017 RID: 8215
public class GClass3931
{
	// Token: 0x0600FEF3 RID: 65267 RVA: 0x00609684 File Offset: 0x00607884
	public static string GetIconNameFromPath(string path)
	{
		int num = path.LastIndexOf('/') + 1;
		int num2 = path.LastIndexOf('.');
		return path.Substring(num, num2 - num);
	}
}
