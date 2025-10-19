using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020008E5 RID: 2277
public class SpeedTreeTerrainProcessor : MonoBehaviour
{
	// Token: 0x060049BD RID: 18877 RVA: 0x003A1B4C File Offset: 0x0039FD4C
	public void OnDrawGizmosSelected()
	{
		if (this.Terrain == null)
		{
			return;
		}
		Vector3 size = this.Terrain.terrainData.size;
		int num = (int)(size.x / this.CellSize);
		int num2 = (int)(size.z / this.CellSize);
		Vector2 vector = new Vector2(size.x / (float)num, size.z / (float)num2);
		Vector3 position = this.Terrain.GetPosition();
		Vector3 vector2 = position + size;
		Gizmos.color = Color.red;
		float num3 = position.x;
		for (int i = 0; i < num; i++)
		{
			Gizmos.DrawLine(new Vector3(num3, position.y, position.z), new Vector3(num3, position.y, vector2.z));
			num3 += vector.x;
		}
		float num4 = position.z;
		for (int j = 0; j < num; j++)
		{
			Gizmos.DrawLine(new Vector3(position.x, position.y, num4), new Vector3(vector2.x, position.y, num4));
			num4 += vector.y;
		}
	}

	// Token: 0x060049BE RID: 18878 RVA: 0x003A1C78 File Offset: 0x0039FE78
	public static LODGroup[,][] smethod_0(Terrain terrain, IEnumerable<LODGroup> lodGroups, float cellSize)
	{
		Vector3 size = terrain.terrainData.size;
		int num = (int)(size.x / cellSize);
		int num2 = (int)(size.z / cellSize);
		Vector2 vector = new Vector2(size.x / (float)num, size.z / (float)num2);
		Vector2 vector2 = new Vector2(1f / vector.x, 1f / vector.y);
		List<LODGroup>[,] array = new List<LODGroup>[num, num2];
		foreach (LODGroup lodgroup in lodGroups)
		{
			Vector3 localPosition = lodgroup.transform.localPosition;
			int num3 = (int)(localPosition.x * vector2.x);
			int num4 = (int)(localPosition.z * vector2.y);
			List<LODGroup> list;
			if ((list = array[num3, num4]) == null)
			{
				list = (array[num3, num4] = new List<LODGroup>());
			}
			list.Add(lodgroup);
		}
		LODGroup[,][] array2 = new LODGroup[num, num2][];
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				if (array[j, i] != null)
				{
					array2[j, i] = array[j, i].ToArray();
				}
			}
		}
		return array2;
	}

	// Token: 0x060049BF RID: 18879 RVA: 0x003A1DCC File Offset: 0x0039FFCC
	public static Dictionary<int, SpeedTreeTerrainProcessor.Class652> smethod_1(IEnumerable<LODGroup> lodGroups)
	{
		Dictionary<int, SpeedTreeTerrainProcessor.Class652> dictionary = new Dictionary<int, SpeedTreeTerrainProcessor.Class652>();
		foreach (LODGroup lodGroup in lodGroups)
		{
			int key = SpeedTreeTerrainProcessor.smethod_8(lodGroup);
			if (!dictionary.ContainsKey(key))
			{
				dictionary.Add(key, new SpeedTreeTerrainProcessor.Class652(lodGroup));
			}
		}
		return dictionary;
	}

	// Token: 0x060049C0 RID: 18880 RVA: 0x001A8EE6 File Offset: 0x001A70E6
	public static void UpdateTreesInteractiveParts(Terrain terrain)
	{
		Debug.LogWarning("UpdateAllTreesInteractiveParts is obsolete!");
	}

	// Token: 0x060049C1 RID: 18881 RVA: 0x003A1E34 File Offset: 0x003A0034
	public static void smethod_2(Terrain terrain, Transform spawnTarget)
	{
		TerrainData terrainData = terrain.terrainData;
		TreePrototype[] treePrototypes = terrainData.treePrototypes;
		TreeInstance[] treeInstances = terrainData.treeInstances;
		Vector3 size = terrainData.size;
		Vector3 position = terrain.GetPosition();
		foreach (TreeInstance treeInstance in treeInstances)
		{
			GameObject prefab = treePrototypes[treeInstance.prototypeIndex].prefab;
			Vector3 position2 = Vector3.Scale(treeInstance.position, size) + position;
			Quaternion rotation = Quaternion.AngleAxis(treeInstance.rotation * 57.29578f, Vector3.up);
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab, position2, rotation);
			gameObject.transform.localScale = Vector3.one * treeInstance.heightScale;
			gameObject.transform.parent = spawnTarget;
		}
	}

	// Token: 0x060049C2 RID: 18882 RVA: 0x003A1EF4 File Offset: 0x003A00F4
	public static Dictionary<int, List<LODGroup>> smethod_3(LODGroup[] groups)
	{
		Dictionary<int, List<LODGroup>> dictionary = new Dictionary<int, List<LODGroup>>();
		foreach (LODGroup lodgroup in groups)
		{
			int key = SpeedTreeTerrainProcessor.smethod_8(lodgroup);
			List<LODGroup> list;
			if (!dictionary.TryGetValue(key, out list))
			{
				dictionary.Add(key, list = new List<LODGroup>());
			}
			list.Add(lodgroup);
		}
		return dictionary;
	}

	// Token: 0x060049C3 RID: 18883 RVA: 0x003A1F48 File Offset: 0x003A0148
	public void method_0(LODGroup[,][] grid, Dictionary<int, SpeedTreeTerrainProcessor.Class652> prototypes)
	{
		int length = grid.GetLength(0);
		int length2 = grid.GetLength(1);
		for (int i = 0; i < length2; i++)
		{
			for (int j = 0; j < length; j++)
			{
				if (grid[j, i] != null)
				{
					this.method_1(grid[j, i], prototypes, string.Concat(new string[]
					{
						"lod[",
						j.ToString(),
						", ",
						i.ToString(),
						"]"
					}));
				}
			}
		}
	}

	// Token: 0x060049C4 RID: 18884 RVA: 0x003A1FD0 File Offset: 0x003A01D0
	public void method_1(LODGroup[] cellGroups, Dictionary<int, SpeedTreeTerrainProcessor.Class652> prototypes, string name)
	{
		foreach (KeyValuePair<int, List<LODGroup>> keyValuePair in SpeedTreeTerrainProcessor.smethod_3(cellGroups))
		{
			SpeedTreeTerrainProcessor.Class652 prototype = prototypes[keyValuePair.Key];
			List<LODGroup> value = keyValuePair.Value;
			LOD[][] array = new LOD[value.Count][];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = value[i].GetLODs();
			}
			List<Renderer>[] lodsRenderersList = this.method_2(prototype, array);
			foreach (LODGroup lodgroup in value)
			{
				UnityEngine.Object.DestroyImmediate(lodgroup.gameObject);
			}
			this.method_6(lodsRenderersList, prototype, name);
		}
	}

	// Token: 0x060049C5 RID: 18885 RVA: 0x003A20C4 File Offset: 0x003A02C4
	public List<Renderer>[] method_2(SpeedTreeTerrainProcessor.Class652 prototype, LOD[][] lods)
	{
		List<Renderer>[] array = new List<Renderer>[prototype.LodsRenderers.Length];
		for (int i = 0; i < prototype.LodsRenderers.Length; i++)
		{
			array[i] = new List<Renderer>();
			for (int j = 0; j < prototype.LodsRenderers[i].Length; j++)
			{
				SpeedTreeTerrainProcessor.Class653 @class = prototype.LodsRenderers[i][j];
				if (@class.SameRendererLodNum >= 0)
				{
					SpeedTreeTerrainProcessor.smethod_4(array, i, @class);
				}
				else
				{
					switch (@class.Type)
					{
					case SpeedTreeTerrainProcessor.ObjType.SpeedTree:
						this.method_4(array, lods, i, j, @class);
						break;
					case SpeedTreeTerrainProcessor.ObjType.Billboard:
						SpeedTreeTerrainProcessor.smethod_6(array, lods, i, j, @class);
						break;
					case SpeedTreeTerrainProcessor.ObjType.Mesh:
						if (this.CombineOrdinaryMeshes)
						{
							this.method_3(array, lods, i, j, @class);
						}
						break;
					}
				}
			}
		}
		return array;
	}

	// Token: 0x060049C6 RID: 18886 RVA: 0x003A2180 File Offset: 0x003A0380
	public static void smethod_4(List<Renderer>[] lodsRenderersList, int lodNum, SpeedTreeTerrainProcessor.Class653 prototypeRenderer)
	{
		List<Renderer> list = lodsRenderersList[prototypeRenderer.SameRendererLodNum];
		Material y = prototypeRenderer.Materials[0];
		foreach (Renderer renderer in list)
		{
			if (renderer.sharedMaterial == y)
			{
				lodsRenderersList[lodNum].Add(renderer);
			}
		}
	}

	// Token: 0x060049C7 RID: 18887 RVA: 0x003A21F0 File Offset: 0x003A03F0
	public static Mesh smethod_5(MeshFilter[] meshFilters, Vector3 commonPosition)
	{
		CombineInstance[] array = new CombineInstance[meshFilters.Length];
		int num = 0;
		foreach (MeshFilter meshFilter in meshFilters)
		{
			meshFilter.transform.position -= commonPosition;
			array[num++] = new CombineInstance
			{
				mesh = meshFilter.mesh,
				transform = meshFilter.transform.localToWorldMatrix
			};
		}
		Mesh mesh = new Mesh();
		mesh.name = "SpeedTreeTerrainProcessor CombineSimple";
		mesh.CombineMeshes(array, true, true);
		return mesh;
	}

	// Token: 0x060049C8 RID: 18888 RVA: 0x003A2284 File Offset: 0x003A0484
	public void method_3(List<Renderer>[] lodsRenderersList, LOD[][] lods, int lodNum, int rendererNum, SpeedTreeTerrainProcessor.Class653 prototypeRenderer)
	{
		MeshFilter[] array = new MeshFilter[lods.Length];
		for (int i = 0; i < lods.Length; i++)
		{
			LOD[] array2 = lods[i];
			array[i] = array2[lodNum].renderers[rendererNum].GetComponent<MeshFilter>();
		}
		Vector3 vector = Vector3.zero;
		foreach (MeshFilter meshFilter in array)
		{
			vector += meshFilter.transform.position;
		}
		vector /= (float)array.Length;
		Mesh sharedMesh = SpeedTreeTerrainProcessor.smethod_5(array, vector);
		GameObject gameObject = new GameObject("Mesh");
		gameObject.AddComponent<MeshFilter>().sharedMesh = sharedMesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		prototypeRenderer.SetRendererSettings(meshRenderer);
		gameObject.transform.position = vector;
		gameObject.transform.parent = this.Terrain.transform;
		MeshFilter[] array3 = array;
		for (int j = 0; j < array3.Length; j++)
		{
			UnityEngine.Object.Destroy(array3[j].gameObject);
		}
		lodsRenderersList[lodNum].Add(meshRenderer);
	}

	// Token: 0x060049C9 RID: 18889 RVA: 0x003A2388 File Offset: 0x003A0588
	public static void smethod_6(List<Renderer>[] lodsRenderersList, LOD[][] lods, int lodNum, int rendererNum, SpeedTreeTerrainProcessor.Class653 prototypeRenderer)
	{
		for (int i = 0; i < lods.Length; i++)
		{
			Renderer renderer = lods[i][lodNum].renderers[rendererNum];
			renderer.transform.parent = null;
			lodsRenderersList[lodNum].Add(renderer);
		}
	}

	// Token: 0x060049CA RID: 18890 RVA: 0x003A23CC File Offset: 0x003A05CC
	public void method_4(List<Renderer>[] lodsRenderersList, LOD[][] lods, int lodNum, int rendererNum, SpeedTreeTerrainProcessor.Class653 prototypeRenderer)
	{
		LinkedList<MeshFilter> linkedList = new LinkedList<MeshFilter>();
		int num = 0;
		foreach (LOD[] array in lods)
		{
			num += prototypeRenderer.VertexCount;
			if (num > 65535)
			{
				lodsRenderersList[lodNum].Add(this.method_5(linkedList, prototypeRenderer));
				linkedList.Clear();
				num = prototypeRenderer.VertexCount;
			}
			linkedList.AddLast(array[lodNum].renderers[rendererNum].GetComponent<MeshFilter>());
		}
		if (linkedList.Count > 0)
		{
			lodsRenderersList[lodNum].Add(this.method_5(linkedList, prototypeRenderer));
			linkedList.Clear();
		}
	}

	// Token: 0x060049CB RID: 18891 RVA: 0x003A2464 File Offset: 0x003A0664
	public MeshRenderer method_5(LinkedList<MeshFilter> meshFiltersList, SpeedTreeTerrainProcessor.Class653 prototypeRenderer)
	{
		Vector3 vector = Vector3.zero;
		foreach (MeshFilter meshFilter in meshFiltersList)
		{
			vector += meshFilter.transform.position;
		}
		vector /= (float)meshFiltersList.Count;
		Mesh sharedMesh = GClass976.Combine(meshFiltersList, vector, prototypeRenderer.SubMeshCount);
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prototypeRenderer.Prefab);
		gameObject.AddComponent<MeshFilter>().sharedMesh = sharedMesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		prototypeRenderer.SetRendererSettings(meshRenderer);
		gameObject.transform.position = vector;
		gameObject.transform.parent = this.Terrain.transform;
		foreach (MeshFilter meshFilter2 in meshFiltersList)
		{
			UnityEngine.Object.Destroy(meshFilter2.gameObject);
		}
		return meshRenderer;
	}

	// Token: 0x060049CC RID: 18892 RVA: 0x003A256C File Offset: 0x003A076C
	public void method_6(List<Renderer>[] lodsRenderersList, SpeedTreeTerrainProcessor.Class652 prototype, string name)
	{
		Vector3 vector = Vector3.zero;
		int num = 0;
		List<Renderer>[] array = lodsRenderersList;
		for (int i = 0; i < array.Length; i++)
		{
			foreach (Renderer renderer in array[i])
			{
				vector += renderer.transform.position;
				num++;
			}
		}
		vector /= (float)num;
		GameObject gameObject = new GameObject(name);
		LODGroup lodGroup = gameObject.AddComponent<LODGroup>();
		Transform transform = gameObject.transform;
		transform.position = vector;
		transform.SetParent(this.Terrain.transform);
		array = lodsRenderersList;
		for (int i = 0; i < array.Length; i++)
		{
			foreach (Renderer renderer2 in array[i])
			{
				renderer2.transform.SetParent(transform);
			}
		}
		SpeedTreeTerrainProcessor.smethod_7(lodGroup, lodsRenderersList, prototype.CullingRates);
	}

	// Token: 0x060049CD RID: 18893 RVA: 0x003A268C File Offset: 0x003A088C
	public static void smethod_7(LODGroup lodGroup, List<Renderer>[] lodsRenderersList, float[] cullingRates)
	{
		LOD[] array = new LOD[lodsRenderersList.Length];
		for (int i = 0; i < array.Length; i++)
		{
			Renderer[] renderers = lodsRenderersList[i].ToArray();
			array[i] = new LOD(cullingRates[i], renderers);
		}
		lodGroup.SetLODs(array);
		lodGroup.fadeMode = LODFadeMode.CrossFade;
		lodGroup.animateCrossFading = true;
		lodGroup.size *= 0.3f;
	}

	// Token: 0x060049CE RID: 18894 RVA: 0x003A26F0 File Offset: 0x003A08F0
	public static int smethod_8(LODGroup lodGroup)
	{
		MeshFilter componentInChildren = lodGroup.GetComponentInChildren<MeshFilter>();
		if (componentInChildren == null)
		{
			return -1;
		}
		return componentInChildren.sharedMesh.GetInstanceID();
	}

	// Token: 0x04003FA2 RID: 16290
	public Terrain Terrain;

	// Token: 0x04003FA3 RID: 16291
	public Shader SpeedTreeShader;

	// Token: 0x04003FA4 RID: 16292
	public bool SpawnTerrainPrefabs;

	// Token: 0x04003FA5 RID: 16293
	public Transform SpawnTarget;

	// Token: 0x04003FA6 RID: 16294
	public bool CombineOrdinaryMeshes;

	// Token: 0x04003FA7 RID: 16295
	public float CellSize = 50f;

	// Token: 0x0200259B RID: 9627
	public class Class652
	{
		// Token: 0x06011760 RID: 71520 RVA: 0x00662FEC File Offset: 0x006611EC
		public Class652(LODGroup lodGroup)
		{
			LOD[] lods = lodGroup.GetLODs();
			this.CullingRates = SpeedTreeTerrainProcessor.Class652.smethod_0(lods);
			this.LodsRenderers = SpeedTreeTerrainProcessor.Class652.smethod_1(lods);
			SpeedTreeTerrainProcessor.Class652.smethod_2(this.LodsRenderers, lods);
		}

		// Token: 0x06011761 RID: 71521 RVA: 0x0066302C File Offset: 0x0066122C
		public static float[] smethod_0(LOD[] lods)
		{
			float[] array = new float[lods.Length];
			for (int i = 0; i < lods.Length; i++)
			{
				array[i] = lods[i].screenRelativeTransitionHeight;
			}
			return array;
		}

		// Token: 0x06011762 RID: 71522 RVA: 0x00663060 File Offset: 0x00661260
		public static SpeedTreeTerrainProcessor.Class653[][] smethod_1(LOD[] lods)
		{
			SpeedTreeTerrainProcessor.Class653[][] array = new SpeedTreeTerrainProcessor.Class653[lods.Length][];
			for (int i = 0; i < lods.Length; i++)
			{
				LOD lod = lods[i];
				array[i] = new SpeedTreeTerrainProcessor.Class653[lod.renderers.Length];
				for (int j = 0; j < lod.renderers.Length; j++)
				{
					array[i][j] = new SpeedTreeTerrainProcessor.Class653(lod.renderers[j]);
				}
			}
			return array;
		}

		// Token: 0x06011763 RID: 71523 RVA: 0x006630C4 File Offset: 0x006612C4
		public static void smethod_2(SpeedTreeTerrainProcessor.Class653[][] lodsRenderers, LOD[] lods)
		{
			Dictionary<Renderer, int> dictionary = new Dictionary<Renderer, int>();
			for (int i = 0; i < lods.Length; i++)
			{
				LOD lod = lods[i];
				for (int j = 0; j < lod.renderers.Length; j++)
				{
					int sameRendererLodNum;
					if (dictionary.TryGetValue(lod.renderers[j], out sameRendererLodNum))
					{
						lodsRenderers[i][j].SameRendererLodNum = sameRendererLodNum;
					}
					else
					{
						dictionary.Add(lod.renderers[j], i);
					}
				}
			}
		}

		// Token: 0x0400DD66 RID: 56678
		public SpeedTreeTerrainProcessor.Class653[][] LodsRenderers;

		// Token: 0x0400DD67 RID: 56679
		public float[] CullingRates;
	}

	// Token: 0x0200259C RID: 9628
	public class Class653
	{
		// Token: 0x06011764 RID: 71524 RVA: 0x00663130 File Offset: 0x00661330
		public Class653(Renderer renderer)
		{
			MeshFilter component = renderer.GetComponent<MeshFilter>();
			this.Prefab = SpeedTreeTerrainProcessor.Class653.smethod_0(renderer);
			if (component == null)
			{
				this.Type = SpeedTreeTerrainProcessor.ObjType.Billboard;
				return;
			}
			Mesh sharedMesh = component.sharedMesh;
			this.VertexCount = sharedMesh.vertexCount;
			this.SubMeshCount = sharedMesh.subMeshCount;
			this.Materials = renderer.materials;
			this.method_0(renderer);
			this.Type = (this.Materials[0].shader.name.Contains("SpeedTree") ? SpeedTreeTerrainProcessor.ObjType.SpeedTree : SpeedTreeTerrainProcessor.ObjType.Mesh);
			if (this.Type == SpeedTreeTerrainProcessor.ObjType.SpeedTree)
			{
				Material[] materials = this.Materials;
				for (int i = 0; i < materials.Length; i++)
				{
					materials[i].shader = GClass976.SpeedTreeShader;
				}
			}
		}

		// Token: 0x06011765 RID: 71525 RVA: 0x00235772 File Offset: 0x00233972
		public void method_0(Renderer renderer)
		{
			this.ShadowCastingMode_0 = renderer.shadowCastingMode;
			this.Bool_0 = renderer.receiveShadows;
			this.LightProbeUsage_0 = renderer.lightProbeUsage;
			this.ReflectionProbeUsage_0 = renderer.reflectionProbeUsage;
		}

		// Token: 0x06011766 RID: 71526 RVA: 0x002357A4 File Offset: 0x002339A4
		public void SetRendererSettings(Renderer renderer)
		{
			renderer.sharedMaterials = this.Materials;
			renderer.shadowCastingMode = this.ShadowCastingMode_0;
			renderer.receiveShadows = this.Bool_0;
			renderer.lightProbeUsage = this.LightProbeUsage_0;
			renderer.reflectionProbeUsage = this.ReflectionProbeUsage_0;
		}

		// Token: 0x06011767 RID: 71527 RVA: 0x006631F4 File Offset: 0x006613F4
		public static GameObject smethod_0(Renderer renderer)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(renderer.gameObject);
			foreach (Component component in gameObject.GetComponents<Component>())
			{
				if (!(component is Transform) && !(component is Tree))
				{
					UnityEngine.Object.DestroyImmediate(component);
				}
			}
			return gameObject;
		}

		// Token: 0x0400DD68 RID: 56680
		public int VertexCount;

		// Token: 0x0400DD69 RID: 56681
		public int SubMeshCount;

		// Token: 0x0400DD6A RID: 56682
		public GameObject Prefab;

		// Token: 0x0400DD6B RID: 56683
		public SpeedTreeTerrainProcessor.ObjType Type;

		// Token: 0x0400DD6C RID: 56684
		public int SameRendererLodNum = -1;

		// Token: 0x0400DD6D RID: 56685
		public Material[] Materials;

		// Token: 0x0400DD6E RID: 56686
		[NonSerialized]
		public ShadowCastingMode ShadowCastingMode_0;

		// Token: 0x0400DD6F RID: 56687
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0400DD70 RID: 56688
		[NonSerialized]
		public LightProbeUsage LightProbeUsage_0;

		// Token: 0x0400DD71 RID: 56689
		[NonSerialized]
		public ReflectionProbeUsage ReflectionProbeUsage_0;
	}

	// Token: 0x0200259D RID: 9629
	public enum ObjType
	{
		// Token: 0x0400DD73 RID: 56691
		SpeedTree,
		// Token: 0x0400DD74 RID: 56692
		Billboard,
		// Token: 0x0400DD75 RID: 56693
		Mesh
	}
}
