using System;
using System.Collections.Generic;

// Token: 0x02001B44 RID: 6980
public abstract class GClass3535<T> : GInterface447 where T : GInterface448<T>, IEnumerable<!0>
{
	// Token: 0x17002434 RID: 9268
	// (get) Token: 0x0600D3C5 RID: 54213
	public abstract T RootNode { get; }

	// Token: 0x0600D3C6 RID: 54214 RVA: 0x0056F12C File Offset: 0x0056D32C
	public bool IsChildOf(string testId, string parentId)
	{
		T t;
		if (!this.AllNodes.TryGetValue(testId, out t))
		{
			t = GClass3535<T>.smethod_0(this.RootNode, testId);
		}
		if (t != null && !t.Equals(null))
		{
			foreach (T t2 in GClass3535<T>.smethod_1(t))
			{
				if (t2.Id == parentId)
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x0600D3C7 RID: 54215
	public abstract bool IsCategory(string testId);

	// Token: 0x17002435 RID: 9269
	// (get) Token: 0x0600D3C8 RID: 54216
	public abstract Dictionary<string, T> AllNodes { get; }

	// Token: 0x0600D3C9 RID: 54217 RVA: 0x0056F1C8 File Offset: 0x0056D3C8
	public static T smethod_0(T parentNode, string childId)
	{
		T result;
		if (parentNode.TryGetChildById(childId, out result))
		{
			return result;
		}
		foreach (!0 parentNode2 in parentNode)
		{
			T t = GClass3535<T>.smethod_0(parentNode2, childId);
			if (t != null)
			{
				return t;
			}
		}
		return default(T);
	}

	// Token: 0x0600D3CA RID: 54218 RVA: 0x00204229 File Offset: 0x00202429
	public static IEnumerable<T> smethod_1(T node)
	{
		GClass3535<T>.Class2516 @class = new GClass3535<T>.Class2516(-2);
		@class.gparam_2 = node;
		return @class;
	}

	// Token: 0x0600D3CB RID: 54219 RVA: 0x00204239 File Offset: 0x00202439
	public GClass3535()
	{
	}
}
