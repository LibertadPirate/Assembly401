using System;
using System.Collections.Generic;
using System.Linq;
using EFT;
using UnityEngine;

// Token: 0x02000579 RID: 1401
public class BotsPatrolGeneratorGameEvent : GClass670
{
	// Token: 0x170007BE RID: 1982
	// (get) Token: 0x06002D64 RID: 11620 RVA: 0x00194FAE File Offset: 0x001931AE
	// (set) Token: 0x06002D65 RID: 11621 RVA: 0x00194FB6 File Offset: 0x001931B6
	public int ConnectionGroupId { get; set; } = -1;

	// Token: 0x06002D66 RID: 11622 RVA: 0x00194FBF File Offset: 0x001931BF
	public BotsPatrolGeneratorGameEvent(BotsClass botsList, AICoversData controller) : base(botsList)
	{
		this.CoversData = controller;
	}

	// Token: 0x170007BF RID: 1983
	// (get) Token: 0x06002D67 RID: 11623 RVA: 0x00194FD6 File Offset: 0x001931D6
	public override List<int> LayersToActivate
	{
		get
		{
			return new List<int>
			{
				507
			};
		}
	}

	// Token: 0x170007C0 RID: 1984
	// (get) Token: 0x06002D68 RID: 11624 RVA: 0x00194FE8 File Offset: 0x001931E8
	public override List<int> LayersToDeActivate { get; }

	// Token: 0x06002D69 RID: 11625 RVA: 0x00194FF0 File Offset: 0x001931F0
	public override bool CanActivate(BotOwner bot)
	{
		return true;
	}

	// Token: 0x06002D6A RID: 11626 RVA: 0x0032A75C File Offset: 0x0032895C
	public override void Activate()
	{
		RunddansControllerAbstractClass runddansControllerAbstractClass;
		if (RunddansControllerAbstractClass.Exist<RunddansControllerAbstractClass>(out runddansControllerAbstractClass))
		{
			KeyValuePair<int, EventObject> keyValuePair = runddansControllerAbstractClass.Objects.FirstOrDefault<KeyValuePair<int, EventObject>>();
			if (keyValuePair.Key != 0)
			{
				this.GeneratorData = keyValuePair.Value;
				this.GeneratorData.OnFinish += this.method_3;
				this.IsActive = true;
				this.BotsClass.OnBotAdd += this.method_4;
				this.method_1();
				Vector3 position = this.GeneratorData.transform.position;
				GroupPoint closest = this.CoversData.GetClosest(position);
				if (closest != null)
				{
					this.ConnectionGroupId = closest.ConnectionGroup;
				}
				this.Start("GeneratorFound");
			}
			else
			{
				this.IsActive = false;
			}
		}
		else
		{
			this.IsActive = false;
		}
	}

	// Token: 0x06002D6B RID: 11627 RVA: 0x0032A820 File Offset: 0x00328A20
	public void method_1()
	{
		foreach (BotOwner botOwner in this.BotsClass.BotOwners)
		{
			botOwner.StandBy.CanDoStandBy = false;
			botOwner.StandBy.Activate();
		}
	}

	// Token: 0x06002D6C RID: 11628 RVA: 0x0032A884 File Offset: 0x00328A84
	public void method_2()
	{
		foreach (BotOwner botOwner in this.BotsClass.BotOwners)
		{
			botOwner.StandBy.CanDoStandBy = true;
		}
	}

	// Token: 0x06002D6D RID: 11629 RVA: 0x00194FF3 File Offset: 0x001931F3
	public void method_3()
	{
		this.GeneratorData.OnFinish -= this.method_3;
		this.Dispose();
	}

	// Token: 0x06002D6E RID: 11630 RVA: 0x00195012 File Offset: 0x00193212
	public override void Dispose()
	{
		this.method_2();
		this.BotsClass.OnBotAdd -= this.method_4;
		this.IsActive = false;
	}

	// Token: 0x170007C1 RID: 1985
	// (get) Token: 0x06002D6F RID: 11631 RVA: 0x00195038 File Offset: 0x00193238
	public bool EventObjectCompleteSuccess
	{
		get
		{
			return !this.IsActive && this.GeneratorData != null && this.GeneratorData.State == EventObject.EState.Running;
		}
	}

	// Token: 0x06002D70 RID: 11632 RVA: 0x00195060 File Offset: 0x00193260
	public void method_4(BotOwner botOwner)
	{
		if (this.IsActive)
		{
			base.method_0(botOwner);
		}
	}

	// Token: 0x04002456 RID: 9302
	public EventObject GeneratorData;

	// Token: 0x04002457 RID: 9303
	public bool IsActive;

	// Token: 0x04002458 RID: 9304
	[NonSerialized]
	public AICoversData CoversData;
}
