using System;
using System.Collections.Generic;
using EFT;
using EFT.Interactive;
using UnityEngine;

// Token: 0x0200020A RID: 522
[Serializable]
public class AIExfiltrationPoint : IAICorePointLink
{
	// Token: 0x17000331 RID: 817
	// (get) Token: 0x06000C5F RID: 3167 RVA: 0x0017DD3D File Offset: 0x0017BF3D
	public AICorePoint CorePointInGame { get; }

	// Token: 0x17000332 RID: 818
	// (get) Token: 0x06000C60 RID: 3168 RVA: 0x0017DD45 File Offset: 0x0017BF45
	public Vector3 Position
	{
		get
		{
			return this._pos;
		}
	}

	// Token: 0x17000333 RID: 819
	// (get) Token: 0x06000C61 RID: 3169 RVA: 0x0017DD4D File Offset: 0x0017BF4D
	public int Id
	{
		get
		{
			return this._id;
		}
	}

	// Token: 0x17000334 RID: 820
	// (get) Token: 0x06000C62 RID: 3170 RVA: 0x0017DD55 File Offset: 0x0017BF55
	public float ExfiltrationTime
	{
		get
		{
			return this.ExfiltrationPoint.Settings.ExfiltrationTime;
		}
	}

	// Token: 0x17000335 RID: 821
	// (get) Token: 0x06000C63 RID: 3171 RVA: 0x0017DD67 File Offset: 0x0017BF67
	public string Name
	{
		get
		{
			return this._name;
		}
	}

	// Token: 0x17000336 RID: 822
	// (get) Token: 0x06000C64 RID: 3172 RVA: 0x0017DD6F File Offset: 0x0017BF6F
	// (set) Token: 0x06000C65 RID: 3173 RVA: 0x0017DD77 File Offset: 0x0017BF77
	public ExfiltrationPoint ExfiltrationPoint { get; set; }

	// Token: 0x06000C66 RID: 3174 RVA: 0x00299470 File Offset: 0x00297670
	public AIExfiltrationPoint(int id, Vector3 stayPoint, AICorePoint core, ExfiltrationPoint exfiltration)
	{
		this._id = id;
		this._pos = stayPoint;
		this.Core = core;
		this._coreId = this.Core.Id;
		this._name = exfiltration.Settings.Name;
	}

	// Token: 0x06000C67 RID: 3175 RVA: 0x0017DD80 File Offset: 0x0017BF80
	public void LinkExfiltration(ExfiltrationPoint point)
	{
		this.ExfiltrationPoint = point;
	}

	// Token: 0x06000C68 RID: 3176 RVA: 0x0017DD89 File Offset: 0x0017BF89
	public void AddPositionAdditional(Vector3 pos)
	{
		this._posAdditional.Add(pos);
	}

	// Token: 0x06000C69 RID: 3177 RVA: 0x002994C8 File Offset: 0x002976C8
	public Vector3 GetPosition(BotOwner owner)
	{
		if (owner.BotsGroup.MembersCount == 1)
		{
			return this._pos;
		}
		if (!owner.Boss.IamBoss && this._posAdditional.Count != 0)
		{
			int index = owner.BotFollower.Index;
			return this._posAdditional[index % this._posAdditional.Count];
		}
		return this._pos;
	}

	// Token: 0x06000C6A RID: 3178 RVA: 0x0017DD97 File Offset: 0x0017BF97
	public void Restore(AICorePointHolder coresHolder)
	{
		this.Core = coresHolder.GetCorePoint(this._coreId);
	}

	// Token: 0x06000C6B RID: 3179 RVA: 0x00299530 File Offset: 0x00297730
	public void DrawGizmos()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(this._pos, 0.1f);
		Gizmos.DrawWireSphere(this._pos + Vector3.up, 0.1f);
		Gizmos.DrawLine(this._pos + Vector3.up, this._pos);
	}

	// Token: 0x04000AD3 RID: 2771
	[SerializeField]
	public int _id;

	// Token: 0x04000AD4 RID: 2772
	[SerializeField]
	public Vector3 _pos;

	// Token: 0x04000AD5 RID: 2773
	[SerializeField]
	public List<Vector3> _posAdditional = new List<Vector3>();

	// Token: 0x04000AD6 RID: 2774
	[NonSerialized]
	public AICorePoint Core;

	// Token: 0x04000AD7 RID: 2775
	[SerializeField]
	public int _coreId;

	// Token: 0x04000AD8 RID: 2776
	[SerializeField]
	public string _name;
}
