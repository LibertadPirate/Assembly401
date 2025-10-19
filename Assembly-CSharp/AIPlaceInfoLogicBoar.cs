using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020004E6 RID: 1254
public class AIPlaceInfoLogicBoar : AIPlaceInfoLogic
{
	// Token: 0x17000719 RID: 1817
	// (get) Token: 0x060029BA RID: 10682 RVA: 0x001924A7 File Offset: 0x001906A7
	public Vector3 Position
	{
		get
		{
			if (this.nullable_0 == null)
			{
				return base.transform.position;
			}
			return this.nullable_0.Value;
		}
	}

	// Token: 0x060029BB RID: 10683 RVA: 0x0031D988 File Offset: 0x0031BB88
	public override void Init(AIPlaceInfo aiPlaceInfo, BotsController botsController)
	{
		if (this.PossiblePositions != null && this.PossiblePositions.Count > 0)
		{
			Transform transform = this.PossiblePositions.RandomElement<Transform>();
			this.nullable_0 = new Vector3?(transform.position);
		}
		else
		{
			this.nullable_0 = new Vector3?(base.transform.position);
		}
		base.Init(aiPlaceInfo, botsController);
	}

	// Token: 0x060029BC RID: 10684 RVA: 0x001924CD File Offset: 0x001906CD
	public void OnDrawGizmosSelected()
	{
		Gizmos.DrawSphere(base.transform.position, 0.1f);
		Gizmos.DrawWireSphere(base.transform.position, 0.2f);
	}

	// Token: 0x0400214B RID: 8523
	public bool PermanentVision;

	// Token: 0x0400214C RID: 8524
	public List<Transform> PossiblePositions = new List<Transform>();

	// Token: 0x0400214D RID: 8525
	private Vector3? nullable_0;
}
