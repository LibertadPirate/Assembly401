using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000903 RID: 2307
public abstract class BaseFracture : MonoBehaviour
{
	// Token: 0x17000AEE RID: 2798
	// (get) Token: 0x06004AAF RID: 19119 RVA: 0x001A9739 File Offset: 0x001A7939
	// (set) Token: 0x06004AB0 RID: 19120 RVA: 0x001A9741 File Offset: 0x001A7941
	public bool Boolean_0 { get; set; }

	// Token: 0x17000AEF RID: 2799
	// (get) Token: 0x06004AB1 RID: 19121 RVA: 0x001A974A File Offset: 0x001A794A
	public List<Shard> List_0
	{
		get
		{
			return this.FinishedShards;
		}
	}

	// Token: 0x06004AB2 RID: 19122
	public abstract IEnumerator SpreadFracture(Vector3[] points);

	// Token: 0x06004AB3 RID: 19123
	public abstract void ImmediateFracture(Vector3[] points);

	// Token: 0x06004AB4 RID: 19124 RVA: 0x003AA0F8 File Offset: 0x003A82F8
	public void BeginFracture(Vector3 point, float size = 0.5f)
	{
		if (this.Boolean_0)
		{
			return;
		}
		this.Boolean_0 = true;
		Vector3[] array = new Vector3[this.Shards.Random()];
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 b = UnityEngine.Random.insideUnitSphere * size;
			array[i] = base.transform.InverseTransformPoint(point) + b;
		}
		if (this._immediate)
		{
			this.ImmediateFracture(array);
			return;
		}
		base.StartCoroutine(this.SpreadFracture(array));
	}

	// Token: 0x06004AB5 RID: 19125 RVA: 0x001A9752 File Offset: 0x001A7952
	public void Destroy(Vector3 point, float force)
	{
		this.BeginFracture(point, force);
	}

	// Token: 0x06004AB6 RID: 19126 RVA: 0x003AA178 File Offset: 0x003A8378
	public void InitializeDestruction()
	{
		this.MaxBounds = base.transform.lossyScale / 2f;
		this.MinBounds = -this.MaxBounds;
		base.GetComponent<Collider>().enabled = false;
		if (!base.GetComponent<Rigidbody>())
		{
			return;
		}
		base.GetComponent<Rigidbody>().isKinematic = true;
	}

	// Token: 0x06004AB7 RID: 19127 RVA: 0x003AA1D8 File Offset: 0x003A83D8
	public void FinalizeDestruction()
	{
		foreach (Shard shard in this.FinishedShards)
		{
			shard.GetComponent<Rigidbody>().isKinematic = false;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06004AB8 RID: 19128 RVA: 0x003AA23C File Offset: 0x003A843C
	public void GetVerticesInPlane()
	{
		this.Vertices.Clear();
		this.PlaneIndices.Clear();
		for (int i = 0; i < this.Planes.Count; i++)
		{
			for (int j = i + 1; j < this.Planes.Count; j++)
			{
				Vector3 a = Vector3.Cross(this.Planes[i], this.Planes[j]);
				if ((double)a.sqrMagnitude > 0.001)
				{
					for (int k = j + 1; k < this.Planes.Count; k++)
					{
						Vector3 vector = Vector3.Cross(this.Planes[j], this.Planes[k]);
						Vector3 a2 = Vector3.Cross(this.Planes[k], this.Planes[i]);
						if ((double)vector.sqrMagnitude > 0.001 && (double)a2.sqrMagnitude > 0.001)
						{
							float num = Vector3.Dot(this.Planes[i], vector);
							if ((double)Mathf.Abs(num) > 0.001)
							{
								Vector3 vector2 = (vector * this.Planes[i].w + a2 * this.Planes[j].w + a * this.Planes[k].w) * -1f / num;
								int l;
								for (l = 0; l < this.Planes.Count; l++)
								{
									Vector4 vector3 = this.Planes[l];
									if ((double)Vector3.Dot(vector3, vector2) + (double)vector3.w > 0.001)
									{
										break;
									}
								}
								if (l == this.Planes.Count)
								{
									this.Vertices.Add(vector2);
									this.PlaneIndices.Add(i);
									this.PlaneIndices.Add(j);
									this.PlaneIndices.Add(k);
								}
							}
						}
					}
				}
			}
		}
		this.Vertices = GClass981.DedupCollectionWithRandom(this.Vertices);
		this.PlaneIndices = GClass981.DedupCollection<int>(this.PlaneIndices);
		this.PlaneIndices.Sort();
	}

	// Token: 0x06004AB9 RID: 19129 RVA: 0x003AA4C0 File Offset: 0x003A86C0
	public void CreateShardMesh(Vector3 point)
	{
		Shard shard = Shard.smethod_0(base.gameObject, this.NewVertices, this.NewTriangles, this.NewUVs);
		if (shard == null)
		{
			return;
		}
		shard.transform.position = base.transform.position + base.transform.TransformDirection(point);
		shard.transform.rotation = base.transform.rotation;
		shard.GetComponent<Rigidbody>().mass = base.GetComponent<Rigidbody>().mass / (float)this.Shards.Random();
		shard.GetComponent<Rigidbody>().isKinematic = true;
		this.FinishedShards.Add(shard);
	}

	// Token: 0x06004ABA RID: 19130 RVA: 0x001A975C File Offset: 0x001A795C
	public BaseFracture()
	{
	}

	// Token: 0x0400414F RID: 16719
	protected static readonly Vector4[] InitPlanes = new Vector4[]
	{
		Vector3.right,
		Vector3.up,
		Vector3.forward,
		Vector3.left,
		Vector3.down,
		Vector3.back
	};

	// Token: 0x04004150 RID: 16720
	[SerializeField]
	private bool _immediate;

	// Token: 0x04004151 RID: 16721
	[SerializeField]
	protected RangedInt Shards;

	// Token: 0x04004152 RID: 16722
	[SerializeField]
	protected int ShardsPerFrame;

	// Token: 0x04004153 RID: 16723
	protected List<Shard> FinishedShards = new List<Shard>();

	// Token: 0x04004154 RID: 16724
	protected Vector3 MaxBounds;

	// Token: 0x04004155 RID: 16725
	protected Vector3 MinBounds;

	// Token: 0x04004156 RID: 16726
	protected Vector3[] NewVertices;

	// Token: 0x04004157 RID: 16727
	protected Vector2[] NewUVs;

	// Token: 0x04004158 RID: 16728
	protected int[] NewTriangles;

	// Token: 0x04004159 RID: 16729
	protected List<Vector3> Vertices = new List<Vector3>();

	// Token: 0x0400415A RID: 16730
	protected List<int> PlaneIndices = new List<int>();

	// Token: 0x0400415B RID: 16731
	protected readonly List<Vector4> Planes = new List<Vector4>();

	// Token: 0x0400415C RID: 16732
	[CompilerGenerated]
	private bool bool_0;
}
