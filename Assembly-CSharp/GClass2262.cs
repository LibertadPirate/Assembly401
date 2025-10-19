using System;
using System.Collections.Generic;

// Token: 0x020011D8 RID: 4568
public class GClass2262 : IComparer<KeyValuePair<string, MasterSkillClass>>
{
	// Token: 0x06008F65 RID: 36709 RVA: 0x004AA13C File Offset: 0x004A833C
	public int Compare(KeyValuePair<string, MasterSkillClass> x, KeyValuePair<string, MasterSkillClass> y)
	{
		int num = y.Value.Level.CompareTo(x.Value.Level);
		if (num == 0)
		{
			return y.Value.LevelProgress.CompareTo(x.Value.LevelProgress);
		}
		return num;
	}
}
