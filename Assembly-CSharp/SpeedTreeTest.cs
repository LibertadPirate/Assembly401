using System;
using UnityEngine;

// Token: 0x020008E6 RID: 2278
public class SpeedTreeTest : MonoBehaviour
{
	// Token: 0x060049D0 RID: 18896 RVA: 0x003A271C File Offset: 0x003A091C
	public void Start()
	{
		MeshFilter[] componentsInChildren = base.GetComponentsInChildren<MeshFilter>();
		int subMeshCount = componentsInChildren[0].sharedMesh.subMeshCount;
		Mesh sharedMesh = GClass976.Combine(componentsInChildren, Vector3.zero, subMeshCount);
		base.gameObject.AddComponent<MeshFilter>().sharedMesh = sharedMesh;
		Material[] sharedMaterials = componentsInChildren[0].GetComponent<Renderer>().sharedMaterials;
		base.gameObject.AddComponent<MeshRenderer>().sharedMaterials = sharedMaterials;
		Material[] array = sharedMaterials;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].shader = this.BShader;
		}
		MeshFilter[] array2 = componentsInChildren;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].gameObject.SetActive(false);
		}
	}

	// Token: 0x060049D1 RID: 18897 RVA: 0x003A27C8 File Offset: 0x003A09C8
	public static void smethod_0(Mesh[] meshes, Renderer renderer = null)
	{
		for (int i = 0; i < meshes.Length; i++)
		{
			SpeedTreeTest.smethod_1(meshes[i], "submesh " + i.ToString(), renderer, i);
		}
	}

	// Token: 0x060049D2 RID: 18898 RVA: 0x003A2800 File Offset: 0x003A0A00
	public static GameObject smethod_1(Mesh mesh, string name, Renderer renderer = null, int submesh = -1)
	{
		GameObject gameObject = new GameObject(name);
		gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		if (renderer != null)
		{
			if (submesh == -1)
			{
				meshRenderer.sharedMaterials = renderer.sharedMaterials;
				return gameObject;
			}
			meshRenderer.sharedMaterial = renderer.sharedMaterials[submesh];
		}
		return gameObject;
	}

	// Token: 0x04003FA8 RID: 16296
	public Shader BShader;
}
