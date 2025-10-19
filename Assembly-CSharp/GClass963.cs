using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200087C RID: 2172
public class GClass963 : GClass962<StaticDeferredDecal>
{
	// Token: 0x06004653 RID: 18003 RVA: 0x00388AA4 File Offset: 0x00386CA4
	public GClass963.GStruct65 method_4(StaticDeferredDecal decal)
	{
		Vector3 localScale = decal.transform.localScale;
		return new GClass963.GStruct65
		{
			Texture = (decal.DecalMaterial.mainTexture as Texture2D),
			MaxSize = Mathf.Max(Mathf.Max(localScale.x, localScale.y), localScale.z),
			Position = decal.transform.position,
			uvStartEnd = decal.GetUVStartEnd()
		};
	}

	// Token: 0x06004654 RID: 18004 RVA: 0x001A673B File Offset: 0x001A493B
	public GClass963(GClass963 parent, Rect bounds) : base(parent, bounds)
	{
	}

	// Token: 0x06004655 RID: 18005 RVA: 0x001A6745 File Offset: 0x001A4945
	public override GClass962<StaticDeferredDecal> CreateQuadrant(GClass962<StaticDeferredDecal> parent, Rect bounds)
	{
		return new GClass963(parent as GClass963, bounds);
	}

	// Token: 0x06004656 RID: 18006 RVA: 0x00388B20 File Offset: 0x00386D20
	public static Bounds smethod_2()
	{
		return new Bounds
		{
			min = new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity),
			max = new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity)
		};
	}

	// Token: 0x06004657 RID: 18007 RVA: 0x00388B6C File Offset: 0x00386D6C
	public void method_5(GClass963 quadrant, Mesh mesh, GClass963.GDelegate34 preDrawCallback, ref List<StaticDeferredDecal> decalsList, ref List<GClass963.GStruct65> texturesList, ref Bounds boundsToSet)
	{
		if (quadrant != null)
		{
			ValueTuple<List<StaticDeferredDecal>, List<GClass963.GStruct65>, Bounds> valueTuple = quadrant.ConstructSubtreeCommandBuffers(mesh, preDrawCallback);
			List<StaticDeferredDecal> item = valueTuple.Item1;
			List<GClass963.GStruct65> item2 = valueTuple.Item2;
			Bounds item3 = valueTuple.Item3;
			decalsList.AddRange(item);
			texturesList.AddRange(item2);
			if (!this.method_6(ref item3))
			{
				if (this.method_6(ref boundsToSet))
				{
					boundsToSet = new Bounds(item3.center, item3.size);
					return;
				}
				boundsToSet.Encapsulate(item3);
			}
		}
	}

	// Token: 0x06004658 RID: 18008 RVA: 0x001A6753 File Offset: 0x001A4953
	public bool method_6(ref Bounds b)
	{
		return float.IsNaN(b.size.x) || float.IsNaN(b.size.y) || float.IsNaN(b.size.z);
	}

	// Token: 0x06004659 RID: 18009 RVA: 0x00388BE4 File Offset: 0x00386DE4
	public ValueTuple<List<StaticDeferredDecal>, List<GClass963.GStruct65>, Bounds> ConstructSubtreeCommandBuffers(Mesh mesh, GClass963.GDelegate34 preDrawCallback)
	{
		this.Bounds_0 = GClass963.Bounds_1;
		List<StaticDeferredDecal> collection = new List<StaticDeferredDecal>();
		List<StaticDeferredDecal> collection2 = new List<StaticDeferredDecal>();
		List<StaticDeferredDecal> collection3 = new List<StaticDeferredDecal>();
		List<StaticDeferredDecal> collection4 = new List<StaticDeferredDecal>();
		List<StaticDeferredDecal> list = new List<StaticDeferredDecal>();
		List<GClass963.GStruct65> collection5 = new List<GClass963.GStruct65>();
		List<GClass963.GStruct65> collection6 = new List<GClass963.GStruct65>();
		List<GClass963.GStruct65> collection7 = new List<GClass963.GStruct65>();
		List<GClass963.GStruct65> collection8 = new List<GClass963.GStruct65>();
		List<GClass963.GStruct65> list2 = new List<GClass963.GStruct65>();
		this.method_5(this.Gclass962_1 as GClass963, mesh, preDrawCallback, ref collection, ref collection5, ref this.Bounds_0);
		this.method_5(this.Gclass962_2 as GClass963, mesh, preDrawCallback, ref collection2, ref collection6, ref this.Bounds_0);
		this.method_5(this.Gclass962_3 as GClass963, mesh, preDrawCallback, ref collection3, ref collection7, ref this.Bounds_0);
		this.method_5(this.Gclass962_4 as GClass963, mesh, preDrawCallback, ref collection4, ref collection8, ref this.Bounds_0);
		list.AddRange(collection);
		list.AddRange(collection2);
		list.AddRange(collection3);
		list.AddRange(collection4);
		list2.AddRange(collection5);
		list2.AddRange(collection6);
		list2.AddRange(collection7);
		list2.AddRange(collection8);
		if (this.List_0 != null)
		{
			List<StaticDeferredDecal> list3 = new List<StaticDeferredDecal>();
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			GClass963.ComputeDecalMinMaxPoints(this.List_0[0].Node, ref zero, ref zero2, mesh);
			Bounds bounds = new Bounds((zero + zero2) * 0.5f, zero2 - zero);
			foreach (GClass961<StaticDeferredDecal> gclass in this.List_0)
			{
				list.Add(gclass.Node);
				list3.Add(gclass.Node);
				GClass963.ComputeDecalMinMaxPoints(gclass.Node, ref zero, ref zero2, mesh);
				bounds.Encapsulate(new Bounds((zero + zero2) * 0.5f, zero2 - zero));
				list2.Add(this.method_4(gclass.Node));
			}
			GClass963.GenerateOwnCommandBufferForQuadrant(this, list3, mesh, preDrawCallback);
			this._ownDecalsCommandBuffer.name = "Own_" + base.Rect_0.min.ToString() + "_" + base.Rect_0.max.ToString();
			if (!this.method_6(ref bounds))
			{
				if (this.method_6(ref this.Bounds_0))
				{
					this.Bounds_0 = new Bounds(bounds.center, bounds.size);
				}
				else
				{
					this.Bounds_0.Encapsulate(bounds);
				}
			}
		}
		if (list.Count > 0)
		{
			GClass963.GenerateCommandBufferForQuadrant(this, list, mesh, preDrawCallback);
			this._subtreeCommandBuffer.name = "Subtree_" + base.Rect_0.min.ToString() + "_" + base.Rect_0.max.ToString();
		}
		return new ValueTuple<List<StaticDeferredDecal>, List<GClass963.GStruct65>, Bounds>(list, list2, this.Bounds_0);
	}

	// Token: 0x0600465A RID: 18010 RVA: 0x00388F18 File Offset: 0x00387118
	public void GetCommandBuffers(GClass2380 frustum, ref List<CommandBuffer> commandBuffers, int maxDepth)
	{
		GClass2380.IntersectionType boxIntersection = frustum.GetBoxIntersection(ref this.Bounds_0, 0f);
		bool flag = maxDepth > 0 && (this.Gclass962_1 != null || this.Gclass962_2 != null || this.Gclass962_3 != null || this.Gclass962_4 != null);
		if (boxIntersection == GClass2380.IntersectionType.Contains)
		{
			if (this._subtreeCommandBuffer != null)
			{
				commandBuffers.Add(this._subtreeCommandBuffer);
			}
			return;
		}
		if (boxIntersection == GClass2380.IntersectionType.Intersects)
		{
			if (flag)
			{
				if (this.Gclass962_1 != null)
				{
					(this.Gclass962_1 as GClass963).GetCommandBuffers(frustum, ref commandBuffers, maxDepth - 1);
				}
				if (this.Gclass962_2 != null)
				{
					(this.Gclass962_2 as GClass963).GetCommandBuffers(frustum, ref commandBuffers, maxDepth - 1);
				}
				if (this.Gclass962_3 != null)
				{
					(this.Gclass962_3 as GClass963).GetCommandBuffers(frustum, ref commandBuffers, maxDepth - 1);
				}
				if (this.Gclass962_4 != null)
				{
					(this.Gclass962_4 as GClass963).GetCommandBuffers(frustum, ref commandBuffers, maxDepth - 1);
					return;
				}
			}
			else if (this._subtreeCommandBuffer != null)
			{
				commandBuffers.Add(this._subtreeCommandBuffer);
			}
		}
	}

	// Token: 0x0600465B RID: 18011 RVA: 0x00389014 File Offset: 0x00387214
	public void RecordCommandBuffer(GClass2380 frustum, CommandBuffer commandBuffer, int maxDepth, Mesh mesh)
	{
		GClass2380.IntersectionType boxIntersection = frustum.GetBoxIntersection(ref this.Bounds_0, 0f);
		bool flag = maxDepth > 0 && (this.Gclass962_1 != null || this.Gclass962_2 != null || this.Gclass962_3 != null || this.Gclass962_4 != null);
		if (boxIntersection == GClass2380.IntersectionType.Contains)
		{
			GClass963.RecordCommandBufferForQuadrant(this, commandBuffer, mesh);
			return;
		}
		if (boxIntersection == GClass2380.IntersectionType.Intersects)
		{
			if (flag)
			{
				if (this.Gclass962_1 != null)
				{
					(this.Gclass962_1 as GClass963).RecordCommandBuffer(frustum, commandBuffer, maxDepth - 1, mesh);
				}
				if (this.Gclass962_2 != null)
				{
					(this.Gclass962_2 as GClass963).RecordCommandBuffer(frustum, commandBuffer, maxDepth - 1, mesh);
				}
				if (this.Gclass962_3 != null)
				{
					(this.Gclass962_3 as GClass963).RecordCommandBuffer(frustum, commandBuffer, maxDepth - 1, mesh);
				}
				if (this.Gclass962_4 != null)
				{
					(this.Gclass962_4 as GClass963).RecordCommandBuffer(frustum, commandBuffer, maxDepth - 1, mesh);
					return;
				}
			}
			else
			{
				GClass963.RecordCommandBufferForQuadrant(this, commandBuffer, mesh);
			}
		}
	}

	// Token: 0x0600465C RID: 18012 RVA: 0x00389100 File Offset: 0x00387300
	public static string smethod_3(StaticDeferredDecal decal)
	{
		return decal.DecalQueue.ToString() + decal.DecalMaterial.GetHashCode().ToString();
	}

	// Token: 0x0600465D RID: 18013 RVA: 0x00389134 File Offset: 0x00387334
	public static Dictionary<string, List<StaticDeferredDecal>> smethod_4(List<StaticDeferredDecal> decals)
	{
		Dictionary<string, List<StaticDeferredDecal>> dictionary = new Dictionary<string, List<StaticDeferredDecal>>();
		foreach (StaticDeferredDecal staticDeferredDecal in decals)
		{
			string key = GClass963.smethod_3(staticDeferredDecal);
			if (dictionary.ContainsKey(key))
			{
				dictionary[key].Add(staticDeferredDecal);
			}
			else
			{
				dictionary.Add(key, new List<StaticDeferredDecal>
				{
					staticDeferredDecal
				});
			}
		}
		return dictionary;
	}

	// Token: 0x0600465E RID: 18014 RVA: 0x003891BC File Offset: 0x003873BC
	public static void GenerateCommandBufferForQuadrant(GClass963 q, List<StaticDeferredDecal> decals, Mesh mesh, GClass963.GDelegate34 preDrawCallback)
	{
		Dictionary<string, List<StaticDeferredDecal>> dictionary = GClass963.smethod_4(decals);
		q.method_7();
		q.SortedList_0 = new SortedList<string, GClass969>();
		if (q._subtreeCommandBuffer == null)
		{
			q._subtreeCommandBuffer = new CommandBuffer();
		}
		q._subtreeCommandBuffer.Clear();
		if (preDrawCallback != null)
		{
			preDrawCallback(q._subtreeCommandBuffer);
		}
		foreach (string key in dictionary.Keys)
		{
			List<StaticDeferredDecal> list = dictionary[key];
			GClass969 gclass = new GClass969();
			q.SortedList_0.Add(key, gclass);
			Material material = new Material(list[0].DecalMaterial);
			gclass.InitBuffers(material, list.Count, mesh);
			gclass.UpdateBuffers(list, mesh, q.Bounds_0);
		}
		foreach (KeyValuePair<string, GClass969> keyValuePair in q.SortedList_0)
		{
			q._subtreeCommandBuffer.DrawMeshInstancedIndirect(mesh, 0, keyValuePair.Value.Material, -1, keyValuePair.Value.ArgsBuffer);
		}
	}

	// Token: 0x0600465F RID: 18015 RVA: 0x00389300 File Offset: 0x00387500
	public static void GenerateOwnCommandBufferForQuadrant(GClass963 q, List<StaticDeferredDecal> decals, Mesh mesh, GClass963.GDelegate34 preDrawCallback)
	{
		Dictionary<string, List<StaticDeferredDecal>> dictionary = GClass963.smethod_4(decals);
		q.method_8();
		q.SortedList_1 = new SortedList<string, GClass969>();
		if (q._ownDecalsCommandBuffer == null)
		{
			q._ownDecalsCommandBuffer = new CommandBuffer();
		}
		q._ownDecalsCommandBuffer.Clear();
		if (preDrawCallback != null)
		{
			preDrawCallback(q._ownDecalsCommandBuffer);
		}
		foreach (string key in dictionary.Keys)
		{
			List<StaticDeferredDecal> list = dictionary[key];
			GClass969 gclass = new GClass969();
			q.SortedList_1.Add(key, gclass);
			Material material = new Material(list[0].DecalMaterial);
			gclass.InitBuffers(material, list.Count, mesh);
			gclass.UpdateBuffers(list, mesh, q.Bounds_0);
		}
		foreach (KeyValuePair<string, GClass969> keyValuePair in q.SortedList_1)
		{
			q._ownDecalsCommandBuffer.DrawMeshInstancedIndirect(mesh, 0, keyValuePair.Value.Material, -1, keyValuePair.Value.ArgsBuffer);
		}
	}

	// Token: 0x06004660 RID: 18016 RVA: 0x00389444 File Offset: 0x00387644
	public static void RecordCommandBufferForQuadrant(GClass963 q, CommandBuffer cmdBuf, Mesh mesh)
	{
		if (q.SortedList_0 != null)
		{
			foreach (KeyValuePair<string, GClass969> keyValuePair in q.SortedList_0)
			{
				cmdBuf.DrawMeshInstancedIndirect(mesh, 0, keyValuePair.Value.Material, -1, keyValuePair.Value.ArgsBuffer);
			}
		}
		if (q.SortedList_1 != null)
		{
			foreach (KeyValuePair<string, GClass969> keyValuePair2 in q.SortedList_1)
			{
				cmdBuf.DrawMeshInstancedIndirect(mesh, 0, keyValuePair2.Value.Material, -1, keyValuePair2.Value.ArgsBuffer);
			}
		}
	}

	// Token: 0x06004661 RID: 18017 RVA: 0x00389514 File Offset: 0x00387714
	public static void ComputeDecalMinMaxPoints(StaticDeferredDecal decal, ref Vector3 minPoint, ref Vector3 maxPoint, Mesh mesh)
	{
		Vector3[] vertices = mesh.vertices;
		Matrix4x4 localToWorldMatrix = decal.transform.localToWorldMatrix;
		for (int i = 0; i < vertices.Length; i++)
		{
			vertices[i] = localToWorldMatrix.MultiplyPoint(vertices[i]);
		}
		Vector3 vector = vertices[0];
		Vector3 vector2 = vertices[0];
		foreach (Vector3 rhs in vertices)
		{
			vector = Vector3.Min(vector, rhs);
			vector2 = Vector3.Max(vector2, rhs);
		}
		minPoint = vector;
		maxPoint = vector2;
	}

	// Token: 0x06004662 RID: 18018 RVA: 0x003895B0 File Offset: 0x003877B0
	public void method_7()
	{
		if (this.SortedList_0 != null)
		{
			foreach (KeyValuePair<string, GClass969> keyValuePair in this.SortedList_0)
			{
				keyValuePair.Value.DestroyBuffers();
			}
			this.SortedList_0.Clear();
			this.SortedList_0 = null;
		}
	}

	// Token: 0x06004663 RID: 18019 RVA: 0x00389620 File Offset: 0x00387820
	public void method_8()
	{
		if (this.SortedList_1 != null)
		{
			foreach (KeyValuePair<string, GClass969> keyValuePair in this.SortedList_1)
			{
				keyValuePair.Value.DestroyBuffers();
			}
			this.SortedList_1.Clear();
			this.SortedList_1 = null;
		}
	}

	// Token: 0x06004664 RID: 18020 RVA: 0x00389690 File Offset: 0x00387890
	public void Dispose()
	{
		if (this.Gclass962_1 != null)
		{
			(this.Gclass962_1 as GClass963).Dispose();
		}
		if (this.Gclass962_2 != null)
		{
			(this.Gclass962_2 as GClass963).Dispose();
		}
		if (this.Gclass962_3 != null)
		{
			(this.Gclass962_3 as GClass963).Dispose();
		}
		if (this.Gclass962_4 != null)
		{
			(this.Gclass962_4 as GClass963).Dispose();
		}
		this.method_7();
		this.method_8();
		if (this._subtreeCommandBuffer != null)
		{
			this._subtreeCommandBuffer.Release();
			this._subtreeCommandBuffer = null;
		}
		if (this._ownDecalsCommandBuffer != null)
		{
			this._ownDecalsCommandBuffer.Release();
			this._ownDecalsCommandBuffer = null;
		}
	}

	// Token: 0x04003AD3 RID: 15059
	public CommandBuffer _subtreeCommandBuffer;

	// Token: 0x04003AD4 RID: 15060
	public CommandBuffer _ownDecalsCommandBuffer;

	// Token: 0x04003AD5 RID: 15061
	[NonSerialized]
	public SortedList<string, GClass969> SortedList_0;

	// Token: 0x04003AD6 RID: 15062
	[NonSerialized]
	public SortedList<string, GClass969> SortedList_1;

	// Token: 0x04003AD7 RID: 15063
	[NonSerialized]
	public Bounds Bounds_0;

	// Token: 0x04003AD8 RID: 15064
	[NonSerialized]
	public static Bounds Bounds_1 = GClass963.smethod_2();

	// Token: 0x02002543 RID: 9539
	public struct GStruct65
	{
		// Token: 0x0400DBB5 RID: 56245
		public Texture2D Texture;

		// Token: 0x0400DBB6 RID: 56246
		public float MaxSize;

		// Token: 0x0400DBB7 RID: 56247
		public Vector3 Position;

		// Token: 0x0400DBB8 RID: 56248
		public Vector4 uvStartEnd;
	}

	// Token: 0x02002544 RID: 9540
	// (Invoke) Token: 0x0601168F RID: 71311
	public delegate void GDelegate34(CommandBuffer cbBuf);
}
