using System;
using System.Collections.Generic;
using ChartAndGraph;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000EFD RID: 3837
public class GClass1670 : GClass1669
{
	// Token: 0x0600777A RID: 30586 RVA: 0x001C8228 File Offset: 0x001C6428
	public GClass1670(bool isCanvas) : this(1)
	{
		this.method_3();
		this.Bool_1 = isCanvas;
	}

	// Token: 0x0600777B RID: 30587 RVA: 0x001C823E File Offset: 0x001C643E
	public GClass1670(int groups)
	{
		this.method_3();
		this.List_5 = new List<int>[groups];
	}

	// Token: 0x0600777C RID: 30588 RVA: 0x001C8258 File Offset: 0x001C6458
	public void method_3()
	{
		if (this.List_3 == null)
		{
			this.List_3 = new List<Vector3>();
		}
		if (this.List_4 == null)
		{
			this.List_4 = new List<Vector2>();
		}
	}

	// Token: 0x0600777D RID: 30589 RVA: 0x001C8280 File Offset: 0x001C6480
	public int AddVertex(UIVertex v)
	{
		return this.AddVertex(v.position, v.uv0);
	}

	// Token: 0x0600777E RID: 30590 RVA: 0x0045DB8C File Offset: 0x0045BD8C
	[CanBeNull]
	public override BillboardText AddText(AnyChart chart, Text prefab, Transform parentTransform, int fontSize, float fontScale, string text, float x, float y, float z, float angle, object userData)
	{
		if (this.Bool_1)
		{
			return null;
		}
		return base.AddText(chart, prefab, parentTransform, fontSize, fontScale, text, x, y, z, angle, userData);
	}

	// Token: 0x0600777F RID: 30591 RVA: 0x0045DBBC File Offset: 0x0045BDBC
	public int AddVertex(Vector3 pos, Vector2 uv)
	{
		if (this.List_3.Count != this.List_4.Count)
		{
			throw new InvalidOperationException();
		}
		int count = this.List_3.Count;
		this.List_3.Add(pos);
		this.List_4.Add(uv);
		return count;
	}

	// Token: 0x06007780 RID: 30592 RVA: 0x0045DC0C File Offset: 0x0045BE0C
	public void AddTriangle(int x, int y, int z)
	{
		List<int> tringleList = this.method_5(0);
		this.method_4(tringleList, x, y, z);
	}

	// Token: 0x06007781 RID: 30593 RVA: 0x001C8299 File Offset: 0x001C6499
	public void method_4(List<int> tringleList, int x, int y, int z)
	{
		tringleList.Add(x);
		tringleList.Add(y);
		tringleList.Add(z);
	}

	// Token: 0x06007782 RID: 30594 RVA: 0x0045DC2C File Offset: 0x0045BE2C
	public override void Clear()
	{
		base.Clear();
		foreach (List<int> list in this.List_5)
		{
			if (list != null)
			{
				list.Clear();
			}
		}
		this.List_3.Clear();
		this.List_4.Clear();
	}

	// Token: 0x06007783 RID: 30595 RVA: 0x0045DC78 File Offset: 0x0045BE78
	public List<int> method_5(int subMeshGroup)
	{
		List<int> list;
		if (this.List_5[subMeshGroup] == null)
		{
			list = new List<int>();
			this.List_5[subMeshGroup] = list;
		}
		else
		{
			list = this.List_5[subMeshGroup];
		}
		return list;
	}

	// Token: 0x06007784 RID: 30596 RVA: 0x0045DCAC File Offset: 0x0045BEAC
	public override void AddYZRect(Rect rect, int subMeshGroup, float xPosition)
	{
		if (this.Bool_1)
		{
			return;
		}
		this.method_3();
		Vector2[] array = base.method_1(rect, (base.Orientation == ChartOrientation.Vertical) ? ChartOrientation.Horizontal : ChartOrientation.Vertical);
		int num = this.AddVertex(new Vector3(xPosition, rect.xMin, rect.yMin), array[1]);
		int y = this.AddVertex(new Vector3(xPosition, rect.xMax, rect.yMin), array[3]);
		int y2 = this.AddVertex(new Vector3(xPosition, rect.xMin, rect.yMax), array[0]);
		int num2 = this.AddVertex(new Vector3(xPosition, rect.xMax, rect.yMax), array[2]);
		List<int> tringleList = this.method_5(subMeshGroup);
		this.method_4(tringleList, num, y, num2);
		this.method_4(tringleList, num2, y2, num);
		num = this.AddVertex(new Vector3(xPosition, rect.xMin, rect.yMin), array[1]);
		y = this.AddVertex(new Vector3(xPosition, rect.xMax, rect.yMin), array[3]);
		y2 = this.AddVertex(new Vector3(xPosition, rect.xMin, rect.yMax), array[0]);
		num2 = this.AddVertex(new Vector3(xPosition, rect.xMax, rect.yMax), array[2]);
		this.method_4(tringleList, num2, y, num);
		this.method_4(tringleList, num, y2, num2);
	}

	// Token: 0x06007785 RID: 30597 RVA: 0x0045DE28 File Offset: 0x0045C028
	public override void AddXZRect(Rect rect, int subMeshGroup, float yPosition)
	{
		if (this.Bool_1)
		{
			return;
		}
		this.method_3();
		Vector2[] array = base.method_0(rect);
		int num = this.AddVertex(new Vector3(rect.xMin, yPosition, rect.yMin), array[0]);
		int y = this.AddVertex(new Vector3(rect.xMax, yPosition, rect.yMin), array[1]);
		int y2 = this.AddVertex(new Vector3(rect.xMin, yPosition, rect.yMax), array[2]);
		int num2 = this.AddVertex(new Vector3(rect.xMax, yPosition, rect.yMax), array[3]);
		List<int> tringleList = this.method_5(subMeshGroup);
		this.method_4(tringleList, num, y, num2);
		this.method_4(tringleList, num2, y2, num);
		num = this.AddVertex(new Vector3(rect.xMin, yPosition, rect.yMin), array[0]);
		y = this.AddVertex(new Vector3(rect.xMax, yPosition, rect.yMin), array[1]);
		y2 = this.AddVertex(new Vector3(rect.xMin, yPosition, rect.yMax), array[2]);
		num2 = this.AddVertex(new Vector3(rect.xMax, yPosition, rect.yMax), array[3]);
		this.method_4(tringleList, num2, y, num);
		this.method_4(tringleList, num, y2, num2);
	}

	// Token: 0x06007786 RID: 30598 RVA: 0x0045DF98 File Offset: 0x0045C198
	public override void AddXYRect(Rect rect, int subMeshGroup, float depth)
	{
		this.method_3();
		Vector2[] array = base.method_0(rect);
		int num = this.AddVertex(new Vector3(rect.xMin, rect.yMin, depth), array[0]);
		int y = this.AddVertex(new Vector3(rect.xMax, rect.yMin, depth), array[1]);
		int y2 = this.AddVertex(new Vector3(rect.xMin, rect.yMax, depth), array[2]);
		int num2 = this.AddVertex(new Vector3(rect.xMax, rect.yMax, depth), array[3]);
		List<int> tringleList = this.method_5(subMeshGroup);
		this.method_4(tringleList, num, y, num2);
		this.method_4(tringleList, num2, y2, num);
		num = this.AddVertex(new Vector3(rect.xMin, rect.yMin, depth), array[0]);
		y = this.AddVertex(new Vector3(rect.xMax, rect.yMin, depth), array[1]);
		y2 = this.AddVertex(new Vector3(rect.xMin, rect.yMax, depth), array[2]);
		num2 = this.AddVertex(new Vector3(rect.xMax, rect.yMax, depth), array[3]);
		this.method_4(tringleList, num2, y, num);
		this.method_4(tringleList, num, y2, num2);
	}

	// Token: 0x06007787 RID: 30599 RVA: 0x0045E100 File Offset: 0x0045C300
	public override void AddQuad(UIVertex vLeftTop, UIVertex vRightTop, UIVertex vLeftBottom, UIVertex vRightBottom)
	{
		this.method_3();
		int num = this.AddVertex(vLeftTop);
		int y = this.AddVertex(vRightTop);
		int y2 = this.AddVertex(vLeftBottom);
		int num2 = this.AddVertex(vRightBottom);
		List<int> tringleList = this.method_5(0);
		this.method_4(tringleList, num, y, num2);
		this.method_4(tringleList, num2, y2, num);
	}

	// Token: 0x06007788 RID: 30600 RVA: 0x0045E154 File Offset: 0x0045C354
	public Color[] method_6()
	{
		Color[] array = new Color[this.List_3.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Color.white;
		}
		return array;
	}

	// Token: 0x06007789 RID: 30601 RVA: 0x0045E190 File Offset: 0x0045C390
	public void ApplyToMesh(Mesh mesh)
	{
		this.method_3();
		mesh.Clear();
		mesh.subMeshCount = this.List_5.Length;
		mesh.vertices = this.List_3.ToArray();
		mesh.colors = this.method_6();
		mesh.uv = this.List_4.ToArray();
		for (int i = 0; i < this.List_5.Length; i++)
		{
			mesh.SetTriangles((this.List_5[i] == null) ? new int[0] : this.List_5[i].ToArray(), i);
		}
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
	}

	// Token: 0x0600778A RID: 30602 RVA: 0x0045E22C File Offset: 0x0045C42C
	public Mesh Generate([CanBeNull] Mesh mesh)
	{
		this.method_3();
		if (mesh == null)
		{
			mesh = new Mesh();
		}
		mesh.subMeshCount = this.List_5.Length;
		mesh.SetVertices(this.List_3);
		mesh.SetUVs(0, this.List_4);
		mesh.colors = this.method_6();
		for (int i = 0; i < this.List_5.Length; i++)
		{
			if (this.List_5[i] == null)
			{
				mesh.SetTriangles(new int[0], i);
			}
			else
			{
				mesh.SetTriangles(this.List_5[i], i);
			}
		}
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		return mesh;
	}

	// Token: 0x0600778B RID: 30603 RVA: 0x0045E2CC File Offset: 0x0045C4CC
	public Mesh Generate()
	{
		this.method_3();
		Mesh mesh = new Mesh
		{
			subMeshCount = this.List_5.Length,
			vertices = this.List_3.ToArray(),
			uv = this.List_4.ToArray(),
			colors = this.method_6()
		};
		for (int i = 0; i < this.List_5.Length; i++)
		{
			mesh.SetTriangles((this.List_5[i] == null) ? new int[0] : this.List_5[i].ToArray(), i);
		}
		mesh.RecalculateNormals();
		return mesh;
	}

	// Token: 0x04006569 RID: 25961
	[NonSerialized]
	public List<Vector3> List_3;

	// Token: 0x0400656A RID: 25962
	[NonSerialized]
	public List<Vector2> List_4;

	// Token: 0x0400656B RID: 25963
	[NonSerialized]
	public List<int>[] List_5;

	// Token: 0x0400656C RID: 25964
	[NonSerialized]
	public bool Bool_1;
}
