using System;
using UnityEngine;

// Token: 0x020004E1 RID: 1249
public class AIMinePoint : MonoBehaviour, IAICorePointLink
{
	// Token: 0x06002985 RID: 10629 RVA: 0x0019223F File Offset: 0x0019043F
	public void Restore(AICorePointHolder cores)
	{
		this._corePointInGame = cores.GetCorePoint(this._idCore);
	}

	// Token: 0x17000713 RID: 1811
	// (get) Token: 0x06002986 RID: 10630 RVA: 0x00192253 File Offset: 0x00190453
	public AICorePoint CorePointInGame
	{
		get
		{
			return this._corePointInGame;
		}
	}

	// Token: 0x17000714 RID: 1812
	// (get) Token: 0x06002987 RID: 10631 RVA: 0x0019225B File Offset: 0x0019045B
	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x17000715 RID: 1813
	// (get) Token: 0x06002988 RID: 10632 RVA: 0x00192268 File Offset: 0x00190468
	// (set) Token: 0x06002989 RID: 10633 RVA: 0x00192270 File Offset: 0x00190470
	public float SSafeRad { get; set; }

	// Token: 0x17000716 RID: 1814
	// (get) Token: 0x0600298A RID: 10634 RVA: 0x00192279 File Offset: 0x00190479
	// (set) Token: 0x0600298B RID: 10635 RVA: 0x00192281 File Offset: 0x00190481
	public bool HaveSafeRadius { get; set; }

	// Token: 0x0600298C RID: 10636 RVA: 0x0019228A File Offset: 0x0019048A
	public void SetCore(AICorePoint coreP)
	{
		this.HaveSafeRadius = (this.SafeRad > 0f);
		this.SSafeRad = this.SafeRad * this.SafeRad;
		this._corePointInGame = coreP;
		this._idCore = this._corePointInGame.Id;
	}

	// Token: 0x0600298D RID: 10637 RVA: 0x0031CFF0 File Offset: 0x0031B1F0
	public void DrawGizmos()
	{
		float radius = 0.1f;
		if (this.IsForPrewarm)
		{
			if (this.IsAuto)
			{
				Gizmos.color = AIMinePoint.PREWARM_POINT_AUTO;
			}
			else
			{
				Gizmos.color = AIMinePoint.PREWARM_POINT;
			}
		}
		else if (this.IsAuto)
		{
			Gizmos.color = AIMinePoint.AUTO_POINT;
		}
		else
		{
			Gizmos.color = Color.red;
		}
		Gizmos.DrawSphere(this.Position, 0.2f);
		Gizmos.DrawWireSphere(this.Position, 0.21f);
		Tuple<Vector3, Vector3> sidePoints = this.GetSidePoints();
		Vector3 item = sidePoints.Item1;
		Vector3 item2 = sidePoints.Item2;
		Gizmos.DrawSphere(item, radius);
		Gizmos.DrawSphere(item2, radius);
		Gizmos.DrawLine(item2, item);
		Gizmos.DrawLine(this.Position, this.Position + Vector3.up * this.Priority);
	}

	// Token: 0x0600298E RID: 10638 RVA: 0x0031D0B8 File Offset: 0x0031B2B8
	public Tuple<Vector3, Vector3> GetSidePoints()
	{
		float y = base.transform.rotation.eulerAngles.y;
		Vector3 b = GClass855.RotateOnAngUp(AIMinePoint.BaseLook, -y) * this.Delta;
		Vector3 item = this.Position + b;
		Vector3 item2 = this.Position - b;
		return new Tuple<Vector3, Vector3>(item, item2);
	}

	// Token: 0x0600298F RID: 10639 RVA: 0x001922CA File Offset: 0x001904CA
	public void OnDrawGizmosSelected()
	{
		this.DrawGizmos();
	}

	// Token: 0x06002990 RID: 10640 RVA: 0x001922D2 File Offset: 0x001904D2
	public void OnDrawGizmos()
	{
		if (GClass806.AIMine)
		{
			this.DrawGizmos();
		}
	}

	// Token: 0x04002120 RID: 8480
	[SerializeField]
	private int _idCore = -1;

	// Token: 0x04002121 RID: 8481
	public int Id = -1;

	// Token: 0x04002122 RID: 8482
	public float Delta = 1f;

	// Token: 0x04002123 RID: 8483
	public static Vector3 BaseLook = Vector3.forward;

	// Token: 0x04002124 RID: 8484
	private static Color AUTO_POINT = new Color(0.85f, 0.3f, 0f, 1f);

	// Token: 0x04002125 RID: 8485
	private static Color PREWARM_POINT = new Color(0.25f, 0.1f, 0.7f, 1f);

	// Token: 0x04002126 RID: 8486
	private static Color PREWARM_POINT_AUTO = new Color(0.15f, 0.1f, 0.9f, 1f);

	// Token: 0x04002127 RID: 8487
	public bool IsAuto;

	// Token: 0x04002128 RID: 8488
	public bool IsForPrewarm;

	// Token: 0x04002129 RID: 8489
	public float SafeRad = -1f;

	// Token: 0x0400212A RID: 8490
	public float Priority;

	// Token: 0x0400212B RID: 8491
	private AICorePoint _corePointInGame;
}
