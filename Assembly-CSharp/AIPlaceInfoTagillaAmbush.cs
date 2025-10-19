using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020004EA RID: 1258
public class AIPlaceInfoTagillaAmbush : AIPlaceInfo
{
	// Token: 0x060029C4 RID: 10692 RVA: 0x0019256E File Offset: 0x0019076E
	public override void OnEnterPlace(Player player)
	{
		this.method_0(player, true);
		base.OnEnterPlace(player);
	}

	// Token: 0x060029C5 RID: 10693 RVA: 0x0019257F File Offset: 0x0019077F
	public override void OnLeavePlace(Player player)
	{
		this.method_0(player, false);
		base.OnLeavePlace(player);
	}

	// Token: 0x060029C6 RID: 10694 RVA: 0x0031D9E8 File Offset: 0x0031BBE8
	public void method_0(Player player, bool state)
	{
		foreach (BotOwner botOwner in BotsController.FindBotControllerEditorOnly().Bots.BotOwners)
		{
		}
	}

	// Token: 0x060029C7 RID: 10695 RVA: 0x0031DA38 File Offset: 0x0031BC38
	public Transform method_1(BotOwner owner)
	{
		AIPlaceInfoTagillaAmbush.EPointSearchType pointSearchType = this._pointSearchType;
		if (pointSearchType != AIPlaceInfoTagillaAmbush.EPointSearchType.Random && pointSearchType == AIPlaceInfoTagillaAmbush.EPointSearchType.Nearest)
		{
			Transform transform = this._ambushPoints[0];
			float num = owner.Position.SqrDistance(transform.position);
			for (int i = 1; i < this._ambushPoints.Count; i++)
			{
				float num2 = owner.Position.SqrDistance(this._ambushPoints[i].position);
				if (num2 < num)
				{
					num = num2;
					transform = this._ambushPoints[i];
				}
			}
			return transform;
		}
		return this._ambushPoints[GClass856.RandomInclude(0, this._ambushPoints.Count - 1)];
	}

	// Token: 0x060029C8 RID: 10696 RVA: 0x00192590 File Offset: 0x00190790
	public void method_2(BotOwner ambushOwner, bool state)
	{
		if (ambushOwner.Memory.GoalEnemy != null)
		{
			return;
		}
		this.method_1(ambushOwner);
	}

	// Token: 0x060029C9 RID: 10697 RVA: 0x0031DADC File Offset: 0x0031BCDC
	public void OnDrawGizmos()
	{
		if (DebugBotData.Instance.Gizmos.DrawTagillaAmbushPlace)
		{
			Gizmos.color = Color.magenta;
			Gizmos.DrawSphere(base.transform.position, 0.6f);
			foreach (Transform transform in this._ambushPoints)
			{
				if (transform != null)
				{
					Gizmos.color = Color.yellow;
					Gizmos.DrawSphere(transform.position, 0.3f);
					Gizmos.DrawLine(base.transform.position, transform.transform.position);
				}
			}
		}
	}

	// Token: 0x04002157 RID: 8535
	[SerializeField]
	private readonly List<Transform> _ambushPoints = new List<Transform>();

	// Token: 0x04002158 RID: 8536
	[SerializeField]
	private readonly AIPlaceInfoTagillaAmbush.EPointSearchType _pointSearchType = AIPlaceInfoTagillaAmbush.EPointSearchType.Nearest;

	// Token: 0x04002159 RID: 8537
	[SerializeField]
	private readonly float _maxAmbushDistance = 100f;

	// Token: 0x020022EE RID: 8942
	public enum EPointSearchType
	{
		// Token: 0x0400D20D RID: 53773
		Random = 1,
		// Token: 0x0400D20E RID: 53774
		Nearest
	}
}
