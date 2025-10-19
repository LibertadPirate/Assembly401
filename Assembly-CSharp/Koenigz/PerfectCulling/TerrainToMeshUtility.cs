using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Koenigz.PerfectCulling
{
	// Token: 0x02000BC6 RID: 3014
	[RequireComponent(typeof(Terrain))]
	public class TerrainToMeshUtility : MonoBehaviour
	{
		// Token: 0x06005DF6 RID: 24054 RVA: 0x003F6AAC File Offset: 0x003F4CAC
		public void CreateOrUpdateMesh()
		{
			Terrain component = base.GetComponent<Terrain>();
			string name = "Mesh for " + component.name + " [EditorOnly]";
			TerrainData terrainData = component.terrainData;
			if (terrainData == null)
			{
				Debug.LogError("Terrain data is null.");
				return;
			}
			float num = terrainData.size.x / (float)this.MeshResolutionX;
			float num2 = terrainData.size.z / (float)this.MeshResolutionZ;
			Mesh mesh = new Mesh();
			mesh.indexFormat = IndexFormat.UInt32;
			mesh.name = name;
			Vector3[] array = new Vector3[(this.MeshResolutionX + 1) * (this.MeshResolutionZ + 1)];
			int num3 = 0;
			for (int i = 0; i <= this.MeshResolutionZ; i++)
			{
				int j = 0;
				while (j <= this.MeshResolutionX)
				{
					float y = component.SampleHeight(new Vector3((float)j * num, 0f, (float)i * num2) + component.transform.position);
					array[num3] = new Vector3((float)j * num, y, (float)i * num2);
					j++;
					num3++;
				}
			}
			mesh.vertices = array;
			int[] array2 = new int[this.MeshResolutionX * this.MeshResolutionZ * 6];
			int num4 = 0;
			int num5 = 0;
			int k = 0;
			while (k < this.MeshResolutionZ)
			{
				int l = 0;
				while (l < this.MeshResolutionX)
				{
					array2[num4] = num5;
					array2[num4 + 3] = (array2[num4 + 2] = num5 + 1);
					array2[num4 + 4] = (array2[num4 + 1] = num5 + this.MeshResolutionX + 1);
					array2[num4 + 5] = num5 + this.MeshResolutionX + 2;
					l++;
					num4 += 6;
					num5++;
				}
				k++;
				num5++;
			}
			mesh.triangles = array2;
			if (this.meshRendererReference == null)
			{
				GameObject gameObject = new GameObject(name);
				gameObject.tag = this.string_0;
				gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
				this.meshRendererReference = gameObject.AddComponent<MeshRenderer>();
				this.meshRendererReference.enabled = false;
			}
			else
			{
				MeshFilter component2 = this.meshRendererReference.GetComponent<MeshFilter>();
				if (component2.sharedMesh != null)
				{
					UnityEngine.Object.DestroyImmediate(component2.sharedMesh);
				}
				component2.sharedMesh = mesh;
			}
			this.meshRendererReference.transform.SetPositionAndRotation(component.transform.position, Quaternion.identity);
		}

		// Token: 0x04005340 RID: 21312
		private readonly string string_0 = "EditorOnly";

		// Token: 0x04005341 RID: 21313
		[Range(1f, 512f)]
		public int MeshResolutionX = 196;

		// Token: 0x04005342 RID: 21314
		[Range(1f, 512f)]
		public int MeshResolutionZ = 196;

		// Token: 0x04005343 RID: 21315
		public MeshRenderer meshRendererReference;
	}
}
