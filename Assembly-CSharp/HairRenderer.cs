using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000946 RID: 2374
public class HairRenderer : MonoBehaviour
{
	// Token: 0x06004CD5 RID: 19669 RVA: 0x003B3D20 File Offset: 0x003B1F20
	public void Awake()
	{
		this.debugMode = HairRenderer.DebugMode.DBG_NONE;
		base.gameObject.layer = this.sourceRenderer.gameObject.layer;
		if (this.sourceRenderer is MeshRenderer)
		{
			this.mesh_0 = ((MeshRenderer)this.sourceRenderer).GetComponent<MeshFilter>().sharedMesh;
		}
		else if (this.sourceRenderer is SkinnedMeshRenderer)
		{
			this.mesh_0 = ((SkinnedMeshRenderer)this.sourceRenderer).sharedMesh;
		}
		else
		{
			Debug.LogError("Invalid source renderer type");
		}
		this.method_0();
		this.method_1();
		this.method_2();
		this.method_3();
		this.method_5();
	}

	// Token: 0x06004CD6 RID: 19670 RVA: 0x003B3DC8 File Offset: 0x003B1FC8
	public void method_0()
	{
		Vector3[] vertices = this.mesh_0.vertices;
		Vector2[] uv = this.mesh_0.uv;
		Color[] colors = this.mesh_0.colors;
		int[] triangles = this.mesh_0.triangles;
		this.int_0 = new int[triangles.Length];
		this.class690_0 = new HairRenderer.Class690(vertices, uv, colors, triangles, this.sourceRenderer.transform, this.headSpheres);
		this.class690_0.BuildNormalizedPatches();
		this.class690_0.SortIndices(Vector3.zero, this.int_0, 0f);
		this.mesh_1 = new Mesh
		{
			name = "HairRenderer m_sortedMesh"
		};
		this.mesh_1.vertices = vertices;
		this.mesh_1.uv = uv;
		this.mesh_1.normals = this.mesh_0.normals;
		this.mesh_1.tangents = this.mesh_0.tangents;
		this.mesh_1.colors = this.class690_0.staticPatchColors;
		this.mesh_1.triangles = this.int_0;
		this.mesh_1.bindposes = this.mesh_0.bindposes;
		this.mesh_1.boneWeights = this.mesh_0.boneWeights;
		this.mesh_0.RecalculateBounds();
	}

	// Token: 0x06004CD7 RID: 19671 RVA: 0x003B3F14 File Offset: 0x003B2114
	public void method_1()
	{
		Material sharedMaterial = this.sourceRenderer.sharedMaterial;
		this.material_0 = new Material(sharedMaterial);
		this.material_0.name = "HairOpaque";
		this.material_0.renderQueue = 2450;
		this.material_0.shaderKeywords = sharedMaterial.shaderKeywords;
		this.material_0.DisableKeyword("_ALPHABLEND_ON");
		this.material_0.EnableKeyword("_ALPHATEST_ON");
		this.material_0.SetInt(HairRenderer.int_1, 1);
		this.material_0.SetInt(HairRenderer.int_2, 0);
		this.material_0.SetInt(HairRenderer.int_3, 1);
		this.material_0.SetInt(HairRenderer.int_4, 4);
		this.material_0.SetInt(HairRenderer.int_5, 0);
		this.material_1 = new Material(sharedMaterial);
		this.material_1.name = "HairBack";
		this.material_1.renderQueue = 2521;
		this.material_1.shaderKeywords = sharedMaterial.shaderKeywords;
		this.material_1.EnableKeyword("_ALPHABLEND_ON");
		this.material_1.SetInt(HairRenderer.int_1, 5);
		this.material_1.SetInt(HairRenderer.int_2, 10);
		this.material_1.SetInt(HairRenderer.int_4, 2);
		this.material_1.SetInt(HairRenderer.int_5, 1);
		this.material_2 = new Material(sharedMaterial);
		this.material_2.name = "HairFront";
		this.material_2.renderQueue = 2522;
		this.material_2.shaderKeywords = sharedMaterial.shaderKeywords;
		this.material_2.EnableKeyword("_ALPHABLEND_ON");
		this.material_2.SetInt(HairRenderer.int_1, 5);
		this.material_2.SetInt(HairRenderer.int_2, 10);
		this.material_2.SetInt(HairRenderer.int_4, 2);
		this.material_2.SetInt(HairRenderer.int_5, 2);
	}

	// Token: 0x06004CD8 RID: 19672 RVA: 0x003B4104 File Offset: 0x003B2304
	public void method_2()
	{
		this.material_0.SetFloat(HairRenderer.int_6, this.opaqueAlphaRef);
		this.material_2.SetInt(HairRenderer.int_3, this.frontWriteDepth ? 1 : 0);
		this.material_1.SetInt(HairRenderer.int_3, 0);
		this.material_2.SetFloat(HairRenderer.int_6, this.frontBackAlphaRef);
		this.material_1.SetFloat(HairRenderer.int_6, this.frontBackAlphaRef);
		if (this.frontBackAlphaRef > 0f)
		{
			this.material_2.EnableKeyword("_ALPHATEST_ON");
			this.material_1.EnableKeyword("_ALPHATEST_ON");
			return;
		}
		this.material_2.DisableKeyword("_ALPHATEST_ON");
		this.material_1.DisableKeyword("_ALPHATEST_ON");
	}

	// Token: 0x06004CD9 RID: 19673 RVA: 0x003B41D0 File Offset: 0x003B23D0
	public void method_3()
	{
		foreach (Material material in new Material[]
		{
			this.material_0,
			this.material_1,
			this.material_2
		})
		{
			foreach (string keyword in Enum.GetNames(typeof(HairRenderer.DebugMode)))
			{
				material.DisableKeyword(keyword);
			}
			material.EnableKeyword(this.debugMode.ToString());
		}
	}

	// Token: 0x06004CDA RID: 19674 RVA: 0x003B4258 File Offset: 0x003B2458
	public Material method_4(Material m)
	{
		GameObject gameObject = new GameObject(m.name);
		gameObject.layer = base.gameObject.layer;
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		Material material;
		if (this.sourceRenderer is MeshRenderer)
		{
			gameObject.AddComponent<MeshFilter>().sharedMesh = this.mesh_1;
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.material = m;
			material = meshRenderer.material;
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			meshRenderer.receiveShadows = true;
		}
		else
		{
			SkinnedMeshRenderer skinnedMeshRenderer = gameObject.AddComponent<SkinnedMeshRenderer>();
			skinnedMeshRenderer.rootBone = (this.sourceRenderer as SkinnedMeshRenderer).rootBone;
			skinnedMeshRenderer.bones = (this.sourceRenderer as SkinnedMeshRenderer).bones;
			skinnedMeshRenderer.material = m;
			material = skinnedMeshRenderer.material;
			skinnedMeshRenderer.sharedMesh = this.mesh_1;
		}
		return material;
	}

	// Token: 0x06004CDB RID: 19675 RVA: 0x003B4354 File Offset: 0x003B2554
	public void method_5()
	{
		foreach (object obj in base.transform)
		{
			UnityEngine.Object.Destroy((obj as Transform).gameObject);
		}
		this.sourceRenderer.enabled = false;
		if (this.useOpaquePass)
		{
			this.material_0 = this.method_4(this.material_0);
		}
		this.material_1 = this.method_4(this.material_1);
		this.material_2 = this.method_4(this.material_2);
	}

	// Token: 0x06004CDC RID: 19676 RVA: 0x003B43FC File Offset: 0x003B25FC
	public void OnValidate()
	{
		if (this.mode == HairRenderer.Mode.DynamicRadialDistance)
		{
			Debug.LogWarning("DynamicRadialDistance is not really supported. Falling back to StaticHeightBased. (change code if you really want to try this)");
			this.mode = HairRenderer.Mode.StaticHeightBased;
		}
		if (this.mesh_0)
		{
			this.sortDistanceScale = Mathf.Clamp01(this.sortDistanceScale);
			this.opaqueAlphaRef = Mathf.Clamp(this.opaqueAlphaRef, 0f, 1.001f);
			this.frontBackAlphaRef = Mathf.Clamp(this.frontBackAlphaRef, 0f, 1.001f);
			this.method_2();
			this.method_3();
			this.method_5();
		}
	}

	// Token: 0x06004CDD RID: 19677 RVA: 0x003B448C File Offset: 0x003B268C
	public void LateUpdate()
	{
		if (!(Camera.current == null))
		{
			if (this.mode == HairRenderer.Mode.DynamicRadialDistance)
			{
				Vector3 position = Camera.current.transform.position;
				Vector3 direction = this.headShell.transform.position - position;
				Ray ray = new Ray(position, direction);
				RaycastHit raycastHit;
				if (this.headShell.GetComponent<SphereCollider>().Raycast(ray, out raycastHit, direction.magnitude))
				{
					this.class690_0.SortIndices(base.transform.InverseTransformPoint(raycastHit.point), this.int_0, this.sortDistanceScale);
					Debug.DrawLine(position, raycastHit.point, Color.red, 3f);
					this.mesh_1.triangles = this.int_0;
					this.mesh_1.colors = this.class690_0.staticPatchColors;
					return;
				}
				Debug.LogWarning("Failed to find head ray.. inside shell?");
				return;
			}
		}
	}

	// Token: 0x04004440 RID: 17472
	public Renderer sourceRenderer;

	// Token: 0x04004441 RID: 17473
	public HairRenderer.Mode mode = HairRenderer.Mode.StaticHeightBased;

	// Token: 0x04004442 RID: 17474
	public bool useOpaquePass = true;

	// Token: 0x04004443 RID: 17475
	public float opaqueAlphaRef = 0.8f;

	// Token: 0x04004444 RID: 17476
	public bool frontWriteDepth;

	// Token: 0x04004445 RID: 17477
	public float frontBackAlphaRef = 0.01f;

	// Token: 0x04004446 RID: 17478
	public HairRenderer.DebugMode debugMode;

	// Token: 0x04004447 RID: 17479
	[HideInInspector]
	public Transform[] headSpheres;

	// Token: 0x04004448 RID: 17480
	[HideInInspector]
	public Transform headShell;

	// Token: 0x04004449 RID: 17481
	[HideInInspector]
	public float sortDistanceScale = 1f;

	// Token: 0x0400444A RID: 17482
	private Mesh mesh_0;

	// Token: 0x0400444B RID: 17483
	private Mesh mesh_1;

	// Token: 0x0400444C RID: 17484
	private int[] int_0;

	// Token: 0x0400444D RID: 17485
	private MeshFilter meshFilter_0;

	// Token: 0x0400444E RID: 17486
	private HairRenderer.Class690 class690_0;

	// Token: 0x0400444F RID: 17487
	private Material material_0;

	// Token: 0x04004450 RID: 17488
	private Material material_1;

	// Token: 0x04004451 RID: 17489
	private Material material_2;

	// Token: 0x04004452 RID: 17490
	private static readonly int int_1 = Shader.PropertyToID("_SrcBlend");

	// Token: 0x04004453 RID: 17491
	private static readonly int int_2 = Shader.PropertyToID("_DstBlend");

	// Token: 0x04004454 RID: 17492
	private static readonly int int_3 = Shader.PropertyToID("_ZWrite");

	// Token: 0x04004455 RID: 17493
	private static readonly int int_4 = Shader.PropertyToID("_ZTest");

	// Token: 0x04004456 RID: 17494
	private static readonly int int_5 = Shader.PropertyToID("_Cull");

	// Token: 0x04004457 RID: 17495
	private static readonly int int_6 = Shader.PropertyToID("_Cutoff");

	// Token: 0x020025CE RID: 9678
	public enum DebugMode
	{
		// Token: 0x0400DE18 RID: 56856
		DBG_NONE,
		// Token: 0x0400DE19 RID: 56857
		DBG_OCCLUSION,
		// Token: 0x0400DE1A RID: 56858
		DBG_GRAYMASK,
		// Token: 0x0400DE1B RID: 56859
		DBG_MASKEDALBEDO,
		// Token: 0x0400DE1C RID: 56860
		DBG_SPECULAR,
		// Token: 0x0400DE1D RID: 56861
		DBG_LIGHTING,
		// Token: 0x0400DE1E RID: 56862
		DBG_FLOW
	}

	// Token: 0x020025CF RID: 9679
	public enum Mode
	{
		// Token: 0x0400DE20 RID: 56864
		Original,
		// Token: 0x0400DE21 RID: 56865
		StaticHeightBased,
		// Token: 0x0400DE22 RID: 56866
		DynamicRadialDistance
	}

	// Token: 0x020025D0 RID: 9680
	public class Class690
	{
		// Token: 0x06011801 RID: 71681 RVA: 0x00664A1C File Offset: 0x00662C1C
		public Class690(Vector3[] vertices, Vector2[] uvs, Color[] colors, int[] indices, Transform space, Transform[] spheres)
		{
			this.Vector3_0 = vertices;
			this.Vector2_0 = uvs;
			this.Color_0 = colors;
			List<HairRenderer.Class690.Class692> list = new List<HairRenderer.Class690.Class692>();
			list.Add(new HairRenderer.Class690.Class692(this, new HairRenderer.Class690.Class691(indices[0], indices[1], indices[2])));
			HairRenderer.Class690.Class692 @class = list[0];
			int i = 3;
			int num = indices.Length;
			while (i < num)
			{
				HairRenderer.Class690.Class692 class2 = new HairRenderer.Class690.Class692(this, new HairRenderer.Class690.Class691(indices[i], indices[i + 1], indices[i + 2]));
				if (!@class.Merge(class2))
				{
					list.Add(class2);
					@class = class2;
				}
				i += 3;
			}
			this.staticPatchColors = new Color[vertices.Length];
			List<int> list2 = new List<int>();
			int num2 = 0;
			foreach (HairRenderer.Class690.Class692 class3 in list)
			{
				foreach (HairRenderer.Class690.Class691 class4 in class3.triangles)
				{
					list2.Add(class4.i0);
					list2.Add(class4.i1);
					list2.Add(class4.i2);
				}
				num2++;
			}
			this.staticPatchIndices = list2.ToArray();
			this.Uint_0 = new uint[list.Count];
			this.Struct162_0 = new HairRenderer.Class690.Struct162[list.Count];
			int j = 0;
			int count = list.Count;
			while (j < count)
			{
				HairRenderer.Class690.Class692 class5 = list[j];
				Vector3 vector = Vector3.zero;
				float num3 = float.MaxValue;
				foreach (int num4 in class5.indices)
				{
					Vector3 vector2 = vertices[num4];
					vector += vector2;
					num3 = Mathf.Min(num3, space.TransformPoint(vector2).y - space.position.y);
				}
				vector /= (float)class5.indices.Count;
				int[] array = new int[class5.triangles.Count * 3];
				int num5 = 0;
				foreach (HairRenderer.Class690.Class691 class6 in class5.triangles)
				{
					array[num5++] = class6.i0;
					array[num5++] = class6.i1;
					array[num5++] = class6.i2;
				}
				this.Struct162_0[j] = new HairRenderer.Class690.Struct162(array, vector, num3);
				j++;
			}
		}

		// Token: 0x06011802 RID: 71682 RVA: 0x00664D0C File Offset: 0x00662F0C
		public void method_0(int patchCount, int patchIdx, int offset, int[] indices)
		{
			float num = Mathf.Ceil((float)patchCount / 3f);
			float num2 = 2f * num;
			float num3 = (float)patchIdx;
			Color color = default(Color);
			if (num3 <= num)
			{
				color.r = Mathf.Clamp01(num3 / num);
			}
			else if (num3 - num <= num)
			{
				color.g = Mathf.Clamp01((num3 - num) / num);
			}
			else
			{
				color.b = Mathf.Clamp01((num3 - num2) / num);
			}
			if (indices != null)
			{
				int i = 0;
				int num4 = indices.Length;
				while (i < num4)
				{
					this.staticPatchColors[indices[i]] = color;
					i++;
				}
				return;
			}
			this.staticPatchColors[offset] = color;
		}

		// Token: 0x06011803 RID: 71683 RVA: 0x00664DB4 File Offset: 0x00662FB4
		public void BuildNormalizedPatches()
		{
			int i = 0;
			int num = this.Struct162_0.Length;
			while (i < num)
			{
				int[] indices = this.Struct162_0[i].indices;
				float num2 = 1f;
				float num3 = 0f;
				int j = 0;
				int num4 = indices.Length;
				while (j < num4)
				{
					Vector2 vector = this.Vector2_0[indices[j]];
					num2 = Mathf.Min(num2, vector.y);
					num3 = Mathf.Max(num3, vector.y);
					j++;
				}
				float num5 = 1f / (num3 - num2);
				float num6 = num2;
				int k = 0;
				int num7 = indices.Length;
				while (k < num7)
				{
					int num8 = indices[k];
					float num9 = Mathf.Clamp01((this.Vector2_0[num8].y - num6) * num5);
					float num10 = num9 * num9;
					float num11 = num10 * num9;
					float a = (this.Color_0.Length != 0) ? this.Color_0[num8].a : 1f;
					this.staticPatchColors[num8] = new Color(1f - num9, 1f - num10, 1f - num11, a);
					k++;
				}
				i++;
			}
		}

		// Token: 0x06011804 RID: 71684 RVA: 0x00664EF0 File Offset: 0x006630F0
		public void SortIndices(Vector3 eye, int[] indices, float distScale)
		{
			int i = 0;
			int num = this.Uint_0.Length;
			while (i < num)
			{
				HairRenderer.Class690.Struct162 @struct = this.Struct162_0[i];
				int num2 = Mathf.RoundToInt(Mathf.Clamp((@struct.layer + Vector3.SqrMagnitude(eye - @struct.centroid) * distScale) * 100f, 0f, 1048575f));
				this.Uint_0[i] = (uint)((num2 & 1048575) << 20 | (i & 4095));
				i++;
			}
			Array.Sort<uint>(this.Uint_0);
			int j = 0;
			int num3 = this.Uint_0.Length;
			int num4 = 0;
			while (j < num3)
			{
				uint num5 = this.Uint_0[j] & 4095U;
				int[] indices2 = this.Struct162_0[(int)num5].indices;
				Array.Copy(indices2, 0, indices, num4, indices2.Length);
				num4 += indices2.Length;
				j++;
			}
		}

		// Token: 0x0400DE23 RID: 56867
		[NonSerialized]
		public Vector3[] Vector3_0;

		// Token: 0x0400DE24 RID: 56868
		[NonSerialized]
		public Vector2[] Vector2_0;

		// Token: 0x0400DE25 RID: 56869
		[NonSerialized]
		public Color[] Color_0;

		// Token: 0x0400DE26 RID: 56870
		[NonSerialized]
		public HairRenderer.Class690.Struct162[] Struct162_0;

		// Token: 0x0400DE27 RID: 56871
		[NonSerialized]
		public uint[] Uint_0;

		// Token: 0x0400DE28 RID: 56872
		public Color[] staticPatchColors;

		// Token: 0x0400DE29 RID: 56873
		public int[] staticPatchIndices;

		// Token: 0x0200394D RID: 14669
		public class Class691
		{
			// Token: 0x06015A4D RID: 88653 RVA: 0x00263A6A File Offset: 0x00261C6A
			public Class691(int i0, int i1, int i2)
			{
				this.i0 = i0;
				this.i1 = i1;
				this.i2 = i2;
			}

			// Token: 0x040126EF RID: 75503
			public int i0;

			// Token: 0x040126F0 RID: 75504
			public int i1;

			// Token: 0x040126F1 RID: 75505
			public int i2;
		}

		// Token: 0x0200394E RID: 14670
		public class Class692
		{
			// Token: 0x06015A4E RID: 88654 RVA: 0x00263A87 File Offset: 0x00261C87
			public Class692(HairRenderer.Class690 owner, HairRenderer.Class690.Class691 t)
			{
				this.owner = owner;
				this.indices = new HashSet<int>();
				this.triangles = new HashSet<HairRenderer.Class690.Class691>();
				if (t != null)
				{
					this.AddTriangle(t);
				}
			}

			// Token: 0x06015A4F RID: 88655 RVA: 0x00722730 File Offset: 0x00720930
			public bool AddTriangle(HairRenderer.Class690.Class691 t)
			{
				if (this.triangles.Contains(t))
				{
					return false;
				}
				this.triangles.Add(t);
				this.indices.Add(t.i0);
				this.indices.Add(t.i1);
				this.indices.Add(t.i2);
				return true;
			}

			// Token: 0x06015A50 RID: 88656 RVA: 0x00722794 File Offset: 0x00720994
			public bool Merge(HairRenderer.Class690.Class692 p)
			{
				int num = 0;
				foreach (int num2 in p.indices)
				{
					if (this.indices.Contains(num2))
					{
						if (++num >= 1)
						{
							break;
						}
					}
					else
					{
						Vector3 a = this.owner.Vector3_0[num2];
						foreach (int num3 in this.indices)
						{
							Vector3 b = this.owner.Vector3_0[num3];
							if (Vector3.SqrMagnitude(a - b) <= 1.0000001E-06f && ++num >= 1)
							{
								goto IL_CB;
							}
						}
					}
				}
				IL_CB:
				if (num >= 1)
				{
					foreach (HairRenderer.Class690.Class691 t in p.triangles)
					{
						this.AddTriangle(t);
					}
					return true;
				}
				return false;
			}

			// Token: 0x040126F2 RID: 75506
			public HairRenderer.Class690 owner;

			// Token: 0x040126F3 RID: 75507
			public HashSet<int> indices;

			// Token: 0x040126F4 RID: 75508
			public HashSet<HairRenderer.Class690.Class691> triangles;
		}

		// Token: 0x0200394F RID: 14671
		public struct Struct162
		{
			// Token: 0x06015A51 RID: 88657 RVA: 0x00263AB7 File Offset: 0x00261CB7
			public Struct162(int[] i, Vector3 c, float l)
			{
				this.indices = i;
				this.centroid = c;
				this.layer = l;
			}

			// Token: 0x040126F5 RID: 75509
			public Vector3 centroid;

			// Token: 0x040126F6 RID: 75510
			public float layer;

			// Token: 0x040126F7 RID: 75511
			public int[] indices;
		}
	}
}
