using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000203 RID: 515
public class AICorePoint : MonoBehaviour, GInterface5, IPositionPoint, IAICorePointLink
{
	// Token: 0x17000318 RID: 792
	// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x0017D94A File Offset: 0x0017BB4A
	public int Id
	{
		get
		{
			return this._id;
		}
	}

	// Token: 0x17000319 RID: 793
	// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x0017D952 File Offset: 0x0017BB52
	public int ConnectionGroupId
	{
		get
		{
			return this._connectionGroupId;
		}
	}

	// Token: 0x1700031A RID: 794
	// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x0017D95A File Offset: 0x0017BB5A
	public AICorePoint CorePointInGame
	{
		get
		{
			return this;
		}
	}

	// Token: 0x1700031B RID: 795
	// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x0017D95D File Offset: 0x0017BB5D
	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x06000BF9 RID: 3065 RVA: 0x0017D96A File Offset: 0x0017BB6A
	public void AddWay(int id, GInterface5 wayTo)
	{
		this._connectionsAtNetId.Add(id);
		this.ConnectionsAtNet.Add(wayTo as AICorePoint);
	}

	// Token: 0x06000BFA RID: 3066 RVA: 0x0017D989 File Offset: 0x0017BB89
	public void ClearConnections()
	{
		this._connectionsAtNetId = new List<int>();
		this.ConnectionsAtNet = new List<AICorePoint>();
	}

	// Token: 0x06000BFB RID: 3067 RVA: 0x0017D9A1 File Offset: 0x0017BBA1
	public void SetIds(int id, int connectId)
	{
		this._connectionGroupId = connectId;
		this._id = id;
		base.gameObject.name = string.Format("AICore ID:{0} CG:{1}", this.Id, this._connectionGroupId);
	}

	// Token: 0x06000BFC RID: 3068 RVA: 0x0017D9DC File Offset: 0x0017BBDC
	public void AddToName(string addName)
	{
		base.gameObject.name = string.Format("AICore ID:{0} CG:{1} near:{2}", this.Id, this._connectionGroupId, addName);
	}

	// Token: 0x06000BFD RID: 3069 RVA: 0x0029727C File Offset: 0x0029547C
	public void GizmosDrawWays(float h)
	{
		if (base.transform == null)
		{
			return;
		}
		Gizmos.color = ((this._connectionsAtNetId.Count == 0) ? Color.yellow : Color.green);
		float d = 0.5f;
		Vector3 vector = this.Position + Vector3.up * d;
		Gizmos.DrawCube(base.transform.position + Vector3.up * h, new Vector3(0.5f, 2f * h, 0.5f));
		foreach (AICorePoint aicorePoint in this.ConnectionsAtNet)
		{
			if (!(aicorePoint == null))
			{
				Vector3 to = aicorePoint.Position + Vector3.up * d;
				Gizmos.DrawLine(aicorePoint.Position, to);
				Gizmos.DrawLine(vector, to);
				Gizmos.DrawLine(this.Position, vector);
			}
		}
	}

	// Token: 0x06000BFE RID: 3070 RVA: 0x0029738C File Offset: 0x0029558C
	public void Restore(List<AICorePoint> corePoints)
	{
		if (this.bool_0)
		{
			return;
		}
		this.bool_0 = true;
		this.ConnectionsAtNet = new List<AICorePoint>();
		using (List<int>.Enumerator enumerator = this._connectionsAtNetId.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				AICorePoint.Class135 @class = new AICorePoint.Class135();
				@class.i = enumerator.Current;
				AICorePoint aicorePoint = corePoints.FirstOrDefault(new Func<AICorePoint, bool>(@class.method_0));
				if (aicorePoint != null)
				{
					this.ConnectionsAtNet.Add(aicorePoint);
				}
			}
		}
	}

	// Token: 0x06000BFF RID: 3071 RVA: 0x00297428 File Offset: 0x00295628
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.green;
		float d = 1f;
		Gizmos.DrawSphere(base.transform.position, 0.2f);
		Gizmos.DrawCube(base.transform.position + Vector3.up * d, new Vector3(0.1f, 2f, 0.1f));
		Gizmos.DrawWireSphere(base.transform.position, 0.3f);
	}

	// Token: 0x04000A98 RID: 2712
	[SerializeField]
	private int _id;

	// Token: 0x04000A99 RID: 2713
	[SerializeField]
	private int _connectionGroupId;

	// Token: 0x04000A9A RID: 2714
	[SerializeField]
	private List<int> _connectionsAtNetId;

	// Token: 0x04000A9B RID: 2715
	[SerializeField]
	public List<AICorePoint> ConnectionsAtNet;

	// Token: 0x04000A9C RID: 2716
	[NonSerialized]
	private bool bool_0;

	// Token: 0x02002238 RID: 8760
	[CompilerGenerated]
	public class Class135
	{
		// Token: 0x06010DBA RID: 69050 RVA: 0x0022F48D File Offset: 0x0022D68D
		public bool method_0(AICorePoint x)
		{
			return x.Id == this.i;
		}

		// Token: 0x0400D02A RID: 53290
		public int i;
	}
}
