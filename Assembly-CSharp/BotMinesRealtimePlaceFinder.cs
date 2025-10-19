using System;
using Comfort.Common;
using EFT;
using EFT.SynchronizableObjects;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020002A4 RID: 676
public class BotMinesRealtimePlaceFinder : GClass429
{
	// Token: 0x060012A5 RID: 4773 RVA: 0x001822EA File Offset: 0x001804EA
	public BotMinesRealtimePlaceFinder(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060012A6 RID: 4774 RVA: 0x002B36E0 File Offset: 0x002B18E0
	public void TryFindAndPlant()
	{
		if (this.NextPossibleFind > Time.time)
		{
			return;
		}
		this.NextPossibleFind = Time.time + 1f;
		Vector3 a = this.BotOwner_0.Mover.PrevCorner();
		Vector3 vector = (a + this.BotOwner_0.Position) * 0.5f;
		if ((vector - this.LastPlaced).sqrMagnitude < 4f)
		{
			return;
		}
		if ((a - this.BotOwner_0.Position).sqrMagnitude < 9f)
		{
			return;
		}
		bool flag = true;
		foreach (Player player in Singleton<GameWorld>.Instance.AllAlivePlayersList)
		{
			if (!player.IsAI && (vector - player.Position).sqrMagnitude < 81f)
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		Vector3 n = GClass855.NormalizeFastSelf(vector - this.BotOwner_0.Position);
		Vector3 b = 0.5f * GClass855.Rotate90(n, GClass855.SideTurn.left);
		Vector3 b2 = 0.5f * GClass855.Rotate90(n, GClass855.SideTurn.right);
		Vector3 sourcePosition = vector + b2;
		Vector3 sourcePosition2 = vector + b;
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(sourcePosition, out navMeshHit, 0.3f, -1))
		{
			Vector3 position = navMeshHit.position;
			if (NavMesh.SamplePosition(sourcePosition2, out navMeshHit, 0.3f, -1))
			{
				this.LastPlaced = vector;
				Vector3 position2 = navMeshHit.position;
				if (TripwireSynchronizableObject.ValidateTripwirePosition(position, position, position2, true, false, true))
				{
					this.BotOwner_0.MinesData.PlantHereNow(position, position2);
				}
			}
		}
	}

	// Token: 0x04000E91 RID: 3729
	[NonSerialized]
	public float NextPossibleFind;

	// Token: 0x04000E92 RID: 3730
	[NonSerialized]
	public Vector3 LastPlaced;

	// Token: 0x04000E93 RID: 3731
	[NonSerialized]
	public const float SDIST_TOO_CLOSE_TO_PREV = 4f;

	// Token: 0x04000E94 RID: 3732
	[NonSerialized]
	public const float SDIST__BY_POINT_ON_WAY = 9f;
}
