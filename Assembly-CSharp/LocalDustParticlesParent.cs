using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000889 RID: 2185
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[ExecuteInEditMode]
public class LocalDustParticlesParent : MonoBehaviour
{
	// Token: 0x060046FA RID: 18170 RVA: 0x001A6E31 File Offset: 0x001A5031
	public void Awake()
	{
		this.GenerateMesh();
	}

	// Token: 0x060046FB RID: 18171 RVA: 0x001A6E39 File Offset: 0x001A5039
	public void OnValidate()
	{
		this.method_0();
		if (this.Regenerate)
		{
			this.Regenerate = false;
			this.GenerateMesh();
		}
	}

	// Token: 0x060046FC RID: 18172 RVA: 0x001A6E56 File Offset: 0x001A5056
	public void method_0()
	{
		this.QuadTileSetSide = Mathf.Max(1, this.QuadTileSetSide);
		this.Size = Mathf.Max(0f, this.Size);
	}

	// Token: 0x060046FD RID: 18173 RVA: 0x0038D324 File Offset: 0x0038B524
	public void GenerateMesh()
	{
		this.method_0();
		this.QuadTileSetSide = Mathf.Max(1, this.QuadTileSetSide);
		this.Size = Mathf.Max(0f, this.Size);
		this.material_0 = base.GetComponent<Renderer>().sharedMaterial;
		LocalDustParticlesParent.vector2_0 = new Vector2(this.Size, this.Size);
		Vector2[][] uvs = LocalDustParticlesParent.smethod_3(this.QuadTileSetSide, this.QuadTileSetSide, this.UvTilePadding);
		this.Childs = LocalDustParticlesParent.smethod_4<LocalDustParticles>(this.Childs, new Func<LocalDustParticles, bool>(LocalDustParticlesParent.Class610.class610_0.method_0));
		if (this.Childs.Length == 0)
		{
			return;
		}
		int num = 0;
		foreach (LocalDustParticles localDustParticles in this.Childs)
		{
			num += localDustParticles.Count;
		}
		Vector3[] array = new Vector3[num << 2];
		Vector4[] tangents = new Vector4[num << 2];
		Vector2[] array2 = new Vector2[num << 2];
		Vector2[] array3 = new Vector2[num << 2];
		Color32[] array4 = new Color32[num << 2];
		int[] triangles = new int[num * 6];
		int num2 = 0;
		Bounds bounds = new Bounds(this.Childs[0].transform.position, Vector3.zero);
		foreach (LocalDustParticles localDustParticles2 in this.Childs)
		{
			Transform transform = localDustParticles2.transform;
			Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
			float sideSpeed = localDustParticles2.SideSpeed;
			Bounds bounds2 = new Bounds(transform.position, transform.localScale * (1.5f + sideSpeed));
			bounds.Encapsulate(bounds2);
			int count = localDustParticles2.Count;
			Vector2[][] shifts = LocalDustParticlesParent.smethod_2(LocalDustParticlesParent.vector2_0, 6, localDustParticles2.SizeRandomness);
			Color32[] rndColors = LocalDustParticlesParent.smethod_1(localDustParticles2.ParticlesColor, 16, localDustParticles2.AlphaRandomness);
			for (int j = 0; j < count; j++)
			{
				LocalDustParticlesParent.smethod_0(num2++, triangles, array, array2, array3, tangents, array4, localToWorldMatrix, sideSpeed, uvs, shifts, rndColors);
			}
		}
		base.transform.position = Vector3.zero;
		if (this.mesh_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.mesh_0);
		}
		this.mesh_0 = new Mesh
		{
			vertices = array,
			triangles = triangles,
			uv = array2,
			uv2 = array3,
			tangents = tangents,
			colors32 = array4,
			bounds = bounds,
			name = "LocalDustParticlesParent GenerateMesh"
		};
		base.GetComponent<MeshFilter>().mesh = this.mesh_0;
	}

	// Token: 0x060046FE RID: 18174 RVA: 0x0038D5BC File Offset: 0x0038B7BC
	public static void smethod_0(int i, int[] triangles, Vector3[] positions, Vector2[] uv0, Vector2[] uv1, Vector4[] tangents, Color32[] colors, Matrix4x4 matrix, float sideSpeed, Vector2[][] uvs, Vector2[][] shifts, Color32[] rndColors)
	{
		int num = i << 2;
		int num2 = num++;
		int num3 = num++;
		int num4 = num++;
		int num5 = num;
		int num6 = i * 6;
		triangles[num6++] = num2;
		triangles[num6++] = num3;
		triangles[num6++] = num5;
		triangles[num6++] = num5;
		triangles[num6++] = num4;
		triangles[num6] = num2;
		Vector3 vector = matrix.MultiplyPoint(new Vector3(UnityEngine.Random.value - 0.5f, UnityEngine.Random.value - 0.5f, UnityEngine.Random.value - 0.5f));
		positions[num2] = (positions[num3] = (positions[num4] = (positions[num5] = vector)));
		tangents[num2] = (tangents[num3] = (tangents[num4] = (tangents[num5] = new Vector4(UnityEngine.Random.value * 3f, UnityEngine.Random.value * 3f, UnityEngine.Random.value * 3f, (0.1f + UnityEngine.Random.value * 0.2f) * sideSpeed))));
		colors[num2] = (colors[num3] = (colors[num4] = (colors[num5] = rndColors[UnityEngine.Random.Range(0, rndColors.Length - 1)])));
		Vector2[] array = uvs[UnityEngine.Random.Range(0, uvs.Length - 1)];
		uv0[num2] = array[0];
		uv0[num3] = array[1];
		uv0[num4] = array[2];
		uv0[num5] = array[3];
		Vector2[] array2 = shifts[UnityEngine.Random.Range(0, shifts.Length - 1)];
		uv1[num2] = array2[0];
		uv1[num3] = array2[1];
		uv1[num4] = array2[2];
		uv1[num5] = array2[3];
	}

	// Token: 0x060046FF RID: 18175 RVA: 0x0038D7CC File Offset: 0x0038B9CC
	public static Color32[] smethod_1(Color color, int count, float randomnessAlpha)
	{
		float minInclusive = color.a - randomnessAlpha;
		float maxInclusive = color.a + randomnessAlpha;
		Color32[] array = new Color32[count];
		for (int i = 0; i < count; i++)
		{
			color.a = UnityEngine.Random.Range(minInclusive, maxInclusive);
			array[i] = color;
		}
		return array;
	}

	// Token: 0x06004700 RID: 18176 RVA: 0x0038D81C File Offset: 0x0038BA1C
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.white;
		Bounds bounds = base.GetComponent<MeshFilter>().sharedMesh.bounds;
		Gizmos.DrawWireCube(bounds.center, bounds.size);
	}

	// Token: 0x06004701 RID: 18177 RVA: 0x0038D858 File Offset: 0x0038BA58
	public void OnDrawGizmos()
	{
		float num = (Time.realtimeSinceStartup - this.float_0) * this.TimeSpeed;
		this.float_0 = Time.realtimeSinceStartup;
		float d = 0.5f * num;
		this.vector3_0 += new Vector3(num, num, num);
		this.vector3_0 += new Vector3(1f + Mathf.PerlinNoise(this.vector3_0.y, 0.5f), 1f + Mathf.PerlinNoise(this.vector3_0.z, 743f), 1f + Mathf.PerlinNoise(this.vector3_0.x, -424f)) * d;
		this.material_0.SetVector(LocalDustParticlesParent.int_0, new Vector4(this.vector3_0.x, this.vector3_0.y, this.vector3_0.z, 0f));
	}

	// Token: 0x06004702 RID: 18178 RVA: 0x0038D950 File Offset: 0x0038BB50
	public void Update()
	{
		float num = Time.deltaTime * this.TimeSpeed;
		float d = 0.5f * num;
		this.vector3_0 += new Vector3(num, num, num);
		this.vector3_0 += new Vector3(1f + Mathf.PerlinNoise(this.vector3_0.y, 0.5f), 1f + Mathf.PerlinNoise(this.vector3_0.z, 743f), 1f + Mathf.PerlinNoise(this.vector3_0.x, -424f)) * d;
		this.material_0.SetVector(LocalDustParticlesParent.int_0, new Vector4(this.vector3_0.x, this.vector3_0.y, this.vector3_0.z, 0f));
	}

	// Token: 0x06004703 RID: 18179 RVA: 0x0038DA34 File Offset: 0x0038BC34
	public static Vector2[][] smethod_2(Vector2 size, int steps, float randomnessSize)
	{
		Vector2[][] array = new Vector2[steps][];
		float num = 6.2831855f / (float)steps;
		float num2 = 0f;
		for (int i = 0; i < steps; i++)
		{
			float num3 = UnityEngine.Random.Range(1f - randomnessSize, 1f + randomnessSize);
			Vector2 vector = new Vector2(Mathf.Sin(num2), Mathf.Cos(num2));
			vector.x *= size.x * num3;
			vector.y *= size.y * num3;
			Vector2 vector2 = new Vector2(vector.y, -vector.x);
			num2 += num;
			array[i] = new Vector2[]
			{
				vector,
				-vector2,
				vector2,
				-vector
			};
		}
		return array;
	}

	// Token: 0x06004704 RID: 18180 RVA: 0x0038DB14 File Offset: 0x0038BD14
	public static Vector2[][] smethod_3(int width, int heigth, float padding = 0f)
	{
		Vector2[][] array = new Vector2[width * heigth][];
		float num = 1f / (float)width;
		float num2 = 1f / (float)heigth;
		float num3 = padding * num;
		float num4 = (1f - padding) * num;
		float num5 = padding * num2;
		float num6 = (1f - padding) * num2;
		int num7 = 0;
		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < heigth; j++)
			{
				Vector2[] array2 = new Vector2[4];
				float x = (float)i * num + num3;
				float x2 = (float)i * num + num4;
				float y = (float)j * num2 + num5;
				float y2 = (float)j * num2 + num6;
				array2[0] = new Vector2(x, y);
				array2[1] = new Vector2(x, y2);
				array2[2] = new Vector2(x2, y);
				array2[3] = new Vector2(x2, y2);
				array[num7++] = array2;
			}
		}
		return array;
	}

	// Token: 0x06004705 RID: 18181 RVA: 0x0038DC0C File Offset: 0x0038BE0C
	public static T[] smethod_4<T>(T[] array, Func<T, bool> needToRemove)
	{
		LinkedList<T> linkedList = new LinkedList<T>(array);
		for (LinkedListNode<T> linkedListNode = linkedList.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			if (needToRemove(linkedListNode.Value))
			{
				linkedList.Remove(linkedListNode);
			}
		}
		array = new T[linkedList.Count];
		linkedList.CopyTo(array, 0);
		return array;
	}

	// Token: 0x06004706 RID: 18182 RVA: 0x0038DC60 File Offset: 0x0038BE60
	public static Texture2D[] smethod_5(Texture3D tex)
	{
		Color[] pixels = tex.GetPixels();
		int width = tex.width;
		int height = tex.height;
		Texture2D[] array = new Texture2D[tex.depth];
		for (int i = 0; i < array.Length; i++)
		{
			Color[] array2 = new Color[width * height];
			int num = array2.Length * i;
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = pixels[j + num];
			}
			array[i] = new Texture2D(width, height, TextureFormat.Alpha8, false);
			array[i].SetPixels(array2);
			array[i].name = "LocalDustParticles";
			array[i].Apply();
		}
		return array;
	}

	// Token: 0x06004707 RID: 18183 RVA: 0x0038DD0C File Offset: 0x0038BF0C
	public static Texture3D smethod_6(Texture2D[] textures)
	{
		int width = textures[0].width;
		int num = width * width;
		int num2 = textures.Length;
		Color[] array = new Color[num * num2];
		for (int i = 0; i < num2; i++)
		{
			Color[] pixels = textures[i].GetPixels();
			int num3 = i * num;
			for (int j = 0; j < num; j++)
			{
				array[num3 + j] = pixels[j];
			}
		}
		Texture3D texture3D = new Texture3D(width, width, num2, TextureFormat.Alpha8, false);
		texture3D.SetPixels(array);
		texture3D.Apply();
		return texture3D;
	}

	// Token: 0x06004708 RID: 18184 RVA: 0x0038DD90 File Offset: 0x0038BF90
	public static Texture2D smethod_7(Texture2D tex, int width, int height, float xScale, float yScale, float xOffset, float yOffset)
	{
		Texture2D texture2D = new Texture2D(width, height, tex.format, false);
		texture2D.name = "ResizedLocalDustParticles";
		float num = yScale / (float)height;
		float num2 = xScale / (float)width;
		float num3 = (1f - yScale) * 0.5f + yOffset;
		float num4 = (1f - xScale) * 0.5f + xOffset;
		float num5 = num3;
		for (int i = 0; i < height; i++)
		{
			float num6 = num4;
			for (int j = 0; j < width; j++)
			{
				Color pixelBilinear = tex.GetPixelBilinear(num6, num5);
				texture2D.SetPixel(j, i, pixelBilinear);
				num6 += num2;
			}
			num5 += num;
		}
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x06004709 RID: 18185 RVA: 0x0038DE34 File Offset: 0x0038C034
	public static void smethod_8(Texture2D[] textures, int width, int height)
	{
		float num = 1f / (float)textures.Length;
		float num2 = 0f;
		for (int i = 0; i < textures.Length; i++)
		{
			float num3 = Mathf.Lerp(0.16f, 1f, num2);
			textures[i] = LocalDustParticlesParent.smethod_7(textures[i], width, height, num3, num3, 0.065f, -0.015f);
			num2 += num;
		}
	}

	// Token: 0x0600470A RID: 18186 RVA: 0x001A6E80 File Offset: 0x001A5080
	public void OnDestroy()
	{
		if (this.mesh_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.mesh_0);
		}
	}

	// Token: 0x04003B70 RID: 15216
	public LocalDustParticles[] Childs;

	// Token: 0x04003B71 RID: 15217
	public float TimeSpeed;

	// Token: 0x04003B72 RID: 15218
	public float Size;

	// Token: 0x04003B73 RID: 15219
	public int QuadTileSetSide = 2;

	// Token: 0x04003B74 RID: 15220
	public float UvTilePadding;

	// Token: 0x04003B75 RID: 15221
	private Material material_0;

	// Token: 0x04003B76 RID: 15222
	private static Vector2 vector2_0;

	// Token: 0x04003B77 RID: 15223
	private Vector3 vector3_0 = new Vector3(41.234f, 50.43f, 60.753f);

	// Token: 0x04003B78 RID: 15224
	public bool Regenerate;

	// Token: 0x04003B79 RID: 15225
	private Mesh mesh_0;

	// Token: 0x04003B7A RID: 15226
	private float float_0;

	// Token: 0x04003B7B RID: 15227
	private static readonly int int_0 = Shader.PropertyToID("_SelfTime");

	// Token: 0x0200254E RID: 9550
	[CompilerGenerated]
	[Serializable]
	public class Class610
	{
		// Token: 0x0601169B RID: 71323 RVA: 0x00234F22 File Offset: 0x00233122
		public bool method_0(LocalDustParticles ldp)
		{
			return !ldp;
		}

		// Token: 0x0400DBDA RID: 56282
		public static readonly LocalDustParticlesParent.Class610 class610_0 = new LocalDustParticlesParent.Class610();

		// Token: 0x0400DBDB RID: 56283
		public static Func<LocalDustParticles, bool> func_0;
	}
}
