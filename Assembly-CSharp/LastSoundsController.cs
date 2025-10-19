using System;
using EFT;
using UnityEngine;

// Token: 0x02000473 RID: 1139
public class LastSoundsController
{
	// Token: 0x1700060A RID: 1546
	// (get) Token: 0x06002533 RID: 9523 RVA: 0x0018FAD1 File Offset: 0x0018DCD1
	// (set) Token: 0x06002534 RID: 9524 RVA: 0x0018FAD9 File Offset: 0x0018DCD9
	public ZeroGoalTarget ZeroGoalTarget { get; set; }

	// Token: 0x06002535 RID: 9525 RVA: 0x0018FAE2 File Offset: 0x0018DCE2
	public LastSoundsController(BotsGroup group)
	{
		this.Group = group;
	}

	// Token: 0x06002536 RID: 9526 RVA: 0x0030BE68 File Offset: 0x0030A068
	public void AddNeutralSound(IPlayer player, Vector3 position)
	{
		GClass582 gclass = new GClass582(player, position);
		this.NeutralSounds[this.LastNeutralSoundIndex] = gclass;
		this.LastNeutralSoundIndex++;
		if (!this.IsCycle && this.LastNeutralSoundIndex > 50)
		{
			this.IsCycle = true;
		}
		if (this.LastNeutralSoundIndex >= 100)
		{
			this.LastNeutralSoundIndex = 0;
		}
		this.ZeroGoalTarget = new ZeroGoalTarget();
	}

	// Token: 0x06002537 RID: 9527 RVA: 0x0030BED0 File Offset: 0x0030A0D0
	public GClass582 GetLastSound()
	{
		int num;
		if (this.LastNeutralSoundIndex == 0)
		{
			num = 99;
		}
		else
		{
			num = this.LastNeutralSoundIndex - 1;
		}
		return this.NeutralSounds[num];
	}

	// Token: 0x06002538 RID: 9528 RVA: 0x0030BF00 File Offset: 0x0030A100
	public IPlayer PossibleKiller(Vector3 pos, float time)
	{
		bool flag = false;
		int num = this.LastNeutralSoundIndex - 1;
		if (num <= 0)
		{
			num = 0;
		}
		int num2 = 0;
		while (!flag && num2 < 50)
		{
			if (this.NeutralSounds.Length <= num)
			{
				return null;
			}
			GClass582 gclass = this.NeutralSounds[num];
			if (gclass == null)
			{
				return null;
			}
			if (!(flag = (Mathf.Abs(time - gclass.Time) > 5f)) && (pos - gclass.Position).sqrMagnitude < 25f)
			{
				return gclass.Player;
			}
			num--;
			if (num == 0 && this.IsCycle)
			{
				num = 99;
			}
			num2++;
		}
		return null;
	}

	// Token: 0x04001A58 RID: 6744
	[NonSerialized]
	public const float DIST_IS_KILLER_SQR = 25f;

	// Token: 0x04001A59 RID: 6745
	[NonSerialized]
	public const int NeutralSoundsCount = 100;

	// Token: 0x04001A5A RID: 6746
	[NonSerialized]
	public const int NeutralSoundsCountHalf = 50;

	// Token: 0x04001A5B RID: 6747
	[NonSerialized]
	public const float OlD_TIME = 5f;

	// Token: 0x04001A5C RID: 6748
	public GClass582[] NeutralSounds = new GClass582[100];

	// Token: 0x04001A5D RID: 6749
	[NonSerialized]
	public int LastNeutralSoundIndex;

	// Token: 0x04001A5E RID: 6750
	[NonSerialized]
	public bool IsCycle;

	// Token: 0x04001A5F RID: 6751
	[NonSerialized]
	public BotsGroup Group;
}
