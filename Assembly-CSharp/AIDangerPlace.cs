using System;
using UnityEngine;

// Token: 0x02000207 RID: 519
[Serializable]
public class AIDangerPlace : IPositionPoint
{
	// Token: 0x17000330 RID: 816
	// (get) Token: 0x06000C54 RID: 3156 RVA: 0x0017DCF2 File Offset: 0x0017BEF2
	public Vector3 Position
	{
		get
		{
			return this._pos;
		}
	}

	// Token: 0x06000C55 RID: 3157 RVA: 0x0017DCFA File Offset: 0x0017BEFA
	public void SetPos(Vector3 p)
	{
		this._pos = p;
	}

	// Token: 0x04000ACE RID: 2766
	[SerializeField]
	public Vector3 _pos;
}
