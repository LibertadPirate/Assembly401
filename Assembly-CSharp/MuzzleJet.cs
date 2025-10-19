using System;
using UnityEngine;

// Token: 0x020008BE RID: 2238
public class MuzzleJet : MuzzleEffect
{
	// Token: 0x060048AB RID: 18603 RVA: 0x0039ADC4 File Offset: 0x00398FC4
	public static void RandomizeMaterial(Material material, Vector2 cellSize)
	{
		material.SetVector(MuzzleJet.int_0, new Vector4(1f + UnityEngine.Random.value, 1f + UnityEngine.Random.value, 1f + UnityEngine.Random.value, 1f + UnityEngine.Random.value) * 878788.8f);
		Vector2 normalized = new Vector2(0.5f - UnityEngine.Random.value, 0.5f - UnityEngine.Random.value).normalized;
		material.SetVector(MuzzleJet.int_1, new Vector4(normalized.x, normalized.y, -normalized.y, normalized.x));
		material.SetVector(MuzzleJet.int_2, new Vector4((float)UnityEngine.Random.Range(-255, 255) * cellSize.x, (float)UnityEngine.Random.Range(-255, 255) * cellSize.y, 0f, 0f));
	}

	// Token: 0x060048AC RID: 18604 RVA: 0x0039AEAC File Offset: 0x003990AC
	public void method_0(ref int quadNum, MuzzleJet.Particle particle, Vector3 axis, Vector3 position, Vector2 cellSize, Vector2 posNorm, byte commonRnd, float addLengthRnd, Vector3[] vertices, Vector3[] normals, Vector2[] uv0, Vector2[] uv1, Color32[] colors, Vector4[] tangents)
	{
		int num = quadNum;
		int num2 = quadNum + 1;
		int num3 = quadNum + 2;
		int num4 = quadNum + 3;
		quadNum += 4;
		Vector2 vector = new Vector2(0.5f - UnityEngine.Random.value, 0.5f - UnityEngine.Random.value).normalized * particle.Size;
		Vector2 vector2 = new Vector2(vector.y, -vector.x);
		uv1[num] = vector;
		uv1[num2] = -vector2;
		uv1[num3] = -vector;
		uv1[num4] = vector2;
		float num5 = (float)UnityEngine.Random.Range(-255, 255) * cellSize.x;
		float x = cellSize.x + num5;
		float num6 = (float)UnityEngine.Random.Range(-255, 255) * cellSize.y;
		float y = cellSize.y + num6;
		uv0[num] = new Vector2(num5, y);
		uv0[num2] = new Vector2(num5, num6);
		uv0[num3] = new Vector2(x, num6);
		uv0[num4] = new Vector2(x, y);
		float num7 = (particle.Position - posNorm.x) * posNorm.y;
		colors[num] = (colors[num2] = (colors[num3] = (colors[num4] = new Color32(commonRnd, (byte)UnityEngine.Random.Range(127, 255), (byte)(255f * num7), (byte)(255f * this.Chance)))));
		vertices[num] = (vertices[num2] = (vertices[num3] = (vertices[num4] = position + axis * particle.Position)));
		int num8 = num;
		int num9 = num2;
		int num10 = num3;
		normals[num4] = axis;
		normals[num10] = axis;
		normals[num9] = axis;
		normals[num8] = axis;
		tangents[num] = (tangents[num2] = (tangents[num3] = (tangents[num4] = new Vector4(addLengthRnd * num7, particle.AxisShift, particle.RandomShift.x, particle.RandomShift.y))));
	}

	// Token: 0x060048AD RID: 18605 RVA: 0x0039B114 File Offset: 0x00399314
	public void method_1(ref int quadNum, Transform patent, Vector2 cellSize, Vector3[] vertices, Vector3[] normals, Vector2[] uv0, Vector2[] uv1, Color32[] colors, Vector4[] tangents)
	{
		Vector3 axis = (patent == base.transform) ? Vector3.down : (TransformHelperClass.GetRotationRelativeToParent(patent, base.transform) * Vector3.down);
		Vector3 position = (patent == base.transform) ? Vector3.zero : TransformHelperClass.GetPositionRelativeToParent(patent, base.transform);
		float num = float.PositiveInfinity;
		float num2 = float.NegativeInfinity;
		foreach (MuzzleJet.Particle particle in this.Particles)
		{
			num = Mathf.Min(num, particle.Position);
			num2 = Mathf.Max(num2, particle.Position);
		}
		Vector2 posNorm = new Vector2(num, 1f / (num2 - num));
		float addLengthRnd = this.JetBounds.z - this.JetBounds.y;
		byte commonRnd = (byte)(UnityEngine.Random.value * 255f);
		foreach (MuzzleJet.Particle particle2 in this.Particles)
		{
			this.method_0(ref quadNum, particle2, axis, position, cellSize, posNorm, commonRnd, addLengthRnd, vertices, normals, uv0, uv1, colors, tangents);
		}
	}

	// Token: 0x060048AE RID: 18606 RVA: 0x0039B234 File Offset: 0x00399434
	public static Transform UpdateOrCreateMesh(MuzzleJet[] muzzleJets, Transform patent, Material material, Vector2 cellSize)
	{
		int num = 0;
		foreach (MuzzleJet muzzleJet in muzzleJets)
		{
			num += muzzleJet.Particles.Length;
		}
		int num2 = num << 2;
		Vector3[] vertices = new Vector3[num2];
		Vector3[] normals = new Vector3[num2];
		Vector4[] tangents = new Vector4[num2];
		Vector2[] array = new Vector2[num2];
		Vector2[] array2 = new Vector2[num2];
		Color32[] array3 = new Color32[num2];
		int[] array4 = new int[num * 6];
		int j = 0;
		int num3 = 0;
		while (j < num)
		{
			int num4 = j << 2;
			array4[num3++] = num4;
			array4[num3++] = num4 + 1;
			array4[num3++] = num4 + 2;
			array4[num3++] = num4 + 2;
			array4[num3++] = num4 + 3;
			array4[num3++] = num4;
			j++;
		}
		int k = 0;
		int num5 = 0;
		while (k < muzzleJets.Length)
		{
			muzzleJets[k].method_1(ref num5, patent, cellSize, vertices, normals, array, array2, array3, tangents);
			k++;
		}
		Transform transform = patent.Find("MuzzleJetCombinedMesh");
		if (transform == null)
		{
			GameObject gameObject = new GameObject("MuzzleJetCombinedMesh", new Type[]
			{
				typeof(MeshFilter),
				typeof(MeshRenderer)
			});
			gameObject.hideFlags = HideFlags.DontSave;
			transform = gameObject.transform;
			transform.parent = patent;
			transform.localPosition = Vector2.zero;
			transform.localRotation = Quaternion.identity;
			Mesh mesh = new Mesh
			{
				vertices = vertices,
				normals = normals,
				uv = array,
				uv2 = array2,
				triangles = array4,
				colors32 = array3,
				tangents = tangents,
				name = "MuzzleJet UpdateOrCreateMesh"
			};
			mesh.MarkDynamic();
			gameObject.GetComponent<MeshFilter>().mesh = mesh;
			gameObject.GetComponent<Renderer>().material = material;
		}
		else
		{
			Mesh mesh2 = transform.GetComponent<MeshFilter>().sharedMesh;
			if (mesh2 == null)
			{
				mesh2 = new Mesh
				{
					name = "MuzzleJet UpdateOrCreateMesh"
				};
				mesh2.MarkDynamic();
				transform.GetComponent<MeshFilter>().mesh = mesh2;
			}
			else
			{
				mesh2.Clear();
			}
			mesh2.vertices = vertices;
			mesh2.normals = normals;
			mesh2.uv = array;
			mesh2.uv2 = array2;
			mesh2.triangles = array4;
			mesh2.colors32 = array3;
			mesh2.tangents = tangents;
			transform.GetComponent<Renderer>().material = material;
		}
		HotObject hotObject = transform.gameObject.GetComponent<HotObject>();
		if (hotObject == null)
		{
			hotObject = transform.gameObject.AddComponent<HotObject>();
		}
		hotObject.IsApplyAllMaterials = true;
		hotObject.Temperature = new Vector3(0f, 1f, 5f);
		hotObject.SetTemperatureToRenderer();
		return transform;
	}

	// Token: 0x04003E2F RID: 15919
	public const string MeshName = "MuzzleJetCombinedMesh";

	// Token: 0x04003E30 RID: 15920
	public MuzzleJet.Particle[] Particles;

	// Token: 0x04003E31 RID: 15921
	public MuzzleJet.EditorType Type;

	// Token: 0x04003E32 RID: 15922
	public int ParticlesCount = 3;

	// Token: 0x04003E33 RID: 15923
	public Vector3 JetBounds = new Vector3(0f, 1f, 1.5f);

	// Token: 0x04003E34 RID: 15924
	public AnimationCurve PositionDensity = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0.5f),
		new Keyframe(1f, 0.5f)
	});

	// Token: 0x04003E35 RID: 15925
	public AnimationCurve Sizes = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 1f, 1f),
		new Keyframe(1f, 1f, 1f, 1f)
	});

	// Token: 0x04003E36 RID: 15926
	public AnimationCurve RandomShiftsX = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x04003E37 RID: 15927
	public AnimationCurve RandomShiftsY = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x04003E38 RID: 15928
	public AnimationCurve AxisShift = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x04003E39 RID: 15929
	public float SizesMult = 1f;

	// Token: 0x04003E3A RID: 15930
	public float AxisShiftMult = 1f;

	// Token: 0x04003E3B RID: 15931
	public float Chance = 1f;

	// Token: 0x04003E3C RID: 15932
	public Vector2 RandomShiftsMult = Vector2.one;

	// Token: 0x04003E3D RID: 15933
	private static readonly int int_0 = Shader.PropertyToID("_RandomVals");

	// Token: 0x04003E3E RID: 15934
	private static readonly int int_1 = Shader.PropertyToID("_RotMx");

	// Token: 0x04003E3F RID: 15935
	private static readonly int int_2 = Shader.PropertyToID("_CellShift");

	// Token: 0x02002573 RID: 9587
	public enum EditorType
	{
		// Token: 0x0400DCDA RID: 56538
		CurveDriven,
		// Token: 0x0400DCDB RID: 56539
		Manually
	}

	// Token: 0x02002574 RID: 9588
	[Serializable]
	public class Particle
	{
		// Token: 0x0400DCDC RID: 56540
		public float Position;

		// Token: 0x0400DCDD RID: 56541
		public float Size = 1f;

		// Token: 0x0400DCDE RID: 56542
		public Vector2 RandomShift;

		// Token: 0x0400DCDF RID: 56543
		public float AxisShift;
	}
}
