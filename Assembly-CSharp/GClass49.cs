using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020002E7 RID: 743
public class GClass49 : GClass48
{
	// Token: 0x06001640 RID: 5696 RVA: 0x00184ADF File Offset: 0x00182CDF
	public GClass49(BotOwner bot, int priority) : base(bot, priority)
	{
		this.method_20();
	}

	// Token: 0x06001641 RID: 5697 RVA: 0x002C2B40 File Offset: 0x002C0D40
	public void method_20()
	{
		this.List_0 = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.Points.Where(new Func<GroupPoint, bool>(GClass49.Class211.class211_0.method_0)).ToList<GroupPoint>().Shuffle<GroupPoint>();
		this.Bool_4 = (this.List_0.Count > 0);
		this.Float_4 = Time.time + 30f;
	}

	// Token: 0x06001642 RID: 5698 RVA: 0x002C2BC8 File Offset: 0x002C0DC8
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.Bool_4)
		{
			if (this.Float_4 < Time.time)
			{
				this.Float_4 = Time.time + 30f;
				this.List_0 = this.List_0.Shuffle<GroupPoint>();
			}
			List<GroupPoint> list_ = this.List_0;
			if (this.BotOwner_0.BewareGrenade.GrenadeDangerPoint != null)
			{
				using (List<GroupPoint>.Enumerator enumerator = list_.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GroupPoint groupPoint = enumerator.Current;
						float sqrMagnitude = (groupPoint.Position - this.BotOwner_0.BewareGrenade.GrenadeDangerPoint.DangerPoint).sqrMagnitude;
						if (!groupPoint.IsSpotted && groupPoint.IsFreeById(this.BotOwner_0.Id) && sqrMagnitude >= LocalBotSettingsProviderClass.Core.DELTA_GRENADE_BEWARE_DIST_SQRT)
						{
							return groupPoint.GetById(this.BotOwner_0.Id);
						}
					}
					goto IL_ED;
				}
				CustomNavigationPoint result;
				return result;
			}
		}
		IL_ED:
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001643 RID: 5699 RVA: 0x00184AEF File Offset: 0x00182CEF
	public override string Name()
	{
		return "BoarGrenadeDanger";
	}

	// Token: 0x04001054 RID: 4180
	[NonSerialized]
	public List<GroupPoint> List_0;

	// Token: 0x04001055 RID: 4181
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001056 RID: 4182
	[NonSerialized]
	public float Float_4;

	// Token: 0x02002290 RID: 8848
	[CompilerGenerated]
	[Serializable]
	public class Class211
	{
		// Token: 0x06010E8F RID: 69263 RVA: 0x0022FFD5 File Offset: 0x0022E1D5
		public bool method_0(GroupPoint x)
		{
			return x.Special.HasFlag(ECoverPointSpecial.forFollowers);
		}

		// Token: 0x0400D113 RID: 53523
		public static readonly GClass49.Class211 class211_0 = new GClass49.Class211();

		// Token: 0x0400D114 RID: 53524
		public static Func<GroupPoint, bool> func_0;
	}
}
