using System;
using UnityEngine;

// Token: 0x0200090D RID: 2317
public class Shard : MonoBehaviour
{
	// Token: 0x17000AF3 RID: 2803
	// (get) Token: 0x06004AEB RID: 19179 RVA: 0x001A99A5 File Offset: 0x001A7BA5
	public Mesh Mesh
	{
		get
		{
			return this.meshFilter_0.mesh;
		}
	}

	// Token: 0x06004AEC RID: 19180 RVA: 0x003ABA38 File Offset: 0x003A9C38
	public void Awake()
	{
		base.gameObject.AddComponent<MeshRenderer>();
		base.gameObject.AddComponent<Rigidbody>();
		this.meshFilter_0 = base.gameObject.AddComponent<MeshFilter>();
		this.meshCollider_0 = base.gameObject.AddComponent<MeshCollider>();
		this.meshCollider_0.convex = true;
		this.meshFilter_0.mesh = new Mesh
		{
			name = "Shard Mesh"
		};
		base.gameObject.SetActive(false);
	}

	// Token: 0x06004AED RID: 19181 RVA: 0x001A99B2 File Offset: 0x001A7BB2
	public void method_0()
	{
		base.transform.parent = null;
		base.gameObject.SetActive(true);
	}

	// Token: 0x06004AEE RID: 19182 RVA: 0x003ABAB4 File Offset: 0x003A9CB4
	public void method_1(Vector3[] verts, int[] tris, Vector2[] uvs)
	{
		int num = 0;
		Vector3[] array = new Vector3[tris.Length];
		Vector2[] array2 = new Vector2[tris.Length];
		int[] array3 = new int[tris.Length];
		for (int i = 0; i < tris.Length; i += 3)
		{
			array[num] = verts[tris[i]];
			array3[num] = num;
			array2[num] = new Vector2(1f, 0f);
			int num2 = num + 1;
			array[num2] = verts[tris[i + 1]];
			array3[num2] = num2;
			array2[num2] = new Vector2(0f, 0f);
			int num3 = num2 + 1;
			array[num3] = verts[tris[i + 2]];
			array3[num3] = num3;
			array2[num3] = new Vector2(1f, 1f);
			num = num3 + 1;
		}
		this.Mesh.vertices = array;
		this.Mesh.triangles = array3;
		this.Mesh.uv = array2;
		this.Mesh.RecalculateNormals();
		this.meshCollider_0.sharedMesh = this.Mesh;
		this.method_0();
	}

	// Token: 0x06004AEF RID: 19183 RVA: 0x003ABBDC File Offset: 0x003A9DDC
	public static Shard smethod_0(GameObject parent, Vector3[] newVertices, int[] newTriangles, Vector2[] newUVs)
	{
		Shard nextShard = ShardPool.NextShard;
		if (nextShard == null)
		{
			Debug.LogError("Not enough shards left in pool.");
			return null;
		}
		nextShard.name = "Split shard";
		nextShard.method_1(newVertices, newTriangles, newUVs);
		nextShard.GetComponent<Renderer>().material = parent.GetComponent<Renderer>().material;
		if (parent.GetComponent<Rigidbody>() != null)
		{
			nextShard.GetComponent<Rigidbody>().mass = parent.GetComponent<Rigidbody>().mass;
			nextShard.GetComponent<Rigidbody>().velocity = parent.GetComponent<Rigidbody>().velocity;
		}
		return nextShard;
	}

	// Token: 0x0400417C RID: 16764
	private MeshFilter meshFilter_0;

	// Token: 0x0400417D RID: 16765
	private MeshCollider meshCollider_0;
}
