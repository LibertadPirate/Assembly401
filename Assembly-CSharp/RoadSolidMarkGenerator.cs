using System;
using UnityEngine;

// Token: 0x020007AF RID: 1967
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class RoadSolidMarkGenerator : MonoBehaviour
{
	// Token: 0x0600419A RID: 16794 RVA: 0x001A3471 File Offset: 0x001A1671
	public void Awake()
	{
		this.float_1 = this.Start;
	}

	// Token: 0x0600419B RID: 16795 RVA: 0x00371670 File Offset: 0x0036F870
	public void OnValidate()
	{
		if (this.Parent != null)
		{
			this.Road = Mathf.Clamp(this.Road, 0, this.Parent.Roads.Length);
		}
		this.LodParts = Math.Max(0, this.LodParts);
		this.float_0 = 1f - this.CullingRate * 0.01f;
		this.Culled = this.float_0.ToString("P0");
		this.bool_0 = !Mathf.Approximately(this.float_1, this.Start);
		this.float_1 = this.Start;
		this.method_0();
	}

	// Token: 0x0600419C RID: 16796 RVA: 0x00371718 File Offset: 0x0036F918
	public void method_0()
	{
		if (this.Parent == null || this.Parent.Roads == null || this.Parent.Roads.Length == 0)
		{
			return;
		}
		this.Parent.OnGenerate -= this.OnValidate;
		if (!this)
		{
			return;
		}
		this.Parent.OnGenerate += this.OnValidate;
		base.transform.position = this.Parent.transform.position + new Vector3(0f, this.RoadOffset, 0f);
		Vector3[] array = RoadSolidMarkGenerator.GeneratePoints(this.Parent.Roads[this.Road].Optimized, this.Start, this.End, this.Shift);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = this.FixOnGround(array[i]);
		}
		if (this.LodParts > 1)
		{
			this.method_1(array, this.LodParts, this.float_0);
			base.GetComponent<Renderer>().enabled = false;
			return;
		}
		base.GetComponent<Renderer>().enabled = true;
		if (this.meshFilter_0 == null)
		{
			this.meshFilter_0 = (base.GetComponent<MeshFilter>() ?? base.gameObject.AddComponent<MeshFilter>());
		}
		float y = this.UvRect.y;
		this.meshFilter_0.sharedMesh = this.method_2(array, RoadSolidMarkGenerator.GetForwards(array), ref y, this.meshFilter_0.sharedMesh);
	}

	// Token: 0x0600419D RID: 16797 RVA: 0x003718A4 File Offset: 0x0036FAA4
	public void method_1(Vector3[] points, int parts, float cullingRate)
	{
		Vector3[] forwards = RoadSolidMarkGenerator.GetForwards(points);
		Vector3[][] array;
		Vector3[][] array2;
		RoadSolidMarkGenerator.smethod_0(points, forwards, parts, out array, out array2);
		MeshRenderer component = base.GetComponent<MeshRenderer>();
		float y = this.UvRect.y;
		for (int i = 0; i < parts; i++)
		{
			Mesh mesh = null;
			string text = "lod[" + i.ToString() + "]";
			Transform transform = base.transform.Find(text);
			if (transform == null)
			{
				GameObject gameObject = new GameObject(text, new Type[]
				{
					typeof(MeshFilter),
					typeof(MeshRenderer),
					typeof(LODGroup)
				});
				gameObject.isStatic = base.gameObject.isStatic;
				transform = gameObject.transform;
				transform.parent = base.transform;
				transform.localPosition = Vector3.zero;
				MeshRenderer component2 = gameObject.GetComponent<MeshRenderer>();
				component2.shadowCastingMode = component.shadowCastingMode;
				component2.receiveShadows = component.receiveShadows;
				component2.sharedMaterials = component.sharedMaterials;
				component2.lightProbeUsage = component.lightProbeUsage;
				component2.reflectionProbeUsage = component.reflectionProbeUsage;
				component2.probeAnchor = component.probeAnchor;
			}
			else
			{
				mesh = transform.GetComponent<MeshFilter>().sharedMesh;
			}
			transform.GetComponent<MeshFilter>().sharedMesh = this.method_2(array[i], array2[i], ref y, mesh);
			transform.GetComponent<LODGroup>().SetLODs(new LOD[]
			{
				new LOD(cullingRate, new Renderer[]
				{
					transform.GetComponent<MeshRenderer>()
				})
			});
		}
	}

	// Token: 0x0600419E RID: 16798 RVA: 0x00371A34 File Offset: 0x0036FC34
	public Vector3 FixOnGround(Vector3 point)
	{
		Vector3 vector = point;
		vector.y += 100f;
		vector += base.transform.position;
		RaycastHit raycastHit;
		if (Physics.Raycast(vector, Vector3.down, out raycastHit, 200f, this.Mask))
		{
			point = raycastHit.point;
			point.y += this.RoadOffset;
			point -= base.transform.position;
		}
		return point;
	}

	// Token: 0x0600419F RID: 16799 RVA: 0x00371AB8 File Offset: 0x0036FCB8
	public Mesh method_2(Vector3[] points, Vector3[] forwards, ref float uvY, Mesh mesh = null)
	{
		int num = points.Length * 2;
		Vector3[] array = new Vector3[num];
		Vector3[] normals = new Vector3[num];
		Vector4[] tangents = new Vector4[num];
		Vector2[] uv = new Vector2[num];
		int[] array2 = new int[(points.Length - 1) * 6];
		Color[] colors = new Color[num];
		Color[] array3 = null;
		if (mesh != null)
		{
			array3 = mesh.colors;
		}
		RoadSolidMarkGenerator.smethod_1(points, forwards, array2, array, normals, tangents, uv, this.UvRect, this.Width, ref uvY, colors, array3, this.bool_0);
		if (mesh == null)
		{
			mesh = new Mesh
			{
				vertices = array,
				normals = normals,
				tangents = tangents,
				triangles = array2,
				uv = uv,
				name = "RoadSolidMarkGenerator GetMesh"
			};
		}
		else
		{
			mesh.Clear();
			mesh.vertices = array;
			mesh.normals = normals;
			mesh.tangents = tangents;
			mesh.triangles = array2;
			mesh.uv = uv;
			if (array3 != null)
			{
				mesh.colors = colors;
			}
		}
		mesh.RecalculateBounds();
		mesh.RecalculateNormals();
		return mesh;
	}

	// Token: 0x060041A0 RID: 16800 RVA: 0x00371BC8 File Offset: 0x0036FDC8
	public static void smethod_0(Vector3[] points, Vector3[] forwards, int parts, out Vector3[][] lodsPoints, out Vector3[][] lodsForwards)
	{
		int num = points.Length;
		float[] array = new float[num];
		lodsPoints = new Vector3[parts][];
		lodsForwards = new Vector3[parts][];
		float num2 = 0f;
		array[0] = 0f;
		for (int i = 1; i < num; i++)
		{
			num2 += Vector3.Distance(points[i - 1], points[i]);
			array[i] = num2;
		}
		float num3 = num2 / (float)parts;
		float num4 = num3;
		int j = 1;
		int num5 = 0;
		int num6 = 0;
		while (j < num)
		{
			if (array[j] >= num4)
			{
				num4 += num3;
				lodsPoints[num5] = new Vector3[j - num6 + 1];
				lodsForwards[num5] = new Vector3[lodsPoints[num5].Length];
				Array.Copy(points, num6, lodsPoints[num5], 0, lodsPoints[num5].Length);
				Array.Copy(forwards, num6, lodsForwards[num5], 0, lodsForwards[num5].Length);
				num6 = j;
				num5++;
				if (num5 == parts - 1)
				{
					lodsPoints[num5] = new Vector3[num - num6];
					lodsForwards[num5] = new Vector3[lodsPoints[num5].Length];
					Array.Copy(points, num6, lodsPoints[num5], 0, lodsPoints[num5].Length);
					Array.Copy(forwards, num6, lodsForwards[num5], 0, lodsForwards[num5].Length);
					return;
				}
			}
			j++;
		}
	}

	// Token: 0x060041A1 RID: 16801 RVA: 0x00371D0C File Offset: 0x0036FF0C
	public static void smethod_1(Vector3[] points, Vector3[] forwards, int[] tris, Vector3[] verts, Vector3[] normals, Vector4[] tangents, Vector2[] uv, Rect uvRect, float width, ref float uvY, Color[] colors, Color[] oldColors, bool copyColorsInReverseOrder)
	{
		width *= 0.5f;
		Vector3 up = Vector3.up;
		float xMin = uvRect.xMin;
		float xMax = uvRect.xMax;
		float height = uvRect.height;
		int i = 0;
		int num = 0;
		while (i < points.Length)
		{
			if (i != 0)
			{
				uvY += Vector3.Distance(points[i], points[i - 1]) * height;
			}
			Vector3 a = points[i];
			Vector3 normalized = RoadSplineGenerator.CrossUp(forwards[i]).normalized;
			Vector3 b = normalized * width;
			Vector4 vector = new Vector4(normalized.x, normalized.y, normalized.z, 1f);
			int num2 = num++;
			int num3 = num++;
			verts[num2] = a - b;
			verts[num3] = a + b;
			normals[num2] = up;
			normals[num3] = up;
			tangents[num2] = vector;
			tangents[num3] = vector;
			uv[num2] = new Vector2(xMin, uvY);
			uv[num3] = new Vector2(xMax, uvY);
			if (oldColors != null && oldColors.Length > num3 && !copyColorsInReverseOrder)
			{
				colors[num2] = oldColors[num2];
				colors[num3] = oldColors[num3];
			}
			i++;
		}
		if (oldColors != null && copyColorsInReverseOrder)
		{
			int num4 = 0;
			while (num4 < oldColors.Length && colors.Length - 1 - num4 >= 0)
			{
				colors[colors.Length - 1 - num4] = oldColors[oldColors.Length - 1 - num4];
				num4++;
			}
		}
		int num5 = points.Length - 1;
		int j = 0;
		int num6 = 0;
		while (j < num5)
		{
			int num7 = j << 1;
			int num8 = num7 + 1;
			int num9 = num7 + 2;
			int num10 = num7 + 3;
			tris[num6++] = num7;
			tris[num6++] = num8;
			tris[num6++] = num10;
			tris[num6++] = num10;
			tris[num6++] = num9;
			tris[num6++] = num7;
			j++;
		}
	}

	// Token: 0x060041A2 RID: 16802 RVA: 0x00371F44 File Offset: 0x00370144
	public static Vector3[] GeneratePoints(Vector3[] positions, float start, float end, float shift)
	{
		int num = positions.Length;
		float[] array = new float[num];
		float num2 = 0f;
		array[0] = 0f;
		for (int i = 1; i < num; i++)
		{
			num2 += Vector3.Distance(positions[i - 1], positions[i]);
			array[i] = num2;
		}
		start *= num2;
		end *= num2;
		int num3 = -1;
		int num4 = -1;
		Vector3 vector = default(Vector3);
		Vector3 vector2 = default(Vector3);
		for (int j = 1; j < num; j++)
		{
			if (array[j] >= start)
			{
				float t = (start - array[j - 1]) / (array[j] - array[j - 1]);
				vector = RoadSolidMarkGenerator.Lerp(positions[j - 1], positions[j], t);
				num3 = j - 1;
				IL_BA:
				for (int k = num3; k < num; k++)
				{
					if (array[k] >= end)
					{
						float t2 = (end - array[k - 1]) / (array[k] - array[k - 1]);
						vector2 = RoadSolidMarkGenerator.Lerp(positions[k - 1], positions[k], t2);
						num4 = k + 1;
						IL_10A:
						num = num4 - num3;
						Vector3[] array2 = new Vector3[num];
						for (int l = 0; l < num; l++)
						{
							array2[l] = positions[l + num3];
						}
						array2[0] = vector;
						array2[num - 1] = vector2;
						Vector3[] array3 = new Vector3[num];
						Vector3[] array4 = new Vector3[num];
						int num5 = num - 1;
						array3[0] = array2[1] - array2[0];
						array3[num5] = array2[num5] - array2[num5 - 1];
						for (int m = 1; m < num5; m++)
						{
							array3[m] = array2[m + 1] - array2[m - 1];
						}
						for (int n = 0; n < num; n++)
						{
							array4[n] = RoadSplineGenerator.CrossUp(array3[n]).normalized;
						}
						for (int num6 = 0; num6 < num; num6++)
						{
							array2[num6] += array4[num6] * shift;
						}
						return array2;
					}
				}
				goto IL_10A;
			}
		}
		goto IL_BA;
	}

	// Token: 0x060041A3 RID: 16803 RVA: 0x00372194 File Offset: 0x00370394
	public static Vector3[] GetForwards(Vector3[] points)
	{
		Vector3[] array = new Vector3[points.Length];
		int num = points.Length - 1;
		array[0] = points[1] - points[0];
		array[num] = points[num] - points[num - 1];
		for (int i = 1; i < num; i++)
		{
			array[i] = points[i + 1] - points[i - 1];
		}
		return array;
	}

	// Token: 0x060041A4 RID: 16804 RVA: 0x00372214 File Offset: 0x00370414
	public static Vector3 Lerp(Vector3 from, Vector3 to, float t)
	{
		return new Vector3(from.x + (to.x - from.x) * t, from.y + (to.y - from.y) * t, from.z + (to.z - from.z) * t);
	}

	// Token: 0x04003528 RID: 13608
	public RoadSplineGenerator Parent;

	// Token: 0x04003529 RID: 13609
	public int Road;

	// Token: 0x0400352A RID: 13610
	public float Shift;

	// Token: 0x0400352B RID: 13611
	public float Width = 0.1f;

	// Token: 0x0400352C RID: 13612
	[Range(0f, 1f)]
	public float Start;

	// Token: 0x0400352D RID: 13613
	[Range(0f, 1f)]
	public float End = 1f;

	// Token: 0x0400352E RID: 13614
	public Rect UvRect = new Rect(0f, 0f, 1f, 1f);

	// Token: 0x0400352F RID: 13615
	public float RoadOffset = 0.01f;

	// Token: 0x04003530 RID: 13616
	public int LodParts;

	// Token: 0x04003531 RID: 13617
	[Range(0f, 100f)]
	public float CullingRate;

	// Token: 0x04003532 RID: 13618
	private MeshFilter meshFilter_0;

	// Token: 0x04003533 RID: 13619
	private float float_0;

	// Token: 0x04003534 RID: 13620
	public string Culled;

	// Token: 0x04003535 RID: 13621
	public LayerMask Mask = -1;

	// Token: 0x04003536 RID: 13622
	private float float_1;

	// Token: 0x04003537 RID: 13623
	private bool bool_0;
}
