using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000125 RID: 293
public class EditorsCoverPointDebugDataClass
{
	// Token: 0x060007C0 RID: 1984 RVA: 0x00285924 File Offset: 0x00283B24
	public EditorsCoverPointDebugDataClass(ShootPointClass pointToShoot, Vector3 startPoint, Vector3 botPos)
	{
		this.BotPos = botPos;
		this._pointToShoot = pointToShoot;
		this.StartPoint = startPoint;
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x0017A73A File Offset: 0x0017893A
	public void DebugAll()
	{
		this.DrawBehind();
		this.DrawHide();
		this.DrawShoot();
		this.DrawGood();
	}

	// Token: 0x060007C2 RID: 1986 RVA: 0x0017A754 File Offset: 0x00178954
	public void DebugHide()
	{
		this.DrawHide();
		this.DrawShoot();
		this.DrawGood();
	}

	// Token: 0x060007C3 RID: 1987 RVA: 0x0017A768 File Offset: 0x00178968
	public void DebugShoot()
	{
		this.DrawShoot();
		this.DrawGood();
	}

	// Token: 0x060007C4 RID: 1988 RVA: 0x00285990 File Offset: 0x00283B90
	public void DebugAllChecked()
	{
		Debug.LogError(string.Format("AllChecked:{0}", this.NearGroups.Count));
		foreach (CustomNavigationPoint customNavigationPoint in this.NearGroups)
		{
			Debug.DrawLine(customNavigationPoint.BasePosition + Vector3.up * 1f, this.StartPoint, Color.white, 5f);
		}
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x00285A2C File Offset: 0x00283C2C
	public void DrawGood()
	{
		Debug.LogError(string.Format("Good:{0}  GoodWithShoot:{1}  ", this.Good.Count, this.GoodWithShoot.Count));
		if (this.Final != null)
		{
			Debug.LogError(string.Format("Final id:{0} CoveringWeight:{1}   CanIShootToEnemy:{2}", this.Final.Id, this.Final.CoveringWeight, this.Final.CanIShootToEnemy));
			Debug.LogError(this.FinalString);
		}
		foreach (CustomNavigationPoint customNavigationPoint in this.Good)
		{
			Debug.DrawLine(customNavigationPoint.BasePosition + Vector3.up * 1f, this.StartPoint, Color.green, 5f);
		}
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x00285B28 File Offset: 0x00283D28
	public void DrawHide()
	{
		Debug.LogError(string.Format("DrawHide:{0}", this.DeleteOnHide.Count));
		foreach (CustomNavigationPoint customNavigationPoint in this.DeleteOnHide)
		{
			Debug.DrawLine(customNavigationPoint.BasePosition + Vector3.up * 1f, this.StartPoint, Color.magenta, 5f);
		}
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x00285BC4 File Offset: 0x00283DC4
	public void DrawShoot()
	{
		Debug.LogError(string.Format("DrawShoot:{0}", this.DeletOnCantShoot.Count));
		foreach (CustomNavigationPoint customNavigationPoint in this.DeletOnCantShoot)
		{
			Debug.DrawLine(customNavigationPoint.BasePosition + Vector3.up * 1f, this.StartPoint, Color.red, 5f);
			if (this._pointToShoot != null)
			{
				Debug.DrawLine(customNavigationPoint.FirePosition, this._pointToShoot.Point, Color.red, 5f);
			}
		}
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x00285C88 File Offset: 0x00283E88
	public void DrawBehind()
	{
		Debug.LogError(string.Format("DrawBehind:{0}", this.DeletOnBehind.Count));
		foreach (CustomNavigationPoint customNavigationPoint in this.DeletOnBehind)
		{
			Debug.DrawLine(customNavigationPoint.BasePosition + Vector3.up * 1f, this.StartPoint, Color.blue, 5f);
		}
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x0017A776 File Offset: 0x00178976
	public void Dispose()
	{
		this.DeleteOnHide.Clear();
		this.DeletOnCantShoot.Clear();
		this.DeletOnBehind.Clear();
		this.Good.Clear();
		this.GoodWithShoot.Clear();
	}

	// Token: 0x040006EB RID: 1771
	public List<CustomNavigationPoint> NearGroups = new List<CustomNavigationPoint>();

	// Token: 0x040006EC RID: 1772
	public List<CustomNavigationPoint> DeleteOnHide = new List<CustomNavigationPoint>();

	// Token: 0x040006ED RID: 1773
	public List<CustomNavigationPoint> DeletOnCantShoot = new List<CustomNavigationPoint>();

	// Token: 0x040006EE RID: 1774
	public List<CustomNavigationPoint> DeletOnBehind = new List<CustomNavigationPoint>();

	// Token: 0x040006EF RID: 1775
	public List<CustomNavigationPoint> Good = new List<CustomNavigationPoint>();

	// Token: 0x040006F0 RID: 1776
	public List<CustomNavigationPoint> GoodWithShoot = new List<CustomNavigationPoint>();

	// Token: 0x040006F1 RID: 1777
	public CustomNavigationPoint Final;

	// Token: 0x040006F2 RID: 1778
	public string FinalString;

	// Token: 0x040006F3 RID: 1779
	public ShootPointClass _pointToShoot;

	// Token: 0x040006F4 RID: 1780
	public Vector3 StartPoint;

	// Token: 0x040006F5 RID: 1781
	public Vector3 BotPos;
}
