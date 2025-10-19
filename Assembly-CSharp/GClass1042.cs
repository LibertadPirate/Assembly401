using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009EA RID: 2538
public abstract class GClass1042
{
	// Token: 0x060052D3 RID: 21203 RVA: 0x003D612C File Offset: 0x003D432C
	public static void Add(GameObject obj, bool saveCollider, bool dontDesttroyComponents = true)
	{
		MeshRenderer component = obj.GetComponent<MeshRenderer>();
		MeshFilter component2 = obj.GetComponent<MeshFilter>();
		if (component == null || component2 == null)
		{
			Debug.LogWarning("Cant bake mesh in " + obj.name + ". Renderer of mesh filter not found");
			return;
		}
		Mesh sharedMesh = component2.sharedMesh;
		Material sharedMaterial = component.sharedMaterial;
		Mesh mesh;
		GClass1042.Class739 @class;
		if (GClass1042.Dictionary_0.ContainsKey(sharedMaterial) && GClass1042.Dictionary_1.ContainsKey(sharedMaterial))
		{
			mesh = GClass1042.Dictionary_0[sharedMaterial];
			@class = GClass1042.Dictionary_1[sharedMaterial];
		}
		else
		{
			mesh = GClass1042.smethod_0(component);
			GClass1042.Dictionary_0.Add(sharedMaterial, mesh);
			@class = new GClass1042.Class739();
			GClass1042.Dictionary_1.Add(sharedMaterial, @class);
		}
		GClass1042.smethod_3(mesh, sharedMesh, obj.transform.localToWorldMatrix, @class);
		if (dontDesttroyComponents)
		{
			GClass1042.smethod_2(obj, saveCollider);
			return;
		}
		GClass1042.smethod_1(obj, saveCollider);
	}

	// Token: 0x060052D4 RID: 21204 RVA: 0x001AF43D File Offset: 0x001AD63D
	public static void Reset()
	{
		GClass1042.Dictionary_0.Clear();
	}

	// Token: 0x060052D5 RID: 21205 RVA: 0x003D6210 File Offset: 0x003D4410
	public static Mesh smethod_0(Renderer renderer)
	{
		GameObject gameObject = new GameObject("Baked_mesh_" + renderer.name);
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.rotation = Quaternion.identity;
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		Renderer renderer2 = gameObject.AddComponent<MeshRenderer>();
		Mesh mesh = new Mesh
		{
			name = "AdditiveMeshBakeManager CreateGameObject"
		};
		meshFilter.sharedMesh = mesh;
		renderer2.sharedMaterials = renderer.sharedMaterials;
		return mesh;
	}

	// Token: 0x060052D6 RID: 21206 RVA: 0x003D6284 File Offset: 0x003D4484
	public static void smethod_1(GameObject obj, bool saveCollider)
	{
		Component[] components = obj.GetComponents<Component>();
		if (!saveCollider)
		{
			UnityEngine.Object.Destroy(obj);
			return;
		}
		foreach (Component component in components)
		{
			if (!(component is Transform) && !(component is Collider))
			{
				UnityEngine.Object.Destroy(component);
			}
		}
	}

	// Token: 0x060052D7 RID: 21207 RVA: 0x003D62CC File Offset: 0x003D44CC
	public static void smethod_2(GameObject obj, bool saveCollider)
	{
		if (!saveCollider)
		{
			obj.SetActive(false);
			return;
		}
		Rigidbody component = obj.GetComponent<Rigidbody>();
		if (component != null)
		{
			component.isKinematic = true;
		}
		Renderer component2 = obj.GetComponent<Renderer>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
		LODGroup component3 = obj.GetComponent<LODGroup>();
		if (component3 != null)
		{
			component3.enabled = false;
		}
		MonoBehaviour[] components = obj.GetComponents<MonoBehaviour>();
		for (int i = 0; i < components.Length; i++)
		{
			components[i].enabled = false;
		}
	}

	// Token: 0x060052D8 RID: 21208 RVA: 0x003D634C File Offset: 0x003D454C
	public static void smethod_3(Mesh commonMesh, Mesh meshToBake, Matrix4x4 modelMatrix, GClass1042.Class739 meshData)
	{
		int num = commonMesh.vertices.Length;
		int num2 = 0;
		Vector3[] array;
		Vector2[] array2;
		Vector4[] array3;
		Vector3[] array4;
		int[] array5;
		if (meshData.Vertices != null)
		{
			array = new Vector3[meshData.Vertices.Length + meshToBake.vertexCount];
			array2 = new Vector2[meshData.Uv.Length + meshToBake.uv.Length];
			array3 = new Vector4[meshData.Tangents.Length + meshToBake.tangents.Length];
			array4 = new Vector3[meshData.Normals.Length + meshToBake.normals.Length];
			array5 = new int[meshData.Triangles.Length + meshToBake.triangles.Length];
		}
		else
		{
			array = new Vector3[meshToBake.vertexCount];
			array2 = new Vector2[meshToBake.uv.Length];
			array3 = new Vector4[meshToBake.tangents.Length];
			array4 = new Vector3[meshToBake.normals.Length];
			array5 = new int[meshToBake.triangles.Length];
		}
		if (meshData.Vertices != null)
		{
			num2 = meshData.Triangles.Length;
			for (int i = 0; i < num; i++)
			{
				array[i] = meshData.Vertices[i];
				array2[i] = meshData.Uv[i];
				array3[i] = meshData.Tangents[i];
				array4[i] = meshData.Normals[i];
			}
			for (int j = 0; j < num2; j++)
			{
				array5[j] = meshData.Triangles[j];
			}
		}
		for (int k = 0; k < meshToBake.vertexCount; k++)
		{
			int num3 = k + num;
			array[num3] = modelMatrix.MultiplyPoint(meshToBake.vertices[k]);
			array2[num3] = meshToBake.uv[k];
			array3[num3] = modelMatrix.MultiplyVector(meshToBake.tangents[k]);
			array4[num3] = modelMatrix.MultiplyVector(meshToBake.normals[k]);
		}
		for (int l = 0; l < meshToBake.triangles.Length; l++)
		{
			array5[l + num2] = meshToBake.triangles[l] + num;
		}
		commonMesh.Clear();
		commonMesh.vertices = array;
		commonMesh.uv = array2;
		commonMesh.tangents = array3;
		commonMesh.normals = array4;
		commonMesh.triangles = array5;
		commonMesh.RecalculateBounds();
		meshData.Vertices = (array.Clone() as Vector3[]);
		meshData.Uv = (array2.Clone() as Vector2[]);
		meshData.Tangents = (array3.Clone() as Vector4[]);
		meshData.Normals = (array4.Clone() as Vector3[]);
		meshData.Triangles = (array5.Clone() as int[]);
	}

	// Token: 0x04004965 RID: 18789
	[NonSerialized]
	public static Dictionary<Material, Mesh> Dictionary_0 = new Dictionary<Material, Mesh>();

	// Token: 0x04004966 RID: 18790
	[NonSerialized]
	public static Dictionary<Material, GClass1042.Class739> Dictionary_1 = new Dictionary<Material, GClass1042.Class739>();

	// Token: 0x0200263D RID: 9789
	public class Class739
	{
		// Token: 0x0400DFD3 RID: 57299
		public Vector3[] Vertices;

		// Token: 0x0400DFD4 RID: 57300
		public Vector2[] Uv;

		// Token: 0x0400DFD5 RID: 57301
		public Vector4[] Tangents;

		// Token: 0x0400DFD6 RID: 57302
		public Vector3[] Normals;

		// Token: 0x0400DFD7 RID: 57303
		public int[] Triangles;
	}
}
