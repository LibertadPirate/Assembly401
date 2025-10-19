using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Koenigz.PerfectCulling;
using Koenigz.PerfectCulling.EFT;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000BF3 RID: 3059
public abstract class GClass1239
{
	// Token: 0x06005EDD RID: 24285 RVA: 0x003FB2EC File Offset: 0x003F94EC
	public static Renderer[] smethod_0(LOD[] lods, ESharedOccluderLODMode mode)
	{
		if (mode == ESharedOccluderLODMode.Last)
		{
			return lods[lods.Length - 1].renderers;
		}
		if (mode < (ESharedOccluderLODMode)lods.Length)
		{
			return lods[(int)mode].renderers;
		}
		return lods[lods.Length - 1].renderers;
	}

	// Token: 0x06005EDE RID: 24286 RVA: 0x003FB334 File Offset: 0x003F9534
	public static bool smethod_1(Renderer rend, IReadOnlyCollection<PerfectCullingBakeGroup> bakeGroups)
	{
		GClass1239.Class843 @class = new GClass1239.Class843();
		@class.rend = rend;
		foreach (PerfectCullingBakeGroup perfectCullingBakeGroup in bakeGroups)
		{
			if (perfectCullingBakeGroup.renderers != null)
			{
				Renderer[] renderers = perfectCullingBakeGroup.renderers;
				Predicate<Renderer> match;
				if ((match = @class.predicate_0) == null)
				{
					match = (@class.predicate_0 = new Predicate<Renderer>(@class.method_0));
				}
				if (Array.Find<Renderer>(renderers, match) != null)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06005EDF RID: 24287 RVA: 0x003FB3C8 File Offset: 0x003F95C8
	public static bool smethod_2(string sourceGroupName, Renderer inputRenderer, GameObject occluderRoot, ETransparencyMode transparencyMode, IReadOnlyCollection<PerfectCullingBakeGroup> optionalBakeGroups = null, LODGroup optionalLodGroup = null)
	{
		if (inputRenderer == null || !inputRenderer.enabled || !inputRenderer.gameObject.activeInHierarchy)
		{
			return false;
		}
		MeshRenderer meshRenderer = inputRenderer as MeshRenderer;
		if (meshRenderer == null)
		{
			return false;
		}
		if (GClass1228.IsShadowRenderer(inputRenderer))
		{
			return false;
		}
		if (GClass1228.IsDecalRenderer(meshRenderer))
		{
			return false;
		}
		if (optionalLodGroup != null && GClass1228.ContainsComponentInHierarchy(meshRenderer.transform, GClass1228.SHARED_OCCLUDER_IGNORE_TYPES, optionalLodGroup.transform))
		{
			return false;
		}
		if (optionalBakeGroups != null && GClass1239.smethod_1(meshRenderer, optionalBakeGroups))
		{
			return false;
		}
		if (GClass1239.HashSet_0.Contains(meshRenderer))
		{
			return false;
		}
		GameObject gameObject = GClass1239.smethod_3(meshRenderer, transparencyMode, null);
		if (gameObject == null)
		{
			return false;
		}
		GClass1239.HashSet_0.Add(meshRenderer);
		gameObject.transform.SetParent(occluderRoot.transform, true);
		gameObject.layer = LayerMask.NameToLayer("LowPolyCollider");
		gameObject.name = sourceGroupName + "_" + gameObject.name;
		MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.AddComponent<MeshCollider>();
		}
		if (meshRenderer.GetComponent<PerfectCullingTerrain>())
		{
			gameObject.gameObject.AddComponent<PerfectCullingTerrain>();
		}
		return true;
	}

	// Token: 0x06005EE0 RID: 24288 RVA: 0x003FB500 File Offset: 0x003F9700
	public static GameObject smethod_3(MeshRenderer rend, ETransparencyMode transparencyMode, ICollection<Mesh> optionalOutMeshCopies = null)
	{
		MeshFilter component = rend.GetComponent<MeshFilter>();
		if (!(component == null) && !(component.sharedMesh == null))
		{
			Mesh sharedMesh = component.sharedMesh;
			int subMeshCount = sharedMesh.subMeshCount;
			Material[] sharedMaterials = rend.sharedMaterials;
			Material sharedOccluderMaterial = PerfectCullingSettings.Instance.sharedOccluderMaterial;
			GameObject gameObject;
			if (subMeshCount == 1)
			{
				if (transparencyMode == ETransparencyMode.Default && GClass1228.IsMaterialTransparent(sharedMaterials[0]))
				{
					return null;
				}
				gameObject = new GameObject();
				MeshRenderer meshRenderer = GClass1228.CloneRenderer(rend, sharedOccluderMaterial);
				meshRenderer.gameObject.transform.SetParent(gameObject.transform, true);
				meshRenderer.gameObject.layer = LayerMask.NameToLayer("LowPolyCollider");
				gameObject.layer = LayerMask.NameToLayer("LowPolyCollider");
			}
			else
			{
				gameObject = new GameObject();
				gameObject.transform.position = rend.transform.position;
				gameObject.transform.rotation = rend.transform.rotation;
				gameObject.transform.localScale = rend.transform.lossyScale;
				gameObject.layer = LayerMask.NameToLayer("LowPolyCollider");
				Vector3[] vertices = sharedMesh.vertices;
				int num = Mathf.Min(sharedMesh.subMeshCount, sharedMaterials.Length);
				for (int i = 0; i < num; i++)
				{
					if (transparencyMode != ETransparencyMode.Default || !GClass1228.IsMaterialTransparent(sharedMaterials[i]))
					{
						GameObject gameObject2 = new GameObject();
						gameObject2.name = string.Format("{0}_{1}", rend.gameObject.name, i);
						Mesh mesh = new Mesh();
						mesh.indexFormat = IndexFormat.UInt32;
						mesh.vertices = vertices;
						mesh.triangles = sharedMesh.GetTriangles(i);
						mesh.RecalculateNormals();
						mesh.RecalculateBounds();
						gameObject2.AddComponent<MeshFilter>().sharedMesh = mesh;
						gameObject2.AddComponent<MeshRenderer>().sharedMaterial = sharedOccluderMaterial;
						gameObject2.transform.SetParent(gameObject.transform, false);
						gameObject2.transform.localPosition = Vector3.zero;
						gameObject2.transform.localRotation = Quaternion.identity;
						gameObject2.layer = LayerMask.NameToLayer("LowPolyCollider");
						if (optionalOutMeshCopies != null)
						{
							optionalOutMeshCopies.Add(mesh);
						}
					}
				}
			}
			if (gameObject != null)
			{
				gameObject.name = rend.gameObject.name;
			}
			return gameObject;
		}
		Debug.LogWarning(string.Format("Mesh renderer has null mesh {0}", rend.gameObject), rend.gameObject);
		return null;
	}

	// Token: 0x06005EE1 RID: 24289 RVA: 0x003FB748 File Offset: 0x003F9948
	public static SharedOccluder GenerateSharedOccluder(PerfectCullingCrossSceneVolume volume, PerfectCullingCrossSceneGroup group, IReadOnlyCollection<PerfectCullingBakeGroup> optionalBakeGroups = null)
	{
		GClass1239.HashSet_0.Clear();
		GameObject gameObject = new GameObject();
		gameObject.name = "SharedOccluder_" + ((group != null) ? group.gameObject.name : null);
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.rotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		gameObject.layer = LayerMask.NameToLayer("LowPolyCollider");
		foreach (PerfectCullingCrossSceneGroup perfectCullingCrossSceneGroup in UnityEngine.Object.FindObjectsOfType<PerfectCullingCrossSceneGroup>())
		{
			GuidComponent component = perfectCullingCrossSceneGroup.GetComponent<GuidComponent>();
			if (!(perfectCullingCrossSceneGroup.GetComponent<CrossSceneCullingTreePreProcess>() != null) && !(perfectCullingCrossSceneGroup.GetComponent<PerfectCullingTreePreProcess>() != null) && perfectCullingCrossSceneGroup != group)
			{
				if (group != null)
				{
					CrossSceneCullingGroupPreProcess component2 = group.GetComponent<CrossSceneCullingGroupPreProcess>();
					if (component2 != null && component2.Contains(new GuidReference(component)))
					{
						goto IL_E4;
					}
				}
				GClass1239.EditorGenerateSharedOccluderUsingGroupContent(perfectCullingCrossSceneGroup, gameObject);
			}
			IL_E4:;
		}
		SharedOccluder sharedOccluder = gameObject.AddComponent<SharedOccluder>();
		if (group != null)
		{
			group.sharedOccluder = sharedOccluder;
		}
		return sharedOccluder;
	}

	// Token: 0x06005EE2 RID: 24290 RVA: 0x003FB85C File Offset: 0x003F9A5C
	public static void EditorGenerateSharedOccluderUsingGroupContent(PerfectCullingCrossSceneGroup group, GameObject occluderRoot)
	{
		group.method_4();
		foreach (PerfectCullingBakeGroup perfectCullingBakeGroup in group.bakeGroups)
		{
			if (perfectCullingBakeGroup.ContainsRenderers() && (perfectCullingBakeGroup.occludeMode == EOccludeMode.SharedOccludeeOccluder || perfectCullingBakeGroup.occludeMode == EOccludeMode.SharedOccluder))
			{
				MultisceneSharedOccluder multisceneSharedOccluder = GClass1228.ContainsComponentOnParentInHierarchy<MultisceneSharedOccluder>(perfectCullingBakeGroup.renderers[0].transform);
				ESharedOccluderLODMode mode = (multisceneSharedOccluder != null) ? multisceneSharedOccluder.SharedOccluderLODMode : ESharedOccluderLODMode.LOD_0;
				LODGroup lodgroup = perfectCullingBakeGroup.method_1();
				Renderer[] array = (lodgroup != null) ? GClass1239.smethod_0(lodgroup.GetLODs(), mode) : null;
				foreach (Renderer renderer in perfectCullingBakeGroup.renderers)
				{
					if (!(renderer == null) && !GClass1228.ContainsComponentInHierarchy(renderer.transform, GClass1228.SHARED_OCCLUDER_IGNORE_TYPES, group.transform) && (array == null || array.Contains(renderer)))
					{
						GClass1239.smethod_2(group.gameObject.name, renderer, occluderRoot, ETransparencyMode.Default, null, null);
					}
				}
			}
		}
	}

	// Token: 0x040053EF RID: 21487
	[NonSerialized]
	public const string String_0 = "SharedOccluder";

	// Token: 0x040053F0 RID: 21488
	[NonSerialized]
	public const string String_1 = "LowPolyCollider";

	// Token: 0x040053F1 RID: 21489
	[NonSerialized]
	public static HashSet<Renderer> HashSet_0 = new HashSet<Renderer>();

	// Token: 0x020026FC RID: 9980
	[CompilerGenerated]
	public class Class843
	{
		// Token: 0x06011B0F RID: 72463 RVA: 0x0023822C File Offset: 0x0023642C
		public bool method_0(Renderer x)
		{
			return x == this.rend;
		}

		// Token: 0x0400E2BC RID: 58044
		public Renderer rend;

		// Token: 0x0400E2BD RID: 58045
		public Predicate<Renderer> predicate_0;
	}
}
