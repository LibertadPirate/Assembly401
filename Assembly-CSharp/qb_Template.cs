using System;
using UnityEngine;

// Token: 0x02000092 RID: 146
[Serializable]
public class qb_Template
{
	// Token: 0x040002A1 RID: 673
	public bool live;

	// Token: 0x040002A2 RID: 674
	public string brushName = string.Empty;

	// Token: 0x040002A3 RID: 675
	public float brushRadius = 0.5f;

	// Token: 0x040002A4 RID: 676
	public float brushRadiusMin = 0.2f;

	// Token: 0x040002A5 RID: 677
	public float brushRadiusMax = 5f;

	// Token: 0x040002A6 RID: 678
	public float brushSpacing = 0.2f;

	// Token: 0x040002A7 RID: 679
	public float brushSpacingMin = 0.02f;

	// Token: 0x040002A8 RID: 680
	public float brushSpacingMax = 2f;

	// Token: 0x040002A9 RID: 681
	public float scatterRadius;

	// Token: 0x040002AA RID: 682
	public bool alignToNormal = true;

	// Token: 0x040002AB RID: 683
	public bool flipNormalAlign;

	// Token: 0x040002AC RID: 684
	public bool alignToStroke = true;

	// Token: 0x040002AD RID: 685
	public bool flipStrokeAlign;

	// Token: 0x040002AE RID: 686
	public Vector3 rotationRangeMin = new Vector3(0f, 0f, 0f);

	// Token: 0x040002AF RID: 687
	public Vector3 rotationRangeMax = new Vector3(0f, 0f, 0f);

	// Token: 0x040002B0 RID: 688
	public Vector3 positionOffset = Vector3.zero;

	// Token: 0x040002B1 RID: 689
	public float scaleMin = 0.1f;

	// Token: 0x040002B2 RID: 690
	public float scaleMax = 3f;

	// Token: 0x040002B3 RID: 691
	public Vector3 scaleRandMin = new Vector3(1f, 1f, 1f);

	// Token: 0x040002B4 RID: 692
	public Vector3 scaleRandMax = new Vector3(1f, 1f, 1f);

	// Token: 0x040002B5 RID: 693
	public float scaleRandMinUniform = 1f;

	// Token: 0x040002B6 RID: 694
	public float scaleRandMaxUniform = 1f;

	// Token: 0x040002B7 RID: 695
	public bool scaleUniform = true;

	// Token: 0x040002B8 RID: 696
	public bool paintToSelection;

	// Token: 0x040002B9 RID: 697
	public bool paintToLayer;

	// Token: 0x040002BA RID: 698
	public int layerIndex;

	// Token: 0x040002BB RID: 699
	public bool groupObjects;

	// Token: 0x040002BC RID: 700
	public int groupIndex;

	// Token: 0x040002BD RID: 701
	public bool eraseByGroup;

	// Token: 0x040002BE RID: 702
	public bool eraseBySelected;

	// Token: 0x040002BF RID: 703
	public qb_PrefabObject[] prefabGroup = new qb_PrefabObject[0];

	// Token: 0x040002C0 RID: 704
	public bool dirty;
}
