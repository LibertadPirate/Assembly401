using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000224 RID: 548
public class BotZoneEntranceInfo : MonoBehaviour
{
	// Token: 0x06000D41 RID: 3393 RVA: 0x0029CC28 File Offset: 0x0029AE28
	public void Init()
	{
		foreach (BotZoneEntrance botZoneEntrance in this.EntranceList)
		{
			List<BotZoneEntrance> list;
			if (this.dictionary_0.TryGetValue(botZoneEntrance.ConnectedAreaId, out list))
			{
				list.Add(botZoneEntrance);
			}
			else
			{
				list = new List<BotZoneEntrance>();
				this.dictionary_0.Add(botZoneEntrance.ConnectedAreaId, list);
			}
		}
	}

	// Token: 0x06000D42 RID: 3394 RVA: 0x0029CCAC File Offset: 0x0029AEAC
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		foreach (BotZoneEntrance botZoneEntrance in this.EntranceList)
		{
			botZoneEntrance.DrawGizmosSelected();
		}
	}

	// Token: 0x06000D43 RID: 3395 RVA: 0x0029CD08 File Offset: 0x0029AF08
	public BotZoneEntrance GetClosest(Vector3 pos, int areaId)
	{
		List<BotZoneEntrance> list;
		if (this.dictionary_0.TryGetValue(areaId, out list))
		{
			BotZoneEntrance result = null;
			float num = float.MaxValue;
			foreach (BotZoneEntrance botZoneEntrance in list)
			{
				float sqrMagnitude = (botZoneEntrance.CenterPoint - pos).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = botZoneEntrance;
				}
			}
			return result;
		}
		return null;
	}

	// Token: 0x04000B7B RID: 2939
	[FormerlySerializedAs("EntraceList")]
	public List<BotZoneEntrance> EntranceList = new List<BotZoneEntrance>();

	// Token: 0x04000B7C RID: 2940
	private Dictionary<int, List<BotZoneEntrance>> dictionary_0 = new Dictionary<int, List<BotZoneEntrance>>();
}
