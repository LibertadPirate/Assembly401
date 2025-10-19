using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020004F5 RID: 1269
public class GClass636
{
	// Token: 0x060029F7 RID: 10743 RVA: 0x0031E80C File Offset: 0x0031CA0C
	public void Init(BotsController botsController, BotZone[] botZones)
	{
		this.BotsController_0 = botsController;
		this.BotsController_0.Bots.OnBotRemove += this.method_0;
		foreach (BotZone botZone in botZones)
		{
			if (!(botZone.ZoneNavMeshCutters == null))
			{
				foreach (NavMeshCutGroup navMeshCutGroup in botZone.ZoneNavMeshCutters.CutterGroups)
				{
					foreach (NavMeshCutElement navMeshCutElement in navMeshCutGroup._elements)
					{
						this.List_0.Add(navMeshCutElement);
						navMeshCutElement.Obstacle.carving = false;
					}
				}
			}
		}
	}

	// Token: 0x060029F8 RID: 10744 RVA: 0x0031E900 File Offset: 0x0031CB00
	public void method_0(BotOwner bot)
	{
		Vector3 position = bot.Position;
		foreach (NavMeshCutElement navMeshCutElement in this.List_0)
		{
			if (navMeshCutElement.IsInside(position))
			{
				if (navMeshCutElement.TryCut())
				{
					Action<BotOwner, NavMeshCutElement> onCutComplete = this.OnCutComplete;
					if (onCutComplete != null)
					{
						onCutComplete(bot, navMeshCutElement);
					}
				}
				break;
			}
		}
	}

	// Token: 0x060029F9 RID: 10745 RVA: 0x0019283B File Offset: 0x00190A3B
	public void Dispose()
	{
		this.BotsController_0.Bots.OnBotRemove -= this.method_0;
	}

	// Token: 0x04002184 RID: 8580
	[NonSerialized]
	public List<NavMeshCutElement> List_0 = new List<NavMeshCutElement>();

	// Token: 0x04002185 RID: 8581
	[NonSerialized]
	public BotsController BotsController_0;

	// Token: 0x04002186 RID: 8582
	public Action<BotOwner, NavMeshCutElement> OnCutComplete;
}
