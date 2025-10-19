using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000829 RID: 2089
public class RadialLayoutGroup : LayoutGroup
{
	// Token: 0x06004408 RID: 17416 RVA: 0x001A4E48 File Offset: 0x001A3048
	public override void OnEnable()
	{
		base.OnEnable();
		this.method_0();
	}

	// Token: 0x06004409 RID: 17417 RVA: 0x001A4E56 File Offset: 0x001A3056
	public override void SetLayoutHorizontal()
	{
		this.method_0();
	}

	// Token: 0x0600440A RID: 17418 RVA: 0x001A4E5E File Offset: 0x001A305E
	public override void SetLayoutVertical()
	{
		this.method_0();
	}

	// Token: 0x0600440B RID: 17419 RVA: 0x001A4E66 File Offset: 0x001A3066
	public override void CalculateLayoutInputVertical()
	{
		this.method_0();
	}

	// Token: 0x0600440C RID: 17420 RVA: 0x001A4E6E File Offset: 0x001A306E
	public override void CalculateLayoutInputHorizontal()
	{
		this.method_0();
	}

	// Token: 0x0600440D RID: 17421 RVA: 0x0037B460 File Offset: 0x00379660
	public void method_0()
	{
		this.m_Tracker.Clear();
		if (base.transform.ActiveChildCount() == 0)
		{
			return;
		}
		float num = (this._maxAngle - this._minAngle) / (float)(base.transform.ActiveChildCount() - 1);
		float num2 = this.StartAngle;
		for (int i = 0; i < base.transform.ActiveChildCount(); i++)
		{
			RectTransform rectTransform = (RectTransform)base.transform.GetChild(i);
			if (rectTransform != null)
			{
				this.m_Tracker.Add(this, rectTransform, DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.AnchorMinX | DrivenTransformProperties.AnchorMinY | DrivenTransformProperties.AnchorMaxX | DrivenTransformProperties.AnchorMaxY | DrivenTransformProperties.PivotX | DrivenTransformProperties.PivotY);
				Vector3 a = new Vector3(Mathf.Cos(num2 * 0.017453292f), Mathf.Sin(num2 * 0.017453292f), 0f);
				rectTransform.localPosition = a * this._fDistance;
				RectTransform rectTransform2 = rectTransform;
				RectTransform rectTransform3 = rectTransform;
				RectTransform rectTransform4 = rectTransform;
				Vector2 vector = new Vector2(0.5f, 0.5f);
				rectTransform4.pivot = vector;
				rectTransform2.anchorMin = (rectTransform3.anchorMax = vector);
				num2 += num;
			}
		}
	}

	// Token: 0x040037E9 RID: 14313
	[SerializeField]
	private float _fDistance;

	// Token: 0x040037EA RID: 14314
	[Range(0f, 360f)]
	[SerializeField]
	private float _minAngle;

	// Token: 0x040037EB RID: 14315
	[Range(0f, 360f)]
	[SerializeField]
	private float _maxAngle;

	// Token: 0x040037EC RID: 14316
	[Range(0f, 360f)]
	public float StartAngle;
}
