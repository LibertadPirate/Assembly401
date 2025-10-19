using System;
using UnityEngine;

// Token: 0x02000ABD RID: 2749
public abstract class GClass1158
{
	// Token: 0x060058BC RID: 22716 RVA: 0x001B3656 File Offset: 0x001B1856
	public static Color GetRandomColor()
	{
		return new Color(UnityEngine.Random.Range(0f, 1f), UnityEngine.Random.Range(0f, 1f), UnityEngine.Random.Range(0f, 1f), 0.5f);
	}

	// Token: 0x060058BD RID: 22717 RVA: 0x003E8140 File Offset: 0x003E6340
	public static Texture2D MakeTex(int width, int height, Color col)
	{
		Color[] array = new Color[width * height];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = col;
		}
		Texture2D texture2D = new Texture2D(width, height);
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x060058BE RID: 22718 RVA: 0x003E8180 File Offset: 0x003E6380
	public static GUIStyle CreateStyle(Color backgroundColor, Color textColor, GUIStyle other, TextAnchor alignment = TextAnchor.MiddleCenter, FontStyle fontStyle = FontStyle.Normal, float width = 0f)
	{
		GUIStyle guistyle = new GUIStyle(other)
		{
			fontStyle = fontStyle,
			alignment = alignment,
			normal = 
			{
				textColor = textColor,
				background = GClass1158.MakeTex(2, 3, backgroundColor)
			},
			fontSize = 12,
			fixedHeight = 20f
		};
		if (width > 0f)
		{
			guistyle.fixedWidth = width;
		}
		return guistyle;
	}
}
