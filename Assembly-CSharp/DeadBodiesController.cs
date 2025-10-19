using System;
using System.Collections.Generic;
using EFT;
using UnityEngine.AI;

// Token: 0x02000452 RID: 1106
public class DeadBodiesController
{
	// Token: 0x170005CD RID: 1485
	// (get) Token: 0x060023F2 RID: 9202 RVA: 0x0018EE24 File Offset: 0x0018D024
	public int BodiesCount
	{
		get
		{
			return this.Bodies.Count;
		}
	}

	// Token: 0x060023F3 RID: 9203 RVA: 0x0018EE31 File Offset: 0x0018D031
	public DeadBodiesController(BotZoneGroupsDictionary groups)
	{
		this.Groups = groups;
	}

	// Token: 0x060023F4 RID: 9204 RVA: 0x003070C8 File Offset: 0x003052C8
	public void RemoveBody(GClass386 body)
	{
		this.Bodies.Remove(body);
		foreach (List<GClass386> list in this.Bodiesgroups.Values)
		{
			list.Remove(body);
		}
	}

	// Token: 0x060023F5 RID: 9205 RVA: 0x0018EE65 File Offset: 0x0018D065
	public List<GClass386> BodiesByGroup(BotsGroup botsGroup)
	{
		if (!this.Bodiesgroups.ContainsKey(botsGroup))
		{
			this.Bodiesgroups.Add(botsGroup, new List<GClass386>());
		}
		return this.Bodiesgroups[botsGroup];
	}

	// Token: 0x060023F6 RID: 9206 RVA: 0x00307130 File Offset: 0x00305330
	public void AddBody(BotsGroup botsGroup, GClass386 body)
	{
		List<GClass386> list;
		if (!this.Bodiesgroups.TryGetValue(botsGroup, out list))
		{
			list = new List<GClass386>();
			this.Bodiesgroups.Add(botsGroup, list);
		}
		list.Add(body);
	}

	// Token: 0x060023F7 RID: 9207 RVA: 0x00307168 File Offset: 0x00305368
	public bool HaveBody(IPlayer player)
	{
		foreach (KeyValuePair<BotsGroup, List<GClass386>> keyValuePair in this.Bodiesgroups)
		{
			List<GClass386> value = keyValuePair.Value;
			if (value != null)
			{
				using (List<GClass386>.Enumerator enumerator2 = value.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.Player == player)
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060023F8 RID: 9208 RVA: 0x0030720C File Offset: 0x0030540C
	public void AddBody(IPlayer player)
	{
		if (this.HaveBody(player))
		{
			return;
		}
		List<BotsGroup> list = new List<BotsGroup>();
		foreach (KeyValuePair<BotZone, GClass575> keyValuePair in this.Groups)
		{
			List<PatrolPoint> points = keyValuePair.Key.PatrolWays[0].Points;
			for (int i = 0; i < points.Count; i++)
			{
				if ((points[i].position - player.Transform.position).sqrMagnitude < LocalBotSettingsProviderClass.Core.DIST_NOT_TO_GROUP_SQR)
				{
					list.AddRange(keyValuePair.Value.GetGroups(true));
					break;
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		BotsGroup botsGroup = null;
		foreach (BotsGroup botsGroup2 in list)
		{
			NavMeshPath path = new NavMeshPath();
			if (NavMesh.CalculatePath(botsGroup2.BotZone.PatrolWays[0].Points[0].position, player.Transform.position, -1, path))
			{
				botsGroup = botsGroup2;
				break;
			}
		}
		if (botsGroup == null)
		{
			return;
		}
		GClass386 gclass = new GClass386(botsGroup, list, player.AIData.IsAI, player.Side, player.Transform.position, player);
		foreach (BotsGroup botsGroup3 in list)
		{
			this.AddBody(botsGroup3, gclass);
		}
		this.Bodies.Add(gclass);
	}

	// Token: 0x04001976 RID: 6518
	public List<GClass386> Bodies = new List<GClass386>(10);

	// Token: 0x04001977 RID: 6519
	[NonSerialized]
	public Dictionary<BotsGroup, List<GClass386>> Bodiesgroups = new Dictionary<BotsGroup, List<GClass386>>(10);

	// Token: 0x04001978 RID: 6520
	[NonSerialized]
	public BotZoneGroupsDictionary Groups = new BotZoneGroupsDictionary();
}
