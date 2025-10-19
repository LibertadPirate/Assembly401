using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x020001D4 RID: 468
public class BotStuckDebuger : MonoBehaviour
{
	// Token: 0x17000284 RID: 644
	// (get) Token: 0x06000AAB RID: 2731 RVA: 0x0017CBB9 File Offset: 0x0017ADB9
	public Dictionary<int, float> Collected
	{
		get
		{
			return this.dictionary_1;
		}
	}

	// Token: 0x06000AAC RID: 2732 RVA: 0x0017CBC1 File Offset: 0x0017ADC1
	public void Awake()
	{
	}

	// Token: 0x06000AAD RID: 2733 RVA: 0x00291C40 File Offset: 0x0028FE40
	public void Update()
	{
		if (this.ibotGame_0 == null && Singleton<IBotGame>.Instance != null)
		{
			this.ibotGame_0 = Singleton<IBotGame>.Instance;
			return;
		}
		if (this.ibotGame_0 == null)
		{
			return;
		}
		foreach (BotOwner botOwner in this.ibotGame_0.BotsController.Bots.BotOwners)
		{
			Vector3 a;
			if (this.dictionary_0.TryGetValue(botOwner.Id, out a))
			{
				if (botOwner.HasPathAndNotComplete)
				{
					float magnitude = (a - botOwner.Position).magnitude;
					this.dictionary_0[botOwner.Id] = botOwner.Position;
					if (!this.dictionary_1.ContainsKey(botOwner.Id))
					{
						this.dictionary_1.Add(botOwner.Id, 0f);
					}
					if (!this.dictionary_2.ContainsKey(botOwner.Id))
					{
						this.dictionary_2.Add(botOwner.Id, 0);
					}
					Dictionary<int, int> dictionary = this.dictionary_2;
					int id = botOwner.Id;
					int num = dictionary[id];
					dictionary[id] = num + 1;
					this.dictionary_1[botOwner.Id] = this.dictionary_1[botOwner.Id] + magnitude;
					if (this.dictionary_2[botOwner.Id] > 200 && this.dictionary_1[botOwner.Id] < 3f && this.float_0 < Time.time)
					{
						this.float_0 = Time.time + 7f;
						Debug.LogError(string.Format("looks like bot stucked:{0} at:{1}", botOwner.Id, botOwner.Position));
					}
					if (this.dictionary_1[botOwner.Id] > 3f)
					{
						this.dictionary_1[botOwner.Id] = 0f;
						this.dictionary_2[botOwner.Id] = 0;
					}
				}
			}
			else
			{
				this.dictionary_0.Add(botOwner.Id, botOwner.Position);
			}
		}
	}

	// Token: 0x040008CC RID: 2252
	private Dictionary<int, Vector3> dictionary_0 = new Dictionary<int, Vector3>();

	// Token: 0x040008CD RID: 2253
	private Dictionary<int, float> dictionary_1 = new Dictionary<int, float>();

	// Token: 0x040008CE RID: 2254
	private Dictionary<int, int> dictionary_2 = new Dictionary<int, int>();

	// Token: 0x040008CF RID: 2255
	private IBotGame ibotGame_0;

	// Token: 0x040008D0 RID: 2256
	private float float_0;
}
