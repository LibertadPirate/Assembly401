using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000827 RID: 2087
public class FlexibleGridLayoutGroup : GridLayoutGroup
{
	// Token: 0x17000A72 RID: 2674
	// (get) Token: 0x06004401 RID: 17409 RVA: 0x001A4E1C File Offset: 0x001A301C
	public override float preferredWidth
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000A73 RID: 2675
	// (get) Token: 0x06004402 RID: 17410 RVA: 0x001A4E23 File Offset: 0x001A3023
	public override float minWidth
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x06004403 RID: 17411 RVA: 0x0037B348 File Offset: 0x00379548
	public override void SetLayoutHorizontal()
	{
		if (this.m_Constraint == GridLayoutGroup.Constraint.FixedColumnCount)
		{
			float x = (base.rectTransform.rect.width - (float)(this.m_ConstraintCount - 1) * this.m_Spacing.x - (float)this.m_Padding.horizontal) / (float)this.m_ConstraintCount;
			base.cellSize = new Vector2(x, this.m_CellSize.y);
		}
		base.SetLayoutHorizontal();
	}
}
