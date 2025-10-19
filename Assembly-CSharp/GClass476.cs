using System;
using EFT;
using JetBrains.Annotations;

// Token: 0x020003B7 RID: 951
public class GClass476 : BotEnemyChooser
{
	// Token: 0x06001EC2 RID: 7874 RVA: 0x0018B626 File Offset: 0x00189826
	public GClass476([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001EC3 RID: 7875 RVA: 0x0018B62F File Offset: 0x0018982F
	public override EnemyInfo FindDangerEnemy()
	{
		if (this.Gclass435_0 != null)
		{
			return this.Gclass435_0.FindDangerEnemyFor(this.BotOwner_0);
		}
		return base.FindDangerEnemy();
	}

	// Token: 0x04001637 RID: 5687
	[NonSerialized]
	public GClass435 Gclass435_0;
}
