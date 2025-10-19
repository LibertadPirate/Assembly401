using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000247 RID: 583
public class BotAvoidDangerPlaces : GClass429
{
	// Token: 0x06000E58 RID: 3672 RVA: 0x002A1054 File Offset: 0x0029F254
	public void Update()
	{
		if (this.NextCheck > Time.time)
		{
			return;
		}
		if (this.BotOwner_0.Settings.FileSettings.Mind.IGNORE_TRAP)
		{
			return;
		}
		List<IPositionPoint> nearestPlacesToAvoid = this.BotOwner_0.VoxelesPersonalData.CurVoxel.GetNearestPlacesToAvoid();
		if (nearestPlacesToAvoid == null || nearestPlacesToAvoid.Count == 0)
		{
			return;
		}
		if (!this.BotOwner_0.HasPathAndNotComplete)
		{
			this.NextCheck = Time.time + 0.5f;
			return;
		}
		if (this.BotOwner_0.Settings.FileSettings.Mind.IGNORE_DANGER_PLACES)
		{
			return;
		}
		float num = float.MaxValue;
		float num2 = float.MinValue;
		IPositionPoint positionPoint = null;
		IPositionPoint positionPoint2 = null;
		List<Vector3> list = new List<Vector3>();
		foreach (IPositionPoint positionPoint3 in nearestPlacesToAvoid)
		{
			Vector3 vector = positionPoint3.Position - this.BotOwner_0.Position;
			if (Vector3.Dot(vector, this.BotOwner_0.LookDirection) >= 0f && Mathf.Abs(vector.y) <= 1f)
			{
				float sqrMagnitude = vector.sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					positionPoint = positionPoint3;
				}
				if (sqrMagnitude > num2)
				{
					num2 = sqrMagnitude;
					positionPoint2 = positionPoint3;
				}
				list.Add(positionPoint3.Position);
			}
		}
		if (positionPoint == null)
		{
			return;
		}
		Vector3 vector2 = (positionPoint.Position + positionPoint2.Position) * 0.5f;
		GClass369.DebugDrawArc(this.BotOwner_0.Position, vector2, 2f, 4f, Color.cyan);
		BotCurrentPathAbstractClass botCurrentPathAbstractClass;
		if (this.BotOwner_0.Mover.TryRelacePathAround(vector2, list, out botCurrentPathAbstractClass))
		{
			this.NextCheck = Time.time + 4f;
			return;
		}
		this.NextCheck = Time.time + 2f;
	}

	// Token: 0x06000E59 RID: 3673 RVA: 0x0017F48E File Offset: 0x0017D68E
	public BotAvoidDangerPlaces(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x04000C48 RID: 3144
	[NonSerialized]
	public float NextCheck;
}
