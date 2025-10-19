using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x020007B0 RID: 1968
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class RoadSplineGenerator : MonoBehaviour
{
	// Token: 0x140000E1 RID: 225
	// (add) Token: 0x060041A6 RID: 16806 RVA: 0x003722C8 File Offset: 0x003704C8
	// (remove) Token: 0x060041A7 RID: 16807 RVA: 0x00372300 File Offset: 0x00370500
	public event Action OnGenerate
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x060041A8 RID: 16808 RVA: 0x001A347F File Offset: 0x001A167F
	public Mesh GetMesh()
	{
		if (this.Mesh != null)
		{
			return this.Mesh;
		}
		this.Mesh = base.GetComponent<MeshFilter>().sharedMesh;
		return this.Mesh;
	}

	// Token: 0x060041A9 RID: 16809 RVA: 0x00372338 File Offset: 0x00370538
	public void Generate()
	{
		if (this.LockGeneration)
		{
			return;
		}
		if (this.Roads == null || this.Roads.Length == 0)
		{
			return;
		}
		base.GetComponent<MeshRenderer>().enabled = !this.SplitForLods;
		if (this.SplitForLods)
		{
			Color32[] oldColors = (base.transform.childCount > 0 || this.Mesh == null) ? null : this.Mesh.colors32;
			for (int i = 0; i < this.Roads.Length; i++)
			{
				this.GenerateLods(i, oldColors);
			}
			this.SetCullingRate();
			if (this.action_0 != null)
			{
				this.action_0();
			}
			return;
		}
		if (this.meshFilter_0 == null)
		{
			this.meshFilter_0 = (base.GetComponent<MeshFilter>() ?? base.gameObject.AddComponent<MeshFilter>());
		}
		this.Mesh = this.meshFilter_0.sharedMesh;
		int num = 0;
		int num2 = 0;
		foreach (RoadSplineGenerator.Road road in this.Roads)
		{
			road.Parent = this;
			road.GeneratePoints(this.Error);
			num += road.GetTrianglesCount();
			num2 += road.GetVerticesCount();
		}
		int[] triangles = new int[num];
		Vector3[] array = new Vector3[num2];
		Vector3[] array2 = new Vector3[num2];
		Vector4[] tangents = new Vector4[num2];
		Vector2[] array3 = new Vector2[num2];
		Color32[] array4 = new Color32[num2];
		Color32[] oldColors2 = (this.Mesh == null) ? null : this.Mesh.colors32;
		if (base.transform.childCount > 0)
		{
			oldColors2 = this.GetColors();
			this.method_2();
		}
		int num3 = 0;
		int num4 = 0;
		RoadSplineGenerator.Road[] roads = this.Roads;
		for (int j = 0; j < roads.Length; j++)
		{
			roads[j].Generate(ref num4, ref num3, triangles, array, tangents, array3, array4, oldColors2, this.Error, false);
		}
		for (int k = 0; k < num2; k++)
		{
			array2[k] = Vector3.up;
		}
		if (this.Mesh == null)
		{
			MeshFilter meshFilter = this.meshFilter_0;
			Mesh mesh = new Mesh();
			mesh.vertices = array;
			mesh.normals = array2;
			mesh.tangents = tangents;
			mesh.triangles = triangles;
			mesh.uv = array3;
			mesh.colors32 = array4;
			mesh.name = "RoadSplineGenerator Generate";
			Mesh mesh2 = mesh;
			this.Mesh = mesh;
			meshFilter.mesh = mesh2;
		}
		else
		{
			this.Mesh.Clear();
			this.Mesh.vertices = array;
			this.Mesh.normals = array2;
			this.Mesh.tangents = tangents;
			this.Mesh.triangles = triangles;
			this.Mesh.uv = array3;
			this.Mesh.colors32 = array4;
		}
		this.Mesh.RecalculateBounds();
		this.Mesh.RecalculateNormals();
		if (this.action_0 != null)
		{
			this.action_0();
		}
	}

	// Token: 0x060041AA RID: 16810 RVA: 0x0037261C File Offset: 0x0037081C
	public static void smethod_0(Vector2[] uv, int widthVerts, int count, out int[] starts, out int[] lengths)
	{
		float num = uv[uv.Length - 1].y / (float)count;
		starts = new int[count];
		lengths = new int[count];
		float num2 = 0f;
		int i = 0;
		int num3 = 0;
		while (i < uv.Length)
		{
			int num4 = i * widthVerts;
			if (num4 >= uv.Length)
			{
				break;
			}
			if (uv[num4].y >= num2)
			{
				starts[num3++] = i;
				num2 += num;
				if (num3 == count)
				{
					break;
				}
			}
			i++;
		}
		for (int j = 0; j < count; j++)
		{
			if (j == count - 1)
			{
				lengths[j] = uv.Length / widthVerts - starts[j] - 1;
			}
			else
			{
				lengths[j] = starts[j + 1] - starts[j];
			}
		}
	}

	// Token: 0x060041AB RID: 16811 RVA: 0x003726D0 File Offset: 0x003708D0
	public void GenerateLods(int roadI, Color32[] oldColors)
	{
		if (this.Roads != null && this.Roads.Length != 0)
		{
			RoadSplineGenerator.Road road = this.Roads[roadI];
			MeshRenderer component = base.GetComponent<MeshRenderer>();
			road.Parent = this;
			road.GeneratePoints(this.Error);
			int trianglesCount = road.GetTrianglesCount();
			int verticesCount = road.GetVerticesCount();
			int[] array = new int[trianglesCount];
			Vector3[] array2 = new Vector3[verticesCount];
			Vector3[] array3 = new Vector3[verticesCount];
			Vector4[] array4 = new Vector4[verticesCount];
			Vector2[] array5 = new Vector2[verticesCount];
			Color32[] array6 = new Color32[verticesCount];
			if (oldColors == null)
			{
				oldColors = (road.Hold ? this.method_0(roadI) : null);
			}
			else if (!road.Hold)
			{
				oldColors = null;
			}
			int num = 0;
			int num2 = 0;
			road.Generate(ref num2, ref num, array, array2, array4, array5, array6, oldColors, this.Error, true);
			road.ResetVerticesDelta();
			for (int i = 0; i < verticesCount; i++)
			{
				array3[i] = Vector3.up;
			}
			int num3 = road.WidthParts + 1;
			int[] array7;
			int[] array8;
			RoadSplineGenerator.smethod_0(array5, num3, road.LodsCount, out array7, out array8);
			for (int j = 0; j < road.LodsCount; j++)
			{
				int num4 = array7[j];
				int num5 = array8[j];
				int num6 = num4 * road.WidthParts * 6;
				int num7 = num5 * road.WidthParts * 6;
				int num8 = num4 * num3;
				int num9 = (num5 + 1) * num3;
				int[] array9 = new int[num7];
				Vector3[] array10 = new Vector3[num9];
				Vector3[] array11 = new Vector3[num9];
				Vector4[] array12 = new Vector4[num9];
				Vector2[] array13 = new Vector2[num9];
				Color32[] array14 = new Color32[num9];
				for (int k = 0; k < num9; k++)
				{
					int num10 = num8 + k;
					array10[k] = array2[num10];
					array11[k] = array3[num10];
					array12[k] = array4[num10];
					array13[k] = array5[num10];
					array14[k] = array6[num10];
				}
				for (int l = 0; l < num7; l++)
				{
					int num11 = num6 + l;
					array9[l] = array[num11] - num8;
				}
				Mesh sharedMesh = new Mesh
				{
					vertices = array10,
					normals = array11,
					tangents = array12,
					triangles = array9,
					uv = array13,
					colors32 = array14,
					name = "RoadSplineGenerator GenerateLods"
				};
				string text = string.Concat(new string[]
				{
					"road[",
					roadI.ToString(),
					"]  lod[",
					j.ToString(),
					"]"
				});
				if (base.transform.Find(text) == null)
				{
					GameObject gameObject = new GameObject(text, new Type[]
					{
						typeof(MeshFilter),
						typeof(MeshRenderer),
						typeof(LODGroup)
					});
					gameObject.isStatic = base.gameObject.isStatic;
					Transform transform = gameObject.transform;
					transform.parent = base.transform;
					transform.localPosition = Vector3.zero;
					transform.gameObject.layer = component.gameObject.layer;
					transform.GetComponent<MeshFilter>().sharedMesh = sharedMesh;
					MeshRenderer component2 = gameObject.GetComponent<MeshRenderer>();
					component2.shadowCastingMode = component.shadowCastingMode;
					component2.receiveShadows = component.receiveShadows;
					if (this.method_3(component2, component.sharedMaterial))
					{
						string text2 = component.gameObject.name + component.sharedMaterial.name + roadI.ToString();
						component2.sharedMaterial = GClass934.Get(text2, component);
						component2.sharedMaterial.renderQueue = component.sharedMaterial.renderQueue - 1;
						component2.sharedMaterial.name = text2;
					}
					else
					{
						component2.sharedMaterial = component.sharedMaterial;
					}
					component2.lightProbeUsage = component.lightProbeUsage;
					component2.reflectionProbeUsage = component.reflectionProbeUsage;
					component2.probeAnchor = component.probeAnchor;
					component2.enabled = true;
					GClass934.Add(component2);
				}
			}
			return;
		}
	}

	// Token: 0x060041AC RID: 16812 RVA: 0x00372AE0 File Offset: 0x00370CE0
	public Color32[] method_0(int roadI)
	{
		Color32[] array = new Color32[this.Roads[roadI].GetVerticesCount()];
		int num = 0;
		this.method_1(roadI, array, ref num);
		return array;
	}

	// Token: 0x060041AD RID: 16813 RVA: 0x00372B10 File Offset: 0x00370D10
	public void method_1(int roadI, Color32[] colors, ref int i)
	{
		RoadSplineGenerator.Road road = this.Roads[roadI];
		int num = road.WidthParts + 1;
		for (int j = 0; j < road.LodsCount; j++)
		{
			string n = string.Concat(new string[]
			{
				"road[",
				roadI.ToString(),
				"]  lod[",
				j.ToString(),
				"]"
			});
			Transform transform = base.transform.Find(n);
			if (transform == null)
			{
				return;
			}
			Color32[] colors2 = transform.GetComponent<MeshFilter>().sharedMesh.colors32;
			int num2 = (j == road.LodsCount - 1) ? colors2.Length : (colors2.Length - num);
			for (int k = 0; k < num2; k++)
			{
				int num3 = i;
				i = num3 + 1;
				colors[num3] = colors2[k];
			}
		}
	}

	// Token: 0x060041AE RID: 16814 RVA: 0x00372BF0 File Offset: 0x00370DF0
	public Color32[] GetColors()
	{
		int num = 0;
		foreach (RoadSplineGenerator.Road road in this.Roads)
		{
			num += road.GetVerticesCount();
		}
		Color32[] array = new Color32[num];
		int num2 = 0;
		for (int j = 0; j < this.Roads.Length; j++)
		{
			this.method_1(j, array, ref num2);
		}
		return array;
	}

	// Token: 0x060041AF RID: 16815 RVA: 0x00372C54 File Offset: 0x00370E54
	public void SetCullingRate()
	{
		foreach (LODGroup lodgroup in base.gameObject.GetComponentsInChildren<LODGroup>())
		{
			lodgroup.SetLODs(new LOD[]
			{
				new LOD(this.CullingRate, new Renderer[]
				{
					lodgroup.GetComponent<MeshRenderer>()
				})
			});
		}
	}

	// Token: 0x060041B0 RID: 16816 RVA: 0x00372CAC File Offset: 0x00370EAC
	public Vector3 FixOnGround(Vector3 point)
	{
		Vector3 vector = point;
		vector.y += 100f;
		vector += base.transform.position;
		RaycastHit raycastHit;
		if (Physics.Raycast(vector, Vector3.down, out raycastHit, 200f, this.Mask))
		{
			point = raycastHit.point;
			point.y += this.TerrainOffset;
			point -= base.transform.position;
		}
		return point;
	}

	// Token: 0x060041B1 RID: 16817 RVA: 0x00372D30 File Offset: 0x00370F30
	public Vector3[] GetPoints(RoadSplineGenerator.Road road)
	{
		int num = road.Parts + 1;
		Vector3[] array = new Vector3[num * (road.Positins.Length - 1) - (road.Positins.Length - 2)];
		float num2 = 1f / (float)road.Parts;
		Vector3[] positins = road.Positins;
		Vector3[] normals = road.Normals;
		int i = 1;
		int num3 = 0;
		while (i < positins.Length)
		{
			Vector3 p = positins[i - 1];
			Vector3 p2 = positins[i];
			Vector3 n = normals[i - 1];
			Vector3 n2 = normals[i];
			float num4 = 0f;
			int j = 0;
			while (j < num)
			{
				array[num3] = RoadSplineGenerator.GetCurve(num4, p, n, n2, p2);
				num4 += num2;
				j++;
				num3++;
			}
			num3--;
			i++;
		}
		for (int k = 0; k < array.Length; k++)
		{
			array[k] = this.FixOnGround(array[k]);
		}
		return array;
	}

	// Token: 0x060041B2 RID: 16818 RVA: 0x00372E2C File Offset: 0x0037102C
	public Vector3[] GetPointsHeld(RoadSplineGenerator.Road road)
	{
		Vector3[] positins = road.Positins;
		Vector3[] normals = road.Normals;
		float[] optimizedVals = road.OptimizedVals;
		int num = optimizedVals.Length;
		Vector3[] array = new Vector3[num];
		for (int i = 0; i < num; i++)
		{
			int num2 = (int)optimizedVals[i];
			float t = optimizedVals[i] - (float)num2;
			Vector3 p = positins[num2];
			Vector3 p2 = positins[num2 + 1];
			Vector3 n = normals[num2];
			Vector3 n2 = normals[num2 + 1];
			array[i] = RoadSplineGenerator.GetCurve(t, p, n, n2, p2);
		}
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = this.FixOnGround(array[j]);
		}
		return array;
	}

	// Token: 0x060041B3 RID: 16819 RVA: 0x00372EEC File Offset: 0x003710EC
	public float[] GetVals(RoadSplineGenerator.Road road)
	{
		int num = road.Parts + 1;
		float[] array = new float[num * (road.Positins.Length - 1) - (road.Positins.Length - 2)];
		float num2 = 1f / (float)road.Parts;
		int num3 = road.Positins.Length;
		int i = 1;
		int num4 = 0;
		while (i < num3)
		{
			float num5 = 0f;
			int j = 0;
			while (j < num)
			{
				array[num4] = (float)(i - 1) + num5;
				num5 += num2;
				j++;
				num4++;
			}
			num4--;
			i++;
		}
		array[array.Length - 1] -= 0.0001f;
		return array;
	}

	// Token: 0x060041B4 RID: 16820 RVA: 0x00372F94 File Offset: 0x00371194
	public static Vector3[] GetPoints(Vector3 p0, Vector3 p1, Vector3 n0, Vector3 n1, int parts)
	{
		int num = parts + 1;
		float num2 = 1f / (float)parts;
		Vector3[] array = new Vector3[num];
		float num3 = 0f;
		for (int i = 0; i < num; i++)
		{
			array[i] = RoadSplineGenerator.GetCurve(num3, p0, n0, n1, p1);
			num3 += num2;
		}
		return array;
	}

	// Token: 0x060041B5 RID: 16821 RVA: 0x00372FE4 File Offset: 0x003711E4
	public static Vector3[] smethod_1(Vector3[] points, float error, int maxOptimization)
	{
		LinkedList<Vector3> linkedList = new LinkedList<Vector3>(points);
		int num = 0;
		int num2 = int.MaxValue;
		while (linkedList.Count < num2 && num++ < maxOptimization)
		{
			num2 = linkedList.Count;
			RoadSplineGenerator.smethod_2(linkedList, error);
			error *= 0.5f;
		}
		points = new Vector3[linkedList.Count];
		linkedList.CopyTo(points, 0);
		return points;
	}

	// Token: 0x060041B6 RID: 16822 RVA: 0x00373044 File Offset: 0x00371244
	public static void smethod_2(LinkedList<Vector3> points, float error)
	{
		LinkedListNode<Vector3> linkedListNode = points.First;
		while (linkedListNode.Next != null && linkedListNode.Next.Next != null)
		{
			Vector3 value = linkedListNode.Value;
			Vector3 value2 = linkedListNode.Next.Next.Value;
			Vector3 value3 = linkedListNode.Next.Value;
			Vector3 onNormal = value2 - value;
			Vector3 vector = value3 - value;
			Vector3 b = Vector3.Project(vector, onNormal);
			if ((vector - b).magnitude / onNormal.magnitude < error)
			{
				points.Remove(linkedListNode.Next);
			}
			linkedListNode = linkedListNode.Next;
		}
	}

	// Token: 0x060041B7 RID: 16823 RVA: 0x003730D8 File Offset: 0x003712D8
	public static void smethod_3(ref Vector3[] points, ref float[] vals, float error, int maxOptimization)
	{
		LinkedList<int> linkedList = new LinkedList<int>();
		for (int i = 0; i < points.Length; i++)
		{
			linkedList.AddLast(i);
		}
		int num = int.MaxValue;
		int num2 = 0;
		while (linkedList.Count < num && num2++ < maxOptimization)
		{
			num = linkedList.Count;
			RoadSplineGenerator.smethod_4(points, linkedList, error);
			error *= 0.5f;
		}
		Vector3[] array = new Vector3[linkedList.Count];
		float[] array2 = new float[linkedList.Count];
		LinkedListNode<int> linkedListNode = linkedList.First;
		int j = 0;
		while (j < array.Length)
		{
			int value = linkedListNode.Value;
			array[j] = points[value];
			array2[j] = vals[value];
			j++;
			linkedListNode = linkedListNode.Next;
		}
		points = array;
		vals = array2;
	}

	// Token: 0x060041B8 RID: 16824 RVA: 0x003731A4 File Offset: 0x003713A4
	public static void smethod_4(Vector3[] points, LinkedList<int> indices, float error)
	{
		LinkedListNode<int> linkedListNode = indices.First;
		while (linkedListNode.Next != null && linkedListNode.Next.Next != null)
		{
			Vector3 b = points[linkedListNode.Value];
			Vector3 a = points[linkedListNode.Next.Next.Value];
			Vector3 a2 = points[linkedListNode.Next.Value];
			Vector3 onNormal = a - b;
			Vector3 vector = a2 - b;
			Vector3 b2 = Vector3.Project(vector, onNormal);
			if ((vector - b2).magnitude / onNormal.magnitude < error)
			{
				indices.Remove(linkedListNode.Next);
			}
			linkedListNode = linkedListNode.Next;
		}
	}

	// Token: 0x060041B9 RID: 16825 RVA: 0x001A34AD File Offset: 0x001A16AD
	public static Vector3 GetCurve(float t, Vector3 p0, Vector3 n0, Vector3 n1, Vector3 p1)
	{
		return RoadSplineGenerator.smethod_5(t, p0, n0, n1, p1);
	}

	// Token: 0x060041BA RID: 16826 RVA: 0x00373254 File Offset: 0x00371454
	public static Vector3 smethod_5(float t, Vector3 p0, Vector3 m0, Vector3 m1, Vector3 p1)
	{
		float num = t * t;
		float num2 = num * t;
		float num3 = 3f * num;
		float num4 = 2f * num2;
		return (num4 - num3 + 1f) * p0 + (num2 - 2f * num + t) * m0 + (num3 - num4) * p1 + (num2 - num) * m1;
	}

	// Token: 0x060041BB RID: 16827 RVA: 0x003732BC File Offset: 0x003714BC
	public static RoadSplineGenerator.GStruct61[] GeneratePoints(Vector3[] positions, bool calcDistances = true)
	{
		int num = positions.Length;
		int num2 = num - 1;
		RoadSplineGenerator.GStruct61[] array = new RoadSplineGenerator.GStruct61[num];
		Vector3[] array2 = new Vector3[num];
		Vector3[] array3 = new Vector3[num];
		array2[0] = (positions[1] - positions[0]).normalized;
		array2[num2] = (positions[num2] - positions[num2 - 1]).normalized;
		for (int i = 1; i < num2; i++)
		{
			array2[i] = (positions[i + 1] - positions[i - 1]).normalized;
		}
		for (int j = 0; j < num; j++)
		{
			array3[j] = RoadSplineGenerator.CrossUp(array2[j]).normalized;
		}
		for (int k = 0; k < num; k++)
		{
			array[k] = new RoadSplineGenerator.GStruct61
			{
				Position = positions[k],
				Right = array3[k]
			};
		}
		float num3 = (float)(num - 1);
		if (calcDistances)
		{
			int num4 = 0;
			while ((float)num4 < num3)
			{
				array[num4].NextDist = Vector3.Distance(positions[num4], positions[num4 + 1]);
				num4++;
			}
		}
		return array;
	}

	// Token: 0x060041BC RID: 16828 RVA: 0x001A34BA File Offset: 0x001A16BA
	public static Vector3 CrossUp(Vector3 lhs)
	{
		return new Vector3(-lhs.z, 0f, lhs.x);
	}

	// Token: 0x060041BD RID: 16829 RVA: 0x0037341C File Offset: 0x0037161C
	public static void DropChilds(Transform transform)
	{
		if (transform.childCount == 0)
		{
			return;
		}
		LinkedList<GameObject> linkedList = new LinkedList<GameObject>();
		foreach (object obj in transform)
		{
			Transform transform2 = (Transform)obj;
			linkedList.AddLast(transform2.gameObject);
		}
		foreach (GameObject obj2 in linkedList)
		{
			UnityEngine.Object.DestroyImmediate(obj2);
		}
	}

	// Token: 0x060041BE RID: 16830 RVA: 0x003734C4 File Offset: 0x003716C4
	public void method_2()
	{
		if (base.transform.childCount == 0)
		{
			return;
		}
		LinkedList<GameObject> linkedList = new LinkedList<GameObject>();
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			linkedList.AddLast(transform.gameObject);
		}
		foreach (GameObject gameObject in linkedList)
		{
			MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
			if (component.sharedMaterial != null)
			{
				GClass934.Remove(component.sharedMaterial.name, component);
			}
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
	}

	// Token: 0x060041BF RID: 16831 RVA: 0x003735A0 File Offset: 0x003717A0
	public bool method_3(MeshRenderer lodMeshRenderer, Material lodMeshMaterial)
	{
		MeshCollider meshCollider = lodMeshRenderer.gameObject.AddComponent<MeshCollider>();
		foreach (Renderer renderer in GClass934.LodRoads)
		{
			if (!(renderer == null))
			{
				MeshCollider meshCollider2 = renderer.gameObject.AddComponent<MeshCollider>();
				bool flag = meshCollider2.bounds.Intersects(meshCollider.bounds);
				UnityEngine.Object.DestroyImmediate(meshCollider2);
				bool flag2 = lodMeshRenderer.gameObject.transform.parent == renderer.gameObject.transform.parent;
				bool flag3 = lodMeshMaterial.renderQueue == renderer.sharedMaterial.renderQueue;
				if (flag && !flag2 && flag3)
				{
					UnityEngine.Object.DestroyImmediate(meshCollider);
					return true;
				}
			}
		}
		UnityEngine.Object.DestroyImmediate(meshCollider);
		return false;
	}

	// Token: 0x04003538 RID: 13624
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04003539 RID: 13625
	public RoadSplineGenerator.Road[] Roads;

	// Token: 0x0400353A RID: 13626
	public float Error = 0.05f;

	// Token: 0x0400353B RID: 13627
	public int MaxOptimization = 16;

	// Token: 0x0400353C RID: 13628
	public float TerrainOffset = 0.01f;

	// Token: 0x0400353D RID: 13629
	public LayerMask Mask = -1;

	// Token: 0x0400353E RID: 13630
	public bool SplitForLods;

	// Token: 0x0400353F RID: 13631
	public float CullingRate;

	// Token: 0x04003540 RID: 13632
	public bool LockGeneration;

	// Token: 0x04003541 RID: 13633
	private MeshFilter meshFilter_0;

	// Token: 0x04003542 RID: 13634
	public Mesh Mesh;

	// Token: 0x020024F0 RID: 9456
	[Serializable]
	public class Road
	{
		// Token: 0x17002D96 RID: 11670
		// (get) Token: 0x060115CB RID: 71115 RVA: 0x002346E9 File Offset: 0x002328E9
		// (set) Token: 0x060115CC RID: 71116 RVA: 0x0065C2D0 File Offset: 0x0065A4D0
		public bool Hold
		{
			get
			{
				return this._hold;
			}
			set
			{
				if (this._hold == value)
				{
					return;
				}
				this._hold = value;
				if (value)
				{
					Vector3[] points = this.Parent.GetPoints(this);
					float[] vals = this.Parent.GetVals(this);
					RoadSplineGenerator.smethod_3(ref points, ref vals, this.Parent.Error, this.Parent.MaxOptimization);
					this.Optimized = points;
					this.OptimizedVals = vals;
				}
			}
		}

		// Token: 0x060115CD RID: 71117 RVA: 0x002346F1 File Offset: 0x002328F1
		public void GeneratePoints(float error)
		{
			if (this._hold)
			{
				this.Optimized = this.Parent.GetPointsHeld(this);
				return;
			}
			this.Optimized = RoadSplineGenerator.smethod_1(this.Parent.GetPoints(this), error, this.Parent.MaxOptimization);
		}

		// Token: 0x060115CE RID: 71118 RVA: 0x0065C338 File Offset: 0x0065A538
		public int GetTrianglesCount()
		{
			int num = this.Optimized.Length - 1;
			return this.WidthParts * 6 * num;
		}

		// Token: 0x060115CF RID: 71119 RVA: 0x0065C35C File Offset: 0x0065A55C
		public int GetVerticesCount()
		{
			int num = this.Optimized.Length;
			return (this.WidthParts + 1) * num;
		}

		// Token: 0x060115D0 RID: 71120 RVA: 0x0065C37C File Offset: 0x0065A57C
		public void Generate(ref int vIndex, ref int tIndex, int[] triangles, Vector3[] positions, Vector4[] tangents, Vector2[] uv0, Color32[] colors, Color32[] oldColors, float error, bool lodGeneration)
		{
			RoadSplineGenerator.GStruct61[] points = RoadSplineGenerator.GeneratePoints(this.Optimized, true);
			int num = vIndex;
			this.method_0(points, this.WidthVals, ref vIndex, ref tIndex, triangles, positions, tangents, uv0, colors);
			if (this._hold && oldColors != null)
			{
				int num2 = vIndex - num;
				for (int i = 0; i < num2; i++)
				{
					int num3 = i + num;
					int num4 = i + this.LastVertId;
					colors[num3] = oldColors[num4];
				}
			}
			if (lodGeneration)
			{
				this.LastVertId += this.VerticesDelta;
				this.VerticesDelta = vIndex;
				return;
			}
			this.LastVertId = num;
		}

		// Token: 0x060115D1 RID: 71121 RVA: 0x0065C418 File Offset: 0x0065A618
		public float[] GetVals()
		{
			int num = this.WidthParts - 1;
			float[] array = new float[num];
			float num2 = 1f / (float)(num + 1);
			float num3 = num2;
			for (int i = 0; i < num; i++)
			{
				array[i] = num3;
				num3 += num2;
			}
			return array;
		}

		// Token: 0x060115D2 RID: 71122 RVA: 0x00234731 File Offset: 0x00232931
		public void ResetVerticesDelta()
		{
			this.VerticesDelta = 0;
		}

		// Token: 0x060115D3 RID: 71123 RVA: 0x0065C45C File Offset: 0x0065A65C
		public void method_0(RoadSplineGenerator.GStruct61[] points, float[] vals, ref int vIndex, ref int tIndex, int[] triangles, Vector3[] positions, Vector4[] tangents, Vector2[] uv0, Color32[] colors)
		{
			float d = this.Width * 0.5f;
			int num = this.WidthParts + 1;
			int num2 = vIndex;
			int num3 = tIndex;
			Vector2 zero = Vector2.zero;
			float num4 = this.TexDensity / this.Width;
			float texXDensity = this.TexXDensity;
			for (int i = 0; i < points.Length; i++)
			{
				RoadSplineGenerator.GStruct61 gstruct = points[i];
				Vector3 vector;
				Vector3 vector2;
				float num6;
				float num7;
				if (this.UseCurve)
				{
					float num5 = this.WidthCurve.Evaluate(zero.y);
					float d2 = this.Width * num5;
					vector = gstruct.Right * d2;
					vector2 = gstruct.Position + gstruct.Right * d2 * 0.5f;
					num6 = (1f + num5) * 0.5f * texXDensity;
					num7 = -num5;
				}
				else
				{
					vector = gstruct.Right * this.Width;
					vector2 = gstruct.Position + gstruct.Right * d;
					num6 = 1f * texXDensity;
					num7 = -1f;
				}
				Vector4 vector3 = gstruct.Right;
				vector3.w = 1f;
				zero.x = num6;
				tangents[num2] = vector3;
				positions[num2] = this.Parent.FixOnGround(vector2);
				uv0[num2] = zero;
				for (int j = 1; j < this.WidthParts; j++)
				{
					tangents[num2 + j] = vector3;
					positions[num2 + j] = this.Parent.FixOnGround(vector2 - vector * vals[j - 1]);
					zero.x = num6 + vals[j - 1] * num7 * texXDensity;
					uv0[num2 + j] = zero;
				}
				tangents[num2 + this.WidthParts] = vector3;
				positions[num2 + this.WidthParts] = this.Parent.FixOnGround(vector2 - vector);
				zero.x = num6 + num7 * texXDensity;
				uv0[num2 + this.WidthParts] = zero;
				zero.y += num4 * gstruct.NextDist;
				if (i != 0)
				{
					for (int k = 0; k < this.WidthParts; k++)
					{
						int num8 = num2 + k + 1;
						int num9 = num8 - num;
						int num10 = num2 + k;
						int num11 = num10 - num;
						int num12 = num3 + k * 6;
						triangles[num12] = num8;
						triangles[num12 + 1] = num9;
						triangles[num12 + 2] = num11;
						triangles[num12 + 3] = num11;
						triangles[num12 + 4] = num10;
						triangles[num12 + 5] = num8;
					}
					num3 += this.WidthParts * 6;
				}
				num2 += num;
			}
			int num13 = points.Length * num;
			float y = uv0[vIndex + num13 - 1].y;
			float num14 = y - this.Borders.y;
			float num15 = 1f - this.Borders.w;
			for (int l = 0; l < num13; l++)
			{
				Vector2 vector4 = uv0[l + vIndex];
				float num16 = 1f;
				if (this.Borders.x != 0f && vector4.y < this.Borders.x)
				{
					num16 -= 1f - vector4.y / this.Borders.x;
				}
				else if (this.Borders.y != 0f && vector4.y > num14)
				{
					num16 -= 1f - (y - vector4.y) / this.Borders.y;
				}
				if (this.Borders.z != 0f && vector4.x < this.Borders.z)
				{
					num16 -= 1f - vector4.x / this.Borders.z;
				}
				else if (this.Borders.w != 0f && vector4.x > num15)
				{
					num16 -= 1f - (1f - vector4.x) / this.Borders.w;
				}
				byte a = (byte)(Mathf.Clamp01(num16) * 255f);
				colors[l + vIndex] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, a);
			}
			vIndex = num2;
			tIndex = num3;
		}

		// Token: 0x0400DA51 RID: 55889
		public RoadSplineGenerator Parent;

		// Token: 0x0400DA52 RID: 55890
		public Vector3[] Positins;

		// Token: 0x0400DA53 RID: 55891
		public Vector3[] Normals;

		// Token: 0x0400DA54 RID: 55892
		public int Parts;

		// Token: 0x0400DA55 RID: 55893
		public Vector3[] Optimized;

		// Token: 0x0400DA56 RID: 55894
		public float[] OptimizedVals;

		// Token: 0x0400DA57 RID: 55895
		public float Width = 2f;

		// Token: 0x0400DA58 RID: 55896
		public int WidthParts = 4;

		// Token: 0x0400DA59 RID: 55897
		public float[] WidthVals = new float[]
		{
			0f,
			0.25f,
			0.5f,
			0.75f,
			1f
		};

		// Token: 0x0400DA5A RID: 55898
		public bool UseWidthVals;

		// Token: 0x0400DA5B RID: 55899
		public float TexDensity = 1f;

		// Token: 0x0400DA5C RID: 55900
		public float TexXDensity = 1f;

		// Token: 0x0400DA5D RID: 55901
		public Vector4 Borders;

		// Token: 0x0400DA5E RID: 55902
		public int LodsCount = 5;

		// Token: 0x0400DA5F RID: 55903
		[SerializeField]
		public bool _hold;

		// Token: 0x0400DA60 RID: 55904
		public int LastVertId;

		// Token: 0x0400DA61 RID: 55905
		public bool UseCurve;

		// Token: 0x0400DA62 RID: 55906
		public AnimationCurve WidthCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 1f),
			new Keyframe(1f, 1f)
		});

		// Token: 0x0400DA63 RID: 55907
		[NonSerialized]
		public int VerticesDelta;
	}

	// Token: 0x020024F1 RID: 9457
	public struct GStruct61
	{
		// Token: 0x0400DA64 RID: 55908
		public Vector3 Position;

		// Token: 0x0400DA65 RID: 55909
		public Vector3 Right;

		// Token: 0x0400DA66 RID: 55910
		public float NextDist;
	}
}
