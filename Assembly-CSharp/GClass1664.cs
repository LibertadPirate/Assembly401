using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChartAndGraph;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000EDC RID: 3804
public class GClass1664
{
	// Token: 0x0600757D RID: 30077 RVA: 0x001C6A76 File Offset: 0x001C4C76
	public static float smethod_0(float from, float to, float factor)
	{
		return from * (1f - factor) + to * factor;
	}

	// Token: 0x0600757E RID: 30078 RVA: 0x001C6A85 File Offset: 0x001C4C85
	public static GameObject smethod_1()
	{
		GameObject gameObject = new GameObject("item", new Type[]
		{
			typeof(RectTransform)
		});
		gameObject.AddComponent<ChartItem>();
		return gameObject;
	}

	// Token: 0x0600757F RID: 30079 RVA: 0x001C6AAB File Offset: 0x001C4CAB
	public static GameObject smethod_2()
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<ChartItem>();
		return gameObject;
	}

	// Token: 0x06007580 RID: 30080 RVA: 0x001C6AB9 File Offset: 0x001C4CB9
	public static void smethod_3(GameObject obj, bool hideMode)
	{
	}

	// Token: 0x06007581 RID: 30081 RVA: 0x001C6ABB File Offset: 0x001C4CBB
	public static float smethod_4(AnyChart parent, ChartOrientation orientation)
	{
		if (orientation != ChartOrientation.Vertical)
		{
			return ((IInternalUse)parent).InternalTotalHeight;
		}
		return ((IInternalUse)parent).InternalTotalWidth;
	}

	// Token: 0x06007582 RID: 30082 RVA: 0x00456C0C File Offset: 0x00454E0C
	public static float smethod_5(AnyChart parent, ChartOrientation orientation, ChartDivisionInfo info)
	{
		float result = ((IInternalUse)parent).InternalTotalDepth;
		if (!info.MarkDepth.Automatic)
		{
			result = info.MarkDepth.Value;
		}
		return result;
	}

	// Token: 0x06007583 RID: 30083 RVA: 0x00456C3C File Offset: 0x00454E3C
	public static float smethod_6(AnyChart parent, ChartOrientation orientation, ChartDivisionInfo info)
	{
		float result = (orientation == ChartOrientation.Vertical) ? ((IInternalUse)parent).InternalTotalWidth : ((IInternalUse)parent).InternalTotalHeight;
		if (!info.MarkLength.Automatic)
		{
			result = info.MarkLength.Value;
		}
		return result;
	}

	// Token: 0x06007584 RID: 30084 RVA: 0x001C6ACE File Offset: 0x001C4CCE
	public static Vector2 smethod_7(Vector2 v)
	{
		return new Vector2(v.y, -v.x);
	}

	// Token: 0x06007585 RID: 30085 RVA: 0x00456C78 File Offset: 0x00454E78
	public static bool smethod_8(Vector2 a1, Vector2 a2, Vector2 b1, Vector2 b2, out Vector2 intersection)
	{
		intersection = default(Vector2);
		Vector2 vector = a2 - a1;
		Vector2 v = b2 - b1;
		float num = Vector2.Dot(vector, GClass1664.smethod_7(v));
		if (num == 0f)
		{
			return false;
		}
		Vector2 lhs = b1 - a1;
		float num2 = Vector2.Dot(lhs, GClass1664.smethod_7(v)) / num;
		if (num2 < 0f || num2 > 1f)
		{
			return false;
		}
		float num3 = Vector2.Dot(lhs, GClass1664.smethod_7(vector)) / num;
		if (num3 >= 0f && num3 <= 1f)
		{
			intersection = a1 + num2 * vector;
			return true;
		}
		return false;
	}

	// Token: 0x06007586 RID: 30086 RVA: 0x00456D1C File Offset: 0x00454F1C
	public static Vector2 smethod_9(float angleDeg, float radius)
	{
		float x = radius * Mathf.Cos(angleDeg);
		float y = radius * Mathf.Sin(angleDeg);
		return new Vector2(x, y);
	}

	// Token: 0x06007587 RID: 30087 RVA: 0x00456D40 File Offset: 0x00454F40
	public static Vector2 smethod_10(float angleDeg, float radius)
	{
		angleDeg *= 0.017453292f;
		float x = radius * Mathf.Cos(angleDeg);
		float y = radius * Mathf.Sin(angleDeg);
		return new Vector2(x, y);
	}

	// Token: 0x06007588 RID: 30088 RVA: 0x00456D70 File Offset: 0x00454F70
	public static Rect smethod_11(Rect r)
	{
		float x = r.x;
		float y = r.y;
		float num = r.width;
		float num2 = r.height;
		if (num < 0f)
		{
			x = r.x + num;
			num = -num;
		}
		if (num2 < 0f)
		{
			y = r.y + num2;
			num2 = -num2;
		}
		return new Rect(x, y, num, num2);
	}

	// Token: 0x1700108B RID: 4235
	// (get) Token: 0x06007589 RID: 30089 RVA: 0x001C6AE2 File Offset: 0x001C4CE2
	public static Material Material_0
	{
		get
		{
			if (GClass1664.Material_0_1 == null)
			{
				GClass1664.Material_0_1 = new Material(GClass872.Find("Standard"));
				GClass1664.Material_0_1.color = Color.blue;
			}
			return GClass1664.Material_0_1;
		}
	}

	// Token: 0x0600758A RID: 30090 RVA: 0x00456DD0 File Offset: 0x00454FD0
	public static bool smethod_12(Renderer renderer, Material material, Material defualt)
	{
		Material material2 = material;
		if (material2 == null)
		{
			material2 = defualt;
			if (material2 == null)
			{
				material2 = GClass1664.Material_0;
			}
		}
		renderer.sharedMaterial = material2;
		return material != null;
	}

	// Token: 0x0600758B RID: 30091 RVA: 0x001C6B19 File Offset: 0x001C4D19
	public static void smethod_13(Mesh newMesh, ref Mesh cleanMesh)
	{
		if (cleanMesh == newMesh)
		{
			return;
		}
		if (cleanMesh != null)
		{
			GClass1664.SafeDestroy(cleanMesh);
		}
		cleanMesh = newMesh;
	}

	// Token: 0x1700108C RID: 4236
	// (get) Token: 0x0600758C RID: 30092 RVA: 0x001C6B3A File Offset: 0x001C4D3A
	public static bool Boolean_0
	{
		get
		{
			return !Application.isPlaying && Application.isEditor;
		}
	}

	// Token: 0x0600758D RID: 30093 RVA: 0x001C6B4A File Offset: 0x001C4D4A
	public static void SafeDestroy(UnityEngine.Object obj)
	{
		if (obj == null)
		{
			return;
		}
		if (Application.isEditor && !Application.isPlaying)
		{
			UnityEngine.Object.DestroyImmediate(obj);
			return;
		}
		UnityEngine.Object.Destroy(obj);
	}

	// Token: 0x0600758E RID: 30094 RVA: 0x001C6B71 File Offset: 0x001C4D71
	public static UIVertex smethod_14(Vector3 pos, Vector2 uv)
	{
		return GClass1664.smethod_15(pos, uv, pos.z);
	}

	// Token: 0x0600758F RID: 30095 RVA: 0x00456E08 File Offset: 0x00455008
	public static UIVertex smethod_15(Vector3 pos, Vector2 uv, float z)
	{
		UIVertex result = default(UIVertex);
		result.color = Color.white;
		result.uv0 = uv;
		pos.z = z;
		result.position = pos;
		return result;
	}

	// Token: 0x06007590 RID: 30096 RVA: 0x001C6B80 File Offset: 0x001C4D80
	public static float smethod_16(MaterialTiling tiling)
	{
		if (!tiling.EnableTiling)
		{
			return -1f;
		}
		return tiling.TileFactor;
	}

	// Token: 0x06007591 RID: 30097 RVA: 0x00456E4C File Offset: 0x0045504C
	public static void smethod_17(ItemLabelsBase labels, BillboardText text)
	{
		float num = Mathf.Clamp(labels.FontSharpness, 1f, 3f);
		text.Scale = 1f / num;
		text.UIText.fontSize = (int)((float)labels.FontSize * num);
		text.UIText.transform.localScale = new Vector3(text.Scale, text.Scale);
	}

	// Token: 0x06007592 RID: 30098 RVA: 0x00456EB4 File Offset: 0x004550B4
	public static T smethod_18<T>(GameObject obj) where T : Component
	{
		T t = obj.GetComponent<T>();
		if (t == null)
		{
			t = obj.AddComponent<T>();
		}
		return t;
	}

	// Token: 0x06007593 RID: 30099 RVA: 0x00456EE0 File Offset: 0x004550E0
	public static float smethod_19(Vector2 a, Vector2 b, Vector2 c)
	{
		Vector2 lhs = b - a;
		Vector2 rhs = c - b;
		return Vector2.Dot(lhs, rhs);
	}

	// Token: 0x06007594 RID: 30100 RVA: 0x00456F04 File Offset: 0x00455104
	public static float smethod_20(Vector2 a, Vector2 b, Vector2 c)
	{
		Vector2 vector = b - a;
		Vector2 vector2 = c - a;
		return vector.x * vector2.y - vector.y * vector2.x;
	}

	// Token: 0x06007595 RID: 30101 RVA: 0x00456F3C File Offset: 0x0045513C
	public static float smethod_21(Vector2 a, Vector2 b, Vector2 point)
	{
		if (GClass1664.smethod_19(a, b, point) > 0f)
		{
			return (b - point).sqrMagnitude;
		}
		if (GClass1664.smethod_19(b, a, point) > 0f)
		{
			return (a - point).sqrMagnitude;
		}
		float num = GClass1664.smethod_20(a, b, point);
		return num * num / (a - b).sqrMagnitude;
	}

	// Token: 0x06007596 RID: 30102 RVA: 0x00456FA4 File Offset: 0x004551A4
	public static BillboardText smethod_22(BillboardText billboardText, Transform parentTransform, string text, float x, float y, float z, float angle, Transform relativeFrom, bool hideHirarechy)
	{
		GameObject gameObject = billboardText.UIText.gameObject;
		GameObject gameObject2 = billboardText.gameObject;
		GClass1664.smethod_3(gameObject2, hideHirarechy);
		TextDirection component = gameObject.GetComponent<TextDirection>();
		Text text2 = billboardText.UIText;
		if (component != null)
		{
			text2 = component.Text;
			if (relativeFrom != null)
			{
				component.SetRelativeTo(relativeFrom, gameObject2.transform);
			}
			else
			{
				component.SetDirection(angle);
			}
		}
		text2.text = text;
		gameObject2.transform.localPosition = new Vector3(x, y, z);
		return billboardText;
	}

	// Token: 0x06007597 RID: 30103 RVA: 0x00457028 File Offset: 0x00455228
	public static BillboardText smethod_23([CanBeNull] BillboardText item, Text prefab, Transform parentTransform, string text, float x, float y, float z, float angle, Transform relativeFrom, bool hideHirarechy, int fontSize, float sharpness)
	{
		if (item != null)
		{
			return GClass1664.smethod_22(item, parentTransform, text, x, y, z, angle, relativeFrom, hideHirarechy);
		}
		if (prefab == null || prefab.gameObject == null)
		{
			prefab = (GClass861.Load("Chart And Graph/DefaultText") as GameObject).GetComponent<Text>();
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab.gameObject);
		GameObject gameObject2 = new GameObject();
		GClass1664.smethod_3(gameObject2, hideHirarechy);
		if (parentTransform != null)
		{
			gameObject2.transform.SetParent(parentTransform, false);
			gameObject.transform.SetParent(parentTransform, false);
		}
		BillboardText billboardText = gameObject2.AddComponent<BillboardText>();
		gameObject2.AddComponent<ChartItem>();
		TextDirection component = gameObject.GetComponent<TextDirection>();
		Text text2 = gameObject.GetComponent<Text>();
		if (component != null)
		{
			text2 = component.Text;
			if (relativeFrom != null)
			{
				component.SetRelativeTo(relativeFrom, gameObject2.transform);
			}
			else
			{
				component.SetDirection(angle);
			}
		}
		if (!(billboardText == null) && !(text2 == null))
		{
			sharpness = Mathf.Clamp(sharpness, 1f, 3f);
			text2.fontSize = (int)((float)fontSize * sharpness);
			text2.horizontalOverflow = HorizontalWrapMode.Overflow;
			text2.verticalOverflow = VerticalWrapMode.Overflow;
			text2.resizeTextForBestFit = false;
			billboardText.Scale = 1f / sharpness;
			text2.text = text;
			billboardText.UIText = text2;
			billboardText.textDirection_0 = component;
			if (component != null)
			{
				billboardText.RectTransformOverride = component.GetComponent<RectTransform>();
			}
			else
			{
				billboardText.RectTransformOverride = null;
			}
			gameObject2.transform.localPosition = new Vector3(x, y, z);
			return billboardText;
		}
		GClass1664.SafeDestroy(gameObject);
		GClass1664.SafeDestroy(gameObject2);
		return null;
	}

	// Token: 0x1700108D RID: 4237
	// (get) Token: 0x06007598 RID: 30104 RVA: 0x001C6B96 File Offset: 0x001C4D96
	// (set) Token: 0x06007599 RID: 30105 RVA: 0x001C6B9D File Offset: 0x001C4D9D
	public static IEqualityComparer<int> DefaultIntComparer { get; set; } = new GClass1664.Class1071();

	// Token: 0x040064C6 RID: 25798
	[NonSerialized]
	public static Material Material_0_1;

	// Token: 0x040064C7 RID: 25799
	[CompilerGenerated]
	[NonSerialized]
	public static IEqualityComparer<int> IequalityComparer_0;

	// Token: 0x02002873 RID: 10355
	public class Class1071 : IEqualityComparer<int>
	{
		// Token: 0x06012039 RID: 73785 RVA: 0x0023BC79 File Offset: 0x00239E79
		public bool Equals(int x, int y)
		{
			return x == y;
		}

		// Token: 0x0601203A RID: 73786 RVA: 0x0023BC7F File Offset: 0x00239E7F
		public int GetHashCode(int obj)
		{
			return obj.GetHashCode();
		}
	}
}
