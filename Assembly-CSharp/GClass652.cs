using System;
using JetBrains.Annotations;
using Newtonsoft.Json.Linq;

// Token: 0x02000538 RID: 1336
public abstract class GClass652
{
	// Token: 0x06002BBD RID: 11197 RVA: 0x00193A9A File Offset: 0x00191C9A
	public static bool IsNull([CanBeNull] this GClass846 unparsedData)
	{
		return unparsedData == null || unparsedData.JToken == null || unparsedData.JToken.Type == JTokenType.Null;
	}

	// Token: 0x06002BBE RID: 11198 RVA: 0x00193AB8 File Offset: 0x00191CB8
	public static bool IsNotNull([CanBeNull] this GClass846 unparsedData)
	{
		return !unparsedData.IsNull();
	}
}
