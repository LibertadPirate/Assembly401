using System;
using UnityEngine;

// Token: 0x02000844 RID: 2116
public class SkirmishResultDebug : MonoBehaviour
{
	// Token: 0x0600448E RID: 17550 RVA: 0x0037D308 File Offset: 0x0037B508
	public void Init(Vector3 from, Vector3 to, string aggressor, string victim, ESkirmishLogType logType, string part, string isRicochet, string isPenetrate)
	{
		this.Aggressor = aggressor;
		this.Victim = victim;
		this.FromAgressor = from;
		this.ToVictim = to;
		this.LogType = logType;
		this.Part = part;
		this.Ricochet = isRicochet;
		this.Penetrate = isPenetrate;
		bool flag = this.FromAgressor.sqrMagnitude > 0.001f;
		bool flag2 = this.ToVictim.sqrMagnitude > 0.001f;
		this.Dist = (this.FromAgressor - to).magnitude;
		if (flag2 && flag)
		{
			base.transform.position = (from + to) * 0.5f;
			return;
		}
		if (flag2)
		{
			base.transform.position = to;
			return;
		}
		if (flag)
		{
			base.transform.position = from;
		}
	}

	// Token: 0x0600448F RID: 17551 RVA: 0x0037D3D4 File Offset: 0x0037B5D4
	public void OnDrawGizmosSelected()
	{
		bool flag = this.FromAgressor.sqrMagnitude > 0.001f;
		bool flag2 = this.ToVictim.sqrMagnitude > 0.001f;
		Color color = Color.red;
		float num = 0.2f;
		switch (this.LogType)
		{
		case ESkirmishLogType.shotNotApproved:
			if (flag)
			{
				Gizmos.color = Color.red;
				Gizmos.DrawCube(this.FromAgressor, new Vector3(num, num, num));
			}
			if (flag2)
			{
				Gizmos.color = Color.cyan;
				Gizmos.DrawCube(this.ToVictim, new Vector3(num, num, num));
			}
			num = 0.05f;
			color = Color.red;
			break;
		case ESkirmishLogType.knifeHit:
			color = Color.magenta;
			break;
		case ESkirmishLogType.applyShot:
			color = Color.yellow;
			break;
		case ESkirmishLogType.shotApproved:
			color = Color.red;
			break;
		case ESkirmishLogType.onBeenKilledBy:
			color = Color.black;
			break;
		}
		if (flag)
		{
			Gizmos.color = Color.blue;
			Gizmos.DrawSphere(this.FromAgressor, num);
			Gizmos.DrawWireSphere(this.FromAgressor, num);
		}
		if (flag2)
		{
			Gizmos.color = color;
			Gizmos.DrawSphere(this.ToVictim, num);
			Gizmos.DrawWireSphere(this.ToVictim, num);
		}
		if (flag2 && flag)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawLine(this.FromAgressor, this.ToVictim);
		}
	}

	// Token: 0x04003829 RID: 14377
	public Vector3 FromAgressor;

	// Token: 0x0400382A RID: 14378
	public Vector3 ToVictim;

	// Token: 0x0400382B RID: 14379
	public string Aggressor;

	// Token: 0x0400382C RID: 14380
	public string Victim;

	// Token: 0x0400382D RID: 14381
	public float Dist;

	// Token: 0x0400382E RID: 14382
	public ESkirmishLogType LogType;

	// Token: 0x0400382F RID: 14383
	public string Part;

	// Token: 0x04003830 RID: 14384
	public string Ricochet;

	// Token: 0x04003831 RID: 14385
	public string Penetrate;
}
