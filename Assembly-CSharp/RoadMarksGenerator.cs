using System;
using UnityEngine;

// Token: 0x020007AD RID: 1965
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class RoadMarksGenerator : MonoBehaviour
{
	// Token: 0x06004186 RID: 16774 RVA: 0x001A342C File Offset: 0x001A162C
	public void Awake()
	{
		this.float_1 = this.Start;
	}

	// Token: 0x06004187 RID: 16775 RVA: 0x003705E8 File Offset: 0x0036E7E8
	public void OnValidate()
	{
		if (this.Parent != null)
		{
			this.Road = Mathf.Clamp(this.Road, 0, this.Parent.Roads.Length);
		}
		this.LodParts = Math.Max(0, this.LodParts);
		this.float_0 = 1f - this.CullingRate * 0.01f;
		this.bool_0 = !Mathf.Approximately(this.float_1, this.Start);
		this.float_1 = this.Start;
		this.Culled = this.float_0.ToString("P0");
		this.method_0();
	}

	// Token: 0x06004188 RID: 16776 RVA: 0x00370690 File Offset: 0x0036E890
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
		Vector3[] array = RoadMarksGenerator.smethod_0(this.Parent.Roads[this.Road], this.Shift, this.MarkLength, this.MarkDist, this.Start, this.End);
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
		this.meshFilter_0.sharedMesh = this.method_2(array, this.meshFilter_0.sharedMesh);
	}

	// Token: 0x06004189 RID: 16777 RVA: 0x00370810 File Offset: 0x0036EA10
	public void method_1(Vector3[] marksPos, int parts, float cullingRate)
	{
		Vector3[][] array = this.method_3(marksPos, parts);
		MeshRenderer component = base.GetComponent<MeshRenderer>();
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
			transform.GetComponent<MeshFilter>().sharedMesh = this.method_2(array[i], mesh);
			transform.GetComponent<LODGroup>().SetLODs(new LOD[]
			{
				new LOD(cullingRate, new Renderer[]
				{
					transform.GetComponent<MeshRenderer>()
				})
			});
		}
	}

	// Token: 0x0600418A RID: 16778 RVA: 0x0037097C File Offset: 0x0036EB7C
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

	// Token: 0x0600418B RID: 16779 RVA: 0x00370A00 File Offset: 0x0036EC00
	public Mesh method_2(Vector3[] marksPos, Mesh mesh = null)
	{
		int num = marksPos.Length * 2;
		Vector3[] array = new Vector3[num];
		Vector3[] normals = new Vector3[num];
		Vector4[] tangents = new Vector4[num];
		Vector2[] uv = new Vector2[num];
		Color[] colors = new Color[num];
		int[] array2 = new int[marksPos.Length * 3];
		Color[] array3 = null;
		if (mesh != null)
		{
			array3 = mesh.colors;
		}
		this.method_4(marksPos, array2, array, normals, tangents, uv, this.UvRect, this.Width, colors, array3, this.bool_0);
		if (mesh == null)
		{
			mesh = new Mesh
			{
				vertices = array,
				normals = normals,
				tangents = tangents,
				triangles = array2,
				uv = uv,
				name = "RoadMarksGenerator GetMesh"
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

	// Token: 0x0600418C RID: 16780 RVA: 0x00370B00 File Offset: 0x0036ED00
	public Vector3[][] method_3(Vector3[] marksPos, int parts)
	{
		int num = marksPos.Length;
		Vector3[][] array = new Vector3[parts][];
		int num2 = (num >> 1) / parts << 1;
		for (int i = 0; i < parts; i++)
		{
			int num3 = i * num2;
			int num4 = (i == parts - 1) ? (num - num3) : num2;
			array[i] = new Vector3[num4];
			Array.Copy(marksPos, num3, array[i], 0, num4);
		}
		return array;
	}

	// Token: 0x0600418D RID: 16781 RVA: 0x00370B5C File Offset: 0x0036ED5C
	public void method_4(Vector3[] marksPos, int[] tris, Vector3[] verts, Vector3[] normals, Vector4[] tangents, Vector2[] uv, Rect uvRect, float width, Color[] colors, Color[] oldColors, bool copyColorsInReverseOrder)
	{
		width *= 0.5f;
		Vector3 up = Vector3.up;
		Vector2 vector = new Vector2(uvRect.xMin, uvRect.yMin);
		Vector2 vector2 = new Vector2(uvRect.xMax, uvRect.yMin);
		Vector2 vector3 = new Vector2(uvRect.xMin, uvRect.yMax);
		Vector2 vector4 = new Vector2(uvRect.xMax, uvRect.yMax);
		int i = 0;
		int num = 0;
		int num2 = 0;
		while (i < marksPos.Length)
		{
			Vector3 vector5 = marksPos[i];
			Vector3 a = marksPos[i + 1];
			Vector3 normalized = RoadSplineGenerator.CrossUp(a - vector5).normalized;
			Vector3 b = normalized * width;
			Vector4 vector6 = new Vector4(normalized.x, normalized.y, normalized.z, 1f);
			int num3 = num2++;
			int num4 = num2++;
			int num5 = num2++;
			int num6 = num2++;
			verts[num3] = vector5 - b;
			verts[num4] = vector5 + b;
			verts[num5] = a - b;
			verts[num6] = a + b;
			normals[num3] = up;
			normals[num4] = up;
			normals[num5] = up;
			normals[num6] = up;
			tangents[num3] = vector6;
			tangents[num4] = vector6;
			tangents[num5] = vector6;
			tangents[num6] = vector6;
			if (oldColors != null && oldColors.Length > num6 && !copyColorsInReverseOrder)
			{
				colors[num3] = oldColors[num3];
				colors[num4] = oldColors[num4];
				colors[num5] = oldColors[num5];
				colors[num6] = oldColors[num6];
			}
			uv[num3] = vector;
			uv[num4] = vector2;
			uv[num5] = vector3;
			uv[num6] = vector4;
			tris[num++] = num3;
			tris[num++] = num4;
			tris[num++] = num6;
			tris[num++] = num6;
			tris[num++] = num5;
			tris[num++] = num3;
			i += 2;
		}
		if (oldColors != null && copyColorsInReverseOrder)
		{
			int num7 = 0;
			while (num7 < oldColors.Length && colors.Length - 1 - num7 >= 0)
			{
				colors[colors.Length - 1 - num7] = oldColors[oldColors.Length - 1 - num7];
				num7++;
			}
		}
	}

	// Token: 0x0600418E RID: 16782 RVA: 0x00370E10 File Offset: 0x0036F010
	public static Vector3[] smethod_0(RoadSplineGenerator.Road road, float shift, float markLength, float markDist, float start, float end)
	{
		Vector3[] array = new Vector3[road.Optimized.Length];
		road.Optimized.CopyTo(array, 0);
		float[] array2 = new float[array.Length];
		RoadMarksGenerator.GeneratePoints(array, array2, shift);
		float num = array2[array2.Length - 1];
		start = start * (num + markLength) - markLength;
		end *= num;
		start = Math.Max(-markLength, start);
		end = Math.Min(num, end);
		Vector3[] array3 = new Vector3[(int)((end - start + (markLength + markDist)) / (markLength + markDist)) << 1];
		bool flag = false;
		float num2 = start;
		int num3 = array.Length - 1;
		int num4 = 0;
		int num5 = 0;
		while (num4 < num3 && num5 < array3.Length)
		{
			if (num2 > array2[num4 + 1])
			{
				num4++;
			}
			else
			{
				num2 = Math.Min(num2, end);
				float num6 = (num2 - array2[num4]) / (array2[num4 + 1] - array2[num4]);
				num6 = Math.Max(num6, 0f);
				array3[num5++] = RoadMarksGenerator.Lerp(array[num4], array[num4 + 1], num6);
				flag = !flag;
				num2 += (flag ? markLength : markDist);
			}
		}
		if (flag)
		{
			array3[array3.Length - 1] = array[array.Length - 1];
		}
		return array3;
	}

	// Token: 0x0600418F RID: 16783 RVA: 0x00370F58 File Offset: 0x0036F158
	public static Vector3 Lerp(Vector3 from, Vector3 to, float t)
	{
		return new Vector3(from.x + (to.x - from.x) * t, from.y + (to.y - from.y) * t, from.z + (to.z - from.z) * t);
	}

	// Token: 0x06004190 RID: 16784 RVA: 0x00370FAC File Offset: 0x0036F1AC
	public static void GeneratePoints(Vector3[] positions, float[] lengths, float shift)
	{
		int num = positions.Length;
		int num2 = num - 1;
		Vector3[] array = new Vector3[num];
		Vector3[] array2 = new Vector3[num];
		array[0] = positions[1] - positions[0];
		array[num2] = positions[num2] - positions[num2 - 1];
		for (int i = 1; i < num2; i++)
		{
			array[i] = positions[i + 1] - positions[i - 1];
		}
		for (int j = 0; j < num; j++)
		{
			array2[j] = RoadSplineGenerator.CrossUp(array[j]).normalized;
		}
		for (int k = 0; k < num; k++)
		{
			positions[k] += array2[k] * shift;
		}
		float num3 = 0f;
		lengths[0] = 0f;
		for (int l = 1; l < num; l++)
		{
			num3 += Vector3.Distance(positions[l - 1], positions[l]);
			lengths[l] = num3;
		}
	}

	// Token: 0x0400350E RID: 13582
	public RoadSplineGenerator Parent;

	// Token: 0x0400350F RID: 13583
	public int Road;

	// Token: 0x04003510 RID: 13584
	public float Shift;

	// Token: 0x04003511 RID: 13585
	public float Width = 0.1f;

	// Token: 0x04003512 RID: 13586
	public float MarkLength = 0.4f;

	// Token: 0x04003513 RID: 13587
	public float MarkDist = 0.2f;

	// Token: 0x04003514 RID: 13588
	[Range(0f, 1f)]
	public float Start;

	// Token: 0x04003515 RID: 13589
	[Range(0f, 1f)]
	public float End = 1f;

	// Token: 0x04003516 RID: 13590
	public Rect UvRect = new Rect(0f, 0f, 1f, 1f);

	// Token: 0x04003517 RID: 13591
	public float RoadOffset = 0.01f;

	// Token: 0x04003518 RID: 13592
	public int LodParts;

	// Token: 0x04003519 RID: 13593
	[Range(0f, 100f)]
	public float CullingRate;

	// Token: 0x0400351A RID: 13594
	private MeshFilter meshFilter_0;

	// Token: 0x0400351B RID: 13595
	private float float_0;

	// Token: 0x0400351C RID: 13596
	public string Culled;

	// Token: 0x0400351D RID: 13597
	public LayerMask Mask = -1;

	// Token: 0x0400351E RID: 13598
	private float float_1;

	// Token: 0x0400351F RID: 13599
	private bool bool_0;
}
