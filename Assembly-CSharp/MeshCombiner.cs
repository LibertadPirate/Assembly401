using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000780 RID: 1920
public class MeshCombiner : MonoBehaviour
{
	// Token: 0x06003FC8 RID: 16328 RVA: 0x0036B198 File Offset: 0x00369398
	public void Awake()
	{
		Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>();
		foreach (Material material in this.Materials)
		{
			MeshCombiner.smethod_0(componentsInChildren, base.transform, material);
		}
	}

	// Token: 0x06003FC9 RID: 16329 RVA: 0x0036B1D8 File Offset: 0x003693D8
	public static void smethod_0(Renderer[] renderers, Transform combinedParent, Material material)
	{
		int num = 0;
		Renderer renderer = null;
		List<CombineInstance> list = new List<CombineInstance>();
		foreach (Renderer renderer2 in renderers)
		{
			if (renderer2.enabled && !(renderer2.sharedMaterial != material))
			{
				renderer2.enabled = false;
				if (renderer == null)
				{
					renderer = renderer2;
				}
				MeshFilter component = renderer2.GetComponent<MeshFilter>();
				Mesh sharedMesh = component.sharedMesh;
				num += sharedMesh.vertexCount;
				if (num > 65535)
				{
					MeshCombiner.smethod_1(list.ToArray(), combinedParent, renderer);
					list.Clear();
					num = sharedMesh.vertexCount;
				}
				list.Add(new CombineInstance
				{
					mesh = sharedMesh,
					transform = component.transform.localToWorldMatrix
				});
			}
		}
		if (list.Count > 0)
		{
			MeshCombiner.smethod_1(list.ToArray(), combinedParent, renderer);
			list.Clear();
		}
	}

	// Token: 0x06003FCA RID: 16330 RVA: 0x0036B2C0 File Offset: 0x003694C0
	public static void smethod_1(CombineInstance[] instancesAccumulator, Transform parent, Renderer origin)
	{
		Mesh mesh = new Mesh
		{
			name = "MeshCombiner Combine"
		};
		mesh.CombineMeshes(instancesAccumulator, true, true);
		GameObject gameObject = new GameObject("Combined " + origin.sharedMaterial.name);
		gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = origin.sharedMaterial;
		meshRenderer.probeAnchor = origin.probeAnchor;
		meshRenderer.receiveShadows = origin.receiveShadows;
		meshRenderer.reflectionProbeUsage = origin.reflectionProbeUsage;
		meshRenderer.shadowCastingMode = origin.shadowCastingMode;
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.parent = parent;
	}

	// Token: 0x040033FB RID: 13307
	public Material[] Materials;
}
