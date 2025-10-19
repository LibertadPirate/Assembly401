using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000828 RID: 2088
public class GridCellResizer : MonoBehaviour
{
	// Token: 0x06004405 RID: 17413 RVA: 0x001A4E32 File Offset: 0x001A3032
	public void OnEnable()
	{
		this.gridLayoutGroup_0 = base.GetComponent<GridLayoutGroup>();
	}

	// Token: 0x06004406 RID: 17414 RVA: 0x0037B3BC File Offset: 0x003795BC
	public void Update()
	{
		if (this.gridLayoutGroup_0 != null && (this.stretchWidth || this.stretchHeight))
		{
			this.gridLayoutGroup_0.cellSize = new Vector2(this.stretchWidth ? ((RectTransform)base.transform).rect.width : this.gridLayoutGroup_0.cellSize.x, this.stretchHeight ? ((RectTransform)base.transform).rect.height : this.gridLayoutGroup_0.cellSize.y);
		}
	}

	// Token: 0x040037E6 RID: 14310
	private GridLayoutGroup gridLayoutGroup_0;

	// Token: 0x040037E7 RID: 14311
	public bool stretchWidth;

	// Token: 0x040037E8 RID: 14312
	public bool stretchHeight;
}
