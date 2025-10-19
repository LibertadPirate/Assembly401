using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020002E5 RID: 741
public abstract class GClass50 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001633 RID: 5683 RVA: 0x002C240C File Offset: 0x002C060C
	public GClass50(BotOwner bot, int priority)
	{
		GClass50.Class210 @class = new GClass50.Class210();
		@class.bot = bot;
		base..ctor(@class.bot, priority);
		this.Vector3_0 = this.BotOwner_0.Position;
		this.method_13();
		this.List_0 = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.Points.Where(new Func<GroupPoint, bool>(@class.method_0)).ToList<GroupPoint>();
		int num = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.Points.Count(new Func<GroupPoint, bool>(@class.method_1));
		this.Bool_4 = (this.List_0.Count > 10 && num > 5);
	}

	// Token: 0x06001634 RID: 5684 RVA: 0x002C24DC File Offset: 0x002C06DC
	public void method_13()
	{
		foreach (AIPlaceInfo aiplaceInfo in this.BotOwner_0.BotsController.CoversData.AIPlaceInfoHolder.Places)
		{
			AIPlaceInfoLogicBoar aiplaceInfoLogicBoar = aiplaceInfo.InfoLogicAllEnemy as AIPlaceInfoLogicBoar;
			if (aiplaceInfoLogicBoar != null)
			{
				this.method_14(aiplaceInfo, aiplaceInfoLogicBoar);
				break;
			}
		}
	}

	// Token: 0x06001635 RID: 5685 RVA: 0x00184AA7 File Offset: 0x00182CA7
	public void method_14(AIPlaceInfo aiPlaceInfo, AIPlaceInfoLogicBoar infoLogicZryachiy)
	{
		this.Vector3_0 = infoLogicZryachiy.Position;
	}

	// Token: 0x04001044 RID: 4164
	[NonSerialized]
	public int Int_1 = -1;

	// Token: 0x04001045 RID: 4165
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001046 RID: 4166
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001047 RID: 4167
	[NonSerialized]
	public List<GroupPoint> List_0;

	// Token: 0x0200228F RID: 8847
	[CompilerGenerated]
	public class Class210
	{
		// Token: 0x06010E8B RID: 69259 RVA: 0x0022FF59 File Offset: 0x0022E159
		public bool method_0(GroupPoint x)
		{
			return x.Special.HasFlag(ECoverPointSpecial.forFollowers) && x.ConnectionGroup == this.bot.StartCorePoint.ConnectionGroupId;
		}

		// Token: 0x06010E8C RID: 69260 RVA: 0x0022FF8D File Offset: 0x0022E18D
		public bool method_1(GroupPoint x)
		{
			return x.Special.HasFlag(ECoverPointSpecial.forBoss) && x.ConnectionGroup == this.bot.StartCorePoint.ConnectionGroupId;
		}

		// Token: 0x0400D112 RID: 53522
		public BotOwner bot;
	}
}
