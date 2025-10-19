using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;

// Token: 0x020003C0 RID: 960
public class GClass482 : BotEnemyChooser
{
	// Token: 0x06001EF7 RID: 7927 RVA: 0x0018B82C File Offset: 0x00189A2C
	public GClass482([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001EF8 RID: 7928 RVA: 0x002F1F0C File Offset: 0x002F010C
	public override EnemyInfo FindDangerEnemy()
	{
		List<EnemyInfo> list = this.BotOwner_0.EnemiesController.EnemyInfos.Values.Where(new Func<EnemyInfo, bool>(GClass482.Class242.class242_0.method_0)).ToList<EnemyInfo>();
		if (list.Count > 0)
		{
			return list[0];
		}
		return base.FindDangerEnemy();
	}

	// Token: 0x020022B2 RID: 8882
	[CompilerGenerated]
	[Serializable]
	public class Class242
	{
		// Token: 0x06010EE0 RID: 69344 RVA: 0x00230312 File Offset: 0x0022E512
		public bool method_0(EnemyInfo x)
		{
			return x.Person.HealthController.IsAlive;
		}

		// Token: 0x0400D162 RID: 53602
		public static readonly GClass482.Class242 class242_0 = new GClass482.Class242();

		// Token: 0x0400D163 RID: 53603
		public static Func<EnemyInfo, bool> func_0;
	}
}
