using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using EFT.Interactive;
using Koenigz.PerfectCulling;
using Koenigz.PerfectCulling.EFT;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Token: 0x02000BCD RID: 3021
public abstract class GClass1228
{
	// Token: 0x06005E15 RID: 24085 RVA: 0x001B6F0A File Offset: 0x001B510A
	public static void SetActiveScene(GameObject obj)
	{
		SceneManager.SetActiveScene(obj.scene);
	}

	// Token: 0x06005E16 RID: 24086 RVA: 0x003F75C8 File Offset: 0x003F57C8
	public static GClass877.GStruct59[] PrepareNativeMeshRendererData(List<Renderer> inputRenderers, Dictionary<Renderer, int> groupMappingDict)
	{
		Dictionary<Mesh, List<Renderer>> dictionary = new Dictionary<Mesh, List<Renderer>>();
		foreach (Renderer renderer in inputRenderers)
		{
			MeshFilter component = renderer.GetComponent<MeshFilter>();
			if (!(component == null) && !(component.sharedMesh == null))
			{
				List<Renderer> list;
				if (dictionary.TryGetValue(component.sharedMesh, out list))
				{
					list.Add(renderer);
				}
				else
				{
					dictionary.Add(component.sharedMesh, new List<Renderer>
					{
						renderer
					});
				}
			}
		}
		List<GClass877.GStruct59> list2 = new List<GClass877.GStruct59>();
		foreach (KeyValuePair<Mesh, List<Renderer>> keyValuePair in dictionary)
		{
			List<Renderer> value = keyValuePair.Value;
			Mesh key = keyValuePair.Key;
			Vector3[] vertices = key.vertices;
			int[] indices = key.GetIndices(0);
			Color[] colors = key.colors;
			GClass877.GStruct57 meshData = new GClass877.GStruct57
			{
				vertCount = vertices.Length,
				verts = vertices,
				indCount = indices.Length,
				indices = indices,
				colorCount = colors.Length,
				colors = colors
			};
			List<GClass877.GStruct58> list3 = new List<GClass877.GStruct58>(value.Count);
			List<int> list4 = new List<int>();
			foreach (Renderer renderer2 in value)
			{
				Matrix4x4 localToWorldMatrix = renderer2.localToWorldMatrix;
				Bounds bounds = renderer2.bounds;
				GClass877.GStruct58 item = new GClass877.GStruct58
				{
					boundsCenter = bounds.center,
					boundsSize = bounds.size,
					mat4x4 = localToWorldMatrix
				};
				list3.Add(item);
				list4.Add(0);
			}
			GClass877.GStruct59 item2 = new GClass877.GStruct59
			{
				meshData = meshData,
				transformations = list3.ToArray(),
				transformationCount = list3.Count,
				renderMode = 0
			};
			list2.Add(item2);
		}
		return list2.ToArray();
	}

	// Token: 0x06005E17 RID: 24087 RVA: 0x003F7824 File Offset: 0x003F5A24
	public static GameObject CreateLightProxy(PerfectCullingBakeGroup light, Material replacementMaterial, Color c, Transform root = null)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		gameObject.transform.localScale = light.lightBakeSize * Vector3.one;
		gameObject.transform.position = light.lightBakePosition;
		UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<Collider>());
		gameObject.name = light.cullingLightObjects[0].gameObject.name;
		if (root != null)
		{
			gameObject.transform.SetParent(root.transform, true);
		}
		MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		c.a = 150f;
		materialPropertyBlock.SetColor("_Color", c);
		component.SetPropertyBlock(materialPropertyBlock);
		component.sharedMaterial = replacementMaterial;
		return gameObject;
	}

	// Token: 0x06005E18 RID: 24088 RVA: 0x003F78D4 File Offset: 0x003F5AD4
	public static GameObject CreateLightProxy(Light light, Material replacementMaterial, Color c, Transform root = null)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		gameObject.transform.localScale = light.range * Vector3.one;
		gameObject.transform.position = light.transform.position;
		gameObject.transform.rotation = light.transform.rotation;
		gameObject.name = light.gameObject.name;
		if (root != null)
		{
			gameObject.transform.SetParent(root.transform, true);
		}
		MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		c.a = 50f;
		materialPropertyBlock.SetColor("_Color", c);
		component.SetPropertyBlock(materialPropertyBlock);
		component.sharedMaterial = replacementMaterial;
		return gameObject;
	}

	// Token: 0x06005E19 RID: 24089 RVA: 0x001B6F18 File Offset: 0x001B5118
	public static string GetEditorCullingDataFolder(Scene scene)
	{
		return Path.GetDirectoryName(scene.path) + "\\Culling_Data";
	}

	// Token: 0x06005E1A RID: 24090 RVA: 0x003F7990 File Offset: 0x003F5B90
	public static void CreateCullingDataFolder(GameObject cullingVolume)
	{
		string editorCullingDataFolder = GClass1228.GetEditorCullingDataFolder(cullingVolume.gameObject.scene);
		if (!Directory.Exists(editorCullingDataFolder))
		{
			Directory.CreateDirectory(editorCullingDataFolder);
		}
	}

	// Token: 0x06005E1B RID: 24091 RVA: 0x003F79C0 File Offset: 0x003F5BC0
	public static List<Vector3> GenerateOffsets(int numOffsetsByAxis, Vector3 cellSize)
	{
		List<Vector3> list = new List<Vector3>();
		for (int i = -numOffsetsByAxis; i <= numOffsetsByAxis; i++)
		{
			for (int j = -numOffsetsByAxis; j <= numOffsetsByAxis; j++)
			{
				for (int k = -numOffsetsByAxis; k <= numOffsetsByAxis; k++)
				{
					list.Add(new Vector3((float)i * cellSize.x, (float)j * cellSize.y, (float)k * cellSize.z));
				}
			}
		}
		return list;
	}

	// Token: 0x06005E1C RID: 24092 RVA: 0x001B6F30 File Offset: 0x001B5130
	public static uint FromString(string str)
	{
		return GClass1228.FromBytes(Encoding.ASCII.GetBytes(str));
	}

	// Token: 0x06005E1D RID: 24093 RVA: 0x001B6F42 File Offset: 0x001B5142
	public static uint FromBytes(byte[] data)
	{
		return GClass1228.FromBytes(data, 0U);
	}

	// Token: 0x06005E1E RID: 24094 RVA: 0x003F7A24 File Offset: 0x003F5C24
	public static uint FromBytes(byte[] data, uint seed)
	{
		uint num = seed;
		foreach (byte b in data)
		{
			num += (uint)b;
			num += num << 10;
			num ^= num >> 6;
		}
		num += num << 3;
		num ^= num >> 11;
		return num + (num << 15);
	}

	// Token: 0x06005E1F RID: 24095 RVA: 0x001B6F4B File Offset: 0x001B514B
	public static long HashString(string str)
	{
		return (long)GClass1228.FromString64(str);
	}

	// Token: 0x06005E20 RID: 24096 RVA: 0x001B6F53 File Offset: 0x001B5153
	public static int HashStringInt32(string str)
	{
		return (int)GClass1228.FromString(str);
	}

	// Token: 0x06005E21 RID: 24097 RVA: 0x001B6F5B File Offset: 0x001B515B
	public static ulong FromString64(string str)
	{
		return GClass1228.FromBytes64(Encoding.ASCII.GetBytes(str));
	}

	// Token: 0x06005E22 RID: 24098 RVA: 0x003F7A70 File Offset: 0x003F5C70
	public static ulong FromBytes64(byte[] data)
	{
		uint num = GClass1228.FromBytes(data, 0U);
		uint num2 = GClass1228.FromBytes(data, num);
		return ((ulong)num << 32) + (ulong)num2;
	}

	// Token: 0x06005E23 RID: 24099 RVA: 0x003F7A98 File Offset: 0x003F5C98
	public static Vector3 Snap(Vector3 p, float s)
	{
		Vector3 result;
		result.x = (float)((int)(p.x / s)) * s;
		result.y = (float)((int)(p.y / s)) * s;
		result.z = (float)((int)(p.z / s)) * s;
		return result;
	}

	// Token: 0x06005E24 RID: 24100 RVA: 0x003F7AE0 File Offset: 0x003F5CE0
	public static bool ContainsTransparentMaterial(Material[] sharedMaterials)
	{
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			if (GClass1228.IsMaterialTransparent(sharedMaterials[i]))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005E25 RID: 24101 RVA: 0x003F7B0C File Offset: 0x003F5D0C
	public static List<T> GetByTypeInActiveScene<T>() where T : Component
	{
		int buildIndex = SceneManager.GetActiveScene().buildIndex;
		List<T> list = new List<T>();
		foreach (T t in UnityEngine.Object.FindObjectsOfType<T>())
		{
			if (t.gameObject.scene.buildIndex == buildIndex)
			{
				list.Add(t);
			}
		}
		return list;
	}

	// Token: 0x06005E26 RID: 24102 RVA: 0x003F7B74 File Offset: 0x003F5D74
	public static T ContainsComponentOnParentInHierarchy<T>(Transform obj) where T : Component
	{
		Transform parent = obj.parent;
		while (parent != null)
		{
			T component = parent.GetComponent<T>();
			if (component != null)
			{
				return component;
			}
			parent = parent.parent;
		}
		return default(T);
	}

	// Token: 0x06005E27 RID: 24103 RVA: 0x003F7BBC File Offset: 0x003F5DBC
	public static bool IsSharedOccluderHierarchy(Transform t)
	{
		MultisceneSharedOccluder multisceneSharedOccluder = GClass1228.ContainsComponentOnParentInHierarchy<MultisceneSharedOccluder>(t);
		return !(multisceneSharedOccluder == null) && (multisceneSharedOccluder.OccludeMode == EOccludeMode.SharedOccludeeOccluder || multisceneSharedOccluder.OccludeMode == EOccludeMode.SharedOccluder);
	}

	// Token: 0x06005E28 RID: 24104 RVA: 0x003F7BF0 File Offset: 0x003F5DF0
	public static bool ContainsComponentInHierarchy(Transform obj, Type[] types, Transform maxTop = null)
	{
		Transform transform = obj;
		while (transform != null)
		{
			foreach (Type type in types)
			{
				if (transform.GetComponent(type) != null)
				{
					return true;
				}
			}
			transform = transform.parent;
			if (maxTop != null && transform == maxTop)
			{
				break;
			}
		}
		return false;
	}

	// Token: 0x06005E29 RID: 24105 RVA: 0x003F7C4C File Offset: 0x003F5E4C
	public static LODGroup TryGetParentLODGroup(Transform source)
	{
		LODGroup lodgroup = null;
		Transform transform = source;
		while (transform != null)
		{
			lodgroup = transform.GetComponent<LODGroup>();
			if (lodgroup != null)
			{
				return lodgroup;
			}
			transform = transform.parent;
		}
		return lodgroup;
	}

	// Token: 0x06005E2A RID: 24106 RVA: 0x003F7C84 File Offset: 0x003F5E84
	public static bool ContainsComponentOnParentInHierarchyEx<T1, T2>(Transform obj, Transform maxTop = null) where T1 : Component where T2 : Component
	{
		Transform transform = obj;
		while (transform != null)
		{
			if (transform.GetComponent<T1>() != null || transform.GetComponent<T2>() != null)
			{
				return true;
			}
			transform = transform.parent;
			if (maxTop != null && transform == maxTop)
			{
				break;
			}
		}
		return false;
	}

	// Token: 0x06005E2B RID: 24107 RVA: 0x001B6F6D File Offset: 0x001B516D
	public static Vector3 GetTransformWorldScale(Transform tr)
	{
		return tr.lossyScale;
	}

	// Token: 0x06005E2C RID: 24108 RVA: 0x003F7CE0 File Offset: 0x003F5EE0
	public static MeshFilter ConvertFromProbuilder(GameObject targetObject, ProBuilderMesh pbMesh)
	{
		GClass1228.Class833 @class = new GClass1228.Class833();
		Debug.Log("using probuilder mesh for " + targetObject.name);
		Mesh mesh = new Mesh();
		mesh.SetVertices(pbMesh.GetVertices(null).Select(new Func<Vertex, Vector3>(GClass1228.Class832.class832_0.method_0)).ToList<Vector3>());
		@class.indices = new List<int>();
		pbMesh.faces.ToList<Face>().ForEach(new Action<Face>(@class.method_0));
		mesh.SetIndices(@class.indices, MeshTopology.Triangles, 0, true, 0);
		mesh.RecalculateBounds();
		mesh.RecalculateNormals();
		MeshFilter meshFilter = targetObject.GetComponent<MeshFilter>();
		if (meshFilter == null)
		{
			meshFilter = targetObject.AddComponent<MeshFilter>();
		}
		meshFilter.sharedMesh = mesh;
		return meshFilter;
	}

	// Token: 0x06005E2D RID: 24109 RVA: 0x003F7DA8 File Offset: 0x003F5FA8
	public static MeshRenderer CloneRenderer(MeshRenderer renderer, Material replacementMaterial)
	{
		GameObject gameObject = new GameObject();
		gameObject.name = renderer.name;
		gameObject.transform.position = renderer.transform.position;
		gameObject.transform.rotation = renderer.transform.rotation;
		gameObject.transform.localScale = GClass1228.GetTransformWorldScale(renderer.transform);
		gameObject.layer = renderer.gameObject.layer;
		renderer.GetComponent<ProBuilderMesh>();
		gameObject.AddComponent<MeshFilter>().sharedMesh = renderer.GetComponent<MeshFilter>().sharedMesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterials = GClass1228.MakeReplacementMaterials(renderer.sharedMaterials.Length, replacementMaterial);
		return meshRenderer;
	}

	// Token: 0x06005E2E RID: 24110 RVA: 0x003F7E50 File Offset: 0x003F6050
	public static Material[] MakeReplacementMaterials(int num, Material replacement)
	{
		Material[] array = new Material[num];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = replacement;
		}
		return array;
	}

	// Token: 0x06005E2F RID: 24111 RVA: 0x003F7E78 File Offset: 0x003F6078
	public static string FormatSeconds(double seconds)
	{
		return TimeSpan.FromSeconds(seconds).ToString("hh\\:mm\\:ss");
	}

	// Token: 0x06005E30 RID: 24112 RVA: 0x003F7E98 File Offset: 0x003F6098
	public static HashSet<PerfectCullingBakeGroup> CreateBakeGroupsForRenderersEFT(List<Renderer> inputRenderers, Func<Renderer, bool> filter, Transform sourceGroup)
	{
		GClass1228.Class834 @class = new GClass1228.Class834();
		@class.filter = filter;
		inputRenderers.RemoveAll(new Predicate<Renderer>(@class.method_0));
		HashSet<Renderer> hashSet = new HashSet<Renderer>(inputRenderers);
		HashSet<LODGroup> hashSet2 = new HashSet<LODGroup>(sourceGroup.GetComponentsInChildren<LODGroup>());
		hashSet2.RemoveWhere(new Predicate<LODGroup>(GClass1228.Class832.class832_0.method_1));
		HashSet<PerfectCullingBakeGroup> hashSet3 = new HashSet<PerfectCullingBakeGroup>(new GClass1213());
		foreach (LODGroup lodgroup in hashSet2)
		{
			HashSet<Renderer> hashSet4 = new HashSet<Renderer>();
			LOD[] lods = lodgroup.GetLODs();
			for (int i = 0; i < lods.Length; i++)
			{
				foreach (Renderer renderer in lods[i].renderers)
				{
					hashSet.Remove(renderer);
					if (renderer == null)
					{
						Debug.LogWarning("Found null renderer in LODGroup: " + lodgroup.name + ". Selecting the LODGroup might remove the invalid renderer(s) for you.", lodgroup.gameObject);
					}
					else if (renderer.enabled && renderer.gameObject.activeInHierarchy && !GClass1228.IsShadowRenderer(renderer))
					{
						if (renderer.HasNullMesh())
						{
							Debug.LogWarning("Null mesh in: " + renderer.name + ".", renderer.gameObject);
						}
						else if (GClass1228.IsValidRendererType(renderer))
						{
							hashSet4.Add(renderer);
						}
					}
				}
			}
			if (hashSet4.Count != 0 && GClass1228.ShouldProcessLODGroup(lodgroup))
			{
				hashSet3.Add(new PerfectCullingBakeGroup
				{
					renderers = hashSet4.ToArray<Renderer>(),
					groupType = PerfectCullingBakeGroup.GroupType.LOD
				});
			}
		}
		foreach (Renderer renderer2 in hashSet)
		{
			if (renderer2 != null && !GClass1228.ContainsComponentInHierarchy(renderer2.transform, GClass1228.IGNORE_TYPES, renderer2.transform) && !GClass1228.IsShadowRenderer(renderer2))
			{
				hashSet3.Add(new PerfectCullingBakeGroup
				{
					renderers = new Renderer[]
					{
						renderer2
					},
					groupType = PerfectCullingBakeGroup.GroupType.Other
				});
			}
		}
		foreach (PerfectCullingBakeGroup perfectCullingBakeGroup in hashSet3)
		{
			if (perfectCullingBakeGroup.ContainsRenderers())
			{
				MultisceneSharedOccluder multisceneSharedOccluder = GClass1228.ContainsComponentOnParentInHierarchy<MultisceneSharedOccluder>(perfectCullingBakeGroup.renderers[0].transform);
				EOccludeMode occludeMode = (multisceneSharedOccluder != null) ? multisceneSharedOccluder.OccludeMode : EOccludeMode.OccludeeOccluder;
				perfectCullingBakeGroup.occludeMode = occludeMode;
			}
		}
		return hashSet3;
	}

	// Token: 0x06005E31 RID: 24113 RVA: 0x003F8198 File Offset: 0x003F6398
	public static void CheckRendererTypes(IEnumerable<Renderer> rends)
	{
		foreach (Renderer renderer in rends)
		{
			if (!GClass1224.SupportedRendererTypes.Contains(renderer.GetType()))
			{
				Debug.LogError("Invalid renderer type " + renderer.GetType().Name, renderer.gameObject);
			}
		}
	}

	// Token: 0x06005E32 RID: 24114 RVA: 0x001B6F75 File Offset: 0x001B5175
	public static bool IsValidRendererType(Renderer r)
	{
		return GClass1224.SupportedRendererTypes.Contains(r.GetType());
	}

	// Token: 0x06005E33 RID: 24115 RVA: 0x003F820C File Offset: 0x003F640C
	public static bool ShouldProcessRenderer(Renderer rend)
	{
		foreach (Type type in GClass1228.IGNORE_TYPES)
		{
			if (rend.GetComponent(type) != null)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06005E34 RID: 24116 RVA: 0x003F8244 File Offset: 0x003F6444
	public static bool ShouldProcessLODGroup(LODGroup lodGroup)
	{
		LOD[] lods = lodGroup.GetLODs();
		for (int i = 0; i < lods.Length; i++)
		{
			foreach (Renderer renderer in lods[i].renderers)
			{
				if (!(renderer == null) && GClass1228.ContainsComponentInHierarchy(renderer.transform, GClass1228.IGNORE_TYPES, lodGroup.transform))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06005E35 RID: 24117 RVA: 0x003F82AC File Offset: 0x003F64AC
	public static bool IsMaterialTransparent(Material mat)
	{
		if (mat == null)
		{
			return false;
		}
		if (PerfectCullingMaterialSettings.IsMaterialForcedTransparent(mat))
		{
			return true;
		}
		if (PerfectCullingMaterialSettings.IsMaterialForcedOpaque(mat))
		{
			return false;
		}
		string text = mat.name.ToLower();
		if (text.Contains("pc_trans"))
		{
			return true;
		}
		if (text.Contains("pc_opaque"))
		{
			return false;
		}
		foreach (string keyword in GClass1228.String_0)
		{
			if (mat.IsKeywordEnabled(keyword))
			{
				return true;
			}
		}
		foreach (Shader y in PerfectCullingResourcesLocator.Instance.ValidTransparentShaders)
		{
			if (mat.shader == y)
			{
				return true;
			}
		}
		return mat.renderQueue >= 2450;
	}

	// Token: 0x06005E36 RID: 24118 RVA: 0x001B6F87 File Offset: 0x001B5187
	public static bool IsDecalRenderer(Renderer renderer)
	{
		return renderer.gameObject.name.ToUpper().Contains("DECAL");
	}

	// Token: 0x06005E37 RID: 24119 RVA: 0x003F8368 File Offset: 0x003F6568
	public static bool IsShadowRenderer(Renderer rend)
	{
		if (rend.shadowCastingMode == ShadowCastingMode.ShadowsOnly)
		{
			return true;
		}
		string text = rend.gameObject.name.ToUpper();
		return text.Contains("SHADOW") || text.Contains("STENCIL");
	}

	// Token: 0x06005E38 RID: 24120 RVA: 0x003F83B0 File Offset: 0x003F65B0
	public static Dictionary<Renderer, int> GetFirstLODs(PerfectCullingCrossSceneGroup group)
	{
		PerfectCullingCrossSceneGroupPreProcess component = group.GetComponent<PerfectCullingCrossSceneGroupPreProcess>();
		PerfectCullingBakeGroup[] array = (component == null) ? group.bakeGroups : component.PrepareRuntimeContent();
		List<Renderer> list = new List<Renderer>();
		Dictionary<Renderer, int> dictionary = new Dictionary<Renderer, int>();
		for (int i = 0; i < array.Length; i++)
		{
			foreach (Renderer renderer in array[i].renderers)
			{
				int num;
				if (renderer == null)
				{
					Debug.LogError("Group contains null renderer " + group.gameObject.name);
				}
				else if (dictionary.TryGetValue(renderer, out num))
				{
					if (i != num)
					{
						Debug.LogError(string.Format("Duplicated renderer {0} (group {1}, current {2}), ignoring", renderer.name, i, num), renderer);
					}
				}
				else if (!GClass1228.IsShadowRenderer(renderer))
				{
					list.Add(renderer);
					dictionary.Add(renderer, i);
				}
			}
		}
		LODGroup[] lodgroups = group.GetLODGroups();
		HashSet<Renderer> hashSet = new HashSet<Renderer>(list);
		HashSet<Renderer> hashSet2 = new HashSet<Renderer>();
		HashSet<Renderer> hashSet3 = new HashSet<Renderer>();
		LODGroup[] array2 = lodgroups;
		for (int j = 0; j < array2.Length; j++)
		{
			LOD[] lods = array2[j].GetLODs();
			for (int k = 0; k < lods.Length; k++)
			{
				foreach (Renderer renderer2 in lods[k].renderers)
				{
					if (!(renderer2 == null) && renderer2.enabled && renderer2.gameObject.activeInHierarchy)
					{
						if (k == 0)
						{
							hashSet2.Add(renderer2);
						}
						else
						{
							hashSet3.Add(renderer2);
						}
					}
					else
					{
						hashSet3.Add(renderer2);
					}
				}
			}
		}
		foreach (Renderer renderer3 in hashSet3)
		{
			if (!hashSet2.Contains(renderer3) && hashSet3.Contains(renderer3) && hashSet.Contains(renderer3))
			{
				dictionary.Remove(renderer3);
			}
		}
		return dictionary;
	}

	// Token: 0x06005E39 RID: 24121 RVA: 0x003F85D8 File Offset: 0x003F67D8
	public static void smethod_0(Renderer rend, Material opaque, Material transparent, GameObject root = null, ICollection<Renderer> outLst = null)
	{
		if (rend.shadowCastingMode == ShadowCastingMode.ShadowsOnly)
		{
			return;
		}
		if (rend != null && rend is MeshRenderer)
		{
			MeshRenderer item = GClass1228.CloneRenderer(rend as MeshRenderer, opaque);
			outLst.Add(item);
		}
	}

	// Token: 0x06005E3A RID: 24122 RVA: 0x003F8618 File Offset: 0x003F6818
	public static List<Renderer> smethod_1(LODGroup original, Material opaque, Material transparent, GameObject root = null)
	{
		List<Renderer> list = new List<Renderer>();
		GameObject gameObject = new GameObject();
		gameObject.name = original.gameObject.name;
		gameObject.layer = 30;
		LODGroup lodgroup = gameObject.AddComponent<LODGroup>();
		List<Renderer> list2 = new List<Renderer>();
		List<LOD> list3 = new List<LOD>();
		foreach (LOD lod in original.GetLODs())
		{
			foreach (Renderer renderer in lod.renderers)
			{
				if (!(renderer == null))
				{
					GClass1228.smethod_0(renderer, opaque, transparent, root, list2);
				}
			}
			foreach (Renderer renderer2 in list2)
			{
				renderer2.transform.SetParent(lodgroup.transform);
				renderer2.gameObject.layer = 30;
			}
			Renderer[] array = list2.ToArray();
			list.AddRange(array);
			LOD item;
			item.renderers = array;
			item.screenRelativeTransitionHeight = lod.screenRelativeTransitionHeight;
			item.fadeTransitionWidth = lod.fadeTransitionWidth;
			list3.Add(item);
			list2.Clear();
		}
		try
		{
			list3.Sort(new Comparison<LOD>(GClass1228.Class832.class832_0.method_2));
			lodgroup.SetLODs(list3.ToArray());
			lodgroup.RecalculateBounds();
		}
		catch (Exception)
		{
			Debug.LogError("LOD Error: " + original.gameObject.name);
		}
		if (root != null)
		{
			gameObject.transform.SetParent(root.transform, true);
		}
		return list;
	}

	// Token: 0x06005E3B RID: 24123 RVA: 0x001B6FA8 File Offset: 0x001B51A8
	public static void GenerateBakeVisuals(PerfectCullingCrossSceneGroup crossGroup)
	{
	}

	// Token: 0x04005357 RID: 21335
	public const string CULLING_DATA_PATH = "Culling_Data";

	// Token: 0x04005358 RID: 21336
	public static readonly Type[] SHARED_OCCLUDER_IGNORE_TYPES = new Type[]
	{
		typeof(Door),
		typeof(WindowBreaker),
		typeof(StencilShadow),
		typeof(AreaLight),
		typeof(FloatingObject),
		typeof(LampController),
		typeof(Trunk)
	};

	// Token: 0x04005359 RID: 21337
	public static readonly Type[] IGNORE_TYPES = new Type[]
	{
		typeof(Door),
		typeof(StencilShadow),
		typeof(AreaLight),
		typeof(FloatingObject),
		typeof(Trunk)
	};

	// Token: 0x0400535A RID: 21338
	[NonSerialized]
	public static string[] String_0 = new string[]
	{
		"_ALPHATEST_ON",
		"ALPHACLIPPING_ON"
	};

	// Token: 0x0400535B RID: 21339
	[NonSerialized]
	public const string String_1 = "SHADOW";

	// Token: 0x0400535C RID: 21340
	[NonSerialized]
	public const string String_2 = "STENCIL";

	// Token: 0x020026E9 RID: 9961
	[CompilerGenerated]
	[Serializable]
	public class Class832
	{
		// Token: 0x06011AEA RID: 72426 RVA: 0x0066DB04 File Offset: 0x0066BD04
		public Vector3 method_0(Vertex o)
		{
			return new Vector3
			{
				x = o.position.x,
				y = o.position.y,
				z = o.position.z
			};
		}

		// Token: 0x06011AEB RID: 72427 RVA: 0x00238053 File Offset: 0x00236253
		public bool method_1(LODGroup lodGroup)
		{
			return !lodGroup.enabled || !lodGroup.gameObject.activeInHierarchy;
		}

		// Token: 0x06011AEC RID: 72428 RVA: 0x0023806D File Offset: 0x0023626D
		public int method_2(LOD x, LOD y)
		{
			if (x.screenRelativeTransitionHeight >= y.screenRelativeTransitionHeight)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x0400E28E RID: 57998
		public static readonly GClass1228.Class832 class832_0 = new GClass1228.Class832();

		// Token: 0x0400E28F RID: 57999
		public static Func<Vertex, Vector3> func_0;

		// Token: 0x0400E290 RID: 58000
		public static Predicate<LODGroup> predicate_0;

		// Token: 0x0400E291 RID: 58001
		public static Comparison<LOD> comparison_0;
	}

	// Token: 0x020026EA RID: 9962
	[CompilerGenerated]
	public class Class833
	{
		// Token: 0x06011AEE RID: 72430 RVA: 0x00238088 File Offset: 0x00236288
		public void method_0(Face o)
		{
			this.indices.AddRange(o.indexes.ToList<int>());
		}

		// Token: 0x0400E292 RID: 58002
		public List<int> indices;
	}

	// Token: 0x020026EB RID: 9963
	[CompilerGenerated]
	public class Class834
	{
		// Token: 0x06011AF0 RID: 72432 RVA: 0x002380A8 File Offset: 0x002362A8
		public bool method_0(Renderer rend)
		{
			return this.filter != null && !this.filter(rend);
		}

		// Token: 0x0400E293 RID: 58003
		public Func<Renderer, bool> filter;
	}
}
