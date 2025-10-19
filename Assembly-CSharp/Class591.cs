using System;
using UnityEngine;

// Token: 0x02000832 RID: 2098
public class Class591
{
	// Token: 0x0600443A RID: 17466 RVA: 0x0037BE30 File Offset: 0x0037A030
	public static string GetComponentPath(Component component)
	{
		string str = " .. " + component.name;
		return Class591.GetGameObjectPath(component.gameObject) + str;
	}

	// Token: 0x0600443B RID: 17467 RVA: 0x0037BE64 File Offset: 0x0037A064
	public static string GetGameObjectPath(GameObject gameObject)
	{
		string text = "";
		Transform transform = gameObject.transform;
		while (transform != null)
		{
			text = transform.gameObject.name + "." + text;
			transform = transform.parent;
		}
		return text;
	}
}
