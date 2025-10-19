using System;
using System.Collections.Generic;
using EFT;
using EFT.Interactive;
using UnityEngine;

// Token: 0x0200041E RID: 1054
public class PatrolExfiltrationPointsData : GClass429
{
	// Token: 0x170005A1 RID: 1441
	// (get) Token: 0x0600224A RID: 8778 RVA: 0x0018D9F0 File Offset: 0x0018BBF0
	public AIExfiltrationPoint CachedExfiltrationPoint
	{
		get
		{
			return this.CachedExfiltrationPoint_1;
		}
	}

	// Token: 0x0600224B RID: 8779 RVA: 0x0018D9F8 File Offset: 0x0018BBF8
	public PatrolExfiltrationPointsData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600224C RID: 8780 RVA: 0x0018DA01 File Offset: 0x0018BC01
	public bool HaveActions()
	{
		if (this.CachedExfiltrationPoint_1 == null)
		{
			this.UpdateFindNextExfiltrationPoint();
		}
		return this.CachedExfiltrationPoint_1 != null;
	}

	// Token: 0x0600224D RID: 8781 RVA: 0x00300CE0 File Offset: 0x002FEEE0
	public void UpdateFindNextExfiltrationPoint()
	{
		if (this.NextCheck > Time.time)
		{
			return;
		}
		this.NextCheck = Time.time + GClass856.Random(5f, 6f);
		this.AtPointNow = false;
		List<AIExfiltrationPoint> exfiltrationPoints = this.BotOwner_0.BotsController.CoversData.Patrols.ExfiltrationPoints;
		float num = float.MaxValue;
		foreach (AIExfiltrationPoint aiexfiltrationPoint in exfiltrationPoints)
		{
			if (!(aiexfiltrationPoint.CorePointInGame != null) || aiexfiltrationPoint.CorePointInGame.ConnectionGroupId == this.BotOwner_0.StartCorePoint.ConnectionGroupId)
			{
				if (aiexfiltrationPoint.ExfiltrationPoint == null)
				{
					for (int i = 0; i < ExfiltrationControllerClass.Instance.ExfiltrationPoints.Length; i++)
					{
						ExfiltrationPoint exfiltrationPoint = ExfiltrationControllerClass.Instance.ExfiltrationPoints[i];
						if (exfiltrationPoint.Settings.Name == aiexfiltrationPoint.Name)
						{
							aiexfiltrationPoint.LinkExfiltration(exfiltrationPoint);
							break;
						}
					}
				}
				if (!(aiexfiltrationPoint.ExfiltrationPoint == null) && aiexfiltrationPoint.ExfiltrationPoint.Status != EExfiltrationStatus.NotPresent)
				{
					bool flag = false;
					for (int j = 0; j < aiexfiltrationPoint.ExfiltrationPoint.Requirements.Length; j++)
					{
						if (aiexfiltrationPoint.ExfiltrationPoint.Requirements[j].Requirement != ERequirementState.None)
						{
							flag = true;
						}
					}
					if (!flag)
					{
						float num2 = this.BotOwner_0.Position.SqrDistance(aiexfiltrationPoint.Position);
						if (num2 < num)
						{
							num = num2;
							this.CachedExfiltrationPoint_1 = aiexfiltrationPoint;
						}
					}
				}
			}
		}
	}

	// Token: 0x0600224E RID: 8782 RVA: 0x0018DA1A File Offset: 0x0018BC1A
	public void ComeToExfiltrationPoint()
	{
		if (this.AtPointNow)
		{
			return;
		}
		this.LastTimeToPoint = Time.time;
		this.AtPointNow = true;
		this.StayAtPointPeriod = GClass856.Random(5f, 15f);
	}

	// Token: 0x0400185A RID: 6234
	[NonSerialized]
	public const float MAX_FAR_SDIST = 90000f;

	// Token: 0x0400185B RID: 6235
	[NonSerialized]
	public float NextCheck;

	// Token: 0x0400185C RID: 6236
	[NonSerialized]
	public float DropPointTime;

	// Token: 0x0400185D RID: 6237
	[NonSerialized]
	public float LastTimeToPoint;

	// Token: 0x0400185E RID: 6238
	[NonSerialized]
	public float TimeDropVisited;

	// Token: 0x0400185F RID: 6239
	[NonSerialized]
	public float StayAtPointPeriod;

	// Token: 0x04001860 RID: 6240
	[NonSerialized]
	public AIExfiltrationPoint CachedExfiltrationPoint_1;

	// Token: 0x04001861 RID: 6241
	[NonSerialized]
	public bool AtPointNow;
}
