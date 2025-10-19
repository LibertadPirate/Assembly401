using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020000FF RID: 255
public abstract class GClass378
{
	// Token: 0x060006E3 RID: 1763 RVA: 0x00281A8C File Offset: 0x0027FC8C
	public static List<WaveInfoClass> OptimizeBotWavesSimple(List<WaveInfoClass> wavesProfile)
	{
		List<WaveInfoClass> list = new List<WaveInfoClass>();
		using (List<WaveInfoClass>.Enumerator enumerator = wavesProfile.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass378.Class107 @class = new GClass378.Class107();
				@class.countTypeBotWave = enumerator.Current;
				WaveInfoClass waveInfoClass = list.FirstOrDefault(new Func<WaveInfoClass, bool>(@class.method_0));
				if (waveInfoClass != null)
				{
					waveInfoClass.Limit += @class.countTypeBotWave.Limit;
				}
				else
				{
					list.Add(new WaveInfoClass(@class.countTypeBotWave.Limit, @class.countTypeBotWave.Role, @class.countTypeBotWave.Difficulty));
				}
			}
		}
		return list;
	}

	// Token: 0x060006E4 RID: 1764 RVA: 0x00281B44 File Offset: 0x0027FD44
	public static List<WaveInfoClass> OptimizeBotWaves(List<WaveInfoClass> wavesProfiles, out List<WaveInfoClass> delayed)
	{
		List<WaveInfoClass> list = new List<WaveInfoClass>();
		delayed = new List<WaveInfoClass>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		List<WaveInfoClass> list2 = new List<WaveInfoClass>();
		List<WaveInfoClass> list3 = new List<WaveInfoClass>();
		List<WaveInfoClass> list4 = new List<WaveInfoClass>();
		using (List<WaveInfoClass>.Enumerator enumerator = wavesProfiles.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass378.Class108 @class = new GClass378.Class108();
				@class.botWave = enumerator.Current;
				WaveInfoClass waveInfoClass = list.FirstOrDefault(new Func<WaveInfoClass, bool>(@class.method_0));
				List<WaveInfoClass> list5;
				if (@class.botWave.Role.IsBossOrFollower())
				{
					if (@class.botWave.Role.IsMidPriorityBossOrFollower())
					{
						list5 = list3;
						num3 += @class.botWave.Limit;
					}
					else
					{
						list5 = list2;
						num2 += @class.botWave.Limit;
					}
				}
				else
				{
					list5 = list4;
					num4 += @class.botWave.Limit;
				}
				if (waveInfoClass == null)
				{
					if (@class.botWave.Limit > 0)
					{
						waveInfoClass = new WaveInfoClass(@class.botWave.Limit, @class.botWave.Role, @class.botWave.Difficulty);
						list.Add(waveInfoClass);
						list5.Add(new WaveInfoClass(@class.botWave.Limit, @class.botWave.Role, @class.botWave.Difficulty));
						num += waveInfoClass.Limit;
					}
				}
				else
				{
					waveInfoClass.Limit += @class.botWave.Limit;
					WaveInfoClass waveInfoClass2 = list5.FirstOrDefault(new Func<WaveInfoClass, bool>(@class.method_1));
					if (waveInfoClass2 != null)
					{
						waveInfoClass2.Limit += @class.botWave.Limit;
					}
					num += @class.botWave.Limit;
				}
			}
		}
		if (num2 + num3 + num4 <= 55)
		{
			GClass378.smethod_0(list, delayed, 30);
			return list;
		}
		GClass378.smethod_1(list4, delayed, WildSpawnType.marksman, 10, num2 + num3 + num4 - 55);
		num2 = 0;
		num3 = 0;
		num4 = 0;
		foreach (WaveInfoClass waveInfoClass3 in list2)
		{
			num2 += waveInfoClass3.Limit;
		}
		foreach (WaveInfoClass waveInfoClass4 in list3)
		{
			num3 += waveInfoClass4.Limit;
		}
		foreach (WaveInfoClass waveInfoClass5 in list4)
		{
			num4 += waveInfoClass5.Limit;
		}
		num = num2 + num3 + num4;
		int num5 = num2 + num3 + num4 - 55;
		if (num3 <= 3)
		{
			float coeff = (float)(55 - num2 - num3) / (float)(num - num2 - num3);
			int num6 = 0;
			GClass378.smethod_2(list4, delayed, coeff, ref num6, ref num5, true);
		}
		else
		{
			float coeff2 = (float)(55 - num2) / (float)(num - num2);
			int num7 = 0;
			GClass378.smethod_2(list3, delayed, coeff2, ref num7, ref num5, false);
			GClass378.smethod_2(list4, delayed, coeff2, ref num7, ref num5, true);
		}
		list.Clear();
		list.AddRange(list4);
		list.AddRange(list3);
		list.AddRange(list2);
		GClass378.smethod_0(list, delayed, 30);
		foreach (WaveInfoClass waveInfoClass6 in list)
		{
			waveInfoClass6.Limit = Mathf.Max(1, waveInfoClass6.Limit);
		}
		return list;
	}

	// Token: 0x060006E5 RID: 1765 RVA: 0x00281F48 File Offset: 0x00280148
	public static void smethod_0(List<WaveInfoClass> array, List<WaveInfoClass> delayed, int limit)
	{
		using (List<WaveInfoClass>.Enumerator enumerator = array.GetEnumerator())
		{
			IL_CF:
			while (enumerator.MoveNext())
			{
				WaveInfoClass waveInfoClass = enumerator.Current;
				if (waveInfoClass.Limit > limit)
				{
					bool flag = false;
					int i = 0;
					while (i < delayed.Count)
					{
						if (delayed[i].Role == waveInfoClass.Role && delayed[i].Difficulty == waveInfoClass.Difficulty)
						{
							int num = limit;
							if (waveInfoClass.Role == WildSpawnType.marksman)
							{
								num = 10;
							}
							delayed[i].Limit += waveInfoClass.Limit - num;
							waveInfoClass.Limit = num;
							flag = true;
							IL_95:
							if (!flag)
							{
								int num2 = limit;
								if (waveInfoClass.Role == WildSpawnType.marksman)
								{
									num2 = 10;
								}
								delayed.Add(new WaveInfoClass(waveInfoClass.Limit - num2, waveInfoClass.Role, waveInfoClass.Difficulty));
								waveInfoClass.Limit = num2;
								goto IL_CF;
							}
							goto IL_CF;
						}
						else
						{
							i++;
						}
					}
					goto IL_95;
				}
			}
		}
	}

	// Token: 0x060006E6 RID: 1766 RVA: 0x00282050 File Offset: 0x00280250
	public static void smethod_1(List<WaveInfoClass> array, List<WaveInfoClass> delayed, WildSpawnType role, int maxAmount, int maxReduce)
	{
		WaveInfoClass waveInfoClass = new WaveInfoClass(0, role, BotDifficulty.easy);
		WaveInfoClass waveInfoClass2 = new WaveInfoClass(0, role, BotDifficulty.normal);
		WaveInfoClass waveInfoClass3 = new WaveInfoClass(0, role, BotDifficulty.hard);
		WaveInfoClass waveInfoClass4 = new WaveInfoClass(0, role, BotDifficulty.impossible);
		List<WaveInfoClass> list = new List<WaveInfoClass>();
		foreach (WaveInfoClass waveInfoClass5 in array)
		{
			if (waveInfoClass5.Role == role)
			{
				if (waveInfoClass5.Difficulty == BotDifficulty.easy)
				{
					waveInfoClass = waveInfoClass5;
					list.Add(waveInfoClass);
				}
				else if (waveInfoClass5.Difficulty == BotDifficulty.normal)
				{
					waveInfoClass2 = waveInfoClass5;
					list.Add(waveInfoClass2);
				}
				else if (waveInfoClass5.Difficulty == BotDifficulty.hard)
				{
					waveInfoClass3 = waveInfoClass5;
					list.Add(waveInfoClass3);
				}
				else if (waveInfoClass5.Difficulty == BotDifficulty.impossible)
				{
					waveInfoClass4 = waveInfoClass5;
					list.Add(waveInfoClass4);
				}
			}
		}
		int num = waveInfoClass.Limit + waveInfoClass2.Limit + waveInfoClass3.Limit + waveInfoClass4.Limit;
		if (num <= maxAmount)
		{
			return;
		}
		int num2 = Mathf.Min(maxReduce, num - maxAmount);
		int num3 = 0;
		float coeff = (float)maxAmount / (float)num;
		GClass378.smethod_2(list, delayed, coeff, ref num3, ref num2, true);
	}

	// Token: 0x060006E7 RID: 1767 RVA: 0x00282174 File Offset: 0x00280374
	public static void smethod_2(List<WaveInfoClass> array, List<WaveInfoClass> delayed, float coeff, ref int delta, ref int targetDelta, bool alignLast)
	{
		for (int i = 0; i < array.Count; i++)
		{
			WaveInfoClass waveInfoClass = array[i];
			if (alignLast && i == array.Count - 1)
			{
				int num = Mathf.Clamp(waveInfoClass.Limit, 0, 55);
				GClass378.smethod_3(waveInfoClass.Role, waveInfoClass.Difficulty, num, delayed);
				waveInfoClass.Limit -= num;
				return;
			}
			int num2 = Mathf.Clamp(waveInfoClass.Limit, 0, 55);
			delta += waveInfoClass.Limit - num2;
			GClass378.smethod_3(waveInfoClass.Role, waveInfoClass.Difficulty, waveInfoClass.Limit - num2, delayed);
			waveInfoClass.Limit = num2;
			if (waveInfoClass.Limit == 0)
			{
				array.RemoveAt(i);
				i--;
			}
		}
	}

	// Token: 0x060006E8 RID: 1768 RVA: 0x0028222C File Offset: 0x0028042C
	public static void smethod_3(WildSpawnType role, BotDifficulty difficulty, int count, List<WaveInfoClass> delayed)
	{
		GClass378.Class109 @class = new GClass378.Class109();
		@class.role = role;
		@class.difficulty = difficulty;
		WaveInfoClass waveInfoClass = delayed.FirstOrDefault(new Func<WaveInfoClass, bool>(@class.method_0));
		if (waveInfoClass == null)
		{
			waveInfoClass = new WaveInfoClass(count, @class.role, @class.difficulty);
			delayed.Add(waveInfoClass);
			return;
		}
		waveInfoClass.Limit += count;
	}

	// Token: 0x04000623 RID: 1571
	[NonSerialized]
	public const int Int_0 = 55;

	// Token: 0x04000624 RID: 1572
	[NonSerialized]
	public const int Int_1 = 30;

	// Token: 0x04000625 RID: 1573
	[NonSerialized]
	public const int Int_2 = 10;

	// Token: 0x02002214 RID: 8724
	[CompilerGenerated]
	public class Class107
	{
		// Token: 0x06010D69 RID: 68969 RVA: 0x0022F08A File Offset: 0x0022D28A
		public bool method_0(WaveInfoClass x)
		{
			return x.Role == this.countTypeBotWave.Role && x.Difficulty == this.countTypeBotWave.Difficulty;
		}

		// Token: 0x0400CFF0 RID: 53232
		public WaveInfoClass countTypeBotWave;
	}

	// Token: 0x02002215 RID: 8725
	[CompilerGenerated]
	public class Class108
	{
		// Token: 0x06010D6B RID: 68971 RVA: 0x0022F0BC File Offset: 0x0022D2BC
		public bool method_0(WaveInfoClass x)
		{
			return x.Role == this.botWave.Role && x.Difficulty == this.botWave.Difficulty;
		}

		// Token: 0x06010D6C RID: 68972 RVA: 0x0022F0E6 File Offset: 0x0022D2E6
		public bool method_1(WaveInfoClass x)
		{
			return x.Role == this.botWave.Role && x.Difficulty == this.botWave.Difficulty;
		}

		// Token: 0x0400CFF1 RID: 53233
		public WaveInfoClass botWave;
	}

	// Token: 0x02002216 RID: 8726
	[CompilerGenerated]
	public class Class109
	{
		// Token: 0x06010D6E RID: 68974 RVA: 0x0022F118 File Offset: 0x0022D318
		public bool method_0(WaveInfoClass x)
		{
			return x.Role == this.role && x.Difficulty == this.difficulty;
		}

		// Token: 0x0400CFF2 RID: 53234
		public WildSpawnType role;

		// Token: 0x0400CFF3 RID: 53235
		public BotDifficulty difficulty;
	}
}
