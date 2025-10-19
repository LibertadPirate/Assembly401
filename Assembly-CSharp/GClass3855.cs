using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.UI;
using UnityEngine;

// Token: 0x02001FB1 RID: 8113
public class GClass3855 : IEnumerable<GStruct447>, IEnumerable
{
	// Token: 0x170029CB RID: 10699
	// (get) Token: 0x0600FA5B RID: 64091 RVA: 0x00221035 File Offset: 0x0021F235
	public Sprite Icon
	{
		get
		{
			return EFTHardSettings.Instance.StaticIcons.GetStatGroupIcon(this.EstatGroupId_0);
		}
	}

	// Token: 0x0600FA5C RID: 64092 RVA: 0x0022104C File Offset: 0x0021F24C
	public GClass3855(string name, EStatGroupId groupId)
	{
		this.Name = name;
		this.EstatGroupId_0 = groupId;
	}

	// Token: 0x0600FA5D RID: 64093 RVA: 0x005F9128 File Offset: 0x005F7328
	public void Add(string name, int value)
	{
		if (value != 0)
		{
			this.Articles.Add(new GStruct447
			{
				Name = name,
				Value = value
			});
		}
	}

	// Token: 0x0600FA5E RID: 64094 RVA: 0x0022106D File Offset: 0x0021F26D
	public IEnumerator<GStruct447> GetEnumerator()
	{
		return this.Articles.GetEnumerator();
	}

	// Token: 0x0600FA5F RID: 64095 RVA: 0x0022107F File Offset: 0x0021F27F
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x170029CC RID: 10700
	// (get) Token: 0x0600FA60 RID: 64096 RVA: 0x00221087 File Offset: 0x0021F287
	public int Sum
	{
		get
		{
			return this.Articles.Sum(new Func<GStruct447, int>(GClass3855.Class3247.class3247_0.method_0));
		}
	}

	// Token: 0x0400C04A RID: 49226
	public readonly string Name;

	// Token: 0x0400C04B RID: 49227
	public readonly List<GStruct447> Articles = new List<GStruct447>();

	// Token: 0x0400C04C RID: 49228
	[NonSerialized]
	public EStatGroupId EstatGroupId_0;

	// Token: 0x020036DE RID: 14046
	[CompilerGenerated]
	[Serializable]
	public class Class3247
	{
		// Token: 0x060152E4 RID: 86756 RVA: 0x0025E284 File Offset: 0x0025C484
		public int method_0(GStruct447 x)
		{
			return x.Value;
		}

		// Token: 0x04011EBF RID: 73407
		public static readonly GClass3855.Class3247 class3247_0 = new GClass3855.Class3247();

		// Token: 0x04011EC0 RID: 73408
		public static Func<GStruct447, int> func_0;
	}
}
