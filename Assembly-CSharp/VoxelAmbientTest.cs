using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008AD RID: 2221
[ExecuteInEditMode]
public class VoxelAmbientTest : MonoBehaviour
{
	// Token: 0x0600485A RID: 18522 RVA: 0x00399274 File Offset: 0x00397474
	public void OnEnable()
	{
		VoxelAmbientTest.Class620 @class = new VoxelAmbientTest.Class620(this.PixelsX << this.Upsample, this.PixelsY << this.Upsample, this.PixelsZ << this.Upsample);
		bool[] obstacles = @class.GetObstacles(this.GridPosition);
		LinkedList<int> sunLight = @class.GetSunLight(obstacles);
		int[][] axes;
		float[] intensities;
		Vector3[] vectors;
		this.method_1(this.LightRange, out axes, out intensities, out vectors);
		float[] light = @class.GetLight(obstacles, sunLight, axes, intensities);
		Color[] array = @class.GetDirected(light, axes, vectors, this.NormalsContrast);
		for (int i = 0; i < obstacles.Length; i++)
		{
			if (obstacles[i])
			{
				array[i].a = this.WallLightness;
			}
		}
		VoxelAmbientTest.Class620 class2;
		array = @class.Downsample(array, this.Upsample, out class2);
		Texture3D tex = class2.GetTex(array);
		if (this.Material != null)
		{
			this.Material.SetTexture(VoxelAmbientTest.int_0, tex);
		}
		this.Tex = tex;
	}

	// Token: 0x0600485B RID: 18523 RVA: 0x001A7F86 File Offset: 0x001A6186
	public void OnValidate()
	{
	}

	// Token: 0x0600485C RID: 18524 RVA: 0x00399370 File Offset: 0x00397570
	public void OnDrawGizmosSelected()
	{
		if (!this.DebugDrawGrid)
		{
			return;
		}
		Gizmos.matrix = this.GridPosition.localToWorldMatrix;
		Vector3 vector = new Vector3(1f / (float)this.PixelsX, 1f / (float)this.PixelsY, 1f / (float)this.PixelsZ);
		Vector3 vector2 = vector * 0.5f;
		for (int i = 0; i < this.PixelsX; i += 2)
		{
			Gizmos.DrawWireCube(new Vector3((float)i * vector.x + vector2.x, 0.5f, 0.5f), new Vector3(vector.x, 1f, 1f));
		}
		for (int j = 0; j < this.PixelsY; j += 2)
		{
			Gizmos.DrawWireCube(new Vector3(0.5f, (float)j * vector.y + vector2.y, 0.5f), new Vector3(1f, vector.y, 1f));
		}
		for (int k = 0; k < this.PixelsZ; k += 2)
		{
			Gizmos.DrawWireCube(new Vector3(0.5f, 0.5f, (float)k * vector.z + vector2.z), new Vector3(1f, 1f, vector.z));
		}
	}

	// Token: 0x0600485D RID: 18525 RVA: 0x003994B4 File Offset: 0x003976B4
	public bool[] method_0()
	{
		if (this.GridPosition == null)
		{
			return null;
		}
		bool[] array = new bool[this.PixelsX * this.PixelsY * this.PixelsZ];
		Vector3 b = new Vector3(1f / (float)this.PixelsX, 1f / (float)this.PixelsY, 1f / (float)this.PixelsZ);
		Vector3 lossyScale = this.GridPosition.lossyScale;
		Vector3 halfExtents = new Vector3(lossyScale.x / (float)this.PixelsX, lossyScale.y / (float)this.PixelsY, lossyScale.z / (float)this.PixelsZ) * 0.5f;
		Quaternion rotation = this.GridPosition.rotation;
		int i = 0;
		int num = 0;
		while (i < this.PixelsZ)
		{
			for (int j = 0; j < this.PixelsY; j++)
			{
				int k = 0;
				while (k < this.PixelsX)
				{
					Vector3 position = Vector3.Scale(new Vector3((float)k + 0.5f, (float)j + 0.5f, (float)i + 0.5f), b);
					Vector3 center = this.GridPosition.TransformPoint(position);
					array[num] = Physics.CheckBox(center, halfExtents, rotation);
					k++;
					num++;
				}
			}
			i++;
		}
		return array;
	}

	// Token: 0x0600485E RID: 18526 RVA: 0x00399600 File Offset: 0x00397800
	public void method_1(float lightRange, out int[][] axes, out float[] intensities, out Vector3[] vectors)
	{
		axes = new int[26][];
		intensities = new float[26];
		vectors = new Vector3[26];
		if (this.GridPosition == null)
		{
			return;
		}
		Vector3 lossyScale = this.GridPosition.lossyScale;
		int i = -1;
		int num = 0;
		while (i <= 1)
		{
			for (int j = -1; j <= 1; j++)
			{
				for (int k = -1; k <= 1; k++)
				{
					if (i != 0 || j != 0 || k != 0)
					{
						axes[num] = new int[]
						{
							i,
							j,
							k
						};
						Vector3 a = Vector3.Scale(new Vector3((float)i, (float)j, (float)k), lossyScale);
						intensities[num] = a.magnitude / lightRange;
						float magnitude = a.magnitude;
						vectors[num] = a / (magnitude * magnitude);
						num++;
					}
				}
			}
			i++;
		}
	}

	// Token: 0x04003DBE RID: 15806
	public int PixelsX;

	// Token: 0x04003DBF RID: 15807
	public int PixelsY;

	// Token: 0x04003DC0 RID: 15808
	public int PixelsZ;

	// Token: 0x04003DC1 RID: 15809
	[Space]
	public int Upsample;

	// Token: 0x04003DC2 RID: 15810
	[Space]
	public float LightRange = 1f;

	// Token: 0x04003DC3 RID: 15811
	public float NormalsContrast = 1f;

	// Token: 0x04003DC4 RID: 15812
	public float WallLightness;

	// Token: 0x04003DC5 RID: 15813
	[Space]
	public Transform GridPosition;

	// Token: 0x04003DC6 RID: 15814
	public Material Material;

	// Token: 0x04003DC7 RID: 15815
	public Texture3D Tex;

	// Token: 0x04003DC8 RID: 15816
	public Vector4 DebugVec;

	// Token: 0x04003DC9 RID: 15817
	public bool DebugDrawGrid;

	// Token: 0x04003DCA RID: 15818
	private static readonly int int_0 = Shader.PropertyToID("_MainTex");

	// Token: 0x02002570 RID: 9584
	public class Class620
	{
		// Token: 0x060116C0 RID: 71360 RVA: 0x00235070 File Offset: 0x00233270
		public Class620(int pixelsX, int pixelsY, int pixelsZ)
		{
			this.Int_0 = pixelsX;
			this.Int_1 = pixelsY;
			this.Int_2 = pixelsZ;
			this.Int_3 = this.Int_0 * this.Int_1;
		}

		// Token: 0x060116C1 RID: 71361 RVA: 0x00660250 File Offset: 0x0065E450
		public bool[] GetObstacles(Transform gridPosition)
		{
			bool[] array = new bool[this.Int_0 * this.Int_1 * this.Int_2];
			Vector3 b = new Vector3(1f / (float)this.Int_0, 1f / (float)this.Int_1, 1f / (float)this.Int_2);
			Vector3 lossyScale = gridPosition.lossyScale;
			Vector3 halfExtents = new Vector3(lossyScale.x / (float)this.Int_0, lossyScale.y / (float)this.Int_1, lossyScale.z / (float)this.Int_2) * 0.5f;
			Quaternion rotation = gridPosition.rotation;
			int i = 0;
			int num = 0;
			while (i < this.Int_2)
			{
				for (int j = 0; j < this.Int_1; j++)
				{
					int k = 0;
					while (k < this.Int_0)
					{
						Vector3 position = Vector3.Scale(new Vector3((float)k + 0.5f, (float)j + 0.5f, (float)i + 0.5f), b);
						Vector3 center = gridPosition.TransformPoint(position);
						array[num] = Physics.CheckBox(center, halfExtents, rotation);
						k++;
						num++;
					}
				}
				i++;
			}
			return array;
		}

		// Token: 0x060116C2 RID: 71362 RVA: 0x00660378 File Offset: 0x0065E578
		public LinkedList<int> GetSunLight(bool[] obstacles)
		{
			int x = this.Int_0 - 1;
			int num = this.Int_1 - 1;
			int z = this.Int_2 - 1;
			HashSet<int> hashSet = new HashSet<int>();
			for (int i = 0; i < this.Int_0; i++)
			{
				for (int j = 0; j < this.Int_2; j++)
				{
					for (int k = num; k >= 0; k--)
					{
						int num2 = this.method_0(i, k, j);
						if (obstacles[num2])
						{
							break;
						}
						hashSet.Add(num2);
					}
				}
			}
			for (int l = 0; l < this.Int_0; l++)
			{
				for (int m = 0; m < this.Int_1; m++)
				{
					int num3 = this.method_0(l, m, 0);
					int num4 = this.method_0(l, m, z);
					if (!obstacles[num3])
					{
						hashSet.Add(num3);
					}
					if (!obstacles[num4])
					{
						hashSet.Add(num4);
					}
				}
			}
			for (int n = 0; n < this.Int_0; n++)
			{
				for (int num5 = 0; num5 < this.Int_2; num5++)
				{
					int num6 = this.method_0(n, 0, num5);
					int num7 = this.method_0(n, num, num5);
					if (!obstacles[num6])
					{
						hashSet.Add(num6);
					}
					if (!obstacles[num7])
					{
						hashSet.Add(num7);
					}
				}
			}
			for (int num8 = 0; num8 < this.Int_1; num8++)
			{
				for (int num9 = 0; num9 < this.Int_2; num9++)
				{
					int num10 = this.method_0(0, num8, num9);
					int num11 = this.method_0(x, num8, num9);
					if (!obstacles[num10])
					{
						hashSet.Add(num10);
					}
					if (!obstacles[num11])
					{
						hashSet.Add(num11);
					}
				}
			}
			return new LinkedList<int>(hashSet);
		}

		// Token: 0x060116C3 RID: 71363 RVA: 0x0066052C File Offset: 0x0065E72C
		public float[] GetLight(bool[] obstacles, LinkedList<int> lights, int[][] axes, float[] intensities)
		{
			int num = this.Int_0 - 1;
			int num2 = this.Int_1 - 1;
			int num3 = this.Int_2 - 1;
			float[] array = new float[obstacles.Length];
			bool[] array2 = new bool[obstacles.Length];
			foreach (int num4 in lights)
			{
				array[num4] = 1f;
				array2[num4] = true;
			}
			List<int> list = new List<int>(26);
			for (LinkedListNode<int> first = lights.First; first != null; first = lights.First)
			{
				int value = first.Value;
				lights.Remove(first);
				int num5;
				int num6;
				int num7;
				this.method_1(value, out num5, out num6, out num7);
				int num8 = (num5 == 0) ? -1 : ((num5 == num) ? 1 : 666);
				int num9 = (num6 == 0) ? -1 : ((num6 == num2) ? 1 : 666);
				int num10 = (num7 == 0) ? -1 : ((num7 == num3) ? 1 : 666);
				float num11 = 0f;
				list.Clear();
				for (int i = 0; i < 26; i++)
				{
					int[] array3 = axes[i];
					if (array3[0] != num8 && array3[1] != num9 && array3[2] != num10)
					{
						int num12 = this.method_0(num5 + array3[0], num6 + array3[1], num7 + array3[2]);
						if (!obstacles[num12])
						{
							if (!array2[num12])
							{
								array2[num12] = true;
								list.Add(num12);
							}
							else
							{
								num11 = Math.Max(num11, array[num12] * (1f - intensities[i]));
							}
						}
					}
				}
				if (num11 > 0.0001f)
				{
					foreach (int value2 in list)
					{
						lights.AddLast(value2);
					}
					array[value] = num11;
				}
			}
			return array;
		}

		// Token: 0x060116C4 RID: 71364 RVA: 0x00660720 File Offset: 0x0065E920
		public Color[] GetDirected(float[] array, int[][] axes, Vector3[] vectors, float NormalContrast)
		{
			Color[] array2 = new Color[this.Int_0 * this.Int_1 * this.Int_2];
			int num = this.Int_0 - 1;
			int num2 = this.Int_1 - 1;
			int num3 = this.Int_2 - 1;
			for (int i = 0; i < array.Length; i++)
			{
				int num4;
				int num5;
				int num6;
				this.method_1(i, out num4, out num5, out num6);
				int num7 = (num4 == 0) ? -1 : ((num4 == num) ? 1 : 666);
				int num8 = (num5 == 0) ? -1 : ((num5 == num2) ? 1 : 666);
				int num9 = (num6 == 0) ? -1 : ((num6 == num3) ? 1 : 666);
				float num10 = array[i];
				int num11 = 0;
				Vector3 vector = default(Vector3);
				for (int j = 0; j < 26; j++)
				{
					int[] array3 = axes[j];
					if (array3[0] != num7 && array3[1] != num8 && array3[2] != num9)
					{
						int num12 = this.method_0(num4 + array3[0], num5 + array3[1], num6 + array3[2]);
						float num13 = array[num12] - num10;
						if (num13 > 0f)
						{
							num13 = Mathf.Sqrt(num13);
						}
						else
						{
							num13 = -Mathf.Sqrt(-num13);
						}
						vector += vectors[j] * num13;
						num11++;
					}
				}
				vector /= (float)num11;
				vector *= NormalContrast;
				array2[i] = new Color(vector.x * 0.5f + 0.5f, vector.y * 0.5f + 0.5f, vector.z * 0.5f + 0.5f, num10);
			}
			return array2;
		}

		// Token: 0x060116C5 RID: 71365 RVA: 0x006608D4 File Offset: 0x0065EAD4
		public Color[] BlurImage(Color[] pixels, int size)
		{
			if (size < 1)
			{
				return pixels;
			}
			Color[] array = new Color[this.Int_0 * this.Int_1 * this.Int_2];
			int i = 0;
			int num = 0;
			while (i < this.Int_2)
			{
				for (int j = 0; j < this.Int_1; j++)
				{
					int k = 0;
					while (k < this.Int_0)
					{
						Color a = pixels[num];
						int num2 = 1;
						for (int l = 1; l < size; l++)
						{
							int num3 = k + l;
							if (num3 >= this.Int_0)
							{
								break;
							}
							a += pixels[this.method_0(num3, j, i)];
							num2++;
						}
						for (int m = 1; m < size; m++)
						{
							int num4 = k - m;
							if (num4 < 0)
							{
								break;
							}
							a += pixels[this.method_0(num4, j, i)];
							num2++;
						}
						array[num] = a / (float)num2;
						k++;
						num++;
					}
				}
				i++;
			}
			int n = 0;
			int num5 = 0;
			while (n < this.Int_2)
			{
				for (int num6 = 0; num6 < this.Int_1; num6++)
				{
					int num7 = 0;
					while (num7 < this.Int_0)
					{
						Color a2 = array[num5];
						int num8 = 1;
						for (int num9 = 1; num9 < size; num9++)
						{
							int num10 = num6 + num9;
							if (num10 >= this.Int_1)
							{
								break;
							}
							a2 += array[this.method_0(num7, num10, n)];
							num8++;
						}
						for (int num11 = 1; num11 < size; num11++)
						{
							int num12 = num6 - num11;
							if (num12 < 0)
							{
								break;
							}
							a2 += array[this.method_0(num7, num12, n)];
							num8++;
						}
						pixels[num5] = a2 / (float)num8;
						num7++;
						num5++;
					}
				}
				n++;
			}
			int num13 = 0;
			int num14 = 0;
			while (num13 < this.Int_2)
			{
				for (int num15 = 0; num15 < this.Int_1; num15++)
				{
					int num16 = 0;
					while (num16 < this.Int_0)
					{
						Color a3 = pixels[num14];
						int num17 = 1;
						for (int num18 = 1; num18 < size; num18++)
						{
							int num19 = num13 + num18;
							if (num19 >= this.Int_2)
							{
								break;
							}
							a3 += pixels[this.method_0(num16, num15, num19)];
							num17++;
						}
						for (int num20 = 1; num20 < size; num20++)
						{
							int num21 = num13 - num20;
							if (num21 < 0)
							{
								break;
							}
							a3 += pixels[this.method_0(num16, num15, num21)];
							num17++;
						}
						array[num14] = a3 / (float)num17;
						num16++;
						num14++;
					}
				}
				num13++;
			}
			return array;
		}

		// Token: 0x060116C6 RID: 71366 RVA: 0x00660BDC File Offset: 0x0065EDDC
		public Color[] Downsample(Color[] pixels, int samples, out VoxelAmbientTest.Class620 im)
		{
			im = new VoxelAmbientTest.Class620(this.Int_0 >> samples, this.Int_1 >> samples, this.Int_2 >> samples);
			if (samples < 1)
			{
				return pixels;
			}
			Color[] array = new Color[im.Int_0 * im.Int_1 * im.Int_2];
			int i = 0;
			int num = 0;
			while (i < this.Int_2)
			{
				for (int j = 0; j < this.Int_1; j++)
				{
					int k = 0;
					while (k < this.Int_0)
					{
						int num2 = im.method_0(k >> samples, j >> samples, i >> samples);
						Color color = array[num2];
						color += pixels[num];
						array[num2] = color;
						k++;
						num++;
					}
				}
				i++;
			}
			float b = 1f / Mathf.Pow((float)(1 << samples), 3f);
			for (int l = 0; l < array.Length; l++)
			{
				array[l] *= b;
			}
			return array;
		}

		// Token: 0x060116C7 RID: 71367 RVA: 0x002350A0 File Offset: 0x002332A0
		public int method_0(int x, int y, int z)
		{
			return x + this.Int_0 * y + this.Int_3 * z;
		}

		// Token: 0x060116C8 RID: 71368 RVA: 0x00660CFC File Offset: 0x0065EEFC
		public void method_1(int id, out int x, out int y, out int z)
		{
			int num;
			z = Math.DivRem(id, this.Int_3, out num);
			y = Math.DivRem(num, this.Int_0, out num);
			x = num;
		}

		// Token: 0x060116C9 RID: 71369 RVA: 0x002350B5 File Offset: 0x002332B5
		public Texture3D GetTex(Color[] pixels)
		{
			Texture3D texture3D = new Texture3D(this.Int_0, this.Int_1, this.Int_2, TextureFormat.ARGB32, false);
			texture3D.SetPixels(pixels);
			texture3D.Apply(false);
			return texture3D;
		}

		// Token: 0x0400DCCE RID: 56526
		[NonSerialized]
		public int Int_0;

		// Token: 0x0400DCCF RID: 56527
		[NonSerialized]
		public int Int_1;

		// Token: 0x0400DCD0 RID: 56528
		[NonSerialized]
		public int Int_2;

		// Token: 0x0400DCD1 RID: 56529
		[NonSerialized]
		public int Int_3;
	}
}
