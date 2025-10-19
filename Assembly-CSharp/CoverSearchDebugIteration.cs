using System;
using UnityEngine;

// Token: 0x02000707 RID: 1799
[Serializable]
public class CoverSearchDebugIteration
{
	// Token: 0x1700096C RID: 2412
	// (get) Token: 0x06003B5F RID: 15199 RVA: 0x0019ED83 File Offset: 0x0019CF83
	public CoverSearchDebugPointsGroup CoverPointGroups
	{
		get
		{
			return this._coverPointGroups;
		}
	}

	// Token: 0x06003B60 RID: 15200 RVA: 0x0035E2E4 File Offset: 0x0035C4E4
	public CoverSearchDebugIteration(string label = "Default")
	{
		this._coverPointGroups = new CoverSearchDebugPointsGroup(label);
		this.timeMark = Time.time.ToString();
	}

	// Token: 0x06003B61 RID: 15201 RVA: 0x0035E318 File Offset: 0x0035C518
	public void AddPointToIteration(Vector3 point, int level, float sqrRadius)
	{
		string label = "Level " + level.ToString();
		this._coverPointGroups.Add(label, point);
		this._coverPointGroups.SetRadius(label, Mathf.Sqrt(sqrRadius));
	}

	// Token: 0x06003B62 RID: 15202 RVA: 0x0035E358 File Offset: 0x0035C558
	public void Draw()
	{
		this._coverPointGroups.Draw();
		if (this._coverPointGroups.IsDraw)
		{
			Gizmos.color = Color.magenta;
			Gizmos.DrawSphere(this.CenterPoint, this._coverPointGroups.SpecialRadius);
			Gizmos.color = Color.cyan;
			if (this.ResultCover != null)
			{
				Gizmos.DrawSphere(this.ResultCover.Value, this._coverPointGroups.SpecialRadius);
			}
			Gizmos.DrawWireSphere(this.CenterPoint, this._coverPointGroups.SearchRadius);
		}
	}

	// Token: 0x040030D2 RID: 12498
	[SerializeField]
	public CoverSearchDebugPointsGroup _coverPointGroups;

	// Token: 0x040030D3 RID: 12499
	[SerializeField]
	public Vector3 CenterPoint;

	// Token: 0x040030D4 RID: 12500
	[SerializeField]
	public Vector3? ResultCover;

	// Token: 0x040030D5 RID: 12501
	public string timeMark;

	// Token: 0x040030D6 RID: 12502
	public string searchLabel;
}
