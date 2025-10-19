using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Game.Spawning;
using UnityEngine;

// Token: 0x020001BB RID: 443
public class GClass255 : GClass200<GClass26>
{
	// Token: 0x06000A26 RID: 2598 RVA: 0x0017C4F6 File Offset: 0x0017A6F6
	public GClass255(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000A27 RID: 2599 RVA: 0x002902A0 File Offset: 0x0028E4A0
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.GetPlayer.Physical.Stamina.Current = 10000f;
		this.BotOwner_0.Sprint(true, true);
		if (this.Float_2 < Time.time)
		{
			this.Float_2 = Time.time + 13f;
			if (this.List_0 == null)
			{
				this.List_0 = new List<Vector3>();
				foreach (GroupPoint groupPoint in this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.Points.Where(new Func<GroupPoint, bool>(this.method_7)).ToList<GroupPoint>().RandomElement(30))
				{
					this.List_0.Add(groupPoint.Position);
				}
				foreach (SpawnPointMarker spawnPointMarker in this.BotOwner_0.BotsGroup.BotZone.SpawnPointMarkers)
				{
					this.List_0.Add(spawnPointMarker.Position);
				}
			}
			this.Nullable_0 = new Vector3?(this.List_0.RandomElement<Vector3>());
		}
		this.method_5();
	}

	// Token: 0x06000A28 RID: 2600 RVA: 0x00290414 File Offset: 0x0028E614
	public void method_5()
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 3f;
			if (this.Nullable_0 != null)
			{
				this.BotOwner_0.GoToPoint(this.Nullable_0.Value, true, -1f, false, true, true, false, false);
				if (this.BotOwner_0.HasPathAndNotComplete && this.BotOwner_0.Mover.TargetPoint != null && (this.BotOwner_0.Mover.TargetPoint.Value - this.Nullable_0.Value).magnitude > 0.5f)
				{
					Debug.LogError(string.Format("Final node of calculated path is too far from target  _lastTarget:{0}   TargetPoint:{1}", this.Nullable_0.Value, this.BotOwner_0.Mover.TargetPoint.Value));
				}
				return;
			}
		}
	}

	// Token: 0x06000A29 RID: 2601 RVA: 0x00290514 File Offset: 0x0028E714
	public void method_6()
	{
		if (this.Float_1 < Time.time)
		{
			this.Float_1 = Time.time + 1f;
			if (this.BotOwner_0.HasPathAndNotComplete && this.BotOwner_0.Mover.TargetPoint != null)
			{
				this.BotOwner_0.Mover.Teleport(this.BotOwner_0.Mover.TargetPoint.Value);
				this.Nullable_0 = null;
			}
		}
	}

	// Token: 0x06000A2A RID: 2602 RVA: 0x0017C4FF File Offset: 0x0017A6FF
	[CompilerGenerated]
	public bool method_7(GroupPoint x)
	{
		return x.ConnectionGroup == this.BotOwner_0.StartCorePoint.ConnectionGroupId;
	}

	// Token: 0x04000886 RID: 2182
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000887 RID: 2183
	[NonSerialized]
	public float Float_1;

	// Token: 0x04000888 RID: 2184
	[NonSerialized]
	public float Float_2;

	// Token: 0x04000889 RID: 2185
	[NonSerialized]
	public List<Vector3> List_0;

	// Token: 0x0400088A RID: 2186
	[NonSerialized]
	public Vector3? Nullable_0;
}
