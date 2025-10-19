using System;
using UnityEngine;

// Token: 0x02000835 RID: 2101
public abstract class GClass941
{
	// Token: 0x0600444F RID: 17487 RVA: 0x0037C320 File Offset: 0x0037A520
	public static string GetFullPath(this Component component)
	{
		if (component == null)
		{
			return null;
		}
		string text = string.Format(" ({0})", component.gameObject.GetInstanceID());
		Transform transform = component.transform;
		while (transform != null)
		{
			text = transform.gameObject.name + "." + text;
			transform = transform.parent;
		}
		return text;
	}
}
