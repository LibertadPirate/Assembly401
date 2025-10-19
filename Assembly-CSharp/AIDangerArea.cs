using System;
using UnityEngine;

// Token: 0x02000222 RID: 546
public class AIDangerArea
{
	// Token: 0x1700035C RID: 860
	// (get) Token: 0x06000D36 RID: 3382 RVA: 0x0017E59E File Offset: 0x0017C79E
	// (set) Token: 0x06000D37 RID: 3383 RVA: 0x0017E5A6 File Offset: 0x0017C7A6
	public bool IsAssaultIsReady { get; set; }

	// Token: 0x1700035D RID: 861
	// (get) Token: 0x06000D38 RID: 3384 RVA: 0x0017E5AF File Offset: 0x0017C7AF
	public float SRad { get; }

	// Token: 0x1700035E RID: 862
	// (get) Token: 0x06000D39 RID: 3385 RVA: 0x0017E5B7 File Offset: 0x0017C7B7
	public int Id { get; }

	// Token: 0x1700035F RID: 863
	// (get) Token: 0x06000D3A RID: 3386 RVA: 0x0017E5BF File Offset: 0x0017C7BF
	public bool IsActive { get; }

	// Token: 0x06000D3B RID: 3387 RVA: 0x0029CAB0 File Offset: 0x0029ACB0
	public AIDangerArea(Vector3 point, float rad, float period)
	{
		this.IsActive = 0;
		this.Period = period;
		if (this.Period > 0f)
		{
			this.EndTime = this.Period + Time.time;
		}
		else
		{
			this.EndTime = -1f;
		}
		this.Point = point;
		this.Rad = rad;
		this.SRad = rad * rad;
		this.Id = Guid.NewGuid().GetHashCode();
	}

	// Token: 0x06000D3C RID: 3388 RVA: 0x0029CB30 File Offset: 0x0029AD30
	public bool IsPointInside(Vector3 point)
	{
		return (point - this.Point).sqrMagnitude < this.SRad;
	}

	// Token: 0x06000D3D RID: 3389 RVA: 0x0017E5C7 File Offset: 0x0017C7C7
	public void Complete()
	{
	}

	// Token: 0x06000D3E RID: 3390 RVA: 0x0017E5C9 File Offset: 0x0017C7C9
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(this.Point, 0.4f);
		Gizmos.DrawWireSphere(this.Point, this.Rad);
	}

	// Token: 0x04000B6E RID: 2926
	public Vector3 Point;

	// Token: 0x04000B6F RID: 2927
	public float Rad;

	// Token: 0x04000B70 RID: 2928
	public float Period;

	// Token: 0x04000B71 RID: 2929
	public float EndTime;
}
