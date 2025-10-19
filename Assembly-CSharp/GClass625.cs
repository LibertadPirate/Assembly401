using System;
using System.Collections.Generic;

// Token: 0x020004CF RID: 1231
public class GClass625
{
	// Token: 0x0600293C RID: 10556 RVA: 0x0031BA28 File Offset: 0x00319C28
	public GClass625()
	{
		int num = 0;
		float[] distances = BotPersonalStats.DISTANCES;
		for (int i = 0; i < distances.Length; i++)
		{
			this.timeAim.Add(num, 0f);
			this.times.Add(num, 0);
			num++;
		}
	}

	// Token: 0x0600293D RID: 10557 RVA: 0x0031BA8C File Offset: 0x00319C8C
	public void AddAim(float dist, float time)
	{
		int index = BotPersonalStats.GetIndex(dist);
		Dictionary<int, int> dictionary = this.times;
		int key = index;
		int num = dictionary[key];
		dictionary[key] = num + 1;
		float num2 = this.timeAim[index];
		this.timeAim[index] = (num2 * (float)(this.times[index] - 1) + time) / (float)this.times[index];
	}

	// Token: 0x0400209E RID: 8350
	public Dictionary<int, float> timeAim = new Dictionary<int, float>();

	// Token: 0x0400209F RID: 8351
	public Dictionary<int, int> times = new Dictionary<int, int>();
}
