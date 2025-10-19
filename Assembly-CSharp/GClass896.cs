using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200071E RID: 1822
public class GClass896
{
	// Token: 0x06003C1C RID: 15388 RVA: 0x0019F5CB File Offset: 0x0019D7CB
	public void PrecacheGag(string chokeKey)
	{
		if (this.Dictionary_0.ContainsKey(chokeKey))
		{
			return;
		}
		this.Dictionary_0.Add(chokeKey, new List<GClass895>(10));
	}

	// Token: 0x06003C1D RID: 15389 RVA: 0x003611FC File Offset: 0x0035F3FC
	public void InitGag(Vector3 position, float clipLength, float rolloff, float chokeTime, Vector2 gagRadius, string chokeKey = "")
	{
		GClass895 @object = this.Gclass944_0.GetObject();
		@object.EndTime = AudioSettings.dspTime + (double)(clipLength * chokeTime);
		@object.Radius = gagRadius;
		@object.Position = position;
		@object.Rolloff = rolloff;
		this.Dictionary_0[chokeKey].Add(@object);
	}

	// Token: 0x06003C1E RID: 15390 RVA: 0x00361250 File Offset: 0x0035F450
	public bool CheckGagsLimit(Vector3 position, Vector3 listenerPos, float sqrDistance, string chokeKey = "")
	{
		List<GClass895> list;
		if (this.Dictionary_0.TryGetValue(chokeKey, out list))
		{
			for (int i = list.Count - 1; i > -1; i--)
			{
				GClass895 item = list[i];
				if (!list[i].IsActive)
				{
					this.Gclass944_0.PutObject(item);
					list.RemoveAt(i);
				}
				else if (list[i].IsChoked(position, listenerPos, sqrDistance))
				{
					return false;
				}
			}
		}
		else
		{
			this.Dictionary_0.Add(chokeKey, new List<GClass895>(10));
		}
		return true;
	}

	// Token: 0x04003199 RID: 12697
	[NonSerialized]
	public Dictionary<string, List<GClass895>> Dictionary_0 = new Dictionary<string, List<GClass895>>();

	// Token: 0x0400319A RID: 12698
	[NonSerialized]
	public GClass944<GClass895> Gclass944_0 = new GClass944<GClass895>(10, 5);
}
