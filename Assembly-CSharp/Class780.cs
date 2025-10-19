using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A5C RID: 2652
public abstract class Class780
{
	// Token: 0x06005567 RID: 21863 RVA: 0x001B126C File Offset: 0x001AF46C
	public static GUIStyle CreateListenerPlayerStyle()
	{
		return GClass1158.CreateStyle(Color.gray, Color.green, GUI.skin.box, TextAnchor.MiddleCenter, FontStyle.Bold, 0f);
	}

	// Token: 0x06005568 RID: 21864 RVA: 0x001B128E File Offset: 0x001AF48E
	public static GUIStyle CreateFastSourcesStyle(Color backgroundColor)
	{
		return GClass1158.CreateStyle(backgroundColor, Color.white, GUI.skin.box, TextAnchor.MiddleLeft, FontStyle.Bold, 0f);
	}

	// Token: 0x06005569 RID: 21865 RVA: 0x001B12AC File Offset: 0x001AF4AC
	public static GUIStyle CreatePropagationToggleStyle()
	{
		return GClass1158.CreateStyle(Color.gray, Color.white, GUI.skin.toggle, TextAnchor.MiddleLeft, FontStyle.Normal, 0f);
	}

	// Token: 0x0600556A RID: 21866 RVA: 0x003DC8D4 File Offset: 0x003DAAD4
	public static List<GUIStyle> CreateRandomSourceStyles(int count)
	{
		List<GUIStyle> list = new List<GUIStyle>(count);
		GUIStyle box = GUI.skin.box;
		for (int i = 0; i < count; i++)
		{
			GUIStyle item = GClass1158.CreateStyle(GClass1158.GetRandomColor(), Color.white, box, TextAnchor.MiddleLeft, FontStyle.Bold, 0f);
			list.Add(item);
		}
		return list;
	}
}
