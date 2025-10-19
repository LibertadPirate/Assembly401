using System;
using System.Reflection;
using UnityEngine;

// Token: 0x020021DC RID: 8668
public abstract class GClass4078
{
	// Token: 0x17002C96 RID: 11414
	// (get) Token: 0x06010C93 RID: 68755 RVA: 0x0022E832 File Offset: 0x0022CA32
	public static Type Type
	{
		get
		{
			if (!(GClass4078.Type_0 == null))
			{
				return GClass4078.Type_0;
			}
			return GClass4078.Type_0 = Type.GetType("UnityEditor.Sprites.SpriteUtility, UnityEditor");
		}
	}

	// Token: 0x06010C94 RID: 68756 RVA: 0x006401F4 File Offset: 0x0063E3F4
	public static void GenerateOutline(Texture2D texture, Rect rect, float detail, byte alphaTolerance, bool holeDetection, out Vector2[][] paths)
	{
		Vector2[][] array = new Vector2[0][];
		object[] array2 = new object[]
		{
			texture,
			rect,
			detail,
			alphaTolerance,
			holeDetection,
			array
		};
		GClass4078.Type.GetMethod("GenerateOutline", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, array2);
		paths = (Vector2[][])array2[5];
	}

	// Token: 0x0400CE82 RID: 52866
	[NonSerialized]
	public static Type Type_0;
}
