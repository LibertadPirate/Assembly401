using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChartAndGraph;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000EFB RID: 3835
public abstract class GClass1669 : Interface7
{
	// Token: 0x170010E5 RID: 4325
	// (get) Token: 0x06007757 RID: 30551 RVA: 0x001C81B4 File Offset: 0x001C63B4
	// (set) Token: 0x06007758 RID: 30552 RVA: 0x001C81BC File Offset: 0x001C63BC
	public ChartOrientation Orientation { get; set; }

	// Token: 0x170010E6 RID: 4326
	// (get) Token: 0x06007759 RID: 30553 RVA: 0x001C81C5 File Offset: 0x001C63C5
	// (set) Token: 0x0600775A RID: 30554 RVA: 0x001C81CD File Offset: 0x001C63CD
	public float Tile
	{
		get
		{
			return this.Float_0;
		}
		set
		{
			this.Float_0 = value;
		}
	}

	// Token: 0x170010E7 RID: 4327
	// (get) Token: 0x0600775B RID: 30555 RVA: 0x001C81D6 File Offset: 0x001C63D6
	// (set) Token: 0x0600775C RID: 30556 RVA: 0x001C81DE File Offset: 0x001C63DE
	public float Offset { get; set; }

	// Token: 0x170010E8 RID: 4328
	// (get) Token: 0x0600775D RID: 30557 RVA: 0x001C81E7 File Offset: 0x001C63E7
	// (set) Token: 0x0600775E RID: 30558 RVA: 0x001C81EF File Offset: 0x001C63EF
	public float Length { get; set; }

	// Token: 0x170010E9 RID: 4329
	// (get) Token: 0x0600775F RID: 30559 RVA: 0x001C81F8 File Offset: 0x001C63F8
	// (set) Token: 0x06007760 RID: 30560 RVA: 0x001C8200 File Offset: 0x001C6400
	public bool RecycleText { get; set; }

	// Token: 0x06007761 RID: 30561 RVA: 0x0045D6D0 File Offset: 0x0045B8D0
	public GClass1669()
	{
		this.Orientation = ChartOrientation.Vertical;
	}

	// Token: 0x170010EA RID: 4330
	// (get) Token: 0x06007762 RID: 30562 RVA: 0x001C8209 File Offset: 0x001C6409
	public virtual List<BillboardText> CurrentTextObjects
	{
		get
		{
			return this.List_1;
		}
	}

	// Token: 0x170010EB RID: 4331
	// (get) Token: 0x06007763 RID: 30563 RVA: 0x001C8211 File Offset: 0x001C6411
	public virtual List<BillboardText> TextObjects
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x06007764 RID: 30564 RVA: 0x001C8219 File Offset: 0x001C6419
	public Vector2[] method_0(Rect rect)
	{
		return this.method_1(rect, this.Orientation);
	}

	// Token: 0x06007765 RID: 30565 RVA: 0x0045D7FC File Offset: 0x0045B9FC
	public virtual void Clear()
	{
		if (this.RecycleText)
		{
			for (int i = 0; i < this.List_1.Count; i++)
			{
				string text = this.List_1[i].UIText.text;
				this.List_1[i].SetVisible(false);
				this.List_1[i].Recycled = true;
				if (this.Dictionary_0.ContainsKey(text))
				{
					this.List_2.Add(this.List_1[i]);
				}
				else
				{
					this.Dictionary_0[text] = this.List_1[i];
				}
			}
		}
		this.List_0.Clear();
		this.List_1.Clear();
	}

	// Token: 0x06007766 RID: 30566 RVA: 0x0045D8C0 File Offset: 0x0045BAC0
	public Vector2[] method_1(Rect rect, ChartOrientation orientaion)
	{
		Vector2[] array;
		if (this.Orientation == ChartOrientation.Vertical)
		{
			array = this.Vector2_0[0];
		}
		else
		{
			array = this.Vector2_0[1];
		}
		if (this.Tile <= 0f)
		{
			for (int i = 0; i < 4; i++)
			{
				Vector2 vector = array[i];
				this.Vector2_1[i] = new Vector2(this.Offset + vector.x * this.Length, vector.y);
			}
			return this.Vector2_1;
		}
		float num = rect.width;
		if (orientaion == ChartOrientation.Horizontal)
		{
			num = rect.height;
		}
		num /= Math.Abs(this.Length);
		for (int j = 0; j < 4; j++)
		{
			Vector2 vector2 = array[j];
			this.Vector2_1[j] = new Vector2((this.Offset + vector2.x * this.Length) * num / this.Tile, vector2.y);
		}
		return this.Vector2_1;
	}

	// Token: 0x06007767 RID: 30567 RVA: 0x0045D9B8 File Offset: 0x0045BBB8
	public void method_2(BillboardText t)
	{
		t.Recycled = false;
		Text uitext = t.UIText;
		TextDirection textDirection_ = t.textDirection_0;
		if (uitext != null && uitext.gameObject != null)
		{
			GClass1664.SafeDestroy(uitext.gameObject);
		}
		if (textDirection_ != null && textDirection_.gameObject != null)
		{
			GClass1664.SafeDestroy(textDirection_.gameObject);
		}
		if (t != null)
		{
			GClass1664.SafeDestroy(t.gameObject);
		}
	}

	// Token: 0x06007768 RID: 30568 RVA: 0x0045DA34 File Offset: 0x0045BC34
	public void DestoryRecycled()
	{
		foreach (BillboardText item in this.Dictionary_0.Values)
		{
			this.List_2.Add(item);
		}
		this.Dictionary_0.Clear();
	}

	// Token: 0x06007769 RID: 30569 RVA: 0x0045DAA0 File Offset: 0x0045BCA0
	[CanBeNull]
	public virtual BillboardText AddText(AnyChart chart, Text prefab, Transform parentTransform, int fontSize, float fontSharpness, string text, float x, float y, float z, float angle, object userData)
	{
		BillboardText billboardText = null;
		if (this.RecycleText)
		{
			if (this.Dictionary_0.TryGetValue(text, out billboardText))
			{
				billboardText.SetVisible(true);
				billboardText.Recycled = false;
				this.Dictionary_0.Remove(text);
			}
			else if (this.List_2.Count > 0)
			{
				billboardText = this.List_2[this.List_2.Count - 1];
				billboardText.SetVisible(true);
				billboardText.Recycled = false;
				this.List_2.RemoveAt(this.List_2.Count - 1);
			}
			else
			{
				billboardText = null;
			}
		}
		BillboardText billboardText2 = GClass1664.smethod_23(billboardText, prefab, parentTransform, text, x, y, z, angle, null, ((IInternalUse)chart).HideHierarchy, fontSize, fontSharpness);
		billboardText2.Recycled = false;
		billboardText2.UserData = userData;
		if (billboardText == null)
		{
			this.List_0.Add(billboardText2);
		}
		this.List_1.Add(billboardText2);
		return billboardText2;
	}

	// Token: 0x0600776A RID: 30570
	public abstract void AddQuad(UIVertex vLeftTop, UIVertex vRightTop, UIVertex vLeftBottom, UIVertex vRightBottom);

	// Token: 0x0600776B RID: 30571
	public abstract void AddXYRect(Rect rect, int subMeshGroup, float depth);

	// Token: 0x0600776C RID: 30572
	public abstract void AddXZRect(Rect rect, int subMeshGroup, float yPosition);

	// Token: 0x0600776D RID: 30573
	public abstract void AddYZRect(Rect rect, int subMeshGroup, float xPosition);

	// Token: 0x0400655E RID: 25950
	[NonSerialized]
	public List<BillboardText> List_0 = new List<BillboardText>();

	// Token: 0x0400655F RID: 25951
	[NonSerialized]
	public List<BillboardText> List_1 = new List<BillboardText>();

	// Token: 0x04006560 RID: 25952
	[NonSerialized]
	public Dictionary<string, BillboardText> Dictionary_0 = new Dictionary<string, BillboardText>();

	// Token: 0x04006561 RID: 25953
	[NonSerialized]
	public List<BillboardText> List_2 = new List<BillboardText>();

	// Token: 0x04006562 RID: 25954
	[NonSerialized]
	public float Float_0 = 1f;

	// Token: 0x04006563 RID: 25955
	[CompilerGenerated]
	[NonSerialized]
	public ChartOrientation ChartOrientation_0;

	// Token: 0x04006564 RID: 25956
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x04006565 RID: 25957
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x04006566 RID: 25958
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04006567 RID: 25959
	[NonSerialized]
	public Vector2[][] Vector2_0 = new Vector2[][]
	{
		new Vector2[]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		},
		new Vector2[]
		{
			new Vector2(0f, 1f),
			new Vector2(0f, 0f),
			new Vector2(1f, 1f),
			new Vector2(1f, 0f)
		}
	};

	// Token: 0x04006568 RID: 25960
	[NonSerialized]
	public Vector2[] Vector2_1 = new Vector2[4];
}
