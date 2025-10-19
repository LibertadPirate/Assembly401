using System;
using UnityEngine;

// Token: 0x020007AE RID: 1966
public class RoadsGeneratorFixed : MonoBehaviour
{
	// Token: 0x06004192 RID: 16786 RVA: 0x00371154 File Offset: 0x0036F354
	public void Awake()
	{
		this.int_0 = this.OneSideAdditionalPointsAmount * 2 + 1;
		this.method_0(this._roadPoints);
		foreach (RoadsGeneratorFixed.RoadPoint roadPoint in this._roadPoints)
		{
			this.method_1(roadPoint, roadPoint.Point.right);
			Vector3[] points = roadPoint.Points;
			for (int j = 0; j < points.Length; j++)
			{
				Debug.DrawRay(points[j], Vector3.up, Color.green, 900f);
			}
		}
		Mesh mesh = new Mesh
		{
			name = "RoadsGeneratorFixed Mesh"
		};
		mesh.vertices = this.method_2(this._roadPoints);
		mesh.triangles = this.method_3(mesh.vertices);
		mesh.normals = this.method_4(this._roadPoints);
		foreach (RoadsGeneratorFixed.RoadPoint roadPoint2 in this._roadPoints)
		{
			for (int k = 0; k < roadPoint2.Points.Length; k++)
			{
				Debug.DrawRay(roadPoint2.Points[k], roadPoint2.Normals[k], Color.yellow, 900f);
			}
		}
		mesh.uv = this.method_5(this._roadPoints, mesh.vertexCount);
		GameObject gameObject = new GameObject("road");
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.rotation = Quaternion.identity;
		gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
		gameObject.AddComponent<MeshRenderer>().material = this._material;
	}

	// Token: 0x06004193 RID: 16787 RVA: 0x001A343A File Offset: 0x001A163A
	public void method_0(RoadsGeneratorFixed.RoadPoint[] points)
	{
	}

	// Token: 0x06004194 RID: 16788 RVA: 0x003712E4 File Offset: 0x0036F4E4
	public void method_1(RoadsGeneratorFixed.RoadPoint roadPoint, Vector3 direction)
	{
		float d = roadPoint.Width / (float)(2 * this.OneSideAdditionalPointsAmount);
		roadPoint.Points = new Vector3[this.OneSideAdditionalPointsAmount * 2 + 1];
		roadPoint.Normals = new Vector3[roadPoint.Points.Length];
		roadPoint.Points[roadPoint.Points.Length / 2 + 1] = roadPoint.Point.position;
		for (int i = 0; i < this.OneSideAdditionalPointsAmount * 2 + 1; i++)
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(roadPoint.Point.position + direction * d * (float)(i - this.OneSideAdditionalPointsAmount) + new Vector3(0f, this._halfRaycastLength), Vector3.down, out raycastHit, this._halfRaycastLength * 2f, this._mask))
			{
				roadPoint.Points[i] = raycastHit.point + new Vector3(0f, this._offsetAmount);
				roadPoint.Normals[i] = raycastHit.normal;
				if (i > 0)
				{
					Debug.DrawLine(roadPoint.Points[i - 1], roadPoint.Points[i], Color.red, 150f);
				}
			}
		}
	}

	// Token: 0x06004195 RID: 16789 RVA: 0x00371430 File Offset: 0x0036F630
	public Vector3[] method_2(RoadsGeneratorFixed.RoadPoint[] roadPoints)
	{
		Vector3[] array = new Vector3[this._roadPoints.Length * this.OneSideAdditionalPointsAmount * 2 + this._roadPoints.Length];
		int num = this.OneSideAdditionalPointsAmount * 2 + 1;
		for (int i = 0; i < roadPoints.Length; i++)
		{
			for (int j = 0; j < num; j++)
			{
				array[i * num + j] = roadPoints[i].Points[j];
			}
		}
		return array;
	}

	// Token: 0x06004196 RID: 16790 RVA: 0x0037149C File Offset: 0x0036F69C
	public int[] method_3(Vector3[] vert)
	{
		int[] array = new int[(vert.Length - this.int_0) * 6];
		for (int i = 0; i < vert.Length - this.int_0; i++)
		{
			if ((i + 1) % this.int_0 != 0 || i == 0)
			{
				array[i * 6] = i;
				array[i * 6 + 1] = i + this.int_0;
				array[i * 6 + 2] = i + 1;
				array[i * 6 + 3] = i + 1;
				array[i * 6 + 4] = i + this.int_0;
				array[i * 6 + 5] = i + this.int_0 + 1;
			}
		}
		return array;
	}

	// Token: 0x06004197 RID: 16791 RVA: 0x0037152C File Offset: 0x0036F72C
	public Vector3[] method_4(RoadsGeneratorFixed.RoadPoint[] roadPoints)
	{
		Vector3[] array = new Vector3[this._roadPoints.Length * this.OneSideAdditionalPointsAmount * 2 + this._roadPoints.Length];
		int num = this.OneSideAdditionalPointsAmount * 2 + 1;
		for (int i = 0; i < roadPoints.Length; i++)
		{
			for (int j = 0; j < num; j++)
			{
				array[i * num + j] = roadPoints[i].Normals[j];
			}
		}
		return array;
	}

	// Token: 0x06004198 RID: 16792 RVA: 0x00371598 File Offset: 0x0036F798
	public Vector2[] method_5(RoadsGeneratorFixed.RoadPoint[] points, int vertLen)
	{
		int num = 0;
		float x = 0f;
		float num2 = points[0].Width / (float)(this.int_0 - 1) / this._textureLength;
		Vector2[] array = new Vector2[vertLen];
		int num3 = 0;
		for (int i = 0; i < vertLen; i++)
		{
			if (i % this.int_0 == 0 && i != 0)
			{
				num3 = 0;
				num++;
				num2 = points[num].Width / (float)(this.int_0 - 1) / this._textureLength;
				if (num < points.Length && i != 0)
				{
					x = (points[num - 1].Point.position - points[num].Point.position).magnitude / this._textureLength;
				}
			}
			array[i] = new Vector2(x, num2 * (float)num3);
			num3++;
		}
		return array;
	}

	// Token: 0x04003520 RID: 13600
	[SerializeField]
	private Material _material;

	// Token: 0x04003521 RID: 13601
	[SerializeField]
	private float _textureLength = 0.5f;

	// Token: 0x04003522 RID: 13602
	[SerializeField]
	private float _offsetAmount = 0.1f;

	// Token: 0x04003523 RID: 13603
	[SerializeField]
	private float _halfRaycastLength = 10f;

	// Token: 0x04003524 RID: 13604
	[SerializeField]
	public int OneSideAdditionalPointsAmount;

	// Token: 0x04003525 RID: 13605
	[SerializeField]
	private LayerMask _mask;

	// Token: 0x04003526 RID: 13606
	[SerializeField]
	private RoadsGeneratorFixed.RoadPoint[] _roadPoints = new RoadsGeneratorFixed.RoadPoint[0];

	// Token: 0x04003527 RID: 13607
	private int int_0;

	// Token: 0x020024EF RID: 9455
	[Serializable]
	public class RoadPoint
	{
		// Token: 0x0400DA4D RID: 55885
		public Transform Point;

		// Token: 0x0400DA4E RID: 55886
		public float Width;

		// Token: 0x0400DA4F RID: 55887
		[HideInInspector]
		public Vector3[] Points;

		// Token: 0x0400DA50 RID: 55888
		[HideInInspector]
		public Vector3[] Normals;
	}
}
