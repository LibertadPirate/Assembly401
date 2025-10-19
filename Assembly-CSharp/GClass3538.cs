using System;
using System.Collections.Generic;

// Token: 0x02001B51 RID: 6993
public abstract class GClass3538
{
	// Token: 0x0600D42A RID: 54314 RVA: 0x00570A18 File Offset: 0x0056EC18
	public static string[] GetCategory(this EntityNodeClass node, string str = "")
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(str))
		{
			list.Add(str);
		}
		if (node.Parent != null)
		{
			list.InsertRange(0, node.Parent.GetCategory(node.Parent.Data.Name));
		}
		return list.ToArray();
	}
}
